using System;
namespace ncopy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var source = @"C:\Users\gia huy\Documents\testfile\testfile.txt";
            var destination = @"C:\Users\gia huy\Documents\testfile\testfile_copy.txt";
            var buffer =new byte[1024];
            
            using var instream = File.OpenRead(source);
            using var outstream = File.OpenWrite(destination);
            
            int n= instream.Read(buffer,0,buffer.Length);
            while (n > 0)
            {
                Console.WriteLine(n.ToString());

                outstream.Write(buffer, 0, n);
                
                n = instream.Read(buffer, 0, buffer.Length);
            }
        
        }
    }
}
