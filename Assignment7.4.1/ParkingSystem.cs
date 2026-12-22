using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment7._4._1
{
    public class ParkingSystem
    {
        private int[] slots;

        public ParkingSystem(int big, int medium, int small)
        {
            // 0 = a place holder
            //                      1      2      3
            slots = new int[] { 0, big, medium, small };
        }

        public bool addCar(int carType)
        {
            if (slots[carType] == 0)
            {
                return false;
            }
            slots[carType]--;
            return true;
        }
    }
}
