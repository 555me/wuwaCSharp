using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.Module.Manufacture.Common.Item;

public class ManufactureMaterialItem : LoopScrollMediumItemGrid<ISingleItemInfo>
{
	private ISingleItemInfo? ItemData;

	private int Times;

	protected override void OnRefresh(ISingleItemInfo data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		if (data.IsEmpty.HasValue && data.IsEmpty.Value)
		{
			EmptyItemGrid parameters = new EmptyItemGrid();
			Apply(parameters);
			SetSelected(bSelected: false);
			return;
		}
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data,
			BottomText = GetBottomShowText()
		};
		if (data.Proto_IsUnlock)
		{
			propMediumItemGrid.ItemConfigId = data.Proto_ItemId;
		}
		Apply(propMediumItemGrid);
		SetIsPhantomLock(!data.Proto_IsUnlock);
		SetSelected(bSelected: false);
	}

	private string GetBottomShowText(int? need = null)
	{
		if (ItemData == null)
		{
			return string.Empty;
		}
		if (ItemData.Proto_IsUnlock)
		{
			int num = need ?? (ItemData.Proto_ItemNum * Times);
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(ItemData.Proto_ItemId);
			string empty = string.Empty;
			if (itemCountByConfigId < num)
			{
				return StringUtils.Format("<color=#f55e66>{0}</color>/{1}", new string[2]
				{
					itemCountByConfigId.ToString(),
					num.ToString()
				});
			}
			return StringUtils.Format("<color=#f7eba6>{0}</color>/{1}", new string[2]
			{
				itemCountByConfigId.ToString(),
				num.ToString()
			});
		}
		return ConfigMultiTextLang.GetLocalTextNew("Text_ItemSelectCookUnlock_text", (string)null);
	}

	public void SetTimes(int times)
	{
		Times = times;
		SetBottomText(GetBottomShowText());
	}

	public void SetNeedNum(int needNum)
	{
		SetBottomText(GetBottomShowText(needNum));
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}
}
