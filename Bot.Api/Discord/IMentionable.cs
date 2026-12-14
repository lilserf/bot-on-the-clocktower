namespace Bot.Api;

public interface IMentionable : IEntity
{
    string Mention { get; }
}