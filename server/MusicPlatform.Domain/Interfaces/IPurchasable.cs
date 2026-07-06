namespace MusicPlatform.Domain.Interfaces
{
    public interface IPurchasable
    {
        Guid Id { get; }
        string Title { get; }
        decimal Price { get; }
        bool IsActive { get; }
    }
}
