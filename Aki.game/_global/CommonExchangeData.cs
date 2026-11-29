using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

public class CommonExchangeData : UiPopViewData, IViewOpenParamMultipleView
{
	private readonly ExchangeUnitData SrcExchangeUnitData = new ExchangeUnitData();

	private readonly ExchangeUnitData DestExchangeUnitData = new ExchangeUnitData();

	public Action? CancelCallBack;

	public bool ConfirmNoClose;

	public bool ShowPayGold;

	public Action<int, int>? ConfirmCallBack;

	public bool IsMultipleView { get; set; } = true;

	public void InitBySrcAndDestItemId(int srcItemId, int destItemId, int? srcItemCount = null, int? destItemCount = null)
	{
		SrcExchangeUnitData.SetDataByItemId(srcItemId, srcItemCount);
		DestExchangeUnitData.SetDataByItemId(destItemId, destItemCount);
	}

	public void InitByItemId(int itemId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		ItemExchangeContent value = ItemExchangeConfig.Instance.GetFirstExChangeConfigList(itemId).Value;
		if (itemId == 3)
		{
			ShowPayGold = true;
		}
		if (value.Consume().Count > 1)
		{
			Log.Instance.Error((ELogModule)162, (ELogAuthor)8, "暂不支持消耗数量为1以上的道具兑换, 需要扩展!", default(ReadOnlySpan<(string, object)>));
		}
		if (value.Consume().Count > 0)
		{
			using Dictionary<int, int>.Enumerator enumerator = value.Consume().GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				SrcExchangeUnitData.SetDataByItemId(current.Key);
			}
		}
		DestExchangeUnitData.SetDataByItemId(value.ItemId);
	}

	public string GetSrcName()
	{
		return SrcExchangeUnitData.Name;
	}

	public int GetSrcItemId()
	{
		return SrcExchangeUnitData.ItemId;
	}

	public int GetSrcTotalCount()
	{
		return SrcExchangeUnitData.TotalCount;
	}

	public string GetDestName()
	{
		return DestExchangeUnitData.Name;
	}

	public int GetDestItemId()
	{
		return DestExchangeUnitData.ItemId;
	}
}
