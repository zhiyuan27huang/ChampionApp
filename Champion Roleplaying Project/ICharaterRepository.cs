using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Champion_Roleplaying_Project
{
    public interface ICharacterRepository
    {
        void Save(List<Character> characters, string filePath);
        List<Character> Load(string filePath);
        string GetStorageDescription();
    }
}
