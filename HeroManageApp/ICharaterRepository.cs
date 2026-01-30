using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeroManageApp
{
    public interface ICharacterRepository
    {
        void Save(List<Character> characters);
        List<Character> Load();
        string GetStorageDescription();
        void Delete(int id);
    }
}
