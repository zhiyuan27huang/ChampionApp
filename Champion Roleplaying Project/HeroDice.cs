using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Champion_Roleplaying_Project
{
    public class HeroDice
    {
        private static Random random = new Random();
        public struct DamageResult
        {
            public int Body;
            public int Stun;
            public int Knockback1D; 
            public int Knockback2D;
            public int Knockback3D;
        }
        //the output will be this struct.
        // New input format: aa[/][+bb][Scc]D where D is 'N' or 'K'
        // Examples:
        //10N ->10d6 Normal Damage
        //3/K ->31/2 d6 Killing Damage
        //2+1S2K ->2d6+1 Killing Damage with a1d6+2 stun multiplier
        public DamageResult Roll(string command)//this is the main function to call
        {
            string cmd = command.ToUpper().Trim();
            // New format: digits, optional '/', optional +number, optional Snumber, then N or K
            Match match = Regex.Match(cmd, @"^(\d+)(/)?(\+\d+)?(S\d+)?([NK])$");
            if (!match.Success)
            {
                throw new ArgumentException("Invalid command format.");
            }

            int fullDice = int.Parse(match.Groups[1].Value);
            bool halfDie = match.Groups[2].Success;
            int plusMod =0;
            if (match.Groups[3].Success)
            {
                plusMod = int.Parse(match.Groups[3].Value.Substring(1)); // skip '+'
            }
            int stunMod =0;
            if (match.Groups[4].Success)
            {
                stunMod = int.Parse(match.Groups[4].Value.Substring(1)); // skip 'S'
            }
            char type = match.Groups[5].Value[0];

            if (type == 'N')
            {
                return CalculateNormal(fullDice, halfDie, plusMod);
            }
            else // 'K'
            {
                return CalculateKilling(fullDice, halfDie, plusMod, stunMod);
            }
        }

        private DamageResult CalculateNormal(int fullDiceAmount, bool needsHalfDie, int plusMod)
        {
            const int sides =6; // fixed d6
            List<int> allRolls = new List<int>();
            int totalStun =0;
            int totalBody =0;
            //Roll full dice
            for (int i =0; i < fullDiceAmount; i++)
            {
                int roll = random.Next(1, sides +1);
                allRolls.Add(roll);
                totalStun += roll;
                if (roll ==1)
                {
                    totalBody +=0;
                }
                else if (roll ==6) //if it's a6 on a d6
                {
                    totalBody = totalBody +2;
                }
                else // if it's 2,3,4,5
                {
                    totalBody = totalBody +1;
                }
            }
            //now handle the half-die if there is any
            int halfDieValue =0;
            if (needsHalfDie)
            {
                halfDieValue = random.Next(1, (sides /2) +1); //1..3 for d6 half
                totalStun = totalStun + halfDieValue;
                //half-die Body:1=0,2-3=1
                if (halfDieValue >1)
                {
                    totalBody +=1;
                }
            }

            // apply plus modifier to Body (adds to total damage)
            totalBody += plusMod;

            DamageResult result = new DamageResult();
            result.Body = totalBody;
            result.Stun = totalStun;
            int roll0 = random.Next(1,7);
            result.Knockback1D = totalBody - roll0;
            result.Knockback2D = totalBody - roll0;
            result.Knockback3D = totalBody - roll0;
            int roll1 = random.Next(1,7);
            result.Knockback2D -= roll1;
            result.Knockback3D -= roll1;
            int roll2 = random.Next(1,7);
            result.Knockback3D -= roll2;
            if (result.Knockback1D <0) result.Knockback1D =0;
            if (result.Knockback2D <0) result.Knockback2D =0;
            if (result.Knockback3D <0) result.Knockback3D =0;
            return result;
        }
        private DamageResult CalculateKilling(int fullDiceAmount, bool needsHalfDie, int plusMod, int stunMod)
        {
            const int sides =6; // fixed d6
            List<int> allRolls = new List<int>();
            int totalBody =0;
            for (int i =0; i < fullDiceAmount; i++)
            {
                int roll = random.Next(1, sides +1);
                allRolls.Add(roll);
                totalBody += roll; // total body is the total sum of the dice for killing
            }

            //now handle the half-die if there is any
            int halfDieValue =0;
            if (needsHalfDie)
            {
                halfDieValue = random.Next(1, (sides /2) +1);
                totalBody += halfDieValue;
            }

            // apply plus modifier to Body
            totalBody += plusMod;

            // Calculate the Stun
            // base stun multiplier is1d6 for killing attacks, plus any S modifier
            int randomMultiplier = random.Next(1,7); //1d6
            int finalMultiplier = randomMultiplier + stunMod;
            int totalStun = totalBody * finalMultiplier;

            DamageResult result = new DamageResult();
            result.Body = totalBody;
            result.Stun = totalStun;
            int roll0 = random.Next(1, 7);
            result.Knockback1D = totalBody - roll0;
            result.Knockback2D = totalBody - roll0;
            result.Knockback3D = totalBody - roll0;
            int roll1 = random.Next(1, 7);
            result.Knockback2D -= roll1;
            result.Knockback3D -= roll1;
            int roll2 = random.Next(1, 7);
            result.Knockback3D -= roll2;
            if (result.Knockback1D < 0) result.Knockback1D = 0;
            if (result.Knockback2D < 0) result.Knockback2D = 0;
            if (result.Knockback3D < 0) result.Knockback3D = 0;
            return result;
        }
    }
}
