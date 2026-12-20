using SSXLibrary.EATextureLibrary;
using SSXLibrary.FileHandlers.LevelFiles.OGPS2;
using SSXLibrary.FileHandlers.LevelFiles.Tricky;
using SSXLibrary.Internal.Utilities;
using SSXLibrary.JsonFiles;
using System.Numerics;
using OJ = SSXLibrary.JsonFiles.SSXOG;
using TJ = SSXLibrary.JsonFiles.Tricky;

namespace SSXLibrary.FileHandlers.LevelFiles.Converters
{
    //Converts an SSX (OG) level into an SSX Tricky level. The OG level is extracted to json, the json is converted
    //to the Tricky layout, and the Tricky build makes the level files.
    //
    //Mappings below were worked out by comparing OG and Tricky data, mostly Tokyo Megaplex, Merqury City and
    //Untracked, which are in both games. Where nothing lined up the data is dropped rather than guessed, and that
    //is noted on each one.
    public static class SSXOGToTricky
    {
        //Tricky material values every retail material shares
        const int AppearanceFlagsDefault = 86024;
        const int AppearanceFlagAlphaBlend = 1 << 18;

        public static void Convert(string LoadPath, string ExportPath, ConsoleVersion consoleVersion)
        {
            string TempRoot = Path.Combine(Path.GetTempPath(), "SSXOGToTricky");
            string TempPathOG = Path.Combine(TempRoot, "TempOG");
            string TempPathTricky = Path.Combine(TempRoot, "TempTricky");

            if (Directory.Exists(TempRoot))
            {
                Directory.Delete(TempRoot, true);
            }
            Directory.CreateDirectory(TempPathOG);
            Directory.CreateDirectory(TempPathTricky);
            Directory.CreateDirectory(TempPathTricky + "/Skybox");
            Directory.CreateDirectory(TempPathTricky + "/Bump");

            Console.WriteLine("Extracting SSX Level");
            SSXOGLevelInterface sSXOGLevelInterface = new SSXOGLevelInterface();
            sSXOGLevelInterface.ExtractOGLevelFiles(LoadPath, TempPathOG);

            //Raw level data some parts need that the json doesn't keep
            WDXHandler wdxHandler = new WDXHandler();
            wdxHandler.Load(LoadPath + ".wdx");
            WDFHandler wdfHandler = new WDFHandler();
            wdfHandler.Load(LoadPath + ".wdf", wdxHandler.WDFGridGroups);
            List<WDFHandler.Instance> OGInstances = new List<WDFHandler.Instance>();
            Dictionary<(int, int), int> InstanceLookup = new Dictionary<(int, int), int>();
            for (int y = 0; y < wdfHandler.WDFChunks.GetLength(1); y++)
            {
                for (int x = 0; x < wdfHandler.WDFChunks.GetLength(0); x++)
                {
                    var TempChunk = wdfHandler.WDFChunks[x, y];
                    for (int i = 0; i < TempChunk.Instances.Count; i++)
                    {
                        InstanceLookup.TryAdd((TempChunk.Instances[i].WDFGridID, TempChunk.Instances[i].InstanceIndex), OGInstances.Count);
                        OGInstances.Add(TempChunk.Instances[i]);
                    }
                }
            }

            //Textures, meshes and collision are the same format in both games
            Directory.Move(TempPathOG + "/Textures", TempPathTricky + "/Textures");
            Directory.Move(TempPathOG + "/Models", TempPathTricky + "/Meshes");
            Directory.Move(TempPathOG + "/Collision", TempPathTricky + "/Collision");
            Directory.CreateDirectory(TempPathOG + "/Skybox/Textures");
            Directory.Move(TempPathOG + "/Skybox/Textures", TempPathTricky + "/Skybox/Textures");
            Directory.Move(TempPathOG + "/Skybox/Models", TempPathTricky + "/Skybox/Meshes");

            //Empty parts OG has no data for
            new TJ.CameraJSONHandler().CreateJson(TempPathTricky + "/Cameras.json", false);
            new TJ.ParticleInstanceJsonHandler().CreateJson(TempPathTricky + "/ParticleInstances.json", false);
            new TJ.ParticleModelJsonHandler().CreateJson(TempPathTricky + "/ParticleModels.json", false);

            Console.WriteLine("Converting Patches");
            var TrickyPatches = ConvertPatches(TempPathOG);
            TrickyPatches.CreateJson(TempPathTricky + "/Patches.json", false);

            Console.WriteLine("Converting Lightmaps");
            ConvertLightmaps(LoadPath, TrickyPatches, TempPathTricky, TempRoot);

            Console.WriteLine("Converting Splines");
            ConvertSplines(TempPathOG).CreateJson(TempPathTricky + "/Splines.json", false);

            Console.WriteLine("Converting Materials");
            ConvertMaterials(TempPathOG).CreateJson(TempPathTricky + "/Materials.json", false);

            Console.WriteLine("Converting Models");
            ConvertPrefabs(TempPathOG).CreateJson(TempPathTricky + "/Models.json", false);

            Console.WriteLine("Converting Effects");
            var TrickySSF = ConvertEffects(LoadPath, InstanceLookup, wdxHandler.Splines.Count);
            TrickySSF.CreateJson(TempPathTricky + "/SSFLogic.json", false);

            Console.WriteLine("Converting Instances");
            var TrickyInstances = ConvertInstances(TempPathOG, OGInstances, TrickySSF);
            TrickyInstances.CreateJson(TempPathTricky + "/Instances.json", false);

            Console.WriteLine("Converting AIP");
            var TrickyAIP = ConvertAIP(TempPathOG);
            TrickyAIP.CreateJson(TempPathTricky + "/AIP.json", false);
            TrickyAIP.CreateJson(TempPathTricky + "/SOP.json", false);

            Console.WriteLine("Converting Lights");
            ConvertLights(TempPathOG, TrickyPatches, TrickyInstances).CreateJson(TempPathTricky + "/Lights.json", false);

            Console.WriteLine("Converting Skybox");
            ConvertSkybox(TempPathOG, TempPathTricky);

            new TJ.SSXTrickyConfig().CreateJson(TempPathTricky + "/ConfigTricky.ssx");

            Console.WriteLine("Building SSX Tricky Level");
            TrickyLevelInterface trickyLevelInterface = new TrickyLevelInterface();
            trickyLevelInterface.BuildTrickyLevelFiles(TempPathTricky, ExportPath, consoleVersion);

            //The build only writes an adl when instances have sounds, and none of these do (OG's sound numbers
            //don't point at Tricky's). Write an empty one so an old adl left over from the level being replaced,
            //whose hashes point at instances that no longer exist, doesn't get loaded with it
            new ADLHandler().Save(ExportPath.Substring(0, ExportPath.Length - 4) + ".adl");

            Directory.Delete(TempRoot, true);
            Console.WriteLine("Done");
        }

