using System;
using System.Collections;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class RouletteListDataMecha : RouletteListDataBase
{
	private readonly List<(List<int>, ERouletteComponentNode, ERouletteGridType)> MechaRouletteMap = new List<(List<int>, ERouletteComponentNode, ERouletteGridType)>
	{
		(new List<int> { 1 }, ERouletteComponentNode.RouletteItem1, ERouletteGridType.Explore),
		(new List<int> { 2 }, ERouletteComponentNode.RouletteItem2, ERouletteGridType.Explore),
		(new List<int> { 3 }, ERouletteComponentNode.RouletteItem3, ERouletteGridType.Explore),
		(new List<int> { 4 }, ERouletteComponentNode.RouletteItem4, ERouletteGridType.Explore),
		(new List<int> { 5 }, ERouletteComponentNode.RouletteItem5, ERouletteGridType.Explore),
		(new List<int> { 6 }, ERouletteComponentNode.RouletteItem6, ERouletteGridType.Explore),
		(new List<int> { 7 }, ERouletteComponentNode.RouletteItem7, ERouletteGridType.Explore),
		(new List<int> { 8 }, ERouletteComponentNode.RouletteItem8, ERouletteGridType.EquipItem)
	};

	private int? ReplaceId;

	private readonly List<int> RouletteIdListReplace = new List<int>();

	private int ExtraItemIdReplace;

	private readonly NormalExtraItemIdProxy DefaultExtraItemIdProxy;

	private IExtraItemIdProxy ActiveExtraItemIdProxy;

	private bool InActivate;

	public override ERouletteType RouletteType => ERouletteType.Mecha;

	public override ERoulettePriority Priority => ERoulettePriority.Special;

	public RouletteListDataMecha()
	{
		DefaultExtraItemIdProxy = new NormalExtraItemIdProxy(this);
		ActiveExtraItemIdProxy = DefaultExtraItemIdProxy;
	}

	public void SetExtraItemIdProxy(IExtraItemIdProxy? proxy)
	{
		ActiveExtraItemIdProxy = proxy ?? DefaultExtraItemIdProxy;
	}

	public IExtraItemIdProxy GetExtraItemIdProxy()
	{
		return ActiveExtraItemIdProxy;
	}

	public override List<int> GetRouletteIdList()
	{
		if (IsRouletteReplace())
		{
			return RouletteIdListReplace;
		}
		return RouletteIdListServer;
	}

	public override int GetExtraItemId()
	{
		if (IsRouletteReplace())
		{
			return ExtraItemIdReplace;
		}
		return ActiveExtraItemIdProxy.GetExtraItemId();
	}

	public override int GetEquipExploreSkillId()
	{
		return EquipExploreSkillIdServer;
	}

	public override void Init()
	{
		OnAddEvents();
	}

	public override void Clear()
	{
		OnRemoveEvents();
	}

	public override void UpdateData(ExploreSkillRoulette exploreList)
	{
		RouletteIdListServer = NoLinq.ToList<int>((IEnumerable<int>)exploreList.SkillIds);
		bool flag = CheckIsSpecialItem();
		ExtraItemIdServer = exploreList.ExtraItemId;
		DefaultExtraItemIdProxy.ApplyServerSnapshot(ExtraItemIdServer);
		if (CheckIsSpecialItem())
		{
			EventSystem.Instance.Emit(EEventName.OnSpecialItemUpdate, (int?)GetExtraItemId());
		}
		else if (flag)
		{
			EventSystem.Instance.Emit<int?>(EEventName.OnSpecialItemUpdate, null);
		}
		EquipExploreSkillIdServer = exploreList.ExploreSkill;
		if (ExtraItemIdServer == 0 && EquipExploreSkillIdServer == 3001)
		{
			IRouletteListSaveData rouletteListSaveData = GetRouletteListSaveData();
			rouletteListSaveData.EquipExploreSkillId = 3002;
			RouletteController.Instance.SaveRouletteDataRequest(rouletteListSaveData);
		}
		else if (ExtraItemIdServer != 0 && EquipExploreSkillIdServer == 3002)
		{
			IRouletteListSaveData rouletteListSaveData2 = GetRouletteListSaveData();
			rouletteListSaveData2.EquipExploreSkillId = 3001;
			RouletteController.Instance.SaveRouletteDataRequest(rouletteListSaveData2);
		}
	}

	public override bool IsActivate()
	{
		return InActivate;
	}

	private void Activate()
	{
		Log.Instance.Info((ELogModule)61, (ELogAuthor)121, "[RouletteMecha] 激活", new ReadOnlySpan<(string, object)>(("EquipSkillId", (object)EquipExploreSkillIdServer)));
		CharacterExploreModel.Instance.SetExploreSkillId(EquipExploreSkillIdServer, EExploreSkillLayer.Roulette, "机甲轮盘激活");
		RouletteController.Instance.ExploreSkillSetRequest(EquipExploreSkillIdServer);
	}

	private void Deactivate()
	{
		Log.Instance.Info((ELogModule)61, (ELogAuthor)121, "[RouletteMecha] 取消激活", new ReadOnlySpan<(string, object)>(("EquipSkillId", (object)EquipExploreSkillIdServer)));
		RouletteModel.Instance.RecoverEquipExploreSkillId();
	}

	private void OnAddEvents()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)WorldDoneAndCloseLoading);
	}

	private void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)WorldDoneAndCloseLoading);
	}

	public override bool IsRouletteReplace()
	{
		if (ReplaceId.HasValue)
		{
			return true;
		}
		return false;
	}

	public bool SetExtraItemIdReplace(int itemId)
	{
		if (!IsRouletteReplace())
		{
			return false;
		}
		ExtraItemIdReplace = itemId;
		return true;
	}

	public override bool IsRouletteOpen()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Nullable exploreRouletteTypeById = RouletteConfig.Instance.GetExploreRouletteTypeById((int)RouletteType);
		if (!exploreRouletteTypeById.HasValue)
		{
			return false;
		}
		ExploreRouletteType value = exploreRouletteTypeById.Value;
		if (value.UnlockFuncId == 0)
		{
			return true;
		}
		FunctionModel instance = FunctionModel.Instance;
		value = exploreRouletteTypeById.Value;
		return instance.IsOpen(value.UnlockFuncId);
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
		return new Dictionary<ERouletteGridType, List<AssemblyGridData>>
		{
			{
				ERouletteGridType.Explore,
				CreateAllAssemblyDataExplore()
			},
			{
				ERouletteGridType.EquipItem,
				CreateAllAssemblyDataEquipItem()
			}
		};
	}

	public override int? GetRouletteGridId(int index, ERouletteGridType type, bool useDisplay)
	{
		switch (type)
		{
		case ERouletteGridType.Explore:
			if (useDisplay)
			{
				List<int> rouletteIdList = GetRouletteIdList();
				if (index >= 0 && index < rouletteIdList.Count)
				{
					return rouletteIdList[index];
				}
				return null;
			}
			if (index >= 0 && index < RouletteIdListServer.Count)
			{
				return RouletteIdListServer[index];
			}
			return null;
		case ERouletteGridType.EquipItem:
			if (useDisplay)
			{
				return GetExtraItemId();
			}
			return ExtraItemIdServer;
		default:
			return null;
		}
	}

	public override RouletteMainViewProxyBase GetRouletteMainViewProxy()
	{
		return new MechaRouletteMainViewProxy();
	}

	public override List<(List<int>, ERouletteComponentNode, ERouletteGridType)> GetRouletteDataMap()
	{
		return MechaRouletteMap;
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		ChangeRouletteActivateStatus(MechaFunctionHelper.CurrentIsOnMecha());
	}

	private void WorldDoneAndCloseLoading()
	{
		ChangeRouletteActivateStatus(MechaFunctionHelper.CurrentIsOnMecha());
	}

	private bool CheckIsSpecialItem()
	{
		if (GetExtraItemId() == 0)
		{
			return false;
		}
		return SpecialItemController.Instance.IsSpecialItem(GetExtraItemId());
	}

	public void ChangeRouletteActivateStatus(bool bActive)
	{
		if (RouletteModel.Instance.IsMechaRouletteActivateBanned())
		{
			bActive = false;
		}
		if (InActivate != bActive)
		{
			InActivate = bActive;
			if (bActive)
			{
				Activate();
			}
			else
			{
				Deactivate();
			}
		}
	}

	private List<AssemblyGridData> CreateAllAssemblyDataExplore()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		List<AssemblyExploreGridData> list = new List<AssemblyExploreGridData>();
		foreach (KeyValuePair<int, ExploreTools> item in RouletteModel.Instance.UnlockExploreSkillDataMap)
		{
			int key = item.Key;
			ExploreTools value = item.Value;
			if (NoLinq.Contains<int>(value.GetRouletteTypeArray(), (int)RouletteType) && value.CanAssemblyShow)
			{
				AssemblyExploreGridData assemblyExploreGridData = new AssemblyExploreGridData();
				assemblyExploreGridData.GridType = ERouletteGridType.Explore;
				assemblyExploreGridData.IconPath = value.BackGround;
				assemblyExploreGridData.Name = value.Name;
				assemblyExploreGridData.Id = key;
				int? sort = value.GetSort((int)RouletteType);
				if (sort.HasValue && sort.Value > 0)
				{
					assemblyExploreGridData.SortId = sort.Value;
				}
				else
				{
					assemblyExploreGridData.SortId = 0;
				}
				list.Add(assemblyExploreGridData);
			}
		}
		list.Sort((AssemblyExploreGridData a, AssemblyExploreGridData b) => a.SortId - b.SortId);
		return NoLinq.CastToList<AssemblyGridData>((IEnumerable)list);
	}

	private List<AssemblyGridData> CreateAllAssemblyDataEquipItem()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		List<AssemblyEquipItemGridData> list = new List<AssemblyEquipItemGridData>();
		foreach (CommonItemData item in InventoryModel.Instance.GetCommonItemByItemType(InventoryDefine.EItemType.SpecialItem))
		{
			Nullable config = SpecialItemConfig.Instance.GetConfig(item.GetConfigId());
			if (!config.HasValue)
			{
				continue;
			}
			SpecialItem value = config.Value;
			if (value.SpecialItemType == 0)
			{
				SpecialItemController instance = SpecialItemController.Instance;
				value = config.Value;
				if (instance.IsSpecialItemCanShowOrEquipInRoulette(value.Id, ERouletteType.Mecha))
				{
					AssemblyEquipItemGridData assemblyEquipItemGridData = new AssemblyEquipItemGridData();
					assemblyEquipItemGridData.Id = item.GetConfigId();
					assemblyEquipItemGridData.GridType = ERouletteGridType.EquipItem;
					ItemInfo value2 = item.GetConfig().As<ItemInfo>().Value;
					assemblyEquipItemGridData.Name = value2.Name;
					assemblyEquipItemGridData.ItemNum = item.GetCount();
					assemblyEquipItemGridData.ItemType = InventoryDefine.EItemType.SpecialItem;
					assemblyEquipItemGridData.SortId = item.GetSortIndex();
					assemblyEquipItemGridData.QualityId = item.GetQuality();
					list.Add(assemblyEquipItemGridData);
				}
			}
		}
		return NoLinq.CastToList<AssemblyGridData>((IEnumerable)list);
	}
}
