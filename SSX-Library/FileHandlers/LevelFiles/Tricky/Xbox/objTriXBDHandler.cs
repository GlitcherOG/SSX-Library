using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;

namespace SSXLibrary.FileHandlers.LevelFiles.Tricky.Xbox
{
    public class objTriXBDHandler
    {
        public static Mesh GenerateFaces(List<int> Strips, List<int> Indexs, VertexData vertexData)
        {
            var newMesh = new Mesh();
            newMesh.meshFaces = new List<Faces>();

            int StripStart = 0;
            for (int i = 0; i < Strips.Count; i++)
            {
                foreach (var (Index, Rotation) in StripTriangles(Indexs, StripStart, Strips[i]))
                {
                    newMesh.meshFaces.Add(CreateFaces(Index, Indexs, vertexData, Rotation));
                }
                StripStart += Strips[i];
            }
            return newMesh;
        }

        //Triangles of one strip as (position of its last index, rotation), the rule every Xbox strip is read with
        //Strips are stitched with repeated indices that don't keep the winding, so the rotation restarts after each join
        public static IEnumerable<(int Index, int Rotation)> StripTriangles(List<int> Indexs, int StripStart, int StripLength)
        {
            int RotationStart = 2;
            bool Joined = true;
            for (int b = 2; b < StripLength; b++)
            {
                int Index = StripStart + b;
                if (IsDegenerate(Indexs[Index - 2], Indexs[Index - 1], Indexs[Index]))
                {
                    Joined = true;
                    continue;
                }

                if (Joined)
                {
                    RotationStart = b;
                    Joined = false;
                }

                yield return (Index, (b - RotationStart) % 2);
            }
        }

        //Same triangle whichever corner it starts on, winding kept
        public static (int, int, int) TriangleKey(int a, int b, int c)
        {
            if (a <= b && a <= c) return (a, b, c);
            if (b <= a && b <= c) return (b, c, a);
            return (c, a, b);
        }

        //OBJ faces (from objTriPBDHandler.LoadFile) into Xbox mesh data, the Xbox side of objTriPBDHandler.GenerateTristripDataOneNew
        //Corners with the same position, normal and uv share a vertex. Indices are local to Vertices, add the vertex buffer offset when placing them
        //NvTriStrip can flip a strip's winding or drop faces, so every strip is read back with StripTriangles and only kept if every
        //triangle matches the input, anything not covered goes in as its own 3 index strip. Strips aren't stitched so a join never decides winding
        public static XboxMeshData GenerateTristripData(SSXLibrary.FileHandlers.LevelFiles.Tricky.PS2.Mesh mesh)
        {
            var Data = new XboxMeshData();
            Data.Vertices = new List<PointData>();
            Data.Strips = new List<int>();
            Data.Indices = new List<int>();

            var VertexLookup = new Dictionary<(Vector3, Vector3, Vector2), int>();
            int AddVertex(Vector3 Position, Vector3 Normal, Vector2 UV)
            {
                var Key = (Position, Normal, UV);
                if (!VertexLookup.TryGetValue(Key, out int Index))
                {
                    Index = Data.Vertices.Count;
                    Data.Vertices.Add(new PointData { vector3s = Position, normals = Normal, uvs = UV });
                    VertexLookup.Add(Key, Index);
                }
                return Index;
            }

            var IndiceFaces = new List<SSXLibrary.FileHandlers.Models.TristripGenerator.IndiceFace>();
            foreach (var Face in mesh.meshFaces)
            {
                var TempFace = new SSXLibrary.FileHandlers.Models.TristripGenerator.IndiceFace();
                TempFace.Id1 = AddVertex(Face.V1, Face.Normal1, Face.UV1);
                TempFace.Id2 = AddVertex(Face.V2, Face.Normal2, Face.UV2);
                TempFace.Id3 = AddVertex(Face.V3, Face.Normal3, Face.UV3);
                //Two corners on one vertex draws nothing
                if (IsDegenerate(TempFace.Id1, TempFace.Id2, TempFace.Id3))
                {
                    continue;
                }
                IndiceFaces.Add(TempFace);
            }
            Data.FaceCount = IndiceFaces.Count;
            if (IndiceFaces.Count == 0)
            {
                return Data;
            }

            var Remaining = new HashSet<(int, int, int)>();
            foreach (var Face in IndiceFaces)
            {
                Remaining.Add(TriangleKey(Face.Id1, Face.Id2, Face.Id3));
            }
            var Wanted = new HashSet<(int, int, int)>(Remaining);

            var TriStrips = SSXLibrary.FileHandlers.Models.TristripGenerator.GenerateTristripNivda(IndiceFaces, 16, false)
                ?? new List<SSXLibrary.FileHandlers.Models.TristripGenerator.IndiceTristrip>();
            foreach (var Strip in TriStrips)
            {
                var Decoded = new List<(int, int, int)>();
                foreach (var (Index, Rotation) in StripTriangles(Strip.Indices, 0, Strip.Indices.Count))
                {
                    int a = Strip.Indices[Index - 2], b = Strip.Indices[Index - 1], c = Strip.Indices[Index];
                    Decoded.Add(Rotation == 0 ? TriangleKey(a, b, c) : TriangleKey(c, b, a));
                }
                if (Decoded.Count != 0 && Decoded.All(x => Wanted.Contains(x)))
                {
                    Data.Strips.Add(Strip.Indices.Count);
                    Data.Indices.AddRange(Strip.Indices);
                    foreach (var Triangle in Decoded)
                    {
                        Remaining.Remove(Triangle);
                    }
                }
            }
            foreach (var Triangle in Remaining)
            {
                Data.Strips.Add(3);
                Data.Indices.Add(Triangle.Item1);
                Data.Indices.Add(Triangle.Item2);
                Data.Indices.Add(Triangle.Item3);
            }
            return Data;
        }

