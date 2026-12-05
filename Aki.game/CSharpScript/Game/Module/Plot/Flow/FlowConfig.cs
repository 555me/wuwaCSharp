using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Action;
using CSharpScript.Game.Common;
using Google.FlatBuffers;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Flow;

public class FlowConfig : ConfigBase
{
	private sealed class FlowListFbIndex
	{
		private readonly Dictionary<int, IFlowInfo> _flowMap = new Dictionary<int, IFlowInfo>();

		private readonly Dictionary<int, Dictionary<int, IStateInfo>> _stateMapByFlow = new Dictionary<int, Dictionary<int, IStateInfo>>();

		public FlowListFbIndex(IFlowListInfo flowList)
		{
			if (flowList.Flows == null)
			{
				return;
			}
			foreach (IFlowInfo flow in flowList.Flows)
			{
				_flowMap[flow.Id] = flow;
				Dictionary<int, IStateInfo> dictionary = new Dictionary<int, IStateInfo>();
				if (flow.States != null)
				{
					foreach (IStateInfo state in flow.States)
					{
						dictionary[state.Id] = state;
					}
				}
				_stateMapByFlow[flow.Id] = dictionary;
			}
		}

		public IFlowInfo? GetFlow(int flowId)
		{
			if (!_flowMap.TryGetValue(flowId, out IFlowInfo value))
			{
				return null;
			}
			return value;
		}

		public IStateInfo? GetState(int flowId, int stateId)
		{
			if (!_stateMapByFlow.TryGetValue(flowId, out Dictionary<int, IStateInfo> value) || !value.TryGetValue(stateId, out var value2))
			{
				return null;
			}
			return value2;
		}
	}

	private Dictionary<string, FlowListData>? CacheFlowListMap;

	private string FlowListFbPath = UBlueprintPathsLibrary.ProjectContentDir() + "Aki/Config/UniverseEditorConfig/FlowLists/";

	private const int FLOW_LIST_FB_LRU_CAPACITY = 20;

	private CacheLru<string, FlowListFbIndex>? FlowListFbLruInternal;

	private static FlowConfig? _Instance;

	private CacheLru<string, FlowListFbIndex> FlowListFbLru => FlowListFbLruInternal ?? (FlowListFbLruInternal = new CacheLru<string, FlowListFbIndex>(20, (Func<string, FlowListFbIndex>)LoadFlowListFromFb));

	public static FlowConfig Instance => _Instance;

	protected override bool OnInit()
	{
		CacheFlowListMap = new Dictionary<string, FlowListData>();
		return true;
	}

	protected override bool OnClear()
	{
		CacheFlowListMap = null;
		FlowListData.AudioCache = null;
		return true;
	}

	private FlowListFbIndex? LoadFlowListFromFb(string flowListName)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		string text = FlowListFbPath + flowListName + ".bytes";
		ByteBuffer val = FbFileLoader.LoadBytes(text);
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("filePath", text);
			buffer[1] = ("flowListName", flowListName);
			instance.Error((ELogModule)112, (ELogAuthor)19, "LoadFlowListFromFb的剧情配置不存在", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		IFlowListInfo val2 = IFlowListInfo.Create(IFlowListInfo.Create((Nullable)IFlowListInfo.GetRootAsIFlowListInfo(val)));
		if (val2 != null)
		{
			return new FlowListFbIndex(val2);
		}
		return null;
	}

