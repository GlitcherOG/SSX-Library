using SSXLibrary.JsonFiles.Tricky;
using SSXLibrary.Internal.Utilities;
using System.Numerics;
using System.Collections;
using SSXLibrary.EATextureLibrary;
using SSXLibrary.FileHandlers.LevelFiles.Tricky;


namespace SSXLibrary
{
    public class TrickyLevelInterface
    {
        //Exporting Options
        public bool InlineExporting;

        //Standard Importing Options
        public bool PBDGenerate = true;
        public bool SSHGenerate = true;
        public bool LSSHGenerate = true;
        public bool LTGGenerate = true;
        public bool MAPGenerate = true;
        public bool SkyPBDGenerate = true;
        public bool SkySSHGenerate = true;
        public bool ADLGenerate = true;
        public bool SSFGenerate = true;
        public bool AIPGenerate = true;
        public bool SOPGenerate = true;

        //Xbox Options
        public bool BumpGenerate = true;

        public bool Unilightmap;

        public int LTGGenerateMode = 1;
        //0 - Centre
        //1 - Origin

        //PBD JSONS
        public PatchesJsonHandler patchPoints = new PatchesJsonHandler();
        public InstanceJsonHandler instancesJson = new InstanceJsonHandler();
        public ParticleInstanceJsonHandler particleInstanceJson = new ParticleInstanceJsonHandler();
        public MaterialJsonHandler materialJson = new MaterialJsonHandler();
        public LightJsonHandler lightJsonHandler = new LightJsonHandler();
        public SplineJsonHandler splineJsonHandler = new SplineJsonHandler();
        public ModelJsonHandler prefabJsonHandler = new ModelJsonHandler();
        public ParticleModelJsonHandler particleModelJsonHandler = new ParticleModelJsonHandler();
        public CameraJSONHandler cameraJSONHandler = new CameraJSONHandler();
        public SSFJsonHandler ssfJsonHandler = new SSFJsonHandler();

        //Skybox JSON

        public MaterialJsonHandler SkyMaterialJson = new MaterialJsonHandler();
        public ModelJsonHandler SkyPrefabJsonHandler = new ModelJsonHandler();

        ConsoleVersion consoleVersion;