        #region Patches
        static TJ.PatchesJsonHandler ConvertPatches(string TempPathOG)
        {
            var OGPatches = OJ.PatchesJsonHandler.Load(TempPathOG + "/Patches.json");
            var TrickyPatches = new TJ.PatchesJsonHandler();
            TrickyPatches.Patches = new List<TJ.PatchesJsonHandler.PatchJson>();

            for (int i = 0; i < OGPatches.Patches.Count; i++)
            {
                var OGPatch = OGPatches.Patches[i];
                var Patch = new TJ.PatchesJsonHandler.PatchJson();

                Patch.PatchName = OGPatch.PatchName;
                Patch.LightMapPoint = OGPatch.LightMapPoint;
                Patch.UVPoints = OGPatch.UVPoints;
                Patch.Points = OGPatch.Points;
                Patch.SurfaceType = ConvertSurfaceType(OGPatch.PatchStyle);
                Patch.TexturePath = OGPatch.TexturePath;
                Patch.LightmapID = OGPatch.LightmapID;
                Patch.TrickOnlyPatch = false;

                TrickyPatches.Patches.Add(Patch);
            }

            return TrickyPatches;
        }

        //OG surface IDs match Tricky's (per level counts line up on the shared tracks), apart from 17. OG uses it
        //for the metal on Tokyo, which Tricky has as 18 (ShowOffRampMetal). Tricky's 17 is NoCollision.
        static int ConvertSurfaceType(int OGSurface)
        {
            if (OGSurface == 17)
            {
                return 18;
            }
            return OGSurface;
        }
        #endregion

        #region Lightmaps
        //OG lightmaps use the same PS2 encoding as Tricky, (texture - L) * a. The Tricky build expects the
        //standard (texture * L) lightmaps Tricky extraction writes, so the raw OG pages go through the same
        //conversion. The extracted OG lightmaps can't be used, they have been brightened.
        static void ConvertLightmaps(string LoadPath, TJ.PatchesJsonHandler TrickyPatches, string TempPathTricky, string TempRoot)
        {
            string RawPath = Path.Combine(TempRoot, "RawLightmaps");
            Directory.CreateDirectory(RawPath);
            Directory.CreateDirectory(TempPathTricky + "/Lightmaps");

            if (!File.Exists(LoadPath + "l.ssh"))
            {
                Console.WriteLine("No Lightmap File Found");
                return;
            }

            OldShapeHandler LightmapHandler = new OldShapeHandler();
            LightmapHandler.LoadShape(LoadPath + "l.ssh", true);
            for (int i = 0; i < LightmapHandler.ShapeImages.Count; i++)
            {
                LightmapHandler.ExtractSingleImage(RawPath + "/" + i.ToString("0000") + ".png", i);
            }

            TrickyLightmapConverter.ConvertToStandard(TrickyPatches, RawPath + "/", TempPathTricky + "/Textures/", TempPathTricky + "/Lightmaps/");
        }
        #endregion

        #region Splines
        static TJ.SplineJsonHandler ConvertSplines(string TempPathOG)
        {
            var OGSplines = OJ.SplinesJsonHandler.Load(TempPathOG + "/Splines.json");
            var TrickySplines = new TJ.SplineJsonHandler();
            TrickySplines.Splines = new List<TJ.SplineJsonHandler.SplineJson>();

            for (int i = 0; i < OGSplines.Splines.Count; i++)
            {
                var OGSpline = OGSplines.Splines[i];
                var Spline = new TJ.SplineJsonHandler.SplineJson();

                //OG U3, U4 and U9 hold the same values as Tricky's U0, RailFlags and SplineStyle (1, 1, 13 on rails)
                Spline.SplineName = OGSpline.SplineName;
                Spline.U0 = OGSpline.U3;
                Spline.RailFlags = OGSpline.U4;
                Spline.SplineStyle = OGSpline.U9;

                Spline.Segments = new List<TJ.SplineJsonHandler.SegmentJson>();
                for (int j = 0; j < OGSpline.Segments.Count; j++)
                {
                    var Segment = new TJ.SplineJsonHandler.SegmentJson();
                    Segment.Points = OGSpline.Segments[j].Points;
                    Spline.Segments.Add(Segment);
                }

                TrickySplines.Splines.Add(Spline);
            }

            return TrickySplines;
        }
        #endregion

