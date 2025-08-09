using System;

public class ItemStack
{
    public Item Item { get; private set; }
    public int Count { get; private set; }

    public ItemStack()
    {
        Item = null;
        Count = 0;
    }

    public ItemStack(Item i, int n)
    {
        Item = i;
        Count = n;
    }

    public void Add(int n)
    {
        Count += Math.Abs(n);
    }

    public void Remove(int n)
    {
        Count -= Math.Abs(n);
    }

}