	private IFlowInfo? GetFbFlowInfo(string flowListName, int flowId)
	{
		IFlowInfo? obj = FlowListFbLru.Get(flowListName)?.GetFlow(flowId);
		if (obj == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("flowListName", flowListName);
			buffer[1] = ("flowId", flowId);
			instance.Error((ELogModule)112, (ELogAuthor)19, "找不到剧情配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		return obj;
	}

	private IStateInfo? GetFbFlowState(string flowListName, int flowId, int stateId)
	{
		IStateInfo? obj = FlowListFbLru.Get(flowListName)?.GetState(flowId, stateId);
		if (obj == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("FlowId", flowId);
			buffer[1] = ("StateId", stateId);
			instance.Error((ELogModule)112, (ELogAuthor)19, "无法找到对应剧情的状态", (ReadOnlySpan<(string, object)>)buffer);
		}
		return obj;
	}

	public ShowTalk? GetRandomFlow(string flowListName, int flowId, string? ownerName, int? flowState = null)
	{
		List<ActionInfo> list = null;
		if (flowState.HasValue && flowState != 0)
		{
			list = GetFlowStateActions(flowListName, flowId, flowState.Value);
		}
		if (list == null)
		{
			list = GetRandomStateActions(flowListName, flowId, ownerName);
		}
		if (list == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("flowListName", flowListName);
			buffer[1] = ("flowId", flowId);
			instance.Error((ELogModule)112, (ELogAuthor)19, "找不到剧情配置", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		ActionInfo? val = list.Find((ActionInfo action) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			return (int)action.Name == 85;
		});
		ActionParams obj = ((val != null) ? val.Params : null);
		return (ShowTalk?)(object)((obj is ShowTalk) ? obj : null);
	}

	public List<ActionInfo>? GetFlowStateActions(string flowListName, int flowId, int stateId)
	{
		IStateInfo? fbFlowState = GetFbFlowState(flowListName, flowId, stateId);
		if (fbFlowState == null)
		{
			return null;
		}
		return fbFlowState.Actions;
	}

	public bool? GetFlowNeedLoad(string flowListName, int flowId, int stateId)
	{
		IStateInfo? fbFlowState = GetFbFlowState(flowListName, flowId, stateId);
		if (fbFlowState == null)
		{
			return null;
		}
		return fbFlowState.IsPreloadFlow;
	}

	public bool? GetFlowStateKeepMusic(string flowListName, int flowId, int stateId)
	{
		IStateInfo? fbFlowState = GetFbFlowState(flowListName, flowId, stateId);
		return ((fbFlowState != null) ? fbFlowState.KeepBgm : ((bool?)null)) == true;
	}

	public bool GetFlowIsClientFlow(string flowListName, int flowId, int stateId)
	{
		IStateInfo? fbFlowState = GetFbFlowState(flowListName, flowId, stateId);
		return ((fbFlowState != null) ? fbFlowState.IsClientFlow : ((bool?)null)) == true;
	}

	public IStateProgramSpecialProcessChangeTeamOptimization? GetFlowProgramSpecialProcess(string flowListName, int flowId, int stateId)
	{
		IStateInfo? fbFlowState = GetFbFlowState(flowListName, flowId, stateId);
		if (fbFlowState == null)
		{
			return null;
		}
		return fbFlowState.ProgramSpecialProcess;
	}

	private Nullable GetDbStateInfo(string flowListName, int flowId, int stateId)
	{
		string text = $"{flowListName}_{flowId}_{stateId}";
		Nullable config = ConfigFlowStateByStateKey.GetConfig(text, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)33, (ELogAuthor)19, "无法找到对应剧情配置", new ReadOnlySpan<(string, object)>(("stateKey", (object)text)));
		}
		return config;
	}

	private List<ActionInfo>? GetRandomStateActions(string flowListName, int flowId, string? ownerName)
	{
		IFlowInfo fbFlowInfo = GetFbFlowInfo(flowListName, flowId);
		if (((fbFlowInfo != null) ? fbFlowInfo.States : null) == null || fbFlowInfo.States.Count == 0)
		{
			return null;
		}
		IStateInfo randomArrayItem = ObjectUtils.GetRandomArrayItem<IStateInfo>((IList<IStateInfo>)fbFlowInfo.States);
		if (randomArrayItem == null)
		{
			return null;
		}
		return randomArrayItem.Actions;
	}

	private IStateInfo? GetJsonStateInfo(string flowListName, int flowId, int stateId, string? ownerName = null)
	{
		IFlowInfo flowInfo = GetFlowInfo(flowListName, flowId, ownerName);
		if (flowInfo == null)
		{
			return null;
		}
		IStateInfo val = null;
		if (flowInfo.States != null)
		{
			foreach (IStateInfo state in flowInfo.States)
			{
				if (state.Id == stateId)
				{
					val = state;
					break;
				}
			}
		}
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("FlowId", flowId);
			buffer[1] = ("StateId", stateId);
			instance.Warn((ELogModule)33, (ELogAuthor)19, "[StartFlow] 无法找到对应剧情的状态", (ReadOnlySpan<(string, object)>)buffer);
		}
		return val;
	}

	private FlowListData? GetFlowListData(string flowListName, string? ownerName = null)
	{
		if (CacheFlowListMap == null)
		{
			CacheFlowListMap = new Dictionary<string, FlowListData>();
		}
		if (!CacheFlowListMap.TryGetValue(flowListName, out FlowListData value))
		{
			IFlowListInfo flowListInfo = PublicUtil.Instance.GetFlowListInfo(flowListName);
			if (flowListInfo == null || flowListInfo.Flows == null || flowListInfo.Flows.Count == 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Value", flowListName);
				buffer[1] = ("Name", ownerName);
				instance.Error((ELogModule)33, (ELogAuthor)30, "FlowListName配置错误", (ReadOnlySpan<(string, object)>)buffer);
				return null;
			}
			value = new FlowListData();
			value.Init(flowListInfo);
			CacheFlowListMap[flowListName] = value;
			PublicUtil.Instance.RegisterFlowTextLocalConfig(flowListName);
		}
		value.UpdateTime();
		return value;
	}

	private IFlowInfo? GetFlowInfo(string flowListName, int flowId, string? ownerName = null)
	{
		FlowListData flowListData = GetFlowListData(flowListName, ownerName);
		if (flowListData == null)
		{
			return null;
		}
		IFlowInfo? flowInfo = flowListData.GetFlowInfo(flowId);
		if (flowInfo == null)
		{
			Log.Instance.Warn((ELogModule)33, (ELogAuthor)7, "[PlotController.StartPlotNetwork] 无法找到对应剧情", new ReadOnlySpan<(string, object)>(("PlotName", (object)flowId)));
		}
		return flowInfo;
	}

	private void ReadAudioConfig()
	{
		_ = GlobalData.IsPlayInEditor;
	}

	public void ResetLocalFlowConfig()
	{
		CacheFlowListMap?.Clear();
	}

	public static FlowConfig GetOrCreateInstance()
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
		_Instance = new FlowConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FlowConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
