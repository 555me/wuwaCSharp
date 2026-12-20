using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class AutoRunModel : ModelBase
{
	private EAutoRunState AutoRunState;

	private EAutoRunMode AutoRunMode;

	private BtType GmSkipTreeType;

	private int GmSkipTreeConfigId;

	private int GmSkipNodeId;

	public bool ShouldTpAfterSkip;

	public bool ShouldFastSkip;

	private readonly Dictionary<int, TeleportInfo> OverrideTpInfos = new Dictionary<int, TeleportInfo>();

	private readonly Dictionary<int, TeleportInfo> GuaranteeTpInfos = new Dictionary<int, TeleportInfo>();

	private readonly Dictionary<int, GmDataLayerInfo> CachedDataLayerInfos = new Dictionary<int, GmDataLayerInfo>();

	private static AutoRunModel? _Instance;

	public static AutoRunModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		AutoRunMode = EAutoRunMode.Disabled;
		GmSkipTreeType = (BtType)0;
		GmSkipTreeConfigId = 0;
		GmSkipNodeId = 0;
		return true;
	}

	protected override bool OnClear()
	{
		ClearAllOverrideTpInfo();
		ClearAllGuaranteeTpInfo();
		ClearCachedDataLayerInfo();
		return true;
	}

	public EAutoRunState GetAutoRunState()
	{
		return AutoRunState;
	}

	public void SetAutoRunState(EAutoRunState autoRunState)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("原AutoRunState", AutoRunState);
		buffer[1] = ("新AutoRunState", autoRunState);
		instance.Info((ELogModule)51, (ELogAuthor)40, "[Gm一键推进] AutoRunState改变", (ReadOnlySpan<(string, object)>)buffer);
		if (AutoRunState != autoRunState)
		{
			AutoRunState = autoRunState;
			SundryModel.Instance.IsBlockTips = IsInLogicTreeGmMode();
			GuideModel.Instance.SetGmLock(IsInLogicTreeGmMode());
			EventSystem.Instance.Emit(EEventName.GmAutoModeChange, autoRunState);
		}
	}

	public bool IsInLogicTreeGmMode()
	{
		if (AutoRunMode != EAutoRunMode.Disabled)
		{
			return AutoRunState == EAutoRunState.Running;
		}
		return false;
	}

	public bool IsInAfterRunningState()
	{
		if (AutoRunMode != EAutoRunMode.Disabled)
		{
			return AutoRunState == EAutoRunState.AfterRunning;
		}
		return false;
	}

	public bool IsInServerControlGmMode()
	{
		return AutoRunMode == EAutoRunMode.ServerControlledSkip;
	}

	public EAutoRunMode GetAutoRunMode()
	{
		return AutoRunMode;
	}

	public void SetAutoRunMode(EAutoRunMode gmAutoMode, BtType treeType = (BtType)0, int treeConfigId = 0, int nodeId = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		AutoRunMode = gmAutoMode;
		GmSkipTreeType = treeType;
		GmSkipTreeConfigId = treeConfigId;
		GmSkipNodeId = nodeId;
	}

	public void StopAutoRunAndClearInfo()
	{
		SetAutoRunState(EAutoRunState.Stopped);
		ClearAutoRunInfo();
	}

	public void ClearAutoRunInfo()
	{
		SetAutoRunMode(EAutoRunMode.Disabled, (BtType)0);
		ShouldFastSkip = false;
		ShouldTpAfterSkip = false;
		ShouldTpAfterSkip = false;
		ClearAllOverrideTpInfo();
		ClearAllGuaranteeTpInfo();
		ClearCachedDataLayerInfo();
	}

	public BtType GetGmSkipTreeType()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GmSkipTreeType;
	}

	public int GetGmSkipTreeConfigId()
	{
		return GmSkipTreeConfigId;
	}

	public int GetGmSkipNodeId()
	{
		return GmSkipNodeId;
	}

	public TeleportInfo? GetGuaranteeTpInfo(int? instanceId = null)
	{
		int key = instanceId ?? CreatureModel.Instance.GetInstanceId();
		if (!GuaranteeTpInfos.TryGetValue(key, out TeleportInfo value))
		{
			return null;
		}
		return value;
	}

	public void SetGuaranteeTpInfo(TeleportInfo? tpInfo, int? instanceId = null)
	{
		int key = instanceId ?? CreatureModel.Instance.GetInstanceId();
		if (tpInfo != null)
		{
			GuaranteeTpInfos[key] = tpInfo;
		}
		else
		{
			GuaranteeTpInfos.Remove(key);
		}
	}

	public void ClearAllGuaranteeTpInfo()
	{
		GuaranteeTpInfos.Clear();
	}

	public TeleportInfo? GetOverrideTpInfo(int? instanceId = null)
	{
		int key = instanceId ?? CreatureModel.Instance.GetInstanceId();
		if (!OverrideTpInfos.TryGetValue(key, out TeleportInfo value))
		{
			return null;
		}
		return value;
	}

	public void SetOverrideTpInfo(TeleportInfo? tpInfo, int? instanceId = null)
	{
		int key = instanceId ?? CreatureModel.Instance.GetInstanceId();
		if (tpInfo != null)
		{
			OverrideTpInfos[key] = tpInfo;
		}
		else
		{
			OverrideTpInfos.Remove(key);
		}
	}

	public void ClearAllOverrideTpInfo()
	{
		OverrideTpInfos.Clear();
	}

	public GmDataLayerInfo? GetCachedDataLayerInfo(int? instanceId = null)
	{
		int key = instanceId ?? CreatureModel.Instance.GetInstanceId();
		if (!CachedDataLayerInfos.TryGetValue(key, out GmDataLayerInfo value))
		{
			return null;
		}
		return value;
	}

	public void UpdateCachedDataLayerInfo(IList<int> newLoads, IList<int> newUnloads, int? instanceId = null)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (newLoads.Count == 0 && newUnloads.Count == 0)
		{
			return;
		}
		int key = instanceId ?? CreatureModel.Instance.GetInstanceId();
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		DataLayerConfig value;
		foreach (int newLoad in newLoads)
		{
			Nullable config = ConfigDataLayerConfigById.GetConfig(newLoad, true);
			if (config.HasValue)
			{
				value = config.Value;
				list.Add(value.DataLayer);
			}
		}
		foreach (int newUnload in newUnloads)
		{
			Nullable config2 = ConfigDataLayerConfigById.GetConfig(newUnload, true);
			if (config2.HasValue)
			{
				value = config2.Value;
				list2.Add(value.DataLayer);
			}
		}
		GmDataLayerInfo gmDataLayerInfo = (CachedDataLayerInfos.TryGetValue(key, out GmDataLayerInfo value2) ? value2 : null);
		if (gmDataLayerInfo == null)
		{
			gmDataLayerInfo = new GmDataLayerInfo(new HashSet<string>(), new HashSet<string>());
			CachedDataLayerInfos[key] = gmDataLayerInfo;
		}
		foreach (string item in list)
		{
			gmDataLayerInfo.LoadDataLayers.Add(item);
			gmDataLayerInfo.UnloadDataLayers.Remove(item);
		}
		foreach (string item2 in list2)
		{
			gmDataLayerInfo.UnloadDataLayers.Add(item2);
			gmDataLayerInfo.LoadDataLayers.Remove(item2);
		}
	}

	public void UpdateCachedDataLayerInfo(IList<string> newLoads, IList<string> newUnloads, int? instanceId = null)
	{
		if (newLoads.Count == 0 && newUnloads.Count == 0)
		{
			return;
		}
		int key = instanceId ?? CreatureModel.Instance.GetInstanceId();
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (string newLoad in newLoads)
		{
			list.Add(newLoad);
		}
		foreach (string newUnload in newUnloads)
		{
			list2.Add(newUnload);
		}
		GmDataLayerInfo gmDataLayerInfo = (CachedDataLayerInfos.TryGetValue(key, out GmDataLayerInfo value) ? value : null);
		if (gmDataLayerInfo == null)
		{
			gmDataLayerInfo = new GmDataLayerInfo(new HashSet<string>(), new HashSet<string>());
			CachedDataLayerInfos[key] = gmDataLayerInfo;
		}
		foreach (string item in list)
		{
			gmDataLayerInfo.LoadDataLayers.Add(item);
			gmDataLayerInfo.UnloadDataLayers.Remove(item);
		}
		foreach (string item2 in list2)
		{
			gmDataLayerInfo.UnloadDataLayers.Add(item2);
			gmDataLayerInfo.LoadDataLayers.Remove(item2);
		}
	}

	public void ClearCachedDataLayerInfo()
	{
		CachedDataLayerInfos.Clear();
	}

	public static AutoRunModel GetOrCreateInstance()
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
		_Instance = new AutoRunModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AutoRunModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
