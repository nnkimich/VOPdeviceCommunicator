using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace E1000Communicator
{
    public class Limits
    {
        public int uIdleTemp = 700;
        public int dIdleTemp = 150;
        public int uEntryTemp = 750;
        public int dEntryTemp = 200;
        public int uDry2Temp = 800;
        public int dDr2Temp = 300;
        public int uFire1Temp = 800;
        public int dFire1Temp = 300;
        public int uFire2Temp = 800;
        public int dFire2Temp = 300;
        public int uCool1Temp = 800;
        public int dCool1Temp = 300;
        public int uVacRunTemp = 1250;
        public int dVacRunTemp = 0;
        public int uVacStopTemp = 1250;
        public int dVacStopTemp = 0;
        public int uVacLevel = 971;
        public int dVVacLevel = 100;

        public int uTime = 3599;
        public int dTime = 0;
        public int uRate = 200;
        public int dRate = 30;
        public int uPressRate = 22;
        public int dPressRate = 20;
        public int uStopSpeed = 1000;
        public int dStopSpeed = 0;
        public Limits(UserProgramItem u)
        {
            uIdleTemp = 700;
            dIdleTemp = 150;
            if (uIdleTemp > (u.entryTemp - 20)) uIdleTemp = u.entryTemp - 20;

            uEntryTemp = u.dry2Temp - 20;
            dEntryTemp = u.idleTemp + 25;
            if (uEntryTemp > 750) uEntryTemp = 750;
            if (dEntryTemp < 325) dEntryTemp = 325;

            uDry2Temp = (u.fire1Temp) - 20;
            dDr2Temp = u.entryTemp + 20;

            uFire1Temp = u.fire2Temp - 20;
            dFire1Temp = (u.dry2Temp) + 20;

            uFire2Temp = 1200;
            dFire2Temp = (u.fire1Temp) + 20;

            uCool1Temp = u.fire2Temp - 20;
            dCool1Temp = u.entryTemp + 20;
        }
            
    }
}
