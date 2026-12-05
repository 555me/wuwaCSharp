namespace CSharpScript.Game.World.Define;

public class BeInviteData
{
	private int PlayerId;

	private string Name = "";

	private string Content = "";

	private long LimitTimestamp;

	private string Token = "";

	private long? GameplayTagHash;

	public void SetPlayerId(int value)
	{
		PlayerId = value;
	}

	public int GetPlayerId()
	{
		return PlayerId;
	}

	public void SetName(string value)
	{
		Name = value;
	}

	public string GetName()
	{
		return Name;
	}

	public void SetContent(string value)
	{
		Content = value;
	}

	public string GetContent()
	{
		return Content;
	}

	public void SetLimitTimestamp(long value)
	{
		LimitTimestamp = value;
	}

	public long GetLimitTimestamp()
	{
		return LimitTimestamp;
	}

	public void SetToken(string value)
	{
		Token = value;
	}

	public string GetToken()
	{
		return Token;
	}

	public void SetGameplayTagHash(long value)
	{
		GameplayTagHash = value;
	}

	public long? GetGameplayTagHash()
	{
		return GameplayTagHash;
	}
}
