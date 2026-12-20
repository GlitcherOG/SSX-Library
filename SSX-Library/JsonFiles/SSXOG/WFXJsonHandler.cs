using Newtonsoft.Json;
using SSXLibrary.FileHandlers.LevelFiles.OGPS2;
using System.Collections.Generic;
using System.IO;

namespace SSXLibrary.JsonFiles.SSXOG
{
    //The .wfx effect data. The effect records use WFXHandler's types as they are, so whatever the reader knows ends up here
    public class WFXJsonHandler
    {
        public float U0;
        public float U1;

        public List<WFXHandler.EffectSlot> EffectSlots = new List<WFXHandler.EffectSlot>();
        public List<EffectHeaderJson> EffectHeaders = new List<EffectHeaderJson>();
        public List<UStruct1Json> UStruct1s = new List<UStruct1Json>();

        public void CreateJson(string path, bool Inline = false)
        {
            var TempFormating = Formatting.None;
            if (Inline)
            {
                TempFormating = Formatting.Indented;
            }

            var serializer = JsonConvert.SerializeObject(this, TempFormating, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });
            File.WriteAllText(path, serializer);
        }

        public static WFXJsonHandler Load(string path)
        {
            string paths = path;
            if (File.Exists(paths))
            {
                var stream = File.ReadAllText(paths);
                var container = JsonConvert.DeserializeObject<WFXJsonHandler>(stream);
                return container;
            }
            else
            {
                return new WFXJsonHandler();
            }
        }

        public struct EffectHeaderJson
        {
            public List<WFXHandler.Effect> Effects;
        }

        public struct UStruct1Json
        {
            public List<WFXHandler.UStruct3> UStruct3s;
        }
    }
}
