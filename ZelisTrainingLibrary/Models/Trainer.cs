using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZelisTrainingLibrary.Models
{
    public class Trainer
    {
        public int TrainerId { get; set; }
        public string TrainerName { get; set; }


        public char Type { get; set; }

        public string TrainerEmail { get; set; }
        public string Phone { get; set; }
    }
}
