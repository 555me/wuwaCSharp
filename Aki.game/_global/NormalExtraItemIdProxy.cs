using System;

public class NormalExtraItemIdProxy : IExtraItemIdProxy
{
	private int CurrentItemId;

	private readonly RouletteListDataExplore Owner;

	public NormalExtraItemIdProxy(RouletteListDataExplore Owner)
	{
		this.Owner = Owner;
	}

	public int GetExtraItemId()
	{
		return CurrentItemId;
	}

	public int? GetExtraItemIdReplaceOverride()
	{
		return null;
	}

	public void SetExtraItemId(int itemId, Action<bool>? callback = null)
	{
		IRouletteListSaveData rouletteListSaveData = Owner.GetRouletteListSaveData();
		rouletteListSaveData.ExtraItemId = itemId;
		RouletteController.Instance.SaveRouletteDataRequest(rouletteListSaveData, callback);
	}

	public void ApplyServerSnapshot(int itemId)
	{
		CurrentItemId = itemId;
	}
}
