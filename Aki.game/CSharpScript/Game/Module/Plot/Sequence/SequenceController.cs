using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Data.Sequence.Struct;
using AkiClient.Game.Aki.Sequence.Manager;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.Sequence.Assistant;
using CSharpScript.Game.Module.Plot.Sequence.NpcPerformState;
using CSharpScript.Game.Module.SubLevelLoading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence;

[TickController(0)]
public class SequenceController : ControllerWithAssistantBase
{
	private enum EAssistantType
	{
		SequenceAssistant,
		ActorAssistant,
		FunctionAssistant,
		CameraAssistant,
		RenderAssistant,
		FlowAssistant,
		UiAssistant
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckSwitchSubLevelWithTimeout_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private TimerHandle _003Chandle_003E5__2;

		private Awaiter<int> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected Obj, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<int> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0117;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01af;
				}
				if (SubLevelLoadingModel.Instance.LoadSubLevelPromise != null)
				{
					Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "Sequence间等待子关卡切换开始", default(ReadOnlySpan<(string, object)>));
					int timeoutS = 10;
					int num2 = timeoutS * 1000;
					if (num2 > 0)
					{
						CustomPromise timeoutPromise = new CustomPromise();
						_003Chandle_003E5__2 = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
						{
							Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "Sequence间等待子关卡切换超时", new ReadOnlySpan<(string, object)>(("timeoutS", (object)timeoutS)));
							timeoutPromise.SetResult();
						}), (float)num2, (Stat)null, (string)null, true, 1f);
						val = UniTask.WhenAny(new UniTask[2]
						{
							PlotController.Instance.CheckSwitchSubLevel(),
							timeoutPromise.Promise
						}).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CCheckSwitchSubLevelWithTimeout_003Ed__45>(ref val, ref this);
							return;
						}
						goto IL_0117;
					}
					UniTask val3 = PlotController.Instance.CheckSwitchSubLevel();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckSwitchSubLevelWithTimeout_003Ed__45>(ref val2, ref this);
						return;
					}
					goto IL_01af;
				}
				goto end_IL_0007;
				IL_01b6:
				Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "Sequence间等待子关卡切换完成", default(ReadOnlySpan<(string, object)>));
				goto end_IL_0007;
				IL_0117:
				val.GetResult();
				if (_003Chandle_003E5__2 != null && TimerSystem.Instance.Has(_003Chandle_003E5__2))
				{
					TimerSystem.Instance.Remove(_003Chandle_003E5__2);
				}
				_003Chandle_003E5__2 = null;
				goto IL_01b6;
				IL_01af:
				val2.GetResult();
				goto IL_01b6;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitSubLevelThenContinue_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SequenceController _003C_003E4__this;

		public Action<bool> callback;

		private PlaySequenceData _003CconfigBeforeWait_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SequenceController sequenceController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				bool needWaitSwitchSubLevelComplete = sequenceController.Model.NeedWaitSwitchSubLevelComplete;
				sequenceController.Model.NeedWaitSwitchSubLevelComplete = false;
				if (needWaitSwitchSubLevelComplete)
				{
					_003CconfigBeforeWait_003E5__2 = sequenceController.Model.Config;
					UniTask val2 = sequenceController.CheckSwitchSubLevelWithTimeout();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitSubLevelThenContinue_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				sequenceController.ForEachPlaySequence(callback);
				goto end_IL_000e;
				IL_00a3:
				val.GetResult();
				if (sequenceController.Model.State == ESequenceState.Playing && sequenceController.Model.Config == _003CconfigBeforeWait_003E5__2)
				{
					sequenceController.ForEachPlaySequence(callback);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CconfigBeforeWait_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CconfigBeforeWait_003E5__2 = null;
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

	private CustomPromise<bool?>? CheckRenderDataPromise;

	private CustomPromise<bool>? ForceStreamPromise;

	private SequenceModel? Model;

	private const int DEFAULT_WAIT_SUB_LEVEL_TIMEOUT_S = 10;

	private const int WAIT_RENDER_DATA_TIMEOUT_S = 40;

	private readonly int ForceStreamTimeoutMs = 10000;

	private readonly int WaitRenderDataTimeoutMs = 40000;

	private TimerHandle? CheckRenderDataTimeoutHandle;

	private int PostPhysicsAfterTickId;

	private long LastPostPhysicsFrame = -1L;

	private TimerHandle? DelayPlayTimerHandle;

	private readonly PlotBlendOutKuroFI BlendOutKuroFI = new PlotBlendOutKuroFI();

	public bool GmForceCollectExtraTexture;

	private static SequenceController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	private SequenceAssistant SequenceAssistant => Assistants[0] as SequenceAssistant;

	private ActorAssistant ActorAssistant => Assistants[1] as ActorAssistant;

	private FunctionAssistant FunctionAssistant => Assistants[2] as FunctionAssistant;

	private CameraAssistant CameraAssistant => Assistants[3] as CameraAssistant;

	private RenderAssistant RenderAssistant => Assistants[4] as RenderAssistant;

	private FlowAssistant FlowAssistant => Assistants[5] as FlowAssistant;

	private UiAssistant UiAssistant => Assistants[6] as UiAssistant;

	public Event<ESequenceEventName> Event => UiAssistant.Event;

	public static SequenceController Instance => _Instance;

	protected override bool OnInit()
	{
		bool result = base.OnInit();
		Model = SequenceModel.Instance;
		SequenceRenderSettings.SetupSequenceSetting();
		PostPhysicsAfterTickId = PlotController.Instance.AddAfterTick(OnPostPhysicsTick);
		return result;
	}

	protected override bool OnClear()
	{
		BlendOutKuroFI.Release();
		PlotController.Instance.RemoveAfterTick(PostPhysicsAfterTickId);
		LastPostPhysicsFrame = -1L;
		ClearDelayPlayTimer();
		if (Model != null)
		{
			Model.State = ESequenceState.Ending;
			FinishCheckRenderDataWait(null);
			Model.State = ESequenceState.Null;
		}
		Model = null;
		return base.OnClear();
	}

	protected override bool OnLeaveLevel()
	{
		BlendOutKuroFI.Release();
		return ((ControllerBase)this).OnLeaveLevel();
	}

	private void OnPostPhysicsTick(float delta)
	{
		LastPostPhysicsFrame = UKismetSystemLibrary.GetFrameCount();
	}

	private bool IsPastPostPhysicsThisFrame()
	{
		if (LastPostPhysicsFrame >= 0)
		{
			return UKismetSystemLibrary.GetFrameCount() == LastPostPhysicsFrame;
		}
		return false;
	}

	protected override void OnTick(float delta)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		BlendOutKuroFI.Update();
		if (Model.PlayOptions != null)
		{
			CameraAssistant.UpdateFollowSequencePlayerCameraAnchor();
		}
		if (Model.DisableMotionBlurFrame > 0f)
		{
			Model.DisableMotionBlurFrame--;
			if (Model.DisableMotionBlurFrame == 0f)
			{
				RenderAssistant.SetMotionBlurState(isEnable: true);
			}
		}
		if (Model.BeginSwitchFrame > 0f)
		{
			Model.BeginSwitchFrame--;
			if (Model.BeginSwitchFrame == 0f)
			{
				ActorAssistant actorAssistant = ActorAssistant;
				if (actorAssistant != null && actorAssistant.ShouldDelayEndSwitchPose())
				{
					Model.BeginSwitchFrame = 1f;
					goto IL_0137;
				}
			}
			if (Model.BeginSwitchFrame == 0f)
			{
				if (ActorAssistant != null)
				{
					ActorAssistant.EndSwitchPose();
					PlotBlendController instance = PlotBlendController.Instance;
					PlaySequenceData? config = Model.Config;
					UniTaskExtensions.Forget<bool>(instance.TryExecuteBlend((config != null) ? config.Path : null));
				}
				else
				{
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)39, "SwitchPose 失败!", default(ReadOnlySpan<(string, object)>));
				}
			}
		}
		goto IL_0137;
		IL_0137:
		FlushDialogueState();
		RenderAssistant.TickPreStream();
		if (CheckRenderDataPromise != null)
		{
			CheckSeqStreamingData();
		}
	}

	protected override void RegisterAssistant()
	{
		AddAssistant(0, new SequenceAssistant());
		AddAssistant(1, new ActorAssistant());
		AddAssistant(2, new FunctionAssistant());
		AddAssistant(3, new CameraAssistant());
		AddAssistant(4, new RenderAssistant());
		AddAssistant(5, new FlowAssistant());
		AddAssistant(6, new UiAssistant());
	}

	public void Play(PlaySequenceData config, List<string> preLoadMouthKeys, Action<bool>? callback = null, bool seamless = false)
	{
		if (Model != null && Model.IsPlaying)
		{
			FlowController.Instance.LogError("重复播放剧情Sequence，当前一次只能播放一段", default(ReadOnlySpan<(string, object)>));
			callback?.Invoke(obj: false);
			return;
		}
		if (config == null)
		{
			FlowController.Instance.LogError("播放剧情Sequence配置为空", default(ReadOnlySpan<(string, object)>));
			callback?.Invoke(obj: false);
			return;
		}
		if (preLoadMouthKeys != null && preLoadMouthKeys.Count > 0)
		{
			ActorAssistant.PreLoadMouthAssetName = preLoadMouthKeys;
		}
		else
		{
			ActorAssistant.PreLoadMouthAssetName.Clear();
		}
		Model.Config = config;
		PlotConfig plotConfig = PlotModel.Instance.PlotConfig;
		Model.PlayOptions = new SequencePlayOptions(plotConfig.CameraMode, plotConfig.EntityControlOptions, isSubtitleUiUse: true, FlowController.Instance.GetCurrentContext()?.IsWaitRenderData ?? false, 1f);
		Model.IsSeamless = seamless;
		Model.FinishCallback = callback;
		if (config.SeqBlendAnim != null)
		{
			PlotBlendController.Instance.SetupInfo(config.SeqBlendAnim, config.Path);
		}
		Load((bool result) =>
		{
			if (!Model.IsEnding)
			{
				if (!result)
				{
					FlowController.Instance.LogError("资源加载失败，不播放Sequence", default(ReadOnlySpan<(string, object)>));
					FlowController.Instance.MarkClientError("SequenceLoadFailed");
					EndPlay();
					DoCallback(result: false);
				}
				else
				{
					Setup((bool flag) =>
					{
						if (!Model.IsEnding)
						{
							if (!flag)
							{
								FlowController.Instance.MarkClientError("SequenceSetupFailed");
								EndPlay();
								DoCallback(result: false);
							}
							else
							{
								StartPlay((bool flag2) =>
								{
									if (!Model.IsEnding)
									{
										if (!flag2)
										{
											EndPlay();
											DoCallback(result: false);
										}
										else
										{
											StopPlay((bool flag3) =>
											{
												if (!Model.IsEnding)
												{
													if (!flag3)
													{
														EndPlay();
													}
													Model.Reset();
													DoCallback(flag3);
												}
											});
										}
									}
								});
							}
						}
					});
				}
			}
		});
	}

	public void LoadData(PlaySequenceData config, Action callback)
	{
		Model.State = ESequenceState.Loading;
		Model.Config = config;
		SequenceAssistant.LoadNecessaryData(callback);
	}

	public void ManualFinish()
	{
		if (Model.State == ESequenceState.Null || Model.State == ESequenceState.Stopping || Model.State == ESequenceState.Ending)
		{
			Model.FinishCallback = null;
			return;
		}
		SequenceModel.Instance.IsSeamless = false;
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "剧情Sequence强制停止", default(ReadOnlySpan<(string, object)>));
		EndPlay();
		Model.Reset();
	}

	private void Load(Action<bool> callback)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[剧情加载等待] Sequence加载-开始", default(ReadOnlySpan<(string, object)>));
		if (StringUtils.IsEmpty(Model.Config.Path))
		{
			return;
		}
		Model.State = ESequenceState.Loading;
		UniTask<bool> val = UiAssistant.LoadPromise();
		UniTask<bool> val2 = ActorAssistant.BeginLoadMouthAssetPromise();
		CustomPromise<bool?> promise = new CustomPromise<bool?>();
		CustomPromise<bool> preloadUiPromise = new CustomPromise<bool>();
		CustomPromise<bool> forceStreamPromise = new CustomPromise<bool>();
		ForceStreamPromise = forceStreamPromise;
		SequenceAssistant.Load((bool result) =>
		{
			if (!result)
			{
				FlowController.Instance.LogError("Sequence加载失败", default(ReadOnlySpan<(string, object)>));
				promise.SetResult((bool?)false);
				preloadUiPromise.SetResult(false);
				forceStreamPromise.SetResult(false);
			}
			else
			{
				UiAssistant.PreloadUi(preloadUiPromise);
				RequestForceStreamSceneActors(forceStreamPromise);
				ActorAssistant.Load((bool flag) =>
				{
					if (!flag)
					{
						promise.SetResult((bool?)false);
					}
					else
					{
						FunctionAssistant.Load((bool flag2) =>
						{
							if (!flag2)
							{
								promise.SetResult((bool?)false);
							}
							else if (Model.IsWaitRenderData)
							{
								CheckRenderDataPromise = promise;
								CheckSeqStreamingData();
								StartCheckRenderDataTimeout(promise);
							}
							else
							{
								CheckSeqStreamingData();
								promise.SetResult((bool?)true);
							}
						});
					}
				});
			}
		});
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<(bool, bool, bool?, bool, bool)>(UniTask.WhenAll<bool, bool, bool?, bool, bool>(val, val2, promise.Promise, preloadUiPromise.Promise, forceStreamPromise.Promise), (Action<(bool, bool, bool?, bool, bool)>)(((bool, bool, bool?, bool, bool) promiseResult) =>
		{
			bool? item = promiseResult.Item3;
			if (item.HasValue)
			{
				bool flag = promiseResult.Item1 && promiseResult.Item2 && item.Value && promiseResult.Item4 && promiseResult.Item5;
				if (ForceStreamPromise == forceStreamPromise)
				{
					ForceStreamPromise = null;
				}
				Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[剧情加载等待] Sequence加载-完成", new ReadOnlySpan<(string, object)>(("result", (object)flag)));
				callback(flag);
			}
		})));
	}

	private void RequestForceStreamSceneActors(CustomPromise<bool> forceStreamPromise)
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		BP_SequenceData_C sequenceData = Model.SequenceData;
		if (sequenceData == null || !sequenceData.IsForceStreamSceneActor)
		{
			forceStreamPromise.SetResult(true);
			return;
		}
		TArray<FSoftObjectPath> val = sequenceData.GeneratedData?.ActorRefs;
		if (val == null || val.Num() == 0)
		{
			forceStreamPromise.SetResult(true);
			return;
		}
		UKuroActorStreamingHandle handle = UKuroSequenceRuntimeFunctionLibrary.RequestActorExternalStreaming((UObject)(object)GlobalData.World, ref val);
		if (handle == null)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "[剧情加载等待] 强制流送Actor跳过：非PartitionedWorld或子系统不可用", default(ReadOnlySpan<(string, object)>));
			forceStreamPromise.SetResult(true);
			return;
		}
		Model.ForceStreamHandle = handle;
		int num = val.Num();
		Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "[剧情加载等待] 强制流送Actor-开始", new ReadOnlySpan<(string, object)>(("count", (object)num)));
		TimerHandle timeoutHandle = null;
		Action onCompleted = null;
		onCompleted = () =>
		{
			handle.OnCompleted.Remove(onCompleted);
			if (timeoutHandle != null && TimerSystem.Instance.Has(timeoutHandle))
			{
				TimerSystem.Instance.Remove(timeoutHandle);
			}
			if (forceStreamPromise.IsPending)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("loaded", handle.GetLoadedCount());
				buffer[1] = ("requested", handle.GetRequestedCount());
				instance.Info((ELogModule)115, (ELogAuthor)7, "[剧情加载等待] 强制流送Actor-完成", (ReadOnlySpan<(string, object)>)buffer);
				forceStreamPromise.SetResult(true);
			}
		};
		handle.OnCompleted.Add(onCompleted);
		if (ForceStreamTimeoutMs <= 0)
		{
			return;
		}
		timeoutHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			timeoutHandle = null;
			if (forceStreamPromise.IsPending)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("timeoutMs", ForceStreamTimeoutMs);
				buffer[1] = ("loaded", handle.GetLoadedCount());
				buffer[2] = ("requested", handle.GetRequestedCount());
				instance.Warn((ELogModule)115, (ELogAuthor)7, "[剧情加载等待] 强制流送Actor-超时", (ReadOnlySpan<(string, object)>)buffer);
				forceStreamPromise.SetResult(true);
			}
		}), (float)ForceStreamTimeoutMs, (Stat)null, (string)null, true, 1f);
	}

	private void Setup(Action<bool> callback)
	{
		Model.State = ESequenceState.PrePlay;
		FlowAssistant.PreAllPlay();
		SequenceAssistant.PreAllPlay();
		UiAssistant.PreAllPlay();
		BP_SequenceData_C? sequenceData = Model.SequenceData;
		if (sequenceData != null && sequenceData.EnableStartTransformBlend)
		{
			ActorAssistant.StartTransformBlend(() =>
			{
				DoPlay();
			});
		}
		else
		{
			DoPlay();
		}
		void DoPlay()
		{
			ActorAssistant.PreAllPlay((bool result) =>
			{
				//IL_0081: Unknown result type (might be due to invalid IL or missing references)
				//IL_008d: Expected Obj, but got Unknown
				bool shouldDelayToNextFrame = Model.ShouldDelayToNextFrame;
				bool flag = IsPastPostPhysicsThisFrame();
				if (shouldDelayToNextFrame | flag)
				{
					if (!shouldDelayToNextFrame)
					{
						Log.Instance.Info((ELogModule)115, (ELogAuthor)75, "[SequencePlay] 回调晚于本帧相机更新，延迟到下一帧播放", new ReadOnlySpan<(string, object)>(("Frame", (object)LastPostPhysicsFrame)));
					}
					DelayPlayTimerHandle = TimerSystem.Instance.Next((TTimerAction)((float _) =>
					{
						DelayPlayTimerHandle = null;
						Model.TwiceAnimFlag = true;
						Handle();
						Model.TwiceAnimFlag = false;
					}), (Stat)null, (string)null);
				}
				else
				{
					Model.TwiceAnimFlag = true;
					Handle();
					Model.TwiceAnimFlag = false;
				}
				void Handle()
				{
					Log.Instance.Info((ELogModule)115, (ELogAuthor)39, "[SequencePlay] 开始演出", default(ReadOnlySpan<(string, object)>));
					if (!result)
					{
						callback(obj: false);
					}
					else
					{
						RenderAssistant.PreAllPlay();
						CameraAssistant.PreAllPlay();
						FunctionAssistant.PreAllPlay();
						callback(result);
					}
				}
			});
		}
	}

	private void StartPlay(Action<bool> callback)
	{
		EventSystem.Instance.Emit(EEventName.PlotSequencePlay, Model.SequenceData.相机过渡时间);
		ActorAssistant.CheckHideBattleCharacter();
		SeqNpcPerformStateManager.Instance.OnBattleCharacterHidden("演出隐藏实机角色后");
		Model.State = ESequenceState.Playing;
		ForEachPlaySequence(callback);
		EventSystem.Instance.Emit(EEventName.PlotSequenceStarted);
		PlotModel.Instance.SeamlessLockState = false;
	}

	private void ForEachPlaySequence(Action<bool> callback)
	{
		FlowAssistant.PreEachPlay();
		SequenceAssistant.PreEachPlay();
		ActorAssistant.PreEachPlay();
		RenderAssistant.PreEachPlay();
		CameraAssistant.PreEachPlay();
		SequenceAssistant.Play(() =>
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			ActorAssistant.CaptureSequenceMotion();
			RenderAssistant.EachStop();
			SequenceAssistant.EachStop();
			UiAssistant.EachStop();
			FlowAssistant.EachStop();
			CameraAssistant.EachStop();
			if (Model.IsFinish())
			{
				EventSystem.Instance.Emit(EEventName.PlotSequenceEnd);
				callback(obj: true);
			}
			else
			{
				UniTaskExtensions.Forget(WaitSubLevelThenContinue(callback));
			}
		});
	}

	[AsyncStateMachine(typeof(_003CWaitSubLevelThenContinue_003Ed__44))]
	private UniTask WaitSubLevelThenContinue(Action<bool> callback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitSubLevelThenContinue_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitSubLevelThenContinue_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckSwitchSubLevelWithTimeout_003Ed__45))]
	private UniTask CheckSwitchSubLevelWithTimeout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckSwitchSubLevelWithTimeout_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckSwitchSubLevelWithTimeout_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopPlay(Action<bool> callback)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		Model.State = ESequenceState.Stopping;
		FunctionAssistant.AllStop();
		BlendOutKuroFI.TryBegin(Model);
		RenderAssistant.AllStop();
		FlowAssistant.AllStop();
		UiAssistant.AllStop();
		UniTask<bool> val = ActorAssistant.AllStopPromise();
		UniTask<bool> val2 = CameraAssistant.AllStopPromise();
		CameraAssistant.AllStop();
		BlendOutKuroFI.Update();
		UniTaskExtensions.ContinueWith<(bool, bool)>(UniTask.WhenAll<bool, bool>(val, val2), (Action<(bool, bool)>)(((bool, bool) result) =>
		{
			if (!result.Item1)
			{
				callback(obj: false);
			}
			else
			{
				SequenceAssistant.AllStop();
				EndPlay();
				callback(obj: true);
			}
		}));
	}

	private void EndPlay()
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		if (Model.IsEnding)
		{
			return;
		}
		Model.State = ESequenceState.Ending;
		FinishCheckRenderDataWait(null);
		ClearDelayPlayTimer();
		if (ForceStreamPromise != null)
		{
			ForceStreamPromise.SetResult(false);
			ForceStreamPromise = null;
		}
		if (Model.ForceStreamHandle != null)
		{
			Model.ForceStreamHandle.Cancel();
			Model.ForceStreamHandle = null;
		}
		RenderAssistant.End();
		SequenceAssistant.End();
		ActorAssistant.End();
		UiAssistant.End();
		FunctionAssistant.End();
		FlowAssistant.End();
		CameraAssistant.End();
		TArray<AActor> val = new TArray<AActor>();
		UGameplayStatics.GetAllActorsOfClass((UObject)(object)GlobalData.World, TSubclassOf<AActor>.op_Implicit(AKuroPostProcessVolume.StaticClass()), ref val);
		int num = val.Num();
		FName val2 = new FName("SequencePostProcess");
		for (int i = 0; i < num; i++)
		{
			AActor val3 = val.Get(i);
			AKuroPostProcessVolume val4 = (AKuroPostProcessVolume)(object)((val3 is AKuroPostProcessVolume) ? val3 : null);
			if (((AActor)val4).ActorHasTag(val2))
			{
				((APostProcessVolume)val4).Settings = new FPostProcessSettings();
			}
		}
		Model.State = ESequenceState.Null;
		EventSystem.Instance.Emit(EEventName.PlotSequenceEnded);
	}

	private void DoCallback(bool result)
	{
		if (Model.FinishCallback != null)
		{
			Action<bool>? finishCallback = Model.FinishCallback;
			Model.FinishCallback = null;
			finishCallback(result);
		}
	}

	public void SelectOption(int index, int talkItemId)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UiAssistant.HandleSelectedOption(index, talkItemId));
	}

	public void FinishSubtitle(int id)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UiAssistant.HandlePlotSubtitleEnd(id, isSkip: true));
	}

	public void JumpToNextSubtitleOrChildSeq()
	{
		SequenceAssistant.JumpToNextSubtitleOrChildSeq();
	}

	public void AccelerateToNextSubtitleOrChildSeq(Action finishCallback)
	{
		SequenceAssistant.AccelerateToNextSubtitleOrChildSeq(finishCallback);
	}

	public void ClearAccelerateCallback()
	{
		SequenceAssistant.ClearAccelerateCallback();
	}

	public void PauseSequence(string? reason = null)
	{
		SequenceAssistant.PauseSequence(reason);
	}

	public void ResumeSequence(string? reason = null, bool? goToNextFrame = null)
	{
		SequenceAssistant.ResumeSequence(reason, goToNextFrame);
	}

	public void SetNextSequenceIndex(int index)
	{
		FlowAssistant.SetNextSequenceIndex(index);
	}

	public void CheckSeqStreamingData()
	{
		if (RenderAssistant.CheckSeqStreamingData())
		{
			FinishCheckRenderDataWait(true);
		}
	}

	private void StartCheckRenderDataTimeout(CustomPromise<bool?> promise)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		if (promise != CheckRenderDataPromise || !promise.IsPending || WaitRenderDataTimeoutMs <= 0)
		{
			return;
		}
		SequenceModel? model = Model;
		object obj;
		if (model == null)
		{
			obj = null;
		}
		else
		{
			PlaySequenceData? config = model.Config;
			obj = ((config != null) ? config.Path : null);
		}
		string daPath = (string)obj;
		FlowContext currentContext = FlowController.Instance.GetCurrentContext();
		string flowId = currentContext?.FormatId;
		long? flowIncId = currentContext?.FlowIncId;
		EPlotLevel? plotLevel = PlotModel.Instance.PlotConfig.PlotLevel;
		CheckRenderDataTimeoutHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (CheckRenderDataPromise == promise && promise.IsPending)
			{
				CheckRenderDataTimeoutHandle = null;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("daPath", daPath);
				buffer[1] = ("flowId", flowId);
				buffer[2] = ("flowIncId", flowIncId);
				buffer[3] = ("plotLevel", plotLevel);
				buffer[4] = ("timeoutMs", WaitRenderDataTimeoutMs);
				instance.Warn((ELogModule)115, (ELogAuthor)27, "[剧情加载等待] 手动流送等待超时，放行Sequence加载", (ReadOnlySpan<(string, object)>)buffer);
				FinishCheckRenderDataWait(true);
			}
		}), (float)WaitRenderDataTimeoutMs, (Stat)null, (string)null, true, 1f);
	}

	private void ClearCheckRenderDataTimeout()
	{
		if (CheckRenderDataTimeoutHandle != null && TimerSystem.Instance.Has(CheckRenderDataTimeoutHandle))
		{
			TimerSystem.Instance.Remove(CheckRenderDataTimeoutHandle);
		}
		CheckRenderDataTimeoutHandle = null;
	}

	private void ClearDelayPlayTimer()
	{
		if (DelayPlayTimerHandle != null && TimerSystem.Instance.Has(DelayPlayTimerHandle))
		{
			TimerSystem.Instance.Remove(DelayPlayTimerHandle);
		}
		DelayPlayTimerHandle = null;
	}

	private void FinishCheckRenderDataWait(bool? result)
	{
		CustomPromise<bool?>? checkRenderDataPromise = CheckRenderDataPromise;
		CheckRenderDataPromise = null;
		ClearCheckRenderDataTimeout();
		checkRenderDataPromise?.SetResult(result);
	}

	public void FlushDialogueState()
	{
		UiAssistant.TriggerAllSubtitle();
	}

	public void TryApplyMouthAnim(string textKey, List<int> characterIdList)
	{
		ActorAssistant.TryApplyMouthAnim(textKey, characterIdList);
	}

	public void StopMouthAnim()
	{
		if (ActorAssistant == null)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "StopMouthAnim失败,this.ActorAssistant为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ActorAssistant.StopMouthAnim();
		}
	}

	public void RunSequenceFrameEvents(string key)
	{
		FunctionAssistant.RunSequenceFrameEvents(key);
	}

	public void TriggerCutChange()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Model.DisableMotionBlurFrame = 2f;
		RenderAssistant.SetMotionBlurState(isEnable: false);
		if (Model.Type == EPlotSequenceType.过场 && SequenceAssistant.ReadNeedHidePlayer())
		{
			ActorAssistant.PlayerHide();
		}
		CameraAssistant.CalcPreloadLocation();
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.InvalidSeveralFrameOcculusion 5", (APlayerController)null);
		if (GlobalData.IsSm5 && UKuroSequencePerformanceManager.GetPerformanceMode() == TEnumAsByte<EKuroPerformanceMode>.op_Implicit((EKuroPerformanceMode)1) && UKuroSequencePerformanceManager.GetShadowUpdateCVar())
		{
			RenderAssistant.CmdShadowUpdate();
		}
	}

	public void ShowLogo(float time)
	{
		FunctionAssistant.ShowLogo(time);
	}

	public void OpenUiView(string assetPath, string spineName, bool needLoop = true, bool useFullscreenAdaptAnchor = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(FunctionAssistant.OpenBackgroundImage(assetPath, spineName, needLoop, useFullscreenAdaptAnchor));
	}

	public void OpenUiViewForArray(string assetPath, TArray<SpineThingsInfo> spineArray, bool useFullscreenAdaptAnchor = false)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(FunctionAssistant.OpenBackgroundImageInArray(assetPath, spineArray, useFullscreenAdaptAnchor));
	}

	public void PlayUiLevelSequence(string seqName)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(FunctionAssistant.PlayUiLevelSequence(seqName));
	}

	public void CloseUiView()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(FunctionAssistant.CloseBackgroundImage());
	}

	public void PlaySpineAnim(string spineName, bool needLoop = true)
	{
		FunctionAssistant.PlaySpineAnim(spineName, needLoop);
	}

	public void PlaySpineAnimInArray(TArray<SpineThingsInfo> spineArray)
	{
		FunctionAssistant.PlaySpineAnimInArray(spineArray);
	}

	public void CloseSpineAnim(string spineName)
	{
		FunctionAssistant.CloseSpineAnimation(spineName);
	}

	public void CloseSpineAnimInArray(TArray<string> spineArray)
	{
		FunctionAssistant.CloseSpineAnimationInArray(spineArray);
	}

	public void DisableMotionBlurAwhile()
	{
		Model.DisableMotionBlurFrame = 2f;
		RenderAssistant.SetMotionBlurState(isEnable: false);
	}

	public void AdditionSeqPlay(ULevelSequence levelSequence, FName componentName, FName boneName, int frame)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		FunctionAssistant.AdditionSeqPlay(levelSequence, componentName, boneName, frame);
	}

	public void AdditionSeqEnd()
	{
		FunctionAssistant.AdditionSeqEnd();
	}

	public void EnableCameraShake(bool bEnable, TSoftClassPtr<UMatineeCameraShake> cameraShakePtr)
	{
		if (bEnable)
		{
			CameraAssistant.StartCameraShake(cameraShakePtr);
		}
		else
		{
			CameraAssistant.StopCameraShake(cameraShakePtr);
		}
	}

	public void PlayCameraShake(TSubclassOf<UMatineeCameraShake> shakeClass, float scale = 1f)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		CameraAssistant.PlayCameraShake(shakeClass, scale);
	}

	public string GetCurrentSequenceDebugInfo()
	{
		ULevelSequence currentSequence = Model.GetCurrentSequence();
		if (currentSequence == null)
		{
			return "";
		}
		ALevelSequenceActor? curLevelSeqActor = Model.CurLevelSeqActor;
		int? num;
		if (curLevelSeqActor == null)
		{
			num = null;
		}
		else
		{
			ULevelSequencePlayer sequencePlayer = curLevelSeqActor.SequencePlayer;
			num = ((sequencePlayer != null) ? new int?(((UMovieSceneSequencePlayer)sequencePlayer).GetCurrentTime().Time.FrameNumber.Value) : ((int?)null));
		}
		int? num2 = num;
		int valueOrDefault = num2.GetValueOrDefault();
		return $"{((UnrealUObject)currentSequence).GetName()}  Frame: {valueOrDefault}";
	}

	public static SequenceController GetOrCreateInstance()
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
		_Instance = new SequenceController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SequenceController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
