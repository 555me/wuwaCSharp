using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;

public static class PhantomStackUtil
{
	private const int BadgeMaxDisplayCount = 999;

	public const string EchoGridBgResourceId = "SP_QualityFrmAEcho";

	public const string NormalGridBgResourceId = "SP_QualityFrmA";

	private const string StackSelectedCountColor = "fcdd42ff";

	public static int GetUnitCount(int selectedCount)
	{
		if (selectedCount <= 0)
		{
			return 1;
		}
		return selectedCount;
	}

	public static int GetUnitCount(ISelectedData data)
	{
		return GetUnitCount(data.SelectedCount);
	}

	public static bool IsUpdateInfoRemoved(PhantomItem updateInfo)
	{
		return updateInfo.StackCount == 0;
	}

	public static int GetSelectedUnitCount(List<ISelectedData>? dataList)
	{
		if (dataList == null)
		{
			return 0;
		}
		int num = 0;
		foreach (ISelectedData data in dataList)
		{
			num += GetUnitCount(data);
		}
		return num;
	}

	public static int GetStackUnitCount(int stackCount)
	{
		if (stackCount <= 1)
		{
			return 1;
		}
		return stackCount;
	}

	public static bool IsStackedPhantom(int incId)
	{
		if (incId > 0)
		{
			return (InventoryModel.Instance.GetPhantomItemData(incId)?.GetStackCount() ?? 0) > 1;
		}
		return false;
	}

	public static bool CanStackWithSameSpec(PhantomDataBase? battleData)
	{
		if (battleData == null)
		{
			return false;
		}
		int incrId = battleData.GetIncrId();
		if (InventoryModel.Instance.GetPhantomItemData(incrId) == null)
		{
			return false;
		}
		if (battleData.GetVisionNoCultivated())
		{
			return !PhantomBattleModel.Instance.CheckPhantomIsEquip(incrId);
		}
		return false;
	}

	public static int GetStackUnitCount(PhantomItemData? itemData)
	{
		return GetStackUnitCount(itemData?.GetStackCount() ?? 0);
	}

	public static int GetStackUnitCountByIncIdList(List<int> incIdList)
	{
		int num = 0;
		foreach (int incId in incIdList)
		{
			num += GetStackUnitCount(InventoryModel.Instance.GetPhantomItemData(incId));
		}
		return num;
	}

	public static int GetStackUnitCountByDataList(List<PhantomItemData> dataList)
	{
		int num = 0;
		foreach (PhantomItemData data in dataList)
		{
			num += GetStackUnitCount(data);
		}
		return num;
	}

	public static string GetEchoStackBadgeSpritePath(EMediumItemGridEchoStackType type)
	{
		string resourceId = ((type == EMediumItemGridEchoStackType.Extract) ? "SP_IconEchoExtract" : "SP_IconEchoStack");
		return UiResourceConfig.Instance.GetResourcePath(resourceId);
	}

	public static string GetEchoStackBadgeCountText(int count)
	{
		if (count <= 999)
		{
			return count.ToString();
		}
		return "999+";
	}

	public static string GetStackBottomText(int stackCount, int selectedCount, bool alwaysShowSelected = false)
	{
		if ((selectedCount > 0) | alwaysShowSelected)
		{
			return $"<color=#{"fcdd42ff"}>{selectedCount}</color>/{stackCount}";
		}
		return stackCount.ToString();
	}
}
