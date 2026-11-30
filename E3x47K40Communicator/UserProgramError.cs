using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace E3000Communicator
{
     [Serializable()]
    public class UserProgramError
    {
        public int ID = -1;
        public string discription = "";
        public UserProgramError(int id, string text)
        {
            this.discription = text;
            this.ID = id;

        }

    }
}
