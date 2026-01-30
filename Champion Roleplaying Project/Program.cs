namespace Champion_Roleplaying_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //test HeroDice damage roller
            //HeroDice heroDice = new HeroDice();
            //Console.WriteLine ("Enter your damage command (format: aa/+bbSccD):");
            //string command = Console.ReadLine();
            //Console.WriteLine("Rolling for command: " + command);
            //Console.WriteLine("Result: ");
            //HeroDice.DamageResult result = heroDice.Roll(command);
            //Console.WriteLine(result.Body + " Body Damage, " + result.Stun + " Stun Damage, " + result.Knockback1D + " Knockback1D, " + result.Knockback2D + " Knockback2D, " + result.Knockback3D + " Knockback3D.");

            //test character repository
            //For JSON file storage
            //ICharacterRepository repository = new JsonFileCharacterRepository();
            //For SQL database storage
            ICharacterRepository repository = new EFCharacterRepository();
            Console.WriteLine("Using storage: " + repository.GetStorageDescription());
            Console.WriteLine("Uploading Characters...");
            Character newCharacter = new Character();

            List<Character> characters = new List<Character>();

            while (true)
            {
                Console.WriteLine("Add another character? (y/n): ");
                string response = Console.ReadLine();
                if (response.ToLower() != "yes")
                {
                    break;
                }
                Console.WriteLine("Enter the Name of Character: ");
                newCharacter.name = Console.ReadLine();
                Console.WriteLine("Enter the STR of Character: ");
                newCharacter.STR=int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the DEX of Character: ");
                newCharacter.DEX=int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the CON of Character: ");
                newCharacter.CON=int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the INT of Character: ");
                newCharacter.INT=int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the EGO of Character: ");
                newCharacter.EGO=int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the PRE of Character: ");
                newCharacter.PRE = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the OCV of Character: ");
                newCharacter.OCV = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the DCV of Character: ");
                newCharacter.DCV = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the OMCV of Character: ");
                newCharacter.OMCV = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the DMCV of Character: ");
                newCharacter.DMCV = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the SPD of Character: ");
                newCharacter.SPD = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the PD of Character: ");
                newCharacter.PD = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the ED of Character: ");
                newCharacter.ED = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the REC of Character: ");
                newCharacter.REC = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the END of Character: ");
                newCharacter.END = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the BODY of Character: ");
                newCharacter.BODY = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the STUN of Character: ");
                newCharacter.STUN = int.Parse(Console.ReadLine());

                characters.Add(newCharacter);
                
            }
            //for JSON file storage
            //string filePath = "characters.json";
            //for SQL database storage
            string filePath = "ChampionCharactersDB";
            repository.Save(characters, filePath);

            List<Character> loadedCharacters = repository.Load(filePath);
            Console.WriteLine("Downloaded Characters:");
            foreach (Character character in loadedCharacters)
            {
                Console.WriteLine("Name: " + character.name + ", STR: " + character.STR + ", DEX: " + character.DEX + ", CON: " + character.CON + ", INT: " + character.INT);
            }
        }
    }
}
