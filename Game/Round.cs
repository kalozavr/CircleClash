using System.Security.Cryptography;
using System.Text;

namespace Game
{
    public class Round
    {
        public string Id = "";
        public byte[] Key = new byte[0];
        public List<string> Moves = new List<string>();
        public int ChoiceIndex;
        public string ChoiceName = "";
        public string Fingerprint = "";

        public void Create(List<string> moves)
        {
            Moves = new List<string>(moves);
            Id = Guid.NewGuid().ToString();
            Key = RandomNumberGenerator.GetBytes(32);
            ChoiceIndex = RandomNumberGenerator.GetInt32(0, Moves.Count);
            ChoiceName = Moves[ChoiceIndex];

            HMACSHA256 hmac = new HMACSHA256(Key);
            byte[] tag = hmac.ComputeHash(Encoding.UTF8.GetBytes(ChoiceName));
            Fingerprint = Convert.ToHexString(tag);
            hmac.Dispose();
        }
    }
}