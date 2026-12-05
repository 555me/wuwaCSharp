public class PinballBattlePlayerHpHandle
{
	private bool IsInit;

	public void Init()
	{
		IsInit = true;
	}

	public void OnPlayerHpChange(KscHeadStateData kscPlayerHeadStateData)
	{
		_ = IsInit;
	}

	public void Clear()
	{
		IsInit = false;
	}
}
