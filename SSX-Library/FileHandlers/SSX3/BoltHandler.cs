using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSXLibrary.Internal.Utilities;

namespace SSXLibrary.FileHandlers
{
    public class BoltHandler
    {
        public bool GCFile = false;

        int unknown; //Store items?
        int ItemEntryAmmount; //Possibly Textures?
        public List<Character> characters = new List<Character>();
        int ammount2;
        int ammount3;
        int ammount4;
        int StringListLength; // Matches The Used Portion of the List
        public List<string> StringList = new List<string>();
        public List<int> StringPos = new List<int>();
        public void load(string path)
        {
            using (Stream stream = File.Open(path, FileMode.Open))
            {
                characters = new List<Character>();

                unknown = StreamUtil.ReadUInt32(stream);

                if (unknown != 910)
                {
                    GCFile = true;
                    stream.Position = 0;
                    unknown = StreamUtil.ReadUInt32(stream, GCFile);
                }


                //4829
                ItemEntryAmmount = StreamUtil.ReadUInt32(stream, GCFile);

                for (int i = 0; i < ItemEntryAmmount; i++)
                {
                    //Read 56 bytes
                    ItemEntries temp1 = new ItemEntries();
                    temp1.CharacterID = stream.ReadByte(); //1
                    temp1.unkownInt1 = StreamUtil.ReadInt8(stream); //2 //Parent Model ID?
                    temp1.UnlockCondition = stream.ReadByte(); //3
                    temp1.TextureType = StreamUtil.ReadInt8(stream); //4 //Texture ID
                    temp1.BoltID = StreamUtil.ReadInt16(stream, GCFile);
                    temp1.ParentBoltID = StreamUtil.ReadInt16(stream, GCFile);

                    if(!GCFile)
                    {
                        temp1.category = StreamUtil.ReadInt8(stream); //9
                        temp1.buyable = stream.ReadByte() == 0; //10

                        temp1.menuOrder = stream.ReadByte(); //11
                        temp1.unkownInt5 = stream.ReadByte(); //12
                    }
                    else
                    {
                        temp1.buyable = stream.ReadByte() == 0; //10
                        temp1.category = StreamUtil.ReadInt8(stream); //9

                        temp1.unkownInt5 = stream.ReadByte(); //12
                        temp1.menuOrder = stream.ReadByte(); //11
                    }
                    
                    temp1.ItemLimitWeight = StreamUtil.ReadInt16(stream, GCFile); //13-14
                    temp1.Cost = StreamUtil.ReadInt16(stream, GCFile); //15-16
                    temp1.PartSlot = StreamUtil.ReadInt8(stream); ; //17
                    temp1.SpecialID = StreamUtil.ReadInt8(stream); //18
                    temp1.SpecialID2 = StreamUtil.ReadInt8(stream); //19
                    temp1.SpecialID3 = StreamUtil.ReadInt8(stream); //20

                    temp1.NameOffset = StreamUtil.ReadUInt32(stream, GCFile);
                    temp1.ModelHighOffset = StreamUtil.ReadUInt32(stream, GCFile);
                    temp1.ModelMediumOffset = StreamUtil.ReadUInt32(stream, GCFile);
                    temp1.ModelLowOffset = StreamUtil.ReadUInt32(stream, GCFile);
                    temp1.ModelShadowOffset = StreamUtil.ReadUInt32(stream, GCFile);
                    temp1.ModelPathOffset = StreamUtil.ReadUInt32(stream, GCFile);
                    temp1.TexturePathOffset = StreamUtil.ReadUInt32(stream, GCFile);
                    temp1.SmallIconOffset = StreamUtil.ReadUInt32(stream, GCFile);

                    temp1.Flags = StreamUtil.ReadUInt32(stream, GCFile);
                    
                    if(characters.Count-1 != temp1.CharacterID)
                    {
                        Character tempSlot = new Character();
                        tempSlot.entries = new List<ItemEntries>();
                        tempSlot.equipLinks = new List<EquipLink>();
                        tempSlot.defaultOutfits = new List<DefaultOutfit>();
                        tempSlot.nisModelPairs = new List<NisModelPair>();
                        tempSlot.entries.Add(temp1);
                        characters.Add(tempSlot);
                    }
                    else
                    {
                        var tempSlot = characters[temp1.CharacterID];
                        tempSlot.entries.Add(temp1);
                        characters[temp1.CharacterID] = tempSlot;
                    }
                }

                //7327
                ammount2 = StreamUtil.ReadUInt32(stream, GCFile);

                for (int i = 0; i < ammount2; i++)
                {
                    //Read 12 bytes
                    EquipLink temp2 = new EquipLink();
                    temp2.CharacterID = stream.ReadByte();
                    temp2.OnEquip = stream.ReadByte();
                    temp2.BoltID = StreamUtil.ReadInt16(stream, GCFile);
                    temp2.UnkownInt2 = stream.ReadByte();

                    temp2.ConditionEquipped = stream.ReadByte();
                    temp2.ConditionBoltID = StreamUtil.ReadInt16(stream, GCFile);
                    temp2.UnkownInt5 = stream.ReadByte();
                    temp2.TargetEquipped = stream.ReadByte();
                    temp2.TargetBoltID = StreamUtil.ReadInt16(stream, GCFile);


                    var tempSlot = characters[temp2.CharacterID];
                    tempSlot.equipLinks.Add(temp2);
                    characters[temp2.CharacterID] = tempSlot;

                }

                //152
                ammount3 = StreamUtil.ReadUInt32(stream, GCFile);

                for (int i = 0; i < ammount3; i++)
                {
                    //Read 8 bytes
                    NisModelPair temp3 = new NisModelPair();
                    temp3.CharID = StreamUtil.ReadInt32(stream);
                    temp3.NisBoltID = StreamUtil.ReadInt16(stream, GCFile);
                    temp3.RaceBoltID = StreamUtil.ReadInt16(stream, GCFile);
                    //NisModelPair.Add(temp3);

                    var tempSlot = characters[temp3.CharID];
                    tempSlot.nisModelPairs.Add(temp3);
                    characters[temp3.CharID] = tempSlot;
                }

                //88
                ammount4 = StreamUtil.ReadUInt32(stream, GCFile);

                for (int i = 0; i < ammount4; i++)
                {
                    //Read 8 Bytes
                    DefaultOutfit temp4 = new DefaultOutfit();
                    temp4.CharID = StreamUtil.ReadInt32(stream);
                    temp4.ClassID = StreamUtil.ReadInt16(stream, GCFile);
                    temp4.BoltID = StreamUtil.ReadInt16(stream, GCFile);

                    var tempSlot = characters[temp4.CharID];
                    tempSlot.defaultOutfits.Add(temp4);
                    characters[temp4.CharID] = tempSlot;
                }

                //181173
                StringListLength = StreamUtil.ReadUInt32(stream, GCFile);
                long startpos = stream.Position;

                while (stream.Position < stream.Length - 1)
                {
                    int pos = (int)(stream.Position - startpos+1);
                    string tempstring = StreamUtil.ReadNullEndString(stream);
                    StringList.Add(tempstring);
                    StringPos.Add(pos);
                }

                //Grab strings based on offsets
                for (int i = 0; i < characters.Count; i++)
                {
                    var tempChar = characters[i];
                    for (int a = 0; a < tempChar.entries.Count; a++)
                    {
                        var temp5 = tempChar.entries[a];
                        if (StringPos.IndexOf(temp5.NameOffset) != -1)
                        {
                            temp5.Name = StringList[StringPos.IndexOf(temp5.NameOffset)];
                        }
                        if (StringPos.IndexOf(temp5.ModelHighOffset) != -1)
                        {
                            temp5.ModelHigh = StringList[StringPos.IndexOf(temp5.ModelHighOffset)];
                        }
                        if (StringPos.IndexOf(temp5.ModelMediumOffset) != -1)
                        {
                            temp5.ModelMedium = StringList[StringPos.IndexOf(temp5.ModelMediumOffset)];
                        }
                        if (StringPos.IndexOf(temp5.ModelLowOffset) != -1)
                        {
                            temp5.ModelLow = StringList[StringPos.IndexOf(temp5.ModelLowOffset)];
                        }
                        if (StringPos.IndexOf(temp5.ModelShadowOffset) != -1)
                        {
                            temp5.ModelShadow = StringList[StringPos.IndexOf(temp5.ModelShadowOffset)];
                        }
                        if (StringPos.IndexOf(temp5.ModelPathOffset) != -1)
                        {
                            temp5.ModelPath = StringList[StringPos.IndexOf(temp5.ModelPathOffset)];
                        }
                        if (StringPos.IndexOf(temp5.TexturePathOffset) != -1)
                        {
                            temp5.TexturePath = StringList[StringPos.IndexOf(temp5.TexturePathOffset)];
                        }
                        if (StringPos.IndexOf(temp5.SmallIconOffset) != -1)
                        {
                            temp5.SmallIcon = StringList[StringPos.IndexOf(temp5.SmallIconOffset)];
                        }
                        tempChar.entries[a] = temp5;
                    }
                    //tempChar.entries.Sort((s1, s2) => s1.BoltID.CompareTo(s2.BoltID));
                    characters[i] = tempChar;
                }

                stream.Dispose();
                stream.Close();
            }
        }