        public struct XboxMeshData
        {
            public List<PointData> Vertices;
            public List<int> Strips;
            public List<int> Indices; //Local to Vertices
            public int FaceCount;
        }

        public static bool IsDegenerate(int Index1, int Index2, int Index3)
        {
            return Index1 == Index2 || Index2 == Index3 || Index1 == Index3;
        }

        public static Faces CreateFaces(int Index, List<int> Indexs, VertexData vertexData, int roatation)
        {
            Faces face = new Faces();
            int Index1 = 0;
            int Index2 = 0;
            int Index3 = 0;
            //Fixes the Rotation For Exporting
            //1-Clockwise
            //0-Counter Clocwise
            if (roatation == 1)
            {
                Index1 = Index;
                Index2 = Index - 1;
                Index3 = Index - 2;
            }
            if (roatation == 0)
            {
                Index1 = Index - 2;
                Index2 = Index - 1;
                Index3 = Index;
            }

            //Positions into the shared vertex buffer
            Index1 = Indexs[Index1];
            Index2 = Indexs[Index2];
            Index3 = Indexs[Index3];

            var Point1 = vertexData.pointDatas[Index1];
            var Point2 = vertexData.pointDatas[Index2];
            var Point3 = vertexData.pointDatas[Index3];

            face.V1 = Point1.vector3s;
            face.V2 = Point2.vector3s;
            face.V3 = Point3.vector3s;

            face.V1Pos = Index1;
            face.V2Pos = Index2;
            face.V3Pos = Index3;

            face.UV1 = Point1.uvs;
            face.UV2 = Point2.uvs;
            face.UV3 = Point3.uvs;

            face.UV1Pos = Index1;
            face.UV2Pos = Index2;
            face.UV3Pos = Index3;

            face.Normal1 = Point1.normals;
            face.Normal2 = Point2.normals;
            face.Normal3 = Point3.normals;

            face.Normal1Pos = Index1;
            face.Normal2Pos = Index2;
            face.Normal3Pos = Index3;

            face.tripstriped = true;

            return face;
        }
    }

    public struct Mesh
    {
        public List<Faces> meshFaces;
    }
    public struct Faces
    {
        public Vector3 V1;
        public Vector3 V2;
        public Vector3 V3;

        public int V1Pos;
        public int V2Pos;
        public int V3Pos;

        public Vector2 UV1;
        public Vector2 UV2;
        public Vector2 UV3;

        public int UV1Pos;
        public int UV2Pos;
        public int UV3Pos;

        public Vector3 Normal1;
        public Vector3 Normal2;
        public Vector3 Normal3;

        public int Normal1Pos;
        public int Normal2Pos;
        public int Normal3Pos;

        public bool tripstriped;
    }
}
