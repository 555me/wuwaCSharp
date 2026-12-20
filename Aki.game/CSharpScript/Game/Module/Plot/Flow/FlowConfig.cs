using System;
using System.Collections.Generic;
using System.IO;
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
		private readonly string FlowListName;

		private readonly ByteBuffer Bb;

		private readonly int FlowSlots;

		private readonly int DataOffset;

		private long LastStateKey = long.MinValue;

		private IStateInfo? LastState;

		[StaticVariableRuleIgnore]
		private static readonly Stat FlowIndexStat = Stat.Create("Flow.Index", "", "");

		public FlowListFbIndex(string flowListName, ByteBuffer bb)
		{
			FlowListName = flowListName;
			Bb = bb;
			if (bb.Length < 16 || bb.GetUint(0) != 1213680710)
			{
				throw new InvalidDataException($"FlowList 缺少索引头: {flowListName}, length={bb.Length}");
			}
			DataOffset = bb.GetInt(4);
			FlowSlots = bb.GetInt(8);
			int num = bb.GetInt(12);
			if (FlowSlots < 0 || num < 0 || DataOffset != 16 + 12L * (long)FlowSlots + 4L * (long)num || DataOffset >= bb.Length)
			{
				throw new InvalidDataException($"FlowList 索引头不合法: {flowListName}, length={bb.Length}, dataOffset={DataOffset}");
			}
		}

		public IFlowInfo? GetFlow(int flowId)
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			if ((uint)flowId >= (uint)FlowSlots)
			{
				return null;
			}
			int num = Bb.GetInt(16 + 12 * flowId);
			if (num == 0)
			{
				return null;
			}
			if (num < DataOffset || num >= Bb.Length)
			{
				throw new InvalidDataException($"FlowIndex flow offset 越界: {FlowListName}, flowId={flowId}, offset={num}, length={Bb.Length}");
			}
			IFlowInfo val = default;
			IFlowInfo value = val.__assign(num, Bb);
			if (value.Id != flowId)
			{
				throw new InvalidDataException($"FlowIndex flow 对不上: {FlowListName}, flowId={flowId}, actual={value.Id}");
			}
			return IFlowInfo.Create(IFlowInfo.Create((Nullable)value));
		}

		public IStateInfo? GetState(int flowId, int stateId)
		{
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			long num = ((long)flowId << 32) | (uint)stateId;
			if (LastStateKey == num && LastState != null)
			{
				return LastState;
			}
			if ((uint)flowId >= (uint)FlowSlots)
			{
				return null;
			}
			int num2 = 16 + 12 * flowId;
			int num3 = Bb.GetInt(num2 + 4);
			uint num4 = Bb.GetUint(num2 + 8);
			if (num3 == 0 && num4 == 0)
			{
				return null;
			}
			int num5 = 16 + 12 * FlowSlots;
			if (num3 < num5 || num4 == 0 || num4 > (DataOffset - num3) / 4)
			{
				throw new InvalidDataException($"FlowIndex state 段越界: {FlowListName}, flowId={flowId}");
			}
			if ((uint)stateId >= num4)
			{
				return null;
			}
			int num6 = Bb.GetInt(num3 + 4 * stateId);
			if (num6 == 0)
			{
				return null;
			}
			if (num6 < DataOffset || num6 >= Bb.Length)
			{
				throw new InvalidDataException($"FlowIndex state offset 越界: {FlowListName}, flowId={flowId}, stateId={stateId}, offset={num6}, length={Bb.Length}");
			}
			IStateInfo val = default;
			IStateInfo value = val.__assign(num6, Bb);
			if (value.Id != stateId)
			{
				throw new InvalidDataException($"FlowIndex state 对不上: {FlowListName}, flowId={flowId}, stateId={stateId}, actual={value.Id}");
			}
			IStateInfo val2 = IStateInfo.Create(IStateInfo.Create((Nullable)value));
			LastStateKey = num;
			LastState = val2;
			return val2;
		}
	}

	private Dictionary<string, FlowListData>? CacheFlowListMap;

	private string FlowListFbPath = UBlueprintPathsLibrary.ProjectContentDir() + "Aki/Config/UniverseEditorConfig/FlowLists/";

	private const int FLOW_LIST_FB_LRU_CAPACITY = 20;

	private readonly string?[] FlowListFbKeys = new string[20];

	private readonly FlowListFbIndex?[] FlowListFbValues = new FlowListFbIndex[20];

	private int FlowListFbCount;

	private const int FLOW_INDEX_HEADER_SIZE = 16;

	private const uint FLOW_INDEX_MAGIC = 1213680710u;

	private const int FLOW_ENTRY_SIZE = 12;

	private const int STATE_ENTRY_SIZE = 4;

	private static FlowConfig? _Instance;

	public static FlowConfig Instance => _Instance;

	private FlowListFbIndex? GetFlowListFbIndex(string flowListName)
	{
		for (int i = 0; i < FlowListFbCount; i++)
		{
			if (FlowListFbKeys[i] != flowListName)
			{
				continue;
			}
			FlowListFbIndex result = FlowListFbValues[i];
			if (i > 0)
			{
				string text = FlowListFbKeys[i];
				FlowListFbIndex flowListFbIndex = FlowListFbValues[i];
				for (int num = i; num > 0; num--)
				{
					FlowListFbKeys[num] = FlowListFbKeys[num - 1];
					FlowListFbValues[num] = FlowListFbValues[num - 1];
				}
				FlowListFbKeys[0] = text;
				FlowListFbValues[0] = flowListFbIndex;
			}
			return result;
		}
		FlowListFbIndex flowListFbIndex2 = LoadFlowListFromFb(flowListName);
		if (flowListFbIndex2 == null)
		{
			return null;
		}
		for (int num2 = ((FlowListFbCount < 20) ? FlowListFbCount : 19); num2 > 0; num2--)
		{
			FlowListFbKeys[num2] = FlowListFbKeys[num2 - 1];
			FlowListFbValues[num2] = FlowListFbValues[num2 - 1];
		}
		FlowListFbKeys[0] = flowListName;
		FlowListFbValues[0] = flowListFbIndex2;
		if (FlowListFbCount < 20)
		{
			FlowListFbCount++;
		}
		return flowListFbIndex2;
	}

	private void ClearFlowListFbCache()
	{
		Array.Clear(FlowListFbKeys);
		Array.Clear(FlowListFbValues);
		FlowListFbCount = 0;
	}

	protected override bool OnInit()
	{
		CacheFlowListMap = new Dictionary<string, FlowListData>();
		return true;
	}

	protected override bool OnClear()
	{
		CacheFlowListMap = null;
		FlowListData.AudioCache = null;
		ClearFlowListFbCache();
		return true;
	}

	private FlowListFbIndex? LoadFlowListFromFb(string flowListName)
	{
		string text = FlowListFbPath + flowListName + ".bytes";
		ByteBuffer val = FbFileLoader.LoadBytes(text);
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("filePath", text);
			buffer[1] = ("flowListName", flowListName);
			instance.Error((ELogModule)115, (ELogAuthor)19, "LoadFlowListFromFb的剧情配置不存在", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return new FlowListFbIndex(flowListName, val);
	}

	private IFlowInfo? GetFbFlowInfo(string flowListName, int flowId)
	{
		IFlowInfo? obj = GetFlowListFbIndex(flowListName)?.GetFlow(flowId);
		if (obj == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("flowListName", flowListName);
			buffer[1] = ("flowId", flowId);
			instance.Error((ELogModule)115, (ELogAuthor)19, "找不到剧情配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		return obj;
	}

	private IStateInfo? GetFbFlowState(string flowListName, int flowId, int stateId)
	{
		IStateInfo? obj = GetFlowListFbIndex(flowListName)?.GetState(flowId, stateId);
		if (obj == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("FlowId", flowId);
			buffer[1] = ("StateId", stateId);
			instance.Error((ELogModule)115, (ELogAuthor)19, "无法找到对应剧情的状态", (ReadOnlySpan<(string, object)>)buffer);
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
			instance.Error((ELogModule)115, (ELogAuthor)19, "找不到剧情配置", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		ActionInfo? val = list.Find((ActionInfo action) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			return (int)action.Name == 87;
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

	public bool GetFlowStateUseConditionalText(string flowListName, int flowId, int stateId)
	{
		IStateInfo? fbFlowState = GetFbFlowState(flowListName, flowId, stateId);
		return ((fbFlowState != null) ? fbFlowState.UseConditionalText : ((bool?)null)) == true;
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
