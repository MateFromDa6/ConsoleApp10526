using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class FileManager
    {
        public static List<movi> filePath(string filename)
        {
            List<movi> movie = new();
            try
            {
                string[] temp = File.ReadAllLines(filename);
                foreach (var line in temp)
                {
                    if (line.Split(";").Length > 5) 
                    {
                        movie.Add(new movi(temp));
                    }
                      
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return movie;

        }
        
    }
}
