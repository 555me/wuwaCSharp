using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.SlidingBlocks;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Plot;

public class PlotInfo : IStaticVariableResetter
{
	private static Pool<PlotInfo>? _pool;

	public string? FlowListName;

	public int FlowId;

	public int? StateId;

	public List<ActionInfo>? StateActions;

	public bool KeepMusic;

	public GeneralContext? Context;

	public bool IsServerNotify;

	public long FlowIncId;

	public bool IsBackground;

	public bool IsBreakdown;

	public bool IsServerEnd;

	public bool IsAsync;

	public EPlotLevel PlotLevel;

	public bool IsWaitAnim;

	public UiParam? UiParam;

	public bool CanBeAbandoned;

	public Nullable FadeBegin;

	public Vector? Pos;

	public bool KeepMainRolePose;

	public bool CheckPreload;

	public bool Seamless;

	public List<string>? PreloadSequenceUiData;

	public Nullable PromptStyle;

	public string? BlockAudio;

	public Action? Callback;

	public bool IsTeleportTransition;

	public IStateProgramSpecialProcessChangeTeamOptimization? ProgramSpecialProcess;

	public bool UseConditionalText;

	private string? FormatIdInner;

	private static Pool<PlotInfo> Pool => _pool;

	public string FormatId
	{
		get
		{
			if (FormatIdInner == null)
			{
				FormatIdInner = $"{FlowListName},{FlowId},{StateId}";
			}
			return FormatIdInner;
		}
	}

	static PlotInfo()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public PlotInfo()
	{
		FlowListName = "";
		FlowId = 0;
		StateId = 0;
		StateActions = null;
		KeepMusic = false;
		Context = null;
		IsServerNotify = false;
		FlowIncId = 0L;
		IsBackground = false;
		IsBreakdown = false;
		IsServerEnd = false;
		IsAsync = false;
		PlotLevel = EPlotLevel.LevelC;
		IsWaitAnim = false;
		UiParam = null;
		CanBeAbandoned = false;
		FadeBegin = null;
		Pos = null;
		KeepMainRolePose = false;
		CheckPreload = false;
		Seamless = false;
		PreloadSequenceUiData = new List<string>();
	}

	public void Init(bool isServerNotify, long flowIncId, string flowListName, int flowId, int stateId, List<ActionInfo> stateActions, bool keepMusic, GeneralContext? context, bool isAsync, UiParam? uiParam = null, bool canBeAbandoned = false, bool isSkip = false, Vector? pos = null, bool checkPreload = false, Action? callback = null, bool isTeleportTransition = false, IStateProgramSpecialProcessChangeTeamOptimization? programSpecialProcess = null, bool useConditionalText = false)
	{
		FlowListName = flowListName;
		FlowId = flowId;
		StateId = stateId;
		StateActions = stateActions;
		KeepMusic = keepMusic;
		IsServerNotify = isServerNotify;
		Context = context;
		FlowIncId = flowIncId;
		IsBackground = isSkip;
		IsBreakdown = false;
		IsAsync = isAsync;
		UiParam = uiParam ?? new UiParam();
		CanBeAbandoned = canBeAbandoned;
		Pos = pos;
		CheckPreload = checkPreload;
		Callback = callback;
		IsTeleportTransition = isTeleportTransition;
		ProgramSpecialProcess = programSpecialProcess;
		UseConditionalText = useConditionalText;
		Seamless = checkPreload;
		AnalyzeLevel(this, stateActions);
	}

