using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;

public class PinballWeaponEquipSort : CommonSort<EPinballWeaponEquipSortWayType>
{
	private int SortId(object a, object b, bool isAscending, params object[] parameters)
	{
		IMultiTemplateGridData multiTemplateGridData = (IMultiTemplateGridData)a;
		IMultiTemplateGridData multiTemplateGridData2 = (IMultiTemplateGridData)b;
		IPinballItemSyncWeaponGridViewData pinballItemSyncWeaponGridViewData = (IPinballItemSyncWeaponGridViewData)multiTemplateGridData.Data;
		IPinballItemSyncWeaponGridViewData pinballItemSyncWeaponGridViewData2 = (IPinballItemSyncWeaponGridViewData)multiTemplateGridData2.Data;
		int id = pinballItemSyncWeaponGridViewData.WeaponData.Id;
		int id2 = pinballItemSyncWeaponGridViewData2.WeaponData.Id;
		if (id != id2)
		{
			return (id - id2) * (isAscending ? 1 : (-1));
		}
		int incId = pinballItemSyncWeaponGridViewData.WeaponData.IncId;
		int incId2 = pinballItemSyncWeaponGridViewData2.WeaponData.IncId;
		if (incId != incId2)
		{
			return (incId - incId2) * (isAscending ? 1 : (-1));
		}
		return 0;
	}

	private int SortQuality(object a, object b, bool isAscending, params object[] parameters)
	{
		IMultiTemplateGridData multiTemplateGridData = (IMultiTemplateGridData)a;
		IMultiTemplateGridData multiTemplateGridData2 = (IMultiTemplateGridData)b;
		IPinballItemSyncWeaponGridViewData pinballItemSyncWeaponGridViewData = (IPinballItemSyncWeaponGridViewData)multiTemplateGridData.Data;
		IPinballItemSyncWeaponGridViewData pinballItemSyncWeaponGridViewData2 = (IPinballItemSyncWeaponGridViewData)multiTemplateGridData2.Data;
		int qualityId = pinballItemSyncWeaponGridViewData.QualityId;
		int qualityId2 = pinballItemSyncWeaponGridViewData2.QualityId;
		if (qualityId != qualityId2)
		{
			return (qualityId2 - qualityId) * (isAscending ? 1 : (-1));
		}
		return 0;
	}

	private int SortEquipState(object a, object b, bool isAscending, params object[] parameters)
	{
		IMultiTemplateGridData multiTemplateGridData = (IMultiTemplateGridData)a;
		IMultiTemplateGridData multiTemplateGridData2 = (IMultiTemplateGridData)b;
		IPinballItemSyncWeaponGridViewData pinballItemSyncWeaponGridViewData = (IPinballItemSyncWeaponGridViewData)multiTemplateGridData.Data;
		IPinballItemSyncWeaponGridViewData pinballItemSyncWeaponGridViewData2 = (IPinballItemSyncWeaponGridViewData)multiTemplateGridData2.Data;
		int num = 0;
		bool isCurRoleEquip = pinballItemSyncWeaponGridViewData.IsCurRoleEquip;
		bool isCurRoleEquip2 = pinballItemSyncWeaponGridViewData2.IsCurRoleEquip;
		if (isCurRoleEquip)
		{
			num = -1;
		}
		else if (isCurRoleEquip2)
		{
			num = 1;
		}
		else
		{
			bool flag = pinballItemSyncWeaponGridViewData.WeaponData.RoleId > 0;
			bool flag2 = pinballItemSyncWeaponGridViewData2.WeaponData.RoleId > 0;
			if (flag != flag2)
			{
				num = (flag ? 1 : (-1));
			}
		}
		return num * (isAscending ? 1 : (-1));
	}

	protected override void OnInitSortMap()
	{
		SortMap[EPinballWeaponEquipSortWayType.Id] = SortId;
		SortMap[EPinballWeaponEquipSortWayType.Quality] = SortQuality;
		SortMap[EPinballWeaponEquipSortWayType.EquipState] = SortEquipState;
	}
}