        public void ExtractTrickyLevelFiles(string LoadPath, string ExportPath)
        {
            Console.WriteLine("Loading *BD File");
            //Load PBD
            BDHandler pbdHandler = new BDHandler();
            if (File.Exists(LoadPath + ".pbd"))
            {
                consoleVersion = ConsoleVersion.PS2;
                pbdHandler.LoadPBD(LoadPath + ".pbd");
            }
            else if (File.Exists(LoadPath + ".xbd"))
            {
                consoleVersion = ConsoleVersion.Xbox;
                pbdHandler.LoadPBD(LoadPath + ".xbd");
            }

            Console.WriteLine("Loading ADL File");
            ADLHandler adlHandler = new ADLHandler();
            if (File.Exists(LoadPath + ".adl"))
            {
                adlHandler.Load(LoadPath + ".adl");
            }

            Console.WriteLine("Loading *SF File");
            SFHandler ssfHandler = new SFHandler();
            if (consoleVersion == ConsoleVersion.PS2)
            {
                ssfHandler.Load(LoadPath + ".ssf");
            }
            if(consoleVersion == ConsoleVersion.Xbox)
            {
                ssfHandler.Load(LoadPath + ".xsf");
            }

            //Load Map
            Console.WriteLine("Loading MAP File");
            MapHandler mapHandler = new MapHandler();
            mapHandler.Load(LoadPath + ".map");

            Console.WriteLine("Loading SSH File");
            OldShapeHandler TextureHandler = new OldShapeHandler();
            OldShapeHandler BumpHandler = new OldShapeHandler();
            if (consoleVersion == ConsoleVersion.PS2)
            {
                TextureHandler.LoadShape(LoadPath + ".ssh");
            }
            else if (consoleVersion == ConsoleVersion.Xbox)
            {
                TextureHandler.LoadShape(LoadPath + ".xsh");
                BumpHandler.LoadShape(LoadPath + "_B.xsh");
            }

            Console.WriteLine("Loading LTG File");
            LTGHandler ltgHandler = new LTGHandler();
            ltgHandler.LoadLTG(LoadPath + ".ltg");

            #region PBD JSON DATA
            //Create Patches JSON
            patchPoints = new PatchesJsonHandler();
            for (int i = 0; i < pbdHandler.Patches.Count; i++)
            {
                string patchName = LinkerName(mapHandler.Patchs, i, "Patch");
                Console.WriteLine("Patch: " + (i + 1) + "/" + pbdHandler.Patches.Count + " " + patchName);
                PatchesJsonHandler.PatchJson patch = new PatchesJsonHandler.PatchJson();
                patch.PatchName = patchName;

                patch.LightMapPoint = ArrayConv.Vector4ToArray(pbdHandler.Patches[i].LightMapPoint);

                patch.UVPoints = new float[4, 2];

                patch.UVPoints[0, 0] = pbdHandler.Patches[i].UVPoint1.X;
                patch.UVPoints[0, 1] = pbdHandler.Patches[i].UVPoint1.Y;

                patch.UVPoints[1, 0] = pbdHandler.Patches[i].UVPoint2.X;
                patch.UVPoints[1, 1] = pbdHandler.Patches[i].UVPoint2.Y;

                patch.UVPoints[2, 0] = pbdHandler.Patches[i].UVPoint3.X;
                patch.UVPoints[2, 1] = pbdHandler.Patches[i].UVPoint3.Y;

                patch.UVPoints[3, 0] = pbdHandler.Patches[i].UVPoint4.X;
                patch.UVPoints[3, 1] = pbdHandler.Patches[i].UVPoint4.Y;

                BezierUtil bezierUtil = new BezierUtil();
                bezierUtil.ProcessedPoints[0] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R1C1);
                bezierUtil.ProcessedPoints[1] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R1C2);
                bezierUtil.ProcessedPoints[2] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R1C3);
                bezierUtil.ProcessedPoints[3] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R1C4);
                bezierUtil.ProcessedPoints[4] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R2C1);
                bezierUtil.ProcessedPoints[5] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R2C2);
                bezierUtil.ProcessedPoints[6] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R2C3);
                bezierUtil.ProcessedPoints[7] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R2C4);
                bezierUtil.ProcessedPoints[8] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R3C1);
                bezierUtil.ProcessedPoints[9] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R3C2);
                bezierUtil.ProcessedPoints[10] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R3C3);
                bezierUtil.ProcessedPoints[11] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R3C4);
                bezierUtil.ProcessedPoints[12] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R4C1);
                bezierUtil.ProcessedPoints[13] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R4C2);
                bezierUtil.ProcessedPoints[14] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R4C3);
                bezierUtil.ProcessedPoints[15] = VectorConv.Vector4ToVector3(pbdHandler.Patches[i].R4C4);

                bezierUtil.GenerateRawPoints();

                patch.Points = new float[16, 3];

                for (int a = 0; a < 16; a++)
                {
                    patch.Points = ArrayConv.Vector3ToArray2D(patch.Points, bezierUtil.RawPoints[a], a);
                }

                patch.SurfaceType = pbdHandler.Patches[i].SurfaceType;

                if (pbdHandler.Patches[i].PatchVisablity < 0)
                {
                    patch.TrickOnlyPatch = true;
                }

                string? patchTex = ShapeNameOrNull(TextureHandler, pbdHandler.Patches[i].TextureAssigment, $"patch {i} ({patchName})");
                if (patchTex != null) patch.TexturePath = patchTex + ".png";

                if (pbdHandler.Patches[i].BumpAssigment != -1)
                {
                    string? patchBump = ShapeNameOrNull(BumpHandler, pbdHandler.Patches[i].BumpAssigment, $"patch {i} ({patchName}) bump");
                    if (patchBump != null) patch.BumpPath = patchBump + ".png";
                }

                patch.LightmapID = pbdHandler.Patches[i].LightmapID;

                patchPoints.Patches.Add(patch);
            }
            patchPoints.CreateJson(ExportPath + "/Patches.json", InlineExporting);

            bool[] ADLTest = new bool[adlHandler.HashSounds.Count];

            //Create Instance JSON
            instancesJson = new InstanceJsonHandler();
            for (int i = 0; i < pbdHandler.Instances.Count; i++)
            {
                string instanceName = LinkerName(mapHandler.InternalInstances, i, "Instance");
                Console.WriteLine("Instance: " + (i + 1) + "/" + pbdHandler.Instances.Count + " " + instanceName);

                InstanceJsonHandler.InstanceJson instanceJson = new InstanceJsonHandler.InstanceJson();
                instanceJson.InstanceName = instanceName;

                Vector3 Scale;
                Quaternion Rotation;
                Vector3 Location;

                Matrix4x4.Decompose(pbdHandler.Instances[i].matrix4X4, out Scale, out Rotation, out Location);
                instanceJson.Location = ArrayConv.Vector3ToArray(Location);
                instanceJson.Rotation = ArrayConv.QuaternionToArray(Rotation);
                instanceJson.Scale = ArrayConv.Vector3ToArray(Scale);

                instanceJson.LightVector1 = ArrayConv.Vector4ToArray(pbdHandler.Instances[i].LightVector1);
                instanceJson.LightVector2 = ArrayConv.Vector4ToArray(pbdHandler.Instances[i].LightVector2);
                instanceJson.LightVector3 = ArrayConv.Vector4ToArray(pbdHandler.Instances[i].LightVector3);
                instanceJson.AmbentLightVector = ArrayConv.Vector4ToArray(pbdHandler.Instances[i].AmbentLightVector);

                instanceJson.LightColour1 = ArrayConv.Vector4ToArray(pbdHandler.Instances[i].LightColour1);
                instanceJson.LightColour2 = ArrayConv.Vector4ToArray(pbdHandler.Instances[i].LightColour2);
                instanceJson.LightColour3 = ArrayConv.Vector4ToArray(pbdHandler.Instances[i].LightColour3);
                instanceJson.AmbentLightColour = ArrayConv.Vector4ToArray(pbdHandler.Instances[i].AmbentLightColour);

                instanceJson.ModelID = pbdHandler.Instances[i].ModelID;
                instanceJson.PrevInstance = pbdHandler.Instances[i].PrevInstance;
                instanceJson.NextInstance = pbdHandler.Instances[i].NextInstance;

                instanceJson.UnknownInt26 = pbdHandler.Instances[i].UnknownInt26;
                instanceJson.UnknownInt27 = pbdHandler.Instances[i].UnknownInt27;
                instanceJson.UnknownInt28 = pbdHandler.Instances[i].UnknownInt28;
                //instanceJson.ModelID2 = pbdHandler.Instances[i].ModelID2;
                instanceJson.UnknownInt30 = pbdHandler.Instances[i].UnknownInt30;
                instanceJson.UnknownInt31 = pbdHandler.Instances[i].UnknownInt31;
                instanceJson.UnknownInt32 = pbdHandler.Instances[i].UnknownInt32;

                //Xbox
                instanceJson.LightIndex = pbdHandler.Instances[i].LightIndex;
                instanceJson.LightStrength = pbdHandler.Instances[i].LightStrength;
                instanceJson.UnknownInt35 = pbdHandler.Instances[i].UnknownInt35;
                instanceJson.UnknownInt36 = pbdHandler.Instances[i].UnknownInt36;

                //LTG
                instanceJson.LTGState = ltgHandler.FindIfInstaneState(i);

                //Find Hash
                int FindHash = -1;
                for (int a = 0; a < pbdHandler.hashData.InstanceHash.Count; a++)
                {
                    if (i == pbdHandler.hashData.InstanceHash[a].ObjectUID)
                    {
                        FindHash = pbdHandler.hashData.InstanceHash[a].Hash;
                        instanceJson.Hash = FindHash;
                        break;
                    }
                }

                //ADL
                if (FindHash != -1)
                {
                    for (int a = 0; a < adlHandler.HashSounds.Count; a++)
                    {
                        if (FindHash == adlHandler.HashSounds[a].Hash)
                        {
                            ADLTest[a] = true;

                            instanceJson.IncludeSound = true;
                            var NewSound = new InstanceJsonHandler.SoundData();

                            NewSound.CollisonSound = adlHandler.HashSounds[a].Sound.CollisonSound;
                            NewSound.ExternalSounds = new List<InstanceJsonHandler.ExternalSound>();

                            for (int b = 0; b < adlHandler.HashSounds[a].Sound.ExternalSounds.Count; b++)
                            {
                                var NewExternalSound = new InstanceJsonHandler.ExternalSound();
                                NewExternalSound.EmitterType = adlHandler.HashSounds[a].Sound.ExternalSounds[b].EmitterType;
                                NewExternalSound.SoundIndex = adlHandler.HashSounds[a].Sound.ExternalSounds[b].SoundIndex;
                                NewExternalSound.Offset = ArrayConv.Vector3ToArray(adlHandler.HashSounds[a].Sound.ExternalSounds[b].Offset);
                                NewExternalSound.Radius = adlHandler.HashSounds[a].Sound.ExternalSounds[b].Radius;
                                NewExternalSound.U6 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U6;
                                NewExternalSound.U7 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U7;
                                NewExternalSound.U8 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U8;
                                NewExternalSound.U9 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U9;
                                NewExternalSound.U10 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U10;
                                NewExternalSound.U11 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U11;
                                NewSound.ExternalSounds.Add(NewExternalSound);
                            }
                            instanceJson.Sounds = NewSound;
                            break;
                        }
                    }
                }

                //SSF
                //The .ssf can come up short on a custom course the same way the .map does.
                //Only the gameplay properties are missing - the instance itself is already
                //built from the pbd - so leave them at their defaults and carry on.
                if (consoleVersion == ConsoleVersion.PS2)
                {
                    int StatePos = i < ssfHandler.InstanceState.Count ? ssfHandler.InstanceState[i] : -1;
                    if (StatePos >= 0 && StatePos < ssfHandler.ObjectProperties.Count)
                    {
                        instanceJson.CollisionResponseMass = ssfHandler.ObjectProperties[StatePos].CollisionResponseMass;
                        instanceJson.PlayerBounceAmmount = ssfHandler.ObjectProperties[StatePos].PlayerBounce;
                        instanceJson.U2 = ssfHandler.ObjectProperties[StatePos].U2;

                        //GenerateBitArray

                        byte[] TempBytes = BitConverter.GetBytes(ssfHandler.ObjectProperties[StatePos].BitFlags);

                        BitArray bitArray = new BitArray(TempBytes);

                        instanceJson.Visable = bitArray[0];
                        instanceJson.PlayerCollision = bitArray[5];
                        instanceJson.PlayerBounce = bitArray[7];
                        instanceJson.Unknown241 = bitArray[12];
                        instanceJson.UVScroll = bitArray[13];

                        instanceJson.SurfaceType = ssfHandler.ObjectProperties[StatePos].SurfaceType;
                        instanceJson.CollsionMode = ssfHandler.ObjectProperties[StatePos].CollsionMode;
                        instanceJson.EffectSlotIndex = ssfHandler.ObjectProperties[StatePos].EffectSlotIndex;
                        instanceJson.PhysicsIndex = ssfHandler.ObjectProperties[StatePos].PhysicsIndex;
                        instanceJson.U8 = ssfHandler.ObjectProperties[StatePos].U8;

                        int CollsionPos = ssfHandler.ObjectProperties[StatePos].CollisonModelIndex;
                        if (CollsionPos != -1 && CollsionPos < ssfHandler.CollisonModelPointers.Count && instanceJson.CollsionMode != 3)
                        {
                            instanceJson.CollsionModelPaths = new string[ssfHandler.CollisonModelPointers[CollsionPos].Models.Count];

                            for (int a = 0; a < instanceJson.CollsionModelPaths.Length; a++)
                            {
                                instanceJson.CollsionModelPaths[a] = ssfHandler.CollisonModelPointers[CollsionPos].Models[a].MeshPath;
                            }
                        }
                    }
                }

                instancesJson.Instances.Add(instanceJson);
            }
            instancesJson.CreateJson(ExportPath + "/Instances.json", InlineExporting);

            //Create Particle Instances JSON
            particleInstanceJson = new ParticleInstanceJsonHandler();
            for (int i = 0; i < pbdHandler.particleInstances.Count; i++)
            {
                string particleName = LinkerName(mapHandler.ParticleInstances, i, "ParticleInstance");
                Console.WriteLine("Particle Instance: " + (i + 1) + "/" + pbdHandler.particleInstances.Count + " " + particleName);
                ParticleInstanceJsonHandler.ParticleJson TempParticle = new ParticleInstanceJsonHandler.ParticleJson();
                TempParticle.ParticleName = particleName;

                Vector3 Scale;
                Quaternion Rotation;
                Vector3 Location;

                Matrix4x4.Decompose(pbdHandler.particleInstances[i].matrix4X4, out Scale, out Rotation, out Location);
                TempParticle.Location = ArrayConv.Vector3ToArray(Location);
                TempParticle.Rotation = ArrayConv.QuaternionToArray(Rotation);
                TempParticle.Scale = ArrayConv.Vector3ToArray(Scale);

                TempParticle.ParticleModelIndex = pbdHandler.particleInstances[i].ParticleModelIndex;
                TempParticle.LowestXYZ = ArrayConv.Vector3ToArray(pbdHandler.particleInstances[i].LowestXYZ);
                TempParticle.HighestXYZ = ArrayConv.Vector3ToArray(pbdHandler.particleInstances[i].HighestXYZ);
                TempParticle.UnknownInt8 = pbdHandler.particleInstances[i].UnknownInt8;
                TempParticle.UnknownInt9 = pbdHandler.particleInstances[i].UnknownInt9;
                TempParticle.UnknownInt10 = pbdHandler.particleInstances[i].UnknownInt10;
                TempParticle.UnknownInt11 = pbdHandler.particleInstances[i].UnknownInt11;
                TempParticle.UnknownInt12 = pbdHandler.particleInstances[i].UnknownInt12;
                particleInstanceJson.Particles.Add(TempParticle);
            }
            particleInstanceJson.CreateJson(ExportPath + "/ParticleInstances.json", InlineExporting);

            //Create Material Json
            materialJson = new MaterialJsonHandler();
            for (int i = 0; i < pbdHandler.materials.Count; i++)
            {
                string materialName = LinkerName(mapHandler.Materials, i, "Material");
                Console.WriteLine("Material: " + (i + 1) + "/" + pbdHandler.materials.Count + " " + materialName);
                MaterialJsonHandler.MaterialsJson TempMaterial = new MaterialJsonHandler.MaterialsJson();
                TempMaterial.MaterialName = materialName;

                if (pbdHandler.materials[i].TextureID != -1)
                {
                    string? matTex = ShapeNameOrNull(TextureHandler, pbdHandler.materials[i].TextureID, $"material {i} ({mapHandler.Materials[i].Name})");
                    if (matTex != null) TempMaterial.TexturePath = matTex + ".png";
                }
                TempMaterial.UnknownInt2 = pbdHandler.materials[i].UnknownInt2;
                TempMaterial.UnknownInt3 = pbdHandler.materials[i].UnknownInt3;
                TempMaterial.UnknownFloat1 = pbdHandler.materials[i].UnknownFloat1;
                TempMaterial.UnknownFloat2 = pbdHandler.materials[i].UnknownFloat2;
                TempMaterial.UnknownFloat3 = pbdHandler.materials[i].UnknownFloat3;
                TempMaterial.UnknownFloat4 = pbdHandler.materials[i].UnknownFloat4;
                TempMaterial.UnknownInt8 = pbdHandler.materials[i].UnknownInt8;
                TempMaterial.UnknownFloat5 = pbdHandler.materials[i].UnknownFloat5;
                TempMaterial.UnknownFloat6 = pbdHandler.materials[i].UnknownFloat6;
                TempMaterial.UnknownFloat7 = pbdHandler.materials[i].UnknownFloat7;
                TempMaterial.UnknownFloat8 = pbdHandler.materials[i].UnknownFloat8;
                TempMaterial.UnknownInt13 = pbdHandler.materials[i].UnknownInt13;
                TempMaterial.UnknownInt14 = pbdHandler.materials[i].UnknownInt14;
                TempMaterial.UnknownInt15 = pbdHandler.materials[i].UnknownInt15;
                TempMaterial.UnknownInt16 = pbdHandler.materials[i].UnknownInt16;
                TempMaterial.UnknownInt17 = pbdHandler.materials[i].UnknownInt17;
                TempMaterial.AppearanceFlags = pbdHandler.materials[i].AppearanceFlags;

                TempMaterial.TextureFlipbook = new List<string>();
                if (pbdHandler.materials[i].TextureFlipbookID != -1)
                {
                    for (int a = 0; a < pbdHandler.textureFlipbooks[pbdHandler.materials[i].TextureFlipbookID].ImagePositions.Count; a++)
                    {
                        string? flipTex = ShapeNameOrNull(TextureHandler, pbdHandler.textureFlipbooks[pbdHandler.materials[i].TextureFlipbookID].ImagePositions[a], $"material {i} flipbook frame {a}");
                        if (flipTex != null) TempMaterial.TextureFlipbook.Add(flipTex + ".png");
                    }
                }
                TempMaterial.UnknownInt20 = pbdHandler.materials[i].UnknownInt20;
                materialJson.Materials.Add(TempMaterial);
            }
            materialJson.CreateJson(ExportPath + "/Materials.json", InlineExporting);

            //Create Lights Json
            lightJsonHandler = new LightJsonHandler();
            for (int i = 0; i < pbdHandler.lights.Count; i++)
            {
                string lightName = LinkerName(mapHandler.Lights, i, "Light");
                Console.WriteLine("Light: " + (i + 1) + "/" + pbdHandler.lights.Count + " " + lightName);

                LightJsonHandler.LightJson TempLight = new LightJsonHandler.LightJson();
                TempLight.LightName = lightName;

                TempLight.Type = pbdHandler.lights[i].Type;
                TempLight.SpriteRes = pbdHandler.lights[i].spriteRes;
                TempLight.Brightness = pbdHandler.lights[i].Brightness;
                TempLight.UnknownInt1 = pbdHandler.lights[i].UnknownInt1;
                TempLight.Colour = ArrayConv.Vector3ToArray(pbdHandler.lights[i].Colour);
                TempLight.Direction = ArrayConv.Vector3ToArray(pbdHandler.lights[i].Direction);
                TempLight.Position = ArrayConv.Vector3ToArray(pbdHandler.lights[i].Position);
                TempLight.LowestXYZ = ArrayConv.Vector3ToArray(pbdHandler.lights[i].LowestXYZ);
                TempLight.HighestXYZ = ArrayConv.Vector3ToArray(pbdHandler.lights[i].HighestXYZ);
                TempLight.OuterConeCosine = pbdHandler.lights[i].OuterConeCosine;
                TempLight.UnknownInt2 = pbdHandler.lights[i].UnknownInt2;
                TempLight.UnknownFloat3 = pbdHandler.lights[i].UnknownFloat3;
                TempLight.UnknownInt3 = pbdHandler.lights[i].UnknownInt3;

                int FindHash = -1;
                for (int a = 0; a < pbdHandler.hashData.LightsHash.Count; a++)
                {
                    if (i == pbdHandler.hashData.LightsHash[a].ObjectUID)
                    {
                        FindHash = pbdHandler.hashData.LightsHash[a].Hash;
                        TempLight.Hash = FindHash;
                        break;
                    }
                }

                //if (FindHash != -1)
                //{
                //    for (int a = 0; a < adlHandler.HashSounds.Count; a++)
                //    {
                //        if (FindHash == adlHandler.HashSounds[a].Hash)
                //        {
                //            ADLTest[a] = true;

                //            TempLight.IncludeSound = true;
                //            var NewSound = new LightJsonHandler.SoundData();

                //            NewSound.CollisonSound = adlHandler.HashSounds[a].Sound.CollisonSound;
                //            NewSound.ExternalSounds = new List<LightJsonHandler.ExternalSound>();

                //            for (int b = 0; b < adlHandler.HashSounds[a].Sound.ExternalSounds.Count; b++)
                //            {
                //                var NewExternalSound = new LightJsonHandler.ExternalSound();
                //                NewExternalSound.U0 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U0;
                //                NewExternalSound.SoundIndex = adlHandler.HashSounds[a].Sound.ExternalSounds[b].SoundIndex;
                //                NewExternalSound.U2 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U2;
                //                NewExternalSound.U3 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U3;
                //                NewExternalSound.U4 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U4;
                //                NewExternalSound.U5 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U5;
                //                NewExternalSound.U6 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U6;
                //                NewSound.ExternalSounds.Add(NewExternalSound);
                //            }
                //            TempLight.Sounds = NewSound;
                //            break;
                //        }
                //    }
                //}

                lightJsonHandler.Lights.Add(TempLight);

            }
            lightJsonHandler.CreateJson(ExportPath + "/Lights.json", InlineExporting);


            //Create Spline Json
            splineJsonHandler = new SplineJsonHandler();
            for (int i = 0; i < pbdHandler.splines.Count; i++)
            {
                string splineName = LinkerName(mapHandler.Splines, i, "Spline");
                Console.WriteLine("Spline: " + (i + 1) + "/" + pbdHandler.splines.Count + " " + splineName);

                SplineJsonHandler.SplineJson TempSpline = new SplineJsonHandler.SplineJson();
                TempSpline.SplineName = splineName;

                if (consoleVersion == ConsoleVersion.PS2)
                {
                    if (i < ssfHandler.Splines.Count)
                    {
                        TempSpline.U0 = ssfHandler.Splines[i].U1;
                        TempSpline.RailFlags = ssfHandler.Splines[i].RailFlags;
                        TempSpline.SplineStyle = ssfHandler.Splines[i].SplineStyle;
                    }
                }

                TempSpline.Segments = new List<SplineJsonHandler.SegmentJson>();

                for (int a = pbdHandler.splines[i].SplineSegmentPosition; a < pbdHandler.splines[i].SplineSegmentPosition + pbdHandler.splines[i].SplineSegmentCount; a++)
                {
                    SplineJsonHandler.SegmentJson segmentJson = new SplineJsonHandler.SegmentJson();

                    BezierUtil bezierUtil = new BezierUtil();
                    bezierUtil.ProcessedPoints[0] = VectorConv.Vector4ToVector3(pbdHandler.splinesSegments[a].ControlPoint);
                    bezierUtil.ProcessedPoints[1] = VectorConv.Vector4ToVector3(pbdHandler.splinesSegments[a].Point2);
                    bezierUtil.ProcessedPoints[2] = VectorConv.Vector4ToVector3(pbdHandler.splinesSegments[a].Point3);
                    bezierUtil.ProcessedPoints[3] = VectorConv.Vector4ToVector3(pbdHandler.splinesSegments[a].Point4);

                    bezierUtil.GenerateRawPoints();

                    segmentJson.Points = new float[4, 3];

                    for (int b = 0; b < 4; b++)
                    {
                        segmentJson.Points = ArrayConv.Vector3ToArray2D(segmentJson.Points, bezierUtil.RawPoints[b], b);
                    }

                    //segmentJson.U0 = pbdHandler.splinesSegments[a].Coefficient1;
                    //segmentJson.U1 = pbdHandler.splinesSegments[a].Coefficient2;
                    //segmentJson.U2 = pbdHandler.splinesSegments[a].Coefficient3;
                    //segmentJson.U3 = pbdHandler.splinesSegments[a].Coefficient4;

                    TempSpline.Segments.Add(segmentJson);
                }

                splineJsonHandler.Splines.Add(TempSpline);
            }
            splineJsonHandler.CreateJson(ExportPath + "/Splines.json", InlineExporting);

            //Create Model Json
            prefabJsonHandler = new ModelJsonHandler();
            for (int i = 0; i < pbdHandler.modelData.Count; i++)
            {
                string modelName = LinkerName(mapHandler.Models, i, "Model");
                Console.WriteLine("Model: " + (i + 1) + "/" + pbdHandler.modelData.Count + " " + modelName);
                ModelJsonHandler.ModelJson TempModel = new ModelJsonHandler.ModelJson();
                TempModel.ModelName = modelName;
                TempModel.Unknown3 = pbdHandler.modelData[i].Unknown3;
                TempModel.AnimTime = pbdHandler.modelData[i].AnimTime;
                TempModel.ModelObjects = new();

                for (int a = 0; a < pbdHandler.modelData[i].ModelObjects.Count; a++)
                {
                    var TempPrefabObject = new ModelJsonHandler.ObjectHeader();

                    TempPrefabObject.ObjectName = "Model Object " + a.ToString();

                    TempPrefabObject.ParentID = pbdHandler.modelData[i].ModelObjects[a].ParentID;
                    TempPrefabObject.Flags = pbdHandler.modelData[i].ModelObjects[a].objectData.Flags;

                    TempPrefabObject.MeshData = new List<ModelJsonHandler.MeshHeader>();
                    if (pbdHandler.modelData[i].ModelObjects[a].objectData.MeshOffsets != null)
                    {
                        for (int b = 0; b < pbdHandler.modelData[i].ModelObjects[a].objectData.MeshOffsets.Count; b++)
                        {
                            var TempMeshHeader = new ModelJsonHandler.MeshHeader();

                            TempMeshHeader.MeshPath = pbdHandler.modelData[i].ModelObjects[a].objectData.MeshOffsets[b].MeshID + ".obj";
                            TempMeshHeader.MaterialID = pbdHandler.materialBlocks[pbdHandler.modelData[i].MaterialBlockID].ints[pbdHandler.modelData[i].ModelObjects[a].objectData.MeshOffsets[b].MaterialBlockPos];

                            TempPrefabObject.MeshData.Add(TempMeshHeader);
                        }
                    }

                    if (pbdHandler.modelData[i].ModelObjects[a].IncludeMatrix)
                    {
                        TempPrefabObject.IncludeMatrix = true;
                        Vector3 Scale;
                        Quaternion Rotation;
                        Vector3 Location;

                        Matrix4x4.Decompose(pbdHandler.modelData[i].ModelObjects[a].matrix4X4, out Scale, out Rotation, out Location);

                        TempPrefabObject.Position = ArrayConv.Vector3ToArray(Location);
                        TempPrefabObject.Rotation = ArrayConv.QuaternionToArray(Rotation);
                        TempPrefabObject.Scale = ArrayConv.Vector3ToArray(Scale);
                    }

                    if (pbdHandler.modelData[i].ModelObjects[a].IncludeAnimation)
                    {
                        var TempAnimation = new ModelJsonHandler.ObjectAnimation();
                        TempPrefabObject.IncludeAnimation = true;
                        TempAnimation.BasePosition = ArrayConv.Vector3ToArray(pbdHandler.modelData[i].ModelObjects[a].objectAnimation.BasePosition);
                        TempAnimation.BaseRotation = ArrayConv.Vector3ToArray(pbdHandler.modelData[i].ModelObjects[a].objectAnimation.BaseRotation);

                        TempAnimation.AnimationAction = pbdHandler.modelData[i].ModelObjects[a].objectAnimation.AnimationAction;

                        TempAnimation.AnimationEntries = new List<ModelJsonHandler.AnimationEntry>();

                        for (int b = 0; b < pbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries.Count; b++)
                        {
                            var TempEntry = new ModelJsonHandler.AnimationEntry();
                            TempEntry.AnimationMaths = new List<ModelJsonHandler.AnimationMath>();
                            for (int c = 0; c < pbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries[b].animationMaths.Count; c++)
                            {
                                var TempMaths = new ModelJsonHandler.AnimationMath();

                                TempMaths.Coefficient1 = pbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries[b].animationMaths[c].Coefficient1;
                                TempMaths.Coefficient2 = pbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries[b].animationMaths[c].Coefficient2;
                                TempMaths.Coefficient3 = pbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries[b].animationMaths[c].Coefficient3;
                                TempMaths.Coefficient4 = pbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries[b].animationMaths[c].Coefficient4;
                                TempMaths.StartTime = pbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries[b].animationMaths[c].StartTime;
                                TempMaths.EndTime = pbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries[b].animationMaths[c].EndTime;

                                TempEntry.AnimationMaths.Add(TempMaths);
                            }


                            TempAnimation.AnimationEntries.Add(TempEntry);
                        }


                        TempPrefabObject.Animation = TempAnimation;
                    }

                    TempModel.ModelObjects.Add(TempPrefabObject);
                }

                prefabJsonHandler.Models.Add(TempModel);
            }
            prefabJsonHandler.CreateJson(ExportPath + "/Models.json", InlineExporting);

            //Create Particle Model Json
            particleModelJsonHandler = new ParticleModelJsonHandler();
            for (int i = 0; i < pbdHandler.particleModels.Count; i++)
            {
                string particleModelName = LinkerName(mapHandler.particelModels, i, "ParticleModel");
                Console.WriteLine("Particle Model: " + (i + 1) + "/" + pbdHandler.particleModels.Count + " " + particleModelName);

                ParticleModelJsonHandler.ParticleModelJson TempParticleModel = new ParticleModelJsonHandler.ParticleModelJson();
                TempParticleModel.ParticleModelName = particleModelName;
                TempParticleModel.ParticleObjectHeaders = new List<ParticleModelJsonHandler.ParticleObjectHeader>();

                for (int a = 0; a < pbdHandler.particleModels[i].ParticleObjectHeaders.Count; a++)
                {
                    var NewObjectHeader = new ParticleModelJsonHandler.ParticleObjectHeader();
                    NewObjectHeader.ParticleObject = new ParticleModelJsonHandler.ParticleObject();

                    NewObjectHeader.ParticleObject.LowestXYZ = ArrayConv.Vector3ToArray(pbdHandler.particleModels[i].ParticleObjectHeaders[a].ParticleObject.LowestXYZ);
                    NewObjectHeader.ParticleObject.HighestXYZ = ArrayConv.Vector3ToArray(pbdHandler.particleModels[i].ParticleObjectHeaders[a].ParticleObject.HighestXYZ);
                    NewObjectHeader.ParticleObject.U1 = pbdHandler.particleModels[i].ParticleObjectHeaders[a].ParticleObject.U1;

                    NewObjectHeader.ParticleObject.AnimationFrames = new List<ParticleModelJsonHandler.AnimationFrames>();

                    for (int b = 0; b < pbdHandler.particleModels[i].ParticleObjectHeaders[a].ParticleObject.animationFrames.Count; b++)
                    {
                        var NewAnimationFrame = new ParticleModelJsonHandler.AnimationFrames();

                        NewAnimationFrame.Position = ArrayConv.Vector3ToArray(pbdHandler.particleModels[i].ParticleObjectHeaders[a].ParticleObject.animationFrames[b].Position);
                        NewAnimationFrame.Rotation = ArrayConv.Vector3ToArray(pbdHandler.particleModels[i].ParticleObjectHeaders[a].ParticleObject.animationFrames[b].Rotation);
                        NewAnimationFrame.Radius = pbdHandler.particleModels[i].ParticleObjectHeaders[a].ParticleObject.animationFrames[b].Radius;

                        NewObjectHeader.ParticleObject.AnimationFrames.Add(NewAnimationFrame);
                    }

                    TempParticleModel.ParticleObjectHeaders.Add(NewObjectHeader);
                }

                particleModelJsonHandler.ParticlePrefabs.Add(TempParticleModel);
            }
            particleModelJsonHandler.CreateJson(ExportPath + "/ParticleModels.json", InlineExporting);

            //Create Camera Json
            cameraJSONHandler = new CameraJSONHandler();
            for (int i = 0; i < pbdHandler.Cameras.Count; i++)
            {
                string cameraName = LinkerName(mapHandler.Cameras, i, "Camera");
                Console.WriteLine("Camera: " + (i + 1) + "/" + pbdHandler.Cameras.Count + " " + cameraName);

                var TempCamera = pbdHandler.Cameras[i];
                var NewCamera = new CameraJSONHandler.CameraInstance();

                NewCamera.CameraName = cameraName;

                NewCamera.Translation = ArrayConv.Vector3ToArray(TempCamera.Translation);
                NewCamera.Rotation = ArrayConv.Vector3ToArray(TempCamera.Rotation);
                NewCamera.Type = TempCamera.Type;
                NewCamera.FocalLength = TempCamera.FocalLength;
                NewCamera.AspectRatio = TempCamera.AspectRatio;
                NewCamera.Aperture = ArrayConv.Vector2ToArray(TempCamera.Aperture);
                NewCamera.ClipPlane = ArrayConv.Vector2ToArray(TempCamera.ClipPlane);
                NewCamera.IntrestPoint = ArrayConv.Vector3ToArray(TempCamera.IntrestPoint);
                NewCamera.UpVector = ArrayConv.Vector3ToArray(TempCamera.UpVector);
                NewCamera.AnimTime = TempCamera.AnimTime;
                NewCamera.InitialPosition = ArrayConv.Vector3ToArray(TempCamera.AnimationInitial.InitialPosition);
                NewCamera.InitalRotation = ArrayConv.Vector3ToArray(TempCamera.AnimationInitial.InitalRotation);
                NewCamera.U0 = TempCamera.AnimationInitial.U0;

                NewCamera.AnimationHeaders = new List<CameraJSONHandler.CameraAnimationHeader>();

                for (int a = 0; a < TempCamera.AnimationInitial.AnimationHeaders.Count; a++)
                {
                    var NewAnimationHeader = new CameraJSONHandler.CameraAnimationHeader();
                    NewAnimationHeader.Action = TempCamera.AnimationInitial.AnimationHeaders[a].Action;
                    NewAnimationHeader.AnimationDatas = new List<CameraJSONHandler.CameraAnimationData>();

                    for (int b = 0; b < TempCamera.AnimationInitial.AnimationHeaders[a].AnimationDatas.Count; b++)
                    {
                        var NewAnimationData = new CameraJSONHandler.CameraAnimationData();
                        NewAnimationData.Translation = ArrayConv.Vector3ToArray(TempCamera.AnimationInitial.AnimationHeaders[a].AnimationDatas[b].Translation);
                        NewAnimationData.Rotation = ArrayConv.Vector3ToArray(TempCamera.AnimationInitial.AnimationHeaders[a].AnimationDatas[b].Rotation);

                        NewAnimationHeader.AnimationDatas.Add(NewAnimationData);
                    }

                    NewCamera.AnimationHeaders.Add(NewAnimationHeader);
                }

                int FindHash = -1;
                for (int a = 0; a < pbdHandler.hashData.CameraHash.Count; a++)
                {
                    if (i == pbdHandler.hashData.CameraHash[a].ObjectUID)
                    {
                        FindHash = pbdHandler.hashData.CameraHash[a].Hash;
                        NewCamera.Hash = FindHash;
                        break;
                    }
                }

                //if (FindHash != -1)
                //{
                //    for (int a = 0; a < adlHandler.HashSounds.Count; a++)
                //    {
                //        if (FindHash == adlHandler.HashSounds[a].Hash)
                //        {
                //            ADLTest[a] = true;

                //            NewCamera.IncludeSound = true;
                //            var NewSound = new CameraJSONHandler.SoundData();

                //            NewSound.CollisonSound = adlHandler.HashSounds[a].Sound.CollisonSound;
                //            NewSound.ExternalSounds = new List<CameraJSONHandler.ExternalSound>();

                //            for (int b = 0; b < adlHandler.HashSounds[a].Sound.ExternalSounds.Count; b++)
                //            {
                //                var NewExternalSound = new CameraJSONHandler.ExternalSound();
                //                NewExternalSound.U0 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U0;
                //                NewExternalSound.SoundIndex = adlHandler.HashSounds[a].Sound.ExternalSounds[b].SoundIndex;
                //                NewExternalSound.U2 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U2;
                //                NewExternalSound.U3 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U3;
                //                NewExternalSound.U4 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U4;
                //                NewExternalSound.U5 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U5;
                //                NewExternalSound.U6 = adlHandler.HashSounds[a].Sound.ExternalSounds[b].U6;
                //                NewSound.ExternalSounds.Add(NewExternalSound);
                //            }
                //            NewCamera.Sounds = NewSound;
                //            break;
                //        }
                //    }
                //}

                cameraJSONHandler.Cameras.Add(NewCamera);
            }
            cameraJSONHandler.CreateJson(ExportPath + "/Cameras.json", InlineExporting);

            //if (ADLTest.Contains(false))
            //{
            //    //MessageBox.Show("Report To Archy/Glitcher. Error 26");
            //}


            #endregion

            #region AIP & SOP
            if (File.Exists(LoadPath + ".aip"))
            {
                AIPSOPHandler aip = new AIPSOPHandler();
                aip.LoadAIPSOP(LoadPath + ".aip");

                AIPSOPJsonHandler aipJson = new AIPSOPJsonHandler();
                aipJson.StartPosList = aip.AIPath.StartPosList;

                aipJson.AIPaths = new List<AIPSOPJsonHandler.PathA>();
                for (int i = 0; i < aip.AIPath.PathAs.Count; i++)
                {
                    Console.WriteLine("AI Paths: " + (i + 1) + "/" + aip.AIPath.PathAs.Count);
                    var NewAIPath = new AIPSOPJsonHandler.PathA();

                    if (aip.AIPath.PathAs[i].Type != 2 || aip.AIPath.PathAs[i].U1 != 100 || aip.AIPath.PathAs[i].U4 != 101 || aip.AIPath.PathAs[i].U5 != 4)
                    {
                        //MessageBox.Show("Archy is an idiot 1");
                    }

                    NewAIPath.Name = "AI Path " + i;

                    //NewAIPath.Type = aip.AIPath.PathAs[i].Type;
                    //NewAIPath.U1 = aip.AIPath.PathAs[i].U1;
                    //NewAIPath.U2 = aip.AIPath.PathAs[i].U2;
                    NewAIPath.Rating = aip.AIPath.PathAs[i].Rating;
                    //NewAIPath.U4 = aip.AIPath.PathAs[i].U4;
                    //NewAIPath.U5 = aip.AIPath.PathAs[i].U5;
                    if (aip.AIPath.PathAs[i].Respawnable == 1)
                    {
                        NewAIPath.Respawnable = true;
                    }
                    else if (aip.AIPath.PathAs[i].Respawnable != 0)
                    {
                        //MessageBox.Show("Archy is an idiot");
                    }

                    NewAIPath.PathPoints = new float[aip.AIPath.PathAs[i].VectorPoints.Count, 3];

                    NewAIPath.PathPos = ArrayConv.Vector3ToArray(aip.AIPath.PathAs[i].PathPos);

                    for (int a = 0; a < aip.AIPath.PathAs[i].VectorPoints.Count; a++)
                    {
                        NewAIPath.PathPoints[a, 0] = aip.AIPath.PathAs[i].VectorPoints[a].X * aip.AIPath.PathAs[i].VectorPoints[a].W;
                        NewAIPath.PathPoints[a, 1] = aip.AIPath.PathAs[i].VectorPoints[a].Y * aip.AIPath.PathAs[i].VectorPoints[a].W;
                        NewAIPath.PathPoints[a, 2] = aip.AIPath.PathAs[i].VectorPoints[a].Z * aip.AIPath.PathAs[i].VectorPoints[a].W;
                        //if (a != 0)
                        //{
                        //    NewAIPath.PathPoints[a, 0] += NewAIPath.PathPoints[a-1, 0];
                        //    NewAIPath.PathPoints[a, 1] += NewAIPath.PathPoints[a-1, 1];
                        //    NewAIPath.PathPoints[a, 2] += NewAIPath.PathPoints[a-1, 2];
                        //}
                    }

                    NewAIPath.PathEvents = new List<AIPSOPJsonHandler.PathEvent>();
                    for (int a = 0; a < aip.AIPath.PathAs[i].PathEvents.Count; a++)
                    {
                        var NewStruct = new AIPSOPJsonHandler.PathEvent();
                        NewStruct.EventType = aip.AIPath.PathAs[i].PathEvents[a].EventType;
                        NewStruct.EventValue = aip.AIPath.PathAs[i].PathEvents[a].EventValue;
                        NewStruct.EventStart = aip.AIPath.PathAs[i].PathEvents[a].EventStart;
                        NewStruct.EventEnd = aip.AIPath.PathAs[i].PathEvents[a].EventEnd;
                        NewAIPath.PathEvents.Add(NewStruct);
                    }
                    aipJson.AIPaths.Add(NewAIPath);
                }

                aipJson.RaceLines = new List<AIPSOPJsonHandler.PathB>();
                for (int i = 0; i < aip.RaceLine.PathBs.Count; i++)
                {
                    Console.WriteLine("Race Line Paths: " + (i + 1) + "/" + aip.RaceLine.PathBs.Count);

                    var NewAIPath = new AIPSOPJsonHandler.PathB();

                    NewAIPath.Name = "Race Line " + i;

                    //NewAIPath.Type = aip.RaceLine.PathBs[i].Type;
                    //NewAIPath.U0 = aip.RaceLine.PathBs[i].U0;
                    //NewAIPath.U1 = aip.RaceLine.PathBs[i].U1;
                    NewAIPath.DistanceToFinish = aip.RaceLine.PathBs[i].DistanceToFinish;

                    NewAIPath.PathPoints = new float[aip.RaceLine.PathBs[i].VectorPoints.Count, 3];


                    NewAIPath.PathPos = ArrayConv.Vector3ToArray(aip.RaceLine.PathBs[i].PathPos);

                    for (int a = 0; a < aip.RaceLine.PathBs[i].VectorPoints.Count; a++)
                    {
                        NewAIPath.PathPoints[a, 0] = aip.RaceLine.PathBs[i].VectorPoints[a].X * aip.RaceLine.PathBs[i].VectorPoints[a].W;
                        NewAIPath.PathPoints[a, 1] = aip.RaceLine.PathBs[i].VectorPoints[a].Y * aip.RaceLine.PathBs[i].VectorPoints[a].W;
                        NewAIPath.PathPoints[a, 2] = aip.RaceLine.PathBs[i].VectorPoints[a].Z * aip.RaceLine.PathBs[i].VectorPoints[a].W;
                        //if (a != 0)
                        //{
                        //    NewAIPath.PathPoints[a, 0] += NewAIPath.PathPoints[a - 1, 0];
                        //    NewAIPath.PathPoints[a, 1] += NewAIPath.PathPoints[a - 1, 1];
                        //    NewAIPath.PathPoints[a, 2] += NewAIPath.PathPoints[a - 1, 2];
                        //}
                    }

                    NewAIPath.PathEvents = new List<AIPSOPJsonHandler.PathEvent>();
                    for (int a = 0; a < aip.RaceLine.PathBs[i].PathEvents.Count; a++)
                    {
                        var NewStruct = new AIPSOPJsonHandler.PathEvent();
                        NewStruct.EventType = aip.RaceLine.PathBs[i].PathEvents[a].EventType;
                        NewStruct.EventValue = aip.RaceLine.PathBs[i].PathEvents[a].EventValue;
                        NewStruct.EventStart = aip.RaceLine.PathBs[i].PathEvents[a].EventStart;
                        NewStruct.EventEnd = aip.RaceLine.PathBs[i].PathEvents[a].EventEnd;
                        NewAIPath.PathEvents.Add(NewStruct);
                    }
                    aipJson.RaceLines.Add(NewAIPath);
                }

                aipJson.CreateJson(ExportPath + "/AIP.json", InlineExporting);

                AIPSOPHandler sop = new AIPSOPHandler();
                sop.LoadAIPSOP(LoadPath + ".sop");

                AIPSOPJsonHandler sopJson = new AIPSOPJsonHandler();
                sopJson.StartPosList = sop.AIPath.StartPosList;

                sopJson.AIPaths = new List<AIPSOPJsonHandler.PathA>();
                for (int i = 0; i < sop.AIPath.PathAs.Count; i++)
                {
                    Console.WriteLine("SOP AI Paths: " + (i + 1) + "/" + sop.AIPath.PathAs.Count);

                    var NewAIPath = new AIPSOPJsonHandler.PathA();

                    if (sop.AIPath.PathAs[i].Type != 2 || sop.AIPath.PathAs[i].U1 != 100 || sop.AIPath.PathAs[i].U4 != 101 || sop.AIPath.PathAs[i].U5 != 4)
                    {
                        //MessageBox.Show("Archy is an idiot 1");
                    }

                    NewAIPath.Name = "AI Path " + i;

                    //NewAIPath.Type = sop.AIPath.PathAs[i].Type;
                    //NewAIPath.U1 = sop.AIPath.PathAs[i].U1;
                    //NewAIPath.U2 = sop.AIPath.PathAs[i].U2;
                    NewAIPath.Rating = sop.AIPath.PathAs[i].Rating;
                    //NewAIPath.U4 = sop.AIPath.PathAs[i].U4;
                    //NewAIPath.U5 = sop.AIPath.PathAs[i].U5;
                    if (sop.AIPath.PathAs[i].Respawnable == 1)
                    {
                        NewAIPath.Respawnable = true;
                    }
                    else if (sop.AIPath.PathAs[i].Respawnable != 0)
                    {
                        //MessageBox.Show("Archy is an idiot");
                    }

                    NewAIPath.PathPoints = new float[sop.AIPath.PathAs[i].VectorPoints.Count, 3];

                    NewAIPath.PathPos = ArrayConv.Vector3ToArray(sop.AIPath.PathAs[i].PathPos);

                    for (int a = 0; a < sop.AIPath.PathAs[i].VectorPoints.Count; a++)
                    {
                        NewAIPath.PathPoints[a, 0] = sop.AIPath.PathAs[i].VectorPoints[a].X * sop.AIPath.PathAs[i].VectorPoints[a].W;
                        NewAIPath.PathPoints[a, 1] = sop.AIPath.PathAs[i].VectorPoints[a].Y * sop.AIPath.PathAs[i].VectorPoints[a].W;
                        NewAIPath.PathPoints[a, 2] = sop.AIPath.PathAs[i].VectorPoints[a].Z * sop.AIPath.PathAs[i].VectorPoints[a].W;
                        //if (a != 0)
                        //{
                        //    NewAIPath.PathPoints[a, 0] += NewAIPath.PathPoints[a - 1, 0];
                        //    NewAIPath.PathPoints[a, 1] += NewAIPath.PathPoints[a - 1, 1];
                        //    NewAIPath.PathPoints[a, 2] += NewAIPath.PathPoints[a - 1, 2];
                        //}
                    }

                    NewAIPath.PathEvents = new List<AIPSOPJsonHandler.PathEvent>();
                    for (int a = 0; a < sop.AIPath.PathAs[i].PathEvents.Count; a++)
                    {
                        var NewStruct = new AIPSOPJsonHandler.PathEvent();
                        NewStruct.EventType = sop.AIPath.PathAs[i].PathEvents[a].EventType;
                        NewStruct.EventValue = sop.AIPath.PathAs[i].PathEvents[a].EventValue;
                        NewStruct.EventStart = sop.AIPath.PathAs[i].PathEvents[a].EventStart;
                        NewStruct.EventEnd = sop.AIPath.PathAs[i].PathEvents[a].EventEnd;
                        NewAIPath.PathEvents.Add(NewStruct);
                    }
                    sopJson.AIPaths.Add(NewAIPath);
                }

                sopJson.RaceLines = new List<AIPSOPJsonHandler.PathB>();
                for (int i = 0; i < sop.RaceLine.PathBs.Count; i++)
                {
                    Console.WriteLine("SOP Race Line Paths: " + (i + 1) + "/" + sop.RaceLine.PathBs.Count);

                    var NewAIPath = new AIPSOPJsonHandler.PathB();

                    NewAIPath.Name = "Race Line " + i;

                    //NewAIPath.Type = sop.RaceLine.PathBs[i].Type;
                    //NewAIPath.U0 = sop.RaceLine.PathBs[i].U0;
                    //NewAIPath.U1 = sop.RaceLine.PathBs[i].U1;
                    NewAIPath.DistanceToFinish = sop.RaceLine.PathBs[i].DistanceToFinish;

                    NewAIPath.PathPoints = new float[sop.RaceLine.PathBs[i].VectorPoints.Count, 3];
                    NewAIPath.PathPos = ArrayConv.Vector3ToArray(sop.RaceLine.PathBs[i].PathPos);
                    for (int a = 0; a < sop.RaceLine.PathBs[i].VectorPoints.Count; a++)
                    {
                        NewAIPath.PathPoints[a, 0] = sop.RaceLine.PathBs[i].VectorPoints[a].X * sop.RaceLine.PathBs[i].VectorPoints[a].W;
                        NewAIPath.PathPoints[a, 1] = sop.RaceLine.PathBs[i].VectorPoints[a].Y * sop.RaceLine.PathBs[i].VectorPoints[a].W;
                        NewAIPath.PathPoints[a, 2] = sop.RaceLine.PathBs[i].VectorPoints[a].Z * sop.RaceLine.PathBs[i].VectorPoints[a].W;
                        //if (a != 0)
                        //{
                        //    NewAIPath.PathPoints[a, 0] += NewAIPath.PathPoints[a - 1, 0];
                        //    NewAIPath.PathPoints[a, 1] += NewAIPath.PathPoints[a - 1, 1];
                        //    NewAIPath.PathPoints[a, 2] += NewAIPath.PathPoints[a - 1, 2];
                        //}
                    }

                    NewAIPath.PathEvents = new List<AIPSOPJsonHandler.PathEvent>();
                    for (int a = 0; a < sop.RaceLine.PathBs[i].PathEvents.Count; a++)
                    {
                        var NewStruct = new AIPSOPJsonHandler.PathEvent();
                        NewStruct.EventType = sop.RaceLine.PathBs[i].PathEvents[a].EventType;
                        NewStruct.EventValue = sop.RaceLine.PathBs[i].PathEvents[a].EventValue;
                        NewStruct.EventStart = sop.RaceLine.PathBs[i].PathEvents[a].EventStart;
                        NewStruct.EventEnd = sop.RaceLine.PathBs[i].PathEvents[a].EventEnd;
                        NewAIPath.PathEvents.Add(NewStruct);
                    }
                    sopJson.RaceLines.Add(NewAIPath);
                }

                sopJson.CreateJson(ExportPath + "/SOP.json", InlineExporting);
            }
            #endregion

            #region SSF JSON Data
            ssfJsonHandler = new SSFJsonHandler();
            ssfJsonHandler.EffectSlots = new List<SSFJsonHandler.EffectSlotJson>();

            for (int i = 0; i < ssfHandler.EffectSlots.Count; i++)
            {
                Console.WriteLine("Effect Slots: " + (i + 1) + "/" + ssfHandler.EffectSlots.Count);
                var TempEffectSlot = new SSFJsonHandler.EffectSlotJson();

                TempEffectSlot.EffectSlotName = "EffectSlot " + i;
                TempEffectSlot.PersistantEffectSlot = ssfHandler.EffectSlots[i].PersistantEffectSlot;
                TempEffectSlot.CollisionEffectSlot = ssfHandler.EffectSlots[i].CollisionEffectSlot;
                TempEffectSlot.Slot3 = ssfHandler.EffectSlots[i].Slot3;
                TempEffectSlot.Slot4 = ssfHandler.EffectSlots[i].Slot4;
                TempEffectSlot.EffectTriggerSlot = ssfHandler.EffectSlots[i].EffectTriggerSlot;
                TempEffectSlot.Slot6 = ssfHandler.EffectSlots[i].Slot6;
                TempEffectSlot.Slot7 = ssfHandler.EffectSlots[i].Slot7;
                ssfJsonHandler.EffectSlots.Add(TempEffectSlot);
            }

            ssfJsonHandler.EffectHeaders = new List<SSFJsonHandler.EffectHeaderStruct>();
            for (int i = 0; i < ssfHandler.EffectHeaders.Count; i++)
            {
                Console.WriteLine("Effect Headers: " + (i + 1) + "/" + ssfHandler.EffectHeaders.Count);


                var NewEffectHeader = new SSFJsonHandler.EffectHeaderStruct();
                NewEffectHeader.EffectName = "Effect " + i.ToString();
                NewEffectHeader.Effects = new List<SSFJsonHandler.Effect>();

                for (int a = 0; a < ssfHandler.EffectHeaders[i].Effects.Count; a++)
                {
                    var TempEffect = ssfHandler.EffectHeaders[i].Effects[a];
                    NewEffectHeader.Effects.Add(SSFJsonHandler.EffectToJSON(TempEffect));
                }


                ssfJsonHandler.EffectHeaders.Add(NewEffectHeader);
            }

            ssfJsonHandler.Functions = new List<SSFJsonHandler.Function>();
            for (int i = 0; i < ssfHandler.Functions.Count; i++)
            {
                Console.WriteLine("Effect Functions: " + (i + 1) + "/" + ssfHandler.Functions.Count);

                var NewFunction = new SSFJsonHandler.Function();
                NewFunction.FunctionName = ssfHandler.Functions[i].FunctionName;

                NewFunction.Effects = new List<SSFJsonHandler.Effect>();

                for (int a = 0; a < ssfHandler.Functions[i].Effects.Count; a++)
                {
                    var TempEffect = ssfHandler.Functions[i].Effects[a];
                    NewFunction.Effects.Add(SSFJsonHandler.EffectToJSON(TempEffect));
                }

                ssfJsonHandler.Functions.Add(NewFunction);
            }

            ssfJsonHandler.PhysicsHeaders = new List<SSFJsonHandler.PhysicsHeader>();
            for (int i = 0; i < ssfHandler.PhysicsHeaders.Count; i++)
            {
                Console.WriteLine("Physics: " + (i + 1) + "/" + ssfHandler.PhysicsHeaders.Count);

                var NewPhysicsHeader = new SSFJsonHandler.PhysicsHeader();
                NewPhysicsHeader.PhysicsName = "Physics Header " + i;
                NewPhysicsHeader.PhysicsDatas = new List<SSFJsonHandler.PhysicsData>();

                for (int a = 0; a < ssfHandler.PhysicsHeaders[i].PhysicsDatas.Count; a++)
                {
                    var NewPhysicsData = new SSFJsonHandler.PhysicsData();

                    NewPhysicsData.OccupancyMaskEncoding = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].OccupancyMaskEncoding;

                    NewPhysicsData.Center = ArrayConv.Vector3ToArray(ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].Center);
                    NewPhysicsData.UFloat3 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].UFloat3;
                    NewPhysicsData.UFloat4 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].UFloat4;
                    NewPhysicsData.UFloat5 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].UFloat5;
                    NewPhysicsData.InertiaM11 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM11;
                    NewPhysicsData.InertiaM12 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM12;
                    NewPhysicsData.InertiaM13 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM13;
                    NewPhysicsData.InertiaM21 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM21;
                    NewPhysicsData.InertiaM22 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM22;
                    NewPhysicsData.InertiaM23 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM23;
                    NewPhysicsData.InertiaM31 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM31;
                    NewPhysicsData.InertiaM32 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM32;
                    NewPhysicsData.InertiaM33 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM33;
                    NewPhysicsData.InverseInertiaM11 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM11;
                    NewPhysicsData.InverseInertiaM12 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM12;
                    NewPhysicsData.InverseInertiaM13 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM13;
                    NewPhysicsData.InverseInertiaM21 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM21;
                    NewPhysicsData.InverseInertiaM22 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM22;
                    NewPhysicsData.InverseInertiaM23 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM23;
                    NewPhysicsData.InverseInertiaM31 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM31;
                    NewPhysicsData.InverseInertiaM32 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM32;
                    NewPhysicsData.InverseInertiaM33 = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM33;

                    NewPhysicsData.OccupancyLevels = new List<SSFJsonHandler.OccupancyLevel>();

                    for (int b = 0; b < ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].OccupancyLevels.Count; b++)
                    {
                        var NewPhysicsStruct = new SSFJsonHandler.OccupancyLevel();
                        NewPhysicsStruct.SphereRadius = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].OccupancyLevels[b].SphereRadius;
                        NewPhysicsStruct.ChildOffset = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].OccupancyLevels[b].ChildOffset;
                        NewPhysicsStruct.MaskStride = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].OccupancyLevels[b].MaskStride;
                        NewPhysicsData.OccupancyLevels.Add(NewPhysicsStruct);
                    }

                    NewPhysicsData.OccupancyMasks = ssfHandler.PhysicsHeaders[i].PhysicsDatas[a].OccupancyMasks;
                    NewPhysicsHeader.PhysicsDatas.Add(NewPhysicsData);
                }



                ssfJsonHandler.PhysicsHeaders.Add(NewPhysicsHeader);
            }


            ssfJsonHandler.CreateJson(ExportPath + "/SSFLogic.json", InlineExporting);
            #endregion

            //Load and Export Textures
            OldShapeHandler LightmapHandler = new OldShapeHandler();
            Console.WriteLine("Creating Folders for Textures and Models...");
            Directory.CreateDirectory(ExportPath + "/Meshes");
            Directory.CreateDirectory(ExportPath + "/Textures");
            Directory.CreateDirectory(ExportPath + "/Bump");
            Directory.CreateDirectory(ExportPath + "/Skybox");
            Directory.CreateDirectory(ExportPath + "/Skybox/Textures");
            Directory.CreateDirectory(ExportPath + "/Skybox/Meshes");
            Directory.CreateDirectory(ExportPath + "/Lightmaps");
            Directory.CreateDirectory(ExportPath + "/Collision");
            Console.WriteLine("Extracting Collision Models...");
            ssfHandler.SaveModels(ExportPath + "/Collision/");
            Console.WriteLine("Extracting Models...");
            if (consoleVersion == ConsoleVersion.PS2)
            {
                pbdHandler.ExportModelsPS2(ExportPath + "/Meshes/");
            }
            else if (consoleVersion == ConsoleVersion.Xbox)
            {
                pbdHandler.ExportModelsXbox(ExportPath + "/Meshes/");
            }

            for (int i = 0; i < TextureHandler.ShapeImages.Count; i++)
            {
                Console.WriteLine("Textures: " + (i + 1) + "/" + TextureHandler.ShapeImages.Count);
                if (consoleVersion == ConsoleVersion.PS2)
                {
                    TextureHandler.BrightenImage(i);
                }
                TextureHandler.ExtractSingleImage(ExportPath + "\\Textures\\" + i.ToString().PadLeft(4, '0') + ".png", i);
            }

            if (consoleVersion == ConsoleVersion.Xbox)
            {
                for (int i = 0; i < BumpHandler.ShapeImages.Count; i++)
                {
                    Console.WriteLine("Bump: " + (i + 1) + "/" + BumpHandler.ShapeImages.Count);
                    BumpHandler.ExtractSingleImage(ExportPath + "\\Bump\\" + i.ToString().PadLeft(4, '0') + ".png", i);
                }
            }


            //NOTE CHANGE TO CHECK EACH PATH BEFORE RUNNING

            if (File.Exists(LoadPath + "_sky.ssh") || File.Exists(LoadPath + "_sky.xsh"))
            {
                Console.WriteLine("Loading Skybox Textures");
                OldShapeHandler SkyboxHandler = new OldShapeHandler();
                if (consoleVersion == ConsoleVersion.PS2)
                {
                    SkyboxHandler.LoadShape(LoadPath + "_sky.ssh");
                }
                else if (consoleVersion == ConsoleVersion.Xbox)
                {
                    SkyboxHandler.LoadShape(LoadPath + "_sky.xsh");
                }

                //Load PBD Sky
                Console.WriteLine("Loading Skybox PBD File");
                BDHandler skypbdHandler = new BDHandler();
                if (consoleVersion == ConsoleVersion.PS2)
                {
                    skypbdHandler.LoadPBD(LoadPath + "_sky.pbd");
                }
                else if (consoleVersion == ConsoleVersion.Xbox)
                {
                    skypbdHandler.LoadPBD(LoadPath + "_sky.xbd");
                }

                //Create Material Json
                SkyMaterialJson = new MaterialJsonHandler();
                for (int i = 0; i < skypbdHandler.materials.Count; i++)
                {
                    Console.WriteLine("Skybox Materials: " + (i + 1) + "/" + skypbdHandler.materials.Count);
                    MaterialJsonHandler.MaterialsJson TempMaterial = new MaterialJsonHandler.MaterialsJson();

                    TempMaterial.MaterialName = "Skybox Material " + i.ToString();

                    string? skyTex = ShapeNameOrNull(SkyboxHandler, skypbdHandler.materials[i].TextureID, $"sky material {i}");
                    if (skyTex != null) TempMaterial.TexturePath = skyTex + ".png";
                    TempMaterial.UnknownInt2 = skypbdHandler.materials[i].UnknownInt2;
                    TempMaterial.UnknownInt3 = skypbdHandler.materials[i].UnknownInt3;
                    TempMaterial.UnknownFloat1 = skypbdHandler.materials[i].UnknownFloat1;
                    TempMaterial.UnknownFloat2 = skypbdHandler.materials[i].UnknownFloat2;
                    TempMaterial.UnknownFloat3 = skypbdHandler.materials[i].UnknownFloat3;
                    TempMaterial.UnknownFloat4 = skypbdHandler.materials[i].UnknownFloat4;
                    TempMaterial.UnknownInt8 = skypbdHandler.materials[i].UnknownInt8;
                    TempMaterial.UnknownFloat5 = skypbdHandler.materials[i].UnknownFloat5;
                    TempMaterial.UnknownFloat6 = skypbdHandler.materials[i].UnknownFloat6;
                    TempMaterial.UnknownFloat7 = skypbdHandler.materials[i].UnknownFloat7;
                    TempMaterial.UnknownFloat8 = skypbdHandler.materials[i].UnknownFloat8;
                    TempMaterial.UnknownInt13 = skypbdHandler.materials[i].UnknownInt13;
                    TempMaterial.UnknownInt14 = skypbdHandler.materials[i].UnknownInt14;
                    TempMaterial.UnknownInt15 = skypbdHandler.materials[i].UnknownInt15;
                    TempMaterial.UnknownInt16 = skypbdHandler.materials[i].UnknownInt16;
                    TempMaterial.UnknownInt17 = skypbdHandler.materials[i].UnknownInt17;
                    TempMaterial.AppearanceFlags = skypbdHandler.materials[i].AppearanceFlags;
                    //TempMaterial.TextureFlipbookID = skypbdHandler.materials[i].TextureFlipbookID;
                    TempMaterial.UnknownInt20 = skypbdHandler.materials[i].UnknownInt20;
                    SkyMaterialJson.Materials.Add(TempMaterial);
                }
                SkyMaterialJson.CreateJson(ExportPath + "/Skybox/Materials.json", InlineExporting);

                //Create Model Json
                SkyPrefabJsonHandler = new ModelJsonHandler();
                for (int i = 0; i < skypbdHandler.modelData.Count; i++)
                {
                    Console.WriteLine("Skybox Prefabs: " + (i + 1) + "/" + skypbdHandler.modelData.Count);
                    ModelJsonHandler.ModelJson TempModel = new ModelJsonHandler.ModelJson();

                    TempModel.ModelName = "Skybox Model " + i;

                    TempModel.Unknown3 = skypbdHandler.modelData[i].Unknown3;
                    TempModel.AnimTime = skypbdHandler.modelData[i].AnimTime;
                    TempModel.ModelObjects = new();

                    for (int a = 0; a < skypbdHandler.modelData[i].ModelObjects.Count; a++)
                    {
                        var TempPrefabObject = new ModelJsonHandler.ObjectHeader();

                        TempPrefabObject.ObjectName = "Skybox Object " + a.ToString();

                        TempPrefabObject.ParentID = skypbdHandler.modelData[i].ModelObjects[a].ParentID;
                        TempPrefabObject.Flags = skypbdHandler.modelData[i].ModelObjects[a].objectData.Flags;

                        TempPrefabObject.MeshData = new List<ModelJsonHandler.MeshHeader>();
                        if (skypbdHandler.modelData[i].ModelObjects[a].objectData.MeshOffsets != null)
                        {
                            for (int b = 0; b < skypbdHandler.modelData[i].ModelObjects[a].objectData.MeshOffsets.Count; b++)
                            {
                                var TempMeshHeader = new ModelJsonHandler.MeshHeader();

                                TempMeshHeader.MeshPath = skypbdHandler.modelData[i].ModelObjects[a].objectData.MeshOffsets[b].MeshID + ".obj";
                                TempMeshHeader.MaterialID = skypbdHandler.materialBlocks[skypbdHandler.modelData[i].MaterialBlockID].ints[skypbdHandler.modelData[i].ModelObjects[a].objectData.MeshOffsets[b].MaterialBlockPos];

                                TempPrefabObject.MeshData.Add(TempMeshHeader);
                            }
                        }

                        if (skypbdHandler.modelData[i].ModelObjects[a].IncludeMatrix)
                        {
                            TempPrefabObject.IncludeMatrix = true;
                            Vector3 Scale;
                            Quaternion Rotation;
                            Vector3 Location;

                            Matrix4x4.Decompose(skypbdHandler.modelData[i].ModelObjects[a].matrix4X4, out Scale, out Rotation, out Location);

                            TempPrefabObject.Position = ArrayConv.Vector3ToArray(Location);
                            TempPrefabObject.Rotation = ArrayConv.QuaternionToArray(Rotation);
                            TempPrefabObject.Scale = ArrayConv.Vector3ToArray(Scale);
                        }

                        if (skypbdHandler.modelData[i].ModelObjects[a].IncludeAnimation)
                        {
                            var TempAnimation = new ModelJsonHandler.ObjectAnimation();
                            TempPrefabObject.IncludeAnimation = true;
                            TempAnimation.BasePosition = ArrayConv.Vector3ToArray(skypbdHandler.modelData[i].ModelObjects[a].objectAnimation.BasePosition);
                            TempAnimation.BaseRotation = ArrayConv.Vector3ToArray(skypbdHandler.modelData[i].ModelObjects[a].objectAnimation.BaseRotation);

                            TempAnimation.AnimationAction = skypbdHandler.modelData[i].ModelObjects[a].objectAnimation.AnimationAction;

                            TempAnimation.AnimationEntries = new List<ModelJsonHandler.AnimationEntry>();

                            for (int b = 0; b < skypbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries.Count; b++)
                            {
                                var TempEntry = new ModelJsonHandler.AnimationEntry();
                                TempEntry.AnimationMaths = new List<ModelJsonHandler.AnimationMath>();
                                for (int c = 0; c < skypbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries[b].animationMaths.Count; c++)
                                {
                                    var TempMaths = new ModelJsonHandler.AnimationMath();

                                    TempMaths.Coefficient1 = skypbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries[b].animationMaths[c].Coefficient1;
                                    TempMaths.Coefficient2 = skypbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries[b].animationMaths[c].Coefficient2;
                                    TempMaths.Coefficient3 = skypbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries[b].animationMaths[c].Coefficient3;
                                    TempMaths.Coefficient4 = skypbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries[b].animationMaths[c].Coefficient4;
                                    TempMaths.StartTime = skypbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries[b].animationMaths[c].StartTime;
                                    TempMaths.EndTime = skypbdHandler.modelData[i].ModelObjects[a].objectAnimation.animationEntries[b].animationMaths[c].EndTime;

                                    TempEntry.AnimationMaths.Add(TempMaths);
                                }


                                TempAnimation.AnimationEntries.Add(TempEntry);
                            }

                            TempPrefabObject.Animation = TempAnimation;
                        }

                        TempModel.ModelObjects.Add(TempPrefabObject);
                    }

                    SkyPrefabJsonHandler.Models.Add(TempModel);
                }
                SkyPrefabJsonHandler.CreateJson(ExportPath + "/Skybox/Models.json", InlineExporting);
                Console.WriteLine("Begining Skybox Model Extraction");
                if (consoleVersion == ConsoleVersion.PS2)
                {
                    skypbdHandler.ExportModelsPS2(ExportPath + "/Skybox/Meshes/");
                }
                else if (consoleVersion == ConsoleVersion.Xbox)
                {
                    skypbdHandler.ExportModelsXbox(ExportPath + "/Skybox/Meshes/");
                }

                for (int i = 0; i < SkyboxHandler.ShapeImages.Count; i++)
                {
                    Console.WriteLine("Skybox Textures: " + (i + 1) + "/" + SkyboxHandler.ShapeImages.Count);
                    if (consoleVersion == ConsoleVersion.PS2)
                    {
                        SkyboxHandler.BrightenImage(i);
                    }
                    SkyboxHandler.ExtractSingleImage(ExportPath + "\\Skybox\\Textures\\" + i.ToString().PadLeft(4, '0') + ".png", i);
                }
            }

            if (consoleVersion == ConsoleVersion.PS2)
            {
                Directory.CreateDirectory(ExportPath + "\\Temp\\");

                if (File.Exists(LoadPath + "_L.ssh"))
                {
                    LightmapHandler.LoadShape(LoadPath + "_L.ssh", true);
                }
                else
                {
                    LightmapHandler.LoadShape(LoadPath.Substring(0, LoadPath.Length - 1) + "_L.ssh", true);
                }

                for (int i = 0; i < LightmapHandler.ShapeImages.Count; i++)
                {
                    Console.WriteLine("Lightmap Textures: " + (i + 1) + "/" + LightmapHandler.ShapeImages.Count);
                    LightmapHandler.ExtractSingleImage(ExportPath + "\\Temp\\" + i.ToString().PadLeft(4, '0') + ".png", i);
                }

                TrickyLightmapConverter.ConvertToStandard(patchPoints, ExportPath + "\\Temp\\", ExportPath + "\\Textures\\", ExportPath + "\\Lightmaps\\");

                Directory.Delete(ExportPath + "\\Temp\\", true);
            }
            else if (consoleVersion == ConsoleVersion.Xbox)
            {
                if (File.Exists(LoadPath + "_L.xsh"))
                {
                    LightmapHandler.LoadShape(LoadPath + "_L.xsh", true);
                }
                else
                {
                    LightmapHandler.LoadShape(LoadPath.Substring(0, LoadPath.Length - 1) + "_L.xsh", true);
                }
                for (int i = 0; i < LightmapHandler.ShapeImages.Count; i++)
                {
                    Console.WriteLine("Lightmap Textures: " + (i + 1) + "/" + LightmapHandler.ShapeImages.Count);
                    LightmapHandler.ExtractSingleImage(ExportPath + "\\Lightmaps\\" + i.ToString().PadLeft(4, '0') + ".png", i);
                }
            }

            SSXTrickyConfig trickyConfig = new SSXTrickyConfig();

            trickyConfig.BuildUniLightmap = true;
            trickyConfig.BuildPBDGenerate = true;
            trickyConfig.BuildSSHGenerate = true;
            trickyConfig.BuildLSSHGenerate = true;
            trickyConfig.BuildLTGGenerate = true;
            trickyConfig.BuildMAPGenerate = true;
            trickyConfig.BuildSkyPBDGenerate = true;
            trickyConfig.BuildSkySSHGenerate = true;
            trickyConfig.BuildADLGenerate = true;
            trickyConfig.BuildSSFGenerate = true;
            trickyConfig.BuildAIPGenerate = true;
            trickyConfig.BuildSOPGenerate = true;
            trickyConfig.BuildLTGGenerateMode = 1;

            trickyConfig.CreateJson(ExportPath + "/ConfigTricky.ssx");
        }

        public void BuildTrickyLevelFiles(string LoadPath, string ExportPath, ConsoleVersion consoleVersion)
        {
            List<string> ImageFiles = new List<string>();
            List<string> BumpImageFiles = new List<string>(); //For Xbox, Need to add

            ExportPath = ExportPath.Substring(0, ExportPath.Length - 4);

            #region Rebuild BD
            SSXTrickyConfig trickyConfig = SSXTrickyConfig.Load(LoadPath + "/ConfigTricky.ssx");

            MapHandler mapHandler = new MapHandler();

            //Load PBDHandler
            BDHandler pbdHandler = new BDHandler();

            SFHandler ssfHandler = new SFHandler();

            ADLHandler adlHandler = new ADLHandler();
            ssfHandler.CollisonModelPointers = new List<SFHandler.CollisonModelPointer>();
            ssfHandler.ObjectProperties = new List<SFHandler.ObjectPropertiesStruct>();

            if (MAPGenerate || PBDGenerate || LTGGenerate || ADLGenerate || SSFGenerate)
            {
                pbdHandler.GeneratePatchNormalTable();

                //Rebuild Patches
                patchPoints = new PatchesJsonHandler();
                patchPoints = PatchesJsonHandler.Load(LoadPath + "/Patches.json");
                pbdHandler.Patches = new List<Patch>();
                pbdHandler.patchPointDatas = new List<PatchPointData>();
                mapHandler.Patchs = new List<LinkerItem>();
                for (int i = 0; i < patchPoints.Patches.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Patch (" + i + ") " + patchPoints.Patches[i].PatchName; 
                    Console.WriteLine("Patch: " + (i + 1) + "/" + patchPoints.Patches.Count + " " + patchPoints.Patches[i].PatchName);
                    Patch patch = new Patch();
                    var ImportPatch = patchPoints.Patches[i];
                    patch.LightMapPoint = ArrayConv.ArrayToVector4(ImportPatch.LightMapPoint);

                    patch.UVPoint1 = new Vector4(ImportPatch.UVPoints[0, 0], ImportPatch.UVPoints[0, 1], 1, 1);
                    patch.UVPoint2 = new Vector4(ImportPatch.UVPoints[1, 0], ImportPatch.UVPoints[1, 1], 1, 1);
                    patch.UVPoint3 = new Vector4(ImportPatch.UVPoints[2, 0], ImportPatch.UVPoints[2, 1], 1, 1);
                    patch.UVPoint4 = new Vector4(ImportPatch.UVPoints[3, 0], ImportPatch.UVPoints[3, 1], 1, 1);

                    BezierUtil bezierUtil = new BezierUtil();

                    for (int a = 0; a < 16; a++)
                    {
                        bezierUtil.RawPoints[a] = ArrayConv.Array2DToVector3(ImportPatch.Points, a);
                    }

                    bezierUtil.GenerateProcessedPoints();

                    patch.R1C1 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[0]);
                    patch.R1C2 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[1]);
                    patch.R1C3 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[2]);
                    patch.R1C4 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[3]);
                    patch.R2C1 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[4]);
                    patch.R2C2 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[5]);
                    patch.R2C3 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[6]);
                    patch.R2C4 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[7]);
                    patch.R3C1 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[8]);
                    patch.R3C2 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[9]);
                    patch.R3C3 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[10]);
                    patch.R3C4 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[11]);
                    patch.R4C1 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[12]);
                    patch.R4C2 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[13]);
                    patch.R4C3 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[14]);
                    patch.R4C4 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[15]);

                    Vector3 HighestXYZ = bezierUtil.RawPoints[0];
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[1]);
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[2]);
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[3]);
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[4]);
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[5]);
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[6]);
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[7]);
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[8]);
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[9]);
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[10]);
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[11]);
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[12]);
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[13]);
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[14]);
                    HighestXYZ = Vector3.Max(HighestXYZ, bezierUtil.RawPoints[15]);

                    Vector3 LowestXYZ = bezierUtil.RawPoints[0];
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[1]);
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[2]);
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[3]);
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[4]);
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[5]);
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[6]);
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[7]);
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[8]);
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[9]);
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[10]);
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[11]);
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[12]);
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[13]);
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[14]);
                    LowestXYZ = Vector3.Min(LowestXYZ, bezierUtil.RawPoints[15]);

                    patch.HighestXYZ = HighestXYZ;
                    patch.LowestXYZ = LowestXYZ;

                    patch.Point1 = VectorConv.Vector3ToVector4(bezierUtil.RawPoints[0]);
                    patch.Point2 = VectorConv.Vector3ToVector4(bezierUtil.RawPoints[12]);
                    patch.Point3 = VectorConv.Vector3ToVector4(bezierUtil.RawPoints[3]);
                    patch.Point4 = VectorConv.Vector3ToVector4(bezierUtil.RawPoints[15]);

                    patch.SurfaceType = ImportPatch.SurfaceType;
                    // Four packed 3-bit resource-kind tags for the four i16 slots below:
                    // texture (1), lightmap (5), unused (0), unused (0).
                    patch.ResourceKindTags = 0x29;
                    // The load-time resource remapper walks all four slots, so keep the unused IDs null.
                    patch.UnusedResourceId2 = -1;
                    patch.UnusedResourceId3 = -1;

                    if (ImportPatch.TrickOnlyPatch)
                    {
                        patch.PatchVisablity = 32768;
                    }

                    if (ImageFiles.Contains(ImportPatch.TexturePath))
                    {
                        patch.TextureAssigment = ImageFiles.IndexOf(ImportPatch.TexturePath);
                    }
                    else
                    {
                        ImageFiles.Add(ImportPatch.TexturePath);
                        patch.TextureAssigment = ImageFiles.Count - 1;
                    }

                    if (string.IsNullOrEmpty(ImportPatch.BumpPath))
                    {
                        patch.BumpAssigment = -1;
                    }
                    else if (BumpImageFiles.Contains(ImportPatch.BumpPath))
                    {
                        patch.BumpAssigment = BumpImageFiles.IndexOf(ImportPatch.BumpPath);
                    }
                    else
                    {
                        BumpImageFiles.Add(ImportPatch.BumpPath);
                        patch.BumpAssigment = BumpImageFiles.Count - 1;
                    }

                    patch.LightmapID = ImportPatch.LightmapID;

                    //Xbox Data
                    //Row Count or Something
                    patch.U1 = 4;
                    patch.U2 = 4;
                    patch.U3 = 4;
                    patch.U4 = 4;

                    patch.U11 = 337;
                    patch.U13 = 156;

                    //Patch Point Data, the 16 raw control points each with a UV blended across the patch UV corners
                    Vector2 UV0 = new Vector2(ImportPatch.UVPoints[0, 0], ImportPatch.UVPoints[0, 1]);
                    Vector2 UV1 = new Vector2(ImportPatch.UVPoints[1, 0], ImportPatch.UVPoints[1, 1]);
                    Vector2 UV2 = new Vector2(ImportPatch.UVPoints[2, 0], ImportPatch.UVPoints[2, 1]);
                    Vector2 UV3 = new Vector2(ImportPatch.UVPoints[3, 0], ImportPatch.UVPoints[3, 1]);
                    for (int a = 0; a < 16; a++)
                    {
                        float Row = (a / 4) / 3f;
                        float Column = (a % 4) / 3f;
                        var PointData = new PatchPointData();
                        PointData.Vector3 = bezierUtil.RawPoints[a];
                        PointData.UV = Vector2.Lerp(Vector2.Lerp(UV2, UV0, Column), Vector2.Lerp(UV3, UV1, Column), Row);
                        pbdHandler.patchPointDatas.Add(PointData);
                    }

                    //Normal and Tangent indexes into the generated normal table
                    pbdHandler.GeneratePatchNormalIndices(ref patch, bezierUtil.RawPoints, new[] { UV0, UV1, UV2, UV3 });

                    //Using NURBS Script
                    //Generate Patch Point Index Table
                    //Generate Normal and Tangent Indexes from new table

                    pbdHandler.Patches.Add(patch);

                    LinkerItem linkerItem = new LinkerItem();
                    linkerItem.Name = ImportPatch.PatchName;
                    linkerItem.Ref = 1;
                    linkerItem.UID = i;
                    linkerItem.Hashvalue = MapHandler.GenerateHash(linkerItem.Name);
                    mapHandler.Patchs.Add(linkerItem);
                }

                //Rebuild Splines
                splineJsonHandler = new SplineJsonHandler();
                splineJsonHandler = SplineJsonHandler.Load(LoadPath + "/Splines.json");
                pbdHandler.splines = new List<Spline>();
                pbdHandler.splinesSegments = new List<SplinesSegments>();
                mapHandler.Splines = new List<LinkerItem>();
                ssfHandler.Splines = new List<SFHandler.Spline>();
                int SegmentPos = 0;
                for (int i = 0; i < splineJsonHandler.Splines.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Spline (" + i + ") " + splineJsonHandler.Splines[i].SplineName;
                    Console.WriteLine("Spline: " + (i + 1) + "/" + splineJsonHandler.Splines.Count + " " + splineJsonHandler.Splines[i].SplineName);
                    var TempSpline = splineJsonHandler.Splines[i];
                    Spline spline = new Spline();
                    spline.SplineSegmentPosition = SegmentPos;
                    spline.SplineSegmentCount = TempSpline.Segments.Count;
                    spline.Unknown1 = 0;
                    spline.Unknown2 = -1;

                    Vector3 HighestXYZSpline = ArrayConv.Array2DToVector3(TempSpline.Segments[0].Points, 0);
                    Vector3 LowestXYZSpline = ArrayConv.Array2DToVector3(TempSpline.Segments[0].Points, 0);
                    float PreviousSegmentDiffrence = 0f;
                    for (int a = 0; a < TempSpline.Segments.Count; a++)
                    {
                        SplinesSegments segments = new SplinesSegments();
                        var TempSegment = TempSpline.Segments[a];
                        BezierUtil bezierUtil = new BezierUtil();

                        bezierUtil.RawPoints[0] = ArrayConv.Array2DToVector3(TempSegment.Points, 0);
                        bezierUtil.RawPoints[1] = ArrayConv.Array2DToVector3(TempSegment.Points, 1);
                        bezierUtil.RawPoints[2] = ArrayConv.Array2DToVector3(TempSegment.Points, 2);
                        bezierUtil.RawPoints[3] = ArrayConv.Array2DToVector3(TempSegment.Points, 3);

                        bezierUtil.GenerateProcessedPoints();

                        segments.ControlPoint = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[0]);
                        segments.Point2 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[1], 0);
                        segments.Point3 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[2], 0);
                        segments.Point4 = VectorConv.Vector3ToVector4(bezierUtil.ProcessedPoints[3], 0);

                        var TempCoefficient = bezierUtil.CalcCoefficients();

                        segments.Coefficient1 = TempCoefficient[0];
                        segments.Coefficient2 = TempCoefficient[1];
                        segments.Coefficient3 = TempCoefficient[2];
                        segments.Coefficient4 = TempCoefficient[3];

                        if (a == 0)
                        {
                            segments.PreviousSegment = -1;
                        }
                        else
                        {
                            segments.PreviousSegment = SegmentPos - 1;
                        }
                        if (a == TempSpline.Segments.Count - 1)
                        {
                            segments.NextSegment = -1;
                        }
                        else
                        {
                            segments.NextSegment = SegmentPos + 1;
                        }
                        segments.SplineParent = i;

                        Vector3 HighestXYZSegment = bezierUtil.RawPoints[0];
                        HighestXYZSegment = Vector3.Max(HighestXYZSegment, bezierUtil.RawPoints[1]);
                        HighestXYZSegment = Vector3.Max(HighestXYZSegment, bezierUtil.RawPoints[2]);
                        HighestXYZSegment = Vector3.Max(HighestXYZSegment, bezierUtil.RawPoints[3]);
                        segments.HighestXYZ = HighestXYZSegment;

                        HighestXYZSpline = Vector3.Max(HighestXYZSpline, HighestXYZSegment);

                        Vector3 LowestXYZSegment = bezierUtil.RawPoints[0];
                        LowestXYZSegment = Vector3.Min(LowestXYZSegment, bezierUtil.RawPoints[1]);
                        LowestXYZSegment = Vector3.Min(LowestXYZSegment, bezierUtil.RawPoints[2]);
                        LowestXYZSegment = Vector3.Min(LowestXYZSegment, bezierUtil.RawPoints[3]);

                        segments.LowestXYZ = LowestXYZSegment;
                        LowestXYZSpline = Vector3.Min(LowestXYZSpline, LowestXYZSegment);

                        segments.SegmentDisatnce = bezierUtil.ArcLength;
                        segments.PreviousSegmentsDistance = PreviousSegmentDiffrence;
                        PreviousSegmentDiffrence += segments.SegmentDisatnce;
                        segments.Unknown32 = 4311823;
                        pbdHandler.splinesSegments.Add(segments);
                        SegmentPos++;
                    }

                    spline.LowestXYZ = LowestXYZSpline;
                    spline.HighestXYZ = HighestXYZSpline;

                    if (SSFGenerate)
                    {
                        var NewSpline = new SFHandler.Spline();

                        NewSpline.U1 = TempSpline.U0;
                        NewSpline.RailFlags = TempSpline.RailFlags;
                        NewSpline.SplineStyle = TempSpline.SplineStyle;

                        ssfHandler.Splines.Add(NewSpline);
                    }


                    LinkerItem linkerItem = new LinkerItem();
                    linkerItem.Name = TempSpline.SplineName;
                    linkerItem.Ref = 1;
                    linkerItem.UID = i;
                    linkerItem.Hashvalue = MapHandler.GenerateHash(linkerItem.Name);
                    mapHandler.Splines.Add(linkerItem);
                    pbdHandler.splines.Add(spline);
                }

                //Rebuild Instances
                instancesJson = new InstanceJsonHandler();
                instancesJson = InstanceJsonHandler.Load(LoadPath + "/Instances.json");
                pbdHandler.Instances = new List<Instance>();
                mapHandler.InternalInstances = new List<LinkerItem>();
                pbdHandler.hashData.InstanceHash = new List<HashDataUnknown>();
                ssfHandler.InstanceState = new List<int>();
                for (int i = 0; i < instancesJson.Instances.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Instance (" + i + ") " + instancesJson.Instances[i].InstanceName;
                    Console.WriteLine("Instance: " + (i + 1) + "/" + instancesJson.Instances.Count + " " + instancesJson.Instances[i].InstanceName);
                    var Oldinstance = instancesJson.Instances[i];
                    Instance NewInstance = new Instance();

                    Matrix4x4 scale = Matrix4x4.CreateScale(ArrayConv.ArrayToVector3(Oldinstance.Scale));
                    Matrix4x4 Rotation = Matrix4x4.CreateFromQuaternion(ArrayConv.ArrayToQuaternion(Oldinstance.Rotation));
                    Matrix4x4 matrix4X4 = Matrix4x4.Multiply(scale, Rotation);
                    matrix4X4.Translation = ArrayConv.ArrayToVector3(Oldinstance.Location);

                    NewInstance.matrix4X4 = matrix4X4;

                    NewInstance.LightVector1 = ArrayConv.ArrayToVector4(Oldinstance.LightVector1);
                    NewInstance.LightVector2 = ArrayConv.ArrayToVector4(Oldinstance.LightVector2);
                    NewInstance.LightVector3 = ArrayConv.ArrayToVector4(Oldinstance.LightVector3);
                    NewInstance.AmbentLightVector = ArrayConv.ArrayToVector4(Oldinstance.AmbentLightVector);

                    NewInstance.LightColour1 = ArrayConv.ArrayToVector4(Oldinstance.LightColour1);
                    NewInstance.LightColour2 = ArrayConv.ArrayToVector4(Oldinstance.LightColour2);
                    NewInstance.LightColour3 = ArrayConv.ArrayToVector4(Oldinstance.LightColour3);
                    NewInstance.AmbentLightColour = ArrayConv.ArrayToVector4(Oldinstance.AmbentLightColour);

                    NewInstance.ModelID = Oldinstance.ModelID;
                    NewInstance.PrevInstance = Oldinstance.PrevInstance;
                    NewInstance.NextInstance = Oldinstance.NextInstance;

                    NewInstance.UnknownInt26 = Oldinstance.UnknownInt26;
                    NewInstance.UnknownInt27 = Oldinstance.UnknownInt27;
                    NewInstance.UnknownInt28 = Oldinstance.UnknownInt28;
                    NewInstance.ModelID2 = Oldinstance.ModelID;
                    NewInstance.UnknownInt30 = Oldinstance.UnknownInt30;
                    NewInstance.UnknownInt31 = Oldinstance.UnknownInt31;
                    NewInstance.UnknownInt32 = Oldinstance.UnknownInt32;

                    //Xbox
                    NewInstance.LightIndex = Oldinstance.LightIndex;
                    NewInstance.LightStrength = Oldinstance.LightStrength;
                    NewInstance.UnknownInt35 = Oldinstance.UnknownInt35;
                    NewInstance.UnknownInt36 = Oldinstance.UnknownInt36;

                    NewInstance.LTGState = Oldinstance.LTGState;
                    pbdHandler.Instances.Add(NewInstance);

                    var TempUnknownHash = new HashDataUnknown();
                    TempUnknownHash.Hash = Oldinstance.Hash;
                    TempUnknownHash.ObjectUID = i;
                    pbdHandler.hashData.InstanceHash.Add(TempUnknownHash);

                    if (Oldinstance.IncludeSound && Oldinstance.Sounds != null && ADLGenerate)
                    {
                        var NewSound = new ADLHandler.HashSound();
                        NewSound.Hash = Oldinstance.Hash;
                        NewSound.Sound = new ADLHandler.SoundData();
                        NewSound.Sound.CollisonSound = Oldinstance.Sounds.Value.CollisonSound;
                        NewSound.Sound.ExternalSounds = new List<ADLHandler.ExternalSound>();

                        for (int a = 0; a < Oldinstance.Sounds.Value.ExternalSounds.Count; a++)
                        {
                            var NewExternalSound = new ADLHandler.ExternalSound();

                            NewExternalSound.EmitterType = Oldinstance.Sounds.Value.ExternalSounds[a].EmitterType;
                            NewExternalSound.SoundIndex = Oldinstance.Sounds.Value.ExternalSounds[a].SoundIndex;
                            NewExternalSound.Offset = ArrayConv.ArrayToVector3(Oldinstance.Sounds.Value.ExternalSounds[a].Offset);
                            NewExternalSound.Radius = Oldinstance.Sounds.Value.ExternalSounds[a].Radius;
                            NewExternalSound.U6 = Oldinstance.Sounds.Value.ExternalSounds[a].U6;
                            NewExternalSound.U7 = Oldinstance.Sounds.Value.ExternalSounds[a].U7;
                            NewExternalSound.U8 = Oldinstance.Sounds.Value.ExternalSounds[a].U8;
                            NewExternalSound.U9 = Oldinstance.Sounds.Value.ExternalSounds[a].U9;
                            NewExternalSound.U10 = Oldinstance.Sounds.Value.ExternalSounds[a].U10;
                            NewExternalSound.U11 = Oldinstance.Sounds.Value.ExternalSounds[a].U11;

                            NewSound.Sound.ExternalSounds.Add(NewExternalSound);

                        }

                        adlHandler.HashSounds.Add(NewSound);
                    }

                    if (SSFGenerate)
                    {
                        int CollsionIndex = -1;

                        if (Oldinstance.CollsionModelPaths != null)
                        {
                            if (Oldinstance.CollsionModelPaths.Length != 0)
                            {
                                //Make Collision and test if exists
                                var NewCollision = new SFHandler.CollisonModelPointer();
                                NewCollision.Models = new List<SFHandler.CollisonModel>();

                                for (int a = 0; a < Oldinstance.CollsionModelPaths.Length; a++)
                                {
                                    var NewCollisionModel = new SFHandler.CollisonModel();

                                    NewCollisionModel.MeshPath = Oldinstance.CollsionModelPaths[a];

                                    NewCollision.Models.Add(NewCollisionModel);
                                }

                                bool Test = false;
                                for (int a = 0; a < ssfHandler.CollisonModelPointers.Count; a++)
                                {
                                    if (ssfHandler.CollisonModelPointers[a].Models.Count == NewCollision.Models.Count)
                                    {
                                        for (int b = 0; b < ssfHandler.CollisonModelPointers[a].Models.Count; b++)
                                        {
                                            if (ssfHandler.CollisonModelPointers[a].Models[b].MeshPath == NewCollision.Models[b].MeshPath)
                                            {
                                                Test = true;
                                            }
                                            else
                                            {
                                                Test = false;
                                                break;
                                            }
                                        }
                                    }
                                    if (Test)
                                    {
                                        CollsionIndex = a;
                                        break;
                                    }
                                }

                                if (!Test)
                                {
                                    ssfHandler.CollisonModelPointers.Add(NewCollision);
                                    CollsionIndex = ssfHandler.CollisonModelPointers.Count - 1;
                                }
                            }
                        }
                        //Make Object Properties and Test if Exists
                        var NewObjectProperties = new SFHandler.ObjectPropertiesStruct();

                        NewObjectProperties.CollisionResponseMass = Oldinstance.CollisionResponseMass;
                        NewObjectProperties.PlayerBounce = Oldinstance.PlayerBounceAmmount;
                        NewObjectProperties.U2 = Oldinstance.U2;

                        //Turn Bools into U23/U24

                        int U23Convert = 0;

                        if (Oldinstance.Visable)
                        {
                            U23Convert += 1;
                        }
                        if (Oldinstance.PlayerCollision)
                        {
                            U23Convert += 32;
                        }
                        if (Oldinstance.PlayerBounce)
                        {
                            U23Convert += 128;
                        }

                        if (Oldinstance.Unknown241)
                        {
                            U23Convert += 4096;
                        }

                        if (Oldinstance.UVScroll)
                        {
                            U23Convert += 8192;
                        }

                        NewObjectProperties.BitFlags = U23Convert;

                        NewObjectProperties.SurfaceType = Oldinstance.SurfaceType;
                        NewObjectProperties.PhysicsIndex = Oldinstance.PhysicsIndex;
                        NewObjectProperties.EffectSlotIndex = Oldinstance.EffectSlotIndex;
                        NewObjectProperties.U8 = Oldinstance.U8;
                        NewObjectProperties.CollsionMode = Oldinstance.CollsionMode;
                        NewObjectProperties.CollisonModelIndex = CollsionIndex;

                        bool Test1 = false;
                        for (int a = 0; a < ssfHandler.ObjectProperties.Count; a++)
                        {
                            var TempProperties = ssfHandler.ObjectProperties[a];

                            if (NewObjectProperties.CollisionResponseMass == TempProperties.CollisionResponseMass &&
                                NewObjectProperties.PlayerBounce == TempProperties.PlayerBounce &&
                                NewObjectProperties.U2 == TempProperties.U2 &&
                                NewObjectProperties.BitFlags == TempProperties.BitFlags &&
                                NewObjectProperties.SurfaceType == TempProperties.SurfaceType &&
                                NewObjectProperties.PhysicsIndex == TempProperties.PhysicsIndex &&
                                NewObjectProperties.EffectSlotIndex == TempProperties.EffectSlotIndex &&
                                NewObjectProperties.U8 == TempProperties.U8 &&
                                NewObjectProperties.CollsionMode == Oldinstance.CollsionMode &&
                                NewObjectProperties.CollisonModelIndex == TempProperties.CollisonModelIndex
                                )
                            {
                                Test1 = true;
                                ssfHandler.InstanceState.Add(a);
                                break;
                            }

                        }


                        if (!Test1)
                        {
                            ssfHandler.ObjectProperties.Add(NewObjectProperties);
                            ssfHandler.InstanceState.Add(ssfHandler.ObjectProperties.Count - 1);
                        }

                    }

                    LinkerItem linkerItem = new LinkerItem();
                    linkerItem.Ref = 1;
                    linkerItem.UID = i;
                    linkerItem.Name = Oldinstance.InstanceName;
                    linkerItem.Hashvalue = MapHandler.GenerateHash(linkerItem.Name);
                    mapHandler.InternalInstances.Add(linkerItem);
                }
                pbdHandler.hashData.InstanceHash.Sort((s1, s2) => s1.Hash.CompareTo(s2.Hash));

                if (ADLGenerate && adlHandler.HashSounds.Count != 0)
                {
                    //ErrorManager.ErrorMessage = "Error with Sorting Instance Hash";
                    Console.WriteLine("Hash Sorting Sounds");
                    adlHandler.HashSounds.Sort((s1, s2) => s1.Hash.CompareTo(s2.Hash));

                    adlHandler.Save(ExportPath + ".adl");
                }

                //Rebuild PraticleInstances
                particleInstanceJson = new ParticleInstanceJsonHandler();
                particleInstanceJson = ParticleInstanceJsonHandler.Load(LoadPath + "/ParticleInstances.json");
                mapHandler.particelModels = new List<LinkerItem>();
                pbdHandler.particleInstances = new List<ParticleInstance>();
                for (int i = 0; i < particleInstanceJson.Particles.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Particle Instance (" + i + ") " + particleInstanceJson.Particles[i].ParticleName;
                    Console.WriteLine("Particle Instance: " + (i + 1) + "/" + particleInstanceJson.Particles.Count + " " + particleInstanceJson.Particles[i].ParticleName);
                    ParticleInstance TempParticle = new ParticleInstance();

                    Matrix4x4 scale = Matrix4x4.CreateScale(ArrayConv.ArrayToVector3(particleInstanceJson.Particles[i].Scale));
                    Matrix4x4 Rotation = Matrix4x4.CreateFromQuaternion(ArrayConv.ArrayToQuaternion(particleInstanceJson.Particles[i].Rotation));
                    Matrix4x4 matrix4X4 = Matrix4x4.Multiply(scale, Rotation);
                    matrix4X4.Translation = ArrayConv.ArrayToVector3(particleInstanceJson.Particles[i].Location);

                    TempParticle.matrix4X4 = matrix4X4;

                    TempParticle.ParticleModelIndex = particleInstanceJson.Particles[i].ParticleModelIndex;
                    TempParticle.LowestXYZ = ArrayConv.ArrayToVector3(particleInstanceJson.Particles[i].LowestXYZ);
                    TempParticle.HighestXYZ = ArrayConv.ArrayToVector3(particleInstanceJson.Particles[i].HighestXYZ);
                    TempParticle.UnknownInt8 = particleInstanceJson.Particles[i].UnknownInt8;
                    TempParticle.UnknownInt9 = particleInstanceJson.Particles[i].UnknownInt9;
                    TempParticle.UnknownInt10 = particleInstanceJson.Particles[i].UnknownInt10;
                    TempParticle.UnknownInt11 = particleInstanceJson.Particles[i].UnknownInt11;
                    TempParticle.UnknownInt12 = particleInstanceJson.Particles[i].UnknownInt12;
                    pbdHandler.particleInstances.Add(TempParticle);

                    LinkerItem linkerItem = new LinkerItem();
                    linkerItem.Ref = 1;
                    linkerItem.UID = i;
                    linkerItem.Name = particleInstanceJson.Particles[i].ParticleName;
                    linkerItem.Hashvalue = MapHandler.GenerateHash(linkerItem.Name);
                    mapHandler.ParticleInstances.Add(linkerItem);
                }

                //Rebuild Material Blocks
                prefabJsonHandler = new ModelJsonHandler();
                prefabJsonHandler = ModelJsonHandler.Load(LoadPath + "/Models.json");
                pbdHandler.materialBlocks = new List<MaterialBlock>();
                for (int i = 0; i < prefabJsonHandler.Models.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Rebuilding Material Blocks (" + i + ") ";
                    Console.WriteLine("Materials Animations: " + (i + 1) + "/" + prefabJsonHandler.Models.Count);
                    var TempPrefab = prefabJsonHandler.Models[i];
                    var NewMaterialBlock = new MaterialBlock();

                    NewMaterialBlock.ints = new List<int>();

                    for (int a = 0; a < prefabJsonHandler.Models[i].ModelObjects.Count; a++)
                    {
                        var TempObject = TempPrefab.ModelObjects[a];
                        for (int b = 0; b < prefabJsonHandler.Models[i].ModelObjects[a].MeshData.Count; b++)
                        {
                            var TempMesh = TempObject.MeshData[b];
                            NewMaterialBlock.ints.Add(prefabJsonHandler.Models[i].ModelObjects[a].MeshData[b].MaterialID);

                            TempMesh.MaterialID = NewMaterialBlock.ints.Count - 1;

                            TempObject.MeshData[b] = TempMesh;
                        }
                        TempPrefab.ModelObjects[a] = TempObject;
                    }
                    prefabJsonHandler.Models[i] = TempPrefab;
                    pbdHandler.materialBlocks.Add(NewMaterialBlock);
                }

                //Rebuild Prefabs
                pbdHandler.modelData = new List<Models>();
                mapHandler.Models = new List<LinkerItem>();
                for (int i = 0; i < prefabJsonHandler.Models.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Material Blocks (" + i + ") " + prefabJsonHandler.Models[i].ModelName;
                    Console.WriteLine("Models: " + (i + 1) + "/" + prefabJsonHandler.Models.Count + " " + prefabJsonHandler.Models[i].ModelName);
                    var NewPrefab = new Models();
                    var TempPrefab = prefabJsonHandler.Models[i];
                    NewPrefab.MaterialBlockID = i;
                    NewPrefab.Unknown3 = prefabJsonHandler.Models[i].Unknown3;
                    NewPrefab.AnimTime = prefabJsonHandler.Models[i].AnimTime;

                    //MeshCount
                    //VertexCount
                    //TristirpCount
                    //Unknown4
                    //NonTriCunt

                    NewPrefab.ModelObjects = new List<ObjectHeader>();
                    for (int a = 0; a < TempPrefab.ModelObjects.Count; a++)
                    {
                        var TempObject = TempPrefab.ModelObjects[a];
                        var NewObject = new ObjectHeader();
                        NewObject.ParentID = TempObject.ParentID;

                        if (TempObject.IncludeMatrix)
                        {
                            NewObject.IncludeMatrix = true;
                            Matrix4x4 scale = Matrix4x4.CreateScale(ArrayConv.ArrayToVector3(TempObject.Scale));
                            Matrix4x4 Rotation = Matrix4x4.CreateFromQuaternion(ArrayConv.ArrayToQuaternion(TempObject.Rotation));
                            Matrix4x4 matrix4X4 = Matrix4x4.Multiply(scale, Rotation);

                            matrix4X4.Translation = ArrayConv.ArrayToVector3(TempObject.Position);
                            NewObject.matrix4X4 = matrix4X4;
                        }

                        ObjectData NewObjectData = new ObjectData();

                        NewObjectData.Flags = TempObject.Flags;
                        //MeshCount
                        //FaceCount

                        if (TempObject.MeshData.Count != 0)
                        {
                            NewObjectData.MeshOffsets = new List<MeshOffsets>();

                            for (int b = 0; b < TempObject.MeshData.Count; b++)
                            {
                                var NewMeshOffset = new MeshOffsets();
                                NewMeshOffset.MaterialBlockPos = TempObject.MeshData[b].MaterialID;
                                NewMeshOffset.MeshPath = TempObject.MeshData[b].MeshPath;
                                NewObjectData.MeshOffsets.Add(NewMeshOffset);
                            }
                        }

                        if (TempObject.IncludeAnimation && TempObject.Animation != null)
                        {
                            NewObject.IncludeAnimation = true;
                            NewObject.objectAnimation = new ObjectAnimation();
                            NewObject.objectAnimation.BasePosition = ArrayConv.ArrayToVector3(TempObject.Animation.Value.BasePosition);
                            NewObject.objectAnimation.BaseRotation = ArrayConv.ArrayToVector3(TempObject.Animation.Value.BaseRotation);

                            NewObject.objectAnimation.AnimationAction = TempObject.Animation.Value.AnimationAction;
                            NewObject.objectAnimation.animationEntries = new List<AnimationEntry>();
                            if (TempObject.Animation.Value.AnimationEntries != null)
                            {
                                for (int b = 0; b < TempObject.Animation.Value.AnimationEntries.Count; b++)
                                {
                                    var TempAnimationEntry = TempObject.Animation.Value.AnimationEntries[b];
                                    var NewAnimationEntry = new AnimationEntry();
                                    NewAnimationEntry.animationMaths = new List<AnimationMath>();
                                    for (int c = 0; c < TempAnimationEntry.AnimationMaths.Count; c++)
                                    {
                                        var TempAnimationMaths = TempAnimationEntry.AnimationMaths[c];
                                        var NewAnimationMath = new AnimationMath();

                                        NewAnimationMath.Coefficient1 = TempAnimationMaths.Coefficient1;
                                        NewAnimationMath.Coefficient2 = TempAnimationMaths.Coefficient2;
                                        NewAnimationMath.Coefficient3 = TempAnimationMaths.Coefficient3;
                                        NewAnimationMath.Coefficient4 = TempAnimationMaths.Coefficient4;
                                        NewAnimationMath.StartTime = TempAnimationMaths.StartTime;
                                        NewAnimationMath.EndTime = TempAnimationMaths.EndTime;


                                        NewAnimationEntry.animationMaths.Add(NewAnimationMath);
                                    }

                                    NewObject.objectAnimation.animationEntries.Add(NewAnimationEntry);
                                }
                            }
                        }

                        NewObject.objectData = NewObjectData;

                        NewPrefab.ModelObjects.Add(NewObject);
                    }
                    pbdHandler.modelData.Add(NewPrefab);

                    LinkerItem linkerItem = new LinkerItem();
                    linkerItem.Ref = 1;
                    linkerItem.UID = i;
                    linkerItem.Name = prefabJsonHandler.Models[i].ModelName;
                    linkerItem.Hashvalue = MapHandler.GenerateHash(linkerItem.Name);
                    mapHandler.Models.Add(linkerItem);

                }

                //Rebuild Materials
                materialJson = new MaterialJsonHandler();
                materialJson = MaterialJsonHandler.Load(LoadPath + "/Materials.json");
                pbdHandler.materials = new List<TrickyMaterial>();
                pbdHandler.textureFlipbooks = new List<TextureFlipbook>();
                mapHandler.Materials = new List<LinkerItem>();
                for (int i = 0; i < materialJson.Materials.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Material (" + i + ") " + materialJson.Materials[i].MaterialName;
                    Console.WriteLine("Materials: " + (i + 1) + "/" + prefabJsonHandler.Models.Count + " " + materialJson.Materials[i].MaterialName);

                    var NewMaterial = new TrickyMaterial();

                    if (materialJson.Materials[i].TexturePath != "" && materialJson.Materials[i].TexturePath != null)
                    {
                        if (ImageFiles.Contains(materialJson.Materials[i].TexturePath))
                        {
                            NewMaterial.TextureID = ImageFiles.IndexOf(materialJson.Materials[i].TexturePath);
                        }
                        else
                        {
                            // A texture name outside the current list mints the next index. When the texture
                            // bank is not regenerated alongside (SSHGenerate off, e.g. a seeded verbatim
                            // bank), that index has no page behind it and ships dangling.
                            if (!SSHGenerate)
                                Console.WriteLine($"WARN: material {materialJson.Materials[i].MaterialName} references texture '{materialJson.Materials[i].TexturePath}' not in the texture list - index {ImageFiles.Count} has no page in a bank that is not regenerated.");
                            ImageFiles.Add(materialJson.Materials[i].TexturePath);
                            NewMaterial.TextureID = ImageFiles.Count - 1;
                        }
                    }
                    else
                    {
                        NewMaterial.TextureID = -1;
                    }

                    NewMaterial.UnknownInt2 = materialJson.Materials[i].UnknownInt2;
                    NewMaterial.UnknownInt3 = materialJson.Materials[i].UnknownInt3;
                    NewMaterial.UnknownFloat1 = materialJson.Materials[i].UnknownFloat1;
                    NewMaterial.UnknownFloat2 = materialJson.Materials[i].UnknownFloat2;
                    NewMaterial.UnknownFloat3 = materialJson.Materials[i].UnknownFloat3;
                    NewMaterial.UnknownFloat4 = materialJson.Materials[i].UnknownFloat4;
                    NewMaterial.UnknownInt8 = materialJson.Materials[i].UnknownInt8;
                    NewMaterial.UnknownFloat5 = materialJson.Materials[i].UnknownFloat5;

                    NewMaterial.UnknownFloat6 = materialJson.Materials[i].UnknownFloat6;
                    NewMaterial.UnknownFloat7 = materialJson.Materials[i].UnknownFloat7;
                    NewMaterial.UnknownFloat8 = materialJson.Materials[i].UnknownFloat8;

                    NewMaterial.UnknownInt13 = materialJson.Materials[i].UnknownInt13;
                    NewMaterial.UnknownInt14 = materialJson.Materials[i].UnknownInt14;
                    NewMaterial.UnknownInt15 = materialJson.Materials[i].UnknownInt15;
                    NewMaterial.UnknownInt16 = materialJson.Materials[i].UnknownInt16;
                    NewMaterial.UnknownInt17 = materialJson.Materials[i].UnknownInt17;
                    NewMaterial.AppearanceFlags = materialJson.Materials[i].AppearanceFlags;

                    if (materialJson.Materials[i].TextureFlipbook != null)
                    {
                        if (materialJson.Materials[i].TextureFlipbook.Count != 0)
                        {
                            TextureFlipbook textureFlipbook = new TextureFlipbook();
                            textureFlipbook.ImagePositions = new List<int>();

                            for (int a = 0; a < materialJson.Materials[i].TextureFlipbook.Count; a++)
                            {
                                if (ImageFiles.Contains(materialJson.Materials[i].TextureFlipbook[a]))
                                {
                                    textureFlipbook.ImagePositions.Add(ImageFiles.IndexOf(materialJson.Materials[i].TextureFlipbook[a]));
                                }
                                else
                                {
                                    if (!SSHGenerate)
                                        Console.WriteLine($"WARN: material {materialJson.Materials[i].MaterialName} flipbook references texture '{materialJson.Materials[i].TextureFlipbook[a]}' not in the texture list - index {ImageFiles.Count} has no page in a bank that is not regenerated.");
                                    ImageFiles.Add(materialJson.Materials[i].TextureFlipbook[a]);
                                    textureFlipbook.ImagePositions.Add(ImageFiles.Count - 1);
                                }
                            }
                            pbdHandler.textureFlipbooks.Add(textureFlipbook);
                            NewMaterial.TextureFlipbookID = pbdHandler.textureFlipbooks.Count - 1;
                        }
                        else
                        {
                            NewMaterial.TextureFlipbookID = -1;
                        }
                    }
                    else
                    {
                        NewMaterial.TextureFlipbookID = -1;
                    }

                    NewMaterial.UnknownInt20 = materialJson.Materials[i].UnknownInt20;

                    pbdHandler.materials.Add(NewMaterial);

                    LinkerItem linkerItem = new LinkerItem();
                    linkerItem.Name = materialJson.Materials[i].MaterialName;
                    linkerItem.Ref = -1; //FIX Later
                    linkerItem.UID = i;
                    linkerItem.Hashvalue = MapHandler.GenerateHash(linkerItem.Name);
                    mapHandler.Materials.Add(linkerItem);
                }

                //Rebuild Lights
                lightJsonHandler = new LightJsonHandler();
                lightJsonHandler = LightJsonHandler.Load(LoadPath + "/Lights.json");
                pbdHandler.lights = new List<Light>();
                mapHandler.Lights = new List<LinkerItem>();
                pbdHandler.hashData.LightsHash = new List<HashDataUnknown>();
                for (int i = 0; i < lightJsonHandler.Lights.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Light (" + i + ") " + lightJsonHandler.Lights[i].LightName;
                    Console.WriteLine("Light: " + (i + 1) + "/" + lightJsonHandler.Lights.Count + " " + lightJsonHandler.Lights[i].LightName);

                    Light TempLight = new Light();
                    TempLight.Type = lightJsonHandler.Lights[i].Type;
                    TempLight.spriteRes = lightJsonHandler.Lights[i].SpriteRes;
                    TempLight.Brightness = lightJsonHandler.Lights[i].Brightness;
                    TempLight.UnknownInt1 = lightJsonHandler.Lights[i].UnknownInt1;
                    TempLight.Colour = ArrayConv.ArrayToVector3(lightJsonHandler.Lights[i].Colour);
                    TempLight.Direction = ArrayConv.ArrayToVector3(lightJsonHandler.Lights[i].Direction);
                    TempLight.Position = ArrayConv.ArrayToVector3(lightJsonHandler.Lights[i].Position);
                    TempLight.LowestXYZ = ArrayConv.ArrayToVector3(lightJsonHandler.Lights[i].LowestXYZ);
                    TempLight.HighestXYZ = ArrayConv.ArrayToVector3(lightJsonHandler.Lights[i].HighestXYZ);
                    TempLight.OuterConeCosine = lightJsonHandler.Lights[i].OuterConeCosine;
                    TempLight.UnknownInt2 = lightJsonHandler.Lights[i].UnknownInt2;
                    TempLight.UnknownFloat3 = lightJsonHandler.Lights[i].UnknownFloat3;
                    TempLight.UnknownInt3 = lightJsonHandler.Lights[i].UnknownInt3;

                    pbdHandler.lights.Add(TempLight);

                    var TempUnknownHash = new HashDataUnknown();
                    TempUnknownHash.Hash = lightJsonHandler.Lights[i].Hash;
                    TempUnknownHash.ObjectUID = i;
                    pbdHandler.hashData.LightsHash.Add(TempUnknownHash);

                    LinkerItem linkerItem = new LinkerItem();
                    linkerItem.Ref = 1;
                    linkerItem.UID = i;
                    linkerItem.Name = lightJsonHandler.Lights[i].LightName;
                    linkerItem.Hashvalue = MapHandler.GenerateHash(linkerItem.Name);
                    mapHandler.Lights.Add(linkerItem);

                }
                pbdHandler.hashData.LightsHash.Sort((s1, s2) => s1.Hash.CompareTo(s2.Hash));

                //Rebuild Particle Model
                particleModelJsonHandler = new ParticleModelJsonHandler();
                particleModelJsonHandler = ParticleModelJsonHandler.Load(LoadPath + "/ParticleModels.json");
                pbdHandler.particleModels = new List<ParticleModel>();
                mapHandler.particelModels = new List<LinkerItem>();
                for (int i = 0; i < particleModelJsonHandler.ParticlePrefabs.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Particle Model (" + i + ") " + particleModelJsonHandler.ParticlePrefabs[i].ParticleModelName;
                    Console.WriteLine("Particle Model: " + (i + 1) + "/" + particleModelJsonHandler.ParticlePrefabs.Count + " " + particleModelJsonHandler.ParticlePrefabs[i].ParticleModelName);

                    var ParticleModel = new ParticleModel();

                    ParticleModel.ParticleObjectHeaders = new List<ParticleObjectHeader>();

                    for (int a = 0; a < particleModelJsonHandler.ParticlePrefabs[i].ParticleObjectHeaders.Count; a++)
                    {
                        var NewParticleHeader = new ParticleObjectHeader();

                        NewParticleHeader.U1 = -1;
                        NewParticleHeader.U4 = -1;

                        NewParticleHeader.ParticleObject = new ParticleObject();
                        NewParticleHeader.ParticleObject.LowestXYZ = ArrayConv.ArrayToVector3(particleModelJsonHandler.ParticlePrefabs[i].ParticleObjectHeaders[a].ParticleObject.LowestXYZ);
                        NewParticleHeader.ParticleObject.HighestXYZ = ArrayConv.ArrayToVector3(particleModelJsonHandler.ParticlePrefabs[i].ParticleObjectHeaders[a].ParticleObject.HighestXYZ);
                        NewParticleHeader.ParticleObject.U1 = particleModelJsonHandler.ParticlePrefabs[i].ParticleObjectHeaders[a].ParticleObject.U1;
                        NewParticleHeader.ParticleObject.animationFrames = new List<AnimationFrames>();

                        for (int b = 0; b < particleModelJsonHandler.ParticlePrefabs[i].ParticleObjectHeaders[a].ParticleObject.AnimationFrames.Count; b++)
                        {
                            var NewAnimation = new AnimationFrames();
                            NewAnimation.Position = ArrayConv.ArrayToVector3(particleModelJsonHandler.ParticlePrefabs[i].ParticleObjectHeaders[a].ParticleObject.AnimationFrames[b].Position);
                            NewAnimation.Rotation = ArrayConv.ArrayToVector3(particleModelJsonHandler.ParticlePrefabs[i].ParticleObjectHeaders[a].ParticleObject.AnimationFrames[b].Rotation);
                            NewAnimation.Radius = particleModelJsonHandler.ParticlePrefabs[i].ParticleObjectHeaders[a].ParticleObject.AnimationFrames[b].Radius;
                            NewParticleHeader.ParticleObject.animationFrames.Add(NewAnimation);
                        }

                        ParticleModel.ParticleObjectHeaders.Add(NewParticleHeader);
                    }


                    pbdHandler.particleModels.Add(ParticleModel);

                    LinkerItem linkerItem = new LinkerItem();
                    linkerItem.Ref = 1;
                    linkerItem.UID = i;
                    linkerItem.Name = particleModelJsonHandler.ParticlePrefabs[i].ParticleModelName;
                    linkerItem.Hashvalue = MapHandler.GenerateHash(linkerItem.Name);
                    mapHandler.particelModels.Add(linkerItem);
                }

                //Rebuild Camera
                cameraJSONHandler = new CameraJSONHandler();
                cameraJSONHandler = CameraJSONHandler.Load(LoadPath + "/Cameras.json");
                pbdHandler.Cameras = new List<CameraInstance>();
                pbdHandler.hashData.CameraHash = new List<HashDataUnknown>();
                mapHandler.Cameras = new List<LinkerItem>();
                for (int i = 0; i < cameraJSONHandler.Cameras.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Camera (" + i + ") " + cameraJSONHandler.Cameras[i].CameraName;
                    Console.WriteLine("Camera: " + (i + 1) + "/" + cameraJSONHandler.Cameras.Count + " " + cameraJSONHandler.Cameras[i].CameraName);

                    var TempCamera = cameraJSONHandler.Cameras[i];
                    var NewCameraInstance = new CameraInstance();

                    NewCameraInstance.Translation = ArrayConv.ArrayToVector3(TempCamera.Translation);
                    NewCameraInstance.Rotation = ArrayConv.ArrayToVector3(TempCamera.Rotation);
                    NewCameraInstance.Type = TempCamera.Type;
                    NewCameraInstance.FocalLength = TempCamera.FocalLength;
                    NewCameraInstance.AspectRatio = TempCamera.AspectRatio;
                    NewCameraInstance.Aperture = ArrayConv.ArrayToVector2(TempCamera.Aperture);
                    NewCameraInstance.ClipPlane = ArrayConv.ArrayToVector2(TempCamera.ClipPlane);
                    NewCameraInstance.IntrestPoint = ArrayConv.ArrayToVector3(TempCamera.IntrestPoint);
                    NewCameraInstance.UpVector = ArrayConv.ArrayToVector3(TempCamera.UpVector);
                    NewCameraInstance.AnimTime = TempCamera.AnimTime;

                    NewCameraInstance.AnimationInitial = new CameraAnimationInitial();
                    NewCameraInstance.AnimationInitial.InitialPosition = ArrayConv.ArrayToVector3(TempCamera.InitialPosition);
                    NewCameraInstance.AnimationInitial.InitalRotation = ArrayConv.ArrayToVector3(TempCamera.InitalRotation);
                    NewCameraInstance.AnimationInitial.U0 = TempCamera.U0;

                    NewCameraInstance.AnimationInitial.AnimationHeaders = new List<CameraAnimationHeader>();

                    for (int a = 0; a < TempCamera.AnimationHeaders.Count; a++)
                    {
                        var NewAnimHeader = new CameraAnimationHeader();
                        NewAnimHeader.Action = TempCamera.AnimationHeaders[a].Action;
                        NewAnimHeader.AnimationDatas = new List<CameraAnimationData>();

                        for (int b = 0; b < TempCamera.AnimationHeaders[a].AnimationDatas.Count; b++)
                        {
                            var TempAnimationData = TempCamera.AnimationHeaders[a].AnimationDatas[b];
                            var NewAnimationData = new CameraAnimationData();

                            NewAnimationData.Translation = ArrayConv.ArrayToVector3(TempAnimationData.Translation);
                            NewAnimationData.Rotation = ArrayConv.ArrayToVector3(TempAnimationData.Rotation);

                            NewAnimHeader.AnimationDatas.Add(NewAnimationData);
                        }
                        NewCameraInstance.AnimationInitial.AnimationHeaders.Add(NewAnimHeader);
                    }

                    pbdHandler.Cameras.Add(NewCameraInstance);

                    LinkerItem linkerItem = new LinkerItem();
                    linkerItem.Ref = 1;
                    linkerItem.UID = i;
                    linkerItem.Name = cameraJSONHandler.Cameras[i].CameraName;
                    linkerItem.Hashvalue = MapHandler.GenerateHash(linkerItem.Name);

                    var TempUnknownHash = new HashDataUnknown();
                    TempUnknownHash.Hash = TempCamera.Hash;
                    TempUnknownHash.ObjectUID = i;
                    pbdHandler.hashData.CameraHash.Add(TempUnknownHash);


                    mapHandler.Cameras.Add(linkerItem);
                }
                pbdHandler.hashData.CameraHash.Sort((s1, s2) => s1.Hash.CompareTo(s2.Hash));
            }
            #endregion

            if (MAPGenerate)
            {
                //ErrorManager.ErrorMessage = "Error with Generating .Map";

                Console.WriteLine("Saving Map File");
                mapHandler.Save(ExportPath + ".map");
            }

            if (PBDGenerate || LTGGenerate)
            {
                //ErrorManager.ErrorMessage = "Error with Importing Meshes";
                Console.WriteLine("Importing Meshes");
                if (consoleVersion == ConsoleVersion.Xbox)
                {
                    pbdHandler.ImportMeshesXbox(LoadPath + "\\Meshes");
                }
                else
                {
                    pbdHandler.ImportMeshes(LoadPath + "\\Meshes");
                }
                //ErrorManager.ErrorMessage = "Error Generating PDB BBoxes";
                Console.WriteLine("Generating BD BBoxes");
                pbdHandler.RegenerateLowestAndHighest();
            }

            if (LTGGenerate)
            {
                LTGHandler ltgHandler = new LTGHandler();
                //ErrorManager.ErrorMessage = "Error Generating LTG";
                Console.WriteLine("Generating LTG File");
                if (LTGGenerateMode == 0)
                {
                    ltgHandler.RegenerateCentreLTG(pbdHandler);
                }
                else if (LTGGenerateMode == 1)
                {
                    ltgHandler.RegenerateOriginLTG(pbdHandler);
                }
                else
                {
                    ltgHandler.RegenerateCentreLTG(pbdHandler);
                }

                Vector3 BboxLower = new Vector3(trickyConfig.BBox[0, 0], trickyConfig.BBox[0, 1], trickyConfig.BBox[0, 2]);
                Vector3 BboxHigher = new Vector3(trickyConfig.BBox[1, 0], trickyConfig.BBox[1, 1], trickyConfig.BBox[1, 2]);
                if (BboxLower != Vector3.Zero && BboxHigher != Vector3.Zero)
                {
                    ltgHandler.WorldBounds1 = BboxLower;
                    ltgHandler.WorldBounds2 = BboxHigher;
                    ltgHandler.WorldBounds3 = Vector3.Lerp(BboxLower, BboxHigher, 0.5f);
                }

                //ErrorManager.ErrorMessage = "Error Saving LTG";
                Console.WriteLine("Saving LTG File");
                ltgHandler.SaveLTGFile(ExportPath + ".ltg");
            }

            if (PBDGenerate)
            {
                //Not a used value
                pbdHandler.NumTextures = ImageFiles.Count;

                //Port Back LTG Group

                //ErrorManager.ErrorMessage = "Error Saving PDB File";
                Console.WriteLine("Saving PDB File");
                pbdHandler.Save(ExportPath, consoleVersion);
            }

            if (AIPGenerate)
            {
                //Edit AIP
                //AIPSOPJsonHandler aipJsonHandler = AIPSOPJsonHandler.Load(LoadPath + "/AIP.json");
                AIPSOPHandler aipHandler = new AIPSOPHandler();
                AIPSOPJsonHandler aip = new AIPSOPJsonHandler();
                aip = AIPSOPJsonHandler.Load(LoadPath + "/AIP.json");

                aipHandler.AIPath = new AIPSOPHandler.TypeA();
                aipHandler.AIPath.StartPosList = aip.StartPosList;
                aipHandler.AIPath.PathAs = new List<AIPSOPHandler.PathA>();
                for (int i = 0; i < aip.AIPaths.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with AIP AI Path (" + i + ") " + aip.AIPaths[i].Name;
                    Console.WriteLine("AI Paths: " + (i + 1) + "/" + aip.AIPaths.Count);
                    var NewAIPATH = new AIPSOPHandler.PathA();

                    NewAIPATH.Type = 2;
                    NewAIPATH.U1 = 100;
                    NewAIPATH.U2 = 4;
                    NewAIPATH.Rating = aip.AIPaths[i].Rating;
                    NewAIPATH.U4 = 101;
                    NewAIPATH.U5 = 4;
                    NewAIPATH.Respawnable = aip.AIPaths[i].Respawnable ? 1 : 0;

                    NewAIPATH.PathPos = ArrayConv.ArrayToVector3(aip.AIPaths[i].PathPos);

                    List<Vector3> Points = new List<Vector3>();
                    Points.Add(new Vector3(0, 0, 0));
                    for (int a = 0; a < aip.AIPaths[i].PathPoints.GetLength(0); a++)
                    {
                        Points.Add(new Vector3(aip.AIPaths[i].PathPoints[a, 0], aip.AIPaths[i].PathPoints[a, 1], aip.AIPaths[i].PathPoints[a, 2]));
                    }

                    AIPSOPHandler.ComputePathBounds(NewAIPATH.PathPos, Points, out NewAIPATH.BBoxMin, out NewAIPATH.BBoxMax);

                    NewAIPATH.VectorPoints = AIPSOPHandler.GenerateNewVectors(Points);

                    NewAIPATH.PathEvents = new List<AIPSOPHandler.PathEvent>();
                    for (int a = 0; a < aip.AIPaths[i].PathEvents.Count; a++)
                    {
                        var NewStruct = new AIPSOPHandler.PathEvent();
                        NewStruct.EventType = aip.AIPaths[i].PathEvents[a].EventType;
                        NewStruct.EventValue = aip.AIPaths[i].PathEvents[a].EventValue;
                        NewStruct.EventStart = aip.AIPaths[i].PathEvents[a].EventStart;
                        NewStruct.EventEnd = aip.AIPaths[i].PathEvents[a].EventEnd;
                        NewAIPATH.PathEvents.Add(NewStruct);
                    }

                    aipHandler.AIPath.PathAs.Add(NewAIPATH);
                }

                aipHandler.RaceLine = new AIPSOPHandler.TypeB();
                aipHandler.RaceLine.PathBs = new List<AIPSOPHandler.PathB>();
                aipHandler.RaceLine.U0 = 1;
                for (int i = 0; i < aip.RaceLines.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with AIP Race Line (" + i + ") " + aip.RaceLines[i].Name;
                    Console.WriteLine("Race Line Paths: " + (i + 1) + "/" + aip.RaceLines.Count);
                    var NewAIPATH = new AIPSOPHandler.PathB();

                    NewAIPATH.Type = 1;
                    NewAIPATH.U0 = 0;
                    NewAIPATH.U1 = 4;
                    NewAIPATH.DistanceToFinish = aip.RaceLines[i].DistanceToFinish;

                    NewAIPATH.PathPos = ArrayConv.ArrayToVector3(aip.RaceLines[i].PathPos);

                    List<Vector3> Points = new List<Vector3>();
                    Points.Add(new Vector3(0, 0, 0));
                    for (int a = 0; a < aip.RaceLines[i].PathPoints.GetLength(0); a++)
                    {
                        Points.Add(new Vector3(aip.RaceLines[i].PathPoints[a, 0], aip.RaceLines[i].PathPoints[a, 1], aip.RaceLines[i].PathPoints[a, 2]));
                    }

                    AIPSOPHandler.ComputePathBounds(NewAIPATH.PathPos, Points, out NewAIPATH.BBoxMin, out NewAIPATH.BBoxMax);

                    NewAIPATH.VectorPoints = AIPSOPHandler.GenerateNewVectors(Points);

                    NewAIPATH.PathEvents = new List<AIPSOPHandler.PathEvent>();
                    for (int a = 0; a < aip.RaceLines[i].PathEvents.Count; a++)
                    {
                        var NewStruct = new AIPSOPHandler.PathEvent();
                        NewStruct.EventType = aip.RaceLines[i].PathEvents[a].EventType;
                        NewStruct.EventValue = aip.RaceLines[i].PathEvents[a].EventValue;
                        NewStruct.EventStart = aip.RaceLines[i].PathEvents[a].EventStart;
                        NewStruct.EventEnd = aip.RaceLines[i].PathEvents[a].EventEnd;
                        NewAIPATH.PathEvents.Add(NewStruct);
                    }

                    aipHandler.RaceLine.PathBs.Add(NewAIPATH);
                }
                Console.WriteLine("Saving AIP File");
                aipHandler.SaveAIPSOP(ExportPath + ".aip");
            }

            if (SOPGenerate)
            {
                //Edit AIP
                //AIPSOPJsonHandler aipJsonHandler = AIPSOPJsonHandler.Load(LoadPath + "/AIP.json");
                AIPSOPHandler sopHandler = new AIPSOPHandler();
                AIPSOPJsonHandler sop = new AIPSOPJsonHandler();
                sop = AIPSOPJsonHandler.Load(LoadPath + "/SOP.json");

                sopHandler.AIPath = new AIPSOPHandler.TypeA();
                sopHandler.AIPath.StartPosList = sop.StartPosList;
                sopHandler.AIPath.PathAs = new List<AIPSOPHandler.PathA>();
                for (int i = 0; i < sop.AIPaths.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with SOP AI Path (" + i + ") " + sop.AIPaths[i].Name;
                    Console.WriteLine("SOP AI Paths: " + (i + 1) + "/" + sop.AIPaths.Count);
                    var NewAIPATH = new AIPSOPHandler.PathA();

                    NewAIPATH.Type = 2;
                    NewAIPATH.U1 = 100;
                    NewAIPATH.U2 = 4;
                    NewAIPATH.Rating = sop.AIPaths[i].Rating;
                    NewAIPATH.U4 = 101;
                    NewAIPATH.U5 = 4;
                    NewAIPATH.Respawnable = sop.AIPaths[i].Respawnable ? 1 : 0;

                    NewAIPATH.PathPos = ArrayConv.ArrayToVector3(sop.AIPaths[i].PathPos);

                    List<Vector3> Points = new List<Vector3>();
                    Points.Add(new Vector3(0, 0, 0));
                    for (int a = 0; a < sop.AIPaths[i].PathPoints.GetLength(0); a++)
                    {
                        Points.Add(new Vector3(sop.AIPaths[i].PathPoints[a, 0], sop.AIPaths[i].PathPoints[a, 1], sop.AIPaths[i].PathPoints[a, 2]));
                    }

                    AIPSOPHandler.ComputePathBounds(NewAIPATH.PathPos, Points, out NewAIPATH.BBoxMin, out NewAIPATH.BBoxMax);

                    NewAIPATH.VectorPoints = AIPSOPHandler.GenerateNewVectors(Points);

                    NewAIPATH.PathEvents = new List<AIPSOPHandler.PathEvent>();
                    for (int a = 0; a < sop.AIPaths[i].PathEvents.Count; a++)
                    {
                        var NewStruct = new AIPSOPHandler.PathEvent();
                        NewStruct.EventType = sop.AIPaths[i].PathEvents[a].EventType;
                        NewStruct.EventValue = sop.AIPaths[i].PathEvents[a].EventValue;
                        NewStruct.EventStart = sop.AIPaths[i].PathEvents[a].EventStart;
                        NewStruct.EventEnd = sop.AIPaths[i].PathEvents[a].EventEnd;
                        NewAIPATH.PathEvents.Add(NewStruct);
                    }

                    sopHandler.AIPath.PathAs.Add(NewAIPATH);
                }

                sopHandler.RaceLine = new AIPSOPHandler.TypeB();
                sopHandler.RaceLine.PathBs = new List<AIPSOPHandler.PathB>();
                sopHandler.RaceLine.U0 = 1;
                for (int i = 0; i < sop.RaceLines.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with SOP Race Line (" + i + ") " + sop.RaceLines[i].Name;
                    Console.WriteLine("SOP Race Line Paths: " + (i + 1) + "/" + sop.RaceLines.Count);

                    var NewAIPATH = new AIPSOPHandler.PathB();

                    NewAIPATH.Type = 1;
                    NewAIPATH.U0 = 0;
                    NewAIPATH.U1 = 4;
                    NewAIPATH.DistanceToFinish = sop.RaceLines[i].DistanceToFinish;

                    NewAIPATH.PathPos = ArrayConv.ArrayToVector3(sop.RaceLines[i].PathPos);

                    List<Vector3> Points = new List<Vector3>();
                    Points.Add(new Vector3(0, 0, 0));
                    for (int a = 0; a < sop.RaceLines[i].PathPoints.GetLength(0); a++)
                    {
                        Points.Add(new Vector3(sop.RaceLines[i].PathPoints[a, 0], sop.RaceLines[i].PathPoints[a, 1], sop.RaceLines[i].PathPoints[a, 2]));
                    }

                    AIPSOPHandler.ComputePathBounds(NewAIPATH.PathPos, Points, out NewAIPATH.BBoxMin, out NewAIPATH.BBoxMax);

                    NewAIPATH.VectorPoints = AIPSOPHandler.GenerateNewVectors(Points);

                    NewAIPATH.PathEvents = new List<AIPSOPHandler.PathEvent>();
                    for (int a = 0; a < sop.RaceLines[i].PathEvents.Count; a++)
                    {
                        var NewStruct = new AIPSOPHandler.PathEvent();
                        NewStruct.EventType = sop.RaceLines[i].PathEvents[a].EventType;
                        NewStruct.EventValue = sop.RaceLines[i].PathEvents[a].EventValue;
                        NewStruct.EventStart = sop.RaceLines[i].PathEvents[a].EventStart;
                        NewStruct.EventEnd = sop.RaceLines[i].PathEvents[a].EventEnd;
                        NewAIPATH.PathEvents.Add(NewStruct);
                    }

                    sopHandler.RaceLine.PathBs.Add(NewAIPATH);
                }

                Console.WriteLine("Saving SOP File");
                sopHandler.SaveAIPSOP(ExportPath + ".sop");
            }

            if (SSHGenerate)
            {
                //Build Textures
                OldShapeHandler TextureHandler = new OldShapeHandler();
                TextureHandler.Format = "G278";

                for (int i = 0; i < ImageFiles.Count; i++)
                {
                    Console.WriteLine("Textures: " + (i + 1) + "/" + ImageFiles.Count);
                    if (consoleVersion == ConsoleVersion.PS2)
                    {
                        //PS2 Might need scaling Check
                        TextureHandler.AddImage(OldShapeHandler.MatrixType.EightBit, i.ToString().PadLeft(4, '0'), LoadPath + "/Textures/" + ImageFiles[i]);
                        TextureHandler.DarkenImage(i);
                        var temp = TextureHandler.ShapeImages[i];
                        temp.AlphaFix = true;
                        TextureHandler.ShapeImages[i] = temp;
                    }
                    if(consoleVersion == ConsoleVersion.Xbox)
                    {
                        //Double Check BC1
                        TextureHandler.AddImage(OldShapeHandler.MatrixType.BC1, i.ToString().PadLeft(4, '0'), LoadPath + "/Textures/" + ImageFiles[i]);
                    }
                }
                //ErrorManager.ErrorMessage = "Error with Saving SSH Texture File";
                Console.WriteLine("Saving Texture File (May take some time if textures havent been processed before hand)");
                if (consoleVersion == ConsoleVersion.PS2)
                {
                    TextureHandler.SaveShape(ExportPath + ".ssh");
                }
                else if (consoleVersion == ConsoleVersion.Xbox)
                {
                    TextureHandler.SaveShape(ExportPath + ".xsh");
                }
            }

            //Bump Map
            if (BumpGenerate && consoleVersion == ConsoleVersion.Xbox)
            {
                //Build Textures
                OldShapeHandler TextureHandler = new OldShapeHandler();
                TextureHandler.Format = "G278";

                for (int i = 0; i < BumpImageFiles.Count; i++)
                {
                    Console.WriteLine("Bump Textures: " + (i + 1) + "/" + BumpImageFiles.Count);
                    //Double Check BC1
                    TextureHandler.AddImage(OldShapeHandler.MatrixType.BGRA, i.ToString().PadLeft(4, '0'), LoadPath + "/Bump/" + BumpImageFiles[i]);
                }
                //ErrorManager.ErrorMessage = "Error with Saving SSH Texture File";
                Console.WriteLine("Saving Bump Texture File");
                TextureHandler.SaveShape(ExportPath + "_B.xsh");
            }

            if (SSFGenerate)
            {
                ssfJsonHandler = new SSFJsonHandler();
                ssfJsonHandler = SSFJsonHandler.Load(LoadPath + "/SSFLogic.json");
                ssfHandler.EffectSlots = new List<SFHandler.EffectSlot>();
                //Effect Slot
                for (int i = 0; i < ssfJsonHandler.EffectSlots.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Effect Slot (" + i + ") " + ssfJsonHandler.EffectSlots[i].EffectSlotName;
                    Console.WriteLine("Effect Slots: " + (i + 1) + "/" + ssfJsonHandler.EffectSlots.Count + " " + ssfJsonHandler.EffectSlots[i].EffectSlotName);
                    var NewEffectSlot = new SFHandler.EffectSlot();
                    NewEffectSlot.PersistantEffectSlot = ssfJsonHandler.EffectSlots[i].PersistantEffectSlot;
                    NewEffectSlot.CollisionEffectSlot = ssfJsonHandler.EffectSlots[i].CollisionEffectSlot;
                    NewEffectSlot.Slot3 = ssfJsonHandler.EffectSlots[i].Slot3;
                    NewEffectSlot.Slot4 = ssfJsonHandler.EffectSlots[i].Slot4;
                    NewEffectSlot.EffectTriggerSlot = ssfJsonHandler.EffectSlots[i].EffectTriggerSlot;
                    NewEffectSlot.Slot6 = ssfJsonHandler.EffectSlots[i].Slot6;
                    NewEffectSlot.Slot7 = ssfJsonHandler.EffectSlots[i].Slot7;

                    ssfHandler.EffectSlots.Add(NewEffectSlot);
                }

                //Physics
                ssfHandler.PhysicsHeaders = new List<SFHandler.PhysicsHeader>();
                for (int i = 0; i < ssfJsonHandler.PhysicsHeaders.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Physics (" + i + ") " + ssfJsonHandler.PhysicsHeaders[i].PhysicsName;
                    Console.WriteLine("Physics: " + (i + 1) + "/" + ssfJsonHandler.PhysicsHeaders.Count + " " + ssfJsonHandler.PhysicsHeaders[i].PhysicsName);
                    var NewPhysicsHeader = new SFHandler.PhysicsHeader();
                    NewPhysicsHeader.PhysicsDatas = new List<SFHandler.PhysicsData>();

                    for (int a = 0; a < ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas.Count; a++)
                    {
                        var NewPhysicsData = new SFHandler.PhysicsData();

                        NewPhysicsData.OccupancyMaskEncoding = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].OccupancyMaskEncoding;

                        NewPhysicsData.Center = ArrayConv.ArrayToVector3(ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].Center);
                        NewPhysicsData.UFloat3 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].UFloat3;
                        NewPhysicsData.UFloat4 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].UFloat4;
                        NewPhysicsData.UFloat5 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].UFloat5;
                        NewPhysicsData.InertiaM11 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM11;
                        NewPhysicsData.InertiaM12 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM12;
                        NewPhysicsData.InertiaM13 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM13;
                        NewPhysicsData.InertiaM21 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM21;
                        NewPhysicsData.InertiaM22 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM22;
                        NewPhysicsData.InertiaM23 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM23;
                        NewPhysicsData.InertiaM31 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM31;
                        NewPhysicsData.InertiaM32 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM32;
                        NewPhysicsData.InertiaM33 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InertiaM33;
                        NewPhysicsData.InverseInertiaM11 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM11;
                        NewPhysicsData.InverseInertiaM12 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM12;
                        NewPhysicsData.InverseInertiaM13 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM13;
                        NewPhysicsData.InverseInertiaM21 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM21;
                        NewPhysicsData.InverseInertiaM22 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM22;
                        NewPhysicsData.InverseInertiaM23 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM23;
                        NewPhysicsData.InverseInertiaM31 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM31;
                        NewPhysicsData.InverseInertiaM32 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM32;
                        NewPhysicsData.InverseInertiaM33 = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].InverseInertiaM33;

                        NewPhysicsData.OccupancyLevels = new List<SFHandler.OccupancyLevel>();

                        for (int b = 0; b < ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].OccupancyLevels.Count; b++)
                        {
                            var NewPhysicsUStruct = new SFHandler.OccupancyLevel();

                            NewPhysicsUStruct.SphereRadius = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].OccupancyLevels[b].SphereRadius;
                            NewPhysicsUStruct.ChildOffset = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].OccupancyLevels[b].ChildOffset;
                            NewPhysicsUStruct.MaskStride = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].OccupancyLevels[b].MaskStride;

                            NewPhysicsData.OccupancyLevels.Add(NewPhysicsUStruct);
                        }

                        NewPhysicsData.OccupancyMasks = ssfJsonHandler.PhysicsHeaders[i].PhysicsDatas[a].OccupancyMasks;

                        NewPhysicsHeader.PhysicsDatas.Add(NewPhysicsData);
                    }

                    ssfHandler.PhysicsHeaders.Add(NewPhysicsHeader);
                }


                //Effects
                ssfHandler.EffectHeaders = new List<SFHandler.EffectHeaderStruct>();
                for (int i = 0; i < ssfJsonHandler.EffectHeaders.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Effect Headers (" + i + ") " + ssfJsonHandler.EffectHeaders[i].EffectName;
                    Console.WriteLine("Effect Headers: " + (i + 1) + "/" + ssfJsonHandler.EffectHeaders.Count + " " + ssfJsonHandler.EffectHeaders[i].EffectName);
                    var NewEffectHeader = new SFHandler.EffectHeaderStruct();

                    NewEffectHeader.Effects = new List<SFHandler.Effect>();

                    for (int a = 0; a < ssfJsonHandler.EffectHeaders[i].Effects.Count; a++)
                    {
                        NewEffectHeader.Effects.Add(SSFJsonHandler.JSONToEffect(ssfJsonHandler.EffectHeaders[i].Effects[a]));
                    }

                    ssfHandler.EffectHeaders.Add(NewEffectHeader);
                }


                //Function
                ssfHandler.Functions = new List<SFHandler.Function>();
                for (int i = 0; i < ssfJsonHandler.Functions.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Function (" + i + ") " + ssfJsonHandler.Functions[i].FunctionName;
                    Console.WriteLine("Effect Functions: " + (i + 1) + "/" + ssfJsonHandler.Functions.Count + " " + ssfJsonHandler.Functions[i].FunctionName);

                    var NewEffectHeader = new SFHandler.Function();
                    NewEffectHeader.FunctionName = ssfJsonHandler.Functions[i].FunctionName;
                    NewEffectHeader.Effects = new List<SFHandler.Effect>();

                    for (int a = 0; a < ssfJsonHandler.Functions[i].Effects.Count; a++)
                    {
                        NewEffectHeader.Effects.Add(SSFJsonHandler.JSONToEffect(ssfJsonHandler.Functions[i].Effects[a]));
                    }

                    ssfHandler.Functions.Add(NewEffectHeader);
                }

                //Load Model
                //ErrorManager.ErrorMessage = "Error with Collision Models";
                Console.WriteLine("Importing Collision Models");
                ssfHandler.LoadModels(LoadPath + "/Collision/");
                //ErrorManager.ErrorMessage = "Error with Saving SSF File";
                Console.WriteLine("Saving SSF File");
                if (consoleVersion == ConsoleVersion.PS2)
                {
                    ssfHandler.Save(ExportPath + ".ssf");
                }
                if (consoleVersion == ConsoleVersion.Xbox)
                {
                    ssfHandler.Save(ExportPath + ".xsf");
                }
            }

            #region Skybox Rebuild
            BDHandler skyboxpbdHander = new BDHandler();
            if (File.Exists(LoadPath + "/Skybox/Models.json"))
            {
                //Rebuild Materials
                SkyMaterialJson = new MaterialJsonHandler();
                SkyMaterialJson = MaterialJsonHandler.Load(LoadPath + "/Skybox/Materials.json");
                skyboxpbdHander.materials = new List<TrickyMaterial>();

                List<string> SkyboxImageFiles = new List<string>();

                for (int i = 0; i < SkyMaterialJson.Materials.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Skybox Material (" + i + ") " + SkyMaterialJson.Materials[i].MaterialName;
                    Console.WriteLine("Skybox Materials: " + (i + 1) + "/" + SkyMaterialJson.Materials.Count);

                    var NewMaterial = new TrickyMaterial();

                    if (SkyboxImageFiles.Contains(SkyMaterialJson.Materials[i].TexturePath))
                    {
                        NewMaterial.TextureID = SkyboxImageFiles.IndexOf(SkyMaterialJson.Materials[i].TexturePath);
                    }
                    else
                    {
                        SkyboxImageFiles.Add(SkyMaterialJson.Materials[i].TexturePath);
                        NewMaterial.TextureID = SkyboxImageFiles.Count - 1;
                    }

                    NewMaterial.UnknownInt2 = SkyMaterialJson.Materials[i].UnknownInt2;
                    NewMaterial.UnknownInt3 = SkyMaterialJson.Materials[i].UnknownInt3;
                    NewMaterial.UnknownFloat1 = SkyMaterialJson.Materials[i].UnknownFloat1;
                    NewMaterial.UnknownFloat2 = SkyMaterialJson.Materials[i].UnknownFloat2;
                    NewMaterial.UnknownFloat3 = SkyMaterialJson.Materials[i].UnknownFloat3;
                    NewMaterial.UnknownFloat4 = SkyMaterialJson.Materials[i].UnknownFloat4;
                    NewMaterial.UnknownInt8 = SkyMaterialJson.Materials[i].UnknownInt8;
                    NewMaterial.UnknownFloat5 = SkyMaterialJson.Materials[i].UnknownFloat5;

                    NewMaterial.UnknownFloat6 = SkyMaterialJson.Materials[i].UnknownFloat6;
                    NewMaterial.UnknownFloat7 = SkyMaterialJson.Materials[i].UnknownFloat7;
                    NewMaterial.UnknownFloat8 = SkyMaterialJson.Materials[i].UnknownFloat8;

                    NewMaterial.UnknownInt13 = SkyMaterialJson.Materials[i].UnknownInt13;
                    NewMaterial.UnknownInt14 = SkyMaterialJson.Materials[i].UnknownInt14;
                    NewMaterial.UnknownInt15 = SkyMaterialJson.Materials[i].UnknownInt15;
                    NewMaterial.UnknownInt16 = SkyMaterialJson.Materials[i].UnknownInt16;
                    NewMaterial.UnknownInt17 = SkyMaterialJson.Materials[i].UnknownInt17;
                    NewMaterial.AppearanceFlags = SkyMaterialJson.Materials[i].AppearanceFlags;
                    //NewMaterial.TextureFlipbookID = SkyMaterialJson.Materials[i].TextureFlipbookID;
                    NewMaterial.UnknownInt20 = SkyMaterialJson.Materials[i].UnknownInt20;

                    skyboxpbdHander.materials.Add(NewMaterial);
                }

                //Rebuild Material Blocks
                SkyPrefabJsonHandler = new ModelJsonHandler();
                SkyPrefabJsonHandler = ModelJsonHandler.Load(LoadPath + "/Skybox/Models.json");
                skyboxpbdHander.materialBlocks = new List<MaterialBlock>();
                for (int i = 0; i < SkyPrefabJsonHandler.Models.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Material Block (" + i + ")";
                    Console.WriteLine("Skybox Materials Blocks: " + (i + 1) + "/" + SkyPrefabJsonHandler.Models.Count);

                    var TempPrefab = SkyPrefabJsonHandler.Models[i];
                    var NewMaterialBlock = new MaterialBlock();

                    NewMaterialBlock.ints = new List<int>();

                    for (int a = 0; a < SkyPrefabJsonHandler.Models[i].ModelObjects.Count; a++)
                    {
                        var TempObject = TempPrefab.ModelObjects[a];
                        for (int b = 0; b < SkyPrefabJsonHandler.Models[i].ModelObjects[a].MeshData.Count; b++)
                        {
                            var TempMesh = TempObject.MeshData[b];
                            NewMaterialBlock.ints.Add(SkyPrefabJsonHandler.Models[i].ModelObjects[a].MeshData[b].MaterialID);

                            TempMesh.MaterialID = NewMaterialBlock.ints.Count - 1;

                            TempObject.MeshData[b] = TempMesh;
                        }
                        TempPrefab.ModelObjects[a] = TempObject;
                    }
                    SkyPrefabJsonHandler.Models[i] = TempPrefab;
                    skyboxpbdHander.materialBlocks.Add(NewMaterialBlock);
                }

                //Rebuild Prefabs
                skyboxpbdHander.modelData = new List<Models>();
                for (int i = 0; i < SkyPrefabJsonHandler.Models.Count; i++)
                {
                    //ErrorManager.ErrorMessage = "Error with Skybox Model (" + i + ") " + SkyPrefabJsonHandler.Models[i].ModelName;

                    Console.WriteLine("Skybox Models: " + (i + 1) + "/" + SkyPrefabJsonHandler.Models.Count);

                    var NewPrefab = new Models();
                    var TempPrefab = SkyPrefabJsonHandler.Models[i];
                    NewPrefab.MaterialBlockID = i;
                    NewPrefab.Unknown3 = SkyPrefabJsonHandler.Models[i].Unknown3;
                    NewPrefab.AnimTime = SkyPrefabJsonHandler.Models[i].AnimTime;

                    //MeshCount
                    //VertexCount
                    //TristirpCount
                    //Unknown4
                    //NonTriCunt

                    NewPrefab.ModelObjects = new List<ObjectHeader>();
                    for (int a = 0; a < TempPrefab.ModelObjects.Count; a++)
                    {
                        var TempObject = TempPrefab.ModelObjects[a];
                        var NewObject = new ObjectHeader();
                        NewObject.ParentID = TempObject.ParentID;

                        if (TempObject.IncludeMatrix)
                        {
                            NewObject.IncludeMatrix = true;
                            Matrix4x4 scale = Matrix4x4.CreateScale(ArrayConv.ArrayToVector3(TempObject.Scale));
                            Matrix4x4 Rotation = Matrix4x4.CreateFromQuaternion(ArrayConv.ArrayToQuaternion(TempObject.Rotation));
                            Matrix4x4 matrix4X4 = Matrix4x4.Multiply(scale, Rotation);

                            matrix4X4.Translation = ArrayConv.ArrayToVector3(TempObject.Position);
                            NewObject.matrix4X4 = matrix4X4;
                        }

                        ObjectData NewObjectData = new ObjectData();

                        NewObjectData.Flags = TempObject.Flags;
                        //MeshCount
                        //FaceCount

                        if (TempObject.MeshData.Count != 0)
                        {
                            NewObjectData.MeshOffsets = new List<MeshOffsets>();

                            for (int b = 0; b < TempObject.MeshData.Count; b++)
                            {
                                var NewMeshOffset = new MeshOffsets();
                                NewMeshOffset.MaterialBlockPos = TempObject.MeshData[b].MaterialID;
                                NewMeshOffset.MeshPath = TempObject.MeshData[b].MeshPath;
                                NewObjectData.MeshOffsets.Add(NewMeshOffset);
                            }
                        }

                        if (TempObject.IncludeAnimation && TempObject.Animation != null)
                        {
                            NewObject.IncludeAnimation = true;
                            NewObject.objectAnimation = new ObjectAnimation();
                            NewObject.objectAnimation.BasePosition = ArrayConv.ArrayToVector3(TempObject.Animation.Value.BasePosition);
                            NewObject.objectAnimation.BaseRotation = ArrayConv.ArrayToVector3(TempObject.Animation.Value.BaseRotation);

                            NewObject.objectAnimation.AnimationAction = TempObject.Animation.Value.AnimationAction;
                            NewObject.objectAnimation.animationEntries = new List<AnimationEntry>();
                            if (TempObject.Animation.Value.AnimationEntries != null)
                            {
                                for (int b = 0; b < TempObject.Animation.Value.AnimationEntries.Count; b++)
                                {
                                    var TempAnimationEntry = TempObject.Animation.Value.AnimationEntries[b];
                                    var NewAnimationEntry = new AnimationEntry();
                                    NewAnimationEntry.animationMaths = new List<AnimationMath>();
                                    for (int c = 0; c < TempAnimationEntry.AnimationMaths.Count; c++)
                                    {
                                        var TempAnimationMaths = TempAnimationEntry.AnimationMaths[c];
                                        var NewAnimationMath = new AnimationMath();

                                        NewAnimationMath.Coefficient1 = TempAnimationMaths.Coefficient1;
                                        NewAnimationMath.Coefficient2 = TempAnimationMaths.Coefficient2;
                                        NewAnimationMath.Coefficient3 = TempAnimationMaths.Coefficient3;
                                        NewAnimationMath.Coefficient4 = TempAnimationMaths.Coefficient4;
                                        NewAnimationMath.StartTime = TempAnimationMaths.StartTime;
                                        NewAnimationMath.EndTime = TempAnimationMaths.EndTime;


                                        NewAnimationEntry.animationMaths.Add(NewAnimationMath);
                                    }

                                    NewObject.objectAnimation.animationEntries.Add(NewAnimationEntry);
                                }
                            }
                        }

                        NewObject.objectData = NewObjectData;

                        NewPrefab.ModelObjects.Add(NewObject);
                    }
                    skyboxpbdHander.modelData.Add(NewPrefab);

                }

                if (SkyPBDGenerate)
                {
                    Console.WriteLine("Importing Skybox Models");
                    if (consoleVersion == ConsoleVersion.Xbox)
                    {
                        skyboxpbdHander.ImportMeshesXbox(LoadPath + "/Skybox/Meshes");
                    }
                    else
                    {
                        skyboxpbdHander.ImportMeshes(LoadPath + "/Skybox/Meshes");
                    }
                    Console.WriteLine("Saving Skybox PDB");
                    skyboxpbdHander.Save(ExportPath + "_sky", consoleVersion);
                }

                if (SkySSHGenerate)
                {
                    //Build Skybox
                    OldShapeHandler SkyboxHandler = new OldShapeHandler();
                    SkyboxHandler.Format = "G278";

                    for (int i = 0; i < SkyboxImageFiles.Count; i++)
                    {
                        Console.WriteLine("Skybox Textures: " + (i + 1) + "/" + SkyboxImageFiles.Count);
                        if (consoleVersion == ConsoleVersion.PS2)
                        {
                            //Add test to scale the image
                            SkyboxHandler.AddImage(OldShapeHandler.MatrixType.EightBit, i.ToString().PadLeft(4, '0'), LoadPath + "/Skybox/Textures/" + SkyboxImageFiles[i]);
                            SkyboxHandler.DarkenImage(i);
                            var temp = SkyboxHandler.ShapeImages[i];
                            temp.AlphaFix = true;
                            SkyboxHandler.ShapeImages[i] = temp;
                        }
                        if(consoleVersion == ConsoleVersion.Xbox)
                        {
                            //Double Check the matrix
                            SkyboxHandler.AddImage(OldShapeHandler.MatrixType.BC1, i.ToString().PadLeft(4, '0'), LoadPath + "/Skybox/Textures/" + SkyboxImageFiles[i]);
                        }
                    }

                    if (consoleVersion == ConsoleVersion.PS2)
                    {
                        SkyboxHandler.SaveShape(ExportPath + "_sky.ssh");
                    }
                    if(consoleVersion == ConsoleVersion.Xbox)
                    {
                        SkyboxHandler.SaveShape(ExportPath + "_sky.xsh");
                    }
                }
            }
            #endregion

            if (LSSHGenerate)
            {
                OldShapeHandler LightmapHandler = new OldShapeHandler();
                //Build Lightmap
                if (!Unilightmap)
                {
                    LightmapHandler.Format = "G278";

                    string[] LightmapFiles = new string[1];
                    
                    if(consoleVersion == ConsoleVersion.PS2)
                    {
                        Directory.CreateDirectory(LoadPath + "/Temp");

                        TrickyLightmapConverter.ConvertToTricky(patchPoints, LoadPath + "/Lightmaps", LoadPath + "/Textures", LoadPath + "/Temp");

                        LightmapFiles = Directory.GetFiles(LoadPath + "/Temp", "*.png");

                    }
                    if(consoleVersion == ConsoleVersion.Xbox)
                    {
                        LightmapFiles = Directory.GetFiles(LoadPath + "/Lightmaps", "*.png");
                    }
                    
                    for (int i = 0; i < LightmapFiles.Length; i++)
                    {
                        Console.WriteLine("Lightmap Textures: " + (i + 1) + "/" + LightmapFiles.Length);
                        if (consoleVersion == ConsoleVersion.PS2)
                        {
                            //Will need converter to go from standard to tricky
                            LightmapHandler.AddImage(OldShapeHandler.MatrixType.FullColor, i.ToString().PadLeft(4, '0'), LightmapFiles[i]);
                        }
                        if(consoleVersion == ConsoleVersion.Xbox)
                        {
                            //Double Check
                            LightmapHandler.AddImage(OldShapeHandler.MatrixType.FullColor, i.ToString().PadLeft(4, '0'), LightmapFiles[i]);
                        }
                    }

                    if(consoleVersion == ConsoleVersion.PS2)
                    {
                        Directory.Delete(LoadPath + "/Temp", true);
                    }

                    //ErrorManager.ErrorMessage = "Error with Saving SSH Lightmap";
                    if (consoleVersion == ConsoleVersion.PS2)
                    {
                        LightmapHandler.SaveShape(ExportPath + "_L.ssh");
                    }
                    if (consoleVersion == ConsoleVersion.Xbox)
                    {
                        LightmapHandler.SaveShape(ExportPath + "_L.xsh");
                    }
                }
                else
                {
                    //pbdHandler = LightmapGenerator.GenerateNewLightmapPoints(pbdHandler);
                    //LightmapHandler = LightmapGenerator.GenerateUnlitLightmap(pbdHandler);
                }
            }
        }

        public void LoadAndVerifyFiles(string LoadPath)
        {
            //Create Patches JSON
            patchPoints = PatchesJsonHandler.Load(LoadPath + "/Patches.json");

            //Create Instance JSON
            instancesJson = InstanceJsonHandler.Load(LoadPath + "/Instances.json");

            //Create Particle Instances JSON
            particleInstanceJson = ParticleInstanceJsonHandler.Load(LoadPath + "/ParticleInstances.json");

            //Create Material Json
            materialJson = MaterialJsonHandler.Load(LoadPath + "/Materials.json");

            //Create Lights Json
            lightJsonHandler = LightJsonHandler.Load(LoadPath + "/Lights.json");

            //Create Spline Json
            splineJsonHandler = SplineJsonHandler.Load(LoadPath + "/Splines.json");

            //Create Model Json
            prefabJsonHandler = ModelJsonHandler.Load(LoadPath + "/Models.json");

            //Create Particle Model Json
            particleModelJsonHandler = ParticleModelJsonHandler.Load(LoadPath + "/ParticleModels.json");

            SkyMaterialJson = MaterialJsonHandler.Load(LoadPath + "/Skybox/Materials.json");

            SkyPrefabJsonHandler = ModelJsonHandler.Load(LoadPath + "/Skybox/Models.json");


        }

        /// <summary>Shortname of a shape-bank page, or null (with a console warning) when the index is
        /// outside the bank - a pbd can carry texture IDs its ssh never shipped, and extraction should
        /// report those instead of throwing.</summary>
        private static string? ShapeNameOrNull(OldShapeHandler bank, int id, string context)
        {
            if (id >= 0 && id < bank.ShapeImages.Count) return id.ToString().PadLeft(4, '0');
            Console.WriteLine($"WARN: {context} references texture {id} but the ssh has {bank.ShapeImages.Count} pages - TexturePath left unset.");
            return null;
        }

        //Custom courses can declare more objects in the .pbd than the .map linker tables
        //name. Snow Belline has 59 particle instances in the pbd against 9 in the map,
        //and 69 splines against 50. The name is cosmetic, since every transform and bound
        //comes from the pbd, so fall back to a synthetic one rather than throwing part
        //way through an extraction.
        static string LinkerName(List<LinkerItem> items, int i, string Prefix)
        {
            return i < items.Count ? items[i].Name : Prefix + "_" + i;
        }

        public void GenerateTemplate(string TemplatePath)
        {
            Directory.CreateDirectory(TemplatePath + "/Meshes");
            Directory.CreateDirectory(TemplatePath + "/Textures");
            Directory.CreateDirectory(TemplatePath + "/Skybox");
            Directory.CreateDirectory(TemplatePath + "/Skybox/Textures");
            Directory.CreateDirectory(TemplatePath + "/Skybox/Meshes");
            Directory.CreateDirectory(TemplatePath + "/Lightmaps");
            Directory.CreateDirectory(TemplatePath + "/Collision");

            patchPoints = new PatchesJsonHandler();
            instancesJson = new InstanceJsonHandler();
            particleInstanceJson = new ParticleInstanceJsonHandler();
            materialJson = new MaterialJsonHandler();
            lightJsonHandler = new LightJsonHandler();
            splineJsonHandler = new SplineJsonHandler();
            prefabJsonHandler = new ModelJsonHandler();
            particleModelJsonHandler = new ParticleModelJsonHandler();
            cameraJSONHandler = new CameraJSONHandler();
            ssfJsonHandler = new SSFJsonHandler();

            //Skybox JSON
            SkyMaterialJson = new MaterialJsonHandler();
            SkyPrefabJsonHandler = new ModelJsonHandler();

            patchPoints.CreateJson(TemplatePath + "/Patches.json", InlineExporting);
            instancesJson.CreateJson(TemplatePath + "/Instances.json", InlineExporting);
            particleInstanceJson.CreateJson(TemplatePath + "/ParticleInstances.json", InlineExporting);
            materialJson.CreateJson(TemplatePath + "/Materials.json", InlineExporting);
            lightJsonHandler.CreateJson(TemplatePath + "/Lights.json", InlineExporting);
            splineJsonHandler.CreateJson(TemplatePath + "/Splines.json", InlineExporting);
            prefabJsonHandler.CreateJson(TemplatePath + "/Models.json", InlineExporting);
            particleModelJsonHandler.CreateJson(TemplatePath + "/ParticleModels.json", InlineExporting);
            cameraJSONHandler.CreateJson(TemplatePath + "/Cameras.json", InlineExporting);
            ssfJsonHandler.CreateJson(TemplatePath + "/SSFLogic.json", InlineExporting);

            SkyMaterialJson.CreateJson(TemplatePath + "/Skybox/Materials.json", InlineExporting);
            SkyPrefabJsonHandler.CreateJson(TemplatePath + "/Skybox/Models.json", InlineExporting);

            AIPSOPJsonHandler aipJson = new AIPSOPJsonHandler();
            aipJson.CreateJson(TemplatePath + "/AIP.json", InlineExporting);
            aipJson.CreateJson(TemplatePath + "/SOP.json", InlineExporting);

            SSXTrickyConfig trickyConfig = new SSXTrickyConfig();

            trickyConfig.BuildUniLightmap = true;
            trickyConfig.BuildPBDGenerate = true;
            trickyConfig.BuildSSHGenerate = true;
            trickyConfig.BuildLSSHGenerate = true;
            trickyConfig.BuildLTGGenerate = true;
            trickyConfig.BuildMAPGenerate = true;
            trickyConfig.BuildSkyPBDGenerate = true;
            trickyConfig.BuildSkySSHGenerate = true;
            trickyConfig.BuildADLGenerate = true;
            trickyConfig.BuildSSFGenerate = true;
            trickyConfig.BuildAIPGenerate = true;
            trickyConfig.BuildSOPGenerate = true;
            trickyConfig.BuildLTGGenerateMode = 1;

            trickyConfig.CreateJson(TemplatePath + "/ConfigTricky.ssx");
        }
    }
}
