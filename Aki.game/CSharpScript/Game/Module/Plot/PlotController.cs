using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.GravityFlip;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.MovieMode;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using CSharpScript.Game.Ui;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot;

[TickController(0)]
public class PlotController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckFormation_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotController plotController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = plotController.PlotFormation.CheckFormationPromise();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckFormation_003Ed__46>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckSwitchSubLevel_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotController plotController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = plotController.PlotSwitchSubLevel.CheckSwitchSubLevelPromise();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckSwitchSubLevel_003Ed__47>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAspectTransformView_003Ed__97 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				}
				if (PlotModel.Instance.PlotAspectTransformView == null)
				{
					PlotModel.Instance.PlotAspectTransformView = new PlotAspectTransformView();
					UniTask val2 = PlotModel.Instance.PlotAspectTransformView.CreateThenShowByResourceIdAsync("UiView_BlackFadeScreen_Prefab", UiLayer.Instance.GetLayerRootUiItem(ELayerType.Float));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAspectTransformView_003Ed__97>(ref val, ref this);
						return;
					}
					goto IL_009c;
				}
				goto end_IL_0007;
				IL_009c:
				val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public PlotViewManager PlotViewManager = new PlotViewManager();

	private PlotFormation PlotFormation = new PlotFormation();

	private PlotFormationMemory PlotFormationMemory = new PlotFormationMemory();

	private PlotSwitchSubLevel PlotSwitchSubLevel = new PlotSwitchSubLevel();

	private PlotAiRoleHider PlotAiRoleHider = new PlotAiRoleHider();

	private int PlotProtectTag = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.隐身"];

	private int PlotTag = GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.剧情中"];

	private bool IsInPlotProtect;

	private HashSet<int> PlotProtectEntityIds = new HashSet<int>();

	private int TickHandleId;

	private Dictionary<int, Action<float>> TickGroup = new Dictionary<int, Action<float>>();

	private int TickCount;

	private string CachePerfSightName = "";

	private Dictionary<int, Action<float>> TickGroupPriority2 = new Dictionary<int, Action<float>>();

	private List<int> TickGroupPriority2IdBuffer = new List<int>();

	private HashSet<int> NextPriority2IdList = new HashSet<int>();

	private int TickPriority2HandleId;

	private readonly Dictionary<int, Action<float>> TickGroupAfterTick = new Dictionary<int, Action<float>>();

	private readonly HashSet<int> NextAfterTickIdList = new HashSet<int>();

	private int AfterTickHandleId;

	private AActor? PlotStreamingSource;

	private AActor? PlotIndependentStreamingSource;

	public int TestId;

	private string? PreloadPlotName;

	private int? PreloadPlotId;

	private int? PreloadStateId;

	private UAnimMontage? TriggerMontage;

	private UAnimInstance? TriggerAnimIns;

	private static PlotController? _Instance;

	public static PlotController Instance => _Instance;

	protected override bool OnInit()
	{
		IsInPlotProtect = false;
		ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(PlotModel.Instance.PlotGlobalConfig.PlotGoBattleMaterialPath, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? effect, string _) =>
		{
			if (effect == null)
			{
				Log.Instance.Error((ELogModule)115, (ELogAuthor)27, "剧情切人效果资产加载失败", new ReadOnlySpan<(string, object)>(("path", (object)PlotModel.Instance.PlotGlobalConfig.PlotGoBattleMaterialPath)));
			}
			else
			{
				PlotModel.Instance.GoBattleMaterial = effect;
			}
		}), 100, "js_undefined");
		return true;
	}

	protected override void OnTick(float delta)
	{
		TickAll(delta);
		PlotModel.Instance.PlotWeather.OnTick(delta);
		PlotModel.Instance.PlotTemplate.OnTick(delta);
		PlotModel.Instance.PlotCleanRange.OnTick(delta);
		PlotModel.Instance.PlotProgressSequence.OnTick(delta);
	}

	public void TickPriority2(float delta)
	{
		if (TickGroupPriority2.Count <= 0)
		{
			return;
		}
		TickGroupPriority2IdBuffer.Clear();
		TickGroupPriority2IdBuffer.AddRange(NextPriority2IdList);
		for (int i = 0; i < TickGroupPriority2IdBuffer.Count; i++)
		{
			int num = TickGroupPriority2IdBuffer[i];
			try
			{
				TickGroupPriority2[num](delta);
			}
			catch (Exception item)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("name", num);
				buffer[1] = ("error", item);
				instance.Error((ELogModule)10, (ELogAuthor)27, "PlotController TickPriority2 异常", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		if (TickGroupPriority2IdBuffer.Count <= 0)
		{
			return;
		}
		foreach (int item2 in TickGroupPriority2IdBuffer)
		{
			TickGroupPriority2.Remove(item2);
			NextPriority2IdList.Remove(item2);
		}
	}

	public int AddTickPriority2(Action<float> handle)
	{
		TickPriority2HandleId++;
		TickGroupPriority2[TickPriority2HandleId] = handle;
		return TickPriority2HandleId;
	}

	public void RemoveTickPriority2(int id)
	{
		NextPriority2IdList.Remove(id);
		TickGroupPriority2.Remove(id);
	}

	public int NextPriority2(Action<float> handle)
	{
		int num = AddTickPriority2(handle);
		NextPriority2IdList.Add(num);
		return num;
	}

	public void AfterTick(float delta)
	{
		if (TickGroupAfterTick.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, Action<float>> item in TickGroupAfterTick)
		{
			item.Value(delta);
		}
		if (NextAfterTickIdList.Count <= 0)
		{
			return;
		}
		foreach (int nextAfterTickId in NextAfterTickIdList)
		{
			TickGroupAfterTick.Remove(nextAfterTickId);
		}
		NextAfterTickIdList.Clear();
	}

	public int AddAfterTick(Action<float> handle)
	{
		AfterTickHandleId++;
		TickGroupAfterTick[AfterTickHandleId] = handle;
		return AfterTickHandleId;
	}

	public void RemoveAfterTick(int id)
	{
		NextAfterTickIdList.Remove(id);
		TickGroupAfterTick.Remove(id);
	}

	public int NextAfterTick(Action<float> handle)
	{
		int num = AddAfterTick(handle);
		NextAfterTickIdList.Add(num);
		return num;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add(EEventName.OnStartLoadingState, (Action)OnOpenLoading);
		EventSystem.Instance.Add<bool>(EEventName.OnBattleStateChanged, OnBattleStateChanged);
		EventSystem.Instance.Add(EEventName.OnLeaveOnlineWorld, (Action)OnLeaveOnlineWorld);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		EventSystem.Instance.Add<int>(EEventName.GeneralLogicTreePrepareRollback, ObBtBack);
		Net.Instance.Register((ENotifyMessageId)16567, (Action<IMessage, CallbackStatus>)OnServerNotifyRemovePreloadFlows);
		PlotViewManager.RegisterEvent();
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Remove(EEventName.OnStartLoadingState, (Action)OnOpenLoading);
		EventSystem.Instance.Remove<bool>(EEventName.OnBattleStateChanged, OnBattleStateChanged);
		EventSystem.Instance.Remove(EEventName.OnLeaveOnlineWorld, (Action)OnLeaveOnlineWorld);
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		EventSystem.Instance.Remove<int>(EEventName.GeneralLogicTreePrepareRollback, ObBtBack);
		Net.Instance.UnRegister((ENotifyMessageId)16567);
		PlotViewManager.UnRegisterEvent();
	}

	protected override bool OnClear()
	{
		ClearAnsPreloadGuaranteeCache();
		return true;
	}

	public void TogglePlotStreamingSource(bool enable)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		AActor cineCamera = (AActor)(object)CameraModel.Instance.MainModel.SequenceCamera.DisplayComponent.CineCamera;
		if (PlotStreamingSource == null || !((UnrealObject)PlotStreamingSource).IsValid())
		{
			PlotStreamingSource = GameModeModel.Instance?.CreateShapedStreamingSource();
			if (PlotStreamingSource != null)
			{
				PlotStreamingSource.K2_AttachToActor(cineCamera, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
			}
		}
		AActor? plotStreamingSource = PlotStreamingSource;
		UActorComponent obj = ((plotStreamingSource != null) ? plotStreamingSource.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass())) : null);
		UWorldPartitionStreamingSourceComponent val = (UWorldPartitionStreamingSourceComponent)(object)((obj is UWorldPartitionStreamingSourceComponent) ? obj : null);
		if (enable)
		{
			if (val != null)
			{
				val.EnableStreamingSource();
			}
		}
		else if (val != null)
		{
			val.DisableStreamingSource();
		}
	}

	public void TogglePlotIndependentStreaming(bool enable, Vector? position = null)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (PlotIndependentStreamingSource == null || !((UnrealObject)PlotIndependentStreamingSource).IsValid())
		{
			PlotIndependentStreamingSource = GameModeModel.Instance?.CreateShapedStreamingSource(360);
		}
		AActor? plotIndependentStreamingSource = PlotIndependentStreamingSource;
		UActorComponent obj = ((plotIndependentStreamingSource != null) ? plotIndependentStreamingSource.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass())) : null);
		UWorldPartitionStreamingSourceComponent val = (UWorldPartitionStreamingSourceComponent)(object)((obj is UWorldPartitionStreamingSourceComponent) ? obj : null);
		if (enable && position != null)
		{
			FHitResult val2 = new FHitResult();
			AActor? plotIndependentStreamingSource2 = PlotIndependentStreamingSource;
			if (plotIndependentStreamingSource2 != null)
			{
				plotIndependentStreamingSource2.D_K2_SetActorLocation(position.ToUeVector(false), false, ref val2, false);
			}
			if (val != null)
			{
				val.EnableStreamingSource();
			}
		}
		else if (val != null)
		{
			val.DisableStreamingSource();
		}
	}

	private void OnBeforeLoadMap()
	{
		if (PlotModel.Instance.IsInPlot)
		{
			PlotModel.Instance.PlotResult.ResultCode = EPlotResultCode.Interrupt;
			FlowController.Instance.BackgroundFlow("加载地图前跳过当前剧情", useFade: false);
		}
	}

	private void OnWorldDone()
	{
		if (!PlotModel.Instance.IsInPlot)
		{
			RemoveProtect((Entity?)(object)SceneTeamModel.Instance?.GetCurrentEntity?.Entity, removeTag: false);
		}
	}

	private void OnOpenLoading()
	{
		EndInteraction();
	}

	private void OnLeaveOnlineWorld()
	{
		if (PlotModel.Instance.IsInPlot)
		{
			FlowController.Instance.FinishFlow("退出联机时退出剧情");
			FlowController.Instance.ClearOnLeaveOnlineWorld();
		}
	}

	private void OnBattleStateChanged(bool bStart)
	{
		if (bStart && FlowController.Instance.IsInShowTalk() && PlotModel.Instance.PlotConfig.SkipTalkWhenFighting)
		{
			FlowController.Instance.FinishFlow("战斗状态改变结束剧情");
		}
	}

	public void OnChangeRole(EntityHandle newEntityHandle, EntityHandle oldEntityHandle)
	{
		if (PlotModel.Instance.IsInHighLevelPlot())
		{
			ProtectCurrentRole();
		}
		else
		{
			RemoveProtect((Entity?)(object)newEntityHandle.Entity, removeTag: false);
		}
	}

	private void OnUpdateSceneTeam()
	{
		if (SceneTeamModel.Instance.CurrentGroupType == ETeamGroupType.Plot)
		{
			ProtectCurrentRole();
		}
	}

	private void ObBtBack(int treeId)
	{
		if (PlotModel.Instance.IsInPlot)
		{
			GeneralContext? curContext = PlotModel.Instance.CurContext;
			if (curContext != null && curContext.Type == EGeneralContextType.GeneralLogicTree && ((GeneralLogicTreeContext)PlotModel.Instance.CurContext).TreeConfigId == treeId)
			{
				FlowController.Instance.FinishFlow("任务树回退打断剧情");
			}
		}
	}

	public void ChangeFormation()
	{
		PlotFormation.ChangeFormation();
	}

	[AsyncStateMachine(typeof(_003CCheckFormation_003Ed__46))]
	public UniTask CheckFormation()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckFormation_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckFormation_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckSwitchSubLevel_003Ed__47))]
	public UniTask CheckSwitchSubLevel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckSwitchSubLevel_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckSwitchSubLevel_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnStartPlotNetwork(PlotInfo plotInfo)
	{
		PlotModel.Instance.PlotConfig.ResetForPlotLifecycle();
		if (PerfSightController.IsEnable)
		{
			FKuroPerfSightHelper.BeginExtTag("Plot");
			CachePerfSightName = $"Plot_{plotInfo.FlowListName}_{plotInfo.FlowId}";
			FKuroPerfSightHelper.BeginExtTag(CachePerfSightName);
		}
		PlotModel.Instance.IsInPlot = true;
		PlotModel.Instance.PlotStartFrame = Time.Instance.Frame;
		PlotModel.Instance.FlowListName = plotInfo.FlowListName;
		PlotModel.Instance.CurContext = plotInfo.Context;
		PlotModel.Instance.IsServerNotify = plotInfo.IsServerNotify;
		PlotModel.Instance.IsAsync = plotInfo.IsAsync;
		PlotModel.Instance.KeepBgAudio = plotInfo.KeepMusic;
		PlotModel.Instance.UseFixedText = plotInfo.UseConditionalText;
		PlotModel.Instance.PlotResult.Reset();
		PlotModel.Instance.PlotResult.FlowListName = plotInfo.FlowListName;
		PlotModel.Instance.PlotResult.FlowId = plotInfo.FlowId;
		PlotModel.Instance.PlotResult.StateId = plotInfo.StateId;
		PlotModel.Instance.PlotResult.FlowIncId = plotInfo.FlowIncId;
		if (!plotInfo.IsBackground && (plotInfo.PlotLevel == EPlotLevel.LevelA || plotInfo.PlotLevel == EPlotLevel.LevelB))
		{
			PlotModel.Instance.SetInPlotGameBudget(enable: true);
		}
		EventSystem.Instance.Emit(EEventName.PlotNetworkStart, plotInfo);
		PlotFormationMemory.Enter(plotInfo);
	}

	public void EnsureFormationMemoryMaskBeforePlotEnd()
	{
		PlotFormationMemory.EnsureMaskBeforePlotEnd();
	}

	public void OnEndPlotNetwork()
	{
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		PlotSequenceInertiaKeeper.Instance.Stop("PlotController.OnEndPlotNetwork");
		if (PerfSightController.IsEnable)
		{
			FKuroPerfSightHelper.EndExtTag("Plot");
			FKuroPerfSightHelper.EndExtTag(CachePerfSightName);
			CachePerfSightName = "";
		}
		PlotModel.Instance.KeepBgAudio = false;
		PlotModel.Instance.UseFixedText = false;
		PlotModel.Instance.ResetAudioState();
		PlotModel.Instance.IsInPlot = false;
		PlotFormationMemory.Restore();
		PlotModel.Instance.FinishMontage();
		SequenceController.Instance.ManualFinish();
		PlotModel.Instance.SetRender(enable: false);
		PlotModel.Instance.SetInPlotGameBudget(enable: false);
		PlotModel.Instance.FinishTemplate();
		PlotModel.Instance.PlotWeather.OnPlotEnd();
		PlotModel.Instance.PlotTimeOfDay.OnPlotEnd();
		PlotModel.Instance.PlotCleanRange.Close();
		PlotModel.Instance.PlotAvg.OnPlotEnd();
		PlotModel.Instance.ClearOptionReadState();
		PlotModel.Instance.PlotConfig.DisableInput = false;
		PlotModel.Instance.IsTipsViewShowed = false;
		PlotModel.Instance.CurTalkItem = null;
		PlotModel.Instance.CurShowTalk = null;
		PlotModel.Instance.TimeLimitedOptionTag = false;
		PlotModel.Instance.IsTeleportTransitionSeq = false;
		Global.CharacterCameraManager.FadeAmount = 0f;
		CameraController.Instance.ExitDialogMode();
		InputDistributeController.Instance.RefreshInputTag();
		TogglePlotProtect(inEnable: false);
		RestoreAiRole("OnEndPlotNetwork");
		EnableViewControl(bEnable: false);
		if (PlotModel.Instance.HasEnterMovieMode)
		{
			PlotModel.Instance.HasEnterMovieMode = false;
			MovieModeController.Instance.ExitMovieMode(new ExitMovieModeParams
			{
				BlendTime = 0f
			});
		}
		PlotResultInfo plotResult = PlotModel.Instance.PlotResult;
		EventSystem.Instance.Emit(EEventName.PlotNetworkEnd, plotResult);
		if (UiManager.Instance.IsViewOpen(EUiViewName.MusicSubtitleView))
		{
			UiManager.Instance.CloseView(EUiViewName.MusicSubtitleView);
		}
		PreloadControllerNew.Instance.RemovePlot(plotResult.FlowListName ?? string.Empty, plotResult.FlowId.GetValueOrDefault(), plotResult.StateId.GetValueOrDefault());
		PreloadModelNew.Instance.PlotUiAssetManager.RemovePlotUiAsset(plotResult.FormatId);
		PreloadModelNew.Instance.PlotUiAssetManager.CancelHangingTask(plotResult.FormatId);
		plotResult.Reset();
		PlotModel.Instance.ClearContext();
		PlotModel.Instance.PlotTextReplacer.Clear();
		PlotModel.Instance.PlotConfig.ResetForPlotLifecycle();
		if (PlotModel.Instance.PlotPendingList.Count > 0)
		{
			PlotModel.Instance.IsBackInteractionAfterFlow = false;
			EndInteraction(isPlayFlow: true);
			return;
		}
		if (PlotModel.Instance.IsBackInteractionAfterFlow)
		{
			PlotModel.Instance.IsBackInteractionAfterFlow = false;
			TriggerInteraction();
		}
		SequenceModel.Instance.SkipUiWaiting = false;
		PlotModel.Instance.SeamlessLockState = false;
	}

	public void CloseAllUi(long? ownerId = null)
	{
		PlotViewManager.ClosePlotView(ownerId);
		PlotViewManager.CloseTipsView();
	}

	public void ClearUi(long? ownerId = null)
	{
		PlotViewManager.ClearPlotSubtitle(ownerId);
	}

	public void HideUi(bool isHidden, long? ownerId = null)
	{
		PlotViewManager.HidePlotUi(isHidden, ownerId);
	}

	public EUiViewName? GetCurrentViewName()
	{
		return PlotViewManager.GetCurrentViewName();
	}

	public void OpenPlotView(EUiViewName viewName, TCallback? callback = null, UiParam? param = null, long? ownerId = null)
	{
		PlotViewManager.OpenPlotView(viewName, callback, param, ownerId);
	}

	public void OpenCurrentPlotView(TCallback? callback = null, UiParam? param = null, long? ownerId = null)
	{
		EUiViewName? plotViewName = PlotModel.Instance.PlotConfig.PlotViewName;
		if (plotViewName.HasValue)
		{
			PlotViewManager.OpenPlotView(plotViewName.Value, callback, param, ownerId);
		}
		else
		{
			callback?.Invoke(result: true);
		}
	}

	public void WaitViewCallback(TCallback callback)
	{
		PlotViewManager.WaitOpenCallback(callback);
	}

	public void RemoveViewCallback(TCallback callback)
	{
		PlotViewManager.RemoveCallback(callback);
	}

	public void HandleShowCenterText(bool isPopView)
	{
		EUiViewName eUiViewName = (isPopView ? EUiViewName.PlotTransitionViewPop : EUiViewName.PlotTransitionView);
		if (UiManager.Instance.IsViewShow(eUiViewName))
		{
			EventSystem.Instance.Emit(EEventName.UpdatePlotCenterText);
		}
		else
		{
			if (UiManager.Instance.IsViewOpen(eUiViewName))
			{
				return;
			}
			if (isPopView)
			{
				UiManager.Instance.OpenView(eUiViewName, null, (bool _1, int _2) =>
				{
					EventSystem.Instance.Emit(EEventName.UpdatePlotCenterText);
				});
			}
			else
			{
				UiManager.Instance.OpenViewByPlot(eUiViewName, null, (bool _1, int _2) =>
				{
					EventSystem.Instance.Emit(EEventName.UpdatePlotCenterText);
				});
			}
		}
	}

	public bool ShowTipsView(ITalkItem talkItem, EPromptStyle style, UiParam uiParam)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		PlotModel.Instance.CurTalkItem = talkItem;
		if (PlotViewManager.UpdateTipsSubtitle(talkItem))
		{
			return true;
		}
		PlotModel.Instance.IsTipsViewShowed = true;
		UniTaskExtensions.Forget(PlotViewManager.OpenTipsView(style, uiParam));
		return true;
	}

	public void ShowSystemOption(ITalkItem talkItem, Action<int, List<ActionInfo>> callback)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I4
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Invalid comparison between Unknown and I4
		ITalkItemSystemOption config = (ITalkItemSystemOption)(object)((talkItem is ITalkItemSystemOption) ? talkItem : null);
		ITalkItemSystemOption val = config;
		if (val != null && (int)val.OptionConfig.Type == 0)
		{
			ISystemOptionType optionConfig = config.OptionConfig;
			IRogueRandomEventOption val2 = (IRogueRandomEventOption)(object)((optionConfig is IRogueRandomEventOption) ? optionConfig : null);
			IRoguelikeRandomEventOpenParam param = new RoguelikeRandomEventOpenParam
			{
				BindId = val2.EventId,
				SelectCallback = (int index) =>
				{
					callback(((ITalkItem)config).Options.FindIndex((ITalkOption option) =>
					{
						ITalkOptionParamType typeParams = option.TypeParams;
						return ((ITalkOptionRogueRandomEvent)((typeParams is ITalkOptionRogueRandomEvent) ? typeParams : null)).OptionId == index;
					}), ((ITalkItem)config).Options.Find((ITalkOption option) =>
					{
						ITalkOptionParamType typeParams = option.TypeParams;
						return ((ITalkOptionRogueRandomEvent)((typeParams is ITalkOptionRogueRandomEvent) ? typeParams : null)).OptionId == index;
					}).Actions);
				}
			};
			UiManager.Instance.OpenView(EUiViewName.RoguelikeRandomEventView, param);
		}
		else if ((int)config.OptionConfig.Type == 2)
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.GravityFlipView))
			{
				EventSystem.Instance.Emit(EEventName.OnGravityFlipAnimFinish);
				return;
			}
			IGravityFlipViewOpenParam param2 = new GravityFlipViewOpenParam
			{
				SelectCallback = (int index) =>
				{
					callback(index, new List<ActionInfo>());
				}
			};
			UiManager.Instance.OpenView(EUiViewName.GravityFlipView, param2);
		}
		else
		{
			if ((int)config.OptionConfig.Type != 1)
			{
				return;
			}
			ISystemOptionType optionConfig2 = config.OptionConfig;
			IPermanentRogueRandomEvent val3 = (IPermanentRogueRandomEvent)(object)((optionConfig2 is IPermanentRogueRandomEvent) ? optionConfig2 : null);
			if (val3 == null)
			{
				return;
			}
			IRoguelikeRandomEventOpenParam param3 = new RoguelikeRandomEventOpenParam
			{
				BindId = val3.EventId,
				SelectCallback = (int index) =>
				{
					callback(((ITalkItem)config).Options.FindIndex((ITalkOption option) =>
					{
						ITalkOptionParamType typeParams = option.TypeParams;
						return ((ITalkOptionRogueRandomEvent)((typeParams is ITalkOptionRogueRandomEvent) ? typeParams : null)).OptionId == index;
					}), ((ITalkItem)config).Options.Find((ITalkOption option) =>
					{
						ITalkOptionParamType typeParams = option.TypeParams;
						return ((ITalkOptionRogueRandomEvent)((typeParams is ITalkOptionRogueRandomEvent) ? typeParams : null)).OptionId == index;
					}).Actions);
				}
			};
			UiManager.Instance.OpenView(EUiViewName.RoguelikeRandomEventView, param3);
		}
	}

	public void HandleSeqPlayerInput(bool inDisableInput, bool inDisableLookupInput)
	{
		if (GlobalData.GameInstance == null)
		{
			return;
		}
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		APlayerController characterController = (APlayerController)(object)Global.CharacterController;
		if (baseCharacter != null && characterController != null)
		{
			if (!inDisableInput)
			{
				InputDistributeModel.Instance.SetInputDistributeTag("FightInputRoot");
			}
			InteractionModel.Instance.SetInteractionHintDisable(inDisableInput);
			((AController)characterController).SetIgnoreLookInput(inDisableLookupInput);
		}
	}

	public void TogglePlotProtect(bool inEnable)
	{
		if (IsInPlotProtect != inEnable)
		{
			IsInPlotProtect = inEnable;
			if (inEnable)
			{
				PlotModel.Instance.SaveCharacterLockOn();
			}
			else
			{
				PlotModel.Instance.RevertCharacterLockOn();
			}
		}
		if (inEnable)
		{
			ProtectCurrentRole();
		}
		else
		{
			RemoveAllProtect();
		}
	}

	public void ProtectCurrentRole()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !PlotProtectEntityIds.Add(getCurrentEntity.Id))
		{
			return;
		}
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null);
		}
		CharacterBuffComponent characterBuffComponent = (CharacterBuffComponent)obj;
		object obj2;
		if (getCurrentEntity == null)
		{
			obj2 = null;
		}
		else
		{
			WorldEntity? entity2 = getCurrentEntity.Entity;
			obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj2;
		if (baseTagComponent != null)
		{
			if (!baseTagComponent.HasTag(PlotProtectTag))
			{
				baseTagComponent.AddTag(PlotProtectTag);
			}
			if (!baseTagComponent.HasTag(PlotTag))
			{
				baseTagComponent.AddTag(PlotTag);
			}
		}
		characterBuffComponent?.AddBuff(3037L, new AddBuffParam
		{
			InstigatorId = characterBuffComponent.CreatureDataId,
			Reason = "PlotController.ProtectCurrentRole"
		});
	}

	private void RemoveAllProtect()
	{
		foreach (int plotProtectEntityId in PlotProtectEntityIds)
		{
			Entity entity = EntitySystem.Instance.Get(plotProtectEntityId);
			RemoveProtect(entity, removeTag: true);
		}
		PlotProtectEntityIds.Clear();
	}

	private void RemoveProtect(Entity? entity, bool removeTag)
	{
		CharacterBuffComponent obj = ((entity != null) ? entity.GetComponent<CharacterBuffComponent>() : null);
		BaseTagComponent baseTagComponent = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
		if (removeTag)
		{
			baseTagComponent?.RemoveTag(PlotProtectTag);
			baseTagComponent?.RemoveTag(PlotTag);
		}
		obj?.RemoveBuff(3037L, -1, "PlotController.RemoveProtect");
	}

	public bool IsEnableInteract()
	{
		if (PlotModel.Instance.IsInPlot && PlotModel.Instance.PlotConfig.PlotLevel != EPlotLevel.LevelD)
		{
			return PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelE;
		}
		return true;
	}

	public bool NeedInputRefresh()
	{
		if (!PlotModel.Instance.IsInPlot)
		{
			return PlotModel.Instance.PlotPendingList.Count > 0;
		}
		return true;
	}

	public bool TriggerInteraction(bool showOption = true)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		if (PlotModel.Instance.IsInPlot)
		{
			if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelD || PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelE)
			{
				PlotModel.Instance.IsInInteraction = true;
				SetBackInteractionAfterFlow();
				FlowController.Instance.FinishFlow("触发交互结束剧情");
				return true;
			}
			return false;
		}
		PlotModel.Instance.IsInInteraction = true;
		PlotModel.Instance.PlotConfig.SetMode(new SetPlotMode
		{
			Mode = EPlotModeExtensions.ToEnumString((EPlotMode)2),
			IsSwitchMainRole = false,
			UseFlowCamera = true
		}, isInInteraction: true);
		PlotModel.Instance.ApplyPlotConfig();
		int? currentInteractEntityId = InteractionModel.Instance.CurrentInteractEntityId;
		if (currentInteractEntityId.HasValue)
		{
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(currentInteractEntityId.Value);
			if (entityById == null)
			{
				EndInteraction();
				return false;
			}
			WorldEntity? entity = entityById.Entity;
			PawnInteractNewComponent pawnInteractNewComponent = ((entity != null) ? ((Entity)entity).GetComponent<PawnInteractNewComponent>() : null);
			if (pawnInteractNewComponent == null)
			{
				EndInteraction();
				return false;
			}
			if (!pawnInteractNewComponent.IsPawnInteractive())
			{
				EndInteraction();
				return false;
			}
			PlotModel.Instance.CurrentInteractEntity = entityById;
			EventSystem.Instance.EmitWithTarget(entityById.Entity, EEventName.OnInteractPlotStart);
			PawnInteractController pawnInteractController = pawnInteractNewComponent.GetInteractController();
			PlotModel.Instance.InteractController = pawnInteractController;
			OpenPlotView(EUiViewName.PlotView, (bool result) =>
			{
				if ((showOption & result) && PlotModel.Instance.IsInInteraction)
				{
					EventSystem.Instance.Emit(EEventName.TriggerPlotInteraction, pawnInteractController);
				}
				if (result)
				{
					EventSystem.Instance.Emit(EEventName.PlotInteractViewOpen);
				}
				else
				{
					EndInteraction();
				}
			});
		}
		else
		{
			EndInteraction();
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)17, "交互目标为空", default(ReadOnlySpan<(string, object)>));
		}
		return true;
	}

	public void EndInteractionByInteractController(PawnInteractController interactController)
	{
		if (PlotModel.Instance.InteractController == interactController)
		{
			EndInteraction();
		}
	}

	public void EndInteraction(bool isPlayFlow = false, bool isForce = false)
	{
		if (PlotModel.Instance.IsInInteraction || isForce)
		{
			PlotModel.Instance.IsInInteraction = false;
			PlotModel.Instance.InteractController = null;
			if (!isPlayFlow)
			{
				PlotModel.Instance.ResetAudioState();
				CameraController.Instance.ExitDialogMode();
				CloseAllUi();
				InputDistributeController.Instance.RefreshInputTag();
				TogglePlotProtect(inEnable: false);
				RestoreAiRole("EndInteraction");
			}
			else
			{
				ClearUi();
			}
			if (PlotModel.Instance.CurrentInteractEntity == null)
			{
				Log.Instance.Warn((ELogModule)133, (ELogAuthor)37, "当前交互目标为空", default(ReadOnlySpan<(string, object)>));
				return;
			}
			EventSystem.Instance.EmitWithTarget(PlotModel.Instance.CurrentInteractEntity.Entity, EEventName.OnInteractPlotEnd);
			PlotModel.Instance.CurrentInteractEntity = null;
		}
	}

	public void SetBackInteractionAfterFlow()
	{
		PlotModel.Instance.IsBackInteractionAfterFlow = true;
	}

	public List<ITalkItem>? GetTalkItemsOfFlow(PlayFlow? flow)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Invalid comparison between Unknown and I4
		if (flow == null)
		{
			return null;
		}
		IReadOnlyList<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(flow.FlowListName, flow.FlowId, flow.StateId);
		if (flowStateActions == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("FlowListName", flow.FlowListName);
			buffer[1] = ("FlowId", flow.FlowId);
			buffer[2] = ("StateId", flow.StateId);
			instance.Warn((ELogModule)33, (ELogAuthor)7, "[PlotController.StartPlotNetwork] 无法找到对应剧情的状态", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		ActionInfo val = null;
		foreach (ActionInfo item in flowStateActions)
		{
			if ((int)item.Name == 87)
			{
				val = item;
				break;
			}
		}
		if (val == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("FlowListName", flow.FlowListName);
			buffer2[1] = ("FlowId", flow.FlowId);
			buffer2[2] = ("StateId", flow.StateId);
			instance2.Warn((ELogModule)33, (ELogAuthor)7, "[PlotController.StartPlotNetwork] 无法找到对应剧情的ShowTalk行为", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		ActionParams val2 = val.Params;
		ActionParams obj = ((val2 is ShowTalk) ? val2 : null);
		if (obj == null)
		{
			return null;
		}
		return ((ShowTalk)obj).TalkItems;
	}

	public string? GetTalkItemsOfCenterText(PlayFlow? flow)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Invalid comparison between Unknown and I4
		if (flow == null)
		{
			return null;
		}
		IReadOnlyList<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(flow.FlowListName, flow.FlowId, flow.StateId);
		if (flowStateActions == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("FlowListName", flow.FlowListName);
			buffer[1] = ("FlowId", flow.FlowId);
			buffer[2] = ("StateId", flow.StateId);
			instance.Warn((ELogModule)33, (ELogAuthor)46, "[PlotController.StartPlotNetwork] 无法找到对应剧情的状态", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		ActionInfo val = null;
		foreach (ActionInfo item in flowStateActions)
		{
			if ((int)item.Name == 85)
			{
				val = item;
				break;
			}
		}
		if (val == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("FlowListName", flow.FlowListName);
			buffer2[1] = ("FlowId", flow.FlowId);
			buffer2[2] = ("StateId", flow.StateId);
			instance2.Warn((ELogModule)33, (ELogAuthor)46, "[PlotController.StartPlotNetwork] 无法找到对应剧情的ShowCenterText行为", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		ActionParams val2 = val.Params;
		ActionParams obj = ((val2 is ShowCenterText) ? val2 : null);
		if (obj == null)
		{
			return null;
		}
		return ((ShowCenterText)obj).TidCenterText;
	}

	public ShowCenterText? GetTalkItemsOfCenterTextForTeleport()
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Invalid comparison between Unknown and I4
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Invalid comparison between Unknown and I4
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Invalid comparison between Unknown and I4
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Expected Obj, but got Unknown
		PlotFlow playFlow = PlotModel.Instance.PlayFlow;
		if (playFlow == null)
		{
			return null;
		}
		IReadOnlyList<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(playFlow.FlowListName ?? string.Empty, playFlow.FlowId.GetValueOrDefault(), playFlow.StateId.GetValueOrDefault());
		if (flowStateActions == null || flowStateActions.Count <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("FlowListName", playFlow.FlowListName);
			buffer[1] = ("FlowId", playFlow.FlowId);
			buffer[2] = ("StateId", playFlow.StateId);
			instance.Warn((ELogModule)33, (ELogAuthor)46, "[PlotController.StartPlotNetwork] 无法找到对应剧情的状态", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		ActionInfo val = flowStateActions[0];
		if (val == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("FlowListName", playFlow.FlowListName);
			buffer2[1] = ("FlowId", playFlow.FlowId);
			buffer2[2] = ("StateId", playFlow.StateId);
			instance2.Warn((ELogModule)33, (ELogAuthor)46, "[PlotController.StartPlotNetwork] 无法找到对应剧情的ShowCenterText行为", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		if ((int)val.Name == 85)
		{
			ActionParams val2 = val.Params;
			return (ShowCenterText?)(object)((val2 is ShowCenterText) ? val2 : null);
		}
		if ((int)val.Name == 87)
		{
			ActionParams val3 = val.Params;
			ShowTalk val4 = (ShowTalk)(object)((val3 is ShowTalk) ? val3 : null);
			if (val4 != null && val4.TalkItems.Count > 0 && (int)val4.TalkItems[0].Type.GetValueOrDefault() == 2)
			{
				ITalkItem val5 = val4.TalkItems[0];
				ITalkItemCenterText val6 = (ITalkItemCenterText)(object)((val5 is ITalkItemCenterText) ? val5 : null);
				ShowCenterText val7 = new ShowCenterText();
				float? totalTime;
				if (val6 == null)
				{
					totalTime = null;
				}
				else
				{
					IShowCenterTextParams centerTextConfig = val6.CenterTextConfig;
					totalTime = ((centerTextConfig != null) ? centerTextConfig.TotalTime : ((float?)null));
				}
				val7.TotalTime = totalTime;
				object textStyle;
				if (val6 == null)
				{
					textStyle = null;
				}
				else
				{
					IShowCenterTextParams centerTextConfig2 = val6.CenterTextConfig;
					textStyle = ((centerTextConfig2 != null) ? centerTextConfig2.TextStyle : null);
				}
				val7.TextStyle = (ITextStyle)textStyle;
				object bgImageId;
				if (val6 == null)
				{
					bgImageId = null;
				}
				else
				{
					IShowCenterTextParams centerTextConfig3 = val6.CenterTextConfig;
					bgImageId = ((centerTextConfig3 != null) ? centerTextConfig3.BgImageId : null);
				}
				val7.BgImageId = (string)bgImageId;
				bool? isMulLine;
				if (val6 == null)
				{
					isMulLine = null;
				}
				else
				{
					IShowCenterTextParams centerTextConfig4 = val6.CenterTextConfig;
					isMulLine = ((centerTextConfig4 != null) ? centerTextConfig4.IsMulLine : ((bool?)null));
				}
				val7.IsMulLine = isMulLine;
				bool? isManualNext;
				if (val6 == null)
				{
					isManualNext = null;
				}
				else
				{
					IShowCenterTextParams centerTextConfig5 = val6.CenterTextConfig;
					isManualNext = ((centerTextConfig5 != null) ? centerTextConfig5.IsManualNext : ((bool?)null));
				}
				val7.IsManualNext = isManualNext;
				bool? isCancelAutoLine;
				if (val6 == null)
				{
					isCancelAutoLine = null;
				}
				else
				{
					IShowCenterTextParams centerTextConfig6 = val6.CenterTextConfig;
					isCancelAutoLine = ((centerTextConfig6 != null) ? centerTextConfig6.IsCancelAutoLine : ((bool?)null));
				}
				val7.IsCancelAutoLine = isCancelAutoLine;
				val7.TextId = val4.TalkItems[0].TextId ?? 1;
				val7.TidCenterText = val4.TalkItems[0].TidTalk;
				return val7;
			}
		}
		return null;
	}

	public void TriggerBlackSequence()
	{
		EventSystem.Instance.Emit(EEventName.TriggerBlackSequence);
	}

	public void ChangeWeather(int weatherId, bool isInherit, float tweenTime)
	{
		if (PlotModel.Instance.IsInPlot || GlobalData.IsPlayInEditor)
		{
			PlotModel.Instance.PlotWeather.ChangeWeather(weatherId, isInherit, tweenTime);
		}
	}

	public void ChangePlotTimeOfDay(bool isInherit, int startSecond, int endSecond = 0, int tweenSecond = 0)
	{
		if (PlotModel.Instance.IsInPlot || GlobalData.IsPlayInEditor)
		{
			PlotModel.Instance.PlotTimeOfDay.SetTimeDuration(isInherit, startSecond, endSecond, tweenSecond);
		}
	}

	public void EnableViewControl(bool bEnable)
	{
		PlotModel.Instance.CanControlView = bEnable;
		PlotModel.Instance.UpdateLastViewControl();
		EventSystem.Instance.Emit(EEventName.PlotEnableControlView, bEnable);
	}

	private bool GetLastViewControl()
	{
		return PlotModel.Instance.GetLastViewControl();
	}

	public void UpdateViewControl(bool bEnable)
	{
		Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[ViewControl]UpdateViewControl", new ReadOnlySpan<(string, object)>(("value", (object)bEnable)));
		PlotModel.Instance.CanControlView = bEnable;
		EventSystem.Instance.Emit(EEventName.PlotEnableControlView, bEnable);
	}

	public void ResetViewControl()
	{
		bool lastViewControl = GetLastViewControl();
		Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[ViewControl]ResetViewControl", new ReadOnlySpan<(string, object)>(("value", (object)lastViewControl)));
		EnableViewControl(lastViewControl);
	}

	public void HideSummonedEntity()
	{
		foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities())
		{
			if (teamEntity == null || !teamEntity.Valid)
			{
				continue;
			}
			WorldEntity? entity = teamEntity.Entity;
			foreach (long customServerEntityId in ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null).CustomServerEntityIds)
			{
				int num = (int)customServerEntityId;
				EntityHandle entity2 = CreatureModel.Instance.GetEntity(num);
				if (entity2 == null || !entity2.Valid)
				{
					continue;
				}
				WorldEntity entity3 = entity2.Entity;
				if (entity3 == null)
				{
					continue;
				}
				BattleBubbleComponent component = ((Entity)entity3).GetComponent<BattleBubbleComponent>();
				if (component != null)
				{
					if (!((Entity)entity3).HasDisableKey((EEntityDisableKey)2))
					{
						component.SetBubbleEnable(enable: false);
					}
				}
				else
				{
					CreatureController.Instance.SetEntityEnable((Entity?)(object)entity3, enable: false, "剧情隐藏伴生物");
				}
			}
		}
	}

	public void HideAiRole(string reason)
	{
		PlotAiRoleHider.Hide(reason);
	}

	public void RestoreAiRole(string reason)
	{
		PlotAiRoleHider.Restore(reason);
	}

	public void TestOpenTick(Action handle)
	{
		TestId = AddTick((float delta) =>
		{
			handle();
		});
	}

	public void TestCloseTick()
	{
		RemoveTick(TestId);
	}

	public int AddTick(Action<float> handle)
	{
		TickHandleId++;
		TickCount++;
		TickGroup[TickHandleId] = handle;
		return TickHandleId;
	}

	public void RemoveTick(int id)
	{
		if (TickGroup.Remove(id))
		{
			TickCount--;
		}
	}

	public void TickAll(float delta)
	{
		if (TickCount <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, Action<float>> item2 in TickGroup)
		{
			try
			{
				item2.Value(delta);
			}
			catch (Exception item)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("name", item2.Key);
				buffer[1] = ("error", item);
				instance.Error((ELogModule)10, (ELogAuthor)27, "PlotModel Tick 异常", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public SceneTeamItem? FindMainRoleTeamItem()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true))
		{
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(teamItem.GetConfigId);
			if (baseRoleId == 0 || !RoleModel.Instance.IsMainRole(baseRoleId))
			{
				continue;
			}
			PlayerInfoModel instance = PlayerInfoModel.Instance;
			if (instance == null)
			{
				continue;
			}
			instance.GetPlayerGender();
			if (false)
			{
				continue;
			}
			Nullable mainRoleById = RoleConfig.Instance.GetMainRoleById(baseRoleId);
			int? num;
			if (!mainRoleById.HasValue)
			{
				num = null;
			}
			else
			{
				MainRoleConfig valueOrDefault = mainRoleById.GetValueOrDefault();
				num = valueOrDefault.Gender;
			}
			if (num != (int?)PlayerInfoModel.Instance.GetPlayerGender() || teamItem.IsDead())
			{
				continue;
			}
			RoleDataBase roleDataBase = (RoleConfig.Instance.IsTrialRole(teamItem.GetConfigId) ? ((RoleDataBase)RoleModel.Instance.GetRoleRobotData(teamItem.GetConfigId)) : ((RoleDataBase)RoleModel.Instance.GetRoleInstanceById(teamItem.GetConfigId)));
			if (roleDataBase != null)
			{
				int roleSkinId = roleDataBase.GetRoleSkinId();
				RoleSkin roleSkinConfig = RoleSkinModel.Instance.GetRoleSkinData(roleSkinId).GetRoleSkinConfig();
				if (roleSkinConfig.GroupId != PlotModel.Instance.PlotConfig.PlayerSkinId)
				{
					continue;
				}
			}
			return teamItem;
		}
		return null;
	}

	public SceneTeamItem? FindMainRoleTeamItemForFormationMemory()
	{
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true))
		{
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(teamItem.GetConfigId);
			if (baseRoleId != 0 && RoleModel.Instance.IsMainRole(baseRoleId))
			{
				return teamItem;
			}
		}
		return null;
	}

	public void RequestChangeRole()
	{
		SceneTeamItem sceneTeamItem = FindMainRoleTeamItem();
		if (sceneTeamItem != null)
		{
			SceneTeamController.Instance.RequestChangeRole(sceneTeamItem.GetCreatureDataId(), new RequestChangeRoleParams
			{
				GoBattleInvincible = true,
				CanUseGoBattleSkill = false
			});
		}
	}

	public void RestoreChangeRole()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		SceneTeamRole sceneTeamRole = SceneTeamModel.Instance.GetTeamPlayerData(playerId)?.GetGroup(ETeamGroupType.Battle)?.GetCurrentRole();
		if (sceneTeamRole != null)
		{
			SceneTeamController.Instance.RequestChangeRole(sceneTeamRole.CreatureDataId, new RequestChangeRoleParams
			{
				GoBattleInvincible = true,
				CanUseGoBattleSkill = false
			});
		}
	}

	public void ManualAdaptAspectRatio(float time)
	{
		PlotAspectTransformView? plotAspectTransformView = PlotModel.Instance.PlotAspectTransformView;
		if (plotAspectTransformView != null && plotAspectTransformView.IsShowing)
		{
			UCineCameraComponent cineCameraComponent = ((ACineCameraActor)CameraModel.Instance.MainModel.SequenceCamera.DisplayComponent.CineCamera).GetCineCameraComponent();
			int num = 0;
			int num2 = 0;
			((APlayerController)Global.CharacterController).GetViewportSize(ref num, ref num2);
			float num3 = num;
			float num4 = num2;
			float num5 = num3 / num4;
			PlotModel.Instance.PlotAspectTransformView?.EnableAutoBlendOut(time);
			((UCameraComponent)cineCameraComponent).bConstrainAspectRatio = false;
			if (cineCameraComponent.Filmback.SensorWidth / cineCameraComponent.Filmback.SensorHeight < num5)
			{
				cineCameraComponent.Filmback.SensorWidth = cineCameraComponent.Filmback.SensorHeight * num5;
			}
			else
			{
				cineCameraComponent.Filmback.SensorHeight = cineCameraComponent.Filmback.SensorWidth / num5;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCreateAspectTransformView_003Ed__97))]
	public UniTask CreateAspectTransformView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAspectTransformView_003Ed__97 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAspectTransformView_003Ed__97>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RemoveAspectTransformView()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (PlotModel.Instance.PlotAspectTransformView != null)
		{
			UniTaskExtensions.Forget<bool>(PlotModel.Instance.PlotAspectTransformView.CloseMeAsync());
			PlotModel.Instance.PlotAspectTransformView = null;
		}
	}

	public void ClearAnsPreloadGuaranteeCache()
	{
		PreloadPlotName = null;
		PreloadPlotId = null;
		PreloadStateId = null;
		TriggerMontage = null;
		TriggerAnimIns = null;
	}

	public void RegisterOnMontageEnd(string plotName, int plotId, int plotStateId, UAnimInstance? animIns)
	{
		if (animIns != null)
		{
			TriggerMontage = animIns.GetCurrentActiveMontage();
			TriggerAnimIns = animIns;
			RemovePreloadOnMontageEndImp();
			animIns.OnMontageEnded.Remove((Action<UAnimMontage, bool>)RemovePreloadOnMontageEnd);
			animIns.OnMontageEnded.Add((Action<UAnimMontage, bool>)RemovePreloadOnMontageEnd);
			PreloadPlotName = plotName;
			PreloadPlotId = plotId;
			PreloadStateId = plotStateId;
		}
	}

	private void RemovePreloadOnMontageEnd(UAnimMontage? montage, bool isInterrupted)
	{
		if (montage != null && montage == TriggerMontage)
		{
			UAnimInstance? triggerAnimIns = TriggerAnimIns;
			if (triggerAnimIns != null)
			{
				triggerAnimIns.OnMontageEnded.Remove((Action<UAnimMontage, bool>)RemovePreloadOnMontageEnd);
			}
			RemovePreloadOnMontageEndImp();
		}
	}

	private void RemovePreloadOnMontageEndImp()
	{
		if (!PlotModel.Instance.AnsPreloadMark)
		{
			PreloadPlotName = null;
			PreloadPlotId = null;
			PreloadStateId = null;
		}
		else if (PreloadPlotName != null && PreloadPlotId.HasValue && PreloadStateId.HasValue)
		{
			PreloadControllerNew.Instance.RemovePlot(PreloadPlotName, PreloadPlotId.Value, PreloadStateId.Value);
			string plotId = $"{PreloadPlotName},{PreloadPlotId.Value},{PreloadStateId.Value}";
			PreloadModelNew.Instance.PlotUiAssetManager.RemovePlotUiAsset(plotId);
			CloseAllUi();
			SequenceModel.Instance.SkipUiWaiting = false;
			PlotModel.Instance.SeamlessLockState = false;
			PlotModel.Instance.AnsPreloadMark = false;
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "TsAnimNotifyStatePreloadPlot ANS结束时演出未触发, 卸载预加载的资源", new ReadOnlySpan<(string, object)>(("PlotName", (object)PreloadPlotName)));
			PreloadPlotName = null;
			PreloadPlotId = null;
			PreloadStateId = null;
		}
	}

	private void OnServerNotifyRemovePreloadFlows(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RemovePreloadFlowsNotify val = (RemovePreloadFlowsNotify)msg;
		PreloadControllerNew.Instance.RemovePlot(val.FlowListName, val.FlowId, val.StateId);
		Log.Instance.Info((ELogModule)115, (ELogAuthor)75, "收到服务器通知移除预加载的剧情", new ReadOnlySpan<(string, object)>(("Plot", (object)val.FlowGuid)));
	}

	public static PlotController GetOrCreateInstance()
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
		_Instance = new PlotController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PlotController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