        //public void Test()
        //{
        //    for (int i = 0; i < unkown1.Count; i++)
        //    {
        //        var temp = unkown1[i];

        //        //temp.unkown1[27] = 0x01;

        //        unkown1[i] = temp;
        //    }
        //}

        public void Save(string path)
        {
            Stream stream = new MemoryStream();
            Stream streamString = new MemoryStream();

            StreamUtil.WriteInt32(stream, unknown, GCFile);
            int ListCount = 0;

            for (int i = 0; i < characters.Count; i++)
            {
                for (int a = 0; a < characters[i].entries.Count; a++)
                {
                    ListCount++;
                }
            }

            StreamUtil.WriteInt32(stream, ListCount, GCFile);

            StringList = new List<string>();
            StringPos = new List<int>();

            for (int i = 0; i < characters.Count; i++)
            {
                var TempCharEntry = characters[i];
                for (int a = 0; a < TempCharEntry.entries.Count; a++)
                {
                    var TempEntry = TempCharEntry.entries[a];
                    stream.WriteByte((byte)TempEntry.CharacterID);
                    stream.WriteByte((byte)TempEntry.unkownInt1);
                    stream.WriteByte((byte)TempEntry.UnlockCondition);
                    stream.WriteByte((byte)TempEntry.TextureType);

                    StreamUtil.WriteInt16(stream, TempEntry.BoltID, GCFile);
                    StreamUtil.WriteInt16(stream, TempEntry.ParentBoltID, GCFile);

                    if (!GCFile)
                    {
                        StreamUtil.WriteUInt8(stream, (byte)TempEntry.category);
                        stream.WriteByte((byte)(TempEntry.buyable ? 0 : 255));
                        stream.WriteByte((byte)TempEntry.menuOrder);
                        stream.WriteByte((byte)TempEntry.unkownInt5);
                    }
                    else
                    {
                        stream.WriteByte((byte)(TempEntry.buyable ? 0 : 255));
                        StreamUtil.WriteUInt8(stream, (byte)TempEntry.category);
                        stream.WriteByte((byte)TempEntry.unkownInt5);
                        stream.WriteByte((byte)TempEntry.menuOrder);
                    }

                    StreamUtil.WriteInt16(stream, TempEntry.ItemLimitWeight, GCFile);
                    StreamUtil.WriteInt16(stream, TempEntry.Cost, GCFile);

                    stream.WriteByte((byte)TempEntry.PartSlot);
                    stream.WriteByte((byte)TempEntry.SpecialID);
                    stream.WriteByte((byte)TempEntry.SpecialID2);
                    stream.WriteByte((byte)TempEntry.SpecialID3);

                    WriteStringList(stream, streamString, TempEntry.Name);
                    WriteStringList(stream, streamString, TempEntry.ModelHigh);
                    WriteStringList(stream, streamString, TempEntry.ModelMedium);
                    WriteStringList(stream, streamString, TempEntry.ModelLow);
                    WriteStringList(stream, streamString, TempEntry.ModelShadow);
                    WriteStringList(stream, streamString, TempEntry.ModelPath);
                    WriteStringList(stream, streamString, TempEntry.TexturePath);
                    WriteStringList(stream, streamString, TempEntry.SmallIcon);

                    StreamUtil.WriteInt32(stream, TempEntry.Flags, GCFile);
                }
            }

            ListCount = 0;

            for (int i = 0; i < characters.Count; i++)
            {
                for (int a = 0; a < characters[i].equipLinks.Count; a++)
                {
                    ListCount++;
                }
            }

            StreamUtil.WriteInt32(stream, ListCount, GCFile);
            for (int j = 0; j < characters.Count; j++)
            {
                var TempCharEntry = characters[j];

                for (int i = 0; i < TempCharEntry.equipLinks.Count; i++)
                {
                    var TempEntry = TempCharEntry.equipLinks[i];

                    stream.WriteByte((byte)TempEntry.CharacterID);
                    stream.WriteByte((byte)TempEntry.OnEquip);
                    StreamUtil.WriteInt16(stream, TempEntry.BoltID, GCFile);
                    stream.WriteByte((byte)TempEntry.UnkownInt2);
                    stream.WriteByte((byte)TempEntry.ConditionEquipped);
                    StreamUtil.WriteInt16(stream, TempEntry.ConditionBoltID, GCFile);
                    stream.WriteByte((byte)TempEntry.UnkownInt5);
                    stream.WriteByte((byte)TempEntry.TargetEquipped);
                    StreamUtil.WriteInt16(stream, TempEntry.TargetBoltID, GCFile);
                }
            }

            ListCount = 0;

            for (int i = 0; i < characters.Count; i++)
            {
                for (int a = 0; a < characters[i].nisModelPairs.Count; a++)
                {
                    ListCount++;
                }
            }

            StreamUtil.WriteInt32(stream, ListCount, GCFile);

            for (int j = 0; j < characters.Count; j++)
            {
                var TempCharEntry = characters[j];

                for (int i = 0; i < TempCharEntry.nisModelPairs.Count; i++)
                {
                    var TempEntry = TempCharEntry.nisModelPairs[i];

                    StreamUtil.WriteInt32(stream, TempEntry.CharID);
                    StreamUtil.WriteInt16(stream, TempEntry.NisBoltID, GCFile);
                    StreamUtil.WriteInt16(stream, TempEntry.RaceBoltID, GCFile);
                }
            }

            ListCount = 0;

            for (int i = 0; i < characters.Count; i++)
            {
                for (int a = 0; a < characters[i].defaultOutfits.Count; a++)
                {
                    ListCount++;
                }
            }

            StreamUtil.WriteInt32(stream, ListCount, GCFile);

            for (int j = 0; j < characters.Count; j++)
            {
                var TempCharEntry = characters[j];

                for (int i = 0; i < TempCharEntry.defaultOutfits.Count; i++)
                {
                    var TempEntry = TempCharEntry.defaultOutfits[i];

                    StreamUtil.WriteInt32(stream, TempEntry.CharID);
                    StreamUtil.WriteInt16(stream, TempEntry.ClassID, GCFile);
                    StreamUtil.WriteInt16(stream, TempEntry.BoltID, GCFile);
                }
            }

            StreamUtil.WriteInt32(stream, (int)streamString.Position, GCFile);

            streamString.Position = 0;
            byte[] bytes = new byte[streamString.Length];
            streamString.Read(bytes, 0, bytes.Length);
            StreamUtil.WriteBytes(stream, bytes);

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

        public void WriteStringList(Stream stream, Stream stream1, string StringTest)
        {
            int offset = 0;
            if (StringTest != "" && StringTest != null)
            {
                if (StringList.IndexOf(StringTest) != -1)
                {
                    offset = StringPos[StringList.IndexOf(StringTest)];
                }
                else
                {
                    offset = (int)stream1.Position + 1;
                    StringPos.Add(offset);
                    StringList.Add(StringTest);
                    StreamUtil.WriteNullString(stream1, StringTest);
                }
            }
            StreamUtil.WriteInt32(stream, offset, GCFile);
        }

        public int GetItemIndex(int CharID, int ID)
        {
            for (int i = 0; i < characters[CharID].entries.Count; i++)
            {
                if (characters[CharID].entries[i].BoltID==ID)
                {
                    return i;
                }
            }
            return -1;
        }

        public bool ItemParentIDValid(int Char, int ID, int NewParentID)
        {
            var CharEntry = characters[Char];

            int EntryIndex = GetItemIndex(Char, NewParentID);

            if(ID==NewParentID)
            {
                return false;
            }

            if(EntryIndex!=-1)
            {
                return CheckItemChildLoop(Char, ID, CharEntry.entries[EntryIndex].ParentBoltID);
            }

            return true;
        }

        private bool CheckItemChildLoop(int Char, int BoltID, int CheckChildID)
        {
            var CharEntry = characters[Char];
            int EntryIndex = GetItemIndex(Char, CheckChildID);

            if (BoltID == CheckChildID)
            {
                return false;
            }
            if (EntryIndex != -1)
            {
                return CheckItemChildLoop(Char, BoltID, CharEntry.entries[EntryIndex].ParentBoltID);
            }

            return true;
        }

    }

