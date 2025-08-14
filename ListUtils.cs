public static class ListUtils<T>
{
    public static List<T> ShuffleList(List<T> list)
    {
        Random rand = new();
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rand.Next(i + 1);
            T temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
        return list;
    }
}