        #region Materials
        static TJ.MaterialJsonHandler.MaterialsJson NewMaterial(string Name, string TexturePath, bool AlphaBlend)
        {
            var Material = new TJ.MaterialJsonHandler.MaterialsJson();

            //Values every retail Tricky material shares
            Material.MaterialName = Name;
            Material.TexturePath = TexturePath;
            Material.UnknownInt2 = -1;
            Material.UnknownInt3 = -1;
            Material.UnknownFloat1 = 0;
            Material.UnknownFloat2 = 0;
            Material.UnknownFloat3 = 0;
            Material.UnknownFloat4 = -10918.548f;
            Material.UnknownInt8 = 1185959991;
            Material.UnknownFloat5 = -7345.931f;
            Material.UnknownFloat6 = 0.5f;
            Material.UnknownFloat7 = 0.5f;
            Material.UnknownFloat8 = 0.5f;
            Material.UnknownInt13 = 0;
            Material.UnknownInt14 = 0;
            Material.UnknownInt15 = 0;
            Material.UnknownInt16 = 0;
            Material.UnknownInt17 = 0;
            Material.AppearanceFlags = AppearanceFlagsDefault | (AlphaBlend ? AppearanceFlagAlphaBlend : 0);
            Material.UnknownInt20 = -1;

            return Material;
        }

        static TJ.MaterialJsonHandler ConvertMaterials(string TempPathOG)
        {
            var OGMaterials = OJ.MaterialsJsonHandler.Load(TempPathOG + "/Materials.json");
            var TrickyMaterials = new TJ.MaterialJsonHandler();
            TrickyMaterials.Materials = new List<TJ.MaterialJsonHandler.MaterialsJson>();

            for (int i = 0; i < OGMaterials.Materials.Count; i++)
            {
                //OG U0 bit 1 is set on exactly the materials with an alpha texture
                bool AlphaBlend = (OGMaterials.Materials[i].U0 & 1) != 0;
                TrickyMaterials.Materials.Add(NewMaterial(OGMaterials.Materials[i].MaterialName, OGMaterials.Materials[i].TexturePath, AlphaBlend));
            }

            return TrickyMaterials;
        }
        #endregion

        #region Prefabs
        static TJ.ModelJsonHandler ConvertPrefabs(string TempPathOG)
        {
            var OGPrefabs = OJ.PrefabJsonHandler.Load(TempPathOG + "/Prefabs.json");
            var TrickyModels = new TJ.ModelJsonHandler();
            TrickyModels.Models = new List<TJ.ModelJsonHandler.ModelJson>();

            for (int i = 0; i < OGPrefabs.Prefabs.Count; i++)
            {
                var OGPrefab = OGPrefabs.Prefabs[i];
                var Model = new TJ.ModelJsonHandler.ModelJson();
                Model.ModelName = "Model " + i.ToString();
                Model.ModelObjects = new List<TJ.ModelJsonHandler.ObjectHeader>();

                //Tricky models have one root object, the rest are children of it. OG models are a flat list, each
                //with an optional transform relative to the model, so they go under an identity root. If the first
                //one has a transform an empty root is added so the transforms don't stack.
                bool EmptyRoot = OGPrefab.models.Count > 0 && OGPrefab.models[0].matrixData != null;
                if (EmptyRoot)
                {
                    var Root = new TJ.ModelJsonHandler.ObjectHeader();
                    Root.ObjectName = "Root";
                    Root.ParentID = -1;
                    Root.Flags = 0; //No mesh data, the build only writes object data when there is some
                    Root.MeshData = new List<TJ.ModelJsonHandler.MeshHeader>();
                    Model.ModelObjects.Add(Root);
                }

                for (int j = 0; j < OGPrefab.models.Count; j++)
                {
                    var OGObject = OGPrefab.models[j];
                    var Object = new TJ.ModelJsonHandler.ObjectHeader();

                    Object.ObjectName = "Object " + j.ToString();
                    Object.ParentID = Model.ModelObjects.Count == 0 ? -1 : 0;
                    Object.Flags = OGObject.U12; //0/1 like Tricky's object flags, in about the same split

                    if (OGObject.matrixData != null)
                    {
                        Object.IncludeMatrix = true;
                        Object.Position = OGObject.matrixData.Value.Location;
                        Object.Rotation = OGObject.matrixData.Value.Rotation;
                        Object.Scale = OGObject.matrixData.Value.Scale;
                    }

                    Object.MeshData = new List<TJ.ModelJsonHandler.MeshHeader>();
                    var Mesh = new TJ.ModelJsonHandler.MeshHeader();
                    Mesh.MeshPath = OGObject.MeshPath;
                    Mesh.MaterialID = OGObject.MaterialID;
                    Object.MeshData.Add(Mesh);

                    Model.ModelObjects.Add(Object);
                }

                TrickyModels.Models.Add(Model);
            }

            return TrickyModels;
        }
        #endregion

