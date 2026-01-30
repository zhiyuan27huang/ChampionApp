using Microsoft.EntityFrameworkCore;
namespace HeroManageApp
{
    public class EFCharacterRepository : ICharacterRepository
    {
        private readonly CharacterContext _context;

        // Use DI to get the CharacterContext
        public EFCharacterRepository(CharacterContext context)
        {
            _context = context;
        }

        public void Save(List<Character> characters)
        {
            foreach (var character in characters)
            {
                if (character.Id ==0)
                {
                    // New entity: add to context so EF will generate an INSERT
                    _context.Characters.Add(character);
                }
                else
                {
                    // Existing entity: try to get the entity from the context (tracked or DB)
                    var existing = _context.Characters.Find(character.Id);
                    if (existing == null)
                    {
                        // No tracked or DB instance exists, safe to attach the provided instance as Modified
                        // Use Attach + Mark Modified so EF will perform an UPDATE
                        _context.Characters.Attach(character);
                        _context.Entry(character).State = EntityState.Modified;
                    }
                    else
                    {
                        // A DB (or tracked) instance was found. Copy values from the provided instance
                        // into the tracked instance. This avoids the "multiple instances with same key" error.
                        _context.Entry(existing).CurrentValues.SetValues(character);
                    }
                }
            }

            // Persist all changes as a single transaction
            _context.SaveChanges();
            Console.WriteLine($"Characters saved to database.");
        }

        public List<Character> Load()
        {
            Console.WriteLine($"Characters loaded from database.");
            // Return no-tracking copies so callers can edit and then explicitly save
            return _context.Characters.AsNoTracking().ToList();
        }

        public string GetStorageDescription()
        {
            return "Entity Framework Database Storage";
        }

        public void Delete(int id)
        {
            var entity = _context.Characters.Find(id);
            if (entity != null)
            {
                _context.Characters.Remove(entity);
                _context.SaveChanges();
            }
        }
    }
}
