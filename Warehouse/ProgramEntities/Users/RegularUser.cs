using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseProgram.ProgramEntities.Users
{
    public class RegularUser : User
    {
        public async override Task<User>UserAction()
        {
            throw new NotImplementedException();
        }
    }
}
