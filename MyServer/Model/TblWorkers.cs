using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TblWorkers:BaseEntity
    {
        public string  WorkerId { get; set; }
        public string WorkerFirstName { get; set; }
        public string WorkerLastName { get; set; }
        public DateTime WorkerAge { get; set; }
        public string WorkerAddress { get; set; }

        public override string[] GetKeyFields()
        {
            return new string[] { "WorkerId" };
        }

        public override string GetTableName()
        {
            return "TblWorkers";
        }
    }
}
