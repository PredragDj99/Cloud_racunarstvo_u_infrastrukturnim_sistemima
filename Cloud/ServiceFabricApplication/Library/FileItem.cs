using System.Runtime.Serialization;

namespace Library
{
    [DataContract]
    public class FileItem
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Path { get; set; }
        public FileItem(string name, string path)
        {
            Name = name;
            Path = path;
        }

        public FileItem() { }

    }
}
