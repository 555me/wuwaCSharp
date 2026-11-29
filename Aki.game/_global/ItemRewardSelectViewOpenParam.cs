using System;

public class ItemRewardSelectViewOpenParam
{
	public int GiftPackageId;

	public int ShowType;

	public int AccumulateSourceId;

	public bool IsPreview;

	public Action<int, int>? OnSelectItemCallBack;
}
