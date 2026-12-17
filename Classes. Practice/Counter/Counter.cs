public class Counter
{
    public int Value;

    public void Increase(int step)
    {
        Value += step;
    }

    public void Reset()
    {
        Value = 0;
    }
}
