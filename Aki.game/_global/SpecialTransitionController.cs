using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

[Controller(0)]
public class SpecialTransitionController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseSpecialTransitionLoading_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialTransitionController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialTransitionController specialTransitionController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0167;
				}
				ISpecialTransitionParams specialTransitionParams = SpecialTransitionModel.Instance.GetSpecialTransitionParams();
				if (specialTransitionParams != null)
				{
					UniTask val2;
					if (specialTransitionParams.LoadingType.HasValue)
					{
						val2 = specialTransitionController.CloseSpecialTransitionLoadingForLoadingMode(specialTransitionParams);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseSpecialTransitionLoading_003Ed__9>(ref val, ref this);
							return;
						}
						goto IL_00b8;
					}
					IFadeEffect fadeOutEffect = specialTransitionParams.FlowParams.FadeOutEffect;
					specialTransitionController.PlayFadeOutEffectIn(fadeOutEffect);
					LevelLoadingController.Instance.CloseLoading(ELoadingReason.SpecialTransition, null, () =>
					{
						Log.Instance.Info((ELogModule)127, (ELogAuthor)88, "SpecialTransition:关闭SpecialTransitionView(完成)", default(ReadOnlySpan<(string, object)>));
					});
					val2 = specialTransitionController.WaitFadeOutEffectEnd(fadeOutEffect);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseSpecialTransitionLoading_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0167;
				}
				Log.Instance.Error((ELogModule)127, (ELogAuthor)88, "SpecialTransition:关闭失败，params为空", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00b8:
				val.GetResult();
				goto end_IL_000e;
				IL_0167:
				val.GetResult();
				SpecialTransitionModel.Instance.ClearSpecialTransitionParams();
				end_IL_000e:;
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
	private struct _003CCloseSpecialTransitionLoadingForLoadingMode_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ISpecialTransitionParams @params;

		public SpecialTransitionController _003C_003E4__this;

		private IFadeEffect _003CfadeOutEffect_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialTransitionController specialTransitionController = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ec;
					}
					_003CfadeOutEffect_003E5__2 = @params.FlowParams.FadeOutEffect;
					val2 = specialTransitionController.PlayFadeOutEffectIn(_003CfadeOutEffect_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseSpecialTransitionLoadingForLoadingMode_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = specialTransitionController.WaitFadeOutEffectEnd(_003CfadeOutEffect_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseSpecialTransitionLoadingForLoadingMode_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_00ec;
				IL_00ec:
				val.GetResult();
				LoadingModel.Instance.SetCustomLoadingViewType(null);
				SpecialTransitionModel.Instance.ClearSpecialTransitionParams();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfadeOutEffect_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfadeOutEffect_003E5__2 = null;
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
	private struct _003COpenSpecialTransitionLoading_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ISpecialTransitionParams @params;

		public SpecialTransitionController _003C_003E4__this;

		public bool? closeBySelf;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Expected Obj, but got Unknown
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialTransitionController specialTransitionController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0148;
				}
				if (SpecialTransitionModel.Instance.SetSpecialTransitionParams(@params))
				{
					if (!@params.LoadingType.HasValue)
					{
						IFadeEffect fadeInEffect = @params.FlowParams.FadeInEffect;
						specialTransitionController.PlayFadeInEffect(fadeInEffect);
						float? fadeOutTime = fadeInEffect?.FadeOutTime;
						UniTaskCompletionSource openFlowPromise = new UniTaskCompletionSource();
						LevelLoadingController.Instance.OpenLoading(ELoadingReason.SpecialTransition, ELoadingPerform.SpecialTransition, null, () =>
						{
							Log.Instance.Info((ELogModule)127, (ELogAuthor)88, "SpecialTransition:打开SpecialTransitionView(完成)", default(ReadOnlySpan<(string, object)>));
							openFlowPromise.TrySetResult();
						}, @params);
						specialTransitionController.PlayFadeInOutPhase(fadeInEffect, fadeOutTime);
						specialTransitionController.KeepSpecialTransitionLoading(@params);
						if (closeBySelf == true)
						{
							specialTransitionController.CloseSpecialTransitionLoading();
						}
						UniTask task = openFlowPromise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenSpecialTransitionLoading_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_0148;
					}
					specialTransitionController.OpenSpecialTransitionLoadingForLoadingMode(@params, closeBySelf);
				}
				goto end_IL_000e;
				IL_0148:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003COpenSpecialTransitionLoadingByConfig_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialTransitionController _003C_003E4__this;

		public ITeleportTransitionWithCustomScreen option;

		public Action finishCallback;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialTransitionController specialTransitionController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				}
				if (SpecialTransitionModel.Instance.GetSpecialTransitionParams() == null)
				{
					ISpecialTransitionParams specialTransitionParams = specialTransitionController.ParseConfigIntoSpecialTransitionParams(option);
					UniTask val2 = specialTransitionController.OpenSpecialTransitionLoading(specialTransitionParams, false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenSpecialTransitionLoadingByConfig_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_00aa;
				}
				Log.Instance.Error((ELogModule)127, (ELogAuthor)88, "OpenSpecialTransitionLoadingByConfig打开失败，params已存在", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00aa:
				val.GetResult();
				if (finishCallback != null)
				{
					finishCallback();
				}
				end_IL_000e:;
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
	private struct _003COpenSpecialTransitionLoadingByTeleportPb_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialTransitionController _003C_003E4__this;

		public TransitionWithSpineLoadingPb spineLoadingPb;

		public Action finishCallback;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialTransitionController specialTransitionController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b1;
				}
				if (SpecialTransitionModel.Instance.GetSpecialTransitionParams() == null)
				{
					ISpecialTransitionParams specialTransitionParams = specialTransitionController.ParsePbIntoSpecialTransitionParams(spineLoadingPb);
					UniTask val2 = Instance.OpenSpecialTransitionLoading(specialTransitionParams, false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenSpecialTransitionLoadingByTeleportPb_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_00b1;
				}
				Log.Instance.Error((ELogModule)127, (ELogAuthor)88, "OpenSpecialTransitionLoadingByTeleportPb打开失败，params已存在", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00b1:
				val.GetResult();
				if (finishCallback != null)
				{
					finishCallback();
				}
				end_IL_000e:;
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
	private struct _003COpenSpecialTransitionLoadingForLoadingMode_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ISpecialTransitionParams @params;

		public SpecialTransitionController _003C_003E4__this;

		public bool? closeBySelf;

		private IFadeEffect _003CfadeInEffect_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialTransitionController specialTransitionController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					LoadingModel.Instance.SetCustomLoadingViewType(@params.LoadingType);
					ISpecialTransitionFlowParams flowParams = @params.FlowParams;
					_003CfadeInEffect_003E5__2 = flowParams.FadeInEffect;
					specialTransitionController.PlayFadeInEffect(_003CfadeInEffect_003E5__2);
					if (closeBySelf == true)
					{
						specialTransitionController.CloseSpecialTransitionLoading();
					}
					val = (GameModeModel.Instance.OpenLoadingEnd?.Promise ?? UniTask.FromResult<bool>(true)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenSpecialTransitionLoadingForLoadingMode_003Ed__5>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				specialTransitionController.PlayFadeInOutPhase(_003CfadeInEffect_003E5__2, _003CfadeInEffect_003E5__2?.FadeOutTime);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfadeInEffect_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfadeInEffect_003E5__2 = null;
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
	private struct _003CPlayFadeInEffectBeforeLeavingLevel_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialTransitionController _003C_003E4__this;

		public TransitionWithSpineLoadingPb spineLoadingPb;

		private string _003CscreenEffectPath_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected Obj, but got Unknown
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialTransitionController specialTransitionController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cb;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0193;
				}
				IFadeEffect fadeInEffect = specialTransitionController.ParsePbIntoSpecialTransitionParams(spineLoadingPb).FlowParams.FadeInEffect;
				UniTask val3;
				if (fadeInEffect != null && !string.IsNullOrEmpty(fadeInEffect.ScreenEffect))
				{
					_003CscreenEffectPath_003E5__2 = fadeInEffect.ScreenEffect;
					CustomPromise val2 = new CustomPromise();
					ScreenEffectModel.Instance.PlayScreenEffect(_003CscreenEffectPath_003E5__2, "Teleport", val2);
					val3 = val2.Promise;
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFadeInEffectBeforeLeavingLevel_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_00cb;
				}
				goto end_IL_000e;
				IL_00cb:
				val.GetResult();
				EffectScreenPlayData_C effectScreenPlayData_C = ScreenEffectModel.Instance.PathToHandleMap.GetValueOrDefault(_003CscreenEffectPath_003E5__2)?.EffectData;
				if (effectScreenPlayData_C != null && effectScreenPlayData_C.Start != 0f)
				{
					val3 = TimerSystem.Instance.Wait(effectScreenPlayData_C.Start * 1000f, (Stat)null);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFadeInEffectBeforeLeavingLevel_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0193;
				}
				Log.Instance.Warn((ELogModule)127, (ELogAuthor)75, "SpecialTransition:无法等待特效Start", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0193:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CscreenEffectPath_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CscreenEffectPath_003E5__2 = null;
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
	private struct _003CPlayFadeOutEffectIn_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IFadeEffect fadeOutEffect;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected Obj, but got Unknown
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				}
				if (fadeOutEffect != null)
				{
					string screenEffect = fadeOutEffect.ScreenEffect;
					if (!string.IsNullOrEmpty(screenEffect))
					{
						CustomPromise val2 = new CustomPromise();
						ScreenEffectModel.Instance.PlayScreenEffect(screenEffect, "Teleport", val2);
						Log.Instance.Info((ELogModule)127, (ELogAuthor)75, "SpecialTransition:退出效果：屏幕特效淡入(开始)", default(ReadOnlySpan<(string, object)>));
						UniTask promise = val2.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFadeOutEffectIn_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_00c4;
					}
					float? fadeInTime = fadeOutEffect.FadeInTime;
					Nullable fadeColor = fadeOutEffect.FadeColor;
					if (fadeInTime.HasValue && fadeColor.HasValue)
					{
						LevelLoadingController.Instance.OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "SpecialTransition", () =>
						{
							Log.Instance.Info((ELogModule)127, (ELogAuthor)88, "SpecialTransition:退出效果：黑幕淡入(完成)", default(ReadOnlySpan<(string, object)>));
						}, fadeInTime, fadeColor);
					}
				}
				goto end_IL_0007;
				IL_00c4:
				val.GetResult();
				Log.Instance.Info((ELogModule)127, (ELogAuthor)75, "SpecialTransition:退出效果：屏幕特效淡入(完成)", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CWaitFadeOutEffectEnd_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IFadeEffect fadeOutEffect;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				}
				if (fadeOutEffect != null && string.IsNullOrEmpty(fadeOutEffect.ScreenEffect))
				{
					float? fadeOutTime = fadeOutEffect.FadeOutTime;
					if (fadeOutTime.HasValue)
					{
						UniTask val2 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.Common, "SpecialTransition", fadeOutTime);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitFadeOutEffectEnd_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_00a0;
					}
				}
				goto end_IL_0007;
				IL_00a0:
				val.GetResult();
				Log.Instance.Info((ELogModule)127, (ELogAuthor)88, "SpecialTransition:退出效果：黑幕淡出(完成)", default(ReadOnlySpan<(string, object)>));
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

	private static SpecialTransitionController? _Instance;

	public static SpecialTransitionController Instance => _Instance;

	public static bool IsTeleportPbLoadingMode(TransitionWithSpineLoadingPb? pb)
	{
		object obj;
		if (pb == null)
		{
			obj = null;
		}
		else
		{
			ICustomScreenTypeBasePb iCustomScreenTypeBasePb = pb.ICustomScreenTypeBasePb;
			obj = ((iCustomScreenTypeBasePb != null) ? iCustomScreenTypeBasePb.ICustomScreenLoadingPb : null);
		}
		return obj != null;
	}

	public bool HasScreenEffectFadeIn(TransitionWithSpineLoadingPb? pb)
	{
		object obj;
		if (pb == null)
		{
			obj = null;
		}
		else
		{
			FadeBackgroundFadeInEffectPb fadeBackgroundFadeInEffectPb = pb.FadeBackgroundFadeInEffectPb;
			obj = ((fadeBackgroundFadeInEffectPb != null) ? fadeBackgroundFadeInEffectPb.FadeBackgroundFadeInEffectScreenPb : null);
		}
		return obj != null;
	}

	[AsyncStateMachine(typeof(_003COpenSpecialTransitionLoadingByTeleportPb_003Ed__2))]
	public UniTask OpenSpecialTransitionLoadingByTeleportPb(TransitionWithSpineLoadingPb spineLoadingPb, Action? finishCallback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenSpecialTransitionLoadingByTeleportPb_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.spineLoadingPb = spineLoadingPb;
		obj.finishCallback = finishCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenSpecialTransitionLoadingByTeleportPb_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenSpecialTransitionLoadingByConfig_003Ed__3))]
	public UniTask OpenSpecialTransitionLoadingByConfig(ITeleportTransitionWithCustomScreen option, Action? finishCallback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenSpecialTransitionLoadingByConfig_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.option = option;
		obj.finishCallback = finishCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenSpecialTransitionLoadingByConfig_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenSpecialTransitionLoading_003Ed__4))]
	public UniTask OpenSpecialTransitionLoading(ISpecialTransitionParams @params, bool? closeBySelf = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenSpecialTransitionLoading_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.@params = @params;
		obj.closeBySelf = closeBySelf;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenSpecialTransitionLoading_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenSpecialTransitionLoadingForLoadingMode_003Ed__5))]
	private UniTask OpenSpecialTransitionLoadingForLoadingMode(ISpecialTransitionParams @params, bool? closeBySelf)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenSpecialTransitionLoadingForLoadingMode_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.@params = @params;
		obj.closeBySelf = closeBySelf;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenSpecialTransitionLoadingForLoadingMode_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayFadeInEffect(IFadeEffect? fadeInEffect)
	{
		if (fadeInEffect == null)
		{
			return;
		}
		string screenEffect = fadeInEffect.ScreenEffect;
		if (!string.IsNullOrEmpty(screenEffect))
		{
			ScreenEffectModel.Instance.PlayScreenEffect(screenEffect, "Teleport");
			Log.Instance.Info((ELogModule)127, (ELogAuthor)75, "SpecialTransition:进入效果：屏幕特效淡入(开始)", default(ReadOnlySpan<(string, object)>));
			return;
		}
		float? fadeInTime = fadeInEffect.FadeInTime;
		Nullable fadeColor = fadeInEffect.FadeColor;
		if (fadeInTime.HasValue && fadeColor.HasValue)
		{
			LevelLoadingController.Instance.OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "SpecialTransition", () =>
			{
				Log.Instance.Info((ELogModule)127, (ELogAuthor)88, "SpecialTransition:进入效果：黑幕淡入(完成)", default(ReadOnlySpan<(string, object)>));
			}, fadeInTime, fadeColor);
		}
	}

	private void PlayFadeInOutPhase(IFadeEffect? fadeInEffect, float? fadeOutTime)
	{
		if (fadeInEffect != null && string.IsNullOrEmpty(fadeInEffect.ScreenEffect) && fadeOutTime.HasValue)
		{
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "SpecialTransition", () =>
			{
				Log.Instance.Info((ELogModule)127, (ELogAuthor)88, "SpecialTransition:进入效果：黑幕淡出(完成)", default(ReadOnlySpan<(string, object)>));
			}, fadeOutTime);
		}
	}

	private void KeepSpecialTransitionLoading(ISpecialTransitionParams @params)
	{
		if (@params.FlowParams.KeepTime.HasValue)
		{
			LevelLoadingController.Instance.OpenLoading(ELoadingReason.SpecialTransitionKeep, ELoadingPerform.SpecialTransition, null, () =>
			{
				Log.Instance.Info((ELogModule)127, (ELogAuthor)88, "SpecialTransitionView 等待显示完成", default(ReadOnlySpan<(string, object)>));
			}, @params);
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.SpecialTransitionKeep);
		}
	}

	[AsyncStateMachine(typeof(_003CCloseSpecialTransitionLoading_003Ed__9))]
	public UniTask CloseSpecialTransitionLoading()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseSpecialTransitionLoading_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseSpecialTransitionLoading_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseSpecialTransitionLoadingForLoadingMode_003Ed__10))]
	private UniTask CloseSpecialTransitionLoadingForLoadingMode(ISpecialTransitionParams @params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseSpecialTransitionLoadingForLoadingMode_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.@params = @params;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseSpecialTransitionLoadingForLoadingMode_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayFadeOutEffectIn_003Ed__11))]
	private UniTask PlayFadeOutEffectIn(IFadeEffect? fadeOutEffect)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayFadeOutEffectIn_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.fadeOutEffect = fadeOutEffect;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayFadeOutEffectIn_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitFadeOutEffectEnd_003Ed__12))]
	private UniTask WaitFadeOutEffectEnd(IFadeEffect? fadeOutEffect)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitFadeOutEffectEnd_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.fadeOutEffect = fadeOutEffect;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitFadeOutEffectEnd_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayFadeInEffectBeforeLeavingLevel_003Ed__13))]
	public UniTask PlayFadeInEffectBeforeLeavingLevel(TransitionWithSpineLoadingPb spineLoadingPb)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayFadeInEffectBeforeLeavingLevel_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.spineLoadingPb = spineLoadingPb;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayFadeInEffectBeforeLeavingLevel_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseFadeInEffectAfterOpeningLoading(TransitionWithSpineLoadingPb spineLoadingPb)
	{
		IFadeEffect fadeInEffect = ParsePbIntoSpecialTransitionParams(spineLoadingPb).FlowParams.FadeInEffect;
		if (fadeInEffect != null && !string.IsNullOrEmpty(fadeInEffect.ScreenEffect))
		{
			string screenEffect = fadeInEffect.ScreenEffect;
			ScreenEffectModel.Instance.EndScreenEffectByPath(screenEffect);
		}
	}

	private ISpecialTransitionParams ParsePbIntoSpecialTransitionParams(TransitionWithSpineLoadingPb spineLoadingPb)
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected Obj, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected Obj, but got Unknown
		IFadeEffect fadeInEffect = null;
		FadeBackgroundFadeInEffectPb fadeBackgroundFadeInEffectPb = spineLoadingPb.FadeBackgroundFadeInEffectPb;
		FadeBackgroundFadeInEffectBlackPb val = ((fadeBackgroundFadeInEffectPb != null) ? fadeBackgroundFadeInEffectPb.FadeBackgroundFadeInEffectBlackPb : null);
		FadeBackgroundFadeInEffectPb fadeBackgroundFadeInEffectPb2 = spineLoadingPb.FadeBackgroundFadeInEffectPb;
		FadeBackgroundFadeInEffectScreenPb val2 = ((fadeBackgroundFadeInEffectPb2 != null) ? fadeBackgroundFadeInEffectPb2.FadeBackgroundFadeInEffectScreenPb : null);
		if (val != null)
		{
			fadeInEffect = new FadeEffect
			{
				FadeColor = (EFadeInScreenShowType)(val.FadeColor != 0),
				FadeInTime = (val.HasFadeInTime ? new float?(val.FadeInTime) : ((float?)null)),
				FadeOutTime = (val.HasFadeOutTime ? new float?(val.FadeOutTime) : ((float?)null))
			};
		}
		else if (val2 != null)
		{
			fadeInEffect = new FadeEffect
			{
				ScreenEffect = val2.ScreenEffect
			};
		}
		IFadeEffect fadeOutEffect = null;
		FadeBackgroundFadeOutEffectPb fadeBackgroundFadeOutEffectPb = spineLoadingPb.FadeBackgroundFadeOutEffectPb;
		FadeBackgroundFadeOutEffectBlackPb val3 = ((fadeBackgroundFadeOutEffectPb != null) ? fadeBackgroundFadeOutEffectPb.FadeBackgroundFadeOutEffectBlackPb : null);
		FadeBackgroundFadeOutEffectPb fadeBackgroundFadeOutEffectPb2 = spineLoadingPb.FadeBackgroundFadeOutEffectPb;
		FadeBackgroundFadeOutEffectSceenPb val4 = ((fadeBackgroundFadeOutEffectPb2 != null) ? fadeBackgroundFadeOutEffectPb2.FadeBackgroundFadeOutEffectSceenPb : null);
		if (val3 != null)
		{
			fadeOutEffect = new FadeEffect
			{
				FadeColor = (EFadeInScreenShowType)(val3.FadeColor != 0),
				FadeInTime = (val3.HasFadeInTime ? new float?(val3.FadeInTime) : ((float?)null)),
				FadeOutTime = (val3.HasFadeOutTime ? new float?(val3.FadeOutTime) : ((float?)null))
			};
		}
		else if (val4 != null)
		{
			fadeOutEffect = new FadeEffect
			{
				ScreenEffect = val4.ScreenEffect
			};
		}
		ICustomShowUi val5 = null;
		ICustomShowUiPb iCustomShowUiPb = spineLoadingPb.ICustomShowUiPb;
		if (iCustomShowUiPb != null)
		{
			val5 = new ICustomShowUi();
			ICustomScreenTextSettingPb iCustomScreenTextSettingPb = iCustomShowUiPb.ICustomScreenTextSettingPb;
			if (iCustomScreenTextSettingPb != null)
			{
				val5.TextSetting = new ICustomScreenTextSetting
				{
					IsShowTextInfo = (iCustomScreenTextSettingPb.HasIsShowTextInfo ? new bool?(iCustomScreenTextSettingPb.IsShowTextInfo) : ((bool?)null)),
					TidTextContent = (iCustomScreenTextSettingPb.HasTidTextContent ? iCustomScreenTextSettingPb.TidTextContent : null),
					EdTidTextContent = (iCustomScreenTextSettingPb.HasEdTidTextContent ? iCustomScreenTextSettingPb.EdTidTextContent : null)
				};
			}
			val5.IsHideCircle = (iCustomShowUiPb.HasIsHideCircle ? new bool?(iCustomShowUiPb.IsHideCircle) : ((bool?)null));
		}
		ICustomScreenTypeBasePb iCustomScreenTypeBasePb = spineLoadingPb.ICustomScreenTypeBasePb;
		ICustomScreenLoadingPb val6 = ((iCustomScreenTypeBasePb != null) ? iCustomScreenTypeBasePb.ICustomScreenLoadingPb : null);
		Nullable loadingType = null;
		if (val6 != null && val6.ICustomScreenLoadingCyberpunkPb != null)
		{
			loadingType = (ECustomScreenLoading)0;
		}
		SpecialTransitionParams specialTransitionParams = new SpecialTransitionParams();
		SpecialTransitionViewParams specialTransitionViewParams = new SpecialTransitionViewParams();
		ICustomScreenTypeBasePb iCustomScreenTypeBasePb2 = spineLoadingPb.ICustomScreenTypeBasePb;
		int? spineId;
		if (iCustomScreenTypeBasePb2 == null)
		{
			spineId = null;
		}
		else
		{
			ICustomScreenSpinePb iCustomScreenSpinePb = iCustomScreenTypeBasePb2.ICustomScreenSpinePb;
			spineId = ((iCustomScreenSpinePb != null) ? new int?(iCustomScreenSpinePb.SpineId) : ((int?)null));
		}
		specialTransitionViewParams.SpineId = spineId;
		ICustomScreenTypeBasePb iCustomScreenTypeBasePb3 = spineLoadingPb.ICustomScreenTypeBasePb;
		object bgPath;
		if (iCustomScreenTypeBasePb3 == null)
		{
			bgPath = null;
		}
		else
		{
			ICustomScreenBackgroundImagePb iCustomScreenBackgroundImagePb = iCustomScreenTypeBasePb3.ICustomScreenBackgroundImagePb;
			bgPath = ((iCustomScreenBackgroundImagePb != null) ? iCustomScreenBackgroundImagePb.BackgroundImagePath : null);
		}
		specialTransitionViewParams.BgPath = (string?)bgPath;
		specialTransitionViewParams.CustomShowUi = val5;
		specialTransitionViewParams.AkEvent = (spineLoadingPb.HasStartAkEvent ? spineLoadingPb.StartAkEvent : null);
		specialTransitionParams.ViewParams = specialTransitionViewParams;
		specialTransitionParams.FlowParams = new SpecialTransitionFlowParams
		{
			FadeInEffect = fadeInEffect,
			FadeOutEffect = fadeOutEffect,
			KeepTime = (spineLoadingPb.HasKeepTime ? new float?(spineLoadingPb.KeepTime) : ((float?)null))
		};
		specialTransitionParams.LoadingType = loadingType;
		return specialTransitionParams;
	}

	private ISpecialTransitionParams ParseConfigIntoSpecialTransitionParams(ITeleportTransitionWithCustomScreen option)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected I4, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		IFadeEffect fadeInEffect = null;
		IFadeBackgroundFadeInEffect fadeInEffect2 = option.FadeInEffect;
		IFadeBackgroundFadeInEffectTypeBase val = ((fadeInEffect2 != null) ? fadeInEffect2.FadeInEffect : null);
		if (val != null)
		{
			if ((int)val.Type == 0)
			{
				IFadeBackgroundFadeInEffectBlack val2 = (IFadeBackgroundFadeInEffectBlack)val;
				fadeInEffect = new FadeEffect
				{
					FadeColor = val2.FadeColor,
					FadeInTime = val2.FadeInTime,
					FadeOutTime = val2.FadeOutTime
				};
			}
			else if ((int)val.Type == 1)
			{
				IFadeBackgroundFadeInEffectScreenEffect val3 = (IFadeBackgroundFadeInEffectScreenEffect)val;
				fadeInEffect = new FadeEffect
				{
					ScreenEffect = val3.ScreenEffect
				};
			}
		}
		IFadeEffect fadeOutEffect = null;
		IFadeBackgroundFadeOutEffect fadeOutEffect2 = option.FadeOutEffect;
		IFadeBackgroundFadeOutEffectTypeBase val4 = ((fadeOutEffect2 != null) ? fadeOutEffect2.FadeOutEffect : null);
		if (val4 != null)
		{
			if ((int)val4.Type == 0)
			{
				IFadeBackgroundFadeOutEffectBlack val5 = (IFadeBackgroundFadeOutEffectBlack)val4;
				fadeOutEffect = new FadeEffect
				{
					FadeColor = val5.FadeColor,
					FadeInTime = val5.FadeInTime,
					FadeOutTime = val5.FadeOutTime
				};
			}
			else if ((int)val4.Type == 1)
			{
				IFadeBackgroundFadeOutEffectScreenEffect val6 = (IFadeBackgroundFadeOutEffectScreenEffect)val4;
				fadeOutEffect = new FadeEffect
				{
					ScreenEffect = val6.ScreenEffect
				};
			}
		}
		int? spineId = null;
		string bgPath = null;
		Nullable loadingType = null;
		ICustomScreenTypeBase screenType = option.ScreenType;
		ECustomScreenType type = screenType.Type;
		switch ((int)type)
		{
		case 0:
			spineId = ((ICustomScreenSpine)screenType).SpineId;
			break;
		case 1:
			bgPath = ((ICustomScreenBackgroundImage)screenType).BackgroundImagePath;
			break;
		case 2:
			if (((ICustomScreenLoading)screenType).LoadingType != null)
			{
				loadingType = ((ICustomScreenLoadingTypeBase)((ICustomScreenLoading)screenType).LoadingType).Type;
			}
			break;
		}
		return new SpecialTransitionParams
		{
			ViewParams = new SpecialTransitionViewParams
			{
				SpineId = spineId,
				BgPath = bgPath,
				CustomShowUi = option.CustomShowUi,
				AkEvent = option.StartAkEvent
			},
			FlowParams = new SpecialTransitionFlowParams
			{
				FadeInEffect = fadeInEffect,
				FadeOutEffect = fadeOutEffect,
				KeepTime = option.KeepTime
			},
			LoadingType = loadingType
		};
	}

	public static SpecialTransitionController GetOrCreateInstance()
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
		_Instance = new SpecialTransitionController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SpecialTransitionController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
