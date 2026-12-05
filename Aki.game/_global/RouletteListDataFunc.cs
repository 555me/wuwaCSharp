using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RecallQuest.Model;

public class RouletteListDataFunc : RouletteListDataBase
{
	private readonly List<(List<int>, ERouletteComponentNode, ERouletteGridType)> FunctionRouletteMap = new List<(List<int>, ERouletteComponentNode, ERouletteGridType)>
	{
		(new List<int> { 1 }, ERouletteComponentNode.RouletteItem1, ERouletteGridType.Function),
		(new List<int> { 2 }, ERouletteComponentNode.RouletteItem2, ERouletteGridType.Function),
		(new List<int> { 3 }, ERouletteComponentNode.RouletteItem3, ERouletteGridType.Function),
		(new List<int> { 4 }, ERouletteComponentNode.RouletteItem4, ERouletteGridType.Function),
		(new List<int> { 5 }, ERouletteComponentNode.RouletteItem5, ERouletteGridType.Function),
		(new List<int> { 6 }, ERouletteComponentNode.RouletteItem6, ERouletteGridType.Function),
		(new List<int> { 7 }, ERouletteComponentNode.RouletteItem7, ERouletteGridType.Function),
		(new List<int> { 8 }, ERouletteComponentNode.RouletteItem8, ERouletteGridType.Function)
	};

	private int? FuncReplaceId;

	private readonly List<int> InstSubTypeWithReplaceList = new List<int>();

	private readonly Dictionary<int, int> InstId2ReplaceId = new Dictionary<int, int>();

	private readonly List<int> RouletteIdListReplace = new List<int>();

	public override ERoulettePriority Priority => ERoulettePriority.Function;

