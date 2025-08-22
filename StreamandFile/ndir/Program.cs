using System;
namespace ndir
{
    class Program
    {
        static void Main(string[] args)

        {
           var path = "C:\\";
            var dir = new System.IO.DirectoryInfo(path);
            var directories = dir.GetDirectories();
            foreach (var d in directories)
            {
                Console.WriteLine($"{d.LastWriteTime.ToString("MM/dd/yyyy")} {d.LastWriteTime.ToString("HH:mm")}    <DIR>    {d.Name}");
            }
            var files = dir.GetFiles();
            foreach (var f in files)
            {
                Console.WriteLine($"{f.LastWriteTime.ToString("MM/dd/yyyy")} {f.LastWriteTime.ToString("HH:mm")}   {f.Length:#,###}    {f.Name}");
            }

        }
    }
}
