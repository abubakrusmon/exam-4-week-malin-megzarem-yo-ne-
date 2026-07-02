public class Stack<T>
{
    public List<T> list = new List<T>{};

    public void Push(T item)
    {
        list.Add(item);
    }

    public void Pop()
    {
        int a = list.Count;
        list.RemoveAt(a-1);
    }

    public void Peek()
    {
        int a = list.Count;
        System.Console.WriteLine(list[a-1]);
    }
}