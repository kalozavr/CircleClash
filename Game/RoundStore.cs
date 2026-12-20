using System.Collections.Concurrent;

namespace Game
{
    public static class RoundStore
    {
        public static ConcurrentDictionary<string, Round> Rounds = new ConcurrentDictionary<string, Round>();

        public static Round Start(List<string> moves)
        {
            Round round = new Round();
            round.Create(moves);
            Rounds[round.Id] = round;
            return round;
        }

        public static Round Get(string id)
        {
            if (id == null)
            {
                return null;
            }

            Round round;
            bool found = Rounds.TryGetValue(id, out round);
            if (found == false)
            {
                return null;
            }

            return round;
        }

        public static Round Take(string id)
        {
            if (id == null)
            {
                return null;
            }

            Round round;
            Rounds.TryRemove(id, out round);
            return round;
        }
    }
}