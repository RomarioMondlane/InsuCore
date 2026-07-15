namespace InsuCore.Domain.Entities
{
    public class AppConfiguration
    {

        public int Id { get; set; }
        public string Key { get; set; }

        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string Version { get; set; }


    }
}
