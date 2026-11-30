using SharpGLTF.Geometry;
using SharpGLTF.Geometry.VertexTypes;
using SharpGLTF.Materials;
using SSXLibrary.FileHandlers.LevelFiles.Tricky.PS2;
using SSXLibrary.FileHandlers.LevelFiles.Tricky.Xbox;
using SSXLibrary.Internal.Utilities;
using SSXLibrary.Internal.Utilities.StreamExtensions;
using System.Globalization;
using System.Numerics;

namespace SSXLibrary.FileHandlers.LevelFiles.Tricky
{
    public class BDHandler
    {
        public ConsoleVersion consoleVersion = ConsoleVersion.PS2;
        public byte[] MagicBytes;
        public int NumPlayerStarts;
        public int NumPatches;

        public int NumPatchPoints; //Xbox
        public int NumVertexData; //Xbox

        public int NumInstances;

        public int NumParticleInstances;
        public int NumMaterials;
        public int NumMaterialBlocks;
        public int NumLights;

        public int NumSplines;
        public int NumSplineSegments;
        public int NumTextureFlipbooks;
        public int NumModels;

        public int NumParticleModel;
        public int NumTextures;
        public int NumCameras;
        public int NumUnknown3; // Xbox

        public int NumNormals; //Xbox

        public int LightMapSize;

        public int PlayerStartOffset;
        public int PatchOffset;
        public int PatchOffsetPoints; //Xbox
        public int VertexOffset; //Xbox
        public int InstanceOffset;
        public int ParticleInstancesOffset;

        public int MaterialOffset;
        public int MaterialBlocksOffset;
        public int LightsOffset;
        public int SplineOffset;

        public int SplineSegmentOffset;
        public int TextureFlipbookOffset;
        public int ModelPointerOffset;
        public int ModelsOffset;

        public int ParticleModelPointerOffset;
        public int ParticleModelsOffset;
        public int CameraPointerOffset;
        public int CamerasOffset;

        public int HashOffset;
        public int MeshDataOffset;

        public int NormalsOffset; //Xbox

        public List<Patch> Patches = new List<Patch>();

        public List<PatchPointData> patchPointDatas = new List<PatchPointData>(); //Xbox
        public VertexData vertexData = new VertexData();
        public List<Spline> splines = new List<Spline>();
        public List<SplinesSegments> splinesSegments = new List<SplinesSegments>();
        public List<TextureFlipbook> textureFlipbooks = new List<TextureFlipbook>();
        public List<Instance> Instances = new List<Instance>();
        public List<ParticleInstance> particleInstances = new List<ParticleInstance>();
        public List<TrickyMaterial> materials = new List<TrickyMaterial>();
        public List<MaterialBlock> materialBlocks = new List<MaterialBlock>();
        public List<Light> lights = new List<Light>();
        public List<int> ModelPointers = new List<int>();
        public List<Models> modelData = new List<Models>();
        public List<int> ParticleModelPointers = new List<int>();
        public List<ParticleModel> particleModels = new List<ParticleModel>();
        public List<int> CameraPointers = new List<int>();
        public List<CameraInstance> Cameras = new List<CameraInstance>();
        public HashData hashData = new HashData();

        public List<Vector3> normals = new List<Vector3>();

        public byte[] MeshData;

