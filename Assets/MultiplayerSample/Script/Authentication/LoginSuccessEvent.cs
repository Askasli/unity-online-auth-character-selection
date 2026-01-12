public struct LoginSuccessEvent
{
    public int PlayerId { get; }

    public LoginSuccessEvent(int playerId)
    {
        PlayerId = playerId;
    }
}