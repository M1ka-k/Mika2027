using System;
using System.Collections.Generic;
using System.Text;

namespace Mika2027.Models
{
    public class SharedProject : Project
    {
        public string Creator {  get; set; }
        public Project project{  get; set; }
        public int Difficulty { get; set; }//1-5 (1 the easiest, 5 the hardest)

    }
}
