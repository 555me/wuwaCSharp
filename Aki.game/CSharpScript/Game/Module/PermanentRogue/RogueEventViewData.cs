namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueEventViewData
{
	private IIllustratedTokenDataInfo TokenViewInfo;

	public RogueEventViewData(IIllustratedTokenDataInfo tokenViewInfo)
	{
		TokenViewInfo = tokenViewInfo;
	}

	public void SetTokenViewInfo(IIllustratedTokenDataInfo tokenViewInfo)
	{
		TokenViewInfo = tokenViewInfo;
	}

	public IIllustratedTokenDataInfo GetTokenViewInfo()
	{
		return TokenViewInfo;
	}

	public void SetIsLock(bool bIsLock)
	{
		TokenViewInfo.IsLock = bIsLock;
	}

	public int GetConfigId()
	{
		return TokenViewInfo.ConfigId;
	}

	public void SetSelectOn(bool isSelectOn)
	{
		TokenViewInfo.IsSelectOn = isSelectOn;
	}

	public bool GetSelectOn()
	{
		return TokenViewInfo.IsSelectOn;
	}
}
