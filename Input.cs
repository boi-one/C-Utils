public class Input
{
    public static void CheckInput(ConsoleKey key, Action response)
    {
        ConsoleKey input;
        do
        {
            input = Console.ReadKey().Key;
        } while (input != key);

        response.Invoke();
    }

    public static void CheckInputs(Dictionary<ConsoleKey, Action> actionsReactions)
    {
        ConsoleKey input;
        do
        {
            input = Console.ReadKey().Key;
        } while (!actionsReactions.Keys.Contains(input));

        actionsReactions.TryGetValue(input, out Action value);
        if(value != null) value.Invoke();
    }
}
