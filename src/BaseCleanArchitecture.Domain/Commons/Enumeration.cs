namespace BaseCleanArchitecture.Domain.Commons
{
    public class Enumeration<TEnum>
    {
        public Enumeration(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public int Id { get; init; }
        public string Name { get; init; }
    }
}
