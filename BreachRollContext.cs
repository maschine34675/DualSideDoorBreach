namespace DualSideDoorBreach
{
    internal static class BreachRollContext
    {
        public static bool Active { get; private set; }
        public static bool HumanBreacher { get; private set; }
        public static bool RollExecuted { get; set; }

        public static void Begin(bool humanBreacher)
        {
            Active = true;
            HumanBreacher = humanBreacher;
            RollExecuted = false;
        }

        public static void End()
        {
            Active = false;
            HumanBreacher = false;
            RollExecuted = false;
        }
    }
}
