using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.Module.Plot.Flow;

public class FlowContext : IStaticVariableResetter
{
	private static Pool<FlowContext>? _pool;

	public bool IsServerNotify;

	public string FlowListName;

	public int FlowId;

	public int FlowStateId;

	public GeneralContext? Context;

	public int CurActionId;

	public bool IsWaitRenderData;

	public int CurSubActionId;

	public ShowTalk? CurShowTalk;

	public int CurShowTalkActionId;

	public int CurTalkId;

	public int CurOptionId;

	public bool IsBackground;

	public bool IsSegmentSkipping;

	public bool HasSkipped;

	public bool IsFadeSkip;

	public bool IsBreakdown;

	public bool HasClientError;

	public bool IsServerEnd;

	public bool IsAsync;

	public long FlowIncId;

	public bool HasAdjustCamera;

	public bool CanSkip;

	public List<TalkRecord> TalkHistory;

	public Dictionary<int, Dictionary<int, int>> OptionsHistory;

	public List<(int, List<(int, int)>)> OptionsCollection;

	public UiParam? UiParam;

	public string? FormatIdInner;

	public Vector? Pos;

	public List<ActionRecord> RollbackRecord;

	public bool KeepMainRolePose;

	public bool SeamlessPlot;

	public ESeamlessFinalizeFlag DeferredFinalizeFlags;

	public List<string>? NeedPreloadUiSequenceData;

	public Nullable PromptStyle;

	public Action? Callback;

	public static Pool<FlowContext> Pool => _pool;

	public string FormatId
	{
		get
		{
			if (FormatIdInner == null)
			{
				FormatIdInner = $"{FlowListName},{FlowId},{FlowStateId}";
			}
			return FormatIdInner;
		}
	}

	static FlowContext()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public FlowContext()
	{
		IsServerNotify = false;
		FlowListName = "";
		FlowId = 0;
		FlowStateId = 0;
		Context = null;
		CurActionId = 0;
		IsWaitRenderData = true;
		CurSubActionId = 0;
		CurShowTalk = null;
		CurShowTalkActionId = 0;
		CurTalkId = -1;
		CurOptionId = -1;
		IsBackground = false;
		IsSegmentSkipping = false;
		HasSkipped = false;
		IsFadeSkip = false;
		IsBreakdown = false;
		HasClientError = false;
		IsServerEnd = false;
		IsAsync = false;
		FlowIncId = 0L;
		HasAdjustCamera = false;
		CanSkip = false;
		TalkHistory = new List<TalkRecord>();
		OptionsHistory = new Dictionary<int, Dictionary<int, int>>();
		OptionsCollection = new List<(int, List<(int, int)>)>();
		UiParam = null;
		FormatIdInner = null;
		Pos = null;
		RollbackRecord = new List<ActionRecord>();
		KeepMainRolePose = false;
		SeamlessPlot = false;
		DeferredFinalizeFlags = ESeamlessFinalizeFlag.None;
		NeedPreloadUiSequenceData = null;
		PromptStyle = null;
		Callback = null;
	}

	public void Init(PlotInfo p, bool isSkip)
	{
		Clear();
		IsServerNotify = p.IsServerNotify;
		FlowIncId = p.FlowIncId;
		FlowListName = p.FlowListName;
		FlowId = p.FlowId;
		IsBackground = isSkip;
		IsBreakdown = p.IsBreakdown;
		Context = p.Context;
		IsAsync = p.IsAsync;
		UiParam = p.UiParam;
		FlowStateId = p.StateId.GetValueOrDefault();
		Pos = p.Pos;
		KeepMainRolePose = p.KeepMainRolePose;
		SeamlessPlot = p.Seamless;
		IsServerEnd = p.IsServerEnd;
		if (p.PreloadSequenceUiData != null)
		{
			NeedPreloadUiSequenceData = new List<string>();
			NeedPreloadUiSequenceData.AddRange(p.PreloadSequenceUiData);
		}
		PromptStyle = p.PromptStyle;
		Callback = p.Callback;
	}

	private void Clear()
	{
		FlowIncId = -1L;
		Context = null;
		CurActionId = 0;
		CurSubActionId = 0;
		IsAsync = false;
		CurShowTalk = null;
		CurTalkId = -1;
		CurOptionId = -1;
		IsBackground = false;
		IsSegmentSkipping = false;
		HasSkipped = false;
		IsBreakdown = false;
		HasClientError = false;
		IsServerEnd = false;
		HasAdjustCamera = false;
		TalkHistory.Clear();
		OptionsHistory.Clear();
		OptionsCollection.Clear();
		UiParam = null;
		FlowListName = "";
		FlowId = 0;
		FlowStateId = 0;
		FormatIdInner = null;
		CanSkip = false;
		CurShowTalkActionId = 0;
		IsFadeSkip = false;
		Pos = null;
		RollbackRecord.Clear();
		KeepMainRolePose = false;
		SeamlessPlot = false;
		DeferredFinalizeFlags = ESeamlessFinalizeFlag.None;
		NeedPreloadUiSequenceData = null;
		PromptStyle = null;
		Callback = null;
	}

	public void AddDeferredFinalizeFlag(ESeamlessFinalizeFlag flag)
	{
		DeferredFinalizeFlags |= flag;
	}

	public ESeamlessFinalizeFlag ConsumeDeferredFinalizeFlags()
	{
		ESeamlessFinalizeFlag deferredFinalizeFlags = DeferredFinalizeFlags;
		DeferredFinalizeFlags = ESeamlessFinalizeFlag.None;
		return deferredFinalizeFlags;
	}

	public static FlowContext Create()
	{
		return Pool.Get() ?? Pool.Create();
	}

	public void Recycle()
	{
		Clear();
		Pool.Put(this);
	}

	public void LogError(string text, params ReadOnlySpan<(string, object?)> pairs)
	{
		Log instance = Log.Instance;
		string text2 = "[Flow] " + text;
		ReadOnlySpan<(string, object)> readOnlySpan = pairs;
		int num = 0;
		(string, object)[] array = new (string, object)[5 + readOnlySpan.Length];
		readOnlySpan.CopyTo(new Span<(string, object)>(array).Slice(num, readOnlySpan.Length));
		num += readOnlySpan.Length;
		array[num] = ("IncId", FlowIncId);
		num++;
		array[num] = ("Id", FormatId);
		num++;
		array[num] = ("ActionId", CurActionId);
		num++;
		array[num] = ("SubActionId", CurSubActionId);
		num++;
		array[num] = ("TalkId", CurTalkId);
		instance.Error((ELogModule)112, (ELogAuthor)27, text2, new ReadOnlySpan<(string, object)>(array));
	}

	public static void CreateStaticDefaultValue()
	{
		_pool = new Pool<FlowContext>(20, (Func<FlowContext>)(() => new FlowContext()), (Action<FlowContext>)null);
	}

	public static void ResetStaticDefaultValue()
	{
		_pool = null;
	}
}
