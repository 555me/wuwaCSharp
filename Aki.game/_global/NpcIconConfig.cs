using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

[Config(0)]
public class NpcIconConfig : ConfigBase
{
	private readonly Dictionary<int, NpcHeadInfo> NpcIconConfigMap = new Dictionary<int, NpcHeadInfo>();

	private UCurveFloat? HeadStateScaleCurve;

	private UCurveFloat? DialogScaleCurve;

	private string? NpcIconSocketName = "";

	private int NpcIconLocationOffsetZ = -1;

	private int NpcIconHeadInfoLimitMinDistance = -1;

	private int NpcIconHeadInfoLimitMinDistanceSquaredInternal;

	private int NpcIconHeadInfoLimitMaxDistance = -1;

	private int NpcIconHeadInfoLimitMaxDistanceSquaredInternal;

	private int NpcIconHeadInfoNameLimitDistance = -1;

	private int PlayerInfoIconLocationOffsetZ = -1;

	private int PlayerInfoNameLimitDistance = -1;

	private int PlayerInfoIconLimitDistance = -1;

	private static NpcIconConfig? _Instance;

	public int NpcIconHeadInfoLimitMinDistanceSquared => NpcIconHeadInfoLimitMinDistanceSquaredInternal;

	public int NpcIconHeadInfoLimitMaxDistanceSquared => NpcIconHeadInfoLimitMaxDistanceSquaredInternal;

	public static NpcIconConfig Instance => _Instance;

	protected override bool OnInit()
	{
		GetNpcIconHeadInfoLimitMinDistance();
		GetNpcIconHeadInfoLimitMaxDistance();
		return true;
	}

	public float GetHeadStateScaleValue(float distance)
	{
		if (HeadStateScaleCurve == null)
		{
			HeadStateScaleCurve = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/UI/UIResources/UiWorld/Curve/NPCHeadStateScaleCurve.NPCHeadStateScaleCurve");
		}
		UCurveFloat? headStateScaleCurve = HeadStateScaleCurve;
		if (headStateScaleCurve == null)
		{
			return 1f;
		}
		return headStateScaleCurve.GetFloatValue(distance);
	}

	public float GetDialogScaleValue(float distance)
	{
		if (DialogScaleCurve == null)
		{
			DialogScaleCurve = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/UI/UIResources/UiWorld/Curve/NPCDialogScaleCurve.NPCDialogScaleCurve");
		}
		UCurveFloat? dialogScaleCurve = DialogScaleCurve;
		if (dialogScaleCurve == null)
		{
			return 1f;
		}
		return dialogScaleCurve.GetFloatValue(distance);
	}

	public string GetNpcIconSocketName()
	{
		if (string.IsNullOrEmpty(NpcIconSocketName))
		{
			NpcIconSocketName = ConfigCommonParamById.GetStringConfig("npcicon_socketname");
		}
		return NpcIconSocketName;
	}

	public int GetNpcIconLocationOffsetZ()
	{
		if (NpcIconLocationOffsetZ == -1)
		{
			NpcIconLocationOffsetZ = ConfigCommonParamById.GetIntConfig("npcicon_location_offsetz").GetValueOrDefault();
		}
		return NpcIconLocationOffsetZ;
	}

	public int GetNpcIconHeadInfoLimitMinDistance()
	{
		if (NpcIconHeadInfoLimitMinDistance == -1)
		{
			NpcIconHeadInfoLimitMinDistance = ConfigCommonParamById.GetIntConfig("npc_headinfo_limit_min_distance").GetValueOrDefault();
			NpcIconHeadInfoLimitMinDistanceSquaredInternal = NpcIconHeadInfoLimitMinDistance * NpcIconHeadInfoLimitMinDistance;
		}
		return NpcIconHeadInfoLimitMinDistance;
	}

	public int GetNpcIconHeadInfoLimitMaxDistance()
	{
		if (NpcIconHeadInfoLimitMaxDistance == -1)
		{
			NpcIconHeadInfoLimitMaxDistance = ConfigCommonParamById.GetIntConfig("npc_headinfo_limit_max_distance").GetValueOrDefault();
			NpcIconHeadInfoLimitMaxDistanceSquaredInternal = NpcIconHeadInfoLimitMaxDistance * NpcIconHeadInfoLimitMaxDistance;
		}
		return NpcIconHeadInfoLimitMaxDistance;
	}

	public int GetNpcIconHeadInfoNameLimitDistance()
	{
		if (NpcIconHeadInfoNameLimitDistance == -1)
		{
			NpcIconHeadInfoNameLimitDistance = ConfigCommonParamById.GetIntConfig("npc_headinfo_name_limit_distance").GetValueOrDefault();
		}
		return NpcIconHeadInfoNameLimitDistance;
	}

	public NpcHeadInfo GetNpcHeadInfo(int id)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigNpcHeadInfoById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)86, (ELogAuthor)10, "查找不到对应的NPC头顶信息数据，检查一下NPC头顶信息表格", new ReadOnlySpan<(string, object)>(("ID", (object)id)));
		}
		return config.Value;
	}

	public int GetPlayerInfoIconLocationOffsetZ()
	{
		if (PlayerInfoIconLocationOffsetZ == -1)
		{
			PlayerInfoIconLocationOffsetZ = ConfigCommonParamById.GetIntConfig("OnlinePlayerNameZOffset").GetValueOrDefault();
		}
		return PlayerInfoIconLocationOffsetZ;
	}

	public int GetPlayerInfoNameLimitDistance()
	{
		if (PlayerInfoNameLimitDistance == -1)
		{
			IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("OnlineTeammateDistanceThreshold");
			PlayerInfoNameLimitDistance = intArrayConfig[0] * 100;
			PlayerInfoIconLimitDistance = intArrayConfig[1] * 100;
		}
		return PlayerInfoNameLimitDistance;
	}

	public int GetPlayerInfoIconLimitDistance()
	{
		if (PlayerInfoIconLimitDistance == -1)
		{
			IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("OnlineTeammateDistanceThreshold");
			PlayerInfoNameLimitDistance = intArrayConfig[0] * 100;
			PlayerInfoIconLimitDistance = intArrayConfig[1] * 100;
		}
		return PlayerInfoIconLimitDistance;
	}

	protected override bool OnClear()
	{
		NpcIconConfigMap.Clear();
		NpcIconSocketName = null;
		HeadStateScaleCurve = null;
		DialogScaleCurve = null;
		return true;
	}

	public static NpcIconConfig GetOrCreateInstance()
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
		_Instance = new NpcIconConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static NpcIconConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
