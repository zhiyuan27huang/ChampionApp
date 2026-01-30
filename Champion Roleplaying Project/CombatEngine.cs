using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Champion_Roleplaying_Project
{
    public class CombatEngine
    {
        //this class should handle the combat mechanics of the game including
        //iterate through phase 1 to phase 12, calculating the speed of each character based on their stats and actions,
        //managing the turn order, resolving attacks and defenses, applying damage and status effects,
        public int CurrentPhase;
        public int CurrentTurn;
        public List<Character> Combatants { get; set; } = new List<Character>();

        public void AdvanceSegment()
        {
            CurrentPhase++;
            if (CurrentPhase > 12)
            {
                CurrentPhase = 1;
                CurrentTurn++;
            }

            // Additional logic for handling turn order and actions can be added here
        }


        public void PerformPostTurn()
        {
            foreach (var combatant in Combatants)
            {
                // Apply end-of-turn effects, status updates, etc.
                combatant.Recovery();
            }
        }

        public void attack(Character attacker, Character defender, Power power)
        {
            // Implement attack logic here
            // Calculate hit/miss, apply damage, handle special effects, etc.

        }   
    }
}