        public void LoadPBD(string LoadPath)
        {
            using (Stream stream = File.Open(LoadPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                MagicBytes = StreamUtil.ReadBytes(stream, 4);

                if (MagicBytes.AsSpan().SequenceEqual(new byte[4] { 0x00, 0x15, 0x1b, 0x01 }))
                {
                    consoleVersion = ConsoleVersion.PS2;
                    LoadPS2(stream);
                }
                else if (MagicBytes.AsSpan().SequenceEqual(new byte[4] { 0x00, 0x18, 0x1E, 0x02 }))
                {
                    consoleVersion = ConsoleVersion.Xbox;
                    LoadXbox(stream);
                }
            }
        }

        public void LoadPS2(Stream stream)
        {
            NumPlayerStarts = StreamUtil.ReadUInt32(stream); //NA
            NumPatches = StreamUtil.ReadUInt32(stream); //Done
            NumInstances = StreamUtil.ReadUInt32(stream); //Done
            NumParticleInstances = StreamUtil.ReadUInt32(stream); //Done
            NumMaterials = StreamUtil.ReadUInt32(stream); //Done
            NumMaterialBlocks = StreamUtil.ReadUInt32(stream); //Done
            NumLights = StreamUtil.ReadUInt32(stream); //Done
            NumSplines = StreamUtil.ReadUInt32(stream); //Done
            NumSplineSegments = StreamUtil.ReadUInt32(stream); //Done
            NumTextureFlipbooks = StreamUtil.ReadUInt32(stream); //Done
            NumModels = StreamUtil.ReadUInt32(stream); //Done
            NumParticleModel = StreamUtil.ReadUInt32(stream); //Done
            NumTextures = StreamUtil.ReadUInt32(stream); //Done
            NumCameras = StreamUtil.ReadUInt32(stream); //Used in SSXFE MAP
            LightMapSize = StreamUtil.ReadUInt32(stream); //Always blank?

            PlayerStartOffset = StreamUtil.ReadUInt32(stream); //NA
            PatchOffset = StreamUtil.ReadUInt32(stream); //Done
            InstanceOffset = StreamUtil.ReadUInt32(stream); //Done
            ParticleInstancesOffset = StreamUtil.ReadUInt32(stream); //Done
            MaterialOffset = StreamUtil.ReadUInt32(stream); //Done
            MaterialBlocksOffset = StreamUtil.ReadUInt32(stream); //Done
            LightsOffset = StreamUtil.ReadUInt32(stream); //Done 
            SplineOffset = StreamUtil.ReadUInt32(stream); //Done
            SplineSegmentOffset = StreamUtil.ReadUInt32(stream); //Done
            TextureFlipbookOffset = StreamUtil.ReadUInt32(stream); //Done
            ModelPointerOffset = StreamUtil.ReadUInt32(stream); //Done
            ModelsOffset = StreamUtil.ReadUInt32(stream); //Done
            ParticleModelPointerOffset = StreamUtil.ReadUInt32(stream); //Done
            ParticleModelsOffset = StreamUtil.ReadUInt32(stream); //Sort of Loading
            CameraPointerOffset = StreamUtil.ReadUInt32(stream); //Done
            CamerasOffset = StreamUtil.ReadUInt32(stream); //sort of loading
            HashOffset = StreamUtil.ReadUInt32(stream); //sort of loading
            MeshDataOffset = StreamUtil.ReadUInt32(stream); //Loading

            //Patch Loading
            stream.Position = PatchOffset;
            Patches = new List<Patch>();
            for (int i = 0; i < NumPatches; i++)
            {
                Patch patch = new Patch();

                patch.LightMapPoint = StreamUtil.ReadVector4(stream);

                patch.UVPoint1 = StreamUtil.ReadVector4(stream);
                patch.UVPoint2 = StreamUtil.ReadVector4(stream);
                patch.UVPoint3 = StreamUtil.ReadVector4(stream);
                patch.UVPoint4 = StreamUtil.ReadVector4(stream);

                patch.R4C4 = StreamUtil.ReadVector4(stream);
                patch.R4C3 = StreamUtil.ReadVector4(stream);
                patch.R4C2 = StreamUtil.ReadVector4(stream);
                patch.R4C1 = StreamUtil.ReadVector4(stream);
                patch.R3C4 = StreamUtil.ReadVector4(stream);
                patch.R3C3 = StreamUtil.ReadVector4(stream);
                patch.R3C2 = StreamUtil.ReadVector4(stream);
                patch.R3C1 = StreamUtil.ReadVector4(stream);
                patch.R2C4 = StreamUtil.ReadVector4(stream);
                patch.R2C3 = StreamUtil.ReadVector4(stream);
                patch.R2C2 = StreamUtil.ReadVector4(stream);
                patch.R2C1 = StreamUtil.ReadVector4(stream);
                patch.R1C4 = StreamUtil.ReadVector4(stream);
                patch.R1C3 = StreamUtil.ReadVector4(stream);
                patch.R1C2 = StreamUtil.ReadVector4(stream);
                patch.R1C1 = StreamUtil.ReadVector4(stream);

                patch.LowestXYZ = StreamUtil.ReadVector3(stream);
                patch.HighestXYZ = StreamUtil.ReadVector3(stream);

                patch.Point1 = StreamUtil.ReadVector4(stream);
                patch.Point2 = StreamUtil.ReadVector4(stream);
                patch.Point3 = StreamUtil.ReadVector4(stream);
                patch.Point4 = StreamUtil.ReadVector4(stream);

                patch.SurfaceType = StreamUtil.ReadUInt32(stream);
                patch.ResourceKindTags = StreamUtil.ReadInt16(stream);
                patch.PatchVisablity = StreamUtil.ReadInt16(stream);
                patch.TextureAssigment = StreamUtil.ReadInt16(stream);

                patch.LightmapID = StreamUtil.ReadInt16(stream);

                patch.UnusedResourceId2 = StreamUtil.ReadInt16(stream);
                patch.UnusedResourceId3 = StreamUtil.ReadInt16(stream);
                patch.UnusedTailWord1 = StreamUtil.ReadUInt32(stream);
                patch.UnusedTailWord2 = StreamUtil.ReadUInt32(stream);


                Patches.Add(patch);
            }

            //Instances Loading
            stream.Position = InstanceOffset;
            Instances = new List<Instance>();
            for (int i = 0; i < NumInstances; i++)
            {
                var TempInstance = new Instance();
                TempInstance.matrix4X4 = StreamUtil.ReadMatrix4x4(stream);

                var TempMatrix = StreamUtil.ReadMatrix4x4(stream);

                TempInstance.LightVector1 = new Vector4(TempMatrix.M11, TempMatrix.M21, TempMatrix.M31, TempMatrix.M41);
                TempInstance.LightVector2 = new Vector4(TempMatrix.M12, TempMatrix.M22, TempMatrix.M32, TempMatrix.M42);
                TempInstance.LightVector3 = new Vector4(TempMatrix.M13, TempMatrix.M23, TempMatrix.M33, TempMatrix.M43);
                TempInstance.AmbentLightVector = new Vector4(TempMatrix.M14, TempMatrix.M24, TempMatrix.M34, TempMatrix.M44);

                TempInstance.LightColour1 = StreamUtil.ReadVector4(stream);
                TempInstance.LightColour2 = StreamUtil.ReadVector4(stream);
                TempInstance.LightColour3 = StreamUtil.ReadVector4(stream);
                TempInstance.AmbentLightColour = StreamUtil.ReadVector4(stream);

                TempInstance.ModelID = StreamUtil.ReadUInt32(stream);
                TempInstance.PrevInstance = StreamUtil.ReadUInt32(stream);
                TempInstance.NextInstance = StreamUtil.ReadUInt32(stream);

                TempInstance.LowestXYZ = StreamUtil.ReadVector3(stream);
                TempInstance.HighestXYZ = StreamUtil.ReadVector3(stream);

                TempInstance.UnknownInt26 = StreamUtil.ReadUInt32(stream);
                TempInstance.UnknownInt27 = StreamUtil.ReadUInt32(stream);
                TempInstance.UnknownInt28 = StreamUtil.ReadUInt32(stream);
                TempInstance.ModelID2 = StreamUtil.ReadUInt32(stream);
                TempInstance.UnknownInt30 = StreamUtil.ReadUInt32(stream);
                TempInstance.UnknownInt31 = StreamUtil.ReadUInt32(stream);
                TempInstance.UnknownInt32 = StreamUtil.ReadUInt32(stream);
                Instances.Add(TempInstance);
            }

            //Particle Instances Loading
            stream.Position = ParticleInstancesOffset;
            particleInstances = new List<ParticleInstance>();
            for (int i = 0; i < NumParticleInstances; i++)
            {
                ParticleInstance TempParticle = new ParticleInstance();
                TempParticle.matrix4X4 = StreamUtil.ReadMatrix4x4(stream);
                TempParticle.ParticleModelIndex = StreamUtil.ReadUInt32(stream);
                TempParticle.LowestXYZ = StreamUtil.ReadVector3(stream);
                TempParticle.HighestXYZ = StreamUtil.ReadVector3(stream);
                TempParticle.UnknownInt8 = StreamUtil.ReadUInt32(stream);
                TempParticle.UnknownInt9 = StreamUtil.ReadUInt32(stream);
                TempParticle.UnknownInt10 = StreamUtil.ReadUInt32(stream);
                TempParticle.UnknownInt11 = StreamUtil.ReadUInt32(stream);
                TempParticle.UnknownInt12 = StreamUtil.ReadUInt32(stream);
                particleInstances.Add(TempParticle);
            }

            //Material Loading
            stream.Position = MaterialOffset;
            materials = new List<TrickyMaterial>();
            for (int i = 0; i < NumMaterials; i++)
            {
                var TempMaterial = new TrickyMaterial();
                TempMaterial.TextureID = StreamUtil.ReadInt16(stream);
                TempMaterial.UnknownInt2 = StreamUtil.ReadInt16(stream);
                TempMaterial.UnknownInt3 = StreamUtil.ReadUInt32(stream);

                TempMaterial.UnknownFloat1 = StreamUtil.ReadFloat(stream);
                TempMaterial.UnknownFloat2 = StreamUtil.ReadFloat(stream);
                TempMaterial.UnknownFloat3 = StreamUtil.ReadFloat(stream);
                TempMaterial.UnknownFloat4 = StreamUtil.ReadFloat(stream);

                TempMaterial.UnknownInt8 = StreamUtil.ReadUInt32(stream);

                TempMaterial.UnknownFloat5 = StreamUtil.ReadFloat(stream);
                TempMaterial.UnknownFloat6 = StreamUtil.ReadFloat(stream);
                TempMaterial.UnknownFloat7 = StreamUtil.ReadFloat(stream);
                TempMaterial.UnknownFloat8 = StreamUtil.ReadFloat(stream);

                TempMaterial.UnknownInt13 = StreamUtil.ReadUInt32(stream);
                TempMaterial.UnknownInt14 = StreamUtil.ReadUInt32(stream);
                TempMaterial.UnknownInt15 = StreamUtil.ReadUInt32(stream);
                TempMaterial.UnknownInt16 = StreamUtil.ReadUInt32(stream);
                TempMaterial.UnknownInt17 = StreamUtil.ReadUInt32(stream);
                TempMaterial.AppearanceFlags = StreamUtil.ReadUInt32(stream);

                TempMaterial.TextureFlipbookID = StreamUtil.ReadInt16(stream);
                TempMaterial.UnknownInt20 = StreamUtil.ReadInt16(stream);

                materials.Add(TempMaterial);
            }

            //Material Blocks Loading
            stream.Position = MaterialBlocksOffset;
            materialBlocks = new List<MaterialBlock>();
            for (int i = 0; i < NumMaterialBlocks; i++)
            {
                var TempMaterialBlock = new MaterialBlock();
                TempMaterialBlock.BlockCount = StreamUtil.ReadUInt32(stream);
                TempMaterialBlock.ints = new List<int>();
                for (int a = 0; a < TempMaterialBlock.BlockCount; a++)
                {
                    TempMaterialBlock.ints.Add(StreamUtil.ReadUInt32(stream));
                }
                materialBlocks.Add(TempMaterialBlock);
            }

            //Lights Loading
            stream.Position = LightsOffset;
            lights = new List<Light>();
            for (int i = 0; i < NumLights; i++)
            {
                var TempLights = new Light();
                TempLights.Type = StreamUtil.ReadUInt32(stream);
                TempLights.spriteRes = StreamUtil.ReadUInt32(stream);
                TempLights.Brightness = StreamUtil.ReadFloat(stream);
                TempLights.UnknownInt1 = StreamUtil.ReadUInt32(stream);
                TempLights.Colour = StreamUtil.ReadVector3(stream);
                TempLights.Direction = StreamUtil.ReadVector3(stream);
                TempLights.Position = StreamUtil.ReadVector3(stream);
                TempLights.LowestXYZ = StreamUtil.ReadVector3(stream);
                TempLights.HighestXYZ = StreamUtil.ReadVector3(stream);
                TempLights.OuterConeCosine = StreamUtil.ReadFloat(stream);
                TempLights.UnknownInt2 = StreamUtil.ReadUInt32(stream);
                TempLights.UnknownFloat3 = StreamUtil.ReadFloat(stream);
                TempLights.UnknownInt3 = StreamUtil.ReadUInt32(stream);
                lights.Add(TempLights);
            }

            //Spline Data
            stream.Position = SplineOffset;
            splines = new List<Spline>();
            for (int i = 0; i < NumSplines; i++)
            {
                Spline spline = new Spline();
                spline.LowestXYZ = StreamUtil.ReadVector3(stream);
                spline.HighestXYZ = StreamUtil.ReadVector3(stream);
                spline.Unknown1 = StreamUtil.ReadUInt32(stream);
                spline.SplineSegmentCount = StreamUtil.ReadUInt32(stream);
                spline.SplineSegmentPosition = StreamUtil.ReadUInt32(stream);
                spline.Unknown2 = StreamUtil.ReadUInt32(stream);
                splines.Add(spline);
            }

            //Spline Segments
            stream.Position = SplineSegmentOffset;
            splinesSegments = new List<SplinesSegments>();
            for (int i = 0; i < NumSplineSegments; i++)
            {
                SplinesSegments splinesSegment = new SplinesSegments();

                splinesSegment.Point4 = StreamUtil.ReadVector4(stream);
                splinesSegment.Point3 = StreamUtil.ReadVector4(stream);
                splinesSegment.Point2 = StreamUtil.ReadVector4(stream);
                splinesSegment.ControlPoint = StreamUtil.ReadVector4(stream);

                splinesSegment.Coefficient1 = StreamUtil.ReadFloat(stream);
                splinesSegment.Coefficient2 = StreamUtil.ReadFloat(stream);
                splinesSegment.Coefficient3 = StreamUtil.ReadFloat(stream);
                splinesSegment.Coefficient4 = StreamUtil.ReadFloat(stream);

                splinesSegment.PreviousSegment = StreamUtil.ReadUInt32(stream);
                splinesSegment.NextSegment = StreamUtil.ReadUInt32(stream);
                splinesSegment.SplineParent = StreamUtil.ReadUInt32(stream);

                splinesSegment.LowestXYZ = StreamUtil.ReadVector3(stream);
                splinesSegment.HighestXYZ = StreamUtil.ReadVector3(stream);

                splinesSegment.SegmentDisatnce = StreamUtil.ReadFloat(stream);
                splinesSegment.PreviousSegmentsDistance = StreamUtil.ReadFloat(stream);
                splinesSegment.Unknown32 = StreamUtil.ReadUInt32(stream);
                splinesSegments.Add(splinesSegment);
            }

            //Texture Flips
            textureFlipbooks = new List<TextureFlipbook>();
            stream.Position = TextureFlipbookOffset;
            for (int i = 0; i < NumTextureFlipbooks; i++)
            {
                var TempTextureFlip = new TextureFlipbook();
                TempTextureFlip.ImageCount = StreamUtil.ReadUInt32(stream);
                TempTextureFlip.ImagePositions = new List<int>();
                for (int a = 0; a < TempTextureFlip.ImageCount; a++)
                {
                    TempTextureFlip.ImagePositions.Add(StreamUtil.ReadUInt32(stream));
                }
                textureFlipbooks.Add(TempTextureFlip);
            }

            //ModelPointers
            stream.Position = ModelPointerOffset;
            ModelPointers = new List<int>();
            for (int i = 0; i < NumModels; i++)
            {
                ModelPointers.Add(StreamUtil.ReadUInt32(stream));
            }

            //ModelHeaders
            stream.Position = ModelsOffset;
            modelData = new List<Models>();
            for (int i = 0; i < ModelPointers.Count; i++)
            {
                stream.Position = ModelsOffset + ModelPointers[i];
                var TempHeader = new Models();
                TempHeader.TotalLength = StreamUtil.ReadUInt32(stream);
                TempHeader.ObjectCount = StreamUtil.ReadUInt32(stream);
                TempHeader.ObjectOffset = StreamUtil.ReadUInt32(stream);
                TempHeader.MaterialBlockID = StreamUtil.ReadUInt32(stream);
                TempHeader.Unknown3 = StreamUtil.ReadUInt32(stream); //Does change sometimes
                TempHeader.AnimTime = StreamUtil.ReadFloat(stream);
                TempHeader.Scale = StreamUtil.ReadVector3(stream);
                TempHeader.TotalMeshCount = StreamUtil.ReadUInt32(stream);
                TempHeader.VertexCount = StreamUtil.ReadUInt32(stream);
                TempHeader.TriStripCount = StreamUtil.ReadUInt32(stream);
                TempHeader.Unknown4 = StreamUtil.ReadUInt32(stream); //Who even knows

                TempHeader.NonTriCount = StreamUtil.ReadUInt32(stream);

                TempHeader.ModelObjects = new List<ObjectHeader>();
                for (int a = 0; a < TempHeader.ObjectCount; a++)
                {
                    var TempPrefab = new ObjectHeader();
                    long StartPos = stream.Position;
                    TempPrefab.ParentID = StreamUtil.ReadUInt32(stream);
                    TempPrefab.ObjectHighOffset = StreamUtil.ReadUInt32(stream);
                    TempPrefab.ObjectMediumOffset = StreamUtil.ReadUInt32(stream);
                    TempPrefab.ObjectLowOffset = StreamUtil.ReadUInt32(stream);
                    TempPrefab.AnimOffset = StreamUtil.ReadUInt32(stream);
                    TempPrefab.Matrix4x4Offset = StreamUtil.ReadUInt32(stream);

                    long tempPos = stream.Position;
                    if (TempPrefab.Matrix4x4Offset != -1)
                    {
                        stream.Position = StartPos + TempPrefab.Matrix4x4Offset;
                        TempPrefab.IncludeMatrix = true;
                        TempPrefab.matrix4X4 = StreamUtil.ReadMatrix4x4(stream);
                    }

                    if (TempPrefab.ObjectHighOffset != 0 && TempPrefab.ObjectHighOffset != -1)
                    {
                        stream.Position = StartPos + TempPrefab.ObjectHighOffset;

                        ObjectData meshHeader = new ObjectData();
                        meshHeader.TotalEntryLength = StreamUtil.ReadUInt32(stream);
                        meshHeader.LowestXYZ = StreamUtil.ReadVector3(stream);
                        meshHeader.HighestXYZ = StreamUtil.ReadVector3(stream);

                        meshHeader.Flags = StreamUtil.ReadUInt32(stream);
                        meshHeader.MeshCount = StreamUtil.ReadUInt32(stream);
                        meshHeader.FaceCount = StreamUtil.ReadUInt32(stream);

                        meshHeader.TotalOffsetsLength = StreamUtil.ReadUInt32(stream);

                        meshHeader.MeshOffsetPositions = new List<int>();
                        for (int c = 0; c < meshHeader.MeshCount; c++)
                        {
                            meshHeader.MeshOffsetPositions.Add(StreamUtil.ReadUInt32(stream));
                        }

                        meshHeader.MeshOffsets = new List<MeshOffsets>();
                        for (int b = 0; b < meshHeader.MeshCount; b++)
                        {
                            var context = new MeshOffsets();
                            context.EntryLength = StreamUtil.ReadUInt32(stream);
                            context.MaterialBlockPos = StreamUtil.ReadUInt32(stream);
                            context.MeshDataLength = StreamUtil.ReadUInt32(stream);
                            context.StartPos = StreamUtil.ReadUInt32(stream);
                            context.Length1 = StreamUtil.ReadUInt32(stream);
                            context.Length2 = StreamUtil.ReadUInt32(stream);
                            context.Length3 = StreamUtil.ReadUInt32(stream);
                            meshHeader.MeshOffsets.Add(context);
                        }
                        TempPrefab.objectData = meshHeader;
                    }

                    if (TempPrefab.AnimOffset != 0)
                    {
                        stream.Position = StartPos + TempPrefab.AnimOffset;
                        TempPrefab.IncludeAnimation = true;
                        //Load Stuff
                        var TempAnimation = new ObjectAnimation();

                        //Possibly Starting Animation Postion/Rotation
                        TempAnimation.BasePosition = StreamUtil.ReadVector3(stream);
                        TempAnimation.BaseRotation = StreamUtil.ReadVector3(stream);

                        TempAnimation.AnimationAction = StreamUtil.ReadUInt32(stream);

                        //Animation Type
                        //1 - X Position
                        //2 - Y Position
                        //4 - Z Position
                        //8 - X Rotate
                        //16 - Y Rotate
                        //32 - Z Rotate

                        TempAnimation.OffsetCount = StreamUtil.ReadUInt32(stream);
                        TempAnimation.OffsetStart = StreamUtil.ReadUInt32(stream);

                        TempAnimation.Offsets = new List<int>();

                        for (int b = 0; b < TempAnimation.OffsetCount; b++)
                        {
                            TempAnimation.Offsets.Add(StreamUtil.ReadUInt32(stream));
                        }

                        TempAnimation.animationEntries = new List<AnimationEntry>();
                        for (int b = 0; b < TempAnimation.Offsets.Count; b++)
                        {
                            stream.Position = StartPos + TempPrefab.AnimOffset + TempAnimation.Offsets[b];
                            var TempAnimationEntry = new AnimationEntry();

                            TempAnimationEntry.MathCount = StreamUtil.ReadUInt32(stream);
                            TempAnimationEntry.MathOffset = StreamUtil.ReadUInt32(stream);

                            TempAnimationEntry.animationMaths = new List<AnimationMath>();

                            for (int c = 0; c < TempAnimationEntry.MathCount; c++)
                            {
                                AnimationMath TempMath = new AnimationMath();
                                TempMath.Coefficient1 = StreamUtil.ReadFloat(stream);
                                TempMath.Coefficient2 = StreamUtil.ReadFloat(stream);
                                TempMath.Coefficient3 = StreamUtil.ReadFloat(stream);
                                TempMath.Coefficient4 = StreamUtil.ReadFloat(stream);
                                TempMath.StartTime = StreamUtil.ReadFloat(stream);
                                TempMath.EndTime = StreamUtil.ReadFloat(stream);
                                TempAnimationEntry.animationMaths.Add(TempMath);
                            }

                            TempAnimation.animationEntries.Add(TempAnimationEntry);
                        }

                        TempPrefab.objectAnimation = TempAnimation;
                    }
                    stream.Position = tempPos;
                    TempHeader.ModelObjects.Add(TempPrefab);
                }
                modelData.Add(TempHeader);
            }

            //Particle Model Pointers
            stream.Position = ParticleModelPointerOffset;
            ParticleModelPointers = new List<int>();
            for (int i = 0; i < NumParticleModel; i++)
            {
                ParticleModelPointers.Add(StreamUtil.ReadUInt32(stream));
            }

            //Particle Models
            particleModels = new List<ParticleModel>();
            for (int i = 0; i < NumParticleModel; i++)
            {
                stream.Position = ParticleModelsOffset + ParticleModelPointers[i];
                ParticleModel TempParticleModel = new ParticleModel();
                TempParticleModel.ByteSize = StreamUtil.ReadUInt32(stream);
                TempParticleModel.ParticleHeaderCount = StreamUtil.ReadUInt32(stream);
                TempParticleModel.ParticleHeadersOffset = StreamUtil.ReadUInt32(stream);

                TempParticleModel.U1 = StreamUtil.ReadUInt32(stream);
                TempParticleModel.U2 = StreamUtil.ReadUInt32(stream);
                TempParticleModel.U3 = StreamUtil.ReadUInt32(stream);
                TempParticleModel.U4 = StreamUtil.ReadUInt32(stream);
                TempParticleModel.U5 = StreamUtil.ReadUInt32(stream);

                TempParticleModel.ParticleObjectHeaders = new List<ParticleObjectHeader>();
                stream.Position = ParticleModelsOffset + ParticleModelPointers[i] + TempParticleModel.ParticleHeadersOffset;
                for (int a = 0; a < TempParticleModel.ParticleHeaderCount; a++)
                {
                    ParticleObjectHeader NewHeader = new ParticleObjectHeader();

                    NewHeader.U1 = StreamUtil.ReadUInt32(stream);
                    NewHeader.ObjectOffset = StreamUtil.ReadUInt32(stream);
                    NewHeader.U3 = StreamUtil.ReadUInt32(stream);
                    NewHeader.U4 = StreamUtil.ReadUInt32(stream);

                    NewHeader.ParticleObject = new ParticleObject();
                    int TempPos = (int)stream.Position;
                    stream.Position = ParticleModelsOffset + ParticleModelPointers[i] + TempParticleModel.ParticleHeadersOffset + NewHeader.ObjectOffset;

                    NewHeader.ParticleObject.ByteSize = StreamUtil.ReadUInt32(stream);
                    NewHeader.ParticleObject.LowestXYZ = StreamUtil.ReadVector3(stream);
                    NewHeader.ParticleObject.HighestXYZ = StreamUtil.ReadVector3(stream);
                    NewHeader.ParticleObject.U1 = StreamUtil.ReadUInt32(stream);

                    NewHeader.ParticleObject.AnimationCount = StreamUtil.ReadUInt32(stream);
                    NewHeader.ParticleObject.AnimationOffset = StreamUtil.ReadUInt32(stream);
                    NewHeader.ParticleObject.animationFrames = new List<AnimationFrames>();
                    stream.Position = ParticleModelsOffset + ParticleModelPointers[i] + TempParticleModel.ParticleHeadersOffset + NewHeader.ObjectOffset + NewHeader.ParticleObject.AnimationOffset;
                    for (int b = 0; b < NewHeader.ParticleObject.AnimationCount; b++)
                    {
                        var NewAnimationFrame = new AnimationFrames();
                        NewAnimationFrame.Position = StreamUtil.ReadVector3(stream);
                        NewAnimationFrame.Rotation = StreamUtil.ReadVector3(stream);
                        NewAnimationFrame.Radius = StreamUtil.ReadFloat(stream);

                        NewHeader.ParticleObject.animationFrames.Add(NewAnimationFrame);
                    }

                    stream.Position = TempPos;
                    TempParticleModel.ParticleObjectHeaders.Add(NewHeader);
                }


                particleModels.Add(TempParticleModel);
            }

            //Camera Pointers
            stream.Position = CameraPointerOffset;
            CameraPointers = new List<int>();
            for (int i = 0; i < NumCameras; i++)
            {
                CameraPointers.Add(StreamUtil.ReadUInt32(stream));
            }

            //Camera Data
            Cameras = new List<CameraInstance>();
            for (int i = 0; i < NumCameras; i++)
            {
                stream.Position = CamerasOffset + CameraPointers[i];
                CameraInstance TempCamera = new CameraInstance();

                TempCamera.ByteSize = StreamUtil.ReadUInt32(stream);
                TempCamera.Translation = StreamUtil.ReadVector3(stream);
                TempCamera.Rotation = StreamUtil.ReadVector3(stream);
                TempCamera.Type = StreamUtil.ReadUInt32(stream);
                TempCamera.FocalLength = StreamUtil.ReadFloat(stream);
                TempCamera.AspectRatio = StreamUtil.ReadFloat(stream);
                TempCamera.Aperture = StreamUtil.ReadVector2(stream);
                TempCamera.ClipPlane = StreamUtil.ReadVector2(stream);
                TempCamera.IntrestPoint = StreamUtil.ReadVector3(stream);
                TempCamera.UpVector = StreamUtil.ReadVector3(stream);
                TempCamera.AnimTime = StreamUtil.ReadFloat(stream);
                TempCamera.AnimationOffset = StreamUtil.ReadUInt32(stream);

                TempCamera.AnimationInitial = new CameraAnimationInitial();

                stream.Position = CamerasOffset + CameraPointers[i] + TempCamera.AnimationOffset; // Dont Really need to do this but i will

                TempCamera.AnimationInitial.InitialPosition = StreamUtil.ReadVector3(stream);
                TempCamera.AnimationInitial.InitalRotation = StreamUtil.ReadVector3(stream);

                TempCamera.AnimationInitial.U0 = StreamUtil.ReadFloat(stream, true);

                TempCamera.AnimationInitial.AnimationHeaderCount = StreamUtil.ReadUInt32(stream);
                TempCamera.AnimationInitial.AnimationHeaderOffset = StreamUtil.ReadUInt32(stream);

                stream.Position = CamerasOffset + CameraPointers[i] + TempCamera.AnimationOffset + TempCamera.AnimationInitial.AnimationHeaderOffset; // Dont Really need to do this but i will

                TempCamera.AnimationInitial.AnimationHeaderPointers = new List<int>();

                for (int a = 0; a < TempCamera.AnimationInitial.AnimationHeaderCount; a++)
                {
                    TempCamera.AnimationInitial.AnimationHeaderPointers.Add(StreamUtil.ReadUInt32(stream));
                }

                TempCamera.AnimationInitial.AnimationHeaders = new List<CameraAnimationHeader>();

                //Really dont need to do this but im gonna
                for (int a = 0; a < TempCamera.AnimationInitial.AnimationHeaderPointers.Count; a++)
                {
                    stream.Position = CamerasOffset + CameraPointers[i] + TempCamera.AnimationOffset + TempCamera.AnimationInitial.AnimationHeaderPointers[a];
                    var TempAnimationHeader = new CameraAnimationHeader();

                    TempAnimationHeader.Count = StreamUtil.ReadUInt32(stream);
                    TempAnimationHeader.Action = StreamUtil.ReadUInt32(stream);
                    TempAnimationHeader.AnimationDatas = new List<CameraAnimationData>();

                    for (int b = 0; b < TempAnimationHeader.Count; b++)
                    {
                        var NewAnimData = new CameraAnimationData();

                        NewAnimData.Translation = StreamUtil.ReadVector3(stream);
                        NewAnimData.Rotation = StreamUtil.ReadVector3(stream);

                        TempAnimationHeader.AnimationDatas.Add(NewAnimData);
                    }

                    TempCamera.AnimationInitial.AnimationHeaders.Add(TempAnimationHeader);
                }


                Cameras.Add(TempCamera);
            }

            //Hash Data
            if (HashOffset != 0)
            {
                stream.Position = HashOffset;
                hashData = new HashData();
                hashData.TotalLength = StreamUtil.ReadUInt32(stream);
                hashData.CountU1 = StreamUtil.ReadUInt32(stream);
                hashData.OffsetU1 = StreamUtil.ReadUInt32(stream);
                hashData.CountInstances = StreamUtil.ReadUInt32(stream);
                hashData.OffsetInstances = StreamUtil.ReadUInt32(stream);
                hashData.CountU2 = StreamUtil.ReadUInt32(stream);
                hashData.OffsetU2 = StreamUtil.ReadUInt32(stream);
                hashData.CountLights = StreamUtil.ReadUInt32(stream);
                hashData.OffsetLights = StreamUtil.ReadUInt32(stream);
                hashData.CountU4 = StreamUtil.ReadUInt32(stream);
                hashData.OffsetU4 = StreamUtil.ReadUInt32(stream);
                hashData.CountCamera = StreamUtil.ReadUInt32(stream);
                hashData.OffsetCamera = StreamUtil.ReadUInt32(stream);

                hashData.InstanceHash = new List<HashDataUnknown>();
                hashData.LightsHash = new List<HashDataUnknown>();
                hashData.CameraHash = new List<HashDataUnknown>();

                stream.Position = hashData.OffsetInstances + HashOffset;
                for (int i = 0; i < hashData.CountInstances; i++)
                {
                    HashDataUnknown NewHash = new HashDataUnknown();
                    NewHash.Hash = StreamUtil.ReadUInt32(stream);
                    NewHash.ObjectUID = StreamUtil.ReadUInt32(stream);
                    hashData.InstanceHash.Add(NewHash);
                }

                stream.Position = hashData.OffsetLights + HashOffset;
                for (int i = 0; i < hashData.CountLights; i++)
                {
                    HashDataUnknown NewHash = new HashDataUnknown();
                    NewHash.Hash = StreamUtil.ReadUInt32(stream);
                    NewHash.ObjectUID = StreamUtil.ReadUInt32(stream);
                    hashData.LightsHash.Add(NewHash);
                }

                stream.Position = hashData.OffsetCamera + HashOffset;
                for (int i = 0; i < hashData.CountCamera; i++)
                {
                    HashDataUnknown NewHash = new HashDataUnknown();
                    NewHash.Hash = StreamUtil.ReadUInt32(stream);
                    NewHash.ObjectUID = StreamUtil.ReadUInt32(stream);
                    hashData.CameraHash.Add(NewHash);
                }
            }
            //New Model Reading Method
            //Make a way to combine models
            int MeshID = 0;
            stream.Position = MeshDataOffset;
            for (int i = 0; i < modelData.Count; i++)
            {
                var TempPrefabData = modelData[i];
                if (TempPrefabData.Scale.X == 0)
                {
                    TempPrefabData.Scale.X = 1;
                }
                if (TempPrefabData.Scale.Y == 0)
                {
                    TempPrefabData.Scale.Y = 1;
                }
                if (TempPrefabData.Scale.Z == 0)
                {
                    TempPrefabData.Scale.Z = 1;
                }
                for (int a = 0; a < TempPrefabData.ModelObjects.Count; a++)
                {
                    var TempObjects = TempPrefabData.ModelObjects[a];
                    if (TempObjects.objectData.MeshOffsets != null && !TempObjects.objectData.MeshOffsets.Equals(new List<MeshOffsets>()))
                    {
                        for (int b = 0; b < TempObjects.objectData.MeshOffsets.Count; b++)
                        {
                            var TempMeshOffset = TempObjects.objectData.MeshOffsets[b];
                            var TempMeshData = new PS2.Mesh();
                            TempMeshData.meshChunk = new List<MeshChunk>();
                            stream.Position = TempObjects.objectData.MeshOffsets[b].StartPos + MeshDataOffset;
                            while (true)
                            {
                                var temp = ReadMeshPS2(stream, TempPrefabData.Scale);
                                TempMeshData.meshChunk.Add(temp);
                                stream.Position += 31;
                                if (StreamUtil.ReadUInt8(stream) == 0x6C)
                                {
                                    stream.Position -= 32;
                                }
                                else
                                {
                                    break;
                                }
                            }
                            TempMeshData = objTriPBDHandler.GenerateFaces(TempMeshData);
                            TempMeshOffset.PS2Mesh = TempMeshData;
                            TempMeshOffset.MeshID = MeshID;
                            TempMeshOffset.MeshPath = MeshID.ToString() + ".obj";
                            TempObjects.objectData.MeshOffsets[b] = TempMeshOffset;
                            MeshID++;
                        }
                    }
                    TempPrefabData.ModelObjects[a] = TempObjects;
                }
                modelData[i] = TempPrefabData;
            }
        }

        public void LoadXbox(Stream stream)
        {
            NumPlayerStarts = StreamUtil.ReadUInt32(stream); 
            NumPatches = StreamUtil.ReadUInt32(stream); 
            NumPatchPoints = StreamUtil.ReadUInt32(stream);
            NumVertexData = StreamUtil.ReadUInt32(stream);
            NumInstances = StreamUtil.ReadUInt32(stream);
            NumParticleInstances = StreamUtil.ReadUInt32(stream);
            NumMaterials = StreamUtil.ReadUInt32(stream);
            NumMaterialBlocks = StreamUtil.ReadUInt32(stream);
            NumLights = StreamUtil.ReadUInt32(stream);
            NumSplines = StreamUtil.ReadUInt32(stream);
            NumSplineSegments = StreamUtil.ReadUInt32(stream);
            NumTextureFlipbooks = StreamUtil.ReadUInt32(stream);
            NumModels = StreamUtil.ReadUInt32(stream);
            NumParticleModel = StreamUtil.ReadUInt32(stream);
            NumTextures = StreamUtil.ReadUInt32(stream);
            NumCameras = StreamUtil.ReadUInt32(stream); //Used in SSXFE MAP
            NumUnknown3 = StreamUtil.ReadUInt32(stream);
            NumNormals = StreamUtil.ReadUInt32(stream);

            PlayerStartOffset = StreamUtil.ReadUInt32(stream);
            PatchOffset = StreamUtil.ReadUInt32(stream);
            PatchOffsetPoints = StreamUtil.ReadUInt32(stream);
            VertexOffset = StreamUtil.ReadUInt32(stream);
            InstanceOffset = StreamUtil.ReadUInt32(stream);
            ParticleInstancesOffset = StreamUtil.ReadUInt32(stream);
            MaterialOffset = StreamUtil.ReadUInt32(stream);
            MaterialBlocksOffset = StreamUtil.ReadUInt32(stream);
            LightsOffset = StreamUtil.ReadUInt32(stream);
            SplineOffset = StreamUtil.ReadUInt32(stream);
            SplineSegmentOffset = StreamUtil.ReadUInt32(stream);
            TextureFlipbookOffset = StreamUtil.ReadUInt32(stream);
            ModelPointerOffset = StreamUtil.ReadUInt32(stream);
            ModelsOffset = StreamUtil.ReadUInt32(stream);
            ParticleModelPointerOffset = StreamUtil.ReadUInt32(stream);
            ParticleModelsOffset = StreamUtil.ReadUInt32(stream);
            CameraPointerOffset = StreamUtil.ReadUInt32(stream);
            CamerasOffset = StreamUtil.ReadUInt32(stream);
            HashOffset = StreamUtil.ReadUInt32(stream);
            NormalsOffset = StreamUtil.ReadUInt32(stream);

            //New Data
            stream.Position = PatchOffset;
            Patches = new List<Patch>();
            for (int i = 0; i < NumPatches; i++)
            {
                Patch patch = new Patch();

                patch.LightMapPoint = stream.ReadVector4();

                patch.UVPoint1 = stream.ReadVector4();
                patch.UVPoint2 = stream.ReadVector4();
                patch.UVPoint3 = stream.ReadVector4();
                patch.UVPoint4 = stream.ReadVector4();

                patch.R4C4 = stream.ReadVector4();
                patch.R4C3 = stream.ReadVector4();
                patch.R4C2 = stream.ReadVector4();
                patch.R4C1 = stream.ReadVector4();

                patch.R3C4 = stream.ReadVector4();
                patch.R3C3 = stream.ReadVector4();
                patch.R3C2 = stream.ReadVector4();
                patch.R3C1 = stream.ReadVector4();

                patch.R2C4 = stream.ReadVector4();
                patch.R2C3 = stream.ReadVector4();
                patch.R2C2 = stream.ReadVector4();
                patch.R2C1 = stream.ReadVector4();

                patch.R1C4 = stream.ReadVector4();
                patch.R1C3 = stream.ReadVector4();
                patch.R1C2 = stream.ReadVector4();
                patch.R1C1 = stream.ReadVector4();

                patch.LowestXYZ = stream.ReadVector3();
                patch.HighestXYZ = stream.ReadVector3();

                patch.SurfaceType = StreamUtil.ReadUInt32(stream);
                patch.U1 = stream.ReadUInt32();
                patch.U2 = stream.ReadUInt32();
                patch.U3 = stream.ReadUInt32();
                patch.U4 = stream.ReadUInt32();
                patch.LTGGroup = stream.ReadUInt32();

                patch.Point1 = stream.ReadVector4();
                patch.Point2 = stream.ReadVector4();
                patch.Point3 = stream.ReadVector4();
                patch.Point4 = stream.ReadVector4();

                patch.TextureAssigment = StreamUtil.ReadInt16(stream);
                patch.BumpAssigment = StreamUtil.ReadInt16(stream);
                patch.LightmapID = StreamUtil.ReadInt16(stream);
                patch.UnusedResourceId2 = stream.ReadUInt16();

                patch.NormalIndex = new ushort[64];
                for (int j = 0; j < 64; j++)
                {
                    patch.NormalIndex[j] = stream.ReadUInt16();
                }

                patch.TangentIndex = new ushort[64];
                for (int j = 0; j < 64; j++)
                {
                    patch.TangentIndex[j] = stream.ReadUInt16();
                }

                patch.U11 = stream.ReadUInt16();

                patch.PatchVisablity = StreamUtil.ReadInt16(stream);

                patch.U13 = stream.ReadUInt32();

                Patches.Add(patch);
            }

            stream.Position = PatchOffsetPoints;
            patchPointDatas = new List<PatchPointData>();
            for (int i = 0; i < NumPatches*16; i++)
            {
                var NewPatchData = new PatchPointData();

                NewPatchData.Vector3 = stream.ReadVector3();
                NewPatchData.UV = StreamUtil.ReadVector2(stream);

                patchPointDatas.Add(NewPatchData);
            }

            stream.Position = VertexOffset;
            vertexData = new VertexData();
            vertexData.VertexCount = StreamUtil.ReadUInt32(stream);
            vertexData.U0 = StreamUtil.ReadInt32(stream);
            vertexData.U1 = StreamUtil.ReadInt32(stream);

            vertexData.pointDatas = new List<PointData>();
            for (int i = 0; i < vertexData.VertexCount; i++)
            {
                var pointData = new PointData();

                pointData.vector3s = StreamUtil.ReadVector3(stream);
                pointData.normals = StreamUtil.ReadVector3(stream);
                pointData.uvs = StreamUtil.ReadVector2(stream);

                vertexData.pointDatas.Add(pointData);
            }

            stream.Position = InstanceOffset;
            Instances = new List<Instance>();
            for (int i = 0; i < NumInstances; i++)
            {
                var TempInstance = new Instance();
                TempInstance.matrix4X4 = StreamUtil.ReadMatrix4x4(stream);

                TempInstance.ModelID = StreamUtil.ReadUInt32(stream);
                TempInstance.PrevInstance = StreamUtil.ReadUInt32(stream);
                TempInstance.NextInstance = StreamUtil.ReadUInt32(stream);

                TempInstance.LowestXYZ = StreamUtil.ReadVector3(stream);
                TempInstance.HighestXYZ = StreamUtil.ReadVector3(stream);

                TempInstance.UnknownInt26 = StreamUtil.ReadUInt32(stream);
                TempInstance.UnknownInt27 = StreamUtil.ReadUInt32(stream);
                TempInstance.UnknownInt28 = StreamUtil.ReadUInt32(stream);
                TempInstance.ModelID2 = StreamUtil.ReadUInt32(stream);
                TempInstance.UnknownInt30 = StreamUtil.ReadUInt32(stream);
                TempInstance.UnknownInt31 = StreamUtil.ReadUInt32(stream);
                TempInstance.UnknownInt32 = StreamUtil.ReadUInt32(stream);

                TempInstance.LightIndex = StreamUtil.ReadUInt32(stream);
                TempInstance.LightStrength = StreamUtil.ReadFloat(stream);
                TempInstance.UnknownInt35 = StreamUtil.ReadUInt32(stream);
                TempInstance.UnknownInt36 = StreamUtil.ReadUInt32(stream);

                Instances.Add(TempInstance);
            }

            stream.Position = ParticleInstancesOffset;
            particleInstances = new List<ParticleInstance>();
            for (int i = 0; i < NumParticleInstances; i++)
            {
                ParticleInstance TempParticle = new ParticleInstance();
                TempParticle.matrix4X4 = StreamUtil.ReadMatrix4x4(stream);
                TempParticle.ParticleModelIndex = StreamUtil.ReadUInt32(stream);
                TempParticle.LowestXYZ = StreamUtil.ReadVector3(stream);
                TempParticle.HighestXYZ = StreamUtil.ReadVector3(stream);
                TempParticle.UnknownInt8 = StreamUtil.ReadUInt32(stream);
                TempParticle.UnknownInt9 = StreamUtil.ReadUInt32(stream);
                TempParticle.UnknownInt10 = StreamUtil.ReadUInt32(stream);
                TempParticle.UnknownInt11 = StreamUtil.ReadUInt32(stream);
                TempParticle.UnknownInt12 = StreamUtil.ReadUInt32(stream);
                particleInstances.Add(TempParticle);
            }

            stream.Position = MaterialOffset;
            materials = new List<TrickyMaterial>();
            for (int i = 0; i < NumMaterials; i++)
            {
                var TempMaterial = new TrickyMaterial();
                TempMaterial.TextureID = StreamUtil.ReadInt16(stream);
                TempMaterial.UnknownInt2 = StreamUtil.ReadInt16(stream);
                TempMaterial.UnknownInt3 = StreamUtil.ReadUInt32(stream);

                TempMaterial.UnknownFloat1 = StreamUtil.ReadFloat(stream);
                TempMaterial.UnknownFloat2 = StreamUtil.ReadFloat(stream);
                TempMaterial.UnknownFloat3 = StreamUtil.ReadFloat(stream);
                TempMaterial.UnknownFloat4 = StreamUtil.ReadFloat(stream);

                TempMaterial.UnknownInt8 = StreamUtil.ReadUInt32(stream);

                TempMaterial.UnknownFloat5 = StreamUtil.ReadFloat(stream);
                TempMaterial.UnknownFloat6 = StreamUtil.ReadFloat(stream);
                TempMaterial.UnknownFloat7 = StreamUtil.ReadFloat(stream);
                TempMaterial.UnknownFloat8 = StreamUtil.ReadFloat(stream);

                TempMaterial.UnknownInt13 = StreamUtil.ReadUInt32(stream);
                TempMaterial.UnknownInt14 = StreamUtil.ReadUInt32(stream);
                TempMaterial.UnknownInt15 = StreamUtil.ReadUInt32(stream);
                TempMaterial.UnknownInt16 = StreamUtil.ReadUInt32(stream);
                TempMaterial.UnknownInt17 = StreamUtil.ReadUInt32(stream);
                TempMaterial.AppearanceFlags = StreamUtil.ReadUInt32(stream);

                TempMaterial.TextureFlipbookID = StreamUtil.ReadInt16(stream);
                TempMaterial.UnknownInt20 = StreamUtil.ReadInt16(stream);

                materials.Add(TempMaterial);
            }

            stream.Position = MaterialBlocksOffset;
            materialBlocks = new List<MaterialBlock>();
            for (int i = 0; i < NumMaterialBlocks; i++)
            {
                var TempMaterialBlock = new MaterialBlock();
                TempMaterialBlock.BlockCount = StreamUtil.ReadUInt32(stream);
                TempMaterialBlock.ints = new List<int>();
                for (int a = 0; a < TempMaterialBlock.BlockCount; a++)
                {
                    TempMaterialBlock.ints.Add(StreamUtil.ReadUInt32(stream));
                }
                materialBlocks.Add(TempMaterialBlock);
            }

            stream.Position = LightsOffset;
            lights = new List<Light>();
            for (int i = 0; i < NumLights; i++)
            {
                var TempLights = new Light();
                TempLights.Type = StreamUtil.ReadUInt32(stream);
                TempLights.spriteRes = StreamUtil.ReadUInt32(stream);
                TempLights.Brightness = StreamUtil.ReadFloat(stream);
                TempLights.UnknownInt1 = StreamUtil.ReadUInt32(stream);
                TempLights.Colour = StreamUtil.ReadVector3(stream);
                TempLights.Direction = StreamUtil.ReadVector3(stream);
                TempLights.Position = StreamUtil.ReadVector3(stream);
                TempLights.LowestXYZ = StreamUtil.ReadVector3(stream);
                TempLights.HighestXYZ = StreamUtil.ReadVector3(stream);
                TempLights.OuterConeCosine = StreamUtil.ReadFloat(stream);
                TempLights.UnknownInt2 = StreamUtil.ReadUInt32(stream);
                TempLights.UnknownFloat3 = StreamUtil.ReadFloat(stream);
                TempLights.UnknownInt3 = StreamUtil.ReadUInt32(stream);
                lights.Add(TempLights);
            }

            stream.Position = SplineOffset;
            splines = new List<Spline>();
            for (int i = 0; i < NumSplines; i++)
            {
                Spline spline = new Spline();
                spline.LowestXYZ = StreamUtil.ReadVector3(stream);
                spline.HighestXYZ = StreamUtil.ReadVector3(stream);
                spline.Unknown1 = StreamUtil.ReadUInt32(stream);
                spline.SplineSegmentCount = StreamUtil.ReadUInt32(stream);
                spline.SplineSegmentPosition = StreamUtil.ReadUInt32(stream);
                spline.Unknown2 = StreamUtil.ReadUInt32(stream);
                splines.Add(spline);
            }

            stream.Position = SplineSegmentOffset;
            splinesSegments = new List<SplinesSegments>();
            for (int i = 0; i < NumSplineSegments; i++)
            {
                SplinesSegments splinesSegment = new SplinesSegments();

                splinesSegment.Point4 = StreamUtil.ReadVector4(stream);
                splinesSegment.Point3 = StreamUtil.ReadVector4(stream);
                splinesSegment.Point2 = StreamUtil.ReadVector4(stream);
                splinesSegment.ControlPoint = StreamUtil.ReadVector4(stream);

                splinesSegment.Coefficient1 = StreamUtil.ReadFloat(stream);
                splinesSegment.Coefficient2 = StreamUtil.ReadFloat(stream);
                splinesSegment.Coefficient3 = StreamUtil.ReadFloat(stream);
                splinesSegment.Coefficient4 = StreamUtil.ReadFloat(stream);

                splinesSegment.PreviousSegment = StreamUtil.ReadUInt32(stream);
                splinesSegment.NextSegment = StreamUtil.ReadUInt32(stream);
                splinesSegment.SplineParent = StreamUtil.ReadUInt32(stream);

                splinesSegment.LowestXYZ = StreamUtil.ReadVector3(stream);
                splinesSegment.HighestXYZ = StreamUtil.ReadVector3(stream);

                splinesSegment.SegmentDisatnce = StreamUtil.ReadFloat(stream);
                splinesSegment.PreviousSegmentsDistance = StreamUtil.ReadFloat(stream);
                splinesSegment.Unknown32 = StreamUtil.ReadUInt32(stream);
                splinesSegments.Add(splinesSegment);
            }

            textureFlipbooks = new List<TextureFlipbook>();
            stream.Position = TextureFlipbookOffset;
            for (int i = 0; i < NumTextureFlipbooks; i++)
            {
                var TempTextureFlip = new TextureFlipbook();
                TempTextureFlip.ImageCount = StreamUtil.ReadUInt32(stream);
                TempTextureFlip.ImagePositions = new List<int>();
                for (int a = 0; a < TempTextureFlip.ImageCount; a++)
                {
                    TempTextureFlip.ImagePositions.Add(StreamUtil.ReadUInt32(stream));
                }
                textureFlipbooks.Add(TempTextureFlip);
            }

            stream.Position = ModelPointerOffset;
            ModelPointers = new List<int>();
            for (int i = 0; i < NumModels; i++)
            {
                ModelPointers.Add(StreamUtil.ReadUInt32(stream));
            }

            //Not Reading Correctly
            int MeshID = 0;
            stream.Position = ModelsOffset;
            modelData = new List<Models>();
            for (int i = 0; i < ModelPointers.Count; i++)
            {
                stream.Position = ModelsOffset + ModelPointers[i];
                var TempHeader = new Models();
                TempHeader.TotalLength = StreamUtil.ReadUInt32(stream);
                TempHeader.ObjectCount = StreamUtil.ReadUInt32(stream);
                TempHeader.ObjectOffset = StreamUtil.ReadUInt32(stream);
                TempHeader.MaterialBlockID = StreamUtil.ReadUInt32(stream);
                TempHeader.Unknown31 = StreamUtil.ReadUInt32(stream); //Xbox only, always 0
                TempHeader.Unknown3 = StreamUtil.ReadUInt32(stream); //Does change sometimes
                TempHeader.AnimTime = StreamUtil.ReadFloat(stream);
                TempHeader.Scale = StreamUtil.ReadVector3(stream);
                TempHeader.TotalMeshCount = StreamUtil.ReadUInt32(stream);
                TempHeader.VertexCount = StreamUtil.ReadUInt32(stream);
                TempHeader.TriStripCount = StreamUtil.ReadUInt32(stream);
                TempHeader.Unknown4 = StreamUtil.ReadUInt32(stream); //Who even knows

                TempHeader.NonTriCount = StreamUtil.ReadUInt32(stream);

                TempHeader.ModelObjects = new List<ObjectHeader>();
                for (int a = 0; a < TempHeader.ObjectCount; a++)
                {
                    var TempPrefab = new ObjectHeader();
                    long StartPos = stream.Position;
                    TempPrefab.ParentID = StreamUtil.ReadUInt32(stream);
                    TempPrefab.ObjectHighOffset = StreamUtil.ReadUInt32(stream);
                    TempPrefab.ObjectMediumOffset = StreamUtil.ReadUInt32(stream);
                    TempPrefab.ObjectLowOffset = StreamUtil.ReadUInt32(stream);
                    TempPrefab.AnimOffset = StreamUtil.ReadUInt32(stream);
                    TempPrefab.Matrix4x4Offset = StreamUtil.ReadUInt32(stream);

                    long tempPos = stream.Position;
                    if (TempPrefab.Matrix4x4Offset != -1)
                    {
                        stream.Position = StartPos + TempPrefab.Matrix4x4Offset;
                        TempPrefab.IncludeMatrix = true;
                        TempPrefab.matrix4X4 = StreamUtil.ReadMatrix4x4(stream);
                    }

                    if (TempPrefab.ObjectHighOffset != 0 && TempPrefab.ObjectHighOffset != -1)
                    {
                        stream.Position = StartPos + TempPrefab.ObjectHighOffset;

                        ObjectData meshHeader = new ObjectData();
                        meshHeader.TotalEntryLength = StreamUtil.ReadUInt32(stream);
                        meshHeader.LowestXYZ = StreamUtil.ReadVector3(stream);
                        meshHeader.HighestXYZ = StreamUtil.ReadVector3(stream);

                        meshHeader.Flags = StreamUtil.ReadUInt32(stream);
                        meshHeader.MeshCount = StreamUtil.ReadUInt32(stream);
                        meshHeader.FaceCount = StreamUtil.ReadUInt32(stream);

                        meshHeader.TotalOffsetsLength = StreamUtil.ReadUInt32(stream);

                        long MeshOffsetStart = stream.Position;

                        meshHeader.MeshOffsetPositions = new List<int>();
                        for (int c = 0; c < meshHeader.MeshCount; c++)
                        {
                            meshHeader.MeshOffsetPositions.Add(StreamUtil.ReadUInt32(stream));
                        }

                        meshHeader.MeshOffsets = new List<MeshOffsets>();
                        for (int b = 0; b < meshHeader.MeshCount; b++)
                        {
                            stream.Position = MeshOffsetStart + 4 * b + meshHeader.MeshOffsetPositions[b];

                            long BlockStart = stream.Position;

                            var context = new MeshOffsets();
                            context.EntryLength = StreamUtil.ReadUInt32(stream);
                            context.MaterialBlockPos = StreamUtil.ReadUInt32(stream);

                            context.IndexOffset = StreamUtil.ReadUInt32(stream);
                            context.StripCount = StreamUtil.ReadInt16(stream);
                            context.Strips = new List<int>();
                            for (int j = 0; j < context.StripCount; j++)
                            {
                                context.Strips.Add(StreamUtil.ReadUInt16(stream));
                            }

                            stream.Position = BlockStart + 4 + context.IndexOffset;
                            context.Indices = new List<int>();

                            int IndexCount = context.Strips.Sum();
                            for (int c = 0; c < IndexCount; c++)
                            {
                                context.Indices.Add(StreamUtil.ReadUInt16(stream));
                            }

                            context.XboxMesh = objTriXBDHandler.GenerateFaces(context.Strips, context.Indices, vertexData);
                            context.MeshID = MeshID;
                            context.MeshPath = MeshID.ToString() + ".obj";
                            MeshID++;

                            meshHeader.MeshOffsets.Add(context);
                        }
                        TempPrefab.objectData = meshHeader;
                    }

                    if (TempPrefab.AnimOffset != 0)
                    {
                        stream.Position = StartPos + TempPrefab.AnimOffset;
                        TempPrefab.IncludeAnimation = true;
                        //Load Stuff
                        var TempAnimation = new ObjectAnimation();

                        //Possibly Starting Animation Postion/Rotation
                        TempAnimation.BasePosition = StreamUtil.ReadVector3(stream);
                        TempAnimation.BaseRotation = StreamUtil.ReadVector3(stream);

                        TempAnimation.AnimationAction = StreamUtil.ReadUInt32(stream);

                        //Animation Type
                        //1 - X Position
                        //2 - Y Position
                        //4 - Z Position
                        //8 - X Rotate
                        //16 - Y Rotate
                        //32 - Z Rotate

                        TempAnimation.OffsetCount = StreamUtil.ReadUInt32(stream);
                        TempAnimation.OffsetStart = StreamUtil.ReadUInt32(stream);

                        TempAnimation.Offsets = new List<int>();

                        for (int b = 0; b < TempAnimation.OffsetCount; b++)
                        {
                            TempAnimation.Offsets.Add(StreamUtil.ReadUInt32(stream));
                        }

                        TempAnimation.animationEntries = new List<AnimationEntry>();
                        for (int b = 0; b < TempAnimation.Offsets.Count; b++)
                        {
                            stream.Position = StartPos + TempPrefab.AnimOffset + TempAnimation.Offsets[b];
                            var TempAnimationEntry = new AnimationEntry();

                            TempAnimationEntry.MathCount = StreamUtil.ReadUInt32(stream);
                            TempAnimationEntry.MathOffset = StreamUtil.ReadUInt32(stream);

                            TempAnimationEntry.animationMaths = new List<AnimationMath>();

                            for (int c = 0; c < TempAnimationEntry.MathCount; c++)
                            {
                                AnimationMath TempMath = new AnimationMath();
                                TempMath.Coefficient1 = StreamUtil.ReadFloat(stream);
                                TempMath.Coefficient2 = StreamUtil.ReadFloat(stream);
                                TempMath.Coefficient3 = StreamUtil.ReadFloat(stream);
                                TempMath.Coefficient4 = StreamUtil.ReadFloat(stream);
                                TempMath.StartTime = StreamUtil.ReadFloat(stream);
                                TempMath.EndTime = StreamUtil.ReadFloat(stream);
                                TempAnimationEntry.animationMaths.Add(TempMath);
                            }

                            TempAnimation.animationEntries.Add(TempAnimationEntry);
                        }

                        TempPrefab.objectAnimation = TempAnimation;
                    }
                    stream.Position = tempPos;
                    TempHeader.ModelObjects.Add(TempPrefab);
                }
                modelData.Add(TempHeader);
            }

            //Particle Model Pointers
            stream.Position = ParticleModelPointerOffset;
            ParticleModelPointers = new List<int>();
            for (int i = 0; i < NumParticleModel; i++)
            {
                ParticleModelPointers.Add(StreamUtil.ReadUInt32(stream));
            }

            //Particle Models
            particleModels = new List<ParticleModel>();
            for (int i = 0; i < NumParticleModel; i++)
            {
                stream.Position = ParticleModelsOffset + ParticleModelPointers[i];
                ParticleModel TempParticleModel = new ParticleModel();
                TempParticleModel.ByteSize = StreamUtil.ReadUInt32(stream);
                TempParticleModel.ParticleHeaderCount = StreamUtil.ReadUInt32(stream);
                TempParticleModel.ParticleHeadersOffset = StreamUtil.ReadUInt32(stream);

                TempParticleModel.U1 = StreamUtil.ReadUInt32(stream);
                TempParticleModel.U2 = StreamUtil.ReadUInt32(stream);
                TempParticleModel.U3 = StreamUtil.ReadUInt32(stream);
                TempParticleModel.U4 = StreamUtil.ReadUInt32(stream);
                TempParticleModel.U5 = StreamUtil.ReadUInt32(stream);

                TempParticleModel.ParticleObjectHeaders = new List<ParticleObjectHeader>();
                stream.Position = ParticleModelsOffset + ParticleModelPointers[i] + TempParticleModel.ParticleHeadersOffset;
                for (int a = 0; a < TempParticleModel.ParticleHeaderCount; a++)
                {
                    ParticleObjectHeader NewHeader = new ParticleObjectHeader();

                    NewHeader.U1 = StreamUtil.ReadUInt32(stream);
                    NewHeader.ObjectOffset = StreamUtil.ReadUInt32(stream);
                    NewHeader.U3 = StreamUtil.ReadUInt32(stream);
                    NewHeader.U4 = StreamUtil.ReadUInt32(stream);

                    NewHeader.ParticleObject = new ParticleObject();
                    int TempPos = (int)stream.Position;
                    stream.Position = ParticleModelsOffset + ParticleModelPointers[i] + TempParticleModel.ParticleHeadersOffset + NewHeader.ObjectOffset;

                    NewHeader.ParticleObject.ByteSize = StreamUtil.ReadUInt32(stream);
                    NewHeader.ParticleObject.LowestXYZ = StreamUtil.ReadVector3(stream);
                    NewHeader.ParticleObject.HighestXYZ = StreamUtil.ReadVector3(stream);
                    NewHeader.ParticleObject.U1 = StreamUtil.ReadUInt32(stream);

                    NewHeader.ParticleObject.AnimationCount = StreamUtil.ReadUInt32(stream);
                    NewHeader.ParticleObject.AnimationOffset = StreamUtil.ReadUInt32(stream);
                    NewHeader.ParticleObject.animationFrames = new List<AnimationFrames>();
                    stream.Position = ParticleModelsOffset + ParticleModelPointers[i] + TempParticleModel.ParticleHeadersOffset + NewHeader.ObjectOffset + NewHeader.ParticleObject.AnimationOffset;
                    for (int b = 0; b < NewHeader.ParticleObject.AnimationCount; b++)
                    {
                        var NewAnimationFrame = new AnimationFrames();
                        NewAnimationFrame.Position = StreamUtil.ReadVector3(stream);
                        NewAnimationFrame.Rotation = StreamUtil.ReadVector3(stream);
                        NewAnimationFrame.Radius = StreamUtil.ReadFloat(stream);

                        NewHeader.ParticleObject.animationFrames.Add(NewAnimationFrame);
                    }

                    stream.Position = TempPos;
                    TempParticleModel.ParticleObjectHeaders.Add(NewHeader);
                }


                particleModels.Add(TempParticleModel);
            }

            //Camera Pointers
            stream.Position = CameraPointerOffset;
            CameraPointers = new List<int>();
            for (int i = 0; i < NumCameras; i++)
            {
                CameraPointers.Add(StreamUtil.ReadUInt32(stream));
            }

            //Camera Data
            Cameras = new List<CameraInstance>();
            for (int i = 0; i < NumCameras; i++)
            {
                stream.Position = CamerasOffset + CameraPointers[i];
                CameraInstance TempCamera = new CameraInstance();

                TempCamera.ByteSize = StreamUtil.ReadUInt32(stream);
                TempCamera.Translation = StreamUtil.ReadVector3(stream);
                TempCamera.Rotation = StreamUtil.ReadVector3(stream);
                TempCamera.Type = StreamUtil.ReadUInt32(stream);
                TempCamera.FocalLength = StreamUtil.ReadFloat(stream);
                TempCamera.AspectRatio = StreamUtil.ReadFloat(stream);
                TempCamera.Aperture = StreamUtil.ReadVector2(stream);
                TempCamera.ClipPlane = StreamUtil.ReadVector2(stream);
                TempCamera.IntrestPoint = StreamUtil.ReadVector3(stream);
                TempCamera.UpVector = StreamUtil.ReadVector3(stream);
                TempCamera.AnimTime = StreamUtil.ReadFloat(stream);
                TempCamera.AnimationOffset = StreamUtil.ReadUInt32(stream);

                TempCamera.AnimationInitial = new CameraAnimationInitial();

                stream.Position = CamerasOffset + CameraPointers[i] + TempCamera.AnimationOffset; // Dont Really need to do this but i will

                TempCamera.AnimationInitial.InitialPosition = StreamUtil.ReadVector3(stream);
                TempCamera.AnimationInitial.InitalRotation = StreamUtil.ReadVector3(stream);

                TempCamera.AnimationInitial.U0 = StreamUtil.ReadFloat(stream, true);

                TempCamera.AnimationInitial.AnimationHeaderCount = StreamUtil.ReadUInt32(stream);
                TempCamera.AnimationInitial.AnimationHeaderOffset = StreamUtil.ReadUInt32(stream);

                stream.Position = CamerasOffset + CameraPointers[i] + TempCamera.AnimationOffset + TempCamera.AnimationInitial.AnimationHeaderOffset; // Dont Really need to do this but i will

                TempCamera.AnimationInitial.AnimationHeaderPointers = new List<int>();

                for (int a = 0; a < TempCamera.AnimationInitial.AnimationHeaderCount; a++)
                {
                    TempCamera.AnimationInitial.AnimationHeaderPointers.Add(StreamUtil.ReadUInt32(stream));
                }

                TempCamera.AnimationInitial.AnimationHeaders = new List<CameraAnimationHeader>();

                //Really dont need to do this but im gonna
                for (int a = 0; a < TempCamera.AnimationInitial.AnimationHeaderPointers.Count; a++)
                {
                    stream.Position = CamerasOffset + CameraPointers[i] + TempCamera.AnimationOffset + TempCamera.AnimationInitial.AnimationHeaderPointers[a];
                    var TempAnimationHeader = new CameraAnimationHeader();

                    TempAnimationHeader.Count = StreamUtil.ReadUInt32(stream);
                    TempAnimationHeader.Action = StreamUtil.ReadUInt32(stream);
                    TempAnimationHeader.AnimationDatas = new List<CameraAnimationData>();

                    for (int b = 0; b < TempAnimationHeader.Count; b++)
                    {
                        var NewAnimData = new CameraAnimationData();

                        NewAnimData.Translation = StreamUtil.ReadVector3(stream);
                        NewAnimData.Rotation = StreamUtil.ReadVector3(stream);

                        TempAnimationHeader.AnimationDatas.Add(NewAnimData);
                    }

                    TempCamera.AnimationInitial.AnimationHeaders.Add(TempAnimationHeader);
                }


                Cameras.Add(TempCamera);
            }

            if (HashOffset != 0)
            {
                stream.Position = HashOffset;
                hashData = new HashData();
                hashData.TotalLength = StreamUtil.ReadUInt32(stream);
                hashData.CountU1 = StreamUtil.ReadUInt32(stream);
                hashData.OffsetU1 = StreamUtil.ReadUInt32(stream);
                hashData.CountInstances = StreamUtil.ReadUInt32(stream);
                hashData.OffsetInstances = StreamUtil.ReadUInt32(stream);
                hashData.CountU2 = StreamUtil.ReadUInt32(stream);
                hashData.OffsetU2 = StreamUtil.ReadUInt32(stream);
                hashData.CountLights = StreamUtil.ReadUInt32(stream);
                hashData.OffsetLights = StreamUtil.ReadUInt32(stream);
                hashData.CountU4 = StreamUtil.ReadUInt32(stream);
                hashData.OffsetU4 = StreamUtil.ReadUInt32(stream);
                hashData.CountCamera = StreamUtil.ReadUInt32(stream);
                hashData.OffsetCamera = StreamUtil.ReadUInt32(stream);

                hashData.InstanceHash = new List<HashDataUnknown>();
                hashData.LightsHash = new List<HashDataUnknown>();
                hashData.CameraHash = new List<HashDataUnknown>();

                stream.Position = hashData.OffsetInstances + HashOffset;
                for (int i = 0; i < hashData.CountInstances; i++)
                {
                    HashDataUnknown NewHash = new HashDataUnknown();
                    NewHash.Hash = StreamUtil.ReadUInt32(stream);
                    NewHash.ObjectUID = StreamUtil.ReadUInt32(stream);
                    hashData.InstanceHash.Add(NewHash);
                }

                stream.Position = hashData.OffsetLights + HashOffset;
                for (int i = 0; i < hashData.CountLights; i++)
                {
                    HashDataUnknown NewHash = new HashDataUnknown();
                    NewHash.Hash = StreamUtil.ReadUInt32(stream);
                    NewHash.ObjectUID = StreamUtil.ReadUInt32(stream);
                    hashData.LightsHash.Add(NewHash);
                }

                stream.Position = hashData.OffsetCamera + HashOffset;
                for (int i = 0; i < hashData.CountCamera; i++)
                {
                    HashDataUnknown NewHash = new HashDataUnknown();
                    NewHash.Hash = StreamUtil.ReadUInt32(stream);
                    NewHash.ObjectUID = StreamUtil.ReadUInt32(stream);
                    hashData.CameraHash.Add(NewHash);
                }
            }

            normals = new List<Vector3>();
            for (int i = 0; i < NumNormals; i++)
            {
                normals.Add(StreamUtil.ReadVector3(stream));
            }
        }

        public MeshChunk ReadMeshPS2(Stream stream, Vector3 Scale)
        {
            var ModelData = new MeshChunk();

            if (stream.Position >= stream.Length)
            {
                return new MeshChunk();
            }

            stream.Position += 48;

            ModelData.StripCount = StreamUtil.ReadUInt32(stream);
            stream.Position += 4;
            ModelData.VertexCount = StreamUtil.ReadUInt32(stream);
            stream.Position += 4;

            stream.Position += 16;

            //Load Strip Count
            List<int> TempStrips = new List<int>();
            for (int a = 0; a < ModelData.StripCount; a++)
            {
                TempStrips.Add(StreamUtil.ReadInt16(stream) / 3);

            }
            StreamUtil.AlignBy16(stream);

            stream.Position += 16;
            ModelData.Tristrip = TempStrips;

            List<Vector2> UVs = new List<Vector2>();
            //Read UV Texture Points
            stream.Position += 48;
            for (int a = 0; a < ModelData.VertexCount; a++)
            {
                Vector2 uv = new Vector2();
                uv.X = StreamUtil.ReadInt16(stream) / 4096f;
                uv.Y = StreamUtil.ReadInt16(stream) / 4096f;
                UVs.Add(uv);
            }
            StreamUtil.AlignBy16(stream);
            stream.Position += 16;

            //Everything Above is Correct

            ModelData.TextureCords = UVs;

            List<Vector3> Normals = new List<Vector3>();
            //Read Normals
            stream.Position += 32;
            for (int a = 0; a < ModelData.VertexCount; a++)
            {
                Vector3 normal = new Vector3();
                normal.X = StreamUtil.ReadInt16(stream) / 32768f;
                normal.Y = StreamUtil.ReadInt16(stream) / 32768f;
                normal.Z = StreamUtil.ReadInt16(stream) / 32768f;
                Normals.Add(normal);
            }
            StreamUtil.AlignBy16(stream);
            ModelData.normals = Normals;

            List<Vector3> vertices = new List<Vector3>();
            stream.Position += 16;
            //Load Vertex
            for (int a = 0; a < ModelData.VertexCount; a++)
            {
                Vector3 vertex = new Vector3();
                vertex.X = ((float)StreamUtil.ReadInt16(stream) / 32768f) * Scale.X;
                vertex.Y = ((float)StreamUtil.ReadInt16(stream) / 32768f) * Scale.Y;
                vertex.Z = ((float)StreamUtil.ReadInt16(stream) / 32768f) * Scale.Z;
                vertices.Add(vertex);
            }
            StreamUtil.AlignBy16(stream);
            ModelData.vertices = vertices;
            stream.Position += 16;

            return ModelData;
        }

        public void Save(string path, ConsoleVersion version)
        {
            consoleVersion = version;
            if (consoleVersion == ConsoleVersion.PS2)
            {
                SavePS2(path+".pbd");
            }
            if (consoleVersion == ConsoleVersion.Xbox)
            {
                SaveXbox(path + ".xbd");
            }
        }

        public void SavePS2(string path)
        {
            MemoryStream stream = new MemoryStream();
            //Skip writing header info
            stream.Position += 4 * 34;

            StreamUtil.AlignBy16(stream);

            //Patches
            PatchOffset = (int)stream.Position;
            for (int i = 0; i < Patches.Count; i++)
            {
                var TempPatch = Patches[i];
                StreamUtil.WriteVector4(stream, TempPatch.LightMapPoint);

                StreamUtil.WriteVector4(stream, TempPatch.UVPoint1);
                StreamUtil.WriteVector4(stream, TempPatch.UVPoint2);
                StreamUtil.WriteVector4(stream, TempPatch.UVPoint3);
                StreamUtil.WriteVector4(stream, TempPatch.UVPoint4);

                StreamUtil.WriteVector4(stream, TempPatch.R4C4);
                StreamUtil.WriteVector4(stream, TempPatch.R4C3);
                StreamUtil.WriteVector4(stream, TempPatch.R4C2);
                StreamUtil.WriteVector4(stream, TempPatch.R4C1);
                StreamUtil.WriteVector4(stream, TempPatch.R3C4);
                StreamUtil.WriteVector4(stream, TempPatch.R3C3);
                StreamUtil.WriteVector4(stream, TempPatch.R3C2);
                StreamUtil.WriteVector4(stream, TempPatch.R3C1);
                StreamUtil.WriteVector4(stream, TempPatch.R2C4);
                StreamUtil.WriteVector4(stream, TempPatch.R2C3);
                StreamUtil.WriteVector4(stream, TempPatch.R2C2);
                StreamUtil.WriteVector4(stream, TempPatch.R2C1);
                StreamUtil.WriteVector4(stream, TempPatch.R1C4);
                StreamUtil.WriteVector4(stream, TempPatch.R1C3);
                StreamUtil.WriteVector4(stream, TempPatch.R1C2);
                StreamUtil.WriteVector4(stream, TempPatch.R1C1);

                StreamUtil.WriteVector3(stream, TempPatch.LowestXYZ);
                StreamUtil.WriteVector3(stream, TempPatch.HighestXYZ);

                StreamUtil.WriteVector4(stream, TempPatch.Point1);
                StreamUtil.WriteVector4(stream, TempPatch.Point2);
                StreamUtil.WriteVector4(stream, TempPatch.Point3);
                StreamUtil.WriteVector4(stream, TempPatch.Point4);

                StreamUtil.WriteInt32(stream, TempPatch.SurfaceType);
                StreamUtil.WriteInt16(stream, TempPatch.ResourceKindTags);
                StreamUtil.WriteInt16(stream, TempPatch.PatchVisablity);
                StreamUtil.WriteInt16(stream, TempPatch.TextureAssigment);
                StreamUtil.WriteInt16(stream, TempPatch.LightmapID);
                StreamUtil.WriteInt16(stream, TempPatch.UnusedResourceId2);
                StreamUtil.WriteInt16(stream, TempPatch.UnusedResourceId3);
                StreamUtil.WriteInt32(stream, TempPatch.UnusedTailWord1);
                StreamUtil.WriteInt32(stream, TempPatch.UnusedTailWord2);
            }

            //Instances
            InstanceOffset = (int)stream.Position;
            for (int i = 0; i < Instances.Count; i++)
            {
                var TempInstance = Instances[i];
                StreamUtil.WriteMatrix4x4(stream, TempInstance.matrix4X4);

                Matrix4x4 Lmatrix4X4 = new Matrix4x4();

                Lmatrix4X4.M11 = TempInstance.LightVector1[0];
                Lmatrix4X4.M21 = TempInstance.LightVector1[1];
                Lmatrix4X4.M31 = TempInstance.LightVector1[2];
                Lmatrix4X4.M41 = TempInstance.LightVector1[3];

                Lmatrix4X4.M12 = TempInstance.LightVector2[0];
                Lmatrix4X4.M22 = TempInstance.LightVector2[1];
                Lmatrix4X4.M32 = TempInstance.LightVector2[2];
                Lmatrix4X4.M42 = TempInstance.LightVector2[3];

                Lmatrix4X4.M13 = TempInstance.LightVector3[0];
                Lmatrix4X4.M23 = TempInstance.LightVector3[1];
                Lmatrix4X4.M33 = TempInstance.LightVector3[2];
                Lmatrix4X4.M43 = TempInstance.LightVector3[3];

                Lmatrix4X4.M14 = TempInstance.AmbentLightVector[0];
                Lmatrix4X4.M24 = TempInstance.AmbentLightVector[1];
                Lmatrix4X4.M34 = TempInstance.AmbentLightVector[2];
                Lmatrix4X4.M44 = TempInstance.AmbentLightVector[3];


                StreamUtil.WriteMatrix4x4(stream, Lmatrix4X4);
                StreamUtil.WriteVector4(stream, TempInstance.LightColour1);
                StreamUtil.WriteVector4(stream, TempInstance.LightColour2);
                StreamUtil.WriteVector4(stream, TempInstance.LightColour3);
                StreamUtil.WriteVector4(stream, TempInstance.AmbentLightColour);

                StreamUtil.WriteInt32(stream, TempInstance.ModelID);
                StreamUtil.WriteInt32(stream, TempInstance.PrevInstance);
                StreamUtil.WriteInt32(stream, TempInstance.NextInstance);

                StreamUtil.WriteVector3(stream, TempInstance.LowestXYZ);
                StreamUtil.WriteVector3(stream, TempInstance.HighestXYZ);

                StreamUtil.WriteInt32(stream, TempInstance.UnknownInt26);
                StreamUtil.WriteInt32(stream, TempInstance.UnknownInt27);
                StreamUtil.WriteInt32(stream, TempInstance.UnknownInt28);
                StreamUtil.WriteInt32(stream, TempInstance.ModelID2); //SSF Index?
                StreamUtil.WriteInt32(stream, TempInstance.UnknownInt30);
                StreamUtil.WriteInt32(stream, TempInstance.UnknownInt31);
                StreamUtil.WriteInt32(stream, TempInstance.UnknownInt32);
            }

            //Particle Instances
            ParticleInstancesOffset = (int)stream.Position;
            for (int i = 0; i < particleInstances.Count; i++)
            {
                var TempParticle = particleInstances[i];
                StreamUtil.WriteMatrix4x4(stream, TempParticle.matrix4X4);
                StreamUtil.WriteInt32(stream, TempParticle.ParticleModelIndex);
                StreamUtil.WriteVector3(stream, TempParticle.LowestXYZ);
                StreamUtil.WriteVector3(stream, TempParticle.HighestXYZ);
                StreamUtil.WriteInt32(stream, TempParticle.UnknownInt8);
                StreamUtil.WriteInt32(stream, TempParticle.UnknownInt9);
                StreamUtil.WriteInt32(stream, TempParticle.UnknownInt10);
                StreamUtil.WriteInt32(stream, TempParticle.UnknownInt11);
                StreamUtil.WriteInt32(stream, TempParticle.UnknownInt12);
            }

            MaterialOffset = (int)stream.Position;
            for (int i = 0; i < materials.Count; i++)
            {
                var TempMaterial = materials[i];
                StreamUtil.WriteInt16(stream, TempMaterial.TextureID);
                StreamUtil.WriteInt16(stream, TempMaterial.UnknownInt2);
                StreamUtil.WriteInt32(stream, TempMaterial.UnknownInt3);

                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat1);
                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat2);
                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat3);
                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat4);

