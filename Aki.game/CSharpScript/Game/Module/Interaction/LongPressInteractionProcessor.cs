using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Gamepad;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Interaction;

public class LongPressInteractionProcessor : InteractionProcessor
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAsset_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public LongPressInteractionProcessor _003C_003E4__this;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LongPressInteractionProcessor CS_0024_003C_003E8__locals11 = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<bool[]> val;
				if (num != 0)
				{
					List<UniTask<bool>> list = new List<UniTask<bool>> { CS_0024_003C_003E8__locals11.PreloadLongPressingEffects() };
					ILongPressEffectConfig? pressEffect = CS_0024_003C_003E8__locals11.PressEffect;
					string text = ((pressEffect != null) ? pressEffect.CameraShakeBpPath : null);
					if (!string.IsNullOrEmpty(text))
					{
						list.Add(CS_0024_003C_003E8__locals11.LoadLongPressCameraShake(text));
					}
					ILongPressEffectConfig? pressEffect2 = CS_0024_003C_003E8__locals11.PressEffect;
					string text2 = ((pressEffect2 != null) ? pressEffect2.LongPressScreenEffect : null);
					if (!string.IsNullOrEmpty(text2))
					{
						list.Add(CS_0024_003C_003E8__locals11.PreloadLongPressingScreenEffect(text2));
					}
					ILongPressEffectConfig? pressEffect3 = CS_0024_003C_003E8__locals11.PressEffect;
					object obj;
					if (pressEffect3 == null)
					{
						obj = null;
					}
					else
					{
						IGamePadInteractVibration gamePadVibration = pressEffect3.GamePadVibration;
						obj = ((gamePadVibration != null) ? gamePadVibration.LongPressingEffect : null);
					}
					string text3 = (string)obj;
					if (!string.IsNullOrEmpty(text3))
					{
						list.Add(CS_0024_003C_003E8__locals11.LoadForceFeedbackEffect(text3, (UKuroForceFeedbackEffect effect) =>
						{
							CS_0024_003C_003E8__locals11.LongPressingFeedbackAsset = effect;
						}, "长按过程手柄震动效果加载失败"));
					}
					ILongPressEffectConfig? pressEffect4 = CS_0024_003C_003E8__locals11.PressEffect;
					object obj2;
					if (pressEffect4 == null)
					{
						obj2 = null;
					}
					else
					{
						IGamePadInteractVibration gamePadVibration2 = pressEffect4.GamePadVibration;
						obj2 = ((gamePadVibration2 != null) ? gamePadVibration2.LongPressFinishedEffect : null);
					}
					string text4 = (string)obj2;
					if (!string.IsNullOrEmpty(text4))
					{
						list.Add(CS_0024_003C_003E8__locals11.LoadForceFeedbackEffect(text4, (UKuroForceFeedbackEffect effect) =>
						{
							CS_0024_003C_003E8__locals11.LongPressFinishedFeedbackAsset = effect;
						}, "长按完成手柄震动效果加载失败"));
					}
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CLoadAsset_003Ed__52>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool[] result = val.GetResult();
				int num2 = 0;
				while (true)
				{
					if (num2 < result.Length)
					{
						if (!result[num2])
						{
							result2 = false;
							break;
						}
						num2++;
						continue;
					}
					result2 = true;
					break;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CLoadForceFeedbackEffect_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string errorMsg;

		public string effectPath;

		public Action<UKuroForceFeedbackEffect> onLoaded;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					string errorMsg = this.errorMsg;
					string effectPath = this.effectPath;
					Action<UKuroForceFeedbackEffect> onLoaded = this.onLoaded;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadAsync<UKuroForceFeedbackEffect>(effectPath, (Action<UKuroForceFeedbackEffect, string>)((UKuroForceFeedbackEffect? effect, string _) =>
					{
						if (effect == null || !((UnrealObject)effect).IsValid())
						{
							Log.Instance.Error((ELogModule)133, (ELogAuthor)80, errorMsg, new ReadOnlySpan<(string, object)>(("EffectPath", (object)effectPath)));
							promise.SetResult(false);
						}
						else
						{
							onLoaded(effect);
							promise.SetResult(true);
						}
					}), (EResourceLoadPriority)100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadForceFeedbackEffect_003Ed__54>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadLongPressCameraShake_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string bpPath;

		public LongPressInteractionProcessor _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					string bpPath = this.bpPath;
					LongPressInteractionProcessor longPressInteractionProcessor = _003C_003E4__this;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					string text = bpPath + "_C";
					ResourceSystem.Instance.LoadAsync<UClass>(text, (Action<UClass, string>)((UClass? cameraShake, string _) =>
					{
						if (cameraShake == null || !((UnrealObject)cameraShake).IsValid())
						{
							Log.Instance.Error((ELogModule)133, (ELogAuthor)80, "长按交互震屏效果加载失败", new ReadOnlySpan<(string, object)>(("BpPath", (object)bpPath)));
							promise.SetResult(false);
						}
						else
						{
							longPressInteractionProcessor.CameraShakeAsset = cameraShake;
							promise.SetResult(true);
						}
					}), (EResourceLoadPriority)100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadLongPressCameraShake_003Ed__53>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadLongPressingEffects_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public LongPressInteractionProcessor _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LongPressInteractionProcessor longPressInteractionProcessor = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013c;
				}
				ILongPressEffectConfig? pressEffect = longPressInteractionProcessor.PressEffect;
				List<string> list = ((pressEffect != null) ? pressEffect.PlayEffects : null);
				List<string> list2 = new List<string>();
				if (list != null)
				{
					List<string>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current = enumerator.Current;
							if (!StringUtils.IsEmpty(current))
							{
								list2.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				if (list2.Count != 0)
				{
					longPressInteractionProcessor.LongPressingEffectsReady = false;
					longPressInteractionProcessor.PreloadedEffectAssets.Clear();
					List<UniTask> list3 = new List<UniTask>();
					List<string>.Enumerator enumerator = list2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current2 = enumerator.Current;
							list3.Add(longPressInteractionProcessor.PreloadOneEffect(current2));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadLongPressingEffects_003Ed__59>(ref val, ref this);
						return;
					}
					goto IL_013c;
				}
				longPressInteractionProcessor.LongPressingEffectsReady = true;
				result = true;
				goto end_IL_000e;
				IL_013c:
				val.GetResult();
				longPressInteractionProcessor.LongPressingEffectsReady = true;
				result = true;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadLongPressingScreenEffect_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string path;

		public LongPressInteractionProcessor _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LongPressInteractionProcessor longPressInteractionProcessor = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					string path = this.path;
					LongPressInteractionProcessor longPressInteractionProcessor2 = _003C_003E4__this;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					longPressInteractionProcessor.PreloadedScreenEffectAsset = null;
					ResourceSystem.Instance.LoadAsync<EffectScreenPlayData_C>(path, (Action<EffectScreenPlayData_C, string>)((EffectScreenPlayData_C? asset, string _) =>
					{
						if (asset == null || !((UnrealObject)asset).IsValid())
						{
							Log.Instance.Warn((ELogModule)133, (ELogAuthor)101, "长按交互屏幕特效预加载失败", new ReadOnlySpan<(string, object)>(("EffectPath", (object)path)));
						}
						else
						{
							longPressInteractionProcessor2.PreloadedScreenEffectAsset = asset;
						}
						promise.SetResult(true);
					}), (EResourceLoadPriority)102, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreloadLongPressingScreenEffect_003Ed__61>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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

	private float AccumulatedTime;

	private float Progress;

	private readonly int OptionIndex;

	private readonly float Duration;

	private readonly ILongPressEffectConfig? PressEffect;

	private readonly Nullable StyleTypeInternal;

	private readonly string? TidContentInternal;

	private readonly float? StartProgressInternal;

	private readonly bool ResetFromCurrentProgress;

	private UClass? CameraShakeAsset;

	private int? CameraShakeInstanceId;

	private TimerHandle? LongPressTimerId;

	private TimerHandle? ReverseTimerId;

	private int? LongPressingSoundHandle;

	private UKuroForceFeedbackEffect? LongPressingFeedbackAsset;

	private UKuroForceFeedbackEffect? LongPressFinishedFeedbackAsset;

	private readonly List<int> LongPressingEffectIds = new List<int>();

	private int? LongPressingScreenEffectHandle;

	private bool LongPressingEffectsReady;

	private readonly List<UEffectModelBase> PreloadedEffectAssets = new List<UEffectModelBase>();

	private EffectScreenPlayData_C? PreloadedScreenEffectAsset;

	private readonly List<ActionInfo>? StartActions;

	private readonly List<ActionInfo>? InterruptedActions;

	private readonly List<ActionInfo>? SuccessActions;

	private readonly List<ILongPressProgressAction>? ProgressActions;

	private bool IsInterruptPending;

	private bool IsSuccessPending;

	private EInputAction? RestrictionTriggerAction;

	private ILongPressInteractRestriction? Restriction;

	public Nullable StyleType => StyleTypeInternal;

	public string? TidContent => TidContentInternal;

	public float? StartProgress => StartProgressInternal;

	public void ActivateRestriction(EInputAction? triggerAction, ILongPressInteractRestriction restriction)
	{
		EInputAction? restrictionTriggerAction = RestrictionTriggerAction;
		EInputAction? eInputAction = triggerAction;
		if (restrictionTriggerAction.HasValue != eInputAction.HasValue || (restrictionTriggerAction.HasValue && !(restrictionTriggerAction.GetValueOrDefault() == eInputAction.GetValueOrDefault())) || Restriction != restriction)
		{
			ExitRestriction();
			RestrictionTriggerAction = triggerAction;
			Restriction = restriction;
			restriction.Enter(triggerAction);
		}
	}

	public void ExitRestriction()
	{
		if (Restriction != null)
		{
			EInputAction? restrictionTriggerAction = RestrictionTriggerAction;
			ILongPressInteractRestriction? restriction = Restriction;
			RestrictionTriggerAction = null;
			Restriction = null;
			restriction.Exit(restrictionTriggerAction);
		}
	}

	public LongPressInteractionProcessor(Entity? entity, int index, ILongPressInteractConfig config, int optionIndex)
		: base(entity, index, EInteractionType.LongPress)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		OptionIndex = optionIndex;
		Duration = config.PressDuration * (float)TimeUtil.Instance.InverseMillisecond;
		PressEffect = config.PressEffect;
		ILongPressInteractStyleConfig style = config.Style;
		StyleTypeInternal = ((style != null) ? new Nullable(style.Type) : ((Nullable)null));
		ILongPressInteractStyleConfig style2 = config.Style;
		if (style2 != null && (int)style2.Type == 1)
		{
			ILongPressInteractStyleConfig style3 = config.Style;
			ILongPressInteractStyleConfig obj = ((style3 is ILongPressInteractStyleConfigTimeBackInteract) ? style3 : null);
			TidContentInternal = ((obj != null) ? ((ILongPressInteractStyleConfigTimeBackInteract)obj).TidContent : null);
			ILongPressInteractStyleConfig style4 = config.Style;
			ILongPressInteractStyleConfig obj2 = ((style4 is ILongPressInteractStyleConfigTimeBackInteract) ? style4 : null);
			StartProgressInternal = ((obj2 != null) ? ((ILongPressInteractStyleConfigTimeBackInteract)obj2).StartProgress : ((float?)null));
		}
		ResetFromCurrentProgress = config.ResetFromCurrentProgress == true;
		StartActions = config.LongPressStartActions;
		InterruptedActions = config.LongPressInterruptedActions;
		SuccessActions = config.LongPressSuccessActions;
		ProgressActions = config.LongPressProgressActions;
	}

	public override void OnPress()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		if (LongPressingEffectsReady && !IsPressing && !IsCompleteInternal)
		{
			Log.Instance.Info((ELogModule)133, (ELogAuthor)101, "[LongPress] 阶段=开始", default(ReadOnlySpan<(string, object)>));
			IsInterruptPending = true;
			RunPhaseActions(StartActions);
			IsPressing = true;
			Restriction?.Press(RestrictionTriggerAction);
			StopReverseTick();
			if (!ResetFromCurrentProgress)
			{
				AccumulatedTime = 0f;
				Progress = 0f;
			}
			LongPressTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnLongPressTick, 20f, 1f, (Stat)null, (string)null, true);
			if (CameraShakeAsset != null && ((UnrealObject)CameraShakeAsset).IsValid() && !CameraShakeInstanceId.HasValue)
			{
				CameraShakeInstanceId = CameraController.Instance.PlayCameraShake(CameraShakeAsset, CameraController.Instance.MainModel.ShakeModify, null, null, playForceFeedback: true, stopManually: true);
			}
			PlayLongPressingSound();
			PlayLongPressingForceFeedback();
			PlayLongPressingScreenEffect();
			PlayLongPressingEffects();
		}
	}

	public override void OnRelease()
	{
		if (!IsSuccessPending)
		{
			if (ResetFromCurrentProgress)
			{
				StartReverse();
			}
			else
			{
				OnReset();
			}
		}
	}

	private void StartReverse()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		TryTriggerInterrupt();
		ReleaseRestriction();
		if (CameraShakeInstanceId.HasValue)
		{
			CameraController.Instance.StopCameraShake(CameraShakeInstanceId.Value);
			CameraShakeInstanceId = null;
		}
		StopLongPressTick();
		StopLongPressingSound();
		StopLongPressingForceFeedback();
		StopLongPressingScreenEffect();
		StopLongPressingEffects();
		if (!(Progress <= 0f) && !(Duration <= 0f) && (ReverseTimerId == null || !TimerSystem.GameplayTimeInstance.Has(ReverseTimerId)))
		{
			ReverseTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnReverseTick, 20f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void OnReverseTick(float deltaTime)
	{
		AccumulatedTime = Math.Max(0f, AccumulatedTime - 20f);
		Progress = MathUtils.Instance.Clamp(AccumulatedTime / Duration, 0f, 1f);
		if (Entity != null)
		{
			EventSystem.Instance.EmitWithTarget(Entity, EEventName.OnInteractionLongPressProgressChange, Progress);
		}
		if (Progress <= 0f)
		{
			StopReverseTick();
		}
	}

	private void StopReverseTick()
	{
		if (ReverseTimerId != null && TimerSystem.GameplayTimeInstance.Has(ReverseTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(ReverseTimerId);
			ReverseTimerId = null;
		}
	}

	public override void OnReset()
	{
		IsSuccessPending = false;
		TryTriggerInterrupt();
		ReleaseRestriction();
		AccumulatedTime = 0f;
		Progress = 0f;
		if (Entity != null)
		{
			EventSystem.Instance.EmitWithTarget(Entity, EEventName.OnInteractionLongPressProgressChange, 0f);
		}
		if (CameraShakeInstanceId.HasValue)
		{
			CameraController.Instance.StopCameraShake(CameraShakeInstanceId.Value);
			CameraShakeInstanceId = null;
		}
		StopLongPressTick();
		StopReverseTick();
		StopLongPressingSound();
		StopLongPressingForceFeedback();
		StopLongPressingScreenEffect();
		StopLongPressingEffects();
	}

	private bool IsTargetStillInInteractionList()
	{
		Entity entity = Entity;
		if (entity != null)
		{
			return InteractionModel.Instance.GetInteractEntityIds().Contains(((ObjectBase)entity).Id);
		}
		return false;
	}

	private void OnLongPressTick(float deltaTime)
	{
		if (IsPressing)
		{
			float progress = Progress;
			AccumulatedTime += deltaTime;
			Progress = MathUtils.Instance.Clamp(AccumulatedTime / Duration, 0f, 1f);
			if (Entity != null)
			{
				EventSystem.Instance.EmitWithTarget(Entity, EEventName.OnInteractionLongPressProgressChange, Progress);
			}
			TryTriggerProgressActions(progress, Progress);
			if (Progress >= 1f)
			{
				StopLongPressTick();
				IsSuccessPending = true;
				Log.Instance.Info((ELogModule)133, (ELogAuthor)101, "[LongPress] 阶段=等待完成校验", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	public void ResolvePendingSuccessAfterEntityUpdate()
	{
		if (!IsSuccessPending)
		{
			return;
		}
		if (!IsTargetStillInInteractionList())
		{
			Reset();
			return;
		}
		IsSuccessPending = false;
		IsInterruptPending = false;
		TriggerComplete();
		RunPhaseActions(SuccessActions);
		ReleaseRestriction();
		StopLongPressTick();
		if (CameraShakeInstanceId.HasValue)
		{
			CameraController.Instance.StopCameraShake(CameraShakeInstanceId.Value);
			CameraShakeInstanceId = null;
		}
		StopLongPressingSound();
		StopLongPressingForceFeedback();
		StopLongPressingScreenEffect();
		StopLongPressingEffects();
		PlayLongPressFinishedForceFeedback();
		Log.Instance.Info((ELogModule)133, (ELogAuthor)101, "[LongPress] 阶段=完成校验通过", default(ReadOnlySpan<(string, object)>));
	}

	private void TryTriggerProgressActions(float previousProgress, float currentProgress)
	{
		if (ProgressActions == null || ProgressActions.Count == 0)
		{
			return;
		}
		foreach (ILongPressProgressAction progressAction in ProgressActions)
		{
			float num = progressAction.Percentage / 100f;
			if (previousProgress < num && currentProgress >= num)
			{
				RunPhaseActions(progressAction.Actions);
			}
		}
	}

	private void RunPhaseActions(List<ActionInfo>? actions)
	{
		if (actions != null && actions.Count != 0 && Entity != null)
		{
			EntityContext entityContext = EntityContext.Create(((ObjectBase)Entity).Id, (GameCtxType)3703);
			entityContext.AddSubParam(0, OptionIndex);
			LevelGeneralController.Instance.ExecuteActionsNew(actions, entityContext);
		}
	}

	private void TryTriggerInterrupt()
	{
		if (IsInterruptPending)
		{
			IsInterruptPending = false;
			Log.Instance.Info((ELogModule)133, (ELogAuthor)101, "[LongPress] 阶段=打断", default(ReadOnlySpan<(string, object)>));
			RunPhaseActions(InterruptedActions);
		}
	}

	private void ReleaseRestriction()
	{
		if (IsPressing)
		{
			IsPressing = false;
			Restriction?.Release(RestrictionTriggerAction);
		}
	}

	private void StopLongPressTick()
	{
		if (LongPressTimerId != null && TimerSystem.GameplayTimeInstance.Has(LongPressTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(LongPressTimerId);
			LongPressTimerId = null;
		}
	}

	[AsyncStateMachine(typeof(_003CLoadAsset_003Ed__52))]
	public override UniTask<bool> LoadAsset()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAsset_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAsset_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadLongPressCameraShake_003Ed__53))]
	private UniTask<bool> LoadLongPressCameraShake(string bpPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLongPressCameraShake_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.bpPath = bpPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLongPressCameraShake_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadForceFeedbackEffect_003Ed__54))]
	private UniTask<bool> LoadForceFeedbackEffect(string effectPath, Action<UKuroForceFeedbackEffect> onLoaded, string errorMsg)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadForceFeedbackEffect_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.effectPath = effectPath;
		obj.onLoaded = onLoaded;
		obj.errorMsg = errorMsg;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadForceFeedbackEffect_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayLongPressingSound()
	{
		ILongPressEffectConfig? pressEffect = PressEffect;
		string text = ((pressEffect != null) ? pressEffect.LongPressSound : null);
		if (!string.IsNullOrEmpty(text))
		{
			string text2 = AudioSystem.Instance.parseAudioEventPath(text);
			if (!string.IsNullOrEmpty(text2))
			{
				LongPressingSoundHandle = AudioSystem.Instance.PostEvent(text2);
			}
		}
	}

	private void StopLongPressingSound()
	{
		if (LongPressingSoundHandle.HasValue)
		{
			AudioSystem.Instance.ExecuteAction(LongPressingSoundHandle.Value, (EAudioActionType)0, (Nullable)null);
			LongPressingSoundHandle = null;
		}
	}

	private void PlayLongPressingForceFeedback()
	{
		if (Info.Instance.IsInGamepad() && LongPressingFeedbackAsset != null && ((UnrealObject)LongPressingFeedbackAsset).IsValid())
		{
			GamepadController.Instance.PlayKuroForceFeedback(LongPressingFeedbackAsset, null, bLooping: true, bIgnoreTimeDilation: false, bPlayWhilePaused: false, "LongPressInteraction");
		}
	}

	private void StopLongPressingForceFeedback()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInGamepad() && LongPressingFeedbackAsset != null && ((UnrealObject)LongPressingFeedbackAsset).IsValid())
		{
			GamepadController.StopKuroForceFeedback(LongPressingFeedbackAsset, FNameUtil.NONE);
		}
	}

	[AsyncStateMachine(typeof(_003CPreloadLongPressingEffects_003Ed__59))]
	private UniTask<bool> PreloadLongPressingEffects()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadLongPressingEffects_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadLongPressingEffects_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask PreloadOneEffect(string path)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		CustomPromise promise = new CustomPromise();
		ResourceSystem.Instance.LoadAsync<UEffectModelBase>(path, (Action<UEffectModelBase, string>)((UEffectModelBase? asset, string _) =>
		{
			if (asset != null && ((UnrealObject)asset).IsValid())
			{
				PreloadedEffectAssets.Add(asset);
			}
			else
			{
				Log.Instance.Warn((ELogModule)133, (ELogAuthor)101, "[LongPressInteractionProcessor] 预加载特效DA失败", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
			}
			promise.SetResult();
		}), (EResourceLoadPriority)100, "js_undefined");
		return promise.Promise;
	}

	[AsyncStateMachine(typeof(_003CPreloadLongPressingScreenEffect_003Ed__61))]
	private UniTask<bool> PreloadLongPressingScreenEffect(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadLongPressingScreenEffect_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadLongPressingScreenEffect_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayLongPressingScreenEffect()
	{
		ILongPressEffectConfig? pressEffect = PressEffect;
		string text = ((pressEffect != null) ? pressEffect.LongPressScreenEffect : null);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		EffectScreenPlayData_C? preloadedScreenEffectAsset = PreloadedScreenEffectAsset;
		if (preloadedScreenEffectAsset == null || !((UnrealObject)preloadedScreenEffectAsset).IsValid())
		{
			Log.Instance.Warn((ELogModule)133, (ELogAuthor)101, "[LongPressInteractionProcessor] 屏幕特效资源未就绪，跳过播放", new ReadOnlySpan<(string, object)>(("ScreenEffect", (object)text)));
			return;
		}
		ScreenEffectModel instance = ScreenEffectModel.Instance;
		if (instance == null)
		{
			Log.Instance.Warn((ELogModule)133, (ELogAuthor)101, "[LongPressInteractionProcessor] 屏幕特效未播放: ScreenEffectModel 不可用", new ReadOnlySpan<(string, object)>(("ScreenEffect", (object)text)));
			return;
		}
		StopLongPressingScreenEffect();
		LongPressingScreenEffectHandle = instance.PlayScreenEffect(text);
	}

	private void StopLongPressingScreenEffect()
	{
		if (LongPressingScreenEffectHandle.HasValue)
		{
			ScreenEffectModel instance = ScreenEffectModel.Instance;
			if (instance == null)
			{
				LongPressingScreenEffectHandle = null;
				return;
			}
			instance.EndScreenEffect(LongPressingScreenEffectHandle.Value);
			LongPressingScreenEffectHandle = null;
		}
	}

	private void PlayLongPressingEffects()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		ILongPressEffectConfig? pressEffect = PressEffect;
		List<string> list = ((pressEffect != null) ? pressEffect.PlayEffects : null);
		int? num = list?.Count;
		if ((!num.HasValue || num.GetValueOrDefault() == 0) ? true : false)
		{
			return;
		}
		StopLongPressingEffects();
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
		{
			Log.Instance.Warn((ELogModule)133, (ELogAuthor)101, "[LongPressInteractionProcessor] 播放长按特效失败: 取不到玩家", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (string item in list)
		{
			if (!StringUtils.IsEmpty(item))
			{
				int num2 = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), item, "[LongPressInteractionProcessor] PlayEffects", new EffectContext(null, (UObject?)(object)baseCharacter));
				if (EffectSystem.Instance.IsValid(num2))
				{
					LongPressingEffectIds.Add(num2);
					EffectSystem.Instance.GetEffectActor(num2).K2_AttachToActor((AActor?)(object)baseCharacter, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
				}
			}
		}
	}

	private void StopLongPressingEffects()
	{
		if (LongPressingEffectIds.Count == 0)
		{
			return;
		}
		foreach (int longPressingEffectId in LongPressingEffectIds)
		{
			if (EffectSystem.Instance.IsValid(longPressingEffectId))
			{
				EffectSystem.Instance.StopEffectById(longPressingEffectId, "[LongPressInteractionProcessor] StopEffects", immediately: false);
			}
		}
		LongPressingEffectIds.Clear();
	}

	private void PlayLongPressFinishedForceFeedback()
	{
		if (Info.Instance.IsInGamepad() && LongPressFinishedFeedbackAsset != null && ((UnrealObject)LongPressFinishedFeedbackAsset).IsValid())
		{
			GamepadController.Instance.PlayKuroForceFeedback(LongPressFinishedFeedbackAsset, null, bLooping: false, bIgnoreTimeDilation: false, bPlayWhilePaused: false, "LongPressInteractionFinished");
		}
	}
}
