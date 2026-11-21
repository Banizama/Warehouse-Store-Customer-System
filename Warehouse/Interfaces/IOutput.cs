using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseProgram.Interfaces
{
    public interface IOutput
    {
        public void WriteLine(string message);

        public void Write(string message);

        public void Clear();

        public string? Input();

    }
}