    public struct Character
    {
        public List<ItemEntries> entries;
        public List<EquipLink> equipLinks;
        public List<DefaultOutfit> defaultOutfits;
        public List<NisModelPair> nisModelPairs;
    }

    public struct ItemEntries
    {
        public int CharacterID;
        public int unkownInt1; //Category Mesh ID?
        public int UnlockCondition;
        public int TextureType;
        //0-Suit,1-Head,2-alph,3-Boot,4-Board,5-extback,6-exthead/top?,
        public int BoltID;
        public int ParentBoltID;
        public int category;
        public bool buyable;
        public int menuOrder;
        public int unkownInt5; //UI Menu Type?
        public int ItemLimitWeight;
        public int Cost;
        public int PartSlot;

        public int SpecialID;
        public int SpecialID2;
        public int SpecialID3;

        public int NameOffset;
        public string Name;
        public int ModelHighOffset;
        public string ModelHigh;
        public int ModelMediumOffset;
        public string ModelMedium;
        public int ModelLowOffset;
        public string ModelLow;
        public int ModelShadowOffset;
        public string ModelShadow;
        public int ModelPathOffset;
        public string ModelPath;
        public int TexturePathOffset;
        public string TexturePath;
        public int SmallIconOffset;
        public string SmallIcon;

        public int Flags;
    }

    public struct EquipLink
    {
        public int CharacterID;
        public int OnEquip;
        public int BoltID;
        public int UnkownInt2;
        public int ConditionEquipped;
        public int ConditionBoltID;
        public int UnkownInt5;
        public int TargetEquipped;
        public int TargetBoltID;
    }

    public struct NisModelPair
    {
        public int CharID;
        public int NisBoltID;
        public int RaceBoltID;
    }

    public struct DefaultOutfit
    {
        public int CharID;
        public int ClassID;
        public int BoltID;
    }
}
