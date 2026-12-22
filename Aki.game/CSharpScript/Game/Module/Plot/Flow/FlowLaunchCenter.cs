using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Sequence.Manager;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.GameSettings;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Plot.Flow;

public class FlowLaunchCenter : ControllerAssistantBase, IStaticVariableResetter
{
	private enum ECheckType
	{
		LoadingDone,
		UiReady,
		TeleportDone,
		AllPlayerAlive,
		CurPlayerAlive,
		FormationReady,
		CharAnimReady,
		PreloadReady,
		PlotCaption,
		TransitionFlowWaitWorldDoneEnd,
		None
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__38_0;

		public static Func<float, PlotInfo, bool> _003C_003E9__39_0;

		public static Func<float, PlotInfo, bool> _003C_003E9__39_1;

		public static Func<float, PlotInfo, bool> _003C_003E9__39_2;

		public static Func<float, PlotInfo, bool> _003C_003E9__39_3;

		public static Func<float, PlotInfo, bool> _003C_003E9__39_4;

		public static Func<float, PlotInfo, bool> _003C_003E9__39_5;

		internal void _003CStartFlowByPlotInfo_003Eb__38_0(float _)
		{
			PlotController.Instance.CloseAllUi();
			FlowController.Instance.BackgroundFlow("DebugProtectedPlot");
		}