                StreamUtil.WriteInt32(stream, TempMaterial.UnknownInt8);

                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat5);
                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat6);
                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat7);
                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat8);

                StreamUtil.WriteInt32(stream, TempMaterial.UnknownInt13);
                StreamUtil.WriteInt32(stream, TempMaterial.UnknownInt14);
                StreamUtil.WriteInt32(stream, TempMaterial.UnknownInt15);
                StreamUtil.WriteInt32(stream, TempMaterial.UnknownInt16);
                StreamUtil.WriteInt32(stream, TempMaterial.UnknownInt17);
                StreamUtil.WriteInt32(stream, TempMaterial.AppearanceFlags);

                StreamUtil.WriteInt16(stream, TempMaterial.TextureFlipbookID);
                StreamUtil.WriteInt16(stream, TempMaterial.UnknownInt20);
            }

            MaterialBlocksOffset = (int)stream.Position;
            for (int i = 0; i < materialBlocks.Count; i++)
            {
                var TempMaterialBlock = materialBlocks[i];
                StreamUtil.WriteInt32(stream, TempMaterialBlock.ints.Count);
                for (int a = 0; a < TempMaterialBlock.ints.Count; a++)
                {
                    StreamUtil.WriteInt32(stream, TempMaterialBlock.ints[a]);
                }
            }

            LightsOffset = (int)stream.Position;
            for (int i = 0; i < lights.Count; i++)
            {
                var TempLights = lights[i];
                StreamUtil.WriteInt32(stream, TempLights.Type);
                StreamUtil.WriteInt32(stream, TempLights.spriteRes);
                StreamUtil.WriteFloat32(stream, TempLights.Brightness);
                StreamUtil.WriteInt32(stream, TempLights.UnknownInt1);
                StreamUtil.WriteVector3(stream, TempLights.Colour);
                StreamUtil.WriteVector3(stream, TempLights.Direction);
                StreamUtil.WriteVector3(stream, TempLights.Position);
                StreamUtil.WriteVector3(stream, TempLights.LowestXYZ);
                StreamUtil.WriteVector3(stream, TempLights.HighestXYZ);
                StreamUtil.WriteFloat32(stream, TempLights.OuterConeCosine);
                StreamUtil.WriteInt32(stream, TempLights.UnknownInt2);
                StreamUtil.WriteFloat32(stream, TempLights.UnknownFloat3);
                StreamUtil.WriteInt32(stream, TempLights.UnknownInt3);
            }

            ////Spline
            SplineOffset = (int)stream.Position;
            for (int i = 0; i < splines.Count; i++)
            {
                var spline = splines[i];
                StreamUtil.WriteVector3(stream, spline.LowestXYZ);
                StreamUtil.WriteVector3(stream, spline.HighestXYZ);
                StreamUtil.WriteInt32(stream, spline.Unknown1);
                StreamUtil.WriteInt32(stream, spline.SplineSegmentCount);
                StreamUtil.WriteInt32(stream, spline.SplineSegmentPosition);
                StreamUtil.WriteInt32(stream, spline.Unknown2);
            }
            StreamUtil.AlignBy16(stream);

            //Spline Segments
            SplineSegmentOffset = (int)stream.Position;
            for (int i = 0; i < splinesSegments.Count; i++)
            {
                var SplineSegment = splinesSegments[i];
                StreamUtil.WriteVector4(stream, SplineSegment.Point4);
                StreamUtil.WriteVector4(stream, SplineSegment.Point3);
                StreamUtil.WriteVector4(stream, SplineSegment.Point2);
                StreamUtil.WriteVector4(stream, SplineSegment.ControlPoint);

                StreamUtil.WriteFloat32(stream, SplineSegment.Coefficient1);
                StreamUtil.WriteFloat32(stream, SplineSegment.Coefficient2);
                StreamUtil.WriteFloat32(stream, SplineSegment.Coefficient3);
                StreamUtil.WriteFloat32(stream, SplineSegment.Coefficient4);

                StreamUtil.WriteInt32(stream, SplineSegment.PreviousSegment);
                StreamUtil.WriteInt32(stream, SplineSegment.NextSegment);
                StreamUtil.WriteInt32(stream, SplineSegment.SplineParent);

                StreamUtil.WriteVector3(stream, SplineSegment.LowestXYZ);
                StreamUtil.WriteVector3(stream, SplineSegment.HighestXYZ);

                StreamUtil.WriteFloat32(stream, SplineSegment.SegmentDisatnce);
                StreamUtil.WriteFloat32(stream, SplineSegment.PreviousSegmentsDistance);
                StreamUtil.WriteInt32(stream, SplineSegment.Unknown32);
            }


            //Texture Flipbooks
            TextureFlipbookOffset = (int)stream.Position;
            for (int i = 0; i < textureFlipbooks.Count; i++)
            {
                StreamUtil.WriteInt32(stream, textureFlipbooks[i].ImagePositions.Count);
                for (int a = 0; a < textureFlipbooks[i].ImagePositions.Count; a++)
                {
                    StreamUtil.WriteInt32(stream, textureFlipbooks[i].ImagePositions[a]);
                }
            }

            //Set Space Aside for model pointers
            ModelPointerOffset = (int)stream.Position;
            ModelPointers = new List<int>();
            stream.Position += 4 * modelData.Count;
            StreamUtil.AlignBy16(stream);

            int Size;
            int TempPos;
            ModelsOffset = (int)stream.Position;
            for (int i = 0; i < modelData.Count; i++)
            {
                var TempPrefab = modelData[i];

                int StartPos = (int)stream.Position;
                ModelPointers.Add((int)stream.Position - ModelsOffset);
                stream.Position += 4;
                StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects.Count);
                StreamUtil.WriteInt32(stream, 56);
                StreamUtil.WriteInt32(stream, TempPrefab.MaterialBlockID);
                StreamUtil.WriteInt32(stream, TempPrefab.Unknown3);
                StreamUtil.WriteFloat32(stream, TempPrefab.AnimTime);
                StreamUtil.WriteVector3(stream, TempPrefab.Scale);
                StreamUtil.WriteInt32(stream, TempPrefab.TotalMeshCount);
                StreamUtil.WriteInt32(stream, TempPrefab.VertexCount);
                StreamUtil.WriteInt32(stream, TempPrefab.TriStripCount);
                StreamUtil.WriteInt32(stream, TempPrefab.Unknown4);
                StreamUtil.WriteInt32(stream, TempPrefab.NonTriCount);

                //Skip Over Objects and Come back to them
                int TempObjectPos = (int)stream.Position;
                stream.Position += 4 * 6 * TempPrefab.ModelObjects.Count;

                //Write Matrix4x4
                for (int a = 0; a < TempPrefab.ModelObjects.Count; a++)
                {
                    var TempObject = TempPrefab.ModelObjects[a];
                    TempObject.Matrix4x4Offset = -1;
                    if (TempObject.IncludeMatrix)
                    {
                        StreamUtil.AlignBy16(stream);
                        TempObject.Matrix4x4Offset = (int)stream.Position;
                        StreamUtil.WriteMatrix4x4(stream, TempObject.matrix4X4);
                    }
                    TempPrefab.ModelObjects[a] = TempObject;
                }
                //Write Object Data
                for (int a = 0; a < TempPrefab.ModelObjects.Count; a++)
                {
                    var TempObject = TempPrefab.ModelObjects[a];
                    TempObject.ObjectHighOffset = 0;
                    TempObject.ObjectMediumOffset = 0;
                    TempObject.ObjectLowOffset = 0;
                    if (!TempObject.objectData.Equals(null) && !TempObject.objectData.Equals(new ObjectData()))
                    {
                        TempObject.ObjectHighOffset = (int)stream.Position;
                        TempObject.ObjectMediumOffset = (int)stream.Position;
                        TempObject.ObjectLowOffset = (int)stream.Position;
                        int StartObjectPrefab = (int)stream.Position;
                        stream.Position += 4;
                        StreamUtil.WriteVector3(stream, TempObject.objectData.LowestXYZ);
                        StreamUtil.WriteVector3(stream, TempObject.objectData.HighestXYZ);

                        StreamUtil.WriteInt32(stream, TempObject.objectData.Flags);
                        StreamUtil.WriteInt32(stream, TempObject.objectData.MeshOffsets.Count);
                        StreamUtil.WriteInt32(stream, TempObject.objectData.FaceCount);

                        //Go back and Write Total Context Offset
                        StreamUtil.WriteInt32(stream, 44);

                        //Go back and Write Mesh Offset
                        int StartMeshOffsets = (int)stream.Position;
                        stream.Position += 4 * TempObject.objectData.MeshOffsets.Count;

                        List<int> MeshOffsets = new List<int>();

                        for (int b = 0; b < TempObject.objectData.MeshOffsets.Count; b++)
                        {
                            MeshOffsets.Add((int)stream.Position);
                            StreamUtil.WriteInt32(stream, 4 * 7);
                            StreamUtil.WriteInt32(stream, TempObject.objectData.MeshOffsets[b].MaterialBlockPos);
                            StreamUtil.WriteInt32(stream, TempObject.objectData.MeshOffsets[b].MeshDataLength);
                            StreamUtil.WriteInt32(stream, TempObject.objectData.MeshOffsets[b].StartPos);
                            StreamUtil.WriteInt32(stream, TempObject.objectData.MeshOffsets[b].Length1);
                            StreamUtil.WriteInt32(stream, TempObject.objectData.MeshOffsets[b].Length2);
                            StreamUtil.WriteInt32(stream, TempObject.objectData.MeshOffsets[b].Length3);
                        }

                        TempPos = (int)stream.Position;
                        stream.Position = StartMeshOffsets;
                        for (int b = 0; b < MeshOffsets.Count; b++)
                        {
                            StreamUtil.WriteInt32(stream, MeshOffsets[b] - (int)stream.Position);
                        }
                        stream.Position = TempPos;

                        TempPos = (int)stream.Position;
                        Size = (int)stream.Position - StartObjectPrefab;
                        stream.Position = StartObjectPrefab;
                        StreamUtil.WriteInt32(stream, Size);
                        stream.Position = TempPos;
                    }

                    TempPrefab.ModelObjects[a] = TempObject;
                }

                //Write AnimData
                for (int a = 0; a < TempPrefab.ModelObjects.Count; a++)
                {
                    var TempObject = TempPrefab.ModelObjects[a];
                    TempObject.AnimOffset = 0;
                    if (TempObject.IncludeAnimation)
                    {
                        TempObject.AnimOffset = (int)stream.Position;

                        var TempAnim = TempObject.objectAnimation;

                        StreamUtil.WriteVector3(stream, TempAnim.BasePosition);
                        StreamUtil.WriteVector3(stream, TempAnim.BaseRotation);

                        StreamUtil.WriteInt32(stream, TempAnim.AnimationAction);

                        StreamUtil.WriteInt32(stream, TempAnim.animationEntries.Count);
                        StreamUtil.WriteInt32(stream, (int)(stream.Position - TempObject.AnimOffset + 4));

                        //Leave Space For Offsets

                        List<int> Offsets = new List<int>();
                        int OffsetPos = (int)stream.Position;
                        stream.Position += 4 * TempAnim.animationEntries.Count;

                        for (int b = 0; b < TempAnim.animationEntries.Count; b++)
                        {
                            Offsets.Add((int)(stream.Position - TempObject.AnimOffset));
                            StreamUtil.WriteInt32(stream, TempAnim.animationEntries[b].animationMaths.Count);
                            StreamUtil.WriteInt32(stream, 8);

                            for (int c = 0; c < TempAnim.animationEntries[b].animationMaths.Count; c++)
                            {
                                StreamUtil.WriteFloat32(stream, TempAnim.animationEntries[b].animationMaths[c].Coefficient1);
                                StreamUtil.WriteFloat32(stream, TempAnim.animationEntries[b].animationMaths[c].Coefficient2);
                                StreamUtil.WriteFloat32(stream, TempAnim.animationEntries[b].animationMaths[c].Coefficient3);
                                StreamUtil.WriteFloat32(stream, TempAnim.animationEntries[b].animationMaths[c].Coefficient4);
                                StreamUtil.WriteFloat32(stream, TempAnim.animationEntries[b].animationMaths[c].StartTime);
                                StreamUtil.WriteFloat32(stream, TempAnim.animationEntries[b].animationMaths[c].EndTime);
                            }
                        }


                        //Write Offsets
                        int EndAnimPos = (int)stream.Position;
                        stream.Position = OffsetPos;
                        for (int b = 0; b < Offsets.Count; b++)
                        {
                            StreamUtil.WriteInt32(stream, Offsets[b]);
                        }
                        stream.Position = EndAnimPos;

                    }
                    TempPrefab.ModelObjects[a] = TempObject;
                }

                //Go back and write ObjectOffsets
                TempPos = (int)stream.Position;
                stream.Position = TempObjectPos;
                for (int a = 0; a < TempPrefab.ModelObjects.Count; a++)
                {
                    int StartPosObject = (int)stream.Position;
                    StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].ParentID);
                    if (TempPrefab.ModelObjects[a].ObjectHighOffset != 0)
                    {
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].ObjectHighOffset - StartPosObject);
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].ObjectMediumOffset - StartPosObject);
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].ObjectLowOffset - StartPosObject);
                    }
                    else
                    {
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].ObjectHighOffset);
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].ObjectMediumOffset);
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].ObjectLowOffset);
                    }
                    if (TempPrefab.ModelObjects[a].AnimOffset != 0)
                    {
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].AnimOffset - StartPosObject);
                    }
                    else
                    {
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].AnimOffset);
                    }
                    if (TempPrefab.ModelObjects[a].Matrix4x4Offset != -1)
                    {
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].Matrix4x4Offset - StartPosObject);
                    }
                    else
                    {
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].Matrix4x4Offset);
                    }
                }
                stream.Position = TempPos;


                StreamUtil.AlignBy16(stream);
                TempPos = (int)stream.Position;
                Size = (int)stream.Position - StartPos;
                stream.Position = StartPos;
                StreamUtil.WriteInt32(stream, Size);
                stream.Position = TempPos;

            }


            int TempPosition = (int)stream.Position;
            stream.Position = ModelPointerOffset;
            for (int i = 0; i < ModelPointers.Count; i++)
            {
                StreamUtil.WriteInt32(stream, ModelPointers[i]);
            }
            stream.Position = TempPosition;

            //Make Space For Particle Pointer
            ParticleModelPointerOffset = (int)stream.Position;
            stream.Position += 4 * particleModels.Count;
            ParticleModelPointers = new List<int>();
            StreamUtil.AlignBy16(stream);
            long EndingPos = 0;
            //Write Particle Data
            ParticleModelsOffset = (int)stream.Position;
            for (int i = 0; i < particleModels.Count; i++)
            {
                ParticleModelPointers.Add((int)stream.Position - ParticleModelsOffset);

                long StartBytePos = stream.Position;
                stream.Position += 4;
                StreamUtil.WriteInt32(stream, particleModels[i].ParticleObjectHeaders.Count);
                StreamUtil.WriteInt32(stream, 32); //Particle HeaderOFfset

                StreamUtil.WriteInt32(stream, particleModels[i].U1);
                StreamUtil.WriteInt32(stream, particleModels[i].U2);
                StreamUtil.WriteInt32(stream, particleModels[i].U3);
                StreamUtil.WriteInt32(stream, particleModels[i].U4);
                StreamUtil.WriteInt32(stream, particleModels[i].U5);
                long ParticleHeaderOffsetStart = stream.Position;
                stream.Position += 4 * 4 * particleModels[i].ParticleObjectHeaders.Count;


                //Write Objects + Animation
                for (int a = 0; a < particleModels[i].ParticleObjectHeaders.Count; a++)
                {
                    var Temp = particleModels[i];
                    var Temp2 = Temp.ParticleObjectHeaders[a];
                    Temp2.ObjectOffset = (int)(stream.Position - ParticleHeaderOffsetStart);
                    Temp.ParticleObjectHeaders[a] = Temp2;
                    particleModels[i] = Temp;

                    long ObjectByteStart = stream.Position;
                    stream.Position += 4;

                    StreamUtil.WriteVector3(stream, particleModels[i].ParticleObjectHeaders[a].ParticleObject.LowestXYZ);
                    StreamUtil.WriteVector3(stream, particleModels[i].ParticleObjectHeaders[a].ParticleObject.HighestXYZ);
                    StreamUtil.WriteInt32(stream, particleModels[i].ParticleObjectHeaders[a].ParticleObject.U1);
                    StreamUtil.WriteInt32(stream, particleModels[i].ParticleObjectHeaders[a].ParticleObject.animationFrames.Count);
                    StreamUtil.WriteInt32(stream, 40); //Animation Frame Offset

                    for (int b = 0; b < particleModels[i].ParticleObjectHeaders[a].ParticleObject.animationFrames.Count; b++)
                    {
                        StreamUtil.WriteVector3(stream, particleModels[i].ParticleObjectHeaders[a].ParticleObject.animationFrames[b].Position);
                        StreamUtil.WriteVector3(stream, particleModels[i].ParticleObjectHeaders[a].ParticleObject.animationFrames[b].Rotation);
                        StreamUtil.WriteFloat32(stream, particleModels[i].ParticleObjectHeaders[a].ParticleObject.animationFrames[b].Radius);
                    }
                    EndingPos = stream.Position;

                    stream.Position = ObjectByteStart;
                    StreamUtil.WriteInt32(stream, (int)(EndingPos - ObjectByteStart));
                    stream.Position = EndingPos;
                }
                StreamUtil.AlignBy16(stream);
                EndingPos = stream.Position;

                stream.Position = StartBytePos;
                StreamUtil.WriteInt32(stream, (int)(EndingPos - StartBytePos));
                stream.Position = EndingPos;

                //Write ObjectHeaders
                stream.Position = ParticleHeaderOffsetStart;
                for (int a = 0; a < particleModels[i].ParticleObjectHeaders.Count; a++)
                {
                    StreamUtil.WriteInt32(stream, particleModels[i].ParticleObjectHeaders[a].U1);
                    StreamUtil.WriteInt32(stream, particleModels[i].ParticleObjectHeaders[a].ObjectOffset);
                    StreamUtil.WriteInt32(stream, particleModels[i].ParticleObjectHeaders[a].U3);
                    StreamUtil.WriteInt32(stream, particleModels[i].ParticleObjectHeaders[a].U4);
                }
                stream.Position = EndingPos;
            }

            //Write ParticlePointer
            TempPosition = (int)stream.Position;
            stream.Position = ParticleModelPointerOffset;
            for (int i = 0; i < ParticleModelPointers.Count; i++)
            {
                StreamUtil.WriteInt32(stream, ParticleModelPointers[i]);
            }
            stream.Position = TempPosition;

            //Make space for Camera Pointer
            if (Cameras.Count != 0)
            {
                CameraPointerOffset = (int)stream.Position;
                stream.Position += 4 * Cameras.Count;
                //StreamUtil.AlignBy16(stream);
                CameraPointers = new List<int>();

                //Write Camera
                CamerasOffset = (int)stream.Position;
                for (int i = 0; i < Cameras.Count; i++)
                {
                    var CameraTemp = Cameras[i];
                    CameraPointers.Add((int)stream.Position - CamerasOffset);

                    long StartBytePos = stream.Position;
                    stream.Position += 4;

                    StreamUtil.WriteVector3(stream, CameraTemp.Translation);
                    StreamUtil.WriteVector3(stream, CameraTemp.Rotation);
                    StreamUtil.WriteInt32(stream, CameraTemp.Type);
                    StreamUtil.WriteFloat32(stream, CameraTemp.FocalLength);
                    StreamUtil.WriteFloat32(stream, CameraTemp.AspectRatio);
                    StreamUtil.WriteVector2(stream, CameraTemp.Aperture);
                    StreamUtil.WriteVector2(stream, CameraTemp.ClipPlane);
                    StreamUtil.WriteVector3(stream, CameraTemp.IntrestPoint);
                    StreamUtil.WriteVector3(stream, CameraTemp.UpVector);
                    StreamUtil.WriteFloat32(stream, CameraTemp.AnimTime);
                    StreamUtil.WriteInt32(stream, 88);


                    StreamUtil.WriteVector3(stream, CameraTemp.AnimationInitial.InitialPosition);
                    StreamUtil.WriteVector3(stream, CameraTemp.AnimationInitial.InitalRotation);
                    StreamUtil.WriteFloat32(stream, CameraTemp.AnimationInitial.U0, true);

                    long PointerBytePos = stream.Position;

                    stream.Position += 4 * (2 + CameraTemp.AnimationInitial.AnimationHeaders.Count);
                    CameraTemp.AnimationInitial.AnimationHeaderPointers = new List<int>();

                    for (int a = 0; a < CameraTemp.AnimationInitial.AnimationHeaders.Count; a++)
                    {
                        CameraTemp.AnimationInitial.AnimationHeaderPointers.Add((int)(stream.Position - StartBytePos - 88));
                        StreamUtil.WriteInt32(stream, CameraTemp.AnimationInitial.AnimationHeaders[a].AnimationDatas.Count);
                        StreamUtil.WriteInt32(stream, CameraTemp.AnimationInitial.AnimationHeaders[a].Action);

                        for (int b = 0; b < CameraTemp.AnimationInitial.AnimationHeaders[a].AnimationDatas.Count; b++)
                        {
                            StreamUtil.WriteVector3(stream, CameraTemp.AnimationInitial.AnimationHeaders[a].AnimationDatas[b].Translation);
                            StreamUtil.WriteVector3(stream, CameraTemp.AnimationInitial.AnimationHeaders[a].AnimationDatas[b].Rotation);
                        }

                    }

                    long EndPos = stream.Position;


                    stream.Position = PointerBytePos;
                    StreamUtil.WriteInt32(stream, CameraTemp.AnimationInitial.AnimationHeaderPointers.Count);
                    StreamUtil.WriteInt32(stream, 36);

                    for (int a = 0; a < CameraTemp.AnimationInitial.AnimationHeaderPointers.Count; a++)
                    {
                        StreamUtil.WriteInt32(stream, CameraTemp.AnimationInitial.AnimationHeaderPointers[a]);
                    }

                    stream.Position = StartBytePos;

                    StreamUtil.WriteInt32(stream, (int)(EndPos - StartBytePos));

                    stream.Position = EndPos;
                }

                //Write Camera Pointer
                TempPosition = (int)stream.Position;
                stream.Position = CameraPointerOffset;
                for (int i = 0; i < CameraPointers.Count; i++)
                {
                    StreamUtil.WriteInt32(stream, CameraPointers[i]);
                }
                stream.Position = TempPosition;
            }
            else
            {
                CameraPointerOffset = 0;
                CamerasOffset = 0;
            }


            //Write Hash Data
            if (hashData.CameraHash != null && hashData.InstanceHash != null && hashData.LightsHash != null)
            {
                HashOffset = (int)stream.Position;
                stream.Position += 4 + 6 * 2 * 4;

                hashData.OffsetU1 = (int)stream.Position - HashOffset;
                hashData.OffsetInstances = (int)stream.Position - HashOffset;
                for (int i = 0; i < hashData.InstanceHash.Count; i++)
                {
                    StreamUtil.WriteInt32(stream, hashData.InstanceHash[i].Hash);
                    StreamUtil.WriteInt32(stream, hashData.InstanceHash[i].ObjectUID);
                }
                hashData.OffsetU2 = (int)stream.Position - HashOffset;
                hashData.OffsetLights = (int)stream.Position - HashOffset;
                for (int i = 0; i < hashData.LightsHash.Count; i++)
                {
                    StreamUtil.WriteInt32(stream, hashData.LightsHash[i].Hash);
                    StreamUtil.WriteInt32(stream, hashData.LightsHash[i].ObjectUID);
                }
                hashData.OffsetU4 = (int)stream.Position - HashOffset;
                hashData.OffsetCamera = (int)stream.Position - HashOffset;
                for (int i = 0; i < hashData.CameraHash.Count; i++)
                {
                    StreamUtil.WriteInt32(stream, hashData.CameraHash[i].Hash);
                    StreamUtil.WriteInt32(stream, hashData.CameraHash[i].ObjectUID);
                }
                long TempPos1 = stream.Position;
                stream.Position = HashOffset;
                int TempData = (int)(TempPos1 - stream.Position);
                StreamUtil.WriteInt32(stream, TempData);
                StreamUtil.WriteInt32(stream, hashData.CountU1);
                StreamUtil.WriteInt32(stream, hashData.OffsetU1);
                StreamUtil.WriteInt32(stream, hashData.InstanceHash.Count);
                StreamUtil.WriteInt32(stream, hashData.OffsetInstances);
                StreamUtil.WriteInt32(stream, hashData.CountU2);
                StreamUtil.WriteInt32(stream, hashData.OffsetU2);
                StreamUtil.WriteInt32(stream, hashData.LightsHash.Count);
                StreamUtil.WriteInt32(stream, hashData.OffsetLights);
                StreamUtil.WriteInt32(stream, hashData.CountU4);
                StreamUtil.WriteInt32(stream, hashData.OffsetU4);
                StreamUtil.WriteInt32(stream, hashData.CameraHash.Count);
                StreamUtil.WriteInt32(stream, hashData.OffsetCamera);

                stream.Position = TempPos1;
            }
            StreamUtil.AlignBy16(stream);

            //Write MeshData
            MeshDataOffset = (int)stream.Position;
            StreamUtil.WriteBytes(stream, MeshData);


            //Go back and write Positions and shit
            stream.Position = 0;
            StreamUtil.WriteBytes(stream, new byte[4] { 0x00, 0x15, 0x1B, 0x01 });
            StreamUtil.WriteInt32(stream, 0);
            StreamUtil.WriteInt32(stream, Patches.Count);
            StreamUtil.WriteInt32(stream, Instances.Count);
            StreamUtil.WriteInt32(stream, particleInstances.Count);
            StreamUtil.WriteInt32(stream, materials.Count);
            StreamUtil.WriteInt32(stream, materialBlocks.Count);
            StreamUtil.WriteInt32(stream, lights.Count);
            StreamUtil.WriteInt32(stream, splines.Count);
            StreamUtil.WriteInt32(stream, splinesSegments.Count);
            StreamUtil.WriteInt32(stream, textureFlipbooks.Count);
            StreamUtil.WriteInt32(stream, modelData.Count);
            StreamUtil.WriteInt32(stream, particleModels.Count);
            StreamUtil.WriteInt32(stream, NumTextures);
            StreamUtil.WriteInt32(stream, Cameras.Count);
            StreamUtil.WriteInt32(stream, 0); //Lightmap size 

            StreamUtil.WriteInt32(stream, 0);
            StreamUtil.WriteInt32(stream, PatchOffset);
            StreamUtil.WriteInt32(stream, InstanceOffset);
            StreamUtil.WriteInt32(stream, ParticleInstancesOffset);
            StreamUtil.WriteInt32(stream, MaterialOffset);
            StreamUtil.WriteInt32(stream, MaterialBlocksOffset);
            StreamUtil.WriteInt32(stream, LightsOffset);
            StreamUtil.WriteInt32(stream, SplineOffset);
            StreamUtil.WriteInt32(stream, SplineSegmentOffset);
            StreamUtil.WriteInt32(stream, TextureFlipbookOffset);
            StreamUtil.WriteInt32(stream, ModelPointerOffset);
            StreamUtil.WriteInt32(stream, ModelsOffset);
            StreamUtil.WriteInt32(stream, ParticleModelPointerOffset);
            StreamUtil.WriteInt32(stream, ParticleModelsOffset);
            StreamUtil.WriteInt32(stream, CameraPointerOffset);
            StreamUtil.WriteInt32(stream, CamerasOffset);
            StreamUtil.WriteInt32(stream, HashOffset);
            StreamUtil.WriteInt32(stream, MeshDataOffset);


            if (File.Exists(path))
            {
                File.Delete(path);
            }
            var file = File.Create(path);
            stream.Position = 0;
            stream.CopyTo(file);
            stream.Dispose();
            file.Close();
        }

        public void SaveXbox(string path)
        {
            MemoryStream stream = new MemoryStream();
            //Skip writing header info
            stream.Position += 160;

            //Patches
            PatchOffset = (int)stream.Position;
            for (int i = 0; i < Patches.Count; i++)
            {
                var TempPatch = Patches[i];
                StreamUtil.WriteVector4(stream, TempPatch.LightMapPoint);

                StreamUtil.WriteVector4(stream, TempPatch.UVPoint1);
                StreamUtil.WriteVector4(stream, TempPatch.UVPoint2);
                StreamUtil.WriteVector4(stream, TempPatch.UVPoint3);
                StreamUtil.WriteVector4(stream, TempPatch.UVPoint4);

                StreamUtil.WriteVector4(stream, TempPatch.R4C4);
                StreamUtil.WriteVector4(stream, TempPatch.R4C3);
                StreamUtil.WriteVector4(stream, TempPatch.R4C2);
                StreamUtil.WriteVector4(stream, TempPatch.R4C1);
                StreamUtil.WriteVector4(stream, TempPatch.R3C4);
                StreamUtil.WriteVector4(stream, TempPatch.R3C3);
                StreamUtil.WriteVector4(stream, TempPatch.R3C2);
                StreamUtil.WriteVector4(stream, TempPatch.R3C1);
                StreamUtil.WriteVector4(stream, TempPatch.R2C4);
                StreamUtil.WriteVector4(stream, TempPatch.R2C3);
                StreamUtil.WriteVector4(stream, TempPatch.R2C2);
                StreamUtil.WriteVector4(stream, TempPatch.R2C1);
                StreamUtil.WriteVector4(stream, TempPatch.R1C4);
                StreamUtil.WriteVector4(stream, TempPatch.R1C3);
                StreamUtil.WriteVector4(stream, TempPatch.R1C2);
                StreamUtil.WriteVector4(stream, TempPatch.R1C1);

                StreamUtil.WriteVector3(stream, TempPatch.LowestXYZ);
                StreamUtil.WriteVector3(stream, TempPatch.HighestXYZ);

                StreamUtil.WriteInt32(stream, TempPatch.SurfaceType);
                StreamUtil.WriteInt32(stream, (int)TempPatch.U1);
                StreamUtil.WriteInt32(stream, (int)TempPatch.U2);
                StreamUtil.WriteInt32(stream, (int)TempPatch.U3);
                StreamUtil.WriteInt32(stream, (int)TempPatch.U4);
                StreamUtil.WriteInt32(stream, (int)TempPatch.LTGGroup);


                StreamUtil.WriteVector4(stream, TempPatch.Point1);
                StreamUtil.WriteVector4(stream, TempPatch.Point2);
                StreamUtil.WriteVector4(stream, TempPatch.Point3);
                StreamUtil.WriteVector4(stream, TempPatch.Point4);

                StreamUtil.WriteInt16(stream, TempPatch.TextureAssigment);
                StreamUtil.WriteInt16(stream, TempPatch.BumpAssigment);
                StreamUtil.WriteInt16(stream, TempPatch.LightmapID);
                StreamUtil.WriteInt16(stream, TempPatch.UnusedResourceId2);

                for (int j = 0; j < TempPatch.NormalIndex.Length; j++)
                {
                    StreamUtil.WriteInt16(stream, TempPatch.NormalIndex[j]);
                }

                for (int j = 0; j < TempPatch.TangentIndex.Length; j++)
                {
                    StreamUtil.WriteInt16(stream, TempPatch.TangentIndex[j]);
                }

                StreamUtil.WriteInt16(stream, (int)TempPatch.U11);

                StreamUtil.WriteInt16(stream, TempPatch.PatchVisablity);

                StreamUtil.WriteInt32(stream, (int)TempPatch.U13);
            }

            PatchOffsetPoints = (int)stream.Position;
            for (int i = 0; i < patchPointDatas.Count; i++)
            {
                StreamUtil.WriteVector3(stream, patchPointDatas[i].Vector3);
                StreamUtil.WriteVector2(stream, patchPointDatas[i].UV);
            }

            VertexOffset = (int)stream.Position;
            StreamUtil.WriteInt32(stream, vertexData.pointDatas.Count);
            StreamUtil.WriteInt32(stream, vertexData.U0);
            StreamUtil.WriteInt32(stream, vertexData.U1);
            for (int i = 0; i < vertexData.pointDatas.Count; i++)
            {
                StreamUtil.WriteVector3(stream, vertexData.pointDatas[i].vector3s);
                StreamUtil.WriteVector3(stream, vertexData.pointDatas[i].normals);
                StreamUtil.WriteVector2(stream, vertexData.pointDatas[i].uvs);
            }

            //Instances
            InstanceOffset = (int)stream.Position;
            for (int i = 0; i < Instances.Count; i++)
            {
                var TempInstance = Instances[i];
                StreamUtil.WriteMatrix4x4(stream, TempInstance.matrix4X4);

                StreamUtil.WriteInt32(stream, TempInstance.ModelID);
                StreamUtil.WriteInt32(stream, TempInstance.PrevInstance);
                StreamUtil.WriteInt32(stream, TempInstance.NextInstance);

                StreamUtil.WriteVector3(stream, TempInstance.LowestXYZ);
                StreamUtil.WriteVector3(stream, TempInstance.HighestXYZ);

                StreamUtil.WriteInt32(stream, TempInstance.UnknownInt26);
                StreamUtil.WriteInt32(stream, TempInstance.UnknownInt27);
                StreamUtil.WriteInt32(stream, TempInstance.UnknownInt28);
                StreamUtil.WriteInt32(stream, TempInstance.ModelID2); //SSF Index?
                StreamUtil.WriteInt32(stream, TempInstance.UnknownInt30);
                StreamUtil.WriteInt32(stream, TempInstance.UnknownInt31);
                StreamUtil.WriteInt32(stream, TempInstance.UnknownInt32);

                StreamUtil.WriteInt32(stream, TempInstance.LightIndex);
                StreamUtil.WriteFloat32(stream, TempInstance.LightStrength);
                StreamUtil.WriteInt32(stream, TempInstance.UnknownInt35);
                StreamUtil.WriteInt32(stream, TempInstance.UnknownInt36);
            }

            //Particle Instances
            ParticleInstancesOffset = (int)stream.Position;
            for (int i = 0; i < particleInstances.Count; i++)
            {
                var TempParticle = particleInstances[i];
                StreamUtil.WriteMatrix4x4(stream, TempParticle.matrix4X4);
                StreamUtil.WriteInt32(stream, TempParticle.ParticleModelIndex);
                StreamUtil.WriteVector3(stream, TempParticle.LowestXYZ);
                StreamUtil.WriteVector3(stream, TempParticle.HighestXYZ);
                StreamUtil.WriteInt32(stream, TempParticle.UnknownInt8);
                StreamUtil.WriteInt32(stream, TempParticle.UnknownInt9);
                StreamUtil.WriteInt32(stream, TempParticle.UnknownInt10);
                StreamUtil.WriteInt32(stream, TempParticle.UnknownInt11);
                StreamUtil.WriteInt32(stream, TempParticle.UnknownInt12);
            }

            MaterialOffset = (int)stream.Position;
            for (int i = 0; i < materials.Count; i++)
            {
                var TempMaterial = materials[i];
                StreamUtil.WriteInt16(stream, TempMaterial.TextureID);
                StreamUtil.WriteInt16(stream, TempMaterial.UnknownInt2);
                StreamUtil.WriteInt32(stream, TempMaterial.UnknownInt3);

                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat1);
                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat2);
                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat3);
                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat4);

                StreamUtil.WriteInt32(stream, TempMaterial.UnknownInt8);

                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat5);
                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat6);
                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat7);
                StreamUtil.WriteFloat32(stream, TempMaterial.UnknownFloat8);

                StreamUtil.WriteInt32(stream, TempMaterial.UnknownInt13);
                StreamUtil.WriteInt32(stream, TempMaterial.UnknownInt14);
                StreamUtil.WriteInt32(stream, TempMaterial.UnknownInt15);
                StreamUtil.WriteInt32(stream, TempMaterial.UnknownInt16);
                StreamUtil.WriteInt32(stream, TempMaterial.UnknownInt17);
                StreamUtil.WriteInt32(stream, TempMaterial.AppearanceFlags);

                StreamUtil.WriteInt16(stream, TempMaterial.TextureFlipbookID);
                StreamUtil.WriteInt16(stream, TempMaterial.UnknownInt20);
            }

            MaterialBlocksOffset = (int)stream.Position;
            for (int i = 0; i < materialBlocks.Count; i++)
            {
                var TempMaterialBlock = materialBlocks[i];
                StreamUtil.WriteInt32(stream, TempMaterialBlock.ints.Count);
                for (int a = 0; a < TempMaterialBlock.ints.Count; a++)
                {
                    StreamUtil.WriteInt32(stream, TempMaterialBlock.ints[a]);
                }
            }

            LightsOffset = (int)stream.Position;
            for (int i = 0; i < lights.Count; i++)
            {
                var TempLights = lights[i];
                StreamUtil.WriteInt32(stream, TempLights.Type);
                StreamUtil.WriteInt32(stream, TempLights.spriteRes);
                StreamUtil.WriteFloat32(stream, TempLights.Brightness);
                StreamUtil.WriteInt32(stream, TempLights.UnknownInt1);
                StreamUtil.WriteVector3(stream, TempLights.Colour);
                StreamUtil.WriteVector3(stream, TempLights.Direction);
                StreamUtil.WriteVector3(stream, TempLights.Position);
                StreamUtil.WriteVector3(stream, TempLights.LowestXYZ);
                StreamUtil.WriteVector3(stream, TempLights.HighestXYZ);
                StreamUtil.WriteFloat32(stream, TempLights.OuterConeCosine);
                StreamUtil.WriteInt32(stream, TempLights.UnknownInt2);
                StreamUtil.WriteFloat32(stream, TempLights.UnknownFloat3);
                StreamUtil.WriteInt32(stream, TempLights.UnknownInt3);
            }

            ////Spline
            SplineOffset = (int)stream.Position;
            for (int i = 0; i < splines.Count; i++)
            {
                var spline = splines[i];
                StreamUtil.WriteVector3(stream, spline.LowestXYZ);
                StreamUtil.WriteVector3(stream, spline.HighestXYZ);
                StreamUtil.WriteInt32(stream, spline.Unknown1);
                StreamUtil.WriteInt32(stream, spline.SplineSegmentCount);
                StreamUtil.WriteInt32(stream, spline.SplineSegmentPosition);
                StreamUtil.WriteInt32(stream, spline.Unknown2);
            }
            StreamUtil.AlignBy16(stream);

            //Spline Segments
            SplineSegmentOffset = (int)stream.Position;
            for (int i = 0; i < splinesSegments.Count; i++)
            {
                var SplineSegment = splinesSegments[i];
                StreamUtil.WriteVector4(stream, SplineSegment.Point4);
                StreamUtil.WriteVector4(stream, SplineSegment.Point3);
                StreamUtil.WriteVector4(stream, SplineSegment.Point2);
                StreamUtil.WriteVector4(stream, SplineSegment.ControlPoint);

                StreamUtil.WriteFloat32(stream, SplineSegment.Coefficient1);
                StreamUtil.WriteFloat32(stream, SplineSegment.Coefficient2);
                StreamUtil.WriteFloat32(stream, SplineSegment.Coefficient3);
                StreamUtil.WriteFloat32(stream, SplineSegment.Coefficient4);

                StreamUtil.WriteInt32(stream, SplineSegment.PreviousSegment);
                StreamUtil.WriteInt32(stream, SplineSegment.NextSegment);
                StreamUtil.WriteInt32(stream, SplineSegment.SplineParent);

                StreamUtil.WriteVector3(stream, SplineSegment.LowestXYZ);
                StreamUtil.WriteVector3(stream, SplineSegment.HighestXYZ);

                StreamUtil.WriteFloat32(stream, SplineSegment.SegmentDisatnce);
                StreamUtil.WriteFloat32(stream, SplineSegment.PreviousSegmentsDistance);
                StreamUtil.WriteInt32(stream, SplineSegment.Unknown32);
            }

            //Texture Flipbooks
            TextureFlipbookOffset = (int)stream.Position;
            for (int i = 0; i < textureFlipbooks.Count; i++)
            {
                StreamUtil.WriteInt32(stream, textureFlipbooks[i].ImagePositions.Count);
                for (int a = 0; a < textureFlipbooks[i].ImagePositions.Count; a++)
                {
                    StreamUtil.WriteInt32(stream, textureFlipbooks[i].ImagePositions[a]);
                }
            }

            //Set Space Aside for model pointers
            ModelPointerOffset = (int)stream.Position;
            ModelPointers = new List<int>();
            stream.Position += 4 * modelData.Count;
            StreamUtil.AlignBy16(stream);

            int Size;
            int TempPos;
            ModelsOffset = (int)stream.Position;
            for (int i = 0; i < modelData.Count; i++)
            {
                var TempPrefab = modelData[i];

                int StartPos = (int)stream.Position;
                ModelPointers.Add((int)stream.Position - ModelsOffset);
                stream.Position += 4;
                StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects.Count);
                StreamUtil.WriteInt32(stream, 60);
                StreamUtil.WriteInt32(stream, TempPrefab.MaterialBlockID);
                StreamUtil.WriteInt32(stream, TempPrefab.Unknown31);
                StreamUtil.WriteInt32(stream, TempPrefab.Unknown3);
                StreamUtil.WriteFloat32(stream, TempPrefab.AnimTime);
                StreamUtil.WriteVector3(stream, TempPrefab.Scale);
                StreamUtil.WriteInt32(stream, TempPrefab.TotalMeshCount);
                StreamUtil.WriteInt32(stream, TempPrefab.VertexCount);
                StreamUtil.WriteInt32(stream, TempPrefab.TriStripCount);
                StreamUtil.WriteInt32(stream, TempPrefab.Unknown4);
                StreamUtil.WriteInt32(stream, TempPrefab.NonTriCount);

                //Skip Over Objects and Come back to them
                int TempObjectPos = (int)stream.Position;
                stream.Position += 4 * 6 * TempPrefab.ModelObjects.Count;

                //Write Matrix4x4
                for (int a = 0; a < TempPrefab.ModelObjects.Count; a++)
                {
                    var TempObject = TempPrefab.ModelObjects[a];
                    TempObject.Matrix4x4Offset = -1;
                    if (TempObject.IncludeMatrix)
                    {
                        StreamUtil.AlignBy16(stream);
                        TempObject.Matrix4x4Offset = (int)stream.Position;
                        StreamUtil.WriteMatrix4x4(stream, TempObject.matrix4X4);
                    }
                    TempPrefab.ModelObjects[a] = TempObject;
                }
                //Write Object Data
                for (int a = 0; a < TempPrefab.ModelObjects.Count; a++)
                {
                    var TempObject = TempPrefab.ModelObjects[a];
                    TempObject.ObjectHighOffset = 0;
                    TempObject.ObjectMediumOffset = 0;
                    TempObject.ObjectLowOffset = 0;
                    if (!TempObject.objectData.Equals(null) && !TempObject.objectData.Equals(new ObjectData()))
                    {
                        TempObject.ObjectHighOffset = (int)stream.Position;
                        TempObject.ObjectMediumOffset = (int)stream.Position;
                        TempObject.ObjectLowOffset = (int)stream.Position;
                        int StartObjectPrefab = (int)stream.Position;
                        stream.Position += 4;
                        StreamUtil.WriteVector3(stream, TempObject.objectData.LowestXYZ);
                        StreamUtil.WriteVector3(stream, TempObject.objectData.HighestXYZ);

                        StreamUtil.WriteInt32(stream, TempObject.objectData.Flags);
                        StreamUtil.WriteInt32(stream, TempObject.objectData.MeshOffsets.Count);
                        StreamUtil.WriteInt32(stream, TempObject.objectData.FaceCount);

                        //Go back and Write Total Context Offset
                        StreamUtil.WriteInt32(stream, 44);

                        //Go back and Write Mesh Offset
                        int StartMeshOffsets = (int)stream.Position;
                        stream.Position += 4 * TempObject.objectData.MeshOffsets.Count;

                        List<int> MeshOffsets = new List<int>();

                        for (int b = 0; b < TempObject.objectData.MeshOffsets.Count; b++)
                        {
                            MeshOffsets.Add((int)stream.Position);
                            long TotalOffset = stream.Position;
                            stream.Position += 4;
                            StreamUtil.WriteInt32(stream, TempObject.objectData.MeshOffsets[b].MaterialBlockPos);

                            StreamUtil.WriteInt32(stream, 4 + 4 + 2 + 2 * TempObject.objectData.MeshOffsets[b].Strips.Count);
                            StreamUtil.WriteInt16(stream, TempObject.objectData.MeshOffsets[b].Strips.Count);
                            for (int j = 0; j < TempObject.objectData.MeshOffsets[b].Strips.Count; j++)
                            {
                                StreamUtil.WriteInt16(stream, TempObject.objectData.MeshOffsets[b].Strips[j]);
                            }

                            for (int j = 0; j < TempObject.objectData.MeshOffsets[b].Indices.Count; j++)
                            {
                                StreamUtil.WriteInt16(stream, TempObject.objectData.MeshOffsets[b].Indices[j]);
                            }

                            long Temp1Pos = stream.Position;
                            stream.Position = TotalOffset;
                            StreamUtil.WriteInt32(stream, (int)(Temp1Pos - TotalOffset));
                            stream.Position = Temp1Pos;
                        }

                        TempPos = (int)stream.Position;
                        stream.Position = StartMeshOffsets;
                        for (int b = 0; b < MeshOffsets.Count; b++)
                        {
                            StreamUtil.WriteInt32(stream, MeshOffsets[b] - (int)stream.Position);
                        }
                        stream.Position = TempPos;

                        TempPos = (int)stream.Position;
                        Size = (int)stream.Position - StartObjectPrefab;
                        stream.Position = StartObjectPrefab;
                        StreamUtil.WriteInt32(stream, Size);
                        stream.Position = TempPos;
                    }

                    TempPrefab.ModelObjects[a] = TempObject;
                }

                //Write AnimData
                for (int a = 0; a < TempPrefab.ModelObjects.Count; a++)
                {
                    var TempObject = TempPrefab.ModelObjects[a];
                    TempObject.AnimOffset = 0;
                    if (TempObject.IncludeAnimation)
                    {
                        TempObject.AnimOffset = (int)stream.Position;

                        var TempAnim = TempObject.objectAnimation;

                        StreamUtil.WriteVector3(stream, TempAnim.BasePosition);
                        StreamUtil.WriteVector3(stream, TempAnim.BaseRotation);

                        StreamUtil.WriteInt32(stream, TempAnim.AnimationAction);

                        StreamUtil.WriteInt32(stream, TempAnim.animationEntries.Count);
                        StreamUtil.WriteInt32(stream, (int)(stream.Position - TempObject.AnimOffset + 4));

                        //Leave Space For Offsets

                        List<int> Offsets = new List<int>();
                        int OffsetPos = (int)stream.Position;
                        stream.Position += 4 * TempAnim.animationEntries.Count;

                        for (int b = 0; b < TempAnim.animationEntries.Count; b++)
                        {
                            Offsets.Add((int)(stream.Position - TempObject.AnimOffset));
                            StreamUtil.WriteInt32(stream, TempAnim.animationEntries[b].animationMaths.Count);
                            StreamUtil.WriteInt32(stream, 8);

                            for (int c = 0; c < TempAnim.animationEntries[b].animationMaths.Count; c++)
                            {
                                StreamUtil.WriteFloat32(stream, TempAnim.animationEntries[b].animationMaths[c].Coefficient1);
                                StreamUtil.WriteFloat32(stream, TempAnim.animationEntries[b].animationMaths[c].Coefficient2);
                                StreamUtil.WriteFloat32(stream, TempAnim.animationEntries[b].animationMaths[c].Coefficient3);
                                StreamUtil.WriteFloat32(stream, TempAnim.animationEntries[b].animationMaths[c].Coefficient4);
                                StreamUtil.WriteFloat32(stream, TempAnim.animationEntries[b].animationMaths[c].StartTime);
                                StreamUtil.WriteFloat32(stream, TempAnim.animationEntries[b].animationMaths[c].EndTime);
                            }
                        }


                        //Write Offsets
                        int EndAnimPos = (int)stream.Position;
                        stream.Position = OffsetPos;
                        for (int b = 0; b < Offsets.Count; b++)
                        {
                            StreamUtil.WriteInt32(stream, Offsets[b]);
                        }
                        stream.Position = EndAnimPos;

                    }
                    TempPrefab.ModelObjects[a] = TempObject;
                }

                //Go back and write ObjectOffsets
                TempPos = (int)stream.Position;
                stream.Position = TempObjectPos;
                for (int a = 0; a < TempPrefab.ModelObjects.Count; a++)
                {
                    int StartPosObject = (int)stream.Position;
                    StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].ParentID);
                    if (TempPrefab.ModelObjects[a].ObjectHighOffset != 0)
                    {
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].ObjectHighOffset - StartPosObject);
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].ObjectMediumOffset - StartPosObject);
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].ObjectLowOffset - StartPosObject);
                    }
                    else
                    {
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].ObjectHighOffset);
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].ObjectMediumOffset);
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].ObjectLowOffset);
                    }
                    if (TempPrefab.ModelObjects[a].AnimOffset != 0)
                    {
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].AnimOffset - StartPosObject);
                    }
                    else
                    {
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].AnimOffset);
                    }
                    if (TempPrefab.ModelObjects[a].Matrix4x4Offset != -1)
                    {
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].Matrix4x4Offset - StartPosObject);
                    }
                    else
                    {
                        StreamUtil.WriteInt32(stream, TempPrefab.ModelObjects[a].Matrix4x4Offset);
                    }
                }
                stream.Position = TempPos;


                StreamUtil.AlignBy16(stream);
                TempPos = (int)stream.Position;
                Size = (int)stream.Position - StartPos;
                stream.Position = StartPos;
                StreamUtil.WriteInt32(stream, Size);
                stream.Position = TempPos;

            }


            int TempPosition = (int)stream.Position;
            stream.Position = ModelPointerOffset;
            for (int i = 0; i < ModelPointers.Count; i++)
            {
                StreamUtil.WriteInt32(stream, ModelPointers[i]);
            }
            stream.Position = TempPosition;

            //Make Space For Particle Pointer
            ParticleModelPointerOffset = (int)stream.Position;
            stream.Position += 4 * particleModels.Count;
            ParticleModelPointers = new List<int>();
            StreamUtil.AlignBy16(stream);
            long EndingPos = 0;
            //Write Particle Data
            ParticleModelsOffset = (int)stream.Position;
            for (int i = 0; i < particleModels.Count; i++)
            {
                ParticleModelPointers.Add((int)stream.Position - ParticleModelsOffset);

                long StartBytePos = stream.Position;
                stream.Position += 4;
                StreamUtil.WriteInt32(stream, particleModels[i].ParticleObjectHeaders.Count);
                StreamUtil.WriteInt32(stream, 24);

                StreamUtil.WriteInt32(stream, particleModels[i].U1);
                StreamUtil.WriteInt32(stream, particleModels[i].U2);
                StreamUtil.WriteInt32(stream, particleModels[i].U3);
                long ParticleHeaderOffsetStart = stream.Position;
                stream.Position += 4 * 4 * particleModels[i].ParticleObjectHeaders.Count;


                //Write Objects + Animation
                for (int a = 0; a < particleModels[i].ParticleObjectHeaders.Count; a++)
                {
                    var Temp = particleModels[i];
                    var Temp2 = Temp.ParticleObjectHeaders[a];
                    Temp2.ObjectOffset = (int)(stream.Position - ParticleHeaderOffsetStart);
                    Temp.ParticleObjectHeaders[a] = Temp2;
                    particleModels[i] = Temp;

                    long ObjectByteStart = stream.Position;
                    stream.Position += 4;

                    StreamUtil.WriteVector3(stream, particleModels[i].ParticleObjectHeaders[a].ParticleObject.LowestXYZ);
                    StreamUtil.WriteVector3(stream, particleModels[i].ParticleObjectHeaders[a].ParticleObject.HighestXYZ);
                    StreamUtil.WriteInt32(stream, particleModels[i].ParticleObjectHeaders[a].ParticleObject.U1);
                    StreamUtil.WriteInt32(stream, particleModels[i].ParticleObjectHeaders[a].ParticleObject.animationFrames.Count);
                    StreamUtil.WriteInt32(stream, 40); //Animation Frame Offset

                    for (int b = 0; b < particleModels[i].ParticleObjectHeaders[a].ParticleObject.animationFrames.Count; b++)
                    {
                        StreamUtil.WriteVector3(stream, particleModels[i].ParticleObjectHeaders[a].ParticleObject.animationFrames[b].Position);
                        StreamUtil.WriteVector3(stream, particleModels[i].ParticleObjectHeaders[a].ParticleObject.animationFrames[b].Rotation);
                        StreamUtil.WriteFloat32(stream, particleModels[i].ParticleObjectHeaders[a].ParticleObject.animationFrames[b].Radius);
                    }
                    EndingPos = stream.Position;

                    stream.Position = ObjectByteStart;
                    StreamUtil.WriteInt32(stream, (int)(EndingPos - ObjectByteStart));
                    stream.Position = EndingPos;
                }
                StreamUtil.AlignBy16(stream);
                EndingPos = stream.Position;

                stream.Position = StartBytePos;
                StreamUtil.WriteInt32(stream, (int)(EndingPos - StartBytePos));
                stream.Position = EndingPos;

                //Write ObjectHeaders
                stream.Position = ParticleHeaderOffsetStart;
                for (int a = 0; a < particleModels[i].ParticleObjectHeaders.Count; a++)
                {
                    StreamUtil.WriteInt32(stream, particleModels[i].ParticleObjectHeaders[a].U1);
                    StreamUtil.WriteInt32(stream, particleModels[i].ParticleObjectHeaders[a].ObjectOffset);
                    StreamUtil.WriteInt32(stream, particleModels[i].ParticleObjectHeaders[a].U3);
                    StreamUtil.WriteInt32(stream, particleModels[i].ParticleObjectHeaders[a].U4);
                }
                stream.Position = EndingPos;
            }

            //Write ParticlePointer
            TempPosition = (int)stream.Position;
            stream.Position = ParticleModelPointerOffset;
            for (int i = 0; i < ParticleModelPointers.Count; i++)
            {
                StreamUtil.WriteInt32(stream, ParticleModelPointers[i]);
            }
            stream.Position = TempPosition;

            //Make space for Camera Pointer
            if (Cameras.Count != 0)
            {
                CameraPointerOffset = (int)stream.Position;
                stream.Position += 4 * Cameras.Count;
                //StreamUtil.AlignBy16(stream);
                CameraPointers = new List<int>();

                //Write Camera
                CamerasOffset = (int)stream.Position;
                for (int i = 0; i < Cameras.Count; i++)
                {
                    var CameraTemp = Cameras[i];
                    CameraPointers.Add((int)stream.Position - CamerasOffset);

                    long StartBytePos = stream.Position;
                    stream.Position += 4;

                    StreamUtil.WriteVector3(stream, CameraTemp.Translation);
                    StreamUtil.WriteVector3(stream, CameraTemp.Rotation);
                    StreamUtil.WriteInt32(stream, CameraTemp.Type);
                    StreamUtil.WriteFloat32(stream, CameraTemp.FocalLength);
                    StreamUtil.WriteFloat32(stream, CameraTemp.AspectRatio);
                    StreamUtil.WriteVector2(stream, CameraTemp.Aperture);
                    StreamUtil.WriteVector2(stream, CameraTemp.ClipPlane);
                    StreamUtil.WriteVector3(stream, CameraTemp.IntrestPoint);
                    StreamUtil.WriteVector3(stream, CameraTemp.UpVector);
                    StreamUtil.WriteFloat32(stream, CameraTemp.AnimTime);
                    StreamUtil.WriteInt32(stream, 88);


                    StreamUtil.WriteVector3(stream, CameraTemp.AnimationInitial.InitialPosition);
                    StreamUtil.WriteVector3(stream, CameraTemp.AnimationInitial.InitalRotation);
                    StreamUtil.WriteFloat32(stream, CameraTemp.AnimationInitial.U0, true);

                    long PointerBytePos = stream.Position;

                    stream.Position += 4 * (2 + CameraTemp.AnimationInitial.AnimationHeaders.Count);
                    CameraTemp.AnimationInitial.AnimationHeaderPointers = new List<int>();

                    for (int a = 0; a < CameraTemp.AnimationInitial.AnimationHeaders.Count; a++)
                    {
                        CameraTemp.AnimationInitial.AnimationHeaderPointers.Add((int)(stream.Position - StartBytePos - 88));
                        StreamUtil.WriteInt32(stream, CameraTemp.AnimationInitial.AnimationHeaders[a].AnimationDatas.Count);
                        StreamUtil.WriteInt32(stream, CameraTemp.AnimationInitial.AnimationHeaders[a].Action);

                        for (int b = 0; b < CameraTemp.AnimationInitial.AnimationHeaders[a].AnimationDatas.Count; b++)
                        {
                            StreamUtil.WriteVector3(stream, CameraTemp.AnimationInitial.AnimationHeaders[a].AnimationDatas[b].Translation);
                            StreamUtil.WriteVector3(stream, CameraTemp.AnimationInitial.AnimationHeaders[a].AnimationDatas[b].Rotation);
                        }

                    }

                    long EndPos = stream.Position;


                    stream.Position = PointerBytePos;
                    StreamUtil.WriteInt32(stream, CameraTemp.AnimationInitial.AnimationHeaderPointers.Count);
                    StreamUtil.WriteInt32(stream, 36);

                    for (int a = 0; a < CameraTemp.AnimationInitial.AnimationHeaderPointers.Count; a++)
                    {
                        StreamUtil.WriteInt32(stream, CameraTemp.AnimationInitial.AnimationHeaderPointers[a]);
                    }

                    stream.Position = StartBytePos;

                    StreamUtil.WriteInt32(stream, (int)(EndPos - StartBytePos));

                    stream.Position = EndPos;
                }

                //Write Camera Pointer
                TempPosition = (int)stream.Position;
                stream.Position = CameraPointerOffset;
                for (int i = 0; i < CameraPointers.Count; i++)
                {
                    StreamUtil.WriteInt32(stream, CameraPointers[i]);
                }
                stream.Position = TempPosition;
            }
            else
            {
                CameraPointerOffset = 0;
                CamerasOffset = 0;
            }


            //Write Hash Data
            if (hashData.CameraHash != null && hashData.InstanceHash != null && hashData.LightsHash != null)
            {
                HashOffset = (int)stream.Position;
                stream.Position += 4 + 6 * 2 * 4;

                hashData.OffsetU1 = (int)stream.Position - HashOffset;
                hashData.OffsetInstances = (int)stream.Position - HashOffset;
                for (int i = 0; i < hashData.InstanceHash.Count; i++)
                {
                    StreamUtil.WriteInt32(stream, hashData.InstanceHash[i].Hash);
                    StreamUtil.WriteInt32(stream, hashData.InstanceHash[i].ObjectUID);
                }
                hashData.OffsetU2 = (int)stream.Position - HashOffset;
                hashData.OffsetLights = (int)stream.Position - HashOffset;
                for (int i = 0; i < hashData.LightsHash.Count; i++)
                {
                    StreamUtil.WriteInt32(stream, hashData.LightsHash[i].Hash);
                    StreamUtil.WriteInt32(stream, hashData.LightsHash[i].ObjectUID);
                }
                hashData.OffsetU4 = (int)stream.Position - HashOffset;
                hashData.OffsetCamera = (int)stream.Position - HashOffset;
                for (int i = 0; i < hashData.CameraHash.Count; i++)
                {
                    StreamUtil.WriteInt32(stream, hashData.CameraHash[i].Hash);
                    StreamUtil.WriteInt32(stream, hashData.CameraHash[i].ObjectUID);
                }
                long TempPos1 = stream.Position;
                stream.Position = HashOffset;
                int TempData = (int)(TempPos1 - stream.Position);
                StreamUtil.WriteInt32(stream, TempData);
                StreamUtil.WriteInt32(stream, hashData.CountU1);
                StreamUtil.WriteInt32(stream, hashData.OffsetU1);
                StreamUtil.WriteInt32(stream, hashData.InstanceHash.Count);
                StreamUtil.WriteInt32(stream, hashData.OffsetInstances);
                StreamUtil.WriteInt32(stream, hashData.CountU2);
                StreamUtil.WriteInt32(stream, hashData.OffsetU2);
                StreamUtil.WriteInt32(stream, hashData.LightsHash.Count);
                StreamUtil.WriteInt32(stream, hashData.OffsetLights);
                StreamUtil.WriteInt32(stream, hashData.CountU4);
                StreamUtil.WriteInt32(stream, hashData.OffsetU4);
                StreamUtil.WriteInt32(stream, hashData.CameraHash.Count);
                StreamUtil.WriteInt32(stream, hashData.OffsetCamera);

                stream.Position = TempPos1;
            }

            //Patch normal table, straight after the hash data
            NormalsOffset = (int)stream.Position;
            for (int i = 0; i < normals.Count; i++)
            {
                StreamUtil.WriteVector3(stream, normals[i]);
            }

            ////Go back and write Positions and shit
            //Keep trailing padding, moving Position alone doesn't grow a MemoryStream
            stream.SetLength(stream.Position);

            stream.Position = 0;
            StreamUtil.WriteBytes(stream, new byte[4] { 0x00, 0x18, 0x1E, 0x02 });
            StreamUtil.WriteInt32(stream, 0);
            StreamUtil.WriteInt32(stream, Patches.Count);
            StreamUtil.WriteInt32(stream, Patches.Count != 0 ? 1 : 0);
            StreamUtil.WriteInt32(stream, 1);
            StreamUtil.WriteInt32(stream, Instances.Count);
            StreamUtil.WriteInt32(stream, particleInstances.Count);
            StreamUtil.WriteInt32(stream, materials.Count);
            StreamUtil.WriteInt32(stream, materialBlocks.Count);
            StreamUtil.WriteInt32(stream, lights.Count);
            StreamUtil.WriteInt32(stream, splines.Count);
            StreamUtil.WriteInt32(stream, splinesSegments.Count);
            StreamUtil.WriteInt32(stream, textureFlipbooks.Count);
            StreamUtil.WriteInt32(stream, modelData.Count);
            StreamUtil.WriteInt32(stream, particleModels.Count);
            StreamUtil.WriteInt32(stream, NumTextures);
            StreamUtil.WriteInt32(stream, Cameras.Count);
            StreamUtil.WriteInt32(stream, 0);
            StreamUtil.WriteInt32(stream, normals.Count);

            StreamUtil.WriteInt32(stream, 0);
            StreamUtil.WriteInt32(stream, PatchOffset);
            StreamUtil.WriteInt32(stream, PatchOffsetPoints);
            StreamUtil.WriteInt32(stream, VertexOffset);
            StreamUtil.WriteInt32(stream, InstanceOffset);
            StreamUtil.WriteInt32(stream, ParticleInstancesOffset);
            StreamUtil.WriteInt32(stream, MaterialOffset);
            StreamUtil.WriteInt32(stream, MaterialBlocksOffset);
            StreamUtil.WriteInt32(stream, LightsOffset);
            StreamUtil.WriteInt32(stream, SplineOffset);
            StreamUtil.WriteInt32(stream, SplineSegmentOffset);
            StreamUtil.WriteInt32(stream, TextureFlipbookOffset);
            StreamUtil.WriteInt32(stream, ModelPointerOffset);
            StreamUtil.WriteInt32(stream, ModelsOffset);
            StreamUtil.WriteInt32(stream, ParticleModelPointerOffset);
            StreamUtil.WriteInt32(stream, ParticleModelsOffset);
            StreamUtil.WriteInt32(stream, CameraPointerOffset);
            StreamUtil.WriteInt32(stream, CamerasOffset);
            StreamUtil.WriteInt32(stream, HashOffset);
            StreamUtil.WriteInt32(stream, NormalsOffset);


            if (File.Exists(path))
            {
                File.Delete(path);
            }
            var file = File.Create(path);
            stream.Position = 0;
            stream.CopyTo(file);
            stream.Dispose();
            file.Close();
        }

        public void ExportModelsPS2(string path)
        {
            //glstHandler.SavePDBModelglTF(path, this);
            for (int a = 0; a < modelData.Count; a++)
            {
                for (int ax = 0; ax < modelData[a].ModelObjects.Count; ax++)
                {
                    if (modelData[a].ModelObjects[ax].objectData.MeshOffsets != null)
                    {
                        for (int i = 0; i < modelData[a].ModelObjects[ax].objectData.MeshOffsets.Count; i++)
                        {
                            string outputString = "";
                            string output = "# Exported From SSX Using SSX Multitool Modder by GlitcherOG \n";

                            List<Vector3> vertices = new List<Vector3>();
                            List<Vector3> Normals = new List<Vector3>();
                            List<Vector2> UV = new List<Vector2>();
                            outputString += "o Mesh" + i.ToString() + "\n";
                            var Data = modelData[a].ModelObjects[ax].objectData.MeshOffsets[i].PS2Mesh;
                            for (int b = 0; b < Data.meshFaces.Count; b++)
                            {
                                var Face = Data.meshFaces[b];

                                //Vertices
                                if (!vertices.Contains(Face.V1))
                                {
                                    vertices.Add(Face.V1);
                                }
                                int VPos1 = vertices.IndexOf(Face.V1) + 1;

                                if (!vertices.Contains(Face.V2))
                                {
                                    vertices.Add(Face.V2);
                                }
                                int VPos2 = vertices.IndexOf(Face.V2) + 1;

                                if (!vertices.Contains(Face.V3))
                                {
                                    vertices.Add(Face.V3);
                                }
                                int VPos3 = vertices.IndexOf(Face.V3) + 1;

                                //UVs
                                if (!UV.Contains(Face.UV1))
                                {
                                    UV.Add(Face.UV1);
                                }
                                int UPos1 = UV.IndexOf(Face.UV1) + 1;

                                if (!UV.Contains(Face.UV2))
                                {
                                    UV.Add(Face.UV2);
                                }
                                int UPos2 = UV.IndexOf(Face.UV2) + 1;

                                if (!UV.Contains(Face.UV3))
                                {
                                    UV.Add(Face.UV3);
                                }
                                int UPos3 = UV.IndexOf(Face.UV3) + 1;

                                //Normals
                                if (!Normals.Contains(Face.Normal1))
                                {
                                    Normals.Add(Face.Normal1);
                                }
                                int NPos1 = Normals.IndexOf(Face.Normal1) + 1;

                                if (!Normals.Contains(Face.Normal2))
                                {
                                    Normals.Add(Face.Normal2);
                                }
                                int NPos2 = Normals.IndexOf(Face.Normal2) + 1;

                                if (!Normals.Contains(Face.Normal3))
                                {
                                    Normals.Add(Face.Normal3);
                                }
                                int NPos3 = Normals.IndexOf(Face.Normal3) + 1;

                                outputString += "f " + VPos1.ToString() + "/" + UPos1.ToString() + "/" + NPos1.ToString() + " " + VPos2.ToString() + "/" + UPos2.ToString() + "/" + NPos2.ToString() + " " + VPos3.ToString() + "/" + UPos3.ToString() + "/" + NPos3.ToString() + "\n";
                            }

                            for (int z = 0; z < vertices.Count; z++)
                            {
                                output += "v " + vertices[z].X.ToString(CultureInfo.InvariantCulture.NumberFormat) + " " + vertices[z].Y.ToString(CultureInfo.InvariantCulture.NumberFormat) + " " + vertices[z].Z.ToString(CultureInfo.InvariantCulture.NumberFormat) + "\n";
                            }
                            for (int z = 0; z < UV.Count; z++)
                            {
                                output += "vt " + UV[z].X.ToString(CultureInfo.InvariantCulture.NumberFormat) + " " + (1 - UV[z].Y).ToString(CultureInfo.InvariantCulture.NumberFormat) + "\n";
                            }
                            for (int z = 0; z < Normals.Count; z++)
                            {
                                output += "vn " + Normals[z].X.ToString(CultureInfo.InvariantCulture.NumberFormat) + " " + Normals[z].Y.ToString(CultureInfo.InvariantCulture.NumberFormat) + " " + Normals[z].Z.ToString(CultureInfo.InvariantCulture.NumberFormat) + "\n";
                            }
                            output += outputString;
                            // One file per MeshID, overwritten: each block restarts its v/vt/vn indices at 1,
                            // so a second block in the same file only re-draws the first block's triangles.
                            File.WriteAllText(path + "/" + modelData[a].ModelObjects[ax].objectData.MeshOffsets[i].MeshID.ToString() + ".obj", output);
                        }
                    }
                }
            }
        }

        public void ExportModelsXbox(string path)
        {
            //glstHandler.SavePDBModelglTF(path, this);
            for (int a = 0; a < modelData.Count; a++)
            {
                for (int ax = 0; ax < modelData[a].ModelObjects.Count; ax++)
                {
                    if (modelData[a].ModelObjects[ax].objectData.MeshOffsets != null)
                    {
                        for (int i = 0; i < modelData[a].ModelObjects[ax].objectData.MeshOffsets.Count; i++)
                        {
                            string outputString = "";
                            string output = "# Exported From SSX Using SSX Multitool Modder by GlitcherOG \n";

                            List<Vector3> vertices = new List<Vector3>();
                            List<Vector3> Normals = new List<Vector3>();
                            List<Vector2> UV = new List<Vector2>();
                            outputString += "o Mesh" + i.ToString() + "\n";
                            var Data = modelData[a].ModelObjects[ax].objectData.MeshOffsets[i].XboxMesh;
                            for (int b = 0; b < Data.meshFaces.Count; b++)
                            {
                                var Face = Data.meshFaces[b];

                                //Vertices
                                if (!vertices.Contains(Face.V1))
                                {
                                    vertices.Add(Face.V1);
                                }
                                int VPos1 = vertices.IndexOf(Face.V1) + 1;

                                if (!vertices.Contains(Face.V2))
                                {
                                    vertices.Add(Face.V2);
                                }
                                int VPos2 = vertices.IndexOf(Face.V2) + 1;

                                if (!vertices.Contains(Face.V3))
                                {
                                    vertices.Add(Face.V3);
                                }
                                int VPos3 = vertices.IndexOf(Face.V3) + 1;

                                //UVs
                                if (!UV.Contains(Face.UV1))
                                {
                                    UV.Add(Face.UV1);
                                }
                                int UPos1 = UV.IndexOf(Face.UV1) + 1;

                                if (!UV.Contains(Face.UV2))
                                {
                                    UV.Add(Face.UV2);
                                }
                                int UPos2 = UV.IndexOf(Face.UV2) + 1;

                                if (!UV.Contains(Face.UV3))
                                {
                                    UV.Add(Face.UV3);
                                }
                                int UPos3 = UV.IndexOf(Face.UV3) + 1;

                                //Normals
                                if (!Normals.Contains(Face.Normal1))
                                {
                                    Normals.Add(Face.Normal1);
                                }
                                int NPos1 = Normals.IndexOf(Face.Normal1) + 1;

                                if (!Normals.Contains(Face.Normal2))
                                {
                                    Normals.Add(Face.Normal2);
                                }
                                int NPos2 = Normals.IndexOf(Face.Normal2) + 1;

                                if (!Normals.Contains(Face.Normal3))
                                {
                                    Normals.Add(Face.Normal3);
                                }
                                int NPos3 = Normals.IndexOf(Face.Normal3) + 1;

                                outputString += "f " + VPos1.ToString() + "/" + UPos1.ToString() + "/" + NPos1.ToString() + " " + VPos2.ToString() + "/" + UPos2.ToString() + "/" + NPos2.ToString() + " " + VPos3.ToString() + "/" + UPos3.ToString() + "/" + NPos3.ToString() + "\n";
                            }

                            for (int z = 0; z < vertices.Count; z++)
                            {
                                output += "v " + vertices[z].X.ToString(CultureInfo.InvariantCulture.NumberFormat) + " " + vertices[z].Y.ToString(CultureInfo.InvariantCulture.NumberFormat) + " " + vertices[z].Z.ToString(CultureInfo.InvariantCulture.NumberFormat) + "\n";
                            }
                            for (int z = 0; z < UV.Count; z++)
                            {
                                output += "vt " + UV[z].X.ToString(CultureInfo.InvariantCulture.NumberFormat) + " " + (1 - UV[z].Y).ToString(CultureInfo.InvariantCulture.NumberFormat) + "\n";
                            }
                            for (int z = 0; z < Normals.Count; z++)
                            {
                                output += "vn " + Normals[z].X.ToString(CultureInfo.InvariantCulture.NumberFormat) + " " + Normals[z].Y.ToString(CultureInfo.InvariantCulture.NumberFormat) + " " + Normals[z].Z.ToString(CultureInfo.InvariantCulture.NumberFormat) + "\n";
                            }
                            output += outputString;
                            // One file per MeshID, overwritten: each block restarts its v/vt/vn indices at 1,
                            // so a second block in the same file only re-draws the first block's triangles.
                            File.WriteAllText(path + "/" + modelData[a].ModelObjects[ax].objectData.MeshOffsets[i].MeshID.ToString() + ".obj", output);
                        }
                    }
                }

            }
        }

        public void ExportModelsGLFT(string path, MapHandler mapHandler)
        {
            //Create Base Object

            for (int a = 0; a < modelData.Count; a++)
            {
                var scene = new SharpGLTF.Scenes.SceneBuilder();
                scene.Name = mapHandler.Models[a].Name;
                //Make Materials
                List<MaterialBuilder> materialBuilders = new List<MaterialBuilder>();

                for (int i = 0; i < materialBlocks[modelData[a].MaterialBlockID].ints.Count; i++)
                {
                    var TempVar = materialBlocks[modelData[a].MaterialBlockID].ints[i];
                    var material1 = new MaterialBuilder("Mat "+TempVar)
                    .WithChannelParam(KnownChannel.BaseColor, KnownProperty.RGBA, new Vector4(1, 1, 1, 1));
                    materialBuilders.Add(material1);
                }

                List<MeshBuilder<VertexPositionNormal, VertexTexture1>> meshBuilders = new List<MeshBuilder<VertexPositionNormal, VertexTexture1>>();
                for (int ax = 0; ax < modelData[a].ModelObjects.Count; ax++)
                {
                    //Create Object
                    if (modelData[a].ModelObjects[ax].objectData.MeshOffsets != null)
                    {
                        var mesh = new MeshBuilder<VertexPositionNormal, VertexTexture1>(ax.ToString());
                        for (int i = 0; i < modelData[a].ModelObjects[ax].objectData.MeshOffsets.Count; i++)
                        {
                            var TempMesh = modelData[a].ModelObjects[ax].objectData.MeshOffsets[i].PS2Mesh;
                            for (int b = 0; b < TempMesh.meshFaces.Count; b++)
                            {
                                //Add Mesh to Object
                                var Face = TempMesh.meshFaces[b];

                                VertexPositionNormal TempPos1 = new VertexPositionNormal();
                                TempPos1.Position = Face.V1;
                                TempPos1.Normal = Face.Normal1;

                                VertexPositionNormal TempPos2 = new VertexPositionNormal();
                                TempPos2.Position = Face.V2;
                                TempPos2.Normal = Face.Normal2;

                                VertexPositionNormal TempPos3 = new VertexPositionNormal();
                                TempPos3.Position = Face.V3;
                                TempPos3.Normal = Face.Normal3;

                                VertexTexture1 TempTexture1 = new VertexTexture1();
                                TempTexture1.TexCoord.X = (float)Face.UV1.X;
                                TempTexture1.TexCoord.Y = (float)Face.UV1.Y;

                                VertexTexture1 TempTexture2 = new VertexTexture1();
                                TempTexture2.TexCoord.X = (float)Face.UV2.X;
                                TempTexture2.TexCoord.Y = (float)Face.UV2.Y;

                                VertexTexture1 TempTexture3 = new VertexTexture1();
                                TempTexture3.TexCoord.X = (float)Face.UV3.X;
                                TempTexture3.TexCoord.Y = (float)Face.UV3.Y;


                                mesh.UsePrimitive(materialBuilders[modelData[a].ModelObjects[ax].objectData.MeshOffsets[i].MaterialBlockPos]).AddTriangle((TempPos1, TempTexture1), (TempPos2, TempTexture2), (TempPos3, TempTexture3));
                            }
                        }
                        meshBuilders.Add(mesh);
                        scene.AddRigidMesh(mesh, Matrix4x4.CreateFromYawPitchRoll(0, 0/*-1.5708f*/, 0));
                    }
                }

                // save the model in different formats
                var model = scene.ToGltf2();
                model.SaveGLB(a.ToString());
            }
        }

        public void ImportMeshes(string FolderPath)
        {
            MemoryStream memoryStream = new MemoryStream();

            for (int ia = 0; ia < modelData.Count; ia++)
            {
                Console.WriteLine("Model: " + (ia + 1) + "/" + modelData.Count);
                var TempPrefab = modelData[ia];
                bool Set = false;
                Vector3 LowestXYZ = new Vector3(0,0,0);
                Vector3 HighestXYZ = new Vector3(0, 0, 0);

                List<Vector3> verticeList = new List<Vector3>();

                for (int az = 0; az < TempPrefab.ModelObjects.Count; az++)
                {
                    var TempObject = TempPrefab.ModelObjects[az];
                    if (TempObject.objectData.MeshOffsets != null)
                    {
                        for (int bz = 0; bz < TempObject.objectData.MeshOffsets.Count; bz++)
                        {
                            var TempMeshOffset = TempObject.objectData.MeshOffsets[bz];
                            if (File.Exists(FolderPath + "\\" + TempMeshOffset.MeshPath))
                            {
                                ModelObject modelObject = objTriPBDHandler.LoadFile(FolderPath + "\\" + TempMeshOffset.MeshPath);
                                TempMeshOffset.PS2Mesh = objTriPBDHandler.GenerateTristripDataOneNew(modelObject.Meshs[0]);
                                //Do Xbox Here
                            }
                            else
                            {
                                //MessageBox.Show("Error File " + TempMeshOffset.MeshPath + " Doesnt Exist");
                            }

                            if (!TempMeshOffset.PS2Mesh.Equals(null))
                            {
                                if (TempMeshOffset.PS2Mesh.meshChunk!=null)
                                {
                                    for (int i = 0; i < TempMeshOffset.PS2Mesh.meshChunk.Count; i++)
                                    {
                                        for (int a = 0; a < TempMeshOffset.PS2Mesh.meshChunk[i].vertices.Count; a++)
                                        {
                                            verticeList.Add(TempMeshOffset.PS2Mesh.meshChunk[i].vertices[a]);
                                            if (!Set)
                                            {
                                                LowestXYZ = TempMeshOffset.PS2Mesh.meshChunk[i].vertices[a];
                                                HighestXYZ = TempMeshOffset.PS2Mesh.meshChunk[i].vertices[a];
                                                Set = true;
                                            }
                                            else
                                            {
                                                LowestXYZ = Vector3.Min(LowestXYZ, TempMeshOffset.PS2Mesh.meshChunk[i].vertices[a]);
                                                HighestXYZ = Vector3.Max(HighestXYZ, TempMeshOffset.PS2Mesh.meshChunk[i].vertices[a]);
                                            }
                                        }
                                    }
                                }
                            }

                            //Xbox Here


                            TempObject.objectData.MeshOffsets[bz] = TempMeshOffset;
                        }
                    }

                    TempPrefab.ModelObjects[az] = TempObject;
                }

                TempPrefab.Scale = new Vector3(1, 1, 1);
                if (LowestXYZ.X < 0)
                {
                    LowestXYZ.X = -LowestXYZ.X;
                }
                if (LowestXYZ.Y < 0)
                {
                    LowestXYZ.Y = -LowestXYZ.Y;
                }
                if (LowestXYZ.Z < 0)
                {
                    LowestXYZ.Z = -LowestXYZ.Z;
                }
                HighestXYZ = Vector3.Max(HighestXYZ, LowestXYZ);


                //Calculate Scale
                if (HighestXYZ.X * 32768f > 32768f)
                {
                    while (true)
                    {
                        if ((HighestXYZ.X * 32768f) / TempPrefab.Scale.X > 32768f)
                        {
                            TempPrefab.Scale.X += 0.1f;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                if (HighestXYZ.Y * 32768f > 32768f)
                {
                    while (true)
                    {
                        if ((HighestXYZ.Y * 32768f) / TempPrefab.Scale.Y > 32768f)
                        {
                            TempPrefab.Scale.Y += 0.1f;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                if (HighestXYZ.Z * 32768f > 32768f)
                {
                    while (true)
                    {
                        if ((HighestXYZ.Z * 32768f) / TempPrefab.Scale.Z > 32768f)
                        {
                            TempPrefab.Scale.Z += 0.1f;
                        }
                        else
                        {
                            break;
                        }
                    }
                }

                //Write Mesh
                for (int az = 0; az < TempPrefab.ModelObjects.Count; az++)
                {
                    var TempObject = TempPrefab.ModelObjects[az];
                    if (TempObject.objectData.MeshOffsets != null)
                    {
                        for (int bz = 0; bz < TempObject.objectData.MeshOffsets.Count; bz++)
                        {
                            var TempMeshOffset = TempObject.objectData.MeshOffsets[bz];
                            TempMeshOffset.StartPos = 0;
                            TempMeshOffset.Length1 = 0;
                            TempMeshOffset.Length2 = 0;
                            TempMeshOffset.Length3 = 0;
                            TempMeshOffset.MeshDataLength = 0;
                            if (!TempMeshOffset.PS2Mesh.Equals(null))
                            {
                                var MeshData = TempMeshOffset.PS2Mesh;


                                TempMeshOffset.StartPos = (int)memoryStream.Position;
                                long ModelStart = 0;
                                long OldPos = 0;
                                long NewPos = 0;
                                List<long> TotalModelLengthPos = new List<long>();
                                List<long> TotalModelLengthPos1 = new List<long>();
                                byte[] TempBytes = new byte[1];

                                //Tristrip Split

                                ModelStart = memoryStream.Position;
                                bool FirstChunk = true;
                                //Start Mesh Write
                                for (int c = 0; c < MeshData.meshChunk.Count; c++)
                                {
                                    var TempMeshChunk = MeshData.meshChunk[c];

                                    #region Tristrip Data
                                    //Line 1
                                    OldPos = memoryStream.Position;
                                    memoryStream.Position += 3;
                                    TempBytes = new byte[13] { 0x10, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
                                    StreamUtil.WriteBytes(memoryStream, TempBytes);

                                    //Line2
                                    TempBytes = new byte[12] { 0, 0, 0, 0, 0x01, 0x01, 0, 0x01, 0, 0, 0, 0 };
                                    StreamUtil.WriteBytes(memoryStream, TempBytes);

                                    //Check if first chunk
                                    if (FirstChunk)
                                    {
                                        TempBytes = new byte[1] { 0x0B };
                                        StreamUtil.WriteBytes(memoryStream, TempBytes);
                                    }
                                    else
                                    {
                                        TempBytes = new byte[1] { 0 };
                                        StreamUtil.WriteBytes(memoryStream, TempBytes);
                                    }

                                    TempBytes = new byte[3] { 0x80, 0x02, 0x6C };
                                    StreamUtil.WriteBytes(memoryStream, TempBytes);

                                    //Line 3

                                    //Write Vertice count
                                    StreamUtil.WriteUInt8(memoryStream, TempMeshChunk.vertices.Count);

                                    TempBytes = new byte[15] { 0x80, 0, 0, 0, 0x40, 0x2E, 0x30, 0x12, 0x04, 0, 0, 0, 0, 0, 0 };
                                    StreamUtil.WriteBytes(memoryStream, TempBytes);

                                    //Line 4

                                    //Write Tristrip Count
                                    StreamUtil.WriteInt32(memoryStream, TempMeshChunk.Tristrip.Count);

                                    StreamUtil.WriteInt32(memoryStream, 0);

                                    //Write Vertice count
                                    StreamUtil.WriteInt32(memoryStream, TempMeshChunk.vertices.Count);

                                    StreamUtil.WriteInt32(memoryStream, 0);

                                    //Line 5

                                    TempBytes = new byte[12] { 0, 0, 0, 0, 0x01, 0x01, 0, 0x01, 0, 0, 0, 0 };
                                    StreamUtil.WriteBytes(memoryStream, TempBytes);

                                    //Check if first chunk
                                    if (FirstChunk)
                                    {
                                        TempBytes = new byte[1] { 0x0D };
                                        StreamUtil.WriteBytes(memoryStream, TempBytes);
                                    }
                                    else
                                    {
                                        TempBytes = new byte[1] { 0x02 };
                                        StreamUtil.WriteBytes(memoryStream, TempBytes);
                                    }

                                    TempBytes = new byte[1] { 0x80 };
                                    StreamUtil.WriteBytes(memoryStream, TempBytes);

                                    StreamUtil.WriteUInt8(memoryStream, TempMeshChunk.Tristrip.Count);

                                    TempBytes = new byte[1] { 0x66 };
                                    StreamUtil.WriteBytes(memoryStream, TempBytes);

                                    //Tristrip Chunk Generation

                                    for (int i = 0; i < TempMeshChunk.Tristrip.Count; i++)
                                    {
                                        StreamUtil.WriteInt16(memoryStream, TempMeshChunk.Tristrip[i] * 3);
                                    }
                                    StreamUtil.AlignBy16(memoryStream);

                                    //Line 6
                                    StreamUtil.WriteInt24(memoryStream, 1);

                                    StreamUtil.WriteUInt8(memoryStream, 48);

                                    TotalModelLengthPos.Add(memoryStream.Position);

                                    StreamUtil.AlignBy16(memoryStream);

                                    ///Generate HeaderSize
                                    NewPos = memoryStream.Position;
                                    memoryStream.Position = OldPos;

                                    int Size = ((int)(NewPos - OldPos) / 16) - 2;
                                    StreamUtil.WriteInt24(memoryStream, Size);

                                    memoryStream.Position = NewPos;
                                    #endregion

                                    OldPos = memoryStream.Position;
                                    memoryStream.Position += 3;
                                    TempBytes = new byte[13] { 0x10, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
                                    StreamUtil.WriteBytes(memoryStream, TempBytes);

                                    #region UVCords

                                    //Line 2
                                    TempBytes = new byte[16] { 0, 0x10, 0, 0, 0, 0x10, 0, 0, 0, 0, 0, 0x20, 0x50, 0x50, 0x50, 0x50 };
                                    StreamUtil.WriteBytes(memoryStream, TempBytes);

                                    //Line 3
                                    TempBytes = new byte[12] { 0, 0, 0, 0, 0x03, 0x01, 0, 0x01, 0, 0, 0, 0 };
                                    StreamUtil.WriteBytes(memoryStream, TempBytes);
                                    if (FirstChunk)
                                    {
                                        StreamUtil.WriteUInt8(memoryStream, 13 + TempMeshChunk.Tristrip.Count);
                                    }
                                    else
                                    {
                                        StreamUtil.WriteUInt8(memoryStream, 2 + TempMeshChunk.Tristrip.Count);
                                    }
                                    StreamUtil.WriteUInt8(memoryStream, 128);
                                    StreamUtil.WriteUInt8(memoryStream, TempMeshChunk.TextureCords.Count);
                                    StreamUtil.WriteUInt8(memoryStream, 117);

                                    //UVCord Save
                                    for (int i = 0; i < TempMeshChunk.TextureCords.Count; i++)
                                    {
                                        StreamUtil.WriteInt16(memoryStream, (int)((TempMeshChunk.TextureCords[i].X) * 4096f));
                                        StreamUtil.WriteInt16(memoryStream, (int)((TempMeshChunk.TextureCords[i].Y) * 4096f));
                                    }
                                    StreamUtil.AlignBy16(memoryStream);

                                    #endregion

                                    #region Normals
                                    //Line1
                                    TempBytes = new byte[16] { 0, 0, 0, 0x05, 0, 0, 0, 0x30, 0, 0, 0, 0, 0, 0, 0, 0 };
                                    StreamUtil.WriteBytes(memoryStream, TempBytes);
                                    //Line2
                                    TempBytes = new byte[16] { 0, 0, 0, 0, 0, 0x80, 0, 0, 0, 0, 0, 0x20, 0x40, 0x40, 0x40, 0x40 };
                                    StreamUtil.WriteBytes(memoryStream, TempBytes);
                                    //Line3
                                    TempBytes = new byte[12] { 0, 0, 0, 0, 0x03, 0x01, 0, 0x01, 0, 0, 0, 0 };
                                    StreamUtil.WriteBytes(memoryStream, TempBytes);
                                    if (FirstChunk)
                                    {
                                        StreamUtil.WriteUInt8(memoryStream, 14 + TempMeshChunk.Tristrip.Count);
                                    }
                                    else
                                    {
                                        StreamUtil.WriteUInt8(memoryStream, 3 + TempMeshChunk.Tristrip.Count);
                                    }
                                    StreamUtil.WriteUInt8(memoryStream, 128);
                                    StreamUtil.WriteUInt8(memoryStream, TempMeshChunk.normals.Count);
                                    StreamUtil.WriteUInt8(memoryStream, 121);
                                    //Normals Generation
                                    for (int i = 0; i < TempMeshChunk.normals.Count; i++)
                                    {
                                        StreamUtil.WriteInt16(memoryStream, PackNormalComponent(TempMeshChunk.normals[i].X));
                                        StreamUtil.WriteInt16(memoryStream, PackNormalComponent(TempMeshChunk.normals[i].Y));
                                        StreamUtil.WriteInt16(memoryStream, PackNormalComponent(TempMeshChunk.normals[i].Z));
                                    }
                                    StreamUtil.AlignBy16(memoryStream);
                                    #endregion

                                    #region Vertices
                                    //Line 1
                                    TempBytes = new byte[12] { 0, 0, 0, 0, 0x03, 0x01, 0, 0x01, 0, 0, 0, 0 };
                                    StreamUtil.WriteBytes(memoryStream, TempBytes);
                                    if (FirstChunk)
                                    {
                                        StreamUtil.WriteUInt8(memoryStream, 15 + TempMeshChunk.Tristrip.Count);
                                    }
                                    else
                                    {
                                        StreamUtil.WriteUInt8(memoryStream, 4 + TempMeshChunk.Tristrip.Count);
                                    }
                                    StreamUtil.WriteUInt8(memoryStream, 128);
                                    StreamUtil.WriteUInt8(memoryStream, TempMeshChunk.vertices.Count);
                                    StreamUtil.WriteUInt8(memoryStream, 121);

                                    //Vertices Generation
                                    for (int i = 0; i < TempMeshChunk.vertices.Count; i++)
                                    {
                                        StreamUtil.WriteInt16(memoryStream, (int)((TempMeshChunk.vertices[i].X * 32768f) / TempPrefab.Scale.X));
                                        StreamUtil.WriteInt16(memoryStream, (int)((TempMeshChunk.vertices[i].Y * 32768f) / TempPrefab.Scale.Y));
                                        StreamUtil.WriteInt16(memoryStream, (int)((TempMeshChunk.vertices[i].Z * 32768f) / TempPrefab.Scale.Z));
                                    }
                                    StreamUtil.AlignBy16(memoryStream);

                                    #endregion

                                    //Total Model Size
                                    StreamUtil.WriteInt24(memoryStream, 1);

                                    StreamUtil.WriteUInt8(memoryStream, 48);

                                    TotalModelLengthPos1.Add(memoryStream.Position);

                                    StreamUtil.AlignBy16(memoryStream);

                                    //Generate LineSize
                                    NewPos = memoryStream.Position;
                                    memoryStream.Position = OldPos;

                                    Size = ((int)(NewPos - OldPos) / 16) - 2;
                                    StreamUtil.WriteInt24(memoryStream, Size);

                                    memoryStream.Position = NewPos;


                                    FirstChunk = false;
                                }

                                TempBytes = new byte[16] { 0x01, 0, 0, 0x60, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
                                StreamUtil.WriteBytes(memoryStream, TempBytes);

                                TempBytes = new byte[16] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0x01, 0x01, 0, 0x01 };
                                StreamUtil.WriteBytes(memoryStream, TempBytes);

                                //Generate TotalModelSize Parts

                                long TotalByteLenght = (memoryStream.Position - ModelStart);
                                OldPos = memoryStream.Position;
                                for (int i = 0; i < TotalModelLengthPos.Count; i++)
                                {
                                    memoryStream.Position = TotalModelLengthPos[i];
                                    StreamUtil.WriteInt32(memoryStream, (int)TotalByteLenght);
                                }
                                for (int i = 0; i < TotalModelLengthPos1.Count; i++)
                                {
                                    memoryStream.Position = TotalModelLengthPos1[i];
                                    if(i==0)
                                    {
                                        StreamUtil.WriteInt32(memoryStream, (int)TotalByteLenght + (1) * 16);
                                    }
                                    else
                                    {
                                        StreamUtil.WriteInt32(memoryStream, (int)TotalByteLenght + (2) * 16);
                                    }
                                }
                                memoryStream.Position = OldPos;

                                //Mesh Endbytes
                                TempMeshOffset.Length1 = (int)(memoryStream.Position - TempMeshOffset.StartPos);
                                TempBytes = new byte[16] { 0x01, 0, 0, 0x05, 0, 0, 0, 0x30, 0, 0, 0, 0, 0, 0, 0, 0 };
                                StreamUtil.WriteBytes(memoryStream, TempBytes);
                                TempMeshOffset.Length2 = (int)(memoryStream.Position - TempMeshOffset.StartPos);
                                TempBytes = new byte[16] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0xEF, 0xBE, 0xAD, 0xDE };
                                StreamUtil.WriteBytes(memoryStream, TempBytes);
                                TempMeshOffset.Length3 = (int)(memoryStream.Position - TempMeshOffset.StartPos);
                                StreamUtil.WriteBytes(memoryStream, TempBytes);
                                TempMeshOffset.MeshDataLength = (int)(memoryStream.Position - TempMeshOffset.StartPos);

                            }

                            TempObject.objectData.MeshOffsets[bz] = TempMeshOffset;
                        }
                    }

                    TempPrefab.ModelObjects[az] = TempObject;
                }

                modelData[ia] = TempPrefab;
            }
            memoryStream.Position = 0;
            MeshData = StreamUtil.ReadBytes(memoryStream, (int)memoryStream.Length);
        }

        public void RegenerateLowestAndHighest()
        {
            //Patches
            for (int i = 0; i < Patches.Count; i++)
            {
                var TempPatch = Patches[i];


                Patches[i] = TempPatch;
            }

            //Prefabs
            for (int i = 0; i < modelData.Count; i++)
            {
                var TempPrefab = modelData[i];
                for (int a = 0; a < TempPrefab.ModelObjects.Count; a++)
                {
                    var TempModelObjects = TempPrefab.ModelObjects[a];
                    if (TempModelObjects.objectData.MeshOffsets != null)
                    {
                        bool Set = false;
                        for (int b = 0; b < TempModelObjects.objectData.MeshOffsets.Count; b++)
                        {
                            foreach (var Vertice in MeshVertices(TempModelObjects.objectData.MeshOffsets[b]))
                            {
                                TempModelObjects.objectData.LowestXYZ = Set ? Vector3.Min(TempModelObjects.objectData.LowestXYZ, Vertice) : Vertice;
                                TempModelObjects.objectData.HighestXYZ = Set ? Vector3.Max(TempModelObjects.objectData.HighestXYZ, Vertice) : Vertice;
                                Set = true;
                            }
                        }
                    }
                    TempPrefab.ModelObjects[a] = TempModelObjects;
                }
                modelData[i] = TempPrefab;
            }

            //Instances
            for (int i = 0; i < Instances.Count; i++)
            {
                var TempInstance = Instances[i];

                var TempPrefabData = modelData[TempInstance.ModelID];
                Vector3 LowestXYZ = new Vector3(0, 0, 0);
                Vector3 HighestXYZ = new Vector3(0, 0, 0);
                bool Set = false;
                for (int a = 0; a < TempPrefabData.ModelObjects.Count; a++)
                {
                    if (TempPrefabData.ModelObjects[a].objectData.MeshOffsets == null)
                    {
                        continue;
                    }
                    for (int b = 0; b < TempPrefabData.ModelObjects[a].objectData.MeshOffsets.Count; b++)
                    {
                        foreach (var MeshVertice in MeshVertices(TempPrefabData.ModelObjects[a].objectData.MeshOffsets[b]))
                        {
                            var Vertice = MeshVertice;
                            if (TempPrefabData.ModelObjects[a].IncludeMatrix)
                            {
                                Vertice = Vector3.Transform(Vertice, TempPrefabData.ModelObjects[a].matrix4X4);
                            }

                            Vertice = Vector3.Transform(Vertice, TempInstance.matrix4X4);

                            LowestXYZ = Set ? Vector3.Min(LowestXYZ, Vertice) : Vertice;
                            HighestXYZ = Set ? Vector3.Max(HighestXYZ, Vertice) : Vertice;
                            Set = true;
                        }
                    }
                }

                TempInstance.HighestXYZ = HighestXYZ;
                TempInstance.LowestXYZ = LowestXYZ;

                Instances[i] = TempInstance;
            }
        }

        //Vertex positions of a mesh, from the PS2 chunks or the Xbox shared vertex buffer
        IEnumerable<Vector3> MeshVertices(MeshOffsets Mesh)
        {
            if (Mesh.PS2Mesh.meshChunk != null)
            {
                foreach (var Chunk in Mesh.PS2Mesh.meshChunk)
                {
                    foreach (var Vertice in Chunk.vertices)
                    {
                        yield return Vertice;
                    }
                }
            }
            else if (Mesh.Indices != null && vertexData.pointDatas != null)
            {
                foreach (int Index in Mesh.Indices)
                {
                    yield return vertexData.pointDatas[Index].vector3s;
                }
            }
        }

        //Xbox models all share one vertex buffer (position, normal, uv), each mesh is triangle strips of indices into it
        //Header counts match the original files: TotalMeshCount = meshes, TriStripCount = strips, Unknown4 = indices,
        //VertexCount = unique positions, FaceCount = triangles. Scale is the largest distance from 0 on each axis
        //Strips come from objTriXBDHandler.GenerateTristripData
        public void ImportMeshesXbox(string FolderPath)
        {
            vertexData = new VertexData();
            vertexData.pointDatas = new List<PointData>();

            for (int ia = 0; ia < modelData.Count; ia++)
            {
                Console.WriteLine("Model: " + (ia + 1) + "/" + modelData.Count);
                var TempPrefab = modelData[ia];
                int MeshCount = 0;
                int StripCount = 0;
                int IndexCount = 0;
                var UniquePositions = new HashSet<Vector3>();
                Vector3 Extent = Vector3.Zero;

                for (int az = 0; az < TempPrefab.ModelObjects.Count; az++)
                {
                    var TempObject = TempPrefab.ModelObjects[az];
                    if (TempObject.objectData.MeshOffsets == null)
                    {
                        continue;
                    }

                    int FaceCount = 0;
                    for (int bz = 0; bz < TempObject.objectData.MeshOffsets.Count; bz++)
                    {
                        var TempMeshOffset = TempObject.objectData.MeshOffsets[bz];
                        TempMeshOffset.Strips = new List<int>();
                        TempMeshOffset.Indices = new List<int>();

                        if (File.Exists(FolderPath + "\\" + TempMeshOffset.MeshPath))
                        {
                            ModelObject modelObject = objTriPBDHandler.LoadFile(FolderPath + "\\" + TempMeshOffset.MeshPath);

                            var MeshData = objTriXBDHandler.GenerateTristripData(modelObject.Meshs[0]);
                            var Vertices = MeshData.Vertices;
                            int Base = vertexData.pointDatas.Count;
                            vertexData.pointDatas.AddRange(Vertices);
                            TempMeshOffset.Strips.AddRange(MeshData.Strips);
                            foreach (int Index in MeshData.Indices)
                            {
                                TempMeshOffset.Indices.Add(Base + Index);
                            }
                            FaceCount += MeshData.FaceCount;

                            foreach (var Vertex in Vertices)
                            {
                                UniquePositions.Add(Vertex.vector3s);
                                Extent = Vector3.Max(Extent, Vector3.Abs(Vertex.vector3s));
                            }
                        }
                        else
                        {
                            Console.WriteLine("Missing mesh " + TempMeshOffset.MeshPath);
                        }

                        TempMeshOffset.StripCount = TempMeshOffset.Strips.Count;
                        TempMeshOffset.IndexCount = TempMeshOffset.Indices.Count;
                        MeshCount++;
                        StripCount += TempMeshOffset.Strips.Count;
                        IndexCount += TempMeshOffset.Indices.Count;
                        TempObject.objectData.MeshOffsets[bz] = TempMeshOffset;
                    }
                    TempObject.objectData.FaceCount = FaceCount;
                    TempPrefab.ModelObjects[az] = TempObject;
                }

                TempPrefab.TotalMeshCount = MeshCount;
                TempPrefab.TriStripCount = StripCount;
                TempPrefab.Unknown4 = IndexCount;
                TempPrefab.VertexCount = UniquePositions.Count;
                TempPrefab.Scale = Extent;
                modelData[ia] = TempPrefab;
            }
            vertexData.VertexCount = vertexData.pointDatas.Count;
            if (vertexData.VertexCount > ushort.MaxValue + 1)
            {
                Console.WriteLine("Warning: " + vertexData.VertexCount + " Xbox vertices, indices only go up to 65535");
            }
        }

        private static int PackNormalComponent(float value)
        {
            if (!float.IsFinite(value)) return 0;
            int scaled = (int)(Math.Clamp(value, -1f, 1f) * 32768f);
            return Math.Clamp(scaled, short.MinValue, short.MaxValue);
        }

        //Xbox patch normal table. Octahedron (z up) subdivided 5 times, each new point pushed onto the sphere.
        //4 * 4^5 + 2 = 4098 directions. Done in double so every machine generates the same table.
        //Claude Made
        //its the same in all levels and wanted it to generate on the fly rather than storing it
        public void GeneratePatchNormalTable(int Subdivisions = 5)
        {
            var points = new List<(double X, double Y, double Z)> { (1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1) };
            var faces = new List<(int A, int B, int C)> { (0, 2, 4), (2, 1, 4), (1, 3, 4), (3, 0, 4), (2, 0, 5), (1, 2, 5), (3, 1, 5), (0, 3, 5) };

            for (int s = 0; s < Subdivisions; s++)
            {
                var midpoints = new Dictionary<(int, int), int>();
                int Midpoint(int a, int b)
                {
                    var key = a < b ? (a, b) : (b, a);
                    if (!midpoints.TryGetValue(key, out int index))
                    {
                        var p = points[a];
                        var q = points[b];
                        double x = p.X + q.X, y = p.Y + q.Y, z = p.Z + q.Z;
                        double length = Math.Sqrt(x * x + y * y + z * z);
                        index = points.Count;
                        points.Add((x / length, y / length, z / length));
                        midpoints[key] = index;
                    }
                    return index;
                }

                var newFaces = new List<(int, int, int)>();
                foreach (var (a, b, c) in faces)
                {
                    int ab = Midpoint(a, b), bc = Midpoint(b, c), ca = Midpoint(c, a);
                    newFaces.Add((a, ab, ca));
                    newFaces.Add((b, bc, ab));
                    newFaces.Add((c, ca, bc));
                    newFaces.Add((ab, bc, ca));
                }
                faces = newFaces;
            }

            normals = points.Select(p => new Vector3((float)p.X, (float)p.Y, (float)p.Z)).ToList();
        }

        //Xbox patch NormalIndex/TangentIndex, the surface normal and tangent on an 8x8 grid as the nearest normal table entry
        //RawPoints are the patch control points, index = row * 4 + column. UVPoints are the patch UV corners in file order
        //Grid index = i * 8 + j, i steps along a row (columns) and j across rows, both 0, 1/7 ... 1
        //Normal = cross(dP/d rows, dP/d columns). Tangent = the direction the texture U goes across the surface (the bump maps tangent)
        //Each point is taken a hair inside the patch so collapsed edges (a row of points on one spot) get their limit instead of nothing
        //Checked against Gari: median 2 degrees off the original (the table spacing), the edges still differ on some patches
        public void GeneratePatchNormalIndices(ref Patch patch, Vector3[] RawPoints, Vector2[] UVPoints)
        {
            const float Inset = 1e-4f;
            patch.NormalIndex = new ushort[64];
            patch.TangentIndex = new ushort[64];
            Span<float> Bu = stackalloc float[4];
            Span<float> Bv = stackalloc float[4];
            Span<float> Du = stackalloc float[4];
            Span<float> Dv = stackalloc float[4];
            for (int i = 0; i < 8; i++)
            {
                float u = Math.Clamp(i / 7f, Inset, 1 - Inset);
                for (int j = 0; j < 8; j++)
                {
                    float v = Math.Clamp(j / 7f, Inset, 1 - Inset);
                    Bernstein(u, Bu, Du);
                    Bernstein(v, Bv, Dv);

                    Vector3 DPdColumns = Vector3.Zero;
                    Vector3 DPdRows = Vector3.Zero;
                    for (int r = 0; r < 4; r++)
                    {
                        for (int c = 0; c < 4; c++)
                        {
                            DPdColumns += RawPoints[r * 4 + c] * (Bv[r] * Du[c]);
                            DPdRows += RawPoints[r * 4 + c] * (Dv[r] * Bu[c]);
                        }
                    }

                    //UV across the patch is UV0 at (0,0), UV2 at (1,0) along the columns, UV1 at (0,1) along the rows
                    Vector2 DUVdColumns = Vector2.Lerp(UVPoints[2] - UVPoints[0], UVPoints[3] - UVPoints[1], v);
                    Vector2 DUVdRows = Vector2.Lerp(UVPoints[1], UVPoints[3], u) - Vector2.Lerp(UVPoints[0], UVPoints[2], u);
                    float Determinant = DUVdColumns.X * DUVdRows.Y - DUVdRows.X * DUVdColumns.Y;
                    Vector3 Tangent = Determinant != 0 ? (DPdColumns * DUVdRows.Y - DPdRows * DUVdColumns.Y) / Determinant : DPdRows;

                    patch.NormalIndex[i * 8 + j] = NearestNormal(Vector3.Cross(DPdRows, DPdColumns));
                    patch.TangentIndex[i * 8 + j] = NearestNormal(Tangent);
                }
            }
        }

        static void Bernstein(float t, Span<float> B, Span<float> D)
        {
            float s = 1 - t;
            B[0] = s * s * s;
            B[1] = 3 * t * s * s;
            B[2] = 3 * t * t * s;
            B[3] = t * t * t;
            D[0] = -3 * s * s;
            D[1] = 3 * s * s - 6 * t * s;
            D[2] = 6 * t * s - 3 * t * t;
            D[3] = 3 * t * t;
        }

        //Table entries bucketed by position on a 16 cell grid, the table spacing is far under a cell
        //so the nearest entry is always in the 27 cells around a direction
        Dictionary<(int, int, int), List<int>> NormalBuckets;
        int NormalBucketsCount = -1;
        static (int, int, int) NormalCell(Vector3 v) => ((int)MathF.Floor((v.X + 1) * 8), (int)MathF.Floor((v.Y + 1) * 8), (int)MathF.Floor((v.Z + 1) * 8));

        //Table entry closest in direction, a flat patch edge with no length gives entry 0
        ushort NearestNormal(Vector3 Direction)
        {
            if (Direction.LengthSquared() == 0)
            {
                return 0;
            }
            Direction = Vector3.Normalize(Direction);

            if (NormalBuckets == null || NormalBucketsCount != normals.Count)
            {
                NormalBuckets = new Dictionary<(int, int, int), List<int>>();
                for (int i = 0; i < normals.Count; i++)
                {
                    var Cell = NormalCell(normals[i]);
                    if (!NormalBuckets.TryGetValue(Cell, out var List))
                    {
                        NormalBuckets[Cell] = List = new List<int>();
                    }
                    List.Add(i);
                }
                NormalBucketsCount = normals.Count;
            }

            int Best = 0;
            float BestDot = float.MinValue;
            var (cx, cy, cz) = NormalCell(Direction);
            for (int x = cx - 1; x <= cx + 1; x++)
            {
                for (int y = cy - 1; y <= cy + 1; y++)
                {
                    for (int z = cz - 1; z <= cz + 1; z++)
                    {
                        if (!NormalBuckets.TryGetValue((x, y, z), out var List))
                        {
                            continue;
                        }
                        foreach (int i in List)
                        {
                            float Dot = Vector3.Dot(normals[i], Direction);
                            if (Dot > BestDot)
                            {
                                BestDot = Dot;
                                Best = i;
                            }
                        }
                    }
                }
            }
            return (ushort)Best;
        }
    }



    public struct Patch
    {
        public Vector4 LightMapPoint;

        public Vector4 UVPoint1;
        public Vector4 UVPoint2;
        public Vector4 UVPoint3;
        public Vector4 UVPoint4;

        public Vector4 R4C4;
        public Vector4 R4C3;
        public Vector4 R4C2;
        public Vector4 R4C1;
        public Vector4 R3C4;
        public Vector4 R3C3;
        public Vector4 R3C2;
        public Vector4 R3C1;
        public Vector4 R2C4;
        public Vector4 R2C3;
        public Vector4 R2C2;
        public Vector4 R2C1;
        public Vector4 R1C4;
        public Vector4 R1C3;
        public Vector4 R1C2;
        public Vector4 R1C1;

        public Vector3 LowestXYZ;
        public Vector3 HighestXYZ;

        public Vector4 Point1;
        public Vector4 Point2;
        public Vector4 Point3;
        public Vector4 Point4;

        //0 - Reset
        //1 - Standard Snow
        //2 - Standard Off Track
        //3 - Powered Snow
        //4 - Slow Powered Snow
        //5 - Ice Standard
        //6 - Bounce/Unskiiable
        //7 - Ice/Water No Trail
        //8 - Glidy(Lots Of snow particels)
        //9 - Rock 
        //10 - Wall
        //11 - No Trail, Ice Crunch Sound Effect
        //12 - No Sound, No Trail, Small particle Wake
        //13 - Off Track Metal (Slidly Slow, Metal Grinding sounds, Sparks)
        //14 - Speed, Grinding Sound
        //15 - Standard?//
        //16 - Standard Sand
        //17 - No Collidion
        //18 - Show Off Ramp/Metal
        public int SurfaceType; //Type TrickySurfaceType

        public int ResourceKindTags; //i16: four packed 3-bit resource-kind tags
        public int PatchVisablity;
        public int TextureAssigment; // Texture Assigment 
        public int BumpAssigment = -1; //Xbox
        public int LightmapID;
        public int UnusedResourceId2; //i16: unused resource slot, -1 in retail
        public int UnusedResourceId3; //i16: unused resource slot, -1 in retail
        public int UnusedTailWord1; //u32: unconsumed retail level-compiler residue
        public int UnusedTailWord2; //u32: unconsumed retail level-compiler residue

        //XBOX
        public uint U1;
        public uint U2;
        public uint U3;
        public uint U4;
        public uint LTGGroup;
        public ushort[] NormalIndex; //130
        public ushort[] TangentIndex;
        public uint U11;
        public uint U13;

        public Patch()
        {
        }
    }

    public struct PatchPointData
    {
        public Vector3 Vector3;
        public Vector2 UV;
    }

    public struct VertexData
    {
        public int VertexCount;
        public int U0;
        public int U1;

        public List<PointData> pointDatas;
    }

    public struct PointData
    {
        public Vector3 vector3s;
        public Vector3 normals;
        public Vector2 uvs;
    }

    public struct Instance
    {
        public Matrix4x4 matrix4X4;

        public Vector4 LightVector1;
        public Vector4 LightVector2;
        public Vector4 LightVector3;
        public Vector4 AmbentLightVector; 

        public Vector4 LightColour1;
        public Vector4 LightColour2;
        public Vector4 LightColour3;
        public Vector4 AmbentLightColour;

        public int ModelID;
        public int PrevInstance;
        public int NextInstance;

        public Vector3 LowestXYZ;
        public Vector3 HighestXYZ;

        public int UnknownInt26;
        public int UnknownInt27;
        public int UnknownInt28;
        public int ModelID2;
        public int UnknownInt30;
        public int UnknownInt31;
        public int UnknownInt32;

        //Xbox
        public int LightIndex; //Index into lights, -1 for none
        public float LightStrength; //0-1, looks like that light's strength on the instance (unconfirmed)
        public int UnknownInt35;
        public int UnknownInt36;

        public int LTGState; //TrickyLTGState
    }

    public struct ParticleInstance
    {
        public Matrix4x4 matrix4X4;
        public int ParticleModelIndex;
        public Vector3 LowestXYZ;
        public Vector3 HighestXYZ;
        public int UnknownInt8;
        public int UnknownInt9;
        public int UnknownInt10;
        public int UnknownInt11;
        public int UnknownInt12;
    }

    public struct TrickyMaterial
    {
        public int TextureID;
        public int UnknownInt2;
        public int UnknownInt3;

        public float UnknownFloat1;
        public float UnknownFloat2;
        public float UnknownFloat3;
        public float UnknownFloat4;

        public int UnknownInt8;

        public float UnknownFloat5;
        public float UnknownFloat6;
        public float UnknownFloat7;
        public float UnknownFloat8;

        public int UnknownInt13;
        public int UnknownInt14;
        public int UnknownInt15;
        public int UnknownInt16;
        public int UnknownInt17;
        public int AppearanceFlags; //TrickyMaterialAppearanceFlags

        public int TextureFlipbookID;
        public int UnknownInt20;
    }

    public struct MaterialBlock
    {
        public int BlockCount;
        public List<int> ints;
    }

    public struct Light
    {
        public int Type; //TrickyLightType
        public int spriteRes; //& 0x70 is the glint size class (16, 32 or 64), 0 draws no glint
        public float Brightness;
        public int UnknownInt1;
        public Vector3 Colour; //HDR, negative for subtractive shadow lights
        public Vector3 Direction;
        public Vector3 Position;
        public Vector3 LowestXYZ;
        public Vector3 HighestXYZ;
        public float OuterConeCosine; //Spot lights, cosine of the cone half-angle
        public int UnknownInt2;
        public float UnknownFloat3;
        public int UnknownInt3;
    }

    public struct Spline
    {
        public Vector3 LowestXYZ;
        public Vector3 HighestXYZ;
        public int Unknown1;
        public int SplineSegmentCount;
        public int SplineSegmentPosition;
        public int Unknown2;
    }

    public struct SplinesSegments
    {
        public Vector4 Point4;
        public Vector4 Point3;
        public Vector4 Point2;
        public Vector4 ControlPoint;

        public float Coefficient1;
        public float Coefficient2;
        public float Coefficient3;
        public float Coefficient4;

        public int PreviousSegment;
        public int NextSegment;
        public int SplineParent;
        public Vector3 LowestXYZ;
        public Vector3 HighestXYZ;
        public float SegmentDisatnce;
        public float PreviousSegmentsDistance;
        public int Unknown32;
    }

    public struct TextureFlipbook
    {
        public int ImageCount;
        public List<int> ImagePositions;
    }

    public struct Models
    {
        public int TotalLength;
        public int ObjectCount;
        public int ObjectOffset;
        public int MaterialBlockID;
        public int Unknown3;
        public float AnimTime;

        public int Unknown31; //Xbox, always 0, sits before Unknown3
        public Vector3 Scale; // Not Scale
        public int TotalMeshCount;
        public int VertexCount;
        public int TriStripCount;
        public int Unknown4;
        public int NonTriCount;
        public List<ObjectHeader> ModelObjects;
    }

    public struct ObjectHeader
    {
        public int ParentID;
        public int ObjectHighOffset;
        public int ObjectMediumOffset;
        public int ObjectLowOffset;
        public int AnimOffset;
        public int Matrix4x4Offset;

        public Matrix4x4 matrix4X4;
        public ObjectData objectData;
        public ObjectAnimation objectAnimation;

        public bool IncludeAnimation;
        public bool IncludeMatrix;
    }

    public struct ObjectData
    {
        public int TotalEntryLength;
        public Vector3 LowestXYZ;
        public Vector3 HighestXYZ;

        public int Flags;
        public int MeshCount;
        public int FaceCount;

        public int TotalOffsetsLength;
        public List<int> MeshOffsetPositions;

        public List<MeshOffsets> MeshOffsets;

        public MeshBuilder<VertexPositionNormal, VertexTexture1> GLTFMesh;
    }

    public struct MeshOffsets
    {
        public string MeshPath;
        public int MeshID;

        public int EntryLength;
        public int MaterialBlockPos;

        //PS2
        public int MeshDataLength;
        public int StartPos;
        public int Length1;
        public int Length2;
        public int Length3;

        public PS2.Mesh PS2Mesh;

        //Xbox
        public int IndexOffset;
        public int StripCount;
        public List<int> Strips;
        public int IndexCount;
        public List <int> Indices;

        public Xbox.Mesh XboxMesh;
    }

    public struct ObjectAnimation
    {
        //The pose an animated object is built from. A channel replaces the matching component;
        //the object's own matrix is not used. Rotation is Euler radians
        public Vector3 BasePosition;
        public Vector3 BaseRotation;

        public int AnimationAction; //Stored as Bit Flags
                                    //1 - X Position
                                    //2 - Y Position
                                    //4 - Z Position
                                    //8 - X Rotate
                                    //16 - Y Rotate
                                    //32 - Z Rotate

        public int OffsetCount;
        public int OffsetStart;
        public List<int> Offsets;
        public List<AnimationEntry> animationEntries; //Probably Frames
    }

    public struct AnimationEntry
    {
        public int MathCount;
        public int MathOffset;

        public List<AnimationMath> animationMaths;
    }

    public struct AnimationMath
    {
        //One cubic segment of a channel curve, valid from StartTime to EndTime
        public float Coefficient1;
        public float Coefficient2;
        public float Coefficient3;
        public float Coefficient4;
        public float StartTime;
        public float EndTime;
    }

    public struct ParticleModel
    {
        public int ByteSize;
        public int ParticleHeaderCount;
        public int ParticleHeadersOffset;

        public int U1;
        public int U2;
        public int U3;
        public int U4;
        public int U5;

        public List<ParticleObjectHeader> ParticleObjectHeaders;
    }

    public struct ParticleObjectHeader
    {
        public int U1;
        public int ObjectOffset;
        public int U3;
        public int U4;

        public ParticleObject ParticleObject;
    }

    public struct ParticleObject
    {
        public int ByteSize;
        public Vector3 LowestXYZ;
        public Vector3 HighestXYZ;
        public int U1;

        public int AnimationCount;
        public int AnimationOffset;

        public List<AnimationFrames> animationFrames;
    }

    public struct AnimationFrames
    {
        public Vector3 Position;
        public Vector3 Rotation;
        public float Radius; //Puff radius
    }


    public struct CameraInstance
    {
        public int ByteSize;
        public Vector3 Translation;
        public Vector3 Rotation;
        public int Type;
        public float FocalLength;
        public float AspectRatio;
        public Vector2 Aperture;
        public Vector2 ClipPlane;
        public Vector3 IntrestPoint;
        public Vector3 UpVector;
        public float AnimTime;

        public int AnimationOffset;

        public CameraAnimationInitial AnimationInitial;
    }

    public struct CameraAnimationInitial
    {
        public Vector3 InitialPosition;
        public Vector3 InitalRotation;
        public float U0; //Big ?
        public int AnimationHeaderCount;
        public int AnimationHeaderOffset;
        public List<int> AnimationHeaderPointers;

        public List<CameraAnimationHeader> AnimationHeaders;

    }

    public struct CameraAnimationHeader
    {
        public int Count;
        public int Action; //Could also be offset

        //Probably not right but
        //Stored as Bit Flags
        //1 - X Position
        //2 - Y Position
        //4 - Z Position
        //8 - X Rotate
        //16 - Y Rotate
        //32 - Z Rotate

        public List<CameraAnimationData> AnimationDatas;
    }

    public struct CameraAnimationData
    {
        //Probably Wrong I'll figure it out
        public Vector3 Translation;
        public Vector3 Rotation;
    }

    public struct HashData
    {
        public int TotalLength;

        public int CountU1; //Probably Patches
        public int OffsetU1;
        public int CountInstances;
        public int OffsetInstances;
        public int CountU2; //Probably Particle Instance
        public int OffsetU2;
        public int CountLights;
        public int OffsetLights;
        public int CountU4; //Probably Splines
        public int OffsetU4;
        public int CountCamera;
        public int OffsetCamera;

        public List<HashDataUnknown> InstanceHash;
        public List<HashDataUnknown> LightsHash;
        public List<HashDataUnknown> CameraHash;
    }

    public struct HashDataUnknown
    {
        public int Hash;
        public int ObjectUID;
    }
}
