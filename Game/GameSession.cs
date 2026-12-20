using System.Text.Json;

namespace Game
{
    public static class GameSession
    {
        public static List<string> GetMoves(ISession session)
        {
            string json = session.GetString("Moves");
            if (json == null)
            {
                return GameRules.CopyDefaultMoves();
            }

            List<string> moves = JsonSerializer.Deserialize<List<string>>(json);
            if (moves == null)
            {
                return GameRules.CopyDefaultMoves();
            }
            return moves;
        }

        public static void SetMoves(ISession session, List<string> moves)
        {
            string json = JsonSerializer.Serialize(moves);
            session.SetString("Moves", json);
        }

        public static string GetRoundId(ISession session)
        {
            string id = session.GetString("RoundId");
            if (id == null)
            {
                return "";
            }

            return id;
        }

        public static void SetRoundId(ISession session, string id)
        {
            session.SetString("RoundId", id);
        }

        public static void ClearRoundId(ISession session)
        {
            session.Remove("RoundId");
        }

        public static PlayResult GetResult(ISession session)
        {
            string json = session.GetString("Result");
            if (json == null)
            {
                return null;
            }
            PlayResult result = JsonSerializer.Deserialize<PlayResult>(json);
            return result;
        }

        public static void SetResult(ISession session, PlayResult result)
        {
            string json = JsonSerializer.Serialize(result);
            session.SetString("Result", json);
        }

        public static void ClearResult(ISession session)
        {
            session.Remove("Result");
        }
    }
}