	public override ERouletteType RouletteType => ERouletteType.Function;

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
		return 0;
	}

	public override int GetEquipExploreSkillId()
	{
		return 0;
	}

	public override bool IsActivate()
	{
		return true;
	}

	public override void Init()
	{
		InitFunctionRouletteReplaceConfig();
		OnAddEvents();
	}

	public override void Clear()
	{
		OnRemoveEvents();
	}

	public override bool IsRouletteReplace()
	{
		if (FuncReplaceId.HasValue)
		{
			return true;
		}
		return false;
	}

	public override bool IsRouletteOpen()
	{
		return FunctionModel.Instance.IsOpen(10056);
	}

	public override bool IsMainRouletteCanOpenView(bool checkTips)
	{
		return RouletteModel.Instance.IsFunctionRouletteOpen();
	}

	public override Dictionary<ERouletteGridType, List<AssemblyGridData>> CreateAssemblyGridData()
	{
		return new Dictionary<ERouletteGridType, List<AssemblyGridData>> { 
		{
			ERouletteGridType.Function,
			CreateAllAssemblyDataFunction()
		} };
	}

	public override int? GetRouletteGridId(int index, ERouletteGridType type, bool useDisplay)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (type == ERouletteGridType.Function)
		{
			if (useDisplay)
			{
				List<int> rouletteIdList = GetRouletteIdList();
				if (index >= 0 && index < rouletteIdList.Count)
				{
					int num = rouletteIdList[index];
					if (num != 0 && RecallQuestModel.Instance.IsInRecallInstance())
					{
						Nullable funcConfigById = RouletteConfig.Instance.GetFuncConfigById(num);
						if (funcConfigById.HasValue)
						{
							FuncMenuWheel value = funcConfigById.Value;
							if (value.UnlockCondition > 0)
							{
								RecallQuestModel instance = RecallQuestModel.Instance;
								value = funcConfigById.Value;
								if (!instance.CheckRecallRouletteFunction(value.UnlockCondition))
								{
									return 0;
								}
							}
						}
					}
					return num;
				}
				return null;
			}
			if (index >= 0 && index < RouletteIdListServer.Count)
			{
				return RouletteIdListServer[index];
			}
			return null;
		}
		return null;
	}

	public override RouletteMainViewProxyBase GetRouletteMainViewProxy()
	{
		return new RouletteMainViewProxy();
	}

	public override List<(List<int>, ERouletteComponentNode, ERouletteGridType)> GetRouletteDataMap()
	{
		return FunctionRouletteMap;
	}

	protected void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
	}

	private void InitFunctionRouletteReplaceConfig()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		InstSubTypeWithReplaceList.Clear();
		InstId2ReplaceId.Clear();
		foreach (FuncMenuReplace item in RouletteConfig.Instance.GetAllFuncReplaceConfig())
		{
			FuncMenuReplace current = item;
			if (current.InstIdListLength > 0)
			{
				int[] instIdListArray = current.GetInstIdListArray();
				foreach (int key in instIdListArray)
				{
					InstId2ReplaceId.Add(key, current.Id);
				}
			}
			else if (current.InstSubType != 0)
			{
				InstSubTypeWithReplaceList.Add(current.InstSubType);
			}
		}
	}

	private void OnWorldDone()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		bool flag = InstId2ReplaceId.ContainsKey(instanceId);
		if (!GameModeController.Instance.IsInInstance() && !flag)
		{
			DisActiveFunctionRouletteReplaceConfig();
			return;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			TryActiveFunctionRouletteReplaceConfig(instanceId, value.InstSubType);
		}
	}

	private void TryActiveFunctionRouletteReplaceConfig(int instId, int instSubType)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = null;
		int num = 0;
		FuncMenuReplace val2;
		if (InstId2ReplaceId.TryGetValue(instId, out var value))
		{
			val = RouletteConfig.Instance.GetFuncReplaceConfigById(value);
			num = value;
		}
		else if (InstSubTypeWithReplaceList.Contains(instSubType))
		{
			val = RouletteConfig.Instance.GetFuncReplaceConfig(instSubType);
			int num2;
			if (!val.HasValue)
			{
				num2 = 0;
			}
			else
			{
				val2 = val.GetValueOrDefault();
				num2 = val2.Id;
			}
			num = num2;
		}
		if (num == 0 || !val.HasValue)
		{
			DisActiveFunctionRouletteReplaceConfig();
		}
		else if (FuncReplaceId != num)
		{
			FuncReplaceId = num;
			val2 = val.Value;
			if (val2.FuncMenuIdListLength != 8)
			{
				Log.Instance.Error((ELogModule)59, (ELogAuthor)38, "[FunctionRoulette] 替换配置功能轮盘Id数量错误", new ReadOnlySpan<(string, object)>(("ReplaceId", (object)num)));
				return;
			}
			RouletteIdListReplace.Clear();
			List<int> rouletteIdListReplace = RouletteIdListReplace;
			val2 = val.Value;
			rouletteIdListReplace.AddRange(val2.GetFuncMenuIdListArray());
			Log.Instance.Info((ELogModule)59, (ELogAuthor)38, "[FunctionRoulette] 功能轮盘进入替换模式", new ReadOnlySpan<(string, object)>(("ReplaceId", (object)FuncReplaceId)));
		}
	}

	private void DisActiveFunctionRouletteReplaceConfig()
	{
		if (FuncReplaceId.HasValue)
		{
			Log.Instance.Info((ELogModule)59, (ELogAuthor)38, "[FunctionRoulette] 功能轮盘退出替换模式", new ReadOnlySpan<(string, object)>(("LastReplaceId", (object)FuncReplaceId)));
			FuncReplaceId = null;
		}
	}

	private List<AssemblyGridData> CreateAllAssemblyDataFunction()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		List<AssemblyFunctionGridData> list = new List<AssemblyFunctionGridData>();
		foreach (KeyValuePair<int, FuncMenuWheel> item in RouletteModel.Instance.UnlockFunctionDataMap)
		{
			int key = item.Key;
			FuncMenuWheel value = item.Value;
			if (value.ShowInAssembly)
			{
				AssemblyFunctionGridData assemblyFunctionGridData = new AssemblyFunctionGridData();
				assemblyFunctionGridData.GridType = ERouletteGridType.Function;
				assemblyFunctionGridData.IconPath = RouletteConfig.Instance.GetFuncMenuIconPathByConfig(value);
				assemblyFunctionGridData.Name = value.FuncName;
				assemblyFunctionGridData.Id = key;
				assemblyFunctionGridData.SortId = value.FuncMenuSequence;
				list.Add(assemblyFunctionGridData);
			}
		}
		list.Sort((AssemblyFunctionGridData dataA, AssemblyFunctionGridData dataB) => dataA.SortId - dataB.SortId);
		return new List<AssemblyGridData>(list);
	}
}
