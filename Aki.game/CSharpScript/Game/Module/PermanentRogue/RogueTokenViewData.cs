namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueTokenViewData
{
	private IIllustratedTokenDataInfo TokenViewInfo;

	public RogueTokenViewData(IIllustratedTokenDataInfo tokenViewInfo)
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

	public int GetConfigId()
	{
		return TokenViewInfo.ConfigId;
	}

	public int GetCollectionIndex()
	{
		return TokenViewInfo.CollectionIndex;
	}

	public void SetSelectOn(bool isSelectOn)
	{
		TokenViewInfo.IsSelectOn = isSelectOn;
	}
}
