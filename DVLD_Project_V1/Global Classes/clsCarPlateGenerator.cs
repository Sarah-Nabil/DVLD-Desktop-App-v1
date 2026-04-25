using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Project_V1.Global_Classes
{
    public class clsCarPlateGenerator
    {
      
        private HashSet<string> generatedPlates=new HashSet<string>();

        private Random random = new Random();


        public string GenerateCarPlate()
        {
            string plate;
            do
            {
               int numberPart = random.Next(1000, 10000);     // Generates 4 numbers between 1000 and 9999
               string letterPart = GenerateRandomLetters(3); // Generates 3 random letters 
                
               plate = $"{letterPart}  {numberPart}"; 

            } while (generatedPlates.Contains(plate));


            generatedPlates.Add(plate);

            return plate;
        }



        private string GenerateRandomLetters(int Count)
        {
            //  const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string chars = "أبجدهوزحطيكلمنسعفصقرشتثخذضظغ";

            List<char> letters = new List<char>();

            for (int i = 0; i < Count; i++)
            {
                int Index = random.Next(chars.Length);
                letters.Add(chars[Index]);
            }

            return  string.Join(" ", letters);

        }





















        }
}
