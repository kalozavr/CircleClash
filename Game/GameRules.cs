namespace Game
{
    public static class GameRules
    {
        public static List<string> defaultChoices = new List<string>() { "Rock", "Paper", "Scissors" };

        public static string Validate(List<string> moves)
        {
            if (moves == null)
            {
                return "Need at least 3 moves";
            }

            if (moves.Count < 3)
            {
                return "Need at least 3 moves";
            }

            if (moves.Count % 2 == 0)
            {
                return "Number of moves must be odd";
            }

            if (moves.Count > 51)
            {
                return "Too many moves";
            }

            HashSet<string> seen = new HashSet<string>();
            foreach (string move in moves)
            {
                if (string.IsNullOrWhiteSpace(move) || move.Length > 40)
                {
                    return "Move names must be 1-40 characters";
                }

                string lowerName = move.Trim().ToLower();
                if (seen.Add(lowerName) == false)
                {
                    return "Move names must be unique";
                }
            }

            return "";
        }

        public static int Compare(int a, int b, int numberOfChoices)
        {
            int half = numberOfChoices / 2;
            int diff = (a - b + numberOfChoices) % numberOfChoices;

            if (diff == 0)
            {
                return 0;
            }
            else if (diff <= half)
            {
                return 1;
            }
            else
            {
                return -1;
            }
        }

        public static string ChooseWinner(int playerChoice, int computerChoice, int numberOfChoices)
        {
            int result = Compare(playerChoice, computerChoice, numberOfChoices);

            if (result == 0)
            {
                return "Draw";
            }
            else if (result == 1)
            {
                return "Player Wins";
            }
            else
            {
                return "Computer Wins";
            }
        }

        // nice names for new moves, like the task examples
        public static string[] niceNames =
        [
            "Osiris", "Fire", "Borg", "Water", "Earth", "Wind", "Thunder", "Ice",
            "Shadow", "Light", "Storm", "Lava", "Forest", "Ocean", "Mountain",
            "Phoenix", "Dragon", "Wolf", "Eagle", "Tiger", "Lion", "Bear",
            "Hawk", "Shark", "Cobra", "Raven", "Falcon", "Panther",
            "Apollo", "Athena", "Zeus", "Hera", "Hades", "Ares", "Hermes",
            "Thor", "Odin", "Loki", "Freya", "Anubis", "Ra", "Isis",
            "Nova", "Comet", "Meteor", "Galaxy", "Orbit", "Pulse",
            "Blade", "Shield", "Arrow", "Hammer", "Spear", "Axe",
            "Crystal", "Ruby", "Emerald", "Sapphire", "Diamond", "Pearl",
            "Robot", "Cyborg", "Alien", "Laser", "Plasma", "Rocket",
            "Knight", "Wizard", "Ninja", "Pirate", "Samurai", "Viking",
            "Castle", "Tower", "Bridge", "Gate", "Crown", "Sword"
        ];

        public static string MakeMoveName(List<string> moves)
        {
            List<string> freeNames = new List<string>();

            foreach (string niceName in niceNames)
            {
                bool used = false;

                foreach (string move in moves)
                {
                    if (move.Trim().ToLower() == niceName.ToLower())
                    {
                        used = true;
                    }
                }

                if (used == false)
                {
                    freeNames.Add(niceName);
                }
            }

            Random random = new Random();

            if (freeNames.Count > 0)
            {
                int index = random.Next(0, freeNames.Count);
                return freeNames[index];
            }

            // if all nice names are already used, add a number
            int n = 2;
            while (true)
            {
                string name = "Fire " + n;
                bool found = false;

                foreach (string move in moves)
                {
                    if (move.Trim().ToLower() == name.ToLower())
                    {
                        found = true;
                    }
                }

                if (found == false)
                {
                    return name;
                }

                n++;
            }
        }

        public static List<string> CopyDefaultMoves()
        {
            List<string> copy = new List<string>();
            foreach (string move in defaultChoices)
            {
                copy.Add(move);
            }
            return copy;
        }

        public static List<string> TrimMoves(List<string> moves)
        {
            List<string> trimmed = new List<string>();

            if (moves == null)
            {
                return trimmed;
            }

            foreach (string move in moves)
            {
                if (move == null)
                {
                    trimmed.Add("");
                }
                else
                {
                    trimmed.Add(move.Trim());
                }
            }

            return trimmed;
        }
    }
}