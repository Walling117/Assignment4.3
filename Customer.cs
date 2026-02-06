using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment4._3
{
    internal class Customer
    {
        public enum Charge
        {
            
        }
        public Customer(long IDNO, string Name, double UnitConsumed)
        {
            this.IDNDO = IDNO;
            this.Name = Name;
            this.UnitConsumed = UnitConsumed;



            if (UnitConsumed < 200)
            {
                AmountCharges = UnitConsumed * 1.20;
                chargeUnit = "@1.20";
            }
            else if (UnitConsumed < 400)
            {
                AmountCharges = UnitConsumed * 1.50;
                chargeUnit = "@1.50";

            }
            else if (UnitConsumed < 600)
            {
                AmountCharges = UnitConsumed * 1.80;
                chargeUnit = "@1.80";

            }
            else
            {
                AmountCharges = UnitConsumed * 2.00;
                chargeUnit = "@2.00";

            }


            if (AmountCharges > 400)
                SurchargePenality = AmountCharges * .15;
            else
                SurchargePenality = 0;

            NetAmount = AmountCharges + SurchargePenality;
            
        }
        public long IDNDO {  get; set; }
        public string Name { get; set; }
        public double UnitConsumed { get; set; }
        public string chargeUnit { get; set; }
        
        public double AmountCharges { get; set; }
        public  double SurchargePenality { get; set; }
        public double NetAmount {  get; set; }

        public override  string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"Customer IDNO: {IDNDO}\nCustomer Name: {Name}\nUnits consumed: {UnitConsumed}\nAmount Charges: {chargeUnit}$ per unit: {AmountCharges}");
            sb.Append( $"\nSurcharge: {SurchargePenality}\nNet Amount Paid by the customer: {NetAmount}");

            return sb.ToString();   
        }
    }
}
