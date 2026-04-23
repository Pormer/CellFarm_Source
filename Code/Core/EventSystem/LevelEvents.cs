namespace Core.EventSystems
{
    public class LevelEvents
    {
        public static readonly AddExpEvent AddExpEvent = new AddExpEvent();
        public static readonly LevelUpEvent LevelUpEvent = new LevelUpEvent();
    }

    public class AddExpEvent : GameEvent
    {
        public float exp;

        public AddExpEvent Initializer(float value)
        {
            exp = value;
            return this;
        }
    }
    
    public class LevelUpEvent : GameEvent
    {
        public int currentLevel;

        public LevelUpEvent Initializer(int value)
        {
            currentLevel = value;
            return this;
        }
    }
}