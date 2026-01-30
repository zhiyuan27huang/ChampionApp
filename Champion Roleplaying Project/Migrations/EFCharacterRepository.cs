using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Champion_Roleplaying_Project
{
    public class EFCharacterRepository: ICharacterRepository
    {
        private readonly CharacterContext context = new CharacterContext();
        public void Save(List<Character> characters, string filePath)
        {
            foreach (var character in characters)
            {
                if (character.Id == 0)
                {
                    context.Characters.Add(character);//New character
                }
                else
                {
                    context.Characters.Update(character);//Existing character
                }
            }
            context.SaveChanges();
            Console.WriteLine($"Characters saved to database.");
        }
        public List<Character> Load(string filePath)
        {
            Console.WriteLine($"Characters loaded from database.");
            return context.Characters.ToList();
        }
        public string GetStorageDescription()
        {
            return "Entity Framework Database Storage";
        }
    }
}