	public static void AnalyzeLevel(PlotInfo plotInfo, List<ActionInfo> actions)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Invalid comparison between Unknown and I4
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Invalid comparison between Unknown and I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		EPlotLevel ePlotLevel = EPlotLevel.LevelC;
		Nullable val = null;
		bool isWaitAnim = false;
		bool value = false;
		Nullable fadeBegin = null;
		bool keepMainRolePose = false;
		if (actions.Count > 0)
		{
			ActionInfo val2 = actions[0];
			if ((int)val2.Name == 81)
			{
				ActionParams val3 = val2.Params;
				SetPlotMode val4 = (SetPlotMode)(object)((val3 is SetPlotMode) ? val3 : null);
				ePlotLevel = GetPlotLevelByMode(val4.Mode);
				IPromptStyleBase promptStyle = val4.PromptStyle;
				val = ((promptStyle != null) ? new Nullable(promptStyle.Type) : ((Nullable)null));
				isWaitAnim = val4.WaitForPlayerMotionEnd == true;
				value = val4.NoUiEnterAnimation == true || plotInfo.Seamless;
				if (val4.FastFadeIn != null)
				{
					fadeBegin = (EFadeInScreenShowType)(((Nullable)val4.FastFadeIn.ScreenType) ?? 1);
				}
				if (val4.KeepMainRolePose.HasValue && val4.KeepMainRolePose.Value)
				{
					keepMainRolePose = true;
				}
			}
		}
		if (!fadeBegin.HasValue && actions.Count > 1)
		{
			ActionInfo val5 = actions[1];
			if ((int)val5.Name == 185)
			{
				ActionParams val6 = val5.Params;
				FadeInScreen val7 = (FadeInScreen)(object)((val6 is FadeInScreen) ? val6 : null);
				fadeBegin = (EFadeInScreenShowType)(((Nullable)val7.ScreenType) ?? 1);
			}
		}
		if (plotInfo.Seamless)
		{
			string text = "";
			foreach (ActionInfo action in actions)
			{
				if ((int)action.Name == 81)
				{
					ActionParams val8 = action.Params;
					text = ((SetPlotMode)((val8 is SetPlotMode) ? val8 : null)).Mode;
				}
				else if ((int)action.Name == 87 && (text == EPlotLevel.LevelB.ToEnumString() || text == EPlotLevel.LevelA.ToEnumString()))
				{
					ActionParams val9 = action.Params;
					ShowTalk val10 = (ShowTalk)(object)((val9 is ShowTalk) ? val9 : null);
					plotInfo.PreloadSequenceUiData.Add(val10.SequenceDataAsset);
				}
			}
		}
		plotInfo.PlotLevel = ePlotLevel;
		plotInfo.IsWaitAnim = isWaitAnim;
		if (plotInfo.UiParam != null)
		{
			plotInfo.UiParam.DisableAnim = value;
		}
		plotInfo.FadeBegin = fadeBegin;
		plotInfo.KeepMainRolePose = keepMainRolePose;
		if (ePlotLevel == EPlotLevel.LevelD || ePlotLevel == EPlotLevel.LevelE)
		{
			UiParam? uiParam = plotInfo.UiParam;
			if ((uiParam == null || !uiParam.ViewName.HasValue) && plotInfo.UiParam != null)
			{
				plotInfo.UiParam.ViewName = GetViewName();
			}
		}
		if (ePlotLevel == EPlotLevel.LevelE)
		{
			ExtractIconTexturePathAndFirstAudio(actions, plotInfo);
			plotInfo.PromptStyle = val.GetValueOrDefault();
		}
	}

	private static EPlotLevel GetPlotLevelByMode(string mode)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected I4, but got Unknown
		EPlotMode val = EPlotModeExtensions.FromString(mode);
		return (int)val switch
		{
			0 => EPlotLevel.LevelA, 
			1 => EPlotLevel.LevelB, 
			2 => EPlotLevel.LevelC, 
			3 => EPlotLevel.LevelD, 
			4 => EPlotLevel.LevelE, 
			7 => EPlotLevel.LevelC, 
			8 => EPlotLevel.ControlEntity, 
			_ => EPlotLevel.LevelC, 
		};
	}

	private static EUiViewName GetViewName()
	{
		if (SlidingBlocksModel.Instance.IsInGame)
		{
			return EUiViewName.TetrisGameView;
		}
		if (SplineConstrainedDragModel.Instance.GetDragActorPlayActive())
		{
			return EUiViewName.SplineConstrainedDrag;
		}
		return UiModel.Instance.MainViewName;
	}

	private static void ExtractIconTexturePathAndFirstAudio(List<ActionInfo> actions, PlotInfo plotInfo)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (ActionInfo action in actions)
		{
			if ((int)action.Name != 87)
			{
				continue;
			}
			ActionParams val = action.Params;
			foreach (ITalkItem talkItem in ((ShowTalk)((val is ShowTalk) ? val : null)).TalkItems)
			{
				if (string.IsNullOrEmpty(plotInfo.BlockAudio) && talkItem.PlayVoice == true)
				{
					plotInfo.BlockAudio = talkItem.TidTalk;
				}
				if (!talkItem.WhoId.HasValue)
				{
					continue;
				}
				Nullable config = ConfigSpeakerById.GetConfig(talkItem.WhoId.Value, true);
				object value;
				Speaker val2;
				if (!config.HasValue)
				{
					value = null;
				}
				else
				{
					val2 = config.GetValueOrDefault();
					value = val2.HeadRoundIconAsset;
				}
				if (!string.IsNullOrEmpty((string?)value))
				{
					PlayerInfoModel instance = PlayerInfoModel.Instance;
					int num;
					if (instance != null && instance.GetPlayerGender() == EPlayerGender.Male)
					{
						val2 = config.Value;
						num = ((!string.IsNullOrEmpty(val2.HeadRoundIconAssetMaleVariant)) ? 1 : 0);
					}
					else
					{
						num = 0;
					}
					bool flag = (byte)num != 0;
					val2 = config.Value;
					int id = val2.Id;
					string value2;
					if (!flag)
					{
						val2 = config.Value;
						value2 = val2.HeadRoundIconAsset;
					}
					else
					{
						val2 = config.Value;
						value2 = val2.HeadRoundIconAssetMaleVariant;
					}
					dictionary[id] = value2;
				}
				else
				{
					string item = $"{plotInfo.FlowListName},{plotInfo.FlowId},{plotInfo.StateId}";
					FlowController instance2 = FlowController.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("id", talkItem.WhoId);
					buffer[1] = ("flow", item);
					instance2.LogError("[PlotTips]  没有头像路径，检查对话人配置", buffer);
				}
			}
		}
		if (plotInfo.UiParam != null)
		{
			plotInfo.UiParam.TipsTalkTexturePaths = dictionary;
		}
	}

	public void Clear()
	{
		FlowListName = null;
		StateId = null;
		StateActions = null;
		KeepMusic = false;
		FlowId = 0;
		Context = null;
		IsServerNotify = false;
		FlowIncId = 0L;
		IsBackground = false;
		IsBreakdown = false;
		IsServerEnd = false;
		IsAsync = false;
		UiParam = null;
		CanBeAbandoned = false;
		FadeBegin = null;
		Pos = null;
		Seamless = false;
		PreloadSequenceUiData.Clear();
		PromptStyle = null;
		BlockAudio = null;
		FormatIdInner = null;
		Callback = null;
		IsTeleportTransition = false;
		ProgramSpecialProcess = null;
		UseConditionalText = false;
	}

	public static PlotInfo Create()
	{
		PlotInfo plotInfo = Pool.Get();
		if (plotInfo == null)
		{
			plotInfo = Pool.Create();
		}
		return plotInfo;
	}

	public void Recycle()
	{
		Clear();
		Pool.Put(this);
	}

	public static void CreateStaticDefaultValue()
	{
		_pool = new Pool<PlotInfo>(20, (Func<PlotInfo>)(() => new PlotInfo()), (Action<PlotInfo>)null);
	}

	public static void ResetStaticDefaultValue()
	{
		_pool = null;
	}
}
