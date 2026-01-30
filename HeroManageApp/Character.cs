using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeroManageApp
{
    public class Character
    {
        // Primary key for EF
        public int Id { get; set; }

        //this class should contain all the basic statistics of a character including
        //strength, dexterity, constitution, intelligence, wisdom, charisma, skills, abilities, health, mana, stamina, experience points,
        //all the stuff should be public
        public string Name { get; set; }
        public int STR { get; set; }
        public int DEX { get; set; }
        public int CON { get; set; }
        public int INT { get; set; }
        public int EGO { get; set; }
        public int PRE { get; set; }
        public int OCV { get; set; }
        public int DCV { get; set; }
        public int OMCV { get; set; }
        public int DMCV { get; set; }
        public int SPD { get; set; }
        public int PD { get; set; }
        public int ED { get; set; }
        public int REC { get; set; }
        public int END { get; set; }
        public int STUN { get; set; }
        public int BODY { get; set; }

        public string Power { get; set; }
        public string Perks { get; set; }
        public string Skill { get; set; }
        public string Talents { get; set; }
        public string Complication { get; set; }

        //public List<Power> powers = new List<Power>();
        //public List<Perks> perks = new List<Perks>();
        //public List<Skill> skills = new List<Skill>();
        //public List<Talents> talents = new List<Talents>();
        //public List<Complication> complications = new List<Complication>();

        public Character()
        {
            //default constructor
            this.Name = "default character";
            this.STR = 10;
            this.DEX = 10;
            this.CON = 10;
            this.INT = 10;
            this.EGO = 10;
            this.PRE = 10;
            this.OCV = 10;
            this.DCV = 10;
            this.OMCV = 10;
            this.DMCV = 10;
            this.SPD = 10;
            this.PD = 10;
            this.ED = 10;
            this.REC = 10;
            this.END = 10;
            this.STUN = 10;
            this.BODY = 10;
            Power= "default power";
            Perks= "default perk";
            Skill= "default skill";
            Talents= "default talent";
            Complication= "default complication";


        }
        public Character(string name, int STR, int DEX, int CON, int INT, int EGO, int PRE, int OCV, int DCV, int OMCV, int DMCV, int SPD, int PD, int ED, int REC, int END, int STUN, int BODY)
        {
            this.Name = name;
            this.STR = STR;
            this.DEX = DEX;
            this.CON = CON;
            this.INT = INT;
            this.EGO = EGO;
            this.PRE = PRE;
            this.OCV = OCV;
            this.DCV = DCV;
            this.OMCV = OMCV;
            this.DMCV = DMCV;
            this.SPD = SPD;
            this.PD = PD;
            this.ED = ED;
            this.REC = REC;
            this.END = END;
            this.STUN = STUN;
            this.BODY = BODY;
            
        }


        //public void AddPower(Power power)
        //{
        //    //add power to powers array
        //}
        public void Recovery()
        {
            //increase health by amount
        }

        public bool ActsInSegment(int segment)
        {
            //determine if character acts in given segment based on SPD
            int[] segments = this.SPD switch
            {
                1 => [7],
                2 => [6, 12],
                3 => [4, 8, 12],
                4 => [3, 6, 9, 12],
                5 => [3, 5, 8, 10, 12],
                6 => [2, 4, 6, 8, 10, 12],
                7 => [2, 4, 6, 7, 9, 11, 12],
                8 => [2, 3, 5, 6, 8, 9, 11, 12],
                9 => [2, 3, 4, 6, 7, 8, 10, 11, 12],
                10 => [2, 3, 4, 5, 6, 8, 9, 10, 11, 12],
                11 => [2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12],
                12 => [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12],
                _ => []
            };

            return segments.Contains(segment);
        }
    }
}