        #region Instances
        static TJ.InstanceJsonHandler ConvertInstances(string TempPathOG, List<WDFHandler.Instance> OGInstances, TJ.SSFJsonHandler TrickySSF)
        {
            var OGInstanceJson = OJ.InstanceJsonHandler.Load(TempPathOG + "/Instances.json");
            var TrickyInstances = new TJ.InstanceJsonHandler();
            TrickyInstances.Instances = new List<TJ.InstanceJsonHandler.InstanceJson>();

            for (int i = 0; i < OGInstanceJson.Instances.Count; i++)
            {
                var OGInstance = OGInstanceJson.Instances[i];
                var RawInstance = OGInstances[i];
                var Instance = new TJ.InstanceJsonHandler.InstanceJson();

                Instance.InstanceName = OGInstance.Name;

                Instance.Location = OGInstance.Location;
                Instance.Rotation = OGInstance.Rotation;
                Instance.Scale = OGInstance.Scale;

                Instance.LightColour1 = OGInstance.LightColour1;
                Instance.LightColour2 = OGInstance.LightColour2;
                Instance.LightColour3 = OGInstance.LightColour3;
                Instance.AmbentLightColour = OGInstance.AmbentLightColour;

                Instance.LightVector1 = OGInstance.LightVector1;
                Instance.LightVector2 = OGInstance.LightVector2;
                Instance.LightVector3 = OGInstance.LightVector3;
                Instance.AmbentLightVector = OGInstance.AmbentLightVector;

                Instance.ModelID = OGInstance.PrefabID;
                Instance.PrevInstance = -1;
                Instance.NextInstance = -1;
                Instance.LTGState = 0;
                Instance.Hash = (int)Tricky.MapHandler.bxStringHash(Instance.InstanceName ?? i.ToString());
                Instance.IncludeSound = false;

                //OG's first float holds what Tricky has as the collision mass (1E+30 / 0) and U12 what Tricky has
                //as the bounce (0.5 / 0.6). The old converter had these the other way round, and a mass of 0 is
                //pass-through
                Instance.CollisionResponseMass = OGInstance.PlayerBounceValue;
                Instance.PlayerBounceAmmount = OGInstance.U12;
                Instance.U2 = 0;
                Instance.U8 = 0;

                Instance.Visable = OGInstance.Visable;
                Instance.PlayerCollision = OGInstance.PlayerCollision;
                Instance.PlayerBounce = OGInstance.PlayerBounce;
                Instance.Unknown241 = (RawInstance.BitFlags & (1 << 12)) != 0;

                //U13 is two shorts: the low one is the effect slot (never past the slot count), the high one the
                //instance's surface type (-1 for none, as in Tricky)
                short EffectSlot = (short)(OGInstance.U13 & 0xFFFF);
                short Surface = (short)((OGInstance.U13 >> 16) & 0xFFFF);
                Instance.SurfaceType = Surface == -1 ? -1 : ConvertSurfaceType(Surface);
                Instance.EffectSlotIndex = EffectSlot;

                //Tricky sets this on exactly the instances whose effect slot has a UV scroll (OG has no such bit)
                Instance.UVScroll = SlotHasProperty(TrickySSF, EffectSlot, 10);

                Instance.CollsionMode = OGInstance.CollsionMode;
                Instance.CollsionModelPaths = OGInstance.CollsionModelPaths;
                Instance.PhysicsIndex = OGInstance.PhysicsIndex;

                TrickyInstances.Instances.Add(Instance);
            }

            return TrickyInstances;
        }
        #endregion

