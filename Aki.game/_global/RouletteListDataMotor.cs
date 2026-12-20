using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class RouletteListDataMotor : RouletteListDataBase
{
	private readonly List<(List<int>, ERouletteComponentNode, ERouletteGridType)> MotorRouletteMap = new List<(List<int>, ERouletteComponentNode, ERouletteGridType)>
	{
		(new List<int> { 1 }, ERouletteComponentNode.RouletteItem1, ERouletteGridType.Explore),
		(new List<int> { 2 }, ERouletteComponentNode.RouletteItem2, ERouletteGridType.Explore),
		(new List<int> { 3 }, ERouletteComponentNode.RouletteItem3, ERouletteGridType.Explore),
		(new List<int> { 4 }, ERouletteComponentNode.RouletteItem4, ERouletteGridType.Explore),
		(new List<int> { 5 }, ERouletteComponentNode.RouletteItem5, ERouletteGridType.Explore),
		(new List<int> { 6 }, ERouletteComponentNode.RouletteItem6, ERouletteGridType.Explore),
		(new List<int> { 7 }, ERouletteComponentNode.RouletteItem7, ERouletteGridType.Explore),
		(new List<int> { 8 }, ERouletteComponentNode.RouletteItem8, ERouletteGridType.Explore)
	};

	private bool InActivate;

	public override ERouletteType RouletteType => ERouletteType.Motor;

	public override ERoulettePriority Priority => ERoulettePriority.Special;

	public override List<int> GetRouletteIdList()
	{
		return RouletteIdListServer;
	}

	public override int GetExtraItemId()
	{
		return 0;
	}

	public override int GetEquipExploreSkillId()
	{
		return EquipExploreSkillIdServer;
	}

	public override void Init()
	{
	}

	public override void Clear()
	{
	}

	public override bool IsActivate()
	{
		return InActivate;
	}

	private void Activate()
	{
		Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "[RouletteMotor] 激活", new ReadOnlySpan<(string, object)>(("EquipSkillId", (object)EquipExploreSkillIdServer)));
		CharacterExploreModel.Instance.SetExploreSkillId(EquipExploreSkillIdServer, EExploreSkillLayer.Roulette, "摩托轮盘激活");
		RouletteController.Instance.ExploreSkillSetRequest(EquipExploreSkillIdServer);
	}

	private void Deactivate()
	{
		Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "[RouletteMotor] 取消激活", new ReadOnlySpan<(string, object)>(("EquipSkillId", (object)EquipExploreSkillIdServer)));
		RouletteModel.Instance.RecoverEquipExploreSkillId();
	}

	public override bool IsRouletteReplace()
	{
		return false;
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
		if (obj != null && ((BaseTagComponent)obj).HasAnyTag((IEnumerable<int>)RouletteModel.Instance.GetExploreRouletteBanTagIds()))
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
		return new Dictionary<ERouletteGridType, List<AssemblyGridData>> { 
		{
			ERouletteGridType.Explore,
			CreateAllAssemblyDataExplore()
		} };
	}

	public override int? GetRouletteGridId(int index, ERouletteGridType type, bool useDisplay)
	{
		if (type == ERouletteGridType.Explore)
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
		return new MotorRouletteMainViewProxy();
	}

	public override List<(List<int>, ERouletteComponentNode, ERouletteGridType)> GetRouletteDataMap()
	{
		return MotorRouletteMap;
	}

	public void ChangeRouletteActivateStatus(bool bActive)
	{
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
			if (NoLinq.Contains<int>(value.GetRouletteTypeBytes(), (int)RouletteType) && value.CanAssemblyShow)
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
		return new List<AssemblyGridData>(list);
	}
}
