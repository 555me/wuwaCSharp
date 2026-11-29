using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon.Define;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonEntranceConfig : ConfigBase
{
	private readonly Dictionary<EInstanceEntranceFlowType, InstanceDungeonEntranceFlowBase> FlowMap = new Dictionary<EInstanceEntranceFlowType, InstanceDungeonEntranceFlowBase>();

	private Dictionary<int, int>? EntranceMarkIdMap;

	private Dictionary<int, InstanceDungeonEntrance>? InstanceId2EntranceCfgInternal;

	private static InstanceDungeonEntranceConfig? _Instance;

	private Dictionary<int, InstanceDungeonEntrance> InstanceId2EntranceCfg
	{
		get
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (InstanceId2EntranceCfgInternal == null)
			{
				InstanceId2EntranceCfgInternal = new Dictionary<int, InstanceDungeonEntrance>();
				foreach (InstanceDungeonEntrance config in ConfigInstanceDungeonEntranceAll.GetConfigList(true))
				{
					InstanceDungeonEntrance current = config;
					Span<int> instanceDungeonListBytes = current.GetInstanceDungeonListBytes();
					for (int i = 0; i < instanceDungeonListBytes.Length; i++)
					{
						int key = instanceDungeonListBytes[i];
						InstanceId2EntranceCfgInternal[key] = current;
					}
				}
			}
			return InstanceId2EntranceCfgInternal;
		}
	}

	public static InstanceDungeonEntranceConfig Instance => _Instance;

	protected override bool OnInit()
	{
		FlowMap[EInstanceEntranceFlowType.Normal] = new InstanceDungeonEntranceFlowNormal();
		FlowMap[EInstanceEntranceFlowType.SkipEditFormation] = new InstanceDungeonEntranceFlowSkipEditFormation();
		FlowMap[EInstanceEntranceFlowType.Roguelike] = new InstanceDungeonEntranceFlowRoguelike();
		FlowMap[EInstanceEntranceFlowType.TowerDefense] = new InstanceDungeonEntranceFlowTowerDefense();
		FlowMap[EInstanceEntranceFlowType.Attached] = new InstanceDungeonEntranceFlowAttached();
		FlowMap[EInstanceEntranceFlowType.FarmGold] = new InstanceDungeonEntranceFlowFarmGold();
		FlowMap[EInstanceEntranceFlowType.MowingRisk] = new InstanceDungeonEntranceFlowMowingRisk();
		FlowMap[EInstanceEntranceFlowType.Abyss] = new InstanceDungeonEntranceFlowAbyss();
		FlowMap[EInstanceEntranceFlowType.TrapDefense] = new InstanceDungeonEntranceFlowTrapDefense();
		FlowMap[EInstanceEntranceFlowType.LordGym] = new InstanceDungeonEntranceFlowLordGym();
		FlowMap[EInstanceEntranceFlowType.AdamSmasher] = new InstanceDungeonEntranceFlowAdamSmasher();
		FlowMap[EInstanceEntranceFlowType.LordGymFirst] = new InstanceDungeonEntranceFlowLordGymFirst();
		FlowMap[EInstanceEntranceFlowType.LordGymSecond] = new InstanceDungeonEntranceFlowLordGymSecond();
		FlowMap[EInstanceEntranceFlowType.LordGymThird5] = new InstanceDungeonEntranceFlowLordGymThird5();
		FlowMap[EInstanceEntranceFlowType.RedNameMonster] = new InstanceDungeonEntranceFlowRedNameMonster();
		FlowMap[EInstanceEntranceFlowType.LordGymFourth] = new InstanceDungeonEntranceFlowLordGymFourth();
		return true;
	}

	public Nullable GetConfig(int id)
	{
		Nullable config = ConfigInstanceDungeonEntranceById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "获取副本入口配置错误", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public string? GetConfigValueByParam(int id, string? param, string tag)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig(id);
		if (!config.HasValue || param == null)
		{
			return null;
		}
		if (param == "MapBgPath")
		{
			InstanceDungeonEntrance value = config.Value;
			return value.MapBgPath;
		}
		Log.Instance.Error((ELogModule)168, (ELogAuthor)10, "配置的表格字段查询到的资源路径不是字符串类型", new ReadOnlySpan<(string, object)>(("配置的表格字段", (object)tag)));
		return null;
	}

	public int GetInstanceDungeonEntranceFlowId(int id)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig(id);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeonEntrance valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.FlowId;
		}
		int? num2 = num;
		if ((!num2.HasValue || num2.GetValueOrDefault() == 0) ? true : false)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "获取副本入口流程错误", new ReadOnlySpan<(string, object)>(("flowId", (object)num2)));
			num2 = 1;
		}
		return num2.Value;
	}

	public InstanceDungeonEntranceFlowBase? GetInstanceDungeonEntranceFlow(int id)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig(id);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeonEntrance valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.FlowId;
		}
		int? num2 = num;
		if ((!num2.HasValue || num2.GetValueOrDefault() == 0) ? true : false)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "获取副本入口流程错误", new ReadOnlySpan<(string, object)>(("flowId", (object)num2)));
			num2 = 1;
		}
		return FlowMap.GetValueOrDefault((EInstanceEntranceFlowType)num2.Value);
	}

	public void OnEditBattleViewClose()
	{
		foreach (InstanceDungeonEntranceFlowBase value in FlowMap.Values)
		{
			value.OnEditBattleViewClose();
		}
	}

	public int GetEntranceIdByMarkId(int markId)
	{
		if (!GetEntranceMarkIdMap().TryGetValue(markId, out var value))
		{
			return 0;
		}
		return value;
	}

	public bool CheckMarkIdLinkDungeonEntrance(int markId)
	{
		return GetEntranceIdByMarkId(markId) > 0;
	}

	public bool CheckMarkIdIsTowerEntrance(int markId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (!GetEntranceMarkIdMap().TryGetValue(markId, out var value))
		{
			return false;
		}
		Nullable config = GetConfig(value);
		InstanceDungeonEntrance valueOrDefault;
		if (config.HasValue)
		{
			valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.FlowId == 4)
			{
				goto IL_0078;
			}
		}
		if (config.HasValue)
		{
			valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.FlowId == 3)
			{
				goto IL_0078;
			}
		}
		if (!config.HasValue)
		{
			return false;
		}
		valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.FlowId == 5;
		IL_0078:
		return true;
	}

	public bool CheckMarkIdIsShipTowerEntrance(int markId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!GetEntranceMarkIdMap().TryGetValue(markId, out var value))
		{
			return false;
		}
		Nullable config = GetConfig(value);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeonEntrance valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.FlowId == 11;
	}

	public bool CheckMarkIdIsRoguelike(int markId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!GetEntranceMarkIdMap().TryGetValue(markId, out var value))
		{
			return false;
		}
		Nullable config = GetConfig(value);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeonEntrance valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.FlowId == 6;
	}

	public bool CheckMarkIdIsRogueRes(int markId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!GetEntranceMarkIdMap().TryGetValue(markId, out var value))
		{
			return false;
		}
		Nullable config = GetConfig(value);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeonEntrance valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.FlowId == 14;
	}

	public bool CheckInstanceIdIsTowerDefense(int instanceId)
	{
		if (!InstanceId2EntranceCfg.TryGetValue(instanceId, out var value))
		{
			return false;
		}
		return value.FlowId == 8;
	}

	public bool CheckMarkIdIsWheelTower(int markId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!GetEntranceMarkIdMap().TryGetValue(markId, out var value))
		{
			return false;
		}
		Nullable config = GetConfig(value);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeonEntrance valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.FlowId == 17;
	}

	public int GetEntranceIdByInstanceId(int instanceId)
	{
		if (!InstanceId2EntranceCfg.TryGetValue(instanceId, out var value))
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)65, $"未找到副本入口，请检查副本表配置，instanceId: {instanceId}", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		return value.Id;
	}

	public Dictionary<int, int> GetEntranceMarkIdMap()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (EntranceMarkIdMap == null)
		{
			EntranceMarkIdMap = new Dictionary<int, int>();
			foreach (InstanceDungeonEntrance config in ConfigInstanceDungeonEntranceAll.GetConfigList(true))
			{
				InstanceDungeonEntrance current = config;
				if (current.MarkId != 0)
				{
					EntranceMarkIdMap[current.MarkId] = current.Id;
				}
			}
		}
		return EntranceMarkIdMap;
	}

	public static InstanceDungeonEntranceConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new InstanceDungeonEntranceConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InstanceDungeonEntranceConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
