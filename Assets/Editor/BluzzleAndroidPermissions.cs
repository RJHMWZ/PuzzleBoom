#if UNITY_ANDROID
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UnityEditor.Android;

namespace Bluzzle.EditorTools
{
    public sealed class BluzzleAndroidPermissions : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder=>10;
        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string manifest=Path.Combine(path,"src/main/AndroidManifest.xml");
            var document=XDocument.Load(manifest);XNamespace android="http://schemas.android.com/apk/res/android";
            if(!document.Root.Elements("uses-permission").Any(e=>(string)e.Attribute(android+"name")=="android.permission.VIBRATE"))
                document.Root.AddFirst(new XElement("uses-permission",new XAttribute(android+"name","android.permission.VIBRATE")));
            document.Save(manifest);
        }
    }
}
#endif
