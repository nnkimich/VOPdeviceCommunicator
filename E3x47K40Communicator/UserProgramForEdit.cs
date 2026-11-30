using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace E3000Communicator
{
    public class UserProgramForEdit
    {
        public UserProgramItem upi;
        public Limits lim;
        public UserProgramForEdit(UserProgramItem u)
        {
            this.upi = UserProgramItem.clone(u);
            this.upi.checkForErrors();
            this.lim = new Limits(this.upi);
        }
    }
}