		internal bool _003C_002Ector_003Eb__39_0(float delta, PlotInfo plotInfo)
		{
			if (plotInfo.IsTeleportTransition)
			{
				return true;
			}
			if (LoadingModel.Instance.IsLoading || !GameModeModel.Instance.WorldDoneAndLoadingClosed)
			{
				if (plotInfo.FadeBegin.HasValue)
				{
					Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "Loading期间准备播剧情，提前打开黑幕", default(ReadOnlySpan<(string, object)>));
					LevelLoadingController.Instance.OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "Flow_CheckLoading", null, 0, plotInfo.FadeBegin, false, false);
					plotInfo.FadeBegin = null;
				}
				return false;
			}
			return true;
		}

		internal bool _003C_002Ector_003Eb__39_1(float delta, PlotInfo plotInfo)
		{
			if (plotInfo.IsTeleportTransition)
			{
				return true;
			}
			return !TeleportModel.Instance.IsTeleport;
		}

		internal bool _003C_002Ector_003Eb__39_2(float delta, PlotInfo plotInfo)
		{
			if (AutoRunModel.Instance.IsInLogicTreeGmMode())
			{
				return true;
			}
			return !SceneTeamModel.Instance.IsAllNormalRoleDid();
		}

		internal bool _003C_002Ector_003Eb__39_3(float delta, PlotInfo plotInfo)
		{
			if (AutoRunModel.Instance.IsInLogicTreeGmMode())
			{
				return true;
			}
			SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
			if (getCurrentTeamItem == null)
			{
				return false;
			}
			return !getCurrentTeamItem.IsDead();
		}

		internal bool _003C_002Ector_003Eb__39_4(float delta, PlotInfo plotInfo)
		{
			if (!plotInfo.CheckPreload)
			{
				return true;
			}
			bool flag = FlowLaunchResCheckHardCodingList.TempWaitPlotUiPreload.Contains(plotInfo.FormatId);
			if ((!PreloadModelNew.Instance.PlotAssetManager.LoadStateMap.TryGetValue(plotInfo.FormatId, out var value) || value != ELoadResultType.Loading) && (!flag || !PreloadModelNew.Instance.PlotUiAssetManager.IsLoading(plotInfo.FormatId)))
			{
				return !PreloadModelNew.Instance.PlotUiAssetManager.IsHanging(plotInfo.FormatId);
			}
			return false;
		}

		internal bool _003C_002Ector_003Eb__39_5(float delta, PlotInfo plotInfo)
		{
			return !PlotCaptionImageController.Instance.IsInPlotCaption;
		}
	}

	private static int LocalFlowIncId;

	private bool NeedPlay;

	private float DeltaForCalm;

	private readonly List<(ECheckType, string, Func<float, PlotInfo, bool>)> CheckList = new List<(ECheckType, string, Func<float, PlotInfo, bool>)>();

	private ECheckType CurCheckType = ECheckType.None;

	private readonly Func<float, PlotInfo, bool> OnCheckLoading = (float delta, PlotInfo plotInfo) =>
	{
		if (plotInfo.IsTeleportTransition)
		{
			return true;
		}
		if (LoadingModel.Instance.IsLoading || !GameModeModel.Instance.WorldDoneAndLoadingClosed)
		{
			if (plotInfo.FadeBegin.HasValue)
			{
				Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "Loading期间准备播剧情，提前打开黑幕", default(ReadOnlySpan<(string, object)>));
				LevelLoadingController.Instance.OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "Flow_CheckLoading", null, 0, plotInfo.FadeBegin, false, false);
				plotInfo.FadeBegin = null;
			}
			return false;
		}
		return true;
	};

	private readonly HashSet<EUiViewName> EnableView = new HashSet<EUiViewName>
	{
		EUiViewName.PlotView,
		EUiViewName.PlotSubtitleView
	};

	private float UiCheckTime;

	private readonly Func<float, PlotInfo, bool> OnCheckTeleport = (float delta, PlotInfo plotInfo) => plotInfo.IsTeleportTransition || !TeleportModel.Instance.IsTeleport;

	private readonly Func<float, PlotInfo, bool> OnCheckAllPlayerAlive = (float delta, PlotInfo plotInfo) => AutoRunModel.Instance.IsInLogicTreeGmMode() || !SceneTeamModel.Instance.IsAllNormalRoleDid();

	private readonly Func<float, PlotInfo, bool> OnCheckCurPlayerAlive = (float delta, PlotInfo plotInfo) =>
	{
		if (AutoRunModel.Instance.IsInLogicTreeGmMode())
		{
			return true;
		}
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		return getCurrentTeamItem != null && !getCurrentTeamItem.IsDead();
	};

	private readonly Func<float, PlotInfo, bool> OnCheckPreload = (float delta, PlotInfo plotInfo) =>
	{
		if (!plotInfo.CheckPreload)
		{
			return true;
		}
		bool flag = FlowLaunchResCheckHardCodingList.TempWaitPlotUiPreload.Contains(plotInfo.FormatId);
		ELoadResultType value;
		return (!PreloadModelNew.Instance.PlotAssetManager.LoadStateMap.TryGetValue(plotInfo.FormatId, out value) || value != ELoadResultType.Loading) && (!flag || !PreloadModelNew.Instance.PlotUiAssetManager.IsLoading(plotInfo.FormatId)) && !PreloadModelNew.Instance.PlotUiAssetManager.IsHanging(plotInfo.FormatId);
	};

	private readonly Func<float, PlotInfo, bool> OnCheckPlotCaption = (float delta, PlotInfo plotInfo) => !PlotCaptionImageController.Instance.IsInPlotCaption;

	private readonly HashSet<string> TempEnablePlotStreamingSource = new HashSet<string> { "剧情_2_6_狄斯台地主线_上半_1,25,1", "剧情_2_0_黎那汐塔主线_第一幕,1,1" };

	private readonly HashSet<string> TempEnableWorldOrigin = new HashSet<string> { "剧情_3_7_一级POI_愧心域,50,1" };

	private readonly Dictionary<string, Vector> IndependentStreamingSource = new Dictionary<string, Vector>
	{
		{
			"剧情_2_5_隐海试验场_声骸培养场,1,23",
			Vector.Create(194400.0, 155500.0, -165850.0)
		},
		{
			"剧情_2_5_隐海试验场_声骸培养场,1,9",
			Vector.Create(161705.0, 133164.0, -166068.0)
		},
		{
			"剧情_2_5_隐海试验场_声骸培养场,6,1",
			Vector.Create(345600.0, -6581.0, -165980.0)
		}
	};

	private readonly HashSet<string> LowQualityPlot = new HashSet<string> { "剧情_3_0_主线_拉海洛主线_上半_1,35,1" };

	private readonly HashSet<string> TransitionFlowNeedWaitForWorldDoneEnd = new HashSet<string> { "剧情_3_4_拉海洛主线,13,1", "剧情_3_4_拉海洛主线,6,2" };

	private readonly HashSet<string> TempSkipFormationCheck = new HashSet<string> { "剧情_3_5_穗穗线_玩法副本_1,2,18", "剧情_3_5_穗穗线_玩法副本_1,1,9" };

	private readonly HashSet<string> DebugProtectedPlot = new HashSet<string>
	{
		"剧情_2_7_狄斯台地主线_上半_巡游天国,33,1", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,2", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,3", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,4", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,5", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,6", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,7", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,8", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,9", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,11",
		"剧情_2_7_狄斯台地主线_上半_巡游天国,33,12", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,13", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,14", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,15", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,16", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,17", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,18", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,22", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,23", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,24",
		"剧情_2_7_狄斯台地主线_上半_巡游天国,33,25", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,26", "剧情_2_7_狄斯台地主线_上半_巡游天国,33,27", "剧情_2.8_穗波怪异物语（战中语音对话文本）,1,1", "剧情_2.8_穗波怪异物语（战中语音对话文本）,1,2", "剧情_2.8_穗波怪异物语（战中语音对话文本）,1,3", "剧情_2.8_穗波怪异物语（战中语音对话文本）,1,4", "剧情_2.8_穗波怪异物语（战中语音对话文本）,2,1", "剧情_2.8_穗波怪异物语（战中语音对话文本）,2,2", "剧情_2.8_穗波怪异物语（战中语音对话文本）,3,1",
		"剧情_2.8_穗波怪异物语（战中语音对话文本）,3,2", "剧情_2.8_穗波怪异物语（战中语音对话文本）,4,1", "剧情_2.8_穗波怪异物语（战中语音对话文本）,4,2", "剧情_2.8_穗波怪异物语（战中语音对话文本）,5,1", "剧情_2.8_穗波怪异物语（战中语音对话文本）,5,2", "剧情_2.8_穗波怪异物语（战中语音对话文本）,6,1", "剧情_2.8_穗波怪异物语（战中语音对话文本）,6,2", "剧情_2.8_穗波怪异物语（战中语音对话文本）,6,3", "剧情_2.8_穗波怪异物语（战中语音对话文本）,6,4", "剧情_2.8_穗波怪异物语（战中语音对话文本）,7,1",
		"剧情_2.8_穗波怪异物语（战中语音对话文本）,7,2", "剧情_2.8_穗波怪异物语（战中语音对话文本）,8,1", "剧情_2.8_穗波怪异物语（战中语音对话文本）,8,2", "剧情_2.8_穗波怪异物语（战中语音对话文本）,9,1", "剧情_2.8_穗波怪异物语（战中语音对话文本）,9,2"
	};

	private TimerHandle? DebugProtectedPlotTimer;

	protected override void OnDestroy()
	{
	}

	static FlowLaunchCenter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LocalFlowIncId = -1;
	}

	public static void ResetStaticDefaultValue()
	{
		LocalFlowIncId = -1;
	}

	protected override void OnInit()
	{
		CheckList.Add((ECheckType.LoadingDone, "场景未加载完", OnCheckLoading));
		CheckList.Add((ECheckType.UiReady, "界面检查不通过", OnCheckUi));
		CheckList.Add((ECheckType.TeleportDone, "传送未完成", OnCheckTeleport));
		CheckList.Add((ECheckType.AllPlayerAlive, "死亡或者队伍没人", OnCheckAllPlayerAlive));
		CheckList.Add((ECheckType.CurPlayerAlive, "当前角色死亡", OnCheckCurPlayerAlive));
		CheckList.Add((ECheckType.FormationReady, "编队未准备好", OnCheckFormation));
		CheckList.Add((ECheckType.CharAnimReady, "人物动作还没回正", OnCheckCharAnim));
		CheckList.Add((ECheckType.PreloadReady, "预加载未完成", OnCheckPreload));
		CheckList.Add((ECheckType.PlotCaption, "处于报幕中", OnCheckPlotCaption));
		CheckList.Add((ECheckType.TransitionFlowWaitWorldDoneEnd, "个别传送过渡Seq要在WorldDoneEnd后", OnCheckTransitionFlowWaitWorldDoneEnd));
		for (int i = 0; i < CheckList.Count; i++)
		{
			if (CheckList[i].Item1 != (ECheckType)i)
			{
				Log.Instance.Error((ELogModule)115, (ELogAuthor)27, "剧情开始检查队列顺序错误", new ReadOnlySpan<(string, object)>(("index", (object)i)));
			}
		}
	}

	public long StartFlow(string flowListName, int flowId, int stateId, GeneralContext? context = null, long flowIncId = -1L, bool isServerNotify = false, bool isAsync = false, UiParam? uiParam = null, bool canBeAbandoned = false, bool isSkip = false, Vector? pos = null, Action? callback = null, bool isTeleportTransition = false)
	{
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(flowListName, flowId, stateId);
		if (flowStateActions == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("FlowListName", flowListName);
			buffer[1] = ("FlowId", flowId);
			buffer[2] = ("StateId", stateId);
			instance.Error((ELogModule)33, (ELogAuthor)27, "[StartFlow] 无法找到对应剧情的状态", (ReadOnlySpan<(string, object)>)buffer);
			return 0L;
		}
		long num = (isServerNotify ? flowIncId : LocalFlowIncId--);
		GeneralContext context2 = ((context != null) ? GeneralContext.Copy(context) : null);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
		buffer2[0] = ("FLowIncId", num);
		buffer2[1] = ("FlowListName", flowListName);
		buffer2[2] = ("FlowId", flowId);
		buffer2[3] = ("StateId", stateId);
		instance2.Info((ELogModule)115, (ELogAuthor)17, "StartFlow", (ReadOnlySpan<(string, object)>)buffer2);
		EventSystem.Instance.Emit(EEventName.OnStartFlow, num);
		bool? flowStateKeepMusic = FlowConfig.Instance.GetFlowStateKeepMusic(flowListName, flowId, stateId);
		IStateProgramSpecialProcessChangeTeamOptimization flowProgramSpecialProcess = FlowConfig.Instance.GetFlowProgramSpecialProcess(flowListName, flowId, stateId);
		bool flowStateUseConditionalText = FlowConfig.Instance.GetFlowStateUseConditionalText(flowListName, flowId, stateId);
		bool? flowNeedLoad = FlowConfig.Instance.GetFlowNeedLoad(flowListName, flowId, stateId);
		bool flag = (AutoRunModel.Instance.IsInLogicTreeGmMode() || PlotModel.Instance.IsMuteAllPlot) | isSkip;
		if (flowNeedLoad == true && !flag)
		{
			PreloadControllerNew.Instance.PreloadPlot(flowListName, flowId, stateId, 999);
			PreloadControllerNew.Instance.PreloadPlotUi(flowListName, flowId, stateId);
		}
		PlotInfo plotInfo = PlotInfo.Create();
		plotInfo.Init(isServerNotify, num, flowListName, flowId, stateId, flowStateActions, flowStateKeepMusic == true, context2, isAsync, uiParam, canBeAbandoned, isSkip, pos, flowNeedLoad == true, callback, isTeleportTransition, flowProgramSpecialProcess, flowStateUseConditionalText);
		PlotModel.Instance.IsTeleportTransitionSeq = isTeleportTransition;
		if (CheckStateCanPlay(plotInfo))
		{
			StartFlowByPlotInfo(plotInfo);
		}
		else if (PlotModel.Instance.PendingPlot(plotInfo))
		{
			NeedPlay = true;
			FlowController.Instance.CheckDisableInput(plotInfo.PlotLevel, plotInfo.Seamless, FlowLaunchResCheckHardCodingList.TempDisableSequenceInertiaKeeper.Contains(plotInfo.FormatId));
			PlotModel.Instance.StopMainCharacterMovement(plotInfo.PlotLevel, plotInfo.Seamless);
		}
		PlotModel.Instance.AnsPreloadMark = false;
		PlotController.Instance.ClearAnsPreloadGuaranteeCache();
		return num;
	}

	public void StartPlotNetworkPending()
	{
		if (!PlotModel.Instance.IsInPlot && PlotModel.Instance.PlotPendingList.Count != 0)
		{
			PlotInfo plotInfo = PlotModel.Instance.PlotPendingList[0];
			if (!CheckStateCanPlay(plotInfo))
			{
				NeedPlay = true;
				return;
			}
			PlotModel.Instance.PlotPendingList.RemoveAt(0);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("FlowIncId", plotInfo.FlowIncId);
			buffer[1] = ("FlowListName", plotInfo.FlowListName);
			buffer[2] = ("FlowId", plotInfo.FlowId);
			buffer[3] = ("StateID", plotInfo.StateId);
			instance.Info((ELogModule)115, (ELogAuthor)27, "开始缓存的剧情", (ReadOnlySpan<(string, object)>)buffer);
			StartFlowByPlotInfo(plotInfo);
		}
	}

	public void Tick(float delta)
	{
		if (NeedPlay)
		{
			PlotInfo plotInfo = ((PlotModel.Instance.PlotPendingList.Count > 0) ? PlotModel.Instance.PlotPendingList[0] : null);
			if (plotInfo == null)
			{
				NeedPlay = false;
			}
			else if (CheckStateCanPlay(plotInfo, delta))
			{
				PlotModel.Instance.PlotPendingList.RemoveAt(0);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("FlowIncId", plotInfo.FlowIncId);
				buffer[1] = ("FlowListName", plotInfo.FlowListName);
				buffer[2] = ("FlowId", plotInfo.FlowId);
				buffer[3] = ("StateID", plotInfo.StateId);
				instance.Info((ELogModule)115, (ELogAuthor)27, "开始缓存的剧情", (ReadOnlySpan<(string, object)>)buffer);
				NeedPlay = false;
				StartFlowByPlotInfo(plotInfo);
			}
		}
	}

	private bool CheckStateCanPlay(PlotInfo plotInfo, float deltaTime = 0f)
	{
		if (plotInfo.IsBreakdown)
		{
			CurCheckType = ECheckType.None;
			return true;
		}
		if (CurCheckType != ECheckType.None && !CheckList[(int)CurCheckType].Item3(deltaTime, plotInfo))
		{
			return false;
		}
		foreach (var check in CheckList)
		{
			if (check.Item1 != CurCheckType && !check.Item3(deltaTime, plotInfo))
			{
				CurCheckType = check.Item1;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("reason", check.Item2);
				buffer[1] = ("IncId", plotInfo.FlowIncId);
				instance.Info((ELogModule)115, (ELogAuthor)27, "剧情开始检查不通过", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
		}
		CurCheckType = ECheckType.None;
		return true;
	}

	private bool OnCheckUi(float delta, PlotInfo plotInfo)
	{
		if (BlackScreenFadeController.Instance.GetIsFadeIn() && BlackScreenFadeController.Instance.CheckIfInCommon())
		{
			UiCheckTime = 0f;
			return true;
		}
		if (plotInfo.Seamless)
		{
			return true;
		}
		UiParam? uiParam = plotInfo.UiParam;
		if (uiParam != null && uiParam.ViewName.HasValue)
		{
			EUiViewName? eUiViewName = ((plotInfo.UiParam.ViewName == EUiViewName.BattleView) ? new EUiViewName?(UiModel.Instance.MainViewName) : plotInfo.UiParam.ViewName);
			if (!UiManager.Instance.IsViewShow(eUiViewName.Value))
			{
				UiCheckTime += delta;
				if (plotInfo.CanBeAbandoned || UiCheckTime >= 20000f)
				{
					plotInfo.IsBreakdown = true;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("incId", plotInfo.FlowIncId);
					buffer[1] = ("flowListName", plotInfo.FlowListName);
					buffer[2] = ("flowId", plotInfo.FlowId);
					buffer[3] = ("stateId", plotInfo.StateId);
					instance.Info((ELogModule)115, (ELogAuthor)27, "剧情检查条件不通过，且允许被舍弃，丢了", (ReadOnlySpan<(string, object)>)buffer);
					UiCheckTime = 0f;
					return true;
				}
				return false;
			}
			UiCheckTime = 0f;
			return true;
		}
		EUiViewName? eUiViewName2 = UiModel.Instance.GetTopView(ELayerType.Plot)?.ViewInfo?.Name ?? UiModel.Instance.GetTopView(ELayerType.Normal)?.ViewInfo?.Name;
		if (!eUiViewName2.HasValue)
		{
			return false;
		}
		if (EnableView.Contains(eUiViewName2.Value))
		{
			return UiManager.Instance.IsViewShow(eUiViewName2.Value);
		}
		if (UiManager.Instance.CheckIfCanShowPlotView())
		{
			return true;
		}
		if (ScreenEffectModel.Instance.GetIsGeneralScreenEffectActive())
		{
			return true;
		}
		return false;
	}

	private bool OnCheckFormation(float delta, PlotInfo plotInfo)
	{
		if (AutoRunModel.Instance.IsInLogicTreeGmMode())
		{
			return true;
		}
		if (TempSkipFormationCheck.Contains(plotInfo.FormatId))
		{
			return true;
		}
		return SceneTeamModel.Instance.IsTeamReady;
	}

	private bool OnCheckCharAnim(float delta, PlotInfo plotInfo)
	{
		if (AutoRunModel.Instance.IsInLogicTreeGmMode())
		{
			return true;
		}
		if (plotInfo.PlotLevel != EPlotLevel.LevelC && !plotInfo.IsWaitAnim)
		{
			return true;
		}
		if (DeltaForCalm > PlotModel.Instance.PlotGlobalConfig.WaitCalmTime)
		{
			DeltaForCalm = 0f;
			return true;
		}
		BaseTagComponent baseTagComponent = ((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).CheckGetComponent<BaseTagComponent>();
		if (baseTagComponent == null || !((EntityComponent)baseTagComponent).Valid)
		{
			DeltaForCalm = 0f;
			return true;
		}
		if (!baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]))
		{
			DeltaForCalm = 0f;
			return true;
		}
		DeltaForCalm += delta;
		return false;
	}

	private bool OnCheckTransitionFlowWaitWorldDoneEnd(float delta, PlotInfo plotInfo)
	{
		if (!TransitionFlowNeedWaitForWorldDoneEnd.Contains(plotInfo.FormatId))
		{
			return true;
		}
		ELoadingPhase loadingPhase = GameModeModel.Instance.LoadingPhase;
		if (loadingPhase > ELoadingPhase.Finished)
		{
			return loadingPhase >= ELoadingPhase.WorldDoneEnd;
		}
		return true;
	}

	private bool TryExitClimbBeforeWorldOrigin(PlotInfo plotInfo)
	{
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		BaseUnifiedStateComponent baseUnifiedStateComponent = ((worldEntity != null) ? ((Entity)worldEntity).CheckGetComponent<BaseUnifiedStateComponent>() : null);
		if (baseUnifiedStateComponent == null || !((EntityComponent)baseUnifiedStateComponent).Valid || baseUnifiedStateComponent.PositionState != ECharPositionState.Climb)
		{
			return true;
		}
		Log.Instance.Info((ELogModule)115, (ELogAuthor)75, "会改世界原点的剧情开始，主角退出攀爬", new ReadOnlySpan<(string, object)>(("id", (object)plotInfo.FormatId)));
		((Entity)worldEntity).GetComponent<CharacterClimbComponent>()?.OnExitClimb();
		if (baseUnifiedStateComponent.PositionState != ECharPositionState.Climb)
		{
			return true;
		}
		Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "主角未能退出攀爬，本次剧情不设置世界原点", new ReadOnlySpan<(string, object)>(("id", (object)plotInfo.FormatId)));
		return false;
	}

	public static void ApplyTemporaryLowQuality()
	{
		GameSettingsUtils.ApplyImageQualityOnly(0);
		GameSettingsUtils.ApplyVegetationDensity(0);
		GameSettingsUtils.ApplySkinDamageMode(0);
		GameSettingsUtils.ApplyBloomEnable(0);
		GameSettingsUtils.ApplyImageDetail(0);
		GameSettingsUtils.ApplyNiagaraQuality(0);
		GameSettingsUtils.ApplyMobileResolution(0);
	}

	public static void ReApplyTemporaryLowQuality()
	{
		GameSettingsManager.Instance.ReApply(EFunction.IMAGEQUALITY);
		GameSettingsManager.Instance.ReApply(EFunction.VegetationDensity);
		GameSettingsManager.Instance.ReApply(EFunction.SkinDamageMode);
		GameSettingsManager.Instance.ReApply(EFunction.BLOOM);
		GameSettingsManager.Instance.ReApply(EFunction.IMAGEDETAIL);
		GameSettingsManager.Instance.ReApply(EFunction.SHADOWQUALITY);
		GameSettingsManager.Instance.ReApply(EFunction.NIAGARAQUALITY);
		GameSettingsManager.Instance.ReApply(EFunction.MOBILERESOLUTION);
	}

	private void StartFlowByPlotInfo(PlotInfo plotInfo)
	{
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Expected Obj, but got Unknown
		if (PlotModel.Instance.IsInInteraction)
		{
			PlotController.Instance.EndInteraction(isPlayFlow: true);
		}
		if (!PlotModel.Instance.CheckCanPlayNow(plotInfo))
		{
			return;
		}
		PlotController.Instance.OnStartPlotNetwork(plotInfo);
		bool flag = AutoRunModel.Instance.IsInLogicTreeGmMode() || PlotModel.Instance.IsMuteAllPlot || plotInfo.IsBackground;
		if (flag)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("IsInLogicTreeGmMode", AutoRunModel.Instance.IsInLogicTreeGmMode());
			buffer[1] = ("IsMuteAllPlot", PlotModel.Instance.IsMuteAllPlot);
			buffer[2] = ("IsBackground", plotInfo.IsBackground);
			instance.Info((ELogModule)115, (ELogAuthor)27, "剧情开始时被跳过", (ReadOnlySpan<(string, object)>)buffer);
		}
		FlowContext flowContext = FlowContext.Create();
		flowContext.Init(plotInfo, flag);
		if (TempEnablePlotStreamingSource.Contains(flowContext.FormatId))
		{
			PlotController.Instance.TogglePlotStreamingSource(enable: true);
		}
		if (IndependentStreamingSource.TryGetValue(flowContext.FormatId, out Vector value))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("id", flowContext.FormatId);
			buffer2[1] = ("pos", value);
			instance2.Info((ELogModule)115, (ELogAuthor)71, "使用独立流源Start", (ReadOnlySpan<(string, object)>)buffer2);
			PlotController.Instance.TogglePlotIndependentStreaming(enable: true, value);
		}
		bool tempEnableWorldOrigin = !flag && !plotInfo.IsBreakdown && TempEnableWorldOrigin.Contains(flowContext.FormatId) && !WorldController.Instance.EnableWorldOrigin;
		bool tempDisableWorldOffsetZ = FlowLaunchResCheckHardCodingList.TempDisableWorldOffsetZ.Contains(flowContext.FormatId);
		if ((tempEnableWorldOrigin | tempDisableWorldOffsetZ) && !TryExitClimbBeforeWorldOrigin(plotInfo))
		{
			tempEnableWorldOrigin = false;
			tempDisableWorldOffsetZ = false;
		}
		if (tempEnableWorldOrigin)
		{
			WorldController.Instance.SetEnableWorldOriginForPlot(enable: true, flowContext.FormatId);
		}
		if (tempDisableWorldOffsetZ)
		{
			WorldController.Instance.SetEnableZAxisOffset(enable: false, "剧情流程开始");
		}
		if (Info.Instance.IsLowMemoryDevice && LowQualityPlot.Contains(flowContext.FormatId))
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "LowQualityPlot", new ReadOnlySpan<(string, object)>(("id", (object)flowContext.FormatId)));
			ApplyTemporaryLowQuality();
		}
		if (DebugProtectedPlot.Contains(flowContext.FormatId))
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "DebugProtectedPlot", new ReadOnlySpan<(string, object)>(("id", (object)flowContext.FormatId)));
			TimerSystemInstance instance3 = TimerSystem.Instance;
			TTimerAction val = _003C_003Ec._003C_003E9__38_0;
			if (val == null)
			{
				TTimerAction val2 = (float _) =>
				{
					PlotController.Instance.CloseAllUi();
					FlowController.Instance.BackgroundFlow("DebugProtectedPlot");
				};
				_003C_003Ec._003C_003E9__38_0 = val2;
				val = val2;
			}
			DebugProtectedPlotTimer = instance3.Delay(val, 30000f, (Stat)null, (string)null, true, 1f);
		}
		GlobalData.BpEventManager?.演出状态改变时.Broadcast(flowContext.FormatId, EPlotState.Start);
		FlowController.Instance.ExecuteActions(plotInfo.StateActions, flowContext, () =>
		{
			if (TempEnablePlotStreamingSource.Contains(flowContext.FormatId))
			{
				PlotController.Instance.TogglePlotStreamingSource(enable: false);
			}
			if (IndependentStreamingSource.ContainsKey(flowContext.FormatId))
			{
				PlotController.Instance.TogglePlotIndependentStreaming(enable: false);
				Log.Instance.Info((ELogModule)115, (ELogAuthor)71, "使用独立流源End", new ReadOnlySpan<(string, object)>(("id", (object)flowContext.FormatId)));
			}
			if (tempDisableWorldOffsetZ)
			{
				WorldController.Instance.SetEnableZAxisOffset(enable: true, "剧情流程结束");
			}
			if (tempEnableWorldOrigin)
			{
				WorldController.Instance.SetEnableWorldOriginForPlot(enable: false, flowContext.FormatId);
			}
			if (Info.Instance.IsLowMemoryDevice && LowQualityPlot.Contains(flowContext.FormatId))
			{
				Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "LowQualityPlot恢复", new ReadOnlySpan<(string, object)>(("id", (object)flowContext.FormatId)));
				ReApplyTemporaryLowQuality();
			}
			TimerHandle? debugProtectedPlotTimer = DebugProtectedPlotTimer;
			if (debugProtectedPlotTimer != null)
			{
				debugProtectedPlotTimer.Remove();
			}
			DebugProtectedPlotTimer = null;
			PlotController.Instance.OnEndPlotNetwork();
			GlobalData.BpEventManager?.演出状态改变时.Broadcast(flowContext.FormatId, EPlotState.End);
			if (flowContext.Callback != null)
			{
				flowContext.Callback();
				flowContext.Callback = null;
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("incId", flowContext.FlowIncId);
				buffer3[1] = ("id", flowContext.FormatId);
				buffer3[2] = ("IsSkip", flowContext.IsBackground);
				instance4.Info((ELogModule)115, (ELogAuthor)46, "执行了flowContext的Callback", (ReadOnlySpan<(string, object)>)buffer3);
			}
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
			buffer4[0] = ("incId", flowContext.FlowIncId);
			buffer4[1] = ("id", flowContext.FormatId);
			buffer4[2] = ("IsSkip", flowContext.IsBackground);
			instance5.Info((ELogModule)115, (ELogAuthor)27, "EndFlow", (ReadOnlySpan<(string, object)>)buffer4);
			flowContext.Recycle();
			StartPlotNetworkPending();
		});
		plotInfo.Recycle();
	}
}
