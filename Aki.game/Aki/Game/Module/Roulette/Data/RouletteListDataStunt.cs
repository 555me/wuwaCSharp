using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;

namespace Aki.Game.Module.Roulette.Data;

public class RouletteListDataStunt : RouletteListDataBase
{
	public delegate List<int> Delegate_GetRouletteIdList();

	public Delegate_GetRouletteIdList? GetRouletteIdListDelegate;

	private readonly List<(List<int>, ERouletteComponentNode, ERouletteGridType)> RouletteMap;

	public override ERouletteType RouletteType => ERouletteType.Stunt;

	public override ERoulettePriority Priority => ERoulettePriority.Special2;

	public override List<int> GetRouletteIdList()
	{
		if (GetRouletteIdListDelegate != null)
		{
			return GetRouletteIdListDelegate();
		}
		EntityHandle playerMecha = CharacterUtils.GetPlayerMecha();
		if (playerMecha != null && playerMecha.Valid)
		{
			WorldEntity? entity = playerMecha.Entity;
			CreatureDataComponent creatureDataComponent = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
			if (creatureDataComponent != null)
			{
				int roleId = creatureDataComponent.GetRoleId();
				MechaBaseData mechaDataByEntityRoleId = MechaSystemModel.Instance.GetMechaDataByEntityRoleId(roleId);
				if (mechaDataByEntityRoleId != null)
				{
					return mechaDataByEntityRoleId.GetStuntData().GetRouletteIdList();
				}
			}
		}
		int num = 4;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = 0;
		num2++;
		span[num2] = 0;
		num2++;
		span[num2] = 0;
		num2++;
		span[num2] = 0;
		return list;
	}

	public override int GetExtraItemId()
	{
		return 0;
	}

	public override int GetEquipExploreSkillId()
	{
		return 0;
	}

	public override void Init()
	{
	}

	public override void Clear()
	{
	}

	public override bool IsActivate()
	{
		if (MechaFunctionHelper.CurrentIsOnMecha())
		{
			return !RouletteModel.Instance.IsMechaRouletteActivateBanned();
		}
		return false;
	}

	public override bool IsRouletteReplace()
	{
		return false;
	}

	public override bool IsRouletteOpen()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable exploreRouletteTypeById = RouletteConfig.Instance.GetExploreRouletteTypeById((int)RouletteType);
		if (exploreRouletteTypeById.HasValue)
		{
			ExploreRouletteType valueOrDefault = exploreRouletteTypeById.GetValueOrDefault();
			if (valueOrDefault.UnlockFuncId != 0)
			{
				return FunctionModel.Instance.IsOpen(valueOrDefault.UnlockFuncId);
			}
			return true;
		}
		return false;
	}

	public override bool IsMainRouletteCanOpenView(bool checkTips)
	{
		if (!IsRouletteOpen())
		{
			return false;
		}
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		}
		if ((obj != null && ((BaseTagComponent)obj).HasAnyTag((IEnumerable<int>)RouletteModel.Instance.GetExploreRouletteBanTagIds())) || RouletteModel.Instance.IsMechaRouletteActivateBanned())
		{
			if (checkTips)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ExploreToolCantOpen");
			}
			return false;
		}
		if (!LevelFuncFlagModel.Instance.GetFuncFlagEnable(ELevelFuncFlagId.ExploreSkillRoulette))
		{
			if (checkTips)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ExploreToolCantOpen");
			}
			return false;
		}
		return true;
	}

	public override Dictionary<ERouletteGridType, List<AssemblyGridData>> CreateAssemblyGridData()
	{
		return new Dictionary<ERouletteGridType, List<AssemblyGridData>>();
	}

	public override int? GetRouletteGridId(int index, ERouletteGridType type, bool useDisplay)
	{
		if (type == ERouletteGridType.Stunt)
		{
			List<int> rouletteIdList = GetRouletteIdList();
			if (index >= 0 && index < rouletteIdList.Count)
			{
				return rouletteIdList[index];
			}
			return null;
		}
		return null;
	}

	public override RouletteMainViewProxyBase GetRouletteMainViewProxy()
	{
		return new MechaRouletteMainViewProxy();
	}

	public override List<(List<int>, ERouletteComponentNode, ERouletteGridType)> GetRouletteDataMap()
	{
		return RouletteMap;
	}

	public RouletteListDataStunt()
	{
		int num = 4;
		List<(List<int>, ERouletteComponentNode, ERouletteGridType)> list = new List<(List<int>, ERouletteComponentNode, ERouletteGridType)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(List<int>, ERouletteComponentNode, ERouletteGridType)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		ref(List<int>, ERouletteComponentNode, ERouletteGridType) reference = ref span[num2];
		int num3 = 1;
		List<int> list2 = new List<int>(num3);
		CollectionsMarshal.SetCount(list2, num3);
		CollectionsMarshal.AsSpan(list2)[0] = 1;
		reference = (list2, ERouletteComponentNode.RouletteItem1, ERouletteGridType.Stunt);
		num2++;
		ref(List<int>, ERouletteComponentNode, ERouletteGridType) reference2 = ref span[num2];
		int num4 = 1;
		List<int> list3 = new List<int>(num4);
		CollectionsMarshal.SetCount(list3, num4);
		CollectionsMarshal.AsSpan(list3)[0] = 2;
		reference2 = (list3, ERouletteComponentNode.RouletteItem2, ERouletteGridType.Stunt);
		num2++;
		ref(List<int>, ERouletteComponentNode, ERouletteGridType) reference3 = ref span[num2];
		num3 = 1;
		List<int> list4 = new List<int>(num3);
		CollectionsMarshal.SetCount(list4, num3);
		CollectionsMarshal.AsSpan(list4)[0] = 3;
		reference3 = (list4, ERouletteComponentNode.RouletteItem3, ERouletteGridType.Stunt);
		ref(List<int>, ERouletteComponentNode, ERouletteGridType) reference4 = ref span[num2 + 1];
		num4 = 1;
		List<int> list5 = new List<int>(num4);
		CollectionsMarshal.SetCount(list5, num4);
		CollectionsMarshal.AsSpan(list5)[0] = 4;
		reference4 = (list5, ERouletteComponentNode.RouletteItem4, ERouletteGridType.Stunt);
		RouletteMap = list;
		base._002Ector();
	}
}