        static bool SlotHasProperty(TJ.SSFJsonHandler SSF, int SlotIndex, int SubType)
        {
            if (SlotIndex < 0 || SlotIndex >= SSF.EffectSlots.Count)
            {
                return false;
            }

            var Slot = SSF.EffectSlots[SlotIndex];
            int[] Headers = { Slot.PersistantEffectSlot, Slot.CollisionEffectSlot, Slot.Slot3, Slot.Slot4, Slot.EffectTriggerSlot, Slot.Slot6, Slot.Slot7 };
            foreach (int Header in Headers)
            {
                if (Header < 0 || Header >= SSF.EffectHeaders.Count)
                {
                    continue;
                }
                foreach (var Effect in SSF.EffectHeaders[Header].Effects)
                {
                    if (Effect.MainType == 0 && Effect.type0 != null && Effect.type0.Value.SubType == SubType)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        #region AIP
        //OG race line event numbers, matched by where they sit and what they hold
        static int? ConvertRaceEvent(int OGType)
        {
            switch (OGType)
            {
                case 10: return 9;      //Finish line, always at the line's DistanceToFinish
                case 12: return 11;     //Checkpoint with a time bonus (60, 80, 100...). Tricky's 12 is Lap, which ends races early
                case 11: return 11;     //Checkpoint without a bonus
                case 9: return 8;       //Same span (about 1580) as Tricky's 8
                case 19: return 300;    //Reselect path, zero length and value
                default: return null;   //No match found, dropped
            }
        }

        static int? ConvertAIEvent(int OGType)
        {
            switch (OGType)
            {
                case 12:
                case 13:
                case 14: return 100;    //Jump, values are speed << 2 | trick flags
                case 16: return 101;    //Cruise speed in km/h
                case 19: return 300;    //Reselect path
                default: return null;   //No match found, dropped
            }
        }

        static List<TJ.AIPSOPJsonHandler.PathEvent> ConvertEvents(List<OJ.AIPJsonHandler.PathEvent> OGEvents, bool RaceLine)
        {
            var Events = new List<TJ.AIPSOPJsonHandler.PathEvent>();
            for (int i = 0; i < OGEvents.Count; i++)
            {
                int? Type = RaceLine ? ConvertRaceEvent(OGEvents[i].EventType) : ConvertAIEvent(OGEvents[i].EventType);
                if (Type == null)
                {
                    continue;
                }

                var Event = new TJ.AIPSOPJsonHandler.PathEvent();
                Event.EventType = Type.Value;
                Event.EventValue = OGEvents[i].EventValue;
                Event.EventStart = OGEvents[i].EventStart;
                Event.EventEnd = OGEvents[i].EventEnd;
                Events.Add(Event);
            }
            return Events;
        }

        static TJ.AIPSOPJsonHandler ConvertAIP(string TempPathOG)
        {
            var OGAIP = OJ.AIPJsonHandler.Load(TempPathOG + "/AIP.json");
            var TrickyAIP = new TJ.AIPSOPJsonHandler();

            //OG has 8 start positions, Tricky races have 6 riders
            TrickyAIP.StartPosList = OGAIP.StartPosList.Take(6).ToList();

            for (int i = 0; i < OGAIP.AIPath.Count; i++)
            {
                var Path = new TJ.AIPSOPJsonHandler.PathA();
                Path.Name = "AI Path " + i;
                Path.Rating = 50;
                Path.Respawnable = true;
                Path.PathPos = OGAIP.AIPath[i].PathPos;
                Path.PathPoints = OGAIP.AIPath[i].PathPoints;
                Path.PathEvents = ConvertEvents(OGAIP.AIPath[i].PathEvents, false);
                TrickyAIP.AIPaths.Add(Path);
            }

            for (int i = 0; i < OGAIP.RaceLine.Count; i++)
            {
                var Path = new TJ.AIPSOPJsonHandler.PathB();
                Path.Name = "Race Line " + i;
                Path.DistanceToFinish = OGAIP.RaceLine[i].U0; //Same meaning in both, checked against the path lengths
                Path.PathPos = OGAIP.RaceLine[i].PathPos;
                Path.PathPoints = OGAIP.RaceLine[i].PathPoints;
                Path.PathEvents = ConvertEvents(OGAIP.RaceLine[i].PathEvents, true);
                TrickyAIP.RaceLines.Add(Path);
            }

            return TrickyAIP;
        }
        #endregion

        #region Lights
        static TJ.LightJsonHandler ConvertLights(string TempPathOG, TJ.PatchesJsonHandler Patches, TJ.InstanceJsonHandler Instances)
        {
            var OGLights = OJ.LightsJsonHandler.Load(TempPathOG + "/Lights.json");
            var TrickyLights = new TJ.LightJsonHandler();
            TrickyLights.Lights = new List<TJ.LightJsonHandler.LightJson>();

            //OG ambient and directional lights have +-1E+22 bounds, Tricky's are the level's
            GetLevelBounds(Patches, Instances, out Vector3 LevelMin, out Vector3 LevelMax);

            for (int i = 0; i < OGLights.Lights.Count; i++)
            {
                var OGLight = OGLights.Lights[i];
                var Light = new TJ.LightJsonHandler.LightJson();

                Light.LightName = OGLight.LightName;
                Light.Type = OGLight.U0;
                Light.SpriteRes = 0;
                Light.Brightness = 1; //OG colours already have the brightness in them, Tricky's are always 1
                Light.UnknownInt1 = 0;
                Light.Colour = new float[] { OGLight.U3, OGLight.U4, OGLight.U5 };
                Light.Direction = new float[] { OGLight.U6, OGLight.U7, OGLight.U8 };
                Light.Position = new float[] { OGLight.U9, OGLight.U10, OGLight.U11 };
                Light.LowestXYZ = ClampBounds(new Vector3(OGLight.U12, OGLight.U13, OGLight.U14), LevelMin, LevelMax);
                Light.HighestXYZ = ClampBounds(new Vector3(OGLight.U15, OGLight.U16, OGLight.U17), LevelMin, LevelMax);
                Light.OuterConeCosine = OGLight.U0 == 1 ? OGLight.U18 : 0; //Spots only, the others are 0 in Tricky
                Light.UnknownInt2 = OGLight.U19;
                Light.UnknownFloat3 = OGLight.U0 == 1 ? OGLight.U20 : 2; //Tricky's non spot lights all have 2
                Light.UnknownInt3 = 0;
                Light.Hash = (int)Tricky.MapHandler.bxStringHash(Light.LightName);

                TrickyLights.Lights.Add(Light);
            }

            return TrickyLights;
        }

        static void GetLevelBounds(TJ.PatchesJsonHandler Patches, TJ.InstanceJsonHandler Instances, out Vector3 Min, out Vector3 Max)
        {
            Min = new Vector3(float.MaxValue);
            Max = new Vector3(float.MinValue);
            for (int i = 0; i < Patches.Patches.Count; i++)
            {
                for (int a = 0; a < Patches.Patches[i].Points.GetLength(0); a++)
                {
                    var Point = new Vector3(Patches.Patches[i].Points[a, 0], Patches.Patches[i].Points[a, 1], Patches.Patches[i].Points[a, 2]);
                    Min = Vector3.Min(Min, Point);
                    Max = Vector3.Max(Max, Point);
                }
            }
            for (int i = 0; i < Instances.Instances.Count; i++)
            {
                var Point = ArrayConv.ArrayToVector3(Instances.Instances[i].Location);
                Min = Vector3.Min(Min, Point);
                Max = Vector3.Max(Max, Point);
            }
            if (Min.X > Max.X)
            {
                Min = Vector3.Zero;
                Max = Vector3.Zero;
            }
        }

        static float[] ClampBounds(Vector3 Value, Vector3 Min, Vector3 Max)
        {
            return new float[]
            {
                Math.Abs(Value.X) > 1E+10f ? (Value.X < 0 ? Min.X : Max.X) : Value.X,
                Math.Abs(Value.Y) > 1E+10f ? (Value.Y < 0 ? Min.Y : Max.Y) : Value.Y,
                Math.Abs(Value.Z) > 1E+10f ? (Value.Z < 0 ? Min.Z : Max.Z) : Value.Z,
            };
        }
        #endregion

        #region Effects
        static TJ.SSFJsonHandler ConvertEffects(string LoadPath, Dictionary<(int, int), int> InstanceLookup, int SplineCount)
        {
            var TrickySSF = new TJ.SSFJsonHandler();
            int EffectsConverted = 0;
            var EffectsDropped = new Dictionary<string, int>();

            WFXHandler wfxHandler = new WFXHandler();
            wfxHandler.Load(LoadPath + ".wfx");
            byte[] Data = File.ReadAllBytes(LoadPath + ".wfx");

            //Effect slots are the same 7 entries in both games
            for (int i = 0; i < wfxHandler.EffectSlots.Count; i++)
            {
                var Slot = new TJ.SSFJsonHandler.EffectSlotJson();
                Slot.EffectSlotName = "Effect Slot " + i;
                Slot.PersistantEffectSlot = wfxHandler.EffectSlots[i].Slot1;
                Slot.CollisionEffectSlot = wfxHandler.EffectSlots[i].Slot2;
                Slot.Slot3 = wfxHandler.EffectSlots[i].Slot3;
                Slot.Slot4 = wfxHandler.EffectSlots[i].Slot4;
                Slot.EffectTriggerSlot = wfxHandler.EffectSlots[i].Slot5;
                Slot.Slot6 = wfxHandler.EffectSlots[i].Slot6;
                Slot.Slot7 = wfxHandler.EffectSlots[i].Slot7;
                TrickySSF.EffectSlots.Add(Slot);
            }

            //OG UStruct1/UStruct3 is Tricky's physics header and data, field for field
            for (int i = 0; i < wfxHandler.uStruct1s.Count; i++)
            {
                var Header = new TJ.SSFJsonHandler.PhysicsHeader();
                Header.PhysicsName = "Physics " + i;
                Header.PhysicsDatas = new List<TJ.SSFJsonHandler.PhysicsData>();

                for (int a = 0; a < wfxHandler.uStruct1s[i].uStruct3s.Count; a++)
                {
                    var OGData = wfxHandler.uStruct1s[i].uStruct3s[a];
                    var PhysicsData = new TJ.SSFJsonHandler.PhysicsData();

                    PhysicsData.OccupancyMaskEncoding = OGData.U2;
                    PhysicsData.Center = new float[] { BitConverter.Int32BitsToSingle(OGData.U4), OGData.U5, OGData.U6 };
                    PhysicsData.UFloat3 = OGData.U7;
                    PhysicsData.UFloat4 = OGData.U8;
                    PhysicsData.UFloat5 = OGData.U9;
                    PhysicsData.InertiaM11 = OGData.U10;
                    PhysicsData.InertiaM12 = OGData.U11;
                    PhysicsData.InertiaM13 = OGData.U12;
                    PhysicsData.InertiaM21 = OGData.U13;
                    PhysicsData.InertiaM22 = OGData.U14;
                    PhysicsData.InertiaM23 = OGData.U15;
                    PhysicsData.InertiaM31 = OGData.U16;
                    PhysicsData.InertiaM32 = OGData.U17;
                    PhysicsData.InertiaM33 = OGData.U18;
                    PhysicsData.InverseInertiaM11 = OGData.U19;
                    PhysicsData.InverseInertiaM12 = OGData.U20;
                    PhysicsData.InverseInertiaM13 = OGData.U21;
                    PhysicsData.InverseInertiaM21 = OGData.U22;
                    PhysicsData.InverseInertiaM22 = OGData.U23;
                    PhysicsData.InverseInertiaM23 = OGData.U24;
                    PhysicsData.InverseInertiaM31 = OGData.U25;
                    PhysicsData.InverseInertiaM32 = OGData.U26;
                    PhysicsData.InverseInertiaM33 = OGData.U27;

                    PhysicsData.OccupancyLevels = new List<TJ.SSFJsonHandler.OccupancyLevel>();
                    for (int b = 0; b < OGData.struct4s.Count; b++)
                    {
                        var Level = new TJ.SSFJsonHandler.OccupancyLevel();
                        Level.SphereRadius = OGData.struct4s[b].U0;
                        Level.ChildOffset = OGData.struct4s[b].U1;
                        Level.MaskStride = OGData.struct4s[b].U2;
                        PhysicsData.OccupancyLevels.Add(Level);
                    }
                    PhysicsData.OccupancyMasks = OGData.UByteData;

                    Header.PhysicsDatas.Add(PhysicsData);
                }

                TrickySSF.PhysicsHeaders.Add(Header);
            }

            //Effect chains. Each OG record is turned into Tricky's layout and read back with Tricky's own effect
            //reader, so anything that doesn't come out the right size is dropped instead of written broken
            SFHandler sfHandler = new SFHandler();
            for (int i = 0; i < wfxHandler.EffectHeaders.Count; i++)
            {
                var Header = new TJ.SSFJsonHandler.EffectHeaderStruct();
                Header.EffectName = "Effect " + i;
                Header.Effects = new List<TJ.SSFJsonHandler.Effect>();

                long Pos = wfxHandler.EffectHeaderOffset + wfxHandler.EffectHeaderCount * 8 + wfxHandler.EffectHeaders[i].Offset;
                for (int a = 0; a < wfxHandler.EffectHeaders[i].Count; a++)
                {
                    int MainType = BitConverter.ToUInt16(Data, (int)Pos);
                    int Size = BitConverter.ToUInt16(Data, (int)Pos + 2);
                    int[] Words = new int[(Size - 4) / 4];
                    Buffer.BlockCopy(Data, (int)Pos + 4, Words, 0, Words.Length * 4);
                    Pos += Size;

                    string Key = MainType <= 1 && Words.Length > 0 ? MainType + "." + Words[0] : MainType.ToString();
                    if (!ConvertEffect(MainType, Words, InstanceLookup, SplineCount, out int TrickyType, out int[] TrickyWords))
                    {
                        EffectsDropped[Key] = EffectsDropped.GetValueOrDefault(Key) + 1;
                        continue;
                    }

                    var Effect = ReadTrickyEffect(sfHandler, TrickyType, TrickyWords);
                    if (Effect == null)
                    {
                        EffectsDropped[Key + " (size)"] = EffectsDropped.GetValueOrDefault(Key + " (size)") + 1;
                        continue;
                    }

                    Header.Effects.Add(TJ.SSFJsonHandler.EffectToJSON(Effect.Value));
                    EffectsConverted++;
                }

                TrickySSF.EffectHeaders.Add(Header);
            }

            Console.WriteLine("Effects Converted: " + EffectsConverted);
            foreach (var Dropped in EffectsDropped.OrderBy(d => d.Key))
            {
                Console.WriteLine("Effects Dropped: " + Dropped.Key + " x" + Dropped.Value);
            }

            return TrickySSF;
        }

        static SFHandler.Effect? ReadTrickyEffect(SFHandler sfHandler, int MainType, int[] Words)
        {
            using MemoryStream stream = new MemoryStream();
            StreamUtil.WriteInt32(stream, MainType);
            StreamUtil.WriteInt32(stream, 8 + Words.Length * 4);
            for (int i = 0; i < Words.Length; i++)
            {
                StreamUtil.WriteInt32(stream, Words[i]);
            }
            stream.Position = 0;

            var Effect = sfHandler.LoadEffectsData(stream);
            if (Effect == null || stream.Position != stream.Length || Effect.Value.UnknownPayload != null)
            {
                return null;
            }
            return Effect;
        }

        static int FloatBits(float Value)
        {
            return BitConverter.SingleToInt32Bits(Value);
        }

        static float WordFloat(int Value)
        {
            return BitConverter.Int32BitsToSingle(Value);
        }

        //OG main types are Tricky's minus one from 1 up (Tricky added a type 1). The payloads match except where
        //noted. Returns false to drop the effect.
        static bool ConvertEffect(int MainType, int[] Words, Dictionary<(int, int), int> InstanceLookup, int SplineCount, out int TrickyType, out int[] TrickyWords)
        {
            TrickyType = MainType;
            TrickyWords = Words;

            switch (MainType)
            {
                case 0:
                    return ConvertProperty(Words, out TrickyWords);
                case 1:
                    //Emitters, Tricky main type 2. 0 Emitter and 1 SplinePath match, 2 doesn't (12 words vs 51)
                    TrickyType = 2;
                    if (Words[0] == 1 && Words.Length > 1)
                    {
                        //OG packs the spline index into the high short (the low one is always -1)
                        int Spline = (short)((Words[1] >> 16) & 0xFFFF);
                        if (Spline < 0 || Spline >= SplineCount)
                        {
                            return false;
                        }
                        TrickyWords = (int[])Words.Clone();
                        TrickyWords[1] = Spline;
                        return true;
                    }
                    return Words[0] == 0;
                case 2: //Command
                case 3: //Wait
                case 4: //Gate
                case 8: //Command
                case 12: //Reset value
                case 13: //Multiplier
                case 16: //Speed boost
                case 17: //Trick boost
                    TrickyType = MainType + 1;
                    return true;
                case 6:
                    //Run an effect on an instance. OG points at the instance by grid ID and index in that grid
                    TrickyType = 7;
                    if (Words.Length != 3 || !InstanceLookup.TryGetValue((Words[0], Words[1]), out int Instance))
                    {
                        return false;
                    }
                    TrickyWords = new int[] { Instance, Words[2] };
                    return true;
                default:
                    //7 Sound: OG sound indices don't point at Tricky's sounds
                    //9: Tricky's 10 is stubbed
                    return false;
            }
        }

        static bool ConvertProperty(int[] Words, out int[] TrickyWords)
        {
            TrickyWords = Words;
            switch (Words[0])
            {
                case 0: //Roller
                case 2: //Debounce
                case 5: //Dead node
                case 6: //Counter
                case 7: //Boost
                case 10: //UV scroll
                case 12: //Fence flex
                case 13: //Flag
                case 14: //Cracked
                case 15: //Lap boost
                    return true;
                case 17:
                    //Crowd box. OG has one value (always 1), Tricky has a mode and the rows and columns. Uses the
                    //most common Tricky values
                    TrickyWords = new int[] { 17, 0, 4, 4 };
                    return true;
                case 18:
                    //Z boost. Tricky adds a snap tolerance on the end, 0 eases all the way in
                    TrickyWords = Words.Append(FloatBits(0)).ToArray();
                    return true;
                case 20:
                    //Mesh anim. Tricky adds a direction scale on the end, always 1 in Tricky
                    TrickyWords = Words.Append(FloatBits(1)).ToArray();
                    return true;
                case 256:
                case 257:
                    //Anim object / delta. OG packs the loop mode (low short) and direction mode (high short) into
                    //one word, Tricky has them as separate ints with the direction mode on the end. Rates are
                    //frames per second in Tricky (30 real time) where OG's are speed multipliers
                    if (Words.Length != 8) return false;
                    TrickyWords = new int[]
                    {
                        Words[0], LoopMode(Words[1]), Words[2], Words[3],
                        FloatBits(WordFloat(Words[4]) * 30), FloatBits(WordFloat(Words[5]) * 30),
                        Words[6], Words[7], DirectionMode(Words[1])
                    };
                    return true;
                case 258:
                    //Anim combo. As above, with the direction mode before the combo window. The high short here
                    //isn't always a direction mode, so anything that isn't one plays forward
                    if (Words.Length != 12) return false;
                    TrickyWords = new int[]
                    {
                        Words[0], LoopMode(Words[1]), Words[2], Words[3],
                        FloatBits(WordFloat(Words[4]) * 30), FloatBits(WordFloat(Words[5]) * 30),
                        Words[6], Words[7], DirectionMode(Words[1]),
                        Words[8], Words[9], FloatBits(WordFloat(Words[10]) * 30), Words[11]
                    };
                    return true;
                default:
                    //11 Texture flip: 4 words vs Tricky's 5 and nothing lines up
                    //16, 19, 21, 22, 259: Tricky has no reader for these
                    return false;
            }
        }

        //Low short of OG's packed anim mode word, the same values as Tricky's SSFAnimLoopMode
        static int LoopMode(int Packed)
        {
            int Mode = (short)(Packed & 0xFFFF);
            return Mode >= 0 && Mode <= 2 ? Mode : 1;
        }

        //High short of OG's packed anim mode word, the same values as Tricky's SSFAnimDirectionMode
        static int DirectionMode(int Packed)
        {
            int Mode = (short)((Packed >> 16) & 0xFFFF);
            return Mode == 3 || Mode == 4 ? Mode : 3;
        }
        #endregion

        #region Skybox
        static void ConvertSkybox(string TempPathOG, string TempPathTricky)
        {
            //OG skybox meshes point at the skybox textures directly, so there is one material per texture
            int TextureCount = Directory.Exists(TempPathTricky + "/Skybox/Textures") ? Directory.GetFiles(TempPathTricky + "/Skybox/Textures", "*.png").Length : 0;
            var SkyMaterials = new TJ.MaterialJsonHandler();
            SkyMaterials.Materials = new List<TJ.MaterialJsonHandler.MaterialsJson>();
            for (int i = 0; i < TextureCount; i++)
            {
                SkyMaterials.Materials.Add(NewMaterial("Material " + i, i.ToString("0000") + ".png", false));
            }
            SkyMaterials.CreateJson(TempPathTricky + "/Skybox/Materials.json", false);

            //Every OG skybox model goes into the one Tricky skybox model
            var OGSkybox = OJ.PrefabJsonHandler.Load(TempPathOG + "/Skybox/Prefabs.json");
            var SkyModels = new TJ.ModelJsonHandler();
            SkyModels.Models = new List<TJ.ModelJsonHandler.ModelJson>();

            var Model = new TJ.ModelJsonHandler.ModelJson();
            Model.ModelName = "Skybox Model 0";
            Model.Unknown3 = 3;
            Model.ModelObjects = new List<TJ.ModelJsonHandler.ObjectHeader>();

            var Object = new TJ.ModelJsonHandler.ObjectHeader();
            Object.ObjectName = "Skybox";
            Object.ParentID = -1;
            Object.Flags = 1;
            Object.MeshData = new List<TJ.ModelJsonHandler.MeshHeader>();
            for (int i = 0; i < OGSkybox.Prefabs.Count; i++)
            {
                for (int a = 0; a < OGSkybox.Prefabs[i].models.Count; a++)
                {
                    var Mesh = new TJ.ModelJsonHandler.MeshHeader();
                    Mesh.MeshPath = OGSkybox.Prefabs[i].models[a].MeshPath;
                    Mesh.MaterialID = OGSkybox.Prefabs[i].models[a].MaterialID;
                    Object.MeshData.Add(Mesh);
                }
            }
            Model.ModelObjects.Add(Object);
            SkyModels.Models.Add(Model);

            SkyModels.CreateJson(TempPathTricky + "/Skybox/Models.json", false);
        }
        #endregion
    }
}
