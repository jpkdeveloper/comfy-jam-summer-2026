public class PlayerResources : EntityResources
{
    public int Tokens { get; private set; }

    public void AddToken() => Tokens++;
}
