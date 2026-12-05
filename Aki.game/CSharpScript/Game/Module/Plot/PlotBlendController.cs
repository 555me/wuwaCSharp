using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot;

public class PlotBlendController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTryExecuteBlend_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlotBlendController _003C_003E4__this;

		public string sourceId;

		private WorldEntity _003Centity_003E5__2;

		private CharacterAnimationComponent _003CanimComp_003E5__3;

		private UAnimInstance _003CanimInstance_003E5__4;

		private IBlendAnimTypeBase _003CblendType_003E5__5;

		private string _003CanimPath_003E5__6;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Invalid comparison between Unknown and I4
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Invalid comparison between Unknown and I4
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotBlendController plotBlendController = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_013f;
				}
				if (plotBlendController.TriggerSourceId != sourceId || string.IsNullOrEmpty(plotBlendController.TriggerSourceId))
				{
					plotBlendController.EndBlendOutSwitchPose();
					result = false;
				}
				else if (PlotModel.Instance.IsBlendProcessing)
				{
					Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[PlotBlend] Blend 已在进行中，跳过新请求", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else if (plotBlendController.CurrentBlendInfo == null)
				{
					result = false;
				}
				else
				{
					plotBlendController.SetupInfoExecuted = true;
					_003Centity_003E5__2 = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
					if (_003Centity_003E5__2 == null)
					{
						Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[PlotBlend] TryExecuteBlend: 当前角色不存在", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
					else
					{
						_003CanimComp_003E5__3 = ((Entity)_003Centity_003E5__2).GetComponent<CharacterAnimationComponent>();
						_003CanimInstance_003E5__4 = _003CanimComp_003E5__3?.MainAnimInstance;
						if (_003CanimInstance_003E5__4 != null)
						{
							PlotModel.Instance.IsBlendProcessing = true;
							_003CblendType_003E5__5 = plotBlendController.CurrentBlendInfo.BlendType;
							goto IL_013f;
						}
						Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[PlotBlend] TryExecuteBlend: animInstance不存在", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
				}
				goto end_IL_000e;
				IL_013f:
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0229;
					}
					Log.Instance.Info((ELogModule)112, (ELogAuthor)7, "[PlotBlend] 开始执行Blend操作", new ReadOnlySpan<(string, object)>(("type", (object)_003CblendType_003E5__5.Type)));
					if ((int)_003CblendType_003E5__5.Type != 1)
					{
						goto IL_027d;
					}
					_003CanimPath_003E5__6 = ((ISetAnimSequenceBlendAnimType)_003CblendType_003E5__5).AnimSequence;
					if (!string.IsNullOrEmpty(_003CanimPath_003E5__6))
					{
						plotBlendController.PreloadPromises.TryGetValue(_003CanimPath_003E5__6, out CustomPromise<bool> value);
						if (value != null)
						{
							val = value.Promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryExecuteBlend_003Ed__24>(ref val, ref this);
								return;
							}
							goto IL_0229;
						}
						goto IL_0231;
					}
					result = false;
					goto end_IL_013f;
					IL_0229:
					val.GetResult();
					goto IL_0231;
					IL_02f0:
					Log.Instance.Info((ELogModule)112, (ELogAuthor)7, "[PlotBlend] Blend操作执行完成", default(ReadOnlySpan<(string, object)>));
					plotBlendController.ClearBlendData();
					result = true;
					goto end_IL_013f;
					IL_0231:
					if (plotBlendController.PreloadedAnimationAssets.ContainsKey(_003CanimPath_003E5__6))
					{
						_003CanimPath_003E5__6 = null;
						goto IL_027d;
					}
					Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[PlotBlend] 动画资源预加载失败", new ReadOnlySpan<(string, object)>(("path", (object)_003CanimPath_003E5__6)));
					result = false;
					goto end_IL_013f;
					IL_027d:
					EBlendAnimType type = _003CblendType_003E5__5.Type;
					if ((int)type == 0)
					{
						plotBlendController.ExecuteStateMachineBlend(_003Centity_003E5__2, _003CanimComp_003E5__3, ((ISetStateMachineBlendAnimType)_003CblendType_003E5__5).State);
						goto IL_02f0;
					}
					if ((int)type == 1)
					{
						plotBlendController.ExecuteAnimSequenceBlend(_003CanimInstance_003E5__4, _003CblendType_003E5__5);
						goto IL_02f0;
					}
					Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[PlotBlend] TryExecuteBlend: 未知的BlendType", default(ReadOnlySpan<(string, object)>));
					result = false;
					end_IL_013f:;
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)112, (ELogAuthor)7, "[PlotBlend] TryExecuteBlend 执行失败", new ReadOnlySpan<(string, object)>(("error", (object)ex.ToString())));
					plotBlendController.ClearBlendData();
					result = false;
				}
				finally
				{
					if (num < 0 && (int)_003CblendType_003E5__5.Type == 0)
					{
						PlotModel.Instance.IsBlendProcessing = false;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Centity_003E5__2 = null;
				_003CanimComp_003E5__3 = null;
				_003CanimInstance_003E5__4 = null;
				_003CblendType_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Centity_003E5__2 = null;
			_003CanimComp_003E5__3 = null;
			_003CanimInstance_003E5__4 = null;
			_003CblendType_003E5__5 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CWaitForAnimationPreload_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlotBlendController _003C_003E4__this;

		public string animPath;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotBlendController plotBlendController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0094;
				}
				plotBlendController.PreloadPromises.TryGetValue(animPath, out CustomPromise<bool> value);
				if (value != null)
				{
					val = value.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitForAnimationPreload_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_0094;
				}
				result = plotBlendController.PreloadedAnimationAssets.ContainsKey(animPath);
				goto end_IL_000e;
				IL_0094:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private const float BLEND_IN = 0.1f;

	private const float BLEND_OUT = 0.1f;

	private readonly string[] blendMonitorActions = new string[19]
	{
		"跳跃", "攀爬", "走跑切换", "闪避", "下降", "攻击", "技能1", "幻象1", "大招", "幻象2",
		"切换角色1", "切换角色2", "切换角色3", "切换角色4", "通用交互", "切换交互", "环境特性", "锁定目标", "瞄准"
	};

	private readonly string[] blendMonitorAxes = new string[2] { "MoveForward", "MoveRight" };

	private SetBlendAnim? CurrentBlendInfo;

	private bool SetupInfoExecuted;

	private string? TriggerSourceId;

	private readonly Dictionary<string, UAnimSequence> PreloadedAnimationAssets = new Dictionary<string, UAnimSequence>();

	private readonly Dictionary<string, CustomPromise<bool>> PreloadPromises = new Dictionary<string, CustomPromise<bool>>();

	private bool IsInProtectTime;

	private TimerHandle? ProtectTimeTimerHandle;

	private TimerHandle? AnimEndTimerHandle;

	private static PlotBlendController? _Instance;

	public bool HasBlendInfo => CurrentBlendInfo != null;

	public bool HasUnexecutedBlendInfo
	{
		get
		{
			if (HasBlendInfo)
			{
				return !SetupInfoExecuted;
			}
			return false;
		}
	}

	public static PlotBlendController Instance => _Instance;

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (actionType == InputDistributeDefine.EActionType.Press && !IsInProtectTime)
		{
			EndBlendOutSwitchPose();
		}
	}

	private void OnInputMoveAxis(string axisName, float axisValue, InputIdentification inputIdentification)
	{
		if (!(Math.Abs(axisValue) < 0.1f) && !IsInProtectTime)
		{
			EndBlendOutSwitchPose();
		}
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		PlotModel.Instance.IsBlendProcessing = false;
		ClearProtectTime();
		ClearAnimEndTimer();
		CurrentBlendInfo = null;
		TriggerSourceId = null;
		SetupInfoExecuted = false;
		PreloadedAnimationAssets.Clear();
		foreach (KeyValuePair<string, CustomPromise<bool>> preloadPromise in PreloadPromises)
		{
			preloadPromise.Value.SetResult(false);
			Log.Instance.Info((ELogModule)112, (ELogAuthor)7, "[PlotBlend] 取消预加载Promise", new ReadOnlySpan<(string, object)>(("path", (object)preloadPromise.Key)));
		}
		PreloadPromises.Clear();
		return true;
	}

	protected override void OnTick(float delta)
	{
		_ = PlotModel.Instance.IsBlendProcessing;
	}

	protected override void OnAfterTick(float delta)
	{
	}

	protected override bool OnLeaveLevel()
	{
		Log.Instance.Info((ELogModule)112, (ELogAuthor)7, "[PlotBlend] PlotBlendController 离开关卡", default(ReadOnlySpan<(string, object)>));
		PlotModel.Instance.IsBlendProcessing = false;
		ClearProtectTime();
		ClearAnimEndTimer();
		CurrentBlendInfo = null;
		TriggerSourceId = null;
		SetupInfoExecuted = false;
		PreloadedAnimationAssets.Clear();
		PreloadPromises.Clear();
		return true;
	}

	protected override bool OnChangeMode()
	{
		Log.Instance.Info((ELogModule)112, (ELogAuthor)7, "[PlotBlend] PlotBlendController 改变模式", default(ReadOnlySpan<(string, object)>));
		return true;
	}

	public void SetupInfo(SetBlendAnim blendInfo, string sourceId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		CurrentBlendInfo = blendInfo;
		TriggerSourceId = sourceId;
		SetupInfoExecuted = false;
		IBlendAnimTypeBase blendType = blendInfo.BlendType;
		EBlendAnimType type = blendType.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				PreloadAnimSequence(blendType);
			}
			else
			{
				Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[PlotBlend] SetupInfo: 未知的BlendType", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	private void PreloadAnimSequence(IBlendAnimTypeBase blendType)
	{
		ISetAnimSequenceBlendAnimType val = (ISetAnimSequenceBlendAnimType)(object)((blendType is ISetAnimSequenceBlendAnimType) ? blendType : null);
		string text = ((val == null) ? null : val.AnimSequence);
		string animPath = text;
		if (animPath == null || PreloadedAnimationAssets.ContainsKey(animPath) || PreloadPromises.ContainsKey(animPath))
		{
			return;
		}
		CustomPromise<bool> preloadPromise = new CustomPromise<bool>();
		PreloadPromises.Add(animPath, preloadPromise);
		ResourceSystem.Instance.LoadAsync<UAnimSequence>(animPath, (Action<UAnimSequence, string>)((UAnimSequence? animAsset, string _) =>
		{
			if (animAsset != null && animAsset != null)
			{
				PreloadedAnimationAssets.Add(animPath, animAsset);
				preloadPromise.SetResult(true);
			}
			else
			{
				preloadPromise.SetResult(false);
				Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[PlotBlend] 动画资源预加载失败", new ReadOnlySpan<(string, object)>(("path", (object)animPath)));
			}
		}), 100, "js_undefined");
	}

	private void ExecuteStateMachineBlend(WorldEntity entity, CharacterAnimationComponent animComp, EBlendAnimState targetState)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (animComp == null)
		{
			Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[PlotBlend] ExecuteStateMachineBlend: animComp不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CharacterMoveComponent component = ((Entity)entity).GetComponent<CharacterMoveComponent>();
		switch ((int)targetState)
		{
		case 0:
			animComp.EnterBattleIdle();
			break;
		case 1:
			if (component?.ActorComp != null)
			{
				component.ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[PlotBlendController.ExecuteStateMachineBlend.Fall]"
				});
			}
			break;
		case 2:
			if (component?.ActorComp != null)
			{
				component.ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)6,
					CustomMode = 4,
					Context = "[PlotBlendController.ExecuteStateMachineBlend.Slide]"
				});
				((Entity)entity).GetComponent<CharacterUnifiedStateComponent>()?.SetMoveState(ECharMoveState.Slide);
			}
			break;
		case 3:
			if (component?.MoveController != null && component.ActorComp != null)
			{
				Vector actorLocationProxy2 = component.ActorComp.ActorLocationProxy;
				Vector actorForwardProxy2 = component.ActorComp.ActorForwardProxy;
				Vector position2 = Vector.Create(actorLocationProxy2.X + actorForwardProxy2.X * 100.0, actorLocationProxy2.Y + actorForwardProxy2.Y * 100.0, actorLocationProxy2.Z + actorForwardProxy2.Z * 100.0);
				MoveToPointConfigImpl moveConfig2 = new MoveToPointConfigImpl
				{
					Position = position2,
					MoveState = ECharMoveState.Run,
					CallbackList = new List<Action<ELevelEventState>>
					{
						(ELevelEventState _) =>
						{
						}
					}
				};
				component.MoveController.NavigateMoveToLocation(moveConfig2);
			}
			break;
		case 4:
			if (component?.MoveController != null && component.ActorComp != null)
			{
				Vector actorLocationProxy = component.ActorComp.ActorLocationProxy;
				Vector actorForwardProxy = component.ActorComp.ActorForwardProxy;
				Vector position = Vector.Create(actorLocationProxy.X + actorForwardProxy.X * 100.0, actorLocationProxy.Y + actorForwardProxy.Y * 100.0, actorLocationProxy.Z + actorForwardProxy.Z * 100.0);
				((Entity)entity).GetComponent<CharacterUnifiedStateComponent>()?.MarkWalkOrRun(isWalk: true, showUi: false);
				MoveToPointConfigImpl moveConfig = new MoveToPointConfigImpl
				{
					Position = position,
					MoveState = ECharMoveState.Walk,
					CallbackList = new List<Action<ELevelEventState>>
					{
						(ELevelEventState _) =>
						{
						}
					}
				};
				component.MoveController.NavigateMoveToLocation(moveConfig);
			}
			break;
		default:
			Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[PlotBlend] ExecuteStateMachineBlend: 未知的状态", new ReadOnlySpan<(string, object)>(("state", (object)targetState)));
			break;
		}
	}

	private void ExecuteAnimSequenceBlend(UAnimInstance animInstance, IBlendAnimTypeBase blendType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected Obj, but got Unknown
		string animSequence = ((ISetAnimSequenceBlendAnimType)blendType).AnimSequence;
		if (string.IsNullOrEmpty(animSequence))
		{
			return;
		}
		PreloadedAnimationAssets.TryGetValue(animSequence, out UAnimSequence value);
		if (value == null)
		{
			Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[PlotBlend] ExecuteAnimSequenceBlend: 动画资源未预加载", new ReadOnlySpan<(string, object)>(("path", (object)animSequence)));
			return;
		}
		if (animInstance == null)
		{
			Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[PlotBlend] ExecuteAnimSequenceBlend: AnimInstance不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (animInstance != null)
		{
			animInstance.PlaySlotAnimation((UAnimSequenceBase)(object)value, SequenceDefine.DEFAULT_SEQ_SLOT, 0.1f, 0.25f, 1f, 1);
		}
		float num = ((UAnimSequenceBase)value).SequenceLength + 0.1f;
		if (AnimEndTimerHandle != null)
		{
			TimerSystem.Instance.Remove(AnimEndTimerHandle);
		}
		AnimEndTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			EndBlendOutSwitchPose();
		}), (float)(int)(num * 1000f), (Stat)null, (string)null, true, 1f);
		float? protectTime = ((ISetAnimSequenceBlendAnimType)blendType).ProtectTime;
		if (protectTime > 0f)
		{
			IsInProtectTime = true;
			ProtectTimeTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				IsInProtectTime = false;
				ProtectTimeTimerHandle = null;
			}), (float)(int)(protectTime * 1000f).Value, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			IsInProtectTime = false;
		}
		BindInputActions();
		BindInputAxes();
	}

	[AsyncStateMachine(typeof(_003CTryExecuteBlend_003Ed__24))]
	public UniTask<bool> TryExecuteBlend(string? sourceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryExecuteBlend_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.sourceId = sourceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryExecuteBlend_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void EndBlendOutSwitchPose()
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (!PlotModel.Instance.IsBlendProcessing)
		{
			Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[PlotBlend] 没有正在进行的BlendOut操作", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UnBindInputActions();
		UnBindInputAxes();
		Log.Instance.Info((ELogModule)112, (ELogAuthor)7, "[PlotBlend] 结束BlendOut姿势切换", default(ReadOnlySpan<(string, object)>));
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity == null)
		{
			Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[PlotBlend] EndBlendOutSwitchPose: 当前角色不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UAnimInstance val = ((Entity)worldEntity).GetComponent<CharacterAnimationComponent>()?.MainAnimInstance;
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[PlotBlend] EndBlendOutSwitchPose: animInstance不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		val.StopSlotAnimation(0.1f, SequenceDefine.DEFAULT_SEQ_SLOT);
		ClearProtectTime();
		ClearAnimEndTimer();
		PlotModel.Instance.IsBlendProcessing = false;
	}

	private void ClearProtectTime()
	{
		if (ProtectTimeTimerHandle != null)
		{
			TimerSystem.Instance.Remove(ProtectTimeTimerHandle);
			ProtectTimeTimerHandle = null;
		}
		IsInProtectTime = false;
	}

	private void ClearAnimEndTimer()
	{
		if (AnimEndTimerHandle != null)
		{
			TimerSystem.Instance.Remove(AnimEndTimerHandle);
			AnimEndTimerHandle = null;
		}
	}

	private void ClearBlendData()
	{
		CurrentBlendInfo = null;
		TriggerSourceId = null;
		SetupInfoExecuted = false;
		PreloadedAnimationAssets.Clear();
		foreach (KeyValuePair<string, CustomPromise<bool>> preloadPromise in PreloadPromises)
		{
			preloadPromise.Value.SetResult(false);
		}
		PreloadPromises.Clear();
	}

	public bool IsAnimationPreloaded(string animPath)
	{
		return PreloadedAnimationAssets.ContainsKey(animPath);
	}

	[AsyncStateMachine(typeof(_003CWaitForAnimationPreload_003Ed__34))]
	public UniTask<bool> WaitForAnimationPreload(string animPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForAnimationPreload_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.animPath = animPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForAnimationPreload_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public SetBlendAnim? GetCurrentBlendInfo()
	{
		return CurrentBlendInfo;
	}

	public void ClearBlendInfo()
	{
		CurrentBlendInfo = null;
		TriggerSourceId = null;
		SetupInfoExecuted = false;
		Log.Instance.Info((ELogModule)112, (ELogAuthor)7, "[PlotBlend] 手动清理Blend信息", default(ReadOnlySpan<(string, object)>));
	}

	public void BindInputActions(string[]? actionNames = null)
	{
		string[] array = actionNames ?? blendMonitorActions;
		if (array != null && array.Length != 0)
		{
			InputDistributeController.Instance.BindActions(array, OnInputAction);
		}
	}

	public void UnBindInputActions(string[]? actionNames = null)
	{
		string[] array = actionNames ?? blendMonitorActions;
		if (array != null && array.Length != 0)
		{
			InputDistributeController.Instance.UnBindActions(array, OnInputAction);
		}
	}

	public void BindInputAxes(string[]? axisNames = null)
	{
		string[] array = axisNames ?? blendMonitorAxes;
		if (array != null && array.Length != 0)
		{
			InputDistributeController.Instance.BindAxes(array, OnInputMoveAxis);
		}
	}

	public void UnBindInputAxes(string[]? axisNames = null)
	{
		string[] array = axisNames ?? blendMonitorAxes;
		if (array != null && array.Length != 0)
		{
			InputDistributeController.Instance.UnBindAxes(array, OnInputMoveAxis);
		}
	}

	public static PlotBlendController GetOrCreateInstance()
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
		_Instance = new PlotBlendController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PlotBlendController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
