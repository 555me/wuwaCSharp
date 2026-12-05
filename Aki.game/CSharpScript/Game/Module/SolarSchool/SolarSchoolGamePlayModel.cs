using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityAction;
using CSharpScript.Game.Module.ActivityCommonRootView;
using CSharpScript.Game.Module.ActivityCondition;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

[Model(0)]
public class SolarSchoolGamePlayModel : ModelBase
{
	private readonly struct ViewAudioState(int depth, string audioState)
	{
		public readonly int Depth = depth;

		public readonly string AudioState = audioState;
	}

	private readonly record struct BuffEffectInfo(int Type, int Value, int[] BehaviorIds);

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnsureRootViewAsync_003Ed__331 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SolarSchoolRootView> _003C_003Et__builder;

		public SolarSchoolGamePlayModel _003C_003E4__this;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGamePlayModel solarSchoolGamePlayModel = _003C_003E4__this;
			SolarSchoolRootView result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a8;
				}
				if (solarSchoolGamePlayModel.RootViewId == 0 || !(UiManager.Instance.GetView(solarSchoolGamePlayModel.RootViewId) is SolarSchoolRootView solarSchoolRootView))
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.SolarSchoolRootView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CEnsureRootViewAsync_003Ed__331>(ref val, ref this);
						return;
					}
					goto IL_00a8;
				}
				result = solarSchoolRootView;
				goto end_IL_000e;
				IL_00a8:
				int? result2 = val.GetResult();
				if (!result2.HasValue)
				{
					Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 打开 RootView 失败", default(ReadOnlySpan<(string, object)>));
					result = null;
				}
				else
				{
					solarSchoolGamePlayModel.RootViewId = result2.Value;
					result = UiManager.Instance.GetView(result2.Value) as SolarSchoolRootView;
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
	private struct _003COpenBehaviorExecuteViewAsync_003Ed__339 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolGamePlayModel _003C_003E4__this;

		public SolarSchoolBehaviorExecuteParam param;

		private SolarSchoolRootView _003CrootView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGamePlayModel solarSchoolGamePlayModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				_003CrootView_003E5__2 = solarSchoolGamePlayModel.GetRootView();
				if (_003CrootView_003E5__2 != null)
				{
					UniTask val2 = _003CrootView_003E5__2.OpenChildViewAsync(ECommonChildViewName.SolarSchoolBehaviorExecute, param);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenBehaviorExecuteViewAsync_003Ed__339>(ref val, ref this);
						return;
					}
					goto IL_008d;
				}
				result = false;
				goto end_IL_000e;
				IL_008d:
				val.GetResult();
				result = _003CrootView_003E5__2.CurrentChildViewName == ECommonChildViewName.SolarSchoolBehaviorExecute;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrootView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrootView_003E5__2 = null;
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
	private struct _003COpenHomeViewAsync_003Ed__347 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolGamePlayModel _003C_003E4__this;

		private SolarSchoolRootView _003CrootView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGamePlayModel solarSchoolGamePlayModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0138;
				}
				_003CrootView_003E5__2 = solarSchoolGamePlayModel.GetRootView();
				UniTask val2;
				if (_003CrootView_003E5__2 != null)
				{
					Nullable activityHomeLocation = SolarSchoolConfig.Instance.GetActivityHomeLocation(solarSchoolGamePlayModel.ActivityId);
					if (activityHomeLocation.HasValue)
					{
						SolarSchoolRootViewModel viewModel = _003CrootView_003E5__2.ViewModel;
						SolarSchoolLocation value = activityHomeLocation.Value;
						viewModel.ChangeLocationId(value.Id);
					}
					val2 = _003CrootView_003E5__2.OpenChildViewAsync(ECommonChildViewName.SolarSchoolMain, ESolarSchoolMainPanelMode.DayStart);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenHomeViewAsync_003Ed__347>(ref val, ref this);
						return;
					}
					goto IL_00d4;
				}
				goto end_IL_000e;
				IL_00d4:
				val.GetResult();
				val2 = _003CrootView_003E5__2.WaitBackgroundReadyAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenHomeViewAsync_003Ed__347>(ref val, ref this);
					return;
				}
				goto IL_0138;
				IL_0138:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrootView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrootView_003E5__2 = null;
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
	private struct _003COpenLocationViewAsync_003Ed__348 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolGamePlayModel _003C_003E4__this;

		public int locationId;

		private SolarSchoolRootView _003CrootView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGamePlayModel solarSchoolGamePlayModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ff;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0163;
				}
				_003CrootView_003E5__2 = solarSchoolGamePlayModel.GetRootView();
				UniTask val2;
				if (_003CrootView_003E5__2 != null)
				{
					_003CrootView_003E5__2.ViewModel.ChangeLocationId(locationId);
					Nullable location = SolarSchoolConfig.Instance.GetLocation(locationId);
					int num2;
					if (!location.HasValue)
					{
						num2 = 0;
					}
					else
					{
						SolarSchoolLocation valueOrDefault = location.GetValueOrDefault();
						num2 = (valueOrDefault.IsHome ? 1 : 0);
					}
					bool flag = (byte)num2 != 0;
					_003CrootView_003E5__2.ViewModel.LocationEnterPending = !flag;
					val2 = _003CrootView_003E5__2.OpenChildViewAsync((!flag) ? ECommonChildViewName.SolarSchoolLocation : ECommonChildViewName.SolarSchoolMain, flag ? ((object)ESolarSchoolMainPanelMode.Home) : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLocationViewAsync_003Ed__348>(ref val, ref this);
						return;
					}
					goto IL_00ff;
				}
				goto end_IL_000e;
				IL_00ff:
				val.GetResult();
				val2 = _003CrootView_003E5__2.WaitBackgroundReadyAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenLocationViewAsync_003Ed__348>(ref val, ref this);
					return;
				}
				goto IL_0163;
				IL_0163:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrootView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrootView_003E5__2 = null;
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
	private struct _003COpenMapViewAsync_003Ed__336 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolGamePlayModel _003C_003E4__this;

		public SolarSchoolMapPanelParam viewParam;

		private SolarSchoolRootView _003CrootView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGamePlayModel solarSchoolGamePlayModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008a;
				}
				_003CrootView_003E5__2 = solarSchoolGamePlayModel.GetRootView();
				if (_003CrootView_003E5__2 != null)
				{
					UniTask val2 = _003CrootView_003E5__2.OpenChildViewAsync(ECommonChildViewName.SolarSchoolMap, viewParam);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenMapViewAsync_003Ed__336>(ref val, ref this);
						return;
					}
					goto IL_008a;
				}
				goto end_IL_000e;
				IL_008a:
				val.GetResult();
				_003CrootView_003E5__2.NotifyMapAppear();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrootView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrootView_003E5__2 = null;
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
	private struct _003COpenRewardTipViewAsync_003Ed__332 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolGamePlayModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<int?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGamePlayModel solarSchoolGamePlayModel = _003C_003E4__this;
			try
			{
				Awaiter<int?> val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011a;
					}
					if (solarSchoolGamePlayModel.GetRewardTipView() == null)
					{
						goto IL_00ae;
					}
					Log.Instance.Warn((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 打开 RewardTipView 前发现残留实例，先关闭", default(ReadOnlySpan<(string, object)>));
					val2 = UiManager.Instance.CloseViewAsync(EUiViewName.SolarSchoolRewardTipView).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenRewardTipViewAsync_003Ed__332>(ref val2, ref this);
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
				goto IL_00ae;
				IL_011a:
				if (!val.GetResult().HasValue)
				{
					Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 打开 RewardTipView 失败", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_00ae:
				val = UiManager.Instance.OpenViewAsync(EUiViewName.SolarSchoolRewardTipView).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenRewardTipViewAsync_003Ed__332>(ref val, ref this);
					return;
				}
				goto IL_011a;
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
	private struct _003CRunActionParallelAsync_003Ed__271 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolActionBase action;

		public SolarSchoolGamePlayModel _003C_003E4__this;

		public CancellationToken cancellationToken;

		private SolarSchoolTaskBase _003Ctask_003E5__2;

		private ActivityActionExecuteHandler _003Chandler_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGamePlayModel solarSchoolGamePlayModel = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_00d0;
				}
				if (action == null)
				{
					result = false;
				}
				else
				{
					_003Ctask_003E5__2 = solarSchoolGamePlayModel.CurrentTaskState?.GetRunningTask();
					if (_003Ctask_003E5__2 != null)
					{
						_003Chandler_003E5__3 = _003Ctask_003E5__2.AcquireParallelHandler();
						goto IL_00d0;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("actionId", action.ActionId);
					buffer[1] = ("type", action.GetType().Name);
					instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 并行 Action 无可归属的当前 Task，已拒绝执行", (ReadOnlySpan<(string, object)>)buffer);
					result = false;
				}
				goto end_IL_000e;
				IL_00d0:
				try
				{
					if (num != 0)
					{
						_003Chandler_003E5__3.Push(action);
						goto IL_0148;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0141;
					IL_0141:
					val.GetResult();
					goto IL_0148;
					IL_0148:
					if (!cancellationToken.IsCancellationRequested && !_003Chandler_003E5__3.IsDisposed && !action.IsDone())
					{
						YieldAwaitable val2 = UniTask.Yield();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunActionParallelAsync_003Ed__271>(ref val, ref this);
							return;
						}
						goto IL_0141;
					}
					if (cancellationToken.IsCancellationRequested || _003Chandler_003E5__3.IsDisposed)
					{
						result = false;
					}
					else if (action.IsFailed())
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("actionId", action.ActionId);
						buffer2[1] = ("type", action.GetType().Name);
						instance2.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 并行 Action 执行失败，记录后继续原流程", (ReadOnlySpan<(string, object)>)buffer2);
						result = false;
					}
					else
					{
						result = true;
					}
				}
				finally
				{
					if (num < 0)
					{
						_003Ctask_003E5__2.ReleaseParallelHandler(_003Chandler_003E5__3);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctask_003E5__2 = null;
				_003Chandler_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctask_003E5__2 = null;
			_003Chandler_003E5__3 = null;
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
	private struct _003CRunActionParallelAsync_003Ed__272 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolGamePlayModel _003C_003E4__this;

		public int actionId;

		public CancellationToken cancellationToken;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGamePlayModel solarSchoolGamePlayModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
				}
				SolarSchoolActionBase solarSchoolActionBase = solarSchoolGamePlayModel.CreateAction(actionId);
				if (solarSchoolActionBase != null)
				{
					val = solarSchoolGamePlayModel.RunActionParallelAsync(solarSchoolActionBase, cancellationToken).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRunActionParallelAsync_003Ed__272>(ref val, ref this);
						return;
					}
					goto IL_0087;
				}
				result = false;
				goto end_IL_000e;
				IL_0087:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartNextCycleAsync_003Ed__192 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolGamePlayModel _003C_003E4__this;

		private int _003CactivityId_003E5__2;

		private int _003CnextCycleCount_003E5__3;

		private int _003CtraceId_003E5__4;

		private List<(int ItemId, int Count)> _003CinheritItems_003E5__5;

		private bool _003CisLoadingOpened_003E5__6;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGamePlayModel solarSchoolGamePlayModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e7;
				}
				if (solarSchoolGamePlayModel.InGamePlay)
				{
					_003CactivityId_003E5__2 = solarSchoolGamePlayModel.ActivityId;
					_003CnextCycleCount_003E5__3 = solarSchoolGamePlayModel.CycleCount + 1;
					_003CtraceId_003E5__4 = solarSchoolGamePlayModel.TraceId;
					_003CinheritItems_003E5__5 = solarSchoolGamePlayModel.CollectInheritItems();
					_003CisLoadingOpened_003E5__6 = SolarSchoolModel.Instance.OpenLoadingView();
					solarSchoolGamePlayModel.AbortCurrentStateTask();
					UniTask val2 = solarSchoolGamePlayModel.ChangeStateAsync(ESolarSchoolStageStateType.GameExit);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartNextCycleAsync_003Ed__192>(ref val, ref this);
						return;
					}
					goto IL_00e7;
				}
				Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 开启下一周目失败：游戏未开始", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_00e7:
				val.GetResult();
				if (!solarSchoolGamePlayModel.InitGameInternal(_003CactivityId_003E5__2, 0, null, _003CnextCycleCount_003E5__3, _003CinheritItems_003E5__5, _003CtraceId_003E5__4))
				{
					if (_003CisLoadingOpened_003E5__6)
					{
						SolarSchoolModel.Instance.CloseLoadingView();
					}
					result = false;
				}
				else
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("activityId", _003CactivityId_003E5__2);
					buffer[1] = ("cycleCount", _003CnextCycleCount_003E5__3);
					buffer[2] = ("inheritItemCount", _003CinheritItems_003E5__5.Count);
					instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 已进入下一周目", (ReadOnlySpan<(string, object)>)buffer);
					result = true;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CinheritItems_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CinheritItems_003E5__5 = null;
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
	private struct _003CSwitchToSaveAsync_003Ed__366 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolGamePlayModel _003C_003E4__this;

		public int activityId;

		public SolarSchoolSavePb save;

		public int slotId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGamePlayModel solarSchoolGamePlayModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c6;
				}
				if (!solarSchoolGamePlayModel.IsSaveValid(activityId, save, "中途换档"))
				{
					result = false;
				}
				else
				{
					if (solarSchoolGamePlayModel.InGamePlay)
					{
						SolarSchoolController.Instance.DiscardBatchSync();
						solarSchoolGamePlayModel.AbortCurrentStateTask();
						UniTask val2 = solarSchoolGamePlayModel.ChangeStateAsync(ESolarSchoolStageStateType.GameExit);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchToSaveAsync_003Ed__366>(ref val, ref this);
							return;
						}
						goto IL_00c6;
					}
					result = solarSchoolGamePlayModel.LoadGame(activityId, slotId, save);
				}
				goto end_IL_000e;
				IL_00c6:
				val.GetResult();
				if (!solarSchoolGamePlayModel.LoadGame(activityId, slotId, save))
				{
					result = false;
				}
				else
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("activityId", activityId);
					ref(string, object) reference = ref buffer[1];
					SolarSchoolSavePreviewPb preview = save.Preview;
					reference = ("slotId", (preview != null) ? preview.SlotId : 0);
					ref(string, object) reference2 = ref buffer[2];
					SolarSchoolSavePreviewPb preview2 = save.Preview;
					reference2 = ("gameDay", (preview2 != null) ? preview2.GameDay : 0);
					instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 局内中途换档完成", (ReadOnlySpan<(string, object)>)buffer);
					result = true;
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
	private struct _003CWaitOpenedRootViewDestroyedAsync_003Ed__316 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CustomPromise<bool> openPromise;

		public UiViewBase rootView;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d5;
					}
					val2 = openPromise.Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitOpenedRootViewDestroyedAsync_003Ed__316>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val2.GetResult())
				{
					UniTask promise = rootView.DeadPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitOpenedRootViewDestroyedAsync_003Ed__316>(ref val, ref this);
						return;
					}
					goto IL_00d5;
				}
				goto end_IL_0007;
				IL_00d5:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitRootViewDestroyedAsync_003Ed__315 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolGamePlayModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<int> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolGamePlayModel solarSchoolGamePlayModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				}
				Awaiter<int> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0124;
				}
				UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.SolarSchoolRootView);
				if (viewByName != null)
				{
					CustomPromise<bool> openPromise = viewByName.OpenPromise;
					if (openPromise == null)
					{
						UniTask promise = viewByName.DeadPromise.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitRootViewDestroyedAsync_003Ed__315>(ref val, ref this);
							return;
						}
						goto IL_009a;
					}
					val2 = UniTask.WhenAny(new UniTask[2]
					{
						viewByName.DeadPromise.Promise,
						solarSchoolGamePlayModel.WaitOpenedRootViewDestroyedAsync(viewByName, openPromise)
					}).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CWaitRootViewDestroyedAsync_003Ed__315>(ref val2, ref this);
						return;
					}
					goto IL_0124;
				}
				goto end_IL_000e;
				IL_0124:
				val2.GetResult();
				goto end_IL_000e;
				IL_009a:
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

	private const string GAMEPLAY_BGM_EVENT = "play_solarschool_main";

	private const string GAMEPLAY_AUDIO_FILTER = "ui_only_ui";

	private const string SEASON_STATE_GROUP = "solarschool_season";

	private const string DAYTIME_STATE_GROUP = "solarschool_daytime";

	private const string FILTER_STATE_GROUP = "solarschool_filter";

	private const string DEFAULT_FILTER_STATE = "none";

	private const string NIAGARA_COMPUTE_SHADERS_CVAR = "fx.NiagaraAllowComputeShaders";

	public int ActivityId;

	private bool InGamePlay;

	private bool GameplayNiagaraComputeShadersOverridden;

	private int PendingSkipTargetDayIndex;

	private int RootViewId;

	private int GameplayBgmHandle;

	private int GameplayAudioFilterHandle;

	private string SeasonAudioState = string.Empty;

	private string DaytimeAudioState = string.Empty;

	private string CurrentFilterState = string.Empty;

	private readonly HashSet<string> ViewNameSet = new HashSet<string>();

	private readonly Dictionary<int, ViewAudioState> ViewAudioStates = new Dictionary<int, ViewAudioState>();

	private readonly HashSet<int> CheckingBehaviorUnlockIds = new HashSet<int>();

	private bool BehaviorFastForwardEnabled;

	public bool GmShowDebugInfo;

	private bool SlotTransitionUnplayed;

	private bool DaySmallTransitionUnplayed;

	private SolarSchoolStageFsm? StageFsm;

	private readonly List<int> SelectedEndingIdList = new List<int>();

	private SolarSchoolEndingSnapshot? EndingSnapshot;

	private int NoScheduleTipMondayDayIndex;

	private readonly List<(int itemId, int count)> PendingTipsPopups = new List<(int, int)>();

	private readonly List<SolarSchoolAttrRankUpInfo> PendingAttrRankUps = new List<SolarSchoolAttrRankUpInfo>();

	private TimerHandle? TimerHandle;

	private readonly HashSet<SolarSchoolRecordBase> RecordDataSet = new HashSet<SolarSchoolRecordBase>();

	private SolarSchoolSavePb? CurWeekSnapshot;

	private SolarSchoolSlotLocalData CurrentLocalRecord = new SolarSchoolSlotLocalData();

	private SolarSchoolSlotLocalData WeekSnapshotLocalRecord = new SolarSchoolSlotLocalData();

	private int LastResetMondayDayIndex;

	private static SolarSchoolGamePlayModel? _Instance;

	public bool IsInGamePlay => InGamePlay;

	public bool IsForceExiting { get; private set; }

	public SolarSchoolTimeData TimeData { get; private set; }

	public SolarSchoolPlayerData PlayerData { get; private set; }

	public SolarSchoolFriendData FriendData { get; private set; }

	public SolarSchoolQuestData QuestData { get; private set; }

	public SolarSchoolInventoryData InventoryData { get; private set; }

	public SolarSchoolScheduleData ScheduleData { get; private set; }

	public SolarSchoolBonusData BonusData { get; private set; }

	public SolarSchoolShopData ShopData { get; private set; }

	public SolarSchoolAvgParamData AvgParamData { get; private set; }

	public SolarSchoolPrizeDrawingData PrizeDrawingData { get; private set; }

	public SolarSchoolSummaryRecordData SummaryRecordData { get; private set; }

	public SolarSchoolMapData MapData { get; private set; }

	public SolarSchoolScratchTicketRoundData ScratchTicketData { get; private set; }

	public SolarSchoolLogReporter LogReporter { get; } = new SolarSchoolLogReporter();

	public Nullable CalendarRow { get; private set; }

	public int InstanceId { get; private set; }

	public ESolarSchoolInstanceType InstanceType { get; private set; }

	public string FestivalName { get; private set; } = string.Empty;

	public bool IsFestivalInstance => !string.IsNullOrEmpty(FestivalName);

	public int TotalDay => SolarSchoolConfig.Instance.GetParamInt(ActivityId, "TotalDays");

	public bool IsAfterLastDay
	{
		get
		{
			if (TotalDay > 0)
			{
				return TimeData.DayIndex > TotalDay;
			}
			return false;
		}
	}

	public bool HasSlotTransitionUnplayed => SlotTransitionUnplayed;

	public bool HasDaySmallTransitionUnplayed => DaySmallTransitionUnplayed;

	public IReadOnlyList<int> SelectedEndingIds => SelectedEndingIdList;

	public VisualNovelDate? EndingVisualNovelTime { get; private set; }

	public bool IsDateHiddenByEnding { get; private set; }

	public bool IsInEndingStage => GetCurrentStateType() == ESolarSchoolStageStateType.Ending;

	private SolarSchoolInProgressStateBase? CurrentInProgressState => StageFsm?.GetCurrentState() as SolarSchoolInProgressStateBase;

	private SolarSchoolTaskStateBase? CurrentTaskState => StageFsm?.GetCurrentState() as SolarSchoolTaskStateBase;

	public bool CanUseSchedule
	{
		get
		{
			if (InstanceType == ESolarSchoolInstanceType.Normal)
			{
				return !TimeData.IsWeekend();
			}
			return false;
		}
	}

	public SolarSchoolRootViewModel? RootViewModel
	{
		get
		{
			if (RootViewId != 0)
			{
				return (UiManager.Instance.GetView(RootViewId) as SolarSchoolRootView)?.ViewModel;
			}
			return null;
		}
	}

	public bool HasRunningTask => CurrentTaskState?.HasRunningTask ?? false;

	public int CycleCount { get; private set; } = 1;

	public int TraceId { get; private set; }

	public bool HasWeekSnapshot => CurWeekSnapshot != null;

	public static SolarSchoolGamePlayModel Instance => _Instance;

	public int GetActivityId()
	{
		return ActivityId;
	}

	public float GetBehaviorPlaybackRate()
	{
		if (!BehaviorFastForwardEnabled)
		{
			return 1f;
		}
		float num = (float)SolarSchoolConfig.Instance.GetParamInt(ActivityId, "BehaviorFastForwardRate", 200) / 100f;
		if (!(num > 0f))
		{
			return 1f;
		}
		return num;
	}

	public bool GetBehaviorFastForwardEnabled()
	{
		return BehaviorFastForwardEnabled;
	}

	public float SetBehaviorFastForwardEnabled(bool enabled)
	{
		BehaviorFastForwardEnabled = enabled;
		return GetBehaviorPlaybackRate();
	}

	public IReadOnlyList<int> GetInfluenceIds()
	{
		return PlayerData.GetInfluenceIds();
	}

	public Nullable GetAttrConfig(ESolarSchoolSecondAttr attr)
	{
		return SolarSchoolConfig.Instance.TryGetAttrByType(ActivityId, (int)attr);
	}

	public EPlayerGender GetPlayerGender()
	{
		if (PlayerData.Gender == EPlayerGender.None)
		{
			return PlayerInfoModel.Instance.GetPlayerGender();
		}
		return PlayerData.Gender;
	}

	public int[] GetSlotActions(ESolarSchoolTimeSlot slot)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!CalendarRow.HasValue)
		{
			return Array.Empty<int>();
		}
		SolarSchoolCalendar value = CalendarRow.Value;
		return slot switch
		{
			ESolarSchoolTimeSlot.Morning => value.GetDawnActionsArray() ?? Array.Empty<int>(), 
			ESolarSchoolTimeSlot.Day => value.GetDayActionsArray() ?? Array.Empty<int>(), 
			ESolarSchoolTimeSlot.Noon => value.GetNoonActionsArray() ?? Array.Empty<int>(), 
			ESolarSchoolTimeSlot.Dusk => value.GetDuskActionsArray() ?? Array.Empty<int>(), 
			ESolarSchoolTimeSlot.Night => value.GetNightActionsArray() ?? Array.Empty<int>(), 
			_ => Array.Empty<int>(), 
		};
	}

	public bool IsActionSlot(ESolarSchoolTimeSlot slot)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (!CalendarRow.HasValue)
		{
			Nullable timeSlot = SolarSchoolConfig.Instance.GetTimeSlot(slot);
			if (!timeSlot.HasValue)
			{
				return false;
			}
			SolarSchoolTimeSlot valueOrDefault = timeSlot.GetValueOrDefault();
			return valueOrDefault.IsActionSlot;
		}
		SolarSchoolCalendar value;
		switch (slot)
		{
		case ESolarSchoolTimeSlot.Day:
			value = CalendarRow.Value;
			return value.HasDayAction;
		case ESolarSchoolTimeSlot.Dusk:
			value = CalendarRow.Value;
			return value.HasDuskAction;
		default:
			return false;
		}
	}

	public bool ShouldReturnDayStart(int dayIndex)
	{
		if (dayIndex <= 1)
		{
			return false;
		}
		if (GetInstanceTypeByDayIndex(dayIndex) != ESolarSchoolInstanceType.Normal)
		{
			return true;
		}
		return SolarSchoolUtils.GetDayType(dayIndex) != SolarSchoolUtils.GetDayType(dayIndex - 1);
	}

	private ESolarSchoolInstanceType GetInstanceTypeByDayIndex(int dayIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Nullable calendarDay = SolarSchoolConfig.Instance.GetCalendarDay(ActivityId, dayIndex);
		int num;
		if (!calendarDay.HasValue)
		{
			num = 0;
		}
		else
		{
			SolarSchoolCalendar valueOrDefault = calendarDay.GetValueOrDefault();
			num = valueOrDefault.InstanceId;
		}
		int num2 = num;
		if (num2 == 0)
		{
			num2 = 1;
		}
		Nullable instance = SolarSchoolConfig.Instance.GetInstance(ActivityId, num2);
		if (!instance.HasValue)
		{
			return ESolarSchoolInstanceType.Normal;
		}
		SolarSchoolInstance value = instance.Value;
		return (ESolarSchoolInstanceType)value.InstanceType;
	}

	public bool IsLastDay(int dayIndex)
	{
		int totalDay = TotalDay;
		if (totalDay > 0)
		{
			return dayIndex >= totalDay;
		}
		return false;
	}

	public void SetSlotTransitionUnplayed()
	{
		SlotTransitionUnplayed = true;
	}

	public void SetDaySmallTransitionUnplayed()
	{
		SlotTransitionUnplayed = true;
		DaySmallTransitionUnplayed = true;
	}

	public bool GetSlotTransitionUnplayed()
	{
		if (!SlotTransitionUnplayed)
		{
			return false;
		}
		SlotTransitionUnplayed = false;
		return true;
	}

	public void ClearDaySmallTransitionUnplayed()
	{
		DaySmallTransitionUnplayed = false;
	}

	public void ClearSlotTransitionUnplayed()
	{
		SlotTransitionUnplayed = false;
		DaySmallTransitionUnplayed = false;
	}

	public bool ShouldPlaySlotTransition(ESolarSchoolTimeSlot from, ESolarSchoolTimeSlot to)
	{
		if (from == ESolarSchoolTimeSlot.Noon)
		{
			return to == ESolarSchoolTimeSlot.Dusk;
		}
		return false;
	}

	public ESolarSchoolTimeTransition GetDayTransitionType(int dayIndex)
	{
		if (IsLastDay(dayIndex))
		{
			return ESolarSchoolTimeTransition.None;
		}
		if (ShouldReturnDayStart(dayIndex + 1))
		{
			return ESolarSchoolTimeTransition.DayBig;
		}
		if (!IsDaySmallTransition(dayIndex))
		{
			return ESolarSchoolTimeTransition.DayMid;
		}
		return ESolarSchoolTimeTransition.DaySmall;
	}

	public bool TrySetPendingTargetDay(int targetDayIndex)
	{
		if (targetDayIndex <= TimeData.DayIndex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("dayIndex", TimeData.DayIndex);
			buffer[1] = ("targetDayIndex", targetDayIndex);
			instance.Error((ELogModule)352, (ELogAuthor)59, "[SolarSchool] 设置跳转日期失败：目标日必须晚于当前日", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ESolarSchoolStageStateType currentStateType = GetCurrentStateType();
		bool num = currentStateType == ESolarSchoolStageStateType.DayInProgress && TimeData.CurrentSlot == ESolarSchoolTimeSlot.Night;
		bool flag = (currentStateType == ESolarSchoolStageStateType.InstanceInProgress || currentStateType == ESolarSchoolStageStateType.ExamInProgress) && CurrentTaskState?.GetRunningTask() is SolarSchoolInstanceExploreTask solarSchoolInstanceExploreTask && solarSchoolInstanceExploreTask.IsEnding;
		if (!num && !flag)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("targetDayIndex", targetDayIndex);
			buffer2[1] = ("stateType", currentStateType);
			buffer2[2] = ("timeSlot", TimeData.CurrentSlot);
			instance2.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 设置跳转日期失败：只能在普通天夜晚或副本收尾阶段执行", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (PendingSkipTargetDayIndex > 0)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("pendingTargetDayIndex", PendingSkipTargetDayIndex);
			buffer3[1] = ("targetDayIndex", targetDayIndex);
			instance3.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 设置跳转日期失败：当天已经设置过目标日", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		int totalDay = TotalDay;
		if (totalDay <= 0 || targetDayIndex > totalDay)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
			buffer4[0] = ("dayIndex", TimeData.DayIndex);
			buffer4[1] = ("targetDayIndex", targetDayIndex);
			buffer4[2] = ("totalDay", totalDay);
			instance4.Error((ELogModule)352, (ELogAuthor)59, "[SolarSchool] 设置跳转日期失败：目标日超过总天数", (ReadOnlySpan<(string, object)>)buffer4);
			return false;
		}
		PendingSkipTargetDayIndex = targetDayIndex;
		Log instance5 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
		buffer5[0] = ("dayIndex", TimeData.DayIndex);
		buffer5[1] = ("targetDayIndex", targetDayIndex);
		instance5.Info((ELogModule)352, (ELogAuthor)59, "[SolarSchool] 已设置跳转目标日", (ReadOnlySpan<(string, object)>)buffer5);
		return true;
	}

	public int GetDayEndAdvanceDays()
	{
		if (PendingSkipTargetDayIndex > 0)
		{
			return PendingSkipTargetDayIndex - TimeData.DayIndex;
		}
		return 1;
	}

	public int GetDayEndTargetDayIndex()
	{
		if (PendingSkipTargetDayIndex > 0)
		{
			return PendingSkipTargetDayIndex;
		}
		return TimeData.DayIndex + 1;
	}

	public int ConsumeDayEndAdvanceDays()
	{
		int dayEndAdvanceDays = GetDayEndAdvanceDays();
		PendingSkipTargetDayIndex = 0;
		return dayEndAdvanceDays;
	}

	public List<SolarSchoolActionBase> SettleSkippedDay(int dayIndex)
	{
		TimeData.SetSkippedDayEnd(dayIndex);
		SummaryRecordData.EnsureCurrentMonthStarted(dayIndex);
		if (SolarSchoolUtils.GetDate(dayIndex).DayOfWeek == DayOfWeek.Monday)
		{
			int mondayDayIndex = TimeData.GetMondayDayIndex(GetDayEndTargetDayIndex());
			bool refreshShop = dayIndex == mondayDayIndex;
			ResetScheduleForWeek(dayIndex, refreshShop);
		}
		ScheduleData.RecordSkippedDay(dayIndex);
		List<SolarSchoolActionBase> result = SolarSchoolSpecialBehaviorCenter.Instance.SettleDeadlineFailures(dayIndex);
		SummaryRecordData.TrySettleMonth(dayIndex);
		AdvanceBuffDays();
		return result;
	}

	private bool IsDaySmallTransition(int dayIndex)
	{
		if (ScheduleData.IsSlotScheduled(SolarSchoolUtils.GetWeekday(dayIndex), ESolarSchoolTimeSlot.Dusk))
		{
			return ScheduleData.IsSlotScheduled(SolarSchoolUtils.GetWeekday(dayIndex + 1), ESolarSchoolTimeSlot.Day);
		}
		return false;
	}

	public bool IsFunctionUnlocked(ESolarSchoolFunction function)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		foreach (SolarSchoolFunction function2 in SolarSchoolConfig.Instance.GetFunctionList(ActivityId))
		{
			SolarSchoolFunction current = function2;
			if (current.FunctionType == (int)function)
			{
				return current.UnlockConditionGroupId == 0 || ActivityConditionCenter.Instance.CheckGroup(current.UnlockConditionGroupId);
			}
		}
		return true;
	}

	public List<int> GetLocationBehaviors(int locationId)
	{
		return CollectPanelBehaviors(locationId, 0);
	}

	public List<int> GetRoleBehaviors(int roleId)
	{
		return CollectPanelBehaviors(0, roleId);
	}

	private List<int> CollectPanelBehaviors(int locationId, int roleId)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		if (locationId == 0 && roleId == 0)
		{
			return list;
		}
		if (InstanceType != ESolarSchoolInstanceType.Normal)
		{
			return list;
		}
		IReadOnlyList<SolarSchoolBehavior> behaviorListByActivityId = SolarSchoolConfig.Instance.GetBehaviorListByActivityId(ActivityId);
		if (behaviorListByActivityId == null)
		{
			return list;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (SolarSchoolBehavior item in behaviorListByActivityId)
		{
			SolarSchoolBehavior current = item;
			if (current.BehaviorType == 3 && current.Location == locationId && current.RoleId == roleId && MatchCurrentSlot(current) && hashSet.Add(current.BehaviorId) && IsBehaviorUnlocked(current.BehaviorId))
			{
				list.Add(current.BehaviorId);
			}
		}
		list.Sort();
		return list;
	}

	private bool MatchCurrentSlot(SolarSchoolBehavior row)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!IsActionSlot(TimeData.CurrentSlot))
		{
			return false;
		}
		return SolarSchoolUtils.CanPlaceInSlot(row, TimeData.CurrentSlot);
	}

	public ESolarSchoolTimeSlot GetBehaviorOccupySlot(Nullable row)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (!row.HasValue)
		{
			return ESolarSchoolTimeSlot.None;
		}
		if (!SolarSchoolUtils.CanPlaceInSlot(row.Value, TimeData.CurrentSlot))
		{
			return ESolarSchoolTimeSlot.None;
		}
		return TimeData.CurrentSlot;
	}

	private void BuildWorldData(int dayIndex)
	{
		ResetWorldData();
		CalendarRow = SolarSchoolConfig.Instance.GetCalendarDay(ActivityId, dayIndex);
		SetInstance();
		MapData.ClearLocationsDaily();
		QuestData.ClearDaily();
		MapData.FillLocationOptions(ActivityId, InstanceId);
	}

	private void ResetWorldData()
	{
		CalendarRow = null;
		InstanceId = 0;
		InstanceType = ESolarSchoolInstanceType.Normal;
		FestivalName = string.Empty;
	}

	private void SetInstance()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Nullable calendarRow = CalendarRow;
		int num;
		if (!calendarRow.HasValue)
		{
			num = 0;
		}
		else
		{
			SolarSchoolCalendar valueOrDefault = calendarRow.GetValueOrDefault();
			num = valueOrDefault.InstanceId;
		}
		int num2 = num;
		if (num2 == 0)
		{
			num2 = 1;
		}
		Nullable instance = SolarSchoolConfig.Instance.GetInstance(ActivityId, num2);
		InstanceId = num2;
		int instanceType;
		SolarSchoolInstance val;
		if (!instance.HasValue)
		{
			instanceType = 0;
		}
		else
		{
			val = instance.Value;
			instanceType = val.InstanceType;
		}
		InstanceType = (ESolarSchoolInstanceType)instanceType;
		object obj;
		if (!instance.HasValue)
		{
			obj = null;
		}
		else
		{
			val = instance.GetValueOrDefault();
			obj = val.FestivalName;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		FestivalName = (string)obj;
	}

	private void GetSpanBehaviorId(int dayIndex, out int dayBehaviorId, out int duskBehaviorId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		dayBehaviorId = 0;
		duskBehaviorId = 0;
		int num = int.MinValue;
		int num2 = int.MinValue;
		IReadOnlyList<SolarSchoolSpan> spanList = SolarSchoolConfig.Instance.GetSpanList(ActivityId);
		if (spanList == null)
		{
			return;
		}
		foreach (SolarSchoolSpan item in spanList)
		{
			SolarSchoolSpan current = item;
			if (dayIndex < current.StartDayIndex || dayIndex > current.EndDayIndex || current.ModifierType != "AutoPlaceBehavior")
			{
				continue;
			}
			int num3 = ReadSpanBehaviorId(current);
			if (num3 == 0)
			{
				continue;
			}
			Nullable currentLevelRow = PlayerData.GetCurrentLevelRow(num3);
			if (!currentLevelRow.HasValue)
			{
				continue;
			}
			ESolarSchoolTimeSlot[] availableSlots = SolarSchoolUtils.GetAvailableSlots(currentLevelRow.Value);
			if (availableSlots.Length != 1)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("behaviorId", num3);
				buffer[1] = ("slotCount", availableSlots.Length);
				instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] Span 自动置入行为的 AvailableTimeSlot 必须且只能配一个时段，已跳过", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			ESolarSchoolTimeSlot eSolarSchoolTimeSlot = availableSlots[0];
			if (eSolarSchoolTimeSlot == ESolarSchoolTimeSlot.Day && current.Priority > num)
			{
				dayBehaviorId = num3;
				num = current.Priority;
			}
			else if (eSolarSchoolTimeSlot == ESolarSchoolTimeSlot.Dusk && current.Priority > num2)
			{
				duskBehaviorId = num3;
				num2 = current.Priority;
			}
		}
	}

	private int ReadSpanBehaviorId(SolarSchoolSpan span)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < span.ModifierParamsLength; i++)
		{
			Nullable val = span.ModifierParams(i);
			if (!val.HasValue)
			{
				continue;
			}
			DicStringString value = val.Value;
			if (value.Key == "BehaviorId")
			{
				value = val.Value;
				if (!int.TryParse(value.Value, out var result))
				{
					return 0;
				}
				return result;
			}
		}
		return 0;
	}

	private void RecomputeInstanceDistribution(int activityId, int instanceId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		MapData.ClearAllLocationRoles();
		foreach (SolarSchoolLocation location in SolarSchoolConfig.Instance.GetLocationList(activityId, instanceId))
		{
			SolarSchoolLocation current = location;
			int[] roleIdsArray = current.GetRoleIdsArray();
			if (roleIdsArray.Length != 0)
			{
				if (roleIdsArray.Length > 1)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("instanceId", instanceId);
					buffer[1] = ("locationId", current.Id);
					buffer[2] = ("roleCount", roleIdsArray.Length);
					instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 副本地点配了多个角色，只取首个", (ReadOnlySpan<(string, object)>)buffer);
				}
				MapData.SetLocationRole(current.Id, roleIdsArray[0], isResident: true);
			}
		}
	}

	private void RecomputeTodayDistribution(int activityId, int datOfWeek)
	{
		MapData.ClearAllLocationRoles();
		IReadOnlyList<SolarSchoolRoleSchedule> roleScheduleList = SolarSchoolConfig.Instance.GetRoleScheduleList(activityId);
		if (roleScheduleList == null)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
		CollectTodaySchedule(roleScheduleList, datOfWeek, dictionary, dictionary2);
		HashSet<int> usedRoleIds = new HashSet<int>();
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			MapData.SetLocationRole(item.Key, item.Value, isResident: true);
			usedRoleIds.Add(item.Value);
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, List<int>> item2 in dictionary2)
		{
			if (!dictionary.ContainsKey(item2.Key))
			{
				list.Add(item2.Key);
			}
		}
		Shuffle(list);
		foreach (int item3 in list)
		{
			List<int> list2 = dictionary2[item3];
			list2.RemoveAll((int roleId) => usedRoleIds.Contains(roleId));
			if (list2.Count != 0)
			{
				int num = list2[GetRandomIndex(list2.Count)];
				usedRoleIds.Add(num);
				MapData.SetLocationRole(item3, num, isResident: false);
			}
		}
	}

	private void CollectTodaySchedule(IReadOnlyList<SolarSchoolRoleSchedule> list, int datOfWeek, Dictionary<int, int> residentPlan, Dictionary<int, List<int>> randomPool)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		foreach (SolarSchoolRoleSchedule item in list)
		{
			SolarSchoolRoleSchedule current = item;
			if (!FriendData.IsRoleUnlocked(current.RoleId))
			{
				continue;
			}
			int[] weekdayRule = GetWeekdayRule(current, datOfWeek);
			if (weekdayRule.Length == 0)
			{
				continue;
			}
			if (weekdayRule.Length < 2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("roleId", current.RoleId);
				buffer[1] = ("weekday", datOfWeek);
				instance.Warn((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 角色行程当天列只有 type 没配地点，忽略", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			int num = weekdayRule[0];
			switch (num)
			{
			case 0:
			{
				if (weekdayRule.Length > 2)
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("roleId", current.RoleId);
					buffer3[1] = ("weekday", datOfWeek);
					instance3.Warn((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 固定角色一天配了多个地点，取首个", (ReadOnlySpan<(string, object)>)buffer3);
				}
				int num2 = weekdayRule[1];
				if (residentPlan.TryGetValue(num2, out var value2))
				{
					Log instance4 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
					buffer4[0] = ("locationId", num2);
					buffer4[1] = ("keepRole", value2);
					buffer4[2] = ("dropRole", current.RoleId);
					instance4.Warn((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 同地点同日配了多个固定角色，取首行", (ReadOnlySpan<(string, object)>)buffer4);
				}
				else
				{
					residentPlan[num2] = current.RoleId;
				}
				break;
			}
			case 1:
			{
				for (int i = 1; i < weekdayRule.Length; i++)
				{
					int key = weekdayRule[i];
					if (!randomPool.TryGetValue(key, out List<int> value))
					{
						value = (randomPool[key] = new List<int>());
					}
					value.Add(current.RoleId);
				}
				break;
			}
			default:
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("roleId", current.RoleId);
				buffer2[1] = ("weekday", datOfWeek);
				buffer2[2] = ("type", num);
				instance2.Warn((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 角色行程当天列 type 非法", (ReadOnlySpan<(string, object)>)buffer2);
				break;
			}
			}
		}
	}

	private void Shuffle(List<int> values)
	{
		for (int num = values.Count - 1; num > 0; num--)
		{
			int randomIndex = GetRandomIndex(num + 1);
			int index = num;
			int index2 = randomIndex;
			int value = values[randomIndex];
			int value2 = values[num];
			values[index] = value;
			values[index2] = value2;
		}
	}

	private int[] GetWeekdayRule(SolarSchoolRoleSchedule row, int dayOfWeek)
	{
		return dayOfWeek switch
		{
			1 => row.GetMondayArray(), 
			2 => row.GetTuesdayArray(), 
			3 => row.GetWednesdayArray(), 
			4 => row.GetThursdayArray(), 
			5 => row.GetFridayArray(), 
			6 => row.GetSaturdayArray(), 
			7 => row.GetSundayArray(), 
			_ => Array.Empty<int>(), 
		};
	}

	private int GetRandomIndex(int count)
	{
		if (count > 1)
		{
			return RandomSystem.GetRandomInteger() % count;
		}
		return 0;
	}

	public void SetDateHiddenByEnding(bool hidden)
	{
		IsDateHiddenByEnding = hidden;
		RootViewModel?.RefreshDateVisible?.Invoke();
	}

	public void CaptureEndingSnapshot()
	{
		EndingSnapshot = new SolarSchoolEndingSnapshot(this);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("dayIndex", TimeData.DayIndex);
		buffer[1] = ("totalDay", TotalDay);
		instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 已定格结局快照", (ReadOnlySpan<(string, object)>)buffer);
	}

	public int GetConditionAttr(ESolarSchoolSecondAttr attr)
	{
		return EndingSnapshot?.GetAttr(attr) ?? PlayerData.GetAttr(attr);
	}

	public int GetConditionInfluenceLevel(ESolarSchoolInfluence influence)
	{
		return EndingSnapshot?.GetInfluenceLevel(influence) ?? PlayerData.GetInfluenceLevel(influence);
	}

	public int GetConditionExamScore(int examId)
	{
		return EndingSnapshot?.GetExamScore(examId) ?? PlayerData.GetExamScore(examId);
	}

	public bool IsConditionRoleUnlocked(int roleId)
	{
		return EndingSnapshot?.IsRoleUnlocked(roleId) ?? FriendData.IsRoleUnlocked(roleId);
	}

	public int GetConditionFavorLevel(int roleId)
	{
		return EndingSnapshot?.GetFavorLevel(roleId) ?? FriendData.GetFavorLevel(roleId);
	}

	public bool IsConditionFavorValueFull(int roleId)
	{
		return EndingSnapshot?.IsFavorValueFull(roleId) ?? FriendData.IsFavorValueFull(roleId);
	}

	public int GetConditionGiftReceivedCount(int roleId)
	{
		return EndingSnapshot?.GetGiftReceivedCount(roleId) ?? FriendData.GetGiftReceivedCount(roleId);
	}

	public int GetConditionCycleCount()
	{
		return EndingSnapshot?.CycleCount ?? CycleCount;
	}

	public void ResetEndingRuntime()
	{
		SelectedEndingIdList.Clear();
		EndingVisualNovelTime = null;
		EndingSnapshot = null;
		SetDateHiddenByEnding(hidden: false);
	}

	public bool TrySetEndingVisualNovelTime(VisualNovelDate date)
	{
		if (GetCurrentStateType() != ESolarSchoolStageStateType.Ending)
		{
			return false;
		}
		EndingVisualNovelTime = date;
		return true;
	}

	public void ClearEndingVisualNovelTime()
	{
		EndingVisualNovelTime = null;
		SetDateHiddenByEnding(hidden: false);
	}

	public void SelectEnding(int endingId)
	{
		if (!SelectedEndingIdList.Contains(endingId))
		{
			SelectedEndingIdList.Add(endingId);
		}
	}

	public void EnterEndingDay()
	{
		if (!IsAfterLastDay)
		{
			int totalDay = TotalDay;
			if (totalDay <= 0)
			{
				Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 进入结局日失败：总天数读取失败，检查 SolarSchoolParam 的 TotalDays 配置", new ReadOnlySpan<(string, object)>(("activityId", (object)ActivityId)));
				return;
			}
			TimeData.SetEndingDayIndex(totalDay + 1);
			CaptureWeekSnapshot((SolarSchoolSaveReason)1);
		}
	}

	public bool InitGame(int activityId)
	{
		return InitGameInternal(activityId, 0, null);
	}

	public bool LoadGame(int activityId, int slotId, SolarSchoolSavePb save)
	{
		if (!IsSaveValid(activityId, save, "读档"))
		{
			return false;
		}
		return InitGameInternal(activityId, slotId, save);
	}

	private bool IsSaveValid(int activityId, SolarSchoolSavePb? save, string operation)
	{
		if (((save != null) ? save.Game : null) == null)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)59, "[SolarSchool] " + operation + "失败：存档为空", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return false;
		}
		if (save.ActivityId != activityId)
		{
			Log instance = Log.Instance;
			string text = "[SolarSchool] " + operation + "失败：存档活动不匹配";
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("activityId", activityId);
			buffer[1] = ("saveActivityId", save.ActivityId);
			instance.Error((ELogModule)352, (ELogAuthor)59, text, (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}

	private void DisableGameplayNiagaraComputeShaders()
	{
		if (!GameplayNiagaraComputeShadersOverridden)
		{
			GameSettingsDeviceRender.Instance.TemporarySetIntCVar("fx.NiagaraAllowComputeShaders", 0);
			GameplayNiagaraComputeShadersOverridden = true;
			Log.Instance.Info((ELogModule)352, (ELogAuthor)84, "[SolarSchool][NiagaraWorkaround] 活动内禁用 Niagara ComputeShaders", new ReadOnlySpan<(string, object)>(("value", (object)UKismetSystemLibrary.GetConsoleVariableIntValue("fx.NiagaraAllowComputeShaders"))));
		}
	}

	private void RestoreGameplayNiagaraComputeShaders()
	{
		if (GameplayNiagaraComputeShadersOverridden)
		{
			GameSettingsDeviceRender.Instance.TemporaryResetIntCVar("fx.NiagaraAllowComputeShaders");
			GameplayNiagaraComputeShadersOverridden = false;
			Log.Instance.Info((ELogModule)352, (ELogAuthor)84, "[SolarSchool][NiagaraWorkaround] 恢复 Niagara ComputeShaders 原值", new ReadOnlySpan<(string, object)>(("value", (object)UKismetSystemLibrary.GetConsoleVariableIntValue("fx.NiagaraAllowComputeShaders"))));
		}
	}

	protected override bool OnClear()
	{
		RestoreGameplayNiagaraComputeShaders();
		return ((ModelBase)this).OnClear();
	}

	private bool InitGameInternal(int activityId, int slotId, SolarSchoolSavePb? save, int cycleCount = 1, IReadOnlyList<(int ItemId, int Count)>? inheritItems = null, int traceId = 0)
	{
		if (InGamePlay)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "SolarSchool 进入游戏失败：游戏已经开始", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		SolarSchoolController.Instance.ResetBatchSync();
		InGamePlay = true;
		ActivityId = activityId;
		RecordDataSet.Clear();
		TimeData = new SolarSchoolTimeData();
		PlayerData = new SolarSchoolPlayerData();
		FriendData = new SolarSchoolFriendData();
		QuestData = new SolarSchoolQuestData();
		InventoryData = new SolarSchoolInventoryData();
		ScheduleData = new SolarSchoolScheduleData();
		BonusData = new SolarSchoolBonusData();
		ShopData = new SolarSchoolShopData();
		AvgParamData = new SolarSchoolAvgParamData();
		PrizeDrawingData = new SolarSchoolPrizeDrawingData();
		SummaryRecordData = new SolarSchoolSummaryRecordData();
		MapData = new SolarSchoolMapData();
		ScratchTicketData = new SolarSchoolScratchTicketRoundData();
		foreach (SolarSchoolRecordBase item in RecordDataSet)
		{
			item.Init(activityId);
		}
		TimeData.Reset();
		AvgParamData.Reset();
		PlayerData.InitAttr();
		MapData.InitLocations(activityId);
		FriendData.InitRoles();
		if (save != null)
		{
			CurrentLocalRecord = SolarSchoolUtils.LoadLocalSlot(activityId, slotId);
			WeekSnapshotLocalRecord = SolarSchoolUtils.CloneLocalSlot(CurrentLocalRecord);
			SolarSchoolSavePreviewPb preview = save.Preview;
			CycleCount = ((preview == null) ? 1 : preview.CycleCount);
			TraceId = save.TraceId;
			LoadRecord(save.Game);
			RestoreRuntimeAfterLoad();
			if (!IsAfterLastDay)
			{
				SummaryRecordData.EnsureCurrentMonthStarted(TimeData.DayIndex);
			}
			CurWeekSnapshot = save;
		}
		else
		{
			CurrentLocalRecord = new SolarSchoolSlotLocalData();
			WeekSnapshotLocalRecord = new SolarSchoolSlotLocalData();
			CycleCount = cycleCount;
			TraceId = ((traceId > 0) ? traceId : CreateTraceId());
			InheritItemsFromLastCycle(inheritItems);
			ScheduleData.SaveWeekInstanceIds(TimeData.CurrentMondayDayIndex);
			SolarSchoolQuestCenter.Instance.InitQuest(activityId);
			SolarSchoolSpecialBehaviorCenter.Instance.Init(activityId);
			ShopData.Refresh(ActivityId, TimeData.GetCurrentWeek());
			SummaryRecordData.EnsureCurrentMonthStarted(TimeData.DayIndex);
			CaptureWeekSnapshot((SolarSchoolSaveReason)2, uploadAutoSave: true, (bool _) =>
			{
				EnterGameStartAfterNewCycleSaved();
			});
		}
		MapData.WatchLocationsUnlock();
		PlayerData.WatchBehaviorsUnlock(activityId);
		InitTimerSystem();
		InitStateMachine();
		EventSystem.Instance.Add(EEventName.ClearSceneBegin, (Action)OnClearSceneBegin);
		EventSystem.Instance.Add(EEventName.OnEnterOnlineWorld, (Action)OnEnterOnlineWorld);
		DisableGameplayNiagaraComputeShaders();
		if (save != null)
		{
			ChangeState(ESolarSchoolStageStateType.GameStart);
		}
		return true;
	}

	private void EnterGameStartAfterNewCycleSaved()
	{
		if (InGamePlay && GetCurrentStateType() == ESolarSchoolStageStateType.None)
		{
			SolarSchoolModel.Instance.OpenLoadingView();
			ChangeState(ESolarSchoolStageStateType.GameStart);
		}
	}

	[AsyncStateMachine(typeof(_003CStartNextCycleAsync_003Ed__192))]
	public UniTask<bool> StartNextCycleAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartNextCycleAsync_003Ed__192 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartNextCycleAsync_003Ed__192>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<(int ItemId, int Count)> CollectInheritItems()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		List<(int, int)> list = new List<(int, int)>();
		foreach (KeyValuePair<int, SolarSchoolItemData> item2 in InventoryData.Items)
		{
			Nullable item = SolarSchoolConfig.Instance.GetItem(item2.Key);
			if (item.HasValue)
			{
				SolarSchoolItem value = item.Value;
				if (value.ItemType == 2)
				{
					list.Add((item2.Key, item2.Value.Count));
				}
			}
		}
		return list;
	}

	private void InheritItemsFromLastCycle(IReadOnlyList<(int ItemId, int Count)>? inheritItems)
	{
		if (inheritItems == null || inheritItems.Count == 0)
		{
			return;
		}
		foreach (var (itemId, count) in inheritItems)
		{
			InventoryData.AddInheritedItem(itemId, count);
		}
		RebuildSpecialItemBonuses();
	}

	internal void InitGameplayAudioState()
	{
		InitViewNameSet();
		RefreshGameplayAudioState();
		RefreshFilterState();
	}

	internal void ClearGameplayAudioState()
	{
		ViewNameSet.Clear();
		ViewAudioStates.Clear();
		if (CurrentFilterState != "none")
		{
			AudioSystem.Instance.SetState("solarschool_filter", "none", true);
		}
		SeasonAudioState = string.Empty;
		DaytimeAudioState = string.Empty;
		CurrentFilterState = string.Empty;
	}

	internal void AddGameplayAudioEvents()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolTimeChanged, (Action)RefreshGameplayAudioState);
		EventSystem.Instance.Add(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
		EventSystem.Instance.Add(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
	}

	internal void RemoveGameplayAudioEvents()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolTimeChanged, (Action)RefreshGameplayAudioState);
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
	}

	internal void PushGameplayAudioFilter()
	{
		GameplayAudioFilterHandle = AudioFilterController.Instance.PushGameplayFilterState("ui_only_ui", "SolarSchool");
	}

	internal void RemoveGameplayAudioFilter()
	{
		if (GameplayAudioFilterHandle != 0)
		{
			AudioFilterController.Instance.RemoveGameplayFilterState(GameplayAudioFilterHandle, "SolarSchool");
			GameplayAudioFilterHandle = 0;
		}
	}

	internal void PlayGameplayBgm()
	{
		GameplayBgmHandle = AudioSystem.Instance.PostEvent("play_solarschool_main");
	}

	internal void StopGameplayBgm()
	{
		if (GameplayBgmHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(GameplayBgmHandle, (EAudioActionType)0, (Nullable)null);
			GameplayBgmHandle = 0;
		}
	}

	private void RefreshGameplayAudioState()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Nullable timeSlot = SolarSchoolConfig.Instance.GetTimeSlot(TimeData.DisplaySlot);
		Nullable datePeriod = SolarSchoolConfig.Instance.GetDatePeriod(ActivityId, TimeData.DayIndex);
		object obj;
		if (!datePeriod.HasValue)
		{
			obj = null;
		}
		else
		{
			SolarSchoolDatePeriod valueOrDefault = datePeriod.GetValueOrDefault();
			obj = valueOrDefault.AudioState;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		string state = (string)obj;
		object obj2;
		if (!timeSlot.HasValue)
		{
			obj2 = null;
		}
		else
		{
			SolarSchoolTimeSlot valueOrDefault2 = timeSlot.GetValueOrDefault();
			obj2 = valueOrDefault2.AudioState;
		}
		if (obj2 == null)
		{
			obj2 = string.Empty;
		}
		string state2 = (string)obj2;
		SetAudioState("solarschool_season", state, ref SeasonAudioState);
		SetAudioState("solarschool_daytime", state2, ref DaytimeAudioState);
	}

	private void InitViewNameSet()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ViewNameSet.Clear();
		foreach (SolarSchoolViewInfo viewInfo in SolarSchoolConfig.Instance.GetViewInfoList(ActivityId))
		{
			SolarSchoolViewInfo current = viewInfo;
			ViewNameSet.Add(current.ViewName);
		}
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		string text = viewName.ToString();
		if (!ViewNameSet.Contains(text))
		{
			return;
		}
		SolarSchoolViewInfo value = SolarSchoolConfig.Instance.GetViewInfo(text).Value;
		if (!string.IsNullOrEmpty(value.AudioState))
		{
			UUIItem val = UiManager.Instance.GetView(viewId)?.GetRootItem();
			if (val != null)
			{
				int flattenHierarchyIndex = val.GetFlattenHierarchyIndex();
				ViewAudioStates[viewId] = new ViewAudioState(flattenHierarchyIndex, value.AudioState);
				RefreshFilterState();
			}
		}
	}

	private void OnCloseView(EUiViewName _, int viewId)
	{
		if (ViewAudioStates.Remove(viewId))
		{
			RefreshFilterState();
		}
	}

	private void RefreshFilterState()
	{
		string state = FindTopViewAudioState()?.AudioState ?? "none";
		SetAudioState("solarschool_filter", state, ref CurrentFilterState);
	}

	private ViewAudioState? FindTopViewAudioState()
	{
		ViewAudioState? result = null;
		foreach (ViewAudioState value in ViewAudioStates.Values)
		{
			if (!result.HasValue || value.Depth >= result.Value.Depth)
			{
				result = value;
			}
		}
		return result;
	}

	private static void SetAudioState(string group, string state, ref string currentState)
	{
		if (!string.IsNullOrEmpty(state) && !(currentState == state))
		{
			AudioSystem.Instance.SetState(group, state, true);
			currentState = state;
		}
	}

	public void BuildWorldDataByDayIndex(int dayIndex)
	{
		BuildWorldData(dayIndex);
		FriendData.FillTodayOptions(ActivityId, InstanceId);
		if (InstanceType == ESolarSchoolInstanceType.Normal)
		{
			RecomputeTodayDistribution(ActivityId, GetWeekday());
		}
		else
		{
			RecomputeInstanceDistribution(ActivityId, InstanceId);
		}
	}

	private void InitStateMachine()
	{
		StageFsm = new SolarSchoolStageFsm();
		StageFsm.Init();
	}

	public void ChangeState(ESolarSchoolStageStateType state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(StageFsm.ChangeState(state));
	}

	public UniTask ChangeStateAsync(ESolarSchoolStageStateType state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return StageFsm.ChangeState(state);
	}

	public ESolarSchoolStageStateType GetCurrentStateType()
	{
		if (StageFsm == null)
		{
			return ESolarSchoolStageStateType.None;
		}
		return StageFsm.GetCurrentStateType();
	}

	public void GameEnd()
	{
		RestoreGameplayNiagaraComputeShaders();
		if (!InGamePlay)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "SolarSchool 结束游戏失败：游戏未开始", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EventSystem.Instance.Remove(EEventName.ClearSceneBegin, (Action)OnClearSceneBegin);
		EventSystem.Instance.Remove(EEventName.OnEnterOnlineWorld, (Action)OnEnterOnlineWorld);
		SolarSchoolController.Instance.FlushBatchSync();
		SolarSchoolQuestCenter.Instance.EndQuest();
		SolarSchoolSpecialBehaviorCenter.Instance.End();
		PlayerData.UnwatchBehaviorsUnlock();
		ClearTimerSystem();
		PendingAttrRankUps.Clear();
		CheckingBehaviorUnlockIds.Clear();
		ClearData();
		ActivityConditionCenter.Instance.ClearIdlePools();
	}

	private void OnClearSceneBegin()
	{
		ForceExit("切场景清理");
	}

	private void OnEnterOnlineWorld()
	{
		ForceExit("进入联机");
	}

	private void ForceExit(string reason)
	{
		if (InGamePlay && GetCurrentStateType() != ESolarSchoolStageStateType.GameExit)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("reason", reason);
			buffer[1] = ("state", GetCurrentStateType());
			instance.Warn((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 强制退出局内", (ReadOnlySpan<(string, object)>)buffer);
			IsForceExiting = true;
			AbortCurrentStateTask();
			ChangeState(ESolarSchoolStageStateType.GameExit);
		}
	}

	private void ClearData()
	{
		InGamePlay = false;
		IsForceExiting = false;
		BehaviorFastForwardEnabled = false;
		ActivityId = 0;
		StageFsm = null;
		RecordDataSet.Clear();
		TimeData = null;
		PlayerData = null;
		FriendData = null;
		QuestData = null;
		InventoryData = null;
		BonusData = null;
		ShopData = null;
		AvgParamData = null;
		PrizeDrawingData = null;
		SummaryRecordData = null;
		ScheduleData = null;
		MapData.Clear();
		MapData = null;
		CurWeekSnapshot = null;
		CurrentLocalRecord = new SolarSchoolSlotLocalData();
		WeekSnapshotLocalRecord = new SolarSchoolSlotLocalData();
		LastResetMondayDayIndex = 0;
		PendingSkipTargetDayIndex = 0;
		NoScheduleTipMondayDayIndex = 0;
		CycleCount = 1;
		TraceId = 0;
		ResetEndingRuntime();
		ResetWorldData();
		ScratchTicketData.Clear();
		ScratchTicketData = null;
	}

	public bool ShouldShowShopEntryTip()
	{
		if (ShopData.ShouldShowEntryTip() && ShopData.IsShopOpen())
		{
			return InstanceType == ESolarSchoolInstanceType.Normal;
		}
		return false;
	}

	public bool TryOpenAvailableShop()
	{
		if (!ShopData.IsShopOpen())
		{
			return false;
		}
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolShopView);
		return true;
	}

	public List<SolarSchoolShopGoodsData> GetCurrentShopGoods()
	{
		if (!ShopData.IsShopOpen())
		{
			return new List<SolarSchoolShopGoodsData>();
		}
		return ShopData.GetVisibleGoodsList();
	}

	public bool BuyShopGoods(int shopId, int goodsId, int count)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (count <= 0 || !ShopData.IsShopOpen())
		{
			return false;
		}
		SolarSchoolShopGoodsData goods = ShopData.GetGoods(shopId, goodsId);
		if (goods == null)
		{
			return false;
		}
		long num = (long)goods.GetPrice() * (long)count;
		if (count > goods.GetRemainingCount() || num > PlayerData.GetAttr(ESolarSchoolSecondAttr.Money))
		{
			return false;
		}
		SolarSchoolInventoryData inventoryData = InventoryData;
		SolarSchoolShopGoods goods2 = goods.Goods;
		int itemId = goods2.ItemId;
		SolarSchoolItem item = goods.Item;
		if (!inventoryData.CanAddItem(itemId, count, item.StackLimit))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchoolItem99");
			return false;
		}
		goods.AddBoughtCount(count);
		SolarSchoolController.Instance.EnqueueShopBuy(goods.ShopId, goodsId, count);
		PlayerData.AddAttr(ESolarSchoolSecondAttr.Money, -(int)num);
		goods2 = goods.Goods;
		AddItem(goods2.ItemId, count);
		SummaryRecordData.RecordManualPurchase();
		EventSystem.Instance.Emit(EEventName.SolarSchoolShopPurchaseChanged);
		return true;
	}

	public int GetAutoPlacedBehaviorId(int dayIndex, ESolarSchoolTimeSlot slot)
	{
		GetSpanBehaviorId(dayIndex, out var dayBehaviorId, out var duskBehaviorId);
		return slot switch
		{
			ESolarSchoolTimeSlot.Day => dayBehaviorId, 
			ESolarSchoolTimeSlot.Dusk => duskBehaviorId, 
			_ => 0, 
		};
	}

	public void ResetScheduleOnWeekStart(bool uploadAutoSave = true)
	{
		if (TimeData.DayOfWeek == DayOfWeek.Monday)
		{
			int currentMondayDayIndex = TimeData.CurrentMondayDayIndex;
			if (ResetScheduleForWeek(currentMondayDayIndex, refreshShop: true))
			{
				CaptureWeekSnapshot((SolarSchoolSaveReason)1, uploadAutoSave);
			}
		}
	}

	private bool ResetScheduleForWeek(int mondayDayIndex, bool refreshShop)
	{
		if (LastResetMondayDayIndex == mondayDayIndex)
		{
			Log.Instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 本周已Reset过，跳过周一Reset", new ReadOnlySpan<(string, object)>(("mondayDayIndex", (object)mondayDayIndex)));
			return false;
		}
		LastResetMondayDayIndex = mondayDayIndex;
		ScheduleData.SaveDataForHistory();
		ScheduleData.Clear();
		ScheduleData.SaveWeekInstanceIds(mondayDayIndex);
		SetScheduleFromSpan(mondayDayIndex);
		if (refreshShop)
		{
			ShopData.Refresh(ActivityId, TimeData.GetWeek(mondayDayIndex));
		}
		SettleWeeklyBuffRewards(mondayDayIndex);
		Log.Instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 周一排期视图重排（已预填低级课）", default(ReadOnlySpan<(string, object)>));
		return true;
	}

	private void SettleWeeklyBuffRewards(int mondayDayIndex)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerData.IsWeeklyRewardSettled(mondayDayIndex))
		{
			return;
		}
		foreach (int activeBuffId in PlayerData.GetActiveBuffIds())
		{
			Nullable buff = SolarSchoolConfig.Instance.GetBuff(activeBuffId);
			if (!buff.HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("dayIndex", mondayDayIndex);
				buffer[1] = ("buffId", activeBuffId);
				instance.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 周 Buff 奖励结算时找不到 Buff 配置", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			SolarSchoolBuff value = buff.Value;
			int weeklyRewardId = value.WeeklyRewardId;
			if (weeklyRewardId != 0)
			{
				string error;
				if (weeklyRewardId < 0)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
					buffer2[0] = ("dayIndex", mondayDayIndex);
					buffer2[1] = ("buffId", activeBuffId);
					buffer2[2] = ("weeklyRewardId", weeklyRewardId);
					buffer2[3] = ("error", "WeeklyRewardId 必须大于等于 0");
					instance2.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 周 Buff 奖励组配置非法", (ReadOnlySpan<(string, object)>)buffer2);
				}
				else if (!SolarSchoolRewardCenter.Instance.TryGiveWeeklyReward(weeklyRewardId, out error))
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
					buffer3[0] = ("dayIndex", mondayDayIndex);
					buffer3[1] = ("buffId", activeBuffId);
					buffer3[2] = ("weeklyRewardId", weeklyRewardId);
					buffer3[3] = ("error", error);
					instance3.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 周 Buff 奖励发放失败", (ReadOnlySpan<(string, object)>)buffer3);
				}
			}
		}
		PlayerData.MarkWeeklyRewardSettled(mondayDayIndex);
	}

	private void SetScheduleFromSpan(int mondayDayIndex)
	{
		for (int i = 1; i <= 5; i++)
		{
			int dayIndex = mondayDayIndex + (i - 1);
			GetSpanBehaviorId(dayIndex, out var dayBehaviorId, out var duskBehaviorId);
			if (dayBehaviorId != 0)
			{
				ScheduleData.PrefillBehavior(i, ESolarSchoolTimeSlot.Day, dayBehaviorId);
			}
			if (duskBehaviorId != 0)
			{
				ScheduleData.PrefillBehavior(i, ESolarSchoolTimeSlot.Dusk, duskBehaviorId);
			}
		}
	}

	private int GetWeekday()
	{
		return TimeData.CurrentWeekday;
	}

	public bool IsBehaviorUnlocked(int behaviorId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckingBehaviorUnlockIds.Add(behaviorId))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 行为解锁条件存在循环依赖", new ReadOnlySpan<(string, object)>(("behaviorId", (object)behaviorId)));
			return false;
		}
		try
		{
			Nullable currentLevelRow = PlayerData.GetCurrentLevelRow(behaviorId);
			if (!currentLevelRow.HasValue)
			{
				return false;
			}
			SolarSchoolBehavior value = currentLevelRow.Value;
			int showConditionGroupId = value.ShowConditionGroupId;
			return showConditionGroupId == 0 || ActivityConditionCenter.Instance.CheckGroup(showConditionGroupId);
		}
		finally
		{
			CheckingBehaviorUnlockIds.Remove(behaviorId);
		}
	}

	public bool CanExecuteBehavior(int behaviorId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentLevelRow = PlayerData.GetCurrentLevelRow(behaviorId);
		if (!currentLevelRow.HasValue)
		{
			return false;
		}
		SolarSchoolBehavior value = currentLevelRow.Value;
		int executeConditionGroupId = value.ExecuteConditionGroupId;
		if (executeConditionGroupId != 0)
		{
			return ActivityConditionCenter.Instance.CheckGroup(executeConditionGroupId);
		}
		return true;
	}

	public int GetBehaviorFatigueDelta(int behaviorId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentLevelRow = PlayerData.GetCurrentLevelRow(behaviorId);
		if (!currentLevelRow.HasValue)
		{
			return 0;
		}
		foreach (var (eSolarSchoolSecondAttr, result) in GetBehaviorSuccessAttrDeltas(currentLevelRow.Value))
		{
			if (eSolarSchoolSecondAttr == ESolarSchoolSecondAttr.Fatigue)
			{
				return result;
			}
		}
		return 0;
	}

	public int GetFatigueAfterBehavior(int behaviorId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		int num = PlayerData.GetAttr(ESolarSchoolSecondAttr.Fatigue) + GetBehaviorFatigueDelta(behaviorId);
		Nullable attrConfig = GetAttrConfig(ESolarSchoolSecondAttr.Fatigue);
		if (attrConfig.HasValue)
		{
			SolarSchoolAttr value = attrConfig.Value;
			int minValue = value.MinValue;
			value = attrConfig.Value;
			return Math.Clamp(num, minValue, value.MaxValue);
		}
		return num;
	}

	public bool IsBehaviorFatigueOverflow(int behaviorId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentLevelRow = PlayerData.GetCurrentLevelRow(behaviorId);
		Nullable attrConfig = GetAttrConfig(ESolarSchoolSecondAttr.Fatigue);
		if (!currentLevelRow.HasValue || !attrConfig.HasValue)
		{
			return false;
		}
		int num = PlayerData.GetAttr(ESolarSchoolSecondAttr.Fatigue) + GetBehaviorFatigueDelta(behaviorId);
		SolarSchoolAttr value = attrConfig.Value;
		return num > value.MaxValue;
	}

	public List<int> GetScheduleAvailableBehaviorsByCategory(ESolarSchoolBehaviorCategory category)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (category == ESolarSchoolBehaviorCategory.Special)
		{
			return SolarSchoolSpecialBehaviorCenter.Instance.GetSchedulableBehaviorIds();
		}
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		IReadOnlyList<SolarSchoolBehavior> behaviorListByActivityId = SolarSchoolConfig.Instance.GetBehaviorListByActivityId(ActivityId);
		if (behaviorListByActivityId == null)
		{
			return list;
		}
		foreach (SolarSchoolBehavior item in behaviorListByActivityId)
		{
			SolarSchoolBehavior current = item;
			if (current.IsWorkDay && current.Category == (int)category && current.BehaviorType == 3 && IsBehaviorUnlocked(current.BehaviorId))
			{
				if (!SolarSchoolUtils.CanPlaceInSlot(current, ESolarSchoolTimeSlot.Day) && !SolarSchoolUtils.CanPlaceInSlot(current, ESolarSchoolTimeSlot.Dusk))
				{
					Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 可排期行为的 AvailableTimeSlot 必须包含白天或放学后，已跳过", new ReadOnlySpan<(string, object)>(("behaviorId", (object)current.BehaviorId)));
				}
				else if (hashSet.Add(current.BehaviorId))
				{
					list.Add(current.BehaviorId);
				}
			}
		}
		list.Sort();
		return list;
	}

	public void SaveScheduleTempData(SolarSchoolScheduleBoard tempData)
	{
		ScheduleData.ApplyDraft(tempData);
		Log.Instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 保存排期草稿", default(ReadOnlySpan<(string, object)>));
	}

	public bool IsCurrentStageState(object state)
	{
		if (StageFsm != null)
		{
			return StageFsm.GetCurrentState() == state;
		}
		return false;
	}

	public void OnClickGoOut()
	{
		SolarSchoolInProgressStateBase currentInProgressState = CurrentInProgressState;
		if (currentInProgressState == null)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前状态不支持【外出】", default(ReadOnlySpan<(string, object)>));
		}
		else if (!ShouldRemindSchedule() || !TryShowNoScheduleConfirm(currentInProgressState.OnClickGoOut))
		{
			currentInProgressState.OnClickGoOut();
		}
	}

	public void TryOpenScheduleView()
	{
		if (InstanceType != ESolarSchoolInstanceType.Normal)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_Schedule_WeekendForbid");
		}
		else if (TimeData.IsWeekend())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_Schedule_WeekendForbid_2");
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolScheduleView);
		}
	}

	public bool ShouldRemindSchedule()
	{
		if (IsFunctionUnlocked(ESolarSchoolFunction.Schedule) && CanUseSchedule && NoScheduleTipMondayDayIndex != TimeData.CurrentMondayDayIndex)
		{
			ConfirmBoxModel instance = ConfirmBoxModel.Instance;
			if (instance == null || !instance.NotShowAgainSet.Contains(EConfirmBoxConfigId.SolarSchoolNoScheduleGoOutConfirm))
			{
				return !ScheduleData.HasPlayerScheduledBehavior();
			}
		}
		return false;
	}

	private bool TryShowNoScheduleConfirm(Action onConfirm)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SolarSchoolNoScheduleGoOutConfirm);
		confirmBoxDataNew.FunctionMap[2] = onConfirm;
		if (ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew))
		{
			NoScheduleTipMondayDayIndex = TimeData.CurrentMondayDayIndex;
			return true;
		}
		Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 未排程外出确认框弹出失败，直接外出，检查 ConfirmBox 配表", new ReadOnlySpan<(string, object)>(("configId", (object)596)));
		return false;
	}

	public void OnClickMapLocation(int locationId)
	{
		SolarSchoolInProgressStateBase currentInProgressState = CurrentInProgressState;
		if (currentInProgressState == null)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前状态不支持点地图地点", new ReadOnlySpan<(string, object)>(("locationId", (object)locationId)));
		}
		else
		{
			currentInProgressState.OnClickMapLocation(locationId);
		}
	}

	public void PlayerChooseOption(int locationId, int optionId)
	{
		SolarSchoolInProgressStateBase currentInProgressState = CurrentInProgressState;
		if (currentInProgressState == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("locationId", locationId);
			buffer[1] = ("optionId", optionId);
			instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前状态不支持选地点选项", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			currentInProgressState.OnPlayerChooseOption(locationId, optionId);
		}
	}

	public void PlayerChooseRoleOption(int roleId, int optionId)
	{
		SolarSchoolInProgressStateBase currentInProgressState = CurrentInProgressState;
		if (currentInProgressState == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("roleId", roleId);
			buffer[1] = ("optionId", optionId);
			instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前状态不支持选角色选项", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			currentInProgressState.OnPlayerChooseRoleOption(roleId, optionId);
		}
	}

	public void PlayerChooseBehavior(int behaviorId)
	{
		SolarSchoolInProgressStateBase currentInProgressState = CurrentInProgressState;
		if (currentInProgressState == null)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前状态不支持选行为", new ReadOnlySpan<(string, object)>(("behaviorId", (object)behaviorId)));
		}
		else
		{
			currentInProgressState.OnPlayerChooseBehavior(behaviorId);
		}
	}

	public bool CanPlayerFreeChoose()
	{
		return CurrentTaskState?.CanPlayerFreeChoose() ?? true;
	}

	public List<int> GetMapVisibleLocations()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (SolarSchoolLocation location in SolarSchoolConfig.Instance.GetLocationList(ActivityId, InstanceId))
		{
			SolarSchoolLocation current = location;
			if (MapData.IsLocationAvailable(current.Id))
			{
				list.Add(current.Id);
			}
		}
		return list;
	}

	public bool ShouldShowInvitationTag()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (InstanceType != ESolarSchoolInstanceType.Normal || !TimeData.IsWeekend())
		{
			return false;
		}
		foreach (SolarSchoolLocation location in SolarSchoolConfig.Instance.GetLocationList(ActivityId, InstanceId))
		{
			SolarSchoolLocation current = location;
			if (MapData.IsLocationUnlocked(current.Id) && MapData.GetLocationRole(current.Id).RoleId != 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasLocationNormalRedPoint(int locationId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (MapData.GetLocationData(locationId) == null)
		{
			return false;
		}
		Nullable location = SolarSchoolConfig.Instance.GetLocation(locationId);
		if (location.HasValue)
		{
			SolarSchoolLocation valueOrDefault = location.GetValueOrDefault();
			if (valueOrDefault.FirstRedDot)
			{
				return !MapData.HasEnteredLocation(locationId);
			}
		}
		return false;
	}

	public bool HasLocationAffinityRedPoint(int locationId)
	{
		if (MapData.GetLocationData(locationId) == null)
		{
			return false;
		}
		return SolarSchoolQuestCenter.Instance.HasPendingNode(ESolarSchoolTriggerTiming.AtLocationAffinity, locationId);
	}

	public void AddCurrentExamScore(int value)
	{
		if (!(StageFsm?.GetCurrentState() is SolarSchoolExamInProgressState solarSchoolExamInProgressState))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool] 当前不在考试副本，加分丢弃", new ReadOnlySpan<(string, object)>(("value", (object)value)));
		}
		else
		{
			solarSchoolExamInProgressState.AddScore(value);
		}
	}

	public bool TryGetOptionAction(int locationId, int optionId, out SolarSchoolActionBase? action)
	{
		return TryGetOptionActionFrom(MapData.GetLocationOptions(locationId), optionId, "地点", locationId, out action);
	}

	public bool TryGetRoleOptionAction(int roleId, int optionId, out SolarSchoolActionBase? action)
	{
		return TryGetOptionActionFrom(FriendData.GetRoleOptions(roleId), optionId, "角色", roleId, out action);
	}

	private bool TryGetOptionActionFrom(List<SolarSchoolOptionInfo> options, int optionId, string ownerDesc, int ownerId, out SolarSchoolActionBase? action)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		action = null;
		Nullable val = null;
		bool flag = false;
		SolarSchoolOptions val2;
		foreach (SolarSchoolOptionInfo option in options)
		{
			val2 = option.Row;
			if (val2.Id == optionId)
			{
				val = option.Row;
				flag = option.CanClick;
				break;
			}
		}
		if (!val.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("optionId", optionId);
			buffer[1] = ("ownerDesc", ownerDesc);
			buffer[2] = ("ownerId", ownerId);
			instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 选项不在该选项组内", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!flag)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 选项当前置灰不可点", new ReadOnlySpan<(string, object)>(("optionId", (object)optionId)));
			return false;
		}
		val2 = val.Value;
		action = CreateAction(val2.ActionId);
		if (action == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("optionId", optionId);
			ref(string, object) reference = ref buffer2[1];
			val2 = val.Value;
			reference = ("actionId", val2.ActionId);
			instance2.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 选项 ActionId 无法造 action", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		return true;
	}

	public int GetBehaviorIdBySlot(ESolarSchoolTimeSlot slot)
	{
		return ScheduleData.GetScheduledBehaviorId(GetWeekday(), slot);
	}

	public void RecordExecutedBehavior(int behaviorId)
	{
		ScheduleData.RecordExecutedBehavior(GetWeekday(), TimeData.CurrentSlot, behaviorId);
	}

	public SolarSchoolActionBase? CreateAction(int actionId)
	{
		ActivityActionBase activityActionBase = ActivityActionModel.Instance.CreateAction(actionId, EActivityCategory.SolarSchool);
		if (activityActionBase == null)
		{
			return null;
		}
		if (activityActionBase is SolarSchoolActionBase result)
		{
			return result;
		}
		Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] CreateAction 造出的不是 SolarSchoolActionBase(ActionType 非索拉 action?)", new ReadOnlySpan<(string, object)>(("actionId", (object)actionId)));
		return null;
	}

	public SolarSchoolActionBase? CreateAction(EActivityActionType type, IReadOnlyDictionary<string, string>? parameters = null)
	{
		if (ActivityActionFactory.Instance.Create(type, parameters) is SolarSchoolActionBase result)
		{
			return result;
		}
		Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] CreateAction 造出的不是 SolarSchoolActionBase(ActionType 非索拉 action?)", new ReadOnlySpan<(string, object)>(("actionType", (object)type)));
		return null;
	}

	public SolarSchoolActionBase? CreateBehaviorAction(int behaviorId)
	{
		return CreateAction(EActivityActionType.SolarSchoolBehavior, new Dictionary<string, string> { 
		{
			"SolarSchoolBehaviorId",
			behaviorId.ToString()
		} });
	}

	public List<SolarSchoolActionBase> CreateBehaviorActionSequence(int behaviorId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolActionBase> list = new List<SolarSchoolActionBase>();
		SolarSchoolActionBase solarSchoolActionBase = CreateBehaviorAction(behaviorId);
		if (solarSchoolActionBase == null)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 行为造 action 失败", new ReadOnlySpan<(string, object)>(("behaviorId", (object)behaviorId)));
			return list;
		}
		Nullable currentLevelRow = PlayerData.GetCurrentLevelRow(behaviorId);
		if (currentLevelRow.HasValue)
		{
			AppendPreActions(behaviorId, currentLevelRow.Value, list);
		}
		list.Add(solarSchoolActionBase);
		return list;
	}

	private void AppendPreActions(int behaviorId, SolarSchoolBehavior behavior, List<SolarSchoolActionBase> sequence)
	{
		AppendBeforeBehaviorEvent(behaviorId, sequence);
		if (behavior.FirstAction != 0 && PlayerData.GetCompletedCount(behaviorId) == behavior.RequireCount)
		{
			TryAppendAction(behavior.FirstAction, sequence);
		}
		int preActionListLength = behavior.PreActionListLength;
		if (preActionListLength > 0)
		{
			TryAppendAction(behavior.PreActionList(GetRandomIndex(preActionListLength)), sequence);
		}
	}

	private void AppendBeforeBehaviorEvent(int behaviorId, List<SolarSchoolActionBase> sequence)
	{
		if (SolarSchoolQuestCenter.Instance.TryTakePendingNode(ESolarSchoolTriggerTiming.BeforeBehavior, behaviorId, out int _, out SolarSchoolActionBase action) && action != null)
		{
			sequence.Add(action);
		}
	}

	private void TryAppendAction(int actionId, List<SolarSchoolActionBase> sequence)
	{
		if (actionId != 0)
		{
			SolarSchoolActionBase solarSchoolActionBase = CreateAction(actionId);
			if (solarSchoolActionBase != null)
			{
				sequence.Add(solarSchoolActionBase);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRunActionParallelAsync_003Ed__271))]
	public UniTask<bool> RunActionParallelAsync(SolarSchoolActionBase action, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRunActionParallelAsync_003Ed__271 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.action = action;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunActionParallelAsync_003Ed__271>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunActionParallelAsync_003Ed__272))]
	public UniTask<bool> RunActionParallelAsync(int actionId, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRunActionParallelAsync_003Ed__272 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.actionId = actionId;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunActionParallelAsync_003Ed__272>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool RollBehaviorResult(int behaviorId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentLevelRow = PlayerData.GetCurrentLevelRow(behaviorId);
		if (!currentLevelRow.HasValue)
		{
			return false;
		}
		return RandomSystem.GetRandomPercent() < CalcSuccessRate(currentLevelRow.Value) * (float)RandomSystem.RAND_PERCENT;
	}

	public void SettleBehaviorResult(int behaviorId, bool success)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentLevelRow = PlayerData.GetCurrentLevelRow(behaviorId);
		if (currentLevelRow.HasValue)
		{
			SolarSchoolBehavior value = currentLevelRow.Value;
			PlayerData.OnBehaviorExecuted(behaviorId, success);
			ApplyAttrChange(value, success);
			int num = (success ? value.RewardSuccess : value.RewardFail);
			bool flag = value.BehaviorType == 4;
			int num2 = ((!flag) ? GetBonus(ESolarSchoolBonusType.BehaviorReward, value.BehaviorId) : 0);
			if (num != 0 && !SolarSchoolRewardCenter.Instance.TryGiveReward(num, num2, out string error))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer = default;
				buffer[0] = ("behaviorId", behaviorId);
				buffer[1] = ("level", value.Level);
				buffer[2] = ("success", success);
				buffer[3] = ("rewardGroupId", num);
				buffer[4] = ("rewardBonus", num2);
				buffer[5] = ("error", error);
				instance.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 行为成功/失败奖励发放失败", (ReadOnlySpan<(string, object)>)buffer);
			}
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
			buffer2[0] = ("behaviorId", behaviorId);
			buffer2[1] = ("level", value.Level);
			buffer2[2] = ("success", success);
			buffer2[3] = ("completedCount", PlayerData.GetCompletedCount(behaviorId));
			buffer2[4] = ("rewardId", num);
			buffer2[5] = ("rewardBonus", num2);
			instance2.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 行为结算", (ReadOnlySpan<(string, object)>)buffer2);
			if (flag && SolarSchoolSpecialBehaviorCenter.Instance.TryMarkFinished(behaviorId))
			{
				InjectSpecialFinishSequence(behaviorId, value);
			}
			SolarSchoolController.Instance.EnqueueBehave(behaviorId, success, PlayerData.GetSpecialState(behaviorId));
		}
	}

	private void InjectSpecialFinishSequence(int behaviorId, SolarSchoolBehavior behavior)
	{
		List<SolarSchoolActionBase> list = new List<SolarSchoolActionBase>();
		if (behavior.FinishAction != 0)
		{
			TryAppendAction(behavior.FinishAction, list);
		}
		SolarSchoolActionBase solarSchoolActionBase = CreateAction(EActivityActionType.SolarSchoolPopup, SolarSchoolPopupAction.CreateBehaviorDonePopupParams(behaviorId));
		if (solarSchoolActionBase != null)
		{
			list.Add(solarSchoolActionBase);
		}
		if (behavior.RewardFinish != 0)
		{
			SolarSchoolActionBase solarSchoolActionBase2 = CreateAction(EActivityActionType.SolarSchoolReward, new Dictionary<string, string> { ["SolarSchoolRewardId"] = behavior.RewardFinish.ToString(CultureInfo.InvariantCulture) });
			if (solarSchoolActionBase2 != null)
			{
				list.Add(solarSchoolActionBase2);
			}
		}
		foreach (SolarSchoolActionBase item in list)
		{
			if (!TryInjectActionToCurrentTask(item))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("behaviorId", behaviorId);
				buffer[1] = ("actionType", item.GetType().Name);
				instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批完成表现注入失败：当前无可注入 Task", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
		buffer2[0] = ("behaviorId", behaviorId);
		buffer2[1] = ("finishAction", behavior.FinishAction);
		buffer2[2] = ("rewardFinish", behavior.RewardFinish);
		buffer2[3] = ("actionCount", list.Count);
		instance2.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批完成表现已注入", (ReadOnlySpan<(string, object)>)buffer2);
	}

	private float CalcSuccessRate(SolarSchoolBehavior behavior)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ESolarSchoolSecondAttr[] attrsShowList = SolarSchoolDefine.AttrsShowList;
		int[] array = ReadCheckAttrValues(behavior.AttrLowerLength, (Func<int, Nullable>)((SolarSchoolBehavior)(object)behavior).AttrLower);
		int[] array2 = ReadCheckAttrValues(behavior.AttrUpperLength, (Func<int, Nullable>)((SolarSchoolBehavior)(object)behavior).AttrUpper);
		int[] array3 = ReadCheckAttrValues(behavior.AttrWeightLength, (Func<int, Nullable>)((SolarSchoolBehavior)(object)behavior).AttrWeight);
		int[] array4 = new int[attrsShowList.Length];
		float[] array5 = new float[attrsShowList.Length];
		for (int i = 0; i < attrsShowList.Length; i++)
		{
			array4[i] = PlayerData.GetAttr(attrsShowList[i]);
			array5[i] = (float)array3[i] / 1000f;
			if (array5[i] > 0f && array2[i] <= array[i])
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer = default;
				buffer[0] = ("behaviorId", behavior.BehaviorId);
				buffer[1] = ("level", behavior.Level);
				buffer[2] = ("attr", attrsShowList[i]);
				buffer[3] = ("lower", array[i]);
				buffer[4] = ("upper", array2[i]);
				buffer[5] = ("weight", array5[i]);
				instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 行为成功率配表错误：AttrUpper<=AttrLower，该维已置为不参与检定", (ReadOnlySpan<(string, object)>)buffer);
				array5[i] = 0f;
			}
		}
		int attr = PlayerData.GetAttr(ESolarSchoolSecondAttr.Fatigue);
		float num = SolarSchoolUtils.CalcSuccessRate(ActivityId, array4, array, array2, array5, attr);
		int bonus = GetBonus(ESolarSchoolBonusType.BehaviorSuccessRate, behavior.BehaviorId);
		return Math.Clamp(num + (float)bonus / 10000f, 0f, 1f);
	}

	private static int[] ReadCheckAttrValues(int length, Func<int, Nullable> reader)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		ESolarSchoolSecondAttr[] attrsShowList = SolarSchoolDefine.AttrsShowList;
		int[] array = new int[attrsShowList.Length];
		for (int i = 0; i < length; i++)
		{
			Nullable val = reader(i);
			if (val.HasValue)
			{
				DicIntInt value = val.Value;
				int num = Array.IndexOf(attrsShowList, (ESolarSchoolSecondAttr)value.Key);
				if (num >= 0)
				{
					value = val.Value;
					array[num] = value.Value;
				}
			}
		}
		return array;
	}

	public List<(ESolarSchoolSecondAttr Attr, int Delta)> GetBehaviorSuccessAttrDeltas(SolarSchoolBehavior behavior)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GetBehaviorAttrDeltas(behavior, success: true);
	}

	private List<(ESolarSchoolSecondAttr Attr, int Delta)> GetBehaviorAttrDeltas(SolarSchoolBehavior behavior, bool success)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<ESolarSchoolSecondAttr, int> dictionary = new Dictionary<ESolarSchoolSecondAttr, int>();
		int num = (success ? behavior.SucAttrChangeLength : behavior.FailAttrChangeLength);
		for (int i = 0; i < num; i++)
		{
			Nullable val = (success ? behavior.SucAttrChange(i) : behavior.FailAttrChange(i));
			if (val.HasValue)
			{
				DicIntInt value = val.Value;
				ESolarSchoolSecondAttr key = (ESolarSchoolSecondAttr)value.Key;
				int valueOrDefault = dictionary.GetValueOrDefault(key, 0);
				value = val.Value;
				dictionary[key] = valueOrDefault + value.Value;
			}
		}
		for (int j = 1; j <= 8; j++)
		{
			int behaviorBuffEffectValue = PlayerData.GetBehaviorBuffEffectValue(j, behavior.BehaviorId);
			if (behaviorBuffEffectValue != 0)
			{
				ESolarSchoolSecondAttr key2 = (ESolarSchoolSecondAttr)j;
				dictionary[key2] = dictionary.GetValueOrDefault(key2, 0) + behaviorBuffEffectValue;
			}
		}
		List<(ESolarSchoolSecondAttr, int)> list = new List<(ESolarSchoolSecondAttr, int)>();
		for (int k = 1; k <= 8; k++)
		{
			ESolarSchoolSecondAttr eSolarSchoolSecondAttr = (ESolarSchoolSecondAttr)k;
			int num2 = ApplyFatigueReduction(behavior.BehaviorId, eSolarSchoolSecondAttr, dictionary.GetValueOrDefault(eSolarSchoolSecondAttr, 0));
			if (num2 != 0)
			{
				list.Add((eSolarSchoolSecondAttr, num2));
			}
		}
		return list;
	}

	private int ApplyFatigueReduction(int behaviorId, ESolarSchoolSecondAttr attr, int delta)
	{
		if (attr != ESolarSchoolSecondAttr.Fatigue || delta <= 0)
		{
			return delta;
		}
		int bonus = GetBonus(ESolarSchoolBonusType.FatigueCostReduction, behaviorId);
		return Math.Max(delta - bonus, 0);
	}

	private void ApplyAttrChange(SolarSchoolBehavior behavior, bool success)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (attr, delta) in GetBehaviorAttrDeltas(behavior, success))
		{
			PlayerData.AddAttr(attr, delta);
		}
	}

	public List<SolarSchoolBagItemData> GetBagItems(ESolarSchoolItemType type)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolBagItemData> list = new List<SolarSchoolBagItemData>();
		if (!IsInGamePlay)
		{
			return list;
		}
		foreach (KeyValuePair<int, SolarSchoolItemData> item2 in InventoryData.Items)
		{
			Nullable item = SolarSchoolConfig.Instance.GetItem(item2.Key);
			if (!item.HasValue)
			{
				continue;
			}
			SolarSchoolItem value = item.Value;
			if (value.ActivityId == ActivityId)
			{
				value = item.Value;
				if (value.ItemType == (int)type)
				{
					list.Add(new SolarSchoolBagItemData(item.Value, item2.Value.Count));
				}
			}
		}
		list.Sort(CompareBagItemBySortId);
		return list;
	}

	private static int CompareBagItemBySortId(SolarSchoolBagItemData a, SolarSchoolBagItemData b)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolItem config = a.Config;
		int sortId = config.SortId;
		config = b.Config;
		int num = sortId.CompareTo(config.SortId);
		if (num == 0)
		{
			return a.ItemId.CompareTo(b.ItemId);
		}
		return num;
	}

	public List<(ESolarSchoolSecondAttr Attr, int Delta)> GetItemAttrDeltas(SolarSchoolItem item)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		List<(ESolarSchoolSecondAttr, int)> result = new List<(ESolarSchoolSecondAttr, int)>();
		int[] effectIdsArray = item.GetEffectIdsArray();
		foreach (int id in effectIdsArray)
		{
			Nullable itemEffect = SolarSchoolConfig.Instance.GetItemEffect(id);
			if (!itemEffect.HasValue)
			{
				continue;
			}
			SolarSchoolItemEffect value = itemEffect.Value;
			switch ((ESolarSchoolItemEffectType)value.EffectType)
			{
			case ESolarSchoolItemEffectType.Attr:
			{
				for (int j = 0; j < SolarSchoolDefine.AttrsShowList.Length; j++)
				{
					AddAttrDelta(result, SolarSchoolDefine.AttrsShowList[j], GetEffectAttrValue(value, j));
				}
				break;
			}
			case ESolarSchoolItemEffectType.Popularity:
				AddAttrDelta(result, ESolarSchoolSecondAttr.Popularity, value.Popularity);
				break;
			case ESolarSchoolItemEffectType.Fatigue:
				AddAttrDelta(result, ESolarSchoolSecondAttr.Fatigue, value.Fatigue);
				break;
			}
		}
		return result;
	}

	private static void AddAttrDelta(List<(ESolarSchoolSecondAttr, int)> result, ESolarSchoolSecondAttr attr, int delta)
	{
		if (delta != 0)
		{
			result.Add((attr, delta));
		}
	}

	private static int GetEffectAttrValue(SolarSchoolItemEffect effect, int index)
	{
		return index switch
		{
			0 => effect.Value1, 
			1 => effect.Value2, 
			2 => effect.Value3, 
			3 => effect.Value4, 
			4 => effect.Value5, 
			_ => 0, 
		};
	}

	public bool CanUseItem(int itemId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInGamePlay || InventoryData.GetItemCount(itemId) <= 0)
		{
			return false;
		}
		Nullable item = SolarSchoolConfig.Instance.GetItem(itemId);
		if (item.HasValue)
		{
			SolarSchoolItem value = item.Value;
			if (value.ItemType == 0)
			{
				value = item.Value;
				return value.CanUse;
			}
		}
		return false;
	}

	public bool UseItem(int itemId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (!CanUseItem(itemId))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 道具不可使用", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
			return false;
		}
		SolarSchoolItem value = SolarSchoolConfig.Instance.GetItem(itemId).Value;
		AddItem(itemId, -1);
		foreach (var (attr, delta) in GetItemAttrDeltas(value))
		{
			PlayerData.AddAttr(attr, delta);
		}
		int[] effectIdsArray = value.GetEffectIdsArray();
		foreach (int id in effectIdsArray)
		{
			Nullable itemEffect = SolarSchoolConfig.Instance.GetItemEffect(id);
			if (itemEffect.HasValue)
			{
				SolarSchoolItemEffect value2 = itemEffect.Value;
				if (value2.EffectType == 3)
				{
					value2 = itemEffect.Value;
					AddBuff(value2.Buff);
				}
			}
		}
		Log.Instance.Info((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 使用道具", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
		return true;
	}

	public int AddItem(int itemId, int count)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		Nullable item = SolarSchoolConfig.Instance.GetItem(itemId);
		if (!item.HasValue)
		{
			return 0;
		}
		SolarSchoolItem value = item.Value;
		int itemCount = InventoryData.GetItemCount(itemId);
		int num = InventoryData.AddItem(itemId, count, value.StackLimit, out var firstAcquired);
		if (num > itemCount)
		{
			LogReporter.ReportItemGet(itemId, num - itemCount, value.ItemType);
		}
		if (count > 0 && (long)itemCount + (long)count > value.StackLimit && !IsInEndingStage)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchoolItem99");
		}
		if (firstAcquired && value.ShowFirstGetTip)
		{
			if (IsRewardTipSuppressed())
			{
				PendingTipsPopups.Add((itemId, num - itemCount));
			}
			else
			{
				TryInjectTipsPopup(itemId, num - itemCount);
			}
		}
		if (count > 0)
		{
			EnqueueRewardTip(ESolarSchoolRewardTipType.Item, itemId, count);
		}
		if (itemCount == 0 && num > 0 && value.ItemType == 2)
		{
			Log.Instance.Info((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 首次获得特殊道具，结算永久加成", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
			ApplySpecialItemBonus(value);
		}
		return num;
	}

	private void ApplySpecialItemBonus(SolarSchoolItem item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (type, value) in GetItemAttrDeltas(item))
		{
			ApplyBonus((int)type, value);
		}
	}

	private static bool TryGetAttrType(int type, out ESolarSchoolSecondAttr attr)
	{
		attr = (ESolarSchoolSecondAttr)type;
		if (attr != ESolarSchoolSecondAttr.None)
		{
			return Enum.IsDefined(attr);
		}
		return false;
	}

	private static bool CanScopeToBehavior(int type)
	{
		if (TryGetAttrType(type, out var _))
		{
			return true;
		}
		if ((uint)(type - 9) <= 2u)
		{
			return true;
		}
		return false;
	}

	public bool CanAddBuff(int buffId, out string error)
	{
		SolarSchoolBuff buff;
		List<BuffEffectInfo> effects;
		return TryPrepareBuff(buffId, out buff, out effects, out error);
	}

	public bool AddBuff(int buffId)
	{
		if (!TryAddBuffState(buffId))
		{
			return false;
		}
		RebuildActiveBuffDerivedEffects(silentAttributeChanges: false);
		return true;
	}

	private bool TryAddBuffState(int buffId)
	{
		if (!TryPrepareBuff(buffId, out SolarSchoolBuff buff, out List<BuffEffectInfo> _, out string error))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("buffId", buffId);
			buffer[1] = ("error", error);
			instance.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] Buff 挂载失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		bool isNew;
		return PlayerData.TryAddBuff(buffId, buff.DurationDays, out isNew);
	}

	public void AdvanceBuffDays()
	{
		if (IsInGamePlay && PlayerData.AdvanceBuffDays().Count != 0)
		{
			RebuildActiveBuffDerivedEffects(silentAttributeChanges: false);
		}
	}

	private bool TryPrepareBuff(int buffId, out SolarSchoolBuff buff, out List<BuffEffectInfo> effects, out string error)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		buff = default;
		effects = new List<BuffEffectInfo>();
		if (!IsInGamePlay)
		{
			error = "当前不在第二索拉学院局内";
			return false;
		}
		Nullable buff2 = SolarSchoolConfig.Instance.GetBuff(buffId);
		if (!buff2.HasValue)
		{
			error = $"未找到 Buff 配置：{buffId}";
			return false;
		}
		buff = buff2.Value;
		if (!SolarSchoolPlayerData.IsValidBuffDuration(buff.DurationDays))
		{
			error = $"Buff 持续天数非法：{buff.DurationDays}";
			return false;
		}
		int[] effectIdsArray = buff.GetEffectIdsArray();
		foreach (int num in effectIdsArray)
		{
			Nullable buffEffect = SolarSchoolConfig.Instance.GetBuffEffect(num);
			if (!buffEffect.HasValue)
			{
				error = $"buffId={buffId}, effectId={num}: Buff Effect 配置缺失";
				return false;
			}
			SolarSchoolBuffEffect value = buffEffect.Value;
			int[] behaviorIdArray = value.GetBehaviorIdArray();
			if (!CheckBuffEffect(value.Type, behaviorIdArray, out string error2))
			{
				error = $"buffId={buffId}, effectId={num}, type={value.Type}: {error2}";
				return false;
			}
			effects.Add(new BuffEffectInfo(value.Type, value.Value, behaviorIdArray));
		}
		error = string.Empty;
		return true;
	}

	private bool CheckBuffEffect(int type, int[] behaviorIds, out string error)
	{
		error = string.Empty;
		if (!TryGetAttrType(type, out var _) && !Enum.IsDefined((ESolarSchoolBonusType)type))
		{
			error = "Type 既不是玩家属性也不是已定义的加成类型";
			return false;
		}
		if (behaviorIds.Length != 0 && !CanScopeToBehavior(type))
		{
			error = "该 Type 不支持按行为限定，不能配置 BehaviorIds";
			return false;
		}
		for (int i = 0; i < behaviorIds.Length; i++)
		{
			int num = behaviorIds[i];
			if (num <= 0)
			{
				error = $"BehaviorId 必须大于 0：{num}";
				return false;
			}
			if (Array.IndexOf(behaviorIds, num) != i)
			{
				error = $"BehaviorIds 不能重复：{num}";
				return false;
			}
			if (SolarSchoolConfig.Instance.GetBehaviorListByBehaviorId(ActivityId, num).Count == 0)
			{
				error = $"BehaviorId 在当前活动中不存在：{num}";
				return false;
			}
			if (type == 10 && SolarSchoolConfig.Instance.GetBehaviorType(ActivityId, num) == ESolarSchoolBehaviorType.Special)
			{
				error = $"行为奖励加成不支持特批行为：{num}";
				return false;
			}
		}
		return true;
	}

	internal int GetBonus(ESolarSchoolBonusType type, int behaviorId = 0)
	{
		return BonusData.GetBonus(type) + PlayerData.GetBuffEffectValue((int)type, behaviorId);
	}

	public void ApplyBonus(int type, int value)
	{
		if (value != 0)
		{
			if (TryGetAttrType(type, out var attr))
			{
				PlayerData.AddAttrBonus(attr, value);
				return;
			}
			if (Enum.IsDefined((ESolarSchoolBonusType)type))
			{
				BonusData.AddBonus((ESolarSchoolBonusType)type, value);
				return;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("type", type);
			buffer[1] = ("value", value);
			instance.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 加成类型未定义，已忽略", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public int AddFavor(int roleId, int delta)
	{
		if (!IsInGamePlay)
		{
			return 0;
		}
		if (!FriendData.IsRoleUnlocked(roleId))
		{
			return FriendData.AddFavor(roleId, delta);
		}
		int favor = FriendData.GetFavor(roleId);
		int num = FriendData.AddFavor(roleId, delta);
		int num2 = num - favor;
		if (num2 != 0)
		{
			EnqueueRewardTip(ESolarSchoolRewardTipType.Favor, roleId, num2);
		}
		return num;
	}

	public bool UnlockRole(int roleId)
	{
		if (!IsInGamePlay || !SolarSchoolConfig.Instance.GetRole(roleId).HasValue)
		{
			return false;
		}
		if (!FriendData.UnlockRole(roleId))
		{
			return false;
		}
		Log.Instance.Info((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 角色解锁", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
		return true;
	}

	public bool TryLevelUpFavor(int roleId)
	{
		if (!IsInGamePlay || !FriendData.IsFavorValueFull(roleId))
		{
			return false;
		}
		int favorLevel = FriendData.GetFavorLevel(roleId);
		if (!FriendData.LevelUp(roleId))
		{
			return false;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("roleId", roleId);
		buffer[1] = ("favorLevel", FriendData.GetFavorLevel(roleId));
		instance.Info((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 好感等级提升", (ReadOnlySpan<(string, object)>)buffer);
		AutoLevelUpFavor(roleId);
		int favorLevel2 = FriendData.GetFavorLevel(roleId);
		LogReporter.ReportFavorLevelUp(roleId, favorLevel2);
		GiveFavorLevelUnlockRewards(roleId, favorLevel, favorLevel2);
		TryInjectFavorPopup(roleId, favorLevel, favorLevel2);
		return true;
	}

	private bool AutoLevelUpFavor(int roleId)
	{
		bool result = false;
		while (FriendData.IsFavorValueFull(roleId) && FriendData.LevelUp(roleId))
		{
			result = true;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("roleId", roleId);
			buffer[1] = ("favorLevel", FriendData.GetFavorLevel(roleId));
			instance.Info((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 好感等级提升（无条件自动升级）", (ReadOnlySpan<(string, object)>)buffer);
		}
		return result;
	}

	private void GiveFavorLevelUnlockRewards(int roleId, int previousLevel, int finalLevel)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		for (int i = previousLevel + 1; i <= finalLevel; i++)
		{
			Nullable roleFavorLevel = SolarSchoolConfig.Instance.GetRoleFavorLevel(roleId, i);
			if (roleFavorLevel.HasValue)
			{
				SolarSchoolRoleFavorLevel value = roleFavorLevel.Value;
				int unlockRewardId = value.UnlockRewardId;
				if (unlockRewardId != 0 && !SolarSchoolRewardCenter.Instance.TryGiveReward(unlockRewardId, out string error))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("roleId", roleId);
					buffer[1] = ("favorLevel", i);
					buffer[2] = ("rewardGroupId", unlockRewardId);
					buffer[3] = ("error", error);
					instance.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 好感等级解锁奖励发放失败", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
	}

	private void ReconcileFavorPermanentBuffs()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolRole> allRoles = SolarSchoolConfig.Instance.GetAllRoles(GetActivityId());
		if (allRoles == null)
		{
			return;
		}
		foreach (SolarSchoolRole item in allRoles)
		{
			SolarSchoolRole current = item;
			if (current.ActivityId != ActivityId || !FriendData.IsRoleUnlocked(current.Id))
			{
				continue;
			}
			int favorLevel = FriendData.GetFavorLevel(current.Id);
			for (int i = 1; i <= favorLevel; i++)
			{
				Nullable roleFavorLevel = SolarSchoolConfig.Instance.GetRoleFavorLevel(current.Id, i);
				int num;
				if (!roleFavorLevel.HasValue)
				{
					num = 0;
				}
				else
				{
					SolarSchoolRoleFavorLevel valueOrDefault = roleFavorLevel.GetValueOrDefault();
					num = valueOrDefault.UnlockRewardId;
				}
				int num2 = num;
				if (num2 == 0 || !SolarSchoolRewardCenter.Instance.TryGetPermanentBuffRewardIds(num2, out List<int> buffIds, out string _))
				{
					continue;
				}
				foreach (int item2 in buffIds)
				{
					if (PlayerData.GetBuffRemainingDays(item2) != -1)
					{
						TryAddBuffState(item2);
					}
				}
			}
		}
	}

	public List<SolarSchoolBehaviorSkill> GetBehaviorSkills(int behaviorId)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolBehaviorSkill> list = new List<SolarSchoolBehaviorSkill>();
		if (!IsInGamePlay || behaviorId <= 0)
		{
			return list;
		}
		IReadOnlyList<int> activeBuffIds = PlayerData.GetActiveBuffIds();
		if (activeBuffIds.Count == 0)
		{
			return list;
		}
		IReadOnlyList<SolarSchoolRole> allRoles = SolarSchoolConfig.Instance.GetAllRoles(ActivityId);
		if (allRoles == null)
		{
			return list;
		}
		HashSet<int> hashSet = new HashSet<int>(activeBuffIds);
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (SolarSchoolRole item in allRoles)
		{
			SolarSchoolRole current = item;
			if (current.ActivityId != ActivityId)
			{
				continue;
			}
			IReadOnlyList<SolarSchoolRoleFavorLevel> roleFavorLevelList = SolarSchoolConfig.Instance.GetRoleFavorLevelList(current.Id);
			if (roleFavorLevelList == null)
			{
				continue;
			}
			foreach (SolarSchoolRoleFavorLevel item2 in roleFavorLevelList)
			{
				SolarSchoolRoleFavorLevel current2 = item2;
				if (current2.UnlockRewardId == 0)
				{
					continue;
				}
				foreach (SolarSchoolReward item3 in SolarSchoolRewardCenter.Instance.GetRewardPreview(current2.UnlockRewardId))
				{
					SolarSchoolReward current3 = item3;
					if (current3.RewardType != 4)
					{
						continue;
					}
					int targetId = current3.TargetId;
					if (hashSet.Contains(targetId) && hashSet2.Add(targetId))
					{
						Nullable buff = SolarSchoolConfig.Instance.GetBuff(targetId);
						if (buff.HasValue && IsBuffShownInBehavior(buff.Value, behaviorId))
						{
							list.Add(new SolarSchoolBehaviorSkill(current, current2, buff.Value));
						}
					}
				}
			}
			if (hashSet2.Count >= hashSet.Count)
			{
				break;
			}
		}
		return list;
	}

	private bool IsBuffShownInBehavior(SolarSchoolBuff buff, int behaviorId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		int[] effectIdsArray = buff.GetEffectIdsArray();
		foreach (int id in effectIdsArray)
		{
			Nullable buffEffect = SolarSchoolConfig.Instance.GetBuffEffect(id);
			if (!buffEffect.HasValue)
			{
				continue;
			}
			SolarSchoolBuffEffect value = buffEffect.Value;
			if (value.IsShowInBehavior)
			{
				value = buffEffect.Value;
				int[] behaviorIdArray = value.GetBehaviorIdArray();
				if (behaviorIdArray.Length == 0 || Array.IndexOf(behaviorIdArray, behaviorId) >= 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsFavorLevelUpPending(int roleId)
	{
		if (IsInGamePlay && FriendData.IsFavorValueFull(roleId))
		{
			return !FriendData.IsFavorFrozen(roleId);
		}
		return false;
	}

	public bool HasAnyFavorLevelUpPending()
	{
		if (!IsInGamePlay)
		{
			return false;
		}
		foreach (SolarSchoolRoleData role in FriendData.Roles)
		{
			if (IsFavorLevelUpPending(role.RoleId))
			{
				return true;
			}
		}
		return false;
	}

	public int GiveGift(int itemId, int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		Nullable item = SolarSchoolConfig.Instance.GetItem(itemId);
		if (!item.HasValue)
		{
			return 0;
		}
		SolarSchoolItem value = item.Value;
		if (value.ItemType != 1)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("itemId", itemId);
			buffer[1] = ("itemType", value.ItemType);
			instance.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 送礼失败：道具不是礼物", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		if (InventoryData.GetItemCount(itemId) <= 0)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 送礼失败：背包里没有该礼物", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
			return 0;
		}
		if (!SolarSchoolConfig.Instance.GetRole(roleId).HasValue)
		{
			return 0;
		}
		if (!FriendData.IsRoleUnlocked(roleId))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 送礼失败：角色未解锁", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return 0;
		}
		if (FriendData.IsFavorFrozen(roleId))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("roleId", roleId);
			buffer2[1] = ("favorLevel", FriendData.GetFavorLevel(roleId));
			buffer2[2] = ("preUnlockConditionId", FriendData.GetNextLevelPreUnlockConditionId(roleId));
			instance2.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 送礼失败：好感被前置条件冻结", (ReadOnlySpan<(string, object)>)buffer2);
			return 0;
		}
		int currentLevelFavorCap = FriendData.GetCurrentLevelFavorCap(roleId);
		if (FriendData.GetFavor(roleId) >= currentLevelFavorCap)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
			buffer3[0] = ("roleId", roleId);
			buffer3[1] = ("favorLevel", FriendData.GetFavorLevel(roleId));
			buffer3[2] = ("cap", currentLevelFavorCap);
			buffer3[3] = ("pendingLevelUp", IsFavorLevelUpPending(roleId));
			instance3.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 送礼失败：好感已到本级上限", (ReadOnlySpan<(string, object)>)buffer3);
			return 0;
		}
		int giftFavorValue = GetGiftFavorValue(value, roleId);
		if (giftFavorValue <= 0)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
			buffer4[0] = ("itemId", itemId);
			buffer4[1] = ("roleId", roleId);
			instance4.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 送礼失败：该道具对该角色没有好感值", (ReadOnlySpan<(string, object)>)buffer4);
			return 0;
		}
		int favor = FriendData.GetFavor(roleId);
		int num = Math.Min(giftFavorValue, currentLevelFavorCap - favor);
		AddFavor(roleId, giftFavorValue);
		AddItem(itemId, -1);
		FriendData.RecordGiftReceived(roleId);
		EventSystem.Instance.Emit(EEventName.SolarSchoolGiftCountChanged, roleId);
		Log instance5 = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer5 = default;
		buffer5[0] = ("itemId", itemId);
		buffer5[1] = ("roleId", roleId);
		buffer5[2] = ("favorValue", giftFavorValue);
		buffer5[3] = ("before", favor);
		buffer5[4] = ("granted", num);
		buffer5[5] = ("favorLevel", FriendData.GetFavorLevel(roleId));
		buffer5[6] = ("after", FriendData.GetFavor(roleId));
		instance5.Info((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 送礼完成", (ReadOnlySpan<(string, object)>)buffer5);
		return num;
	}

	private int GetGiftFavorValue(SolarSchoolItem item, int roleId)
	{
		int paramInt = SolarSchoolConfig.Instance.GetParamInt(ActivityId, "NormalLikeVal");
		int paramInt2 = SolarSchoolConfig.Instance.GetParamInt(ActivityId, "HighLikeVal");
		if (Array.IndexOf(item.GetFavorRoleListArray(), roleId) < 0)
		{
			return paramInt;
		}
		return paramInt2;
	}

	public void ClearRootViewId()
	{
		RootViewId = 0;
	}

	[AsyncStateMachine(typeof(_003CWaitRootViewDestroyedAsync_003Ed__315))]
	public UniTask WaitRootViewDestroyedAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitRootViewDestroyedAsync_003Ed__315 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitRootViewDestroyedAsync_003Ed__315>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitOpenedRootViewDestroyedAsync_003Ed__316))]
	private UniTask WaitOpenedRootViewDestroyedAsync(UiViewBase rootView, CustomPromise<bool> openPromise)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitOpenedRootViewDestroyedAsync_003Ed__316 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.rootView = rootView;
		obj.openPromise = openPromise;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitOpenedRootViewDestroyedAsync_003Ed__316>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool HasVisibleRewardTips()
	{
		return GetRewardTipView()?.HasVisibleRewardTips() ?? false;
	}

	public bool HasUnfinishedRewardTips()
	{
		return GetRewardTipView()?.HasUnfinishedRewardTips() ?? false;
	}

	public void EnqueueRewardTip(ESolarSchoolRewardTipType type, int targetId, int delta)
	{
		if (!IsInEndingStage)
		{
			GetRewardTipView()?.EnqueueRewardTip(type, targetId, delta);
		}
	}

	public void EnqueueQuestDoneTip(int questId)
	{
		if (!IsInEndingStage)
		{
			GetRewardTipView()?.EnqueueQuestDoneTip(questId);
		}
	}

	public void SetRewardTipSuppress(bool suppress)
	{
		SolarSchoolRewardTipView rewardTipView = GetRewardTipView();
		if (rewardTipView != null)
		{
			rewardTipView.SuppressShow = suppress;
		}
		if (!suppress)
		{
			FlushPendingTipsPopups();
			FlushAttrRankUps();
		}
	}

	private bool IsRewardTipSuppressed()
	{
		return GetRewardTipView()?.SuppressShow ?? false;
	}

	private void FlushPendingTipsPopups()
	{
		foreach (var (itemId, count) in PendingTipsPopups)
		{
			TryInjectTipsPopup(itemId, count);
		}
		PendingTipsPopups.Clear();
	}

	public void EnqueueAttrRankUp(SolarSchoolAttrRankUpInfo info)
	{
		for (int i = 0; i < PendingAttrRankUps.Count; i++)
		{
			if (PendingAttrRankUps[i].Attr == info.Attr)
			{
				SolarSchoolAttrRankUpInfo value = PendingAttrRankUps[i];
				value.NewValue = info.NewValue;
				PendingAttrRankUps[i] = value;
				return;
			}
		}
		PendingAttrRankUps.Add(info);
	}

	private void FlushAttrRankUps()
	{
		if (!IsInGamePlay || PendingAttrRankUps.Count == 0 || IsRewardTipSuppressed())
		{
			return;
		}
		if (IsInEndingStage)
		{
			PendingAttrRankUps.Clear();
			return;
		}
		List<SolarSchoolAttrRankUpInfo> list = new List<SolarSchoolAttrRankUpInfo>(PendingAttrRankUps);
		PendingAttrRankUps.Clear();
		if (!TryInjectAttrRankUpPopup(list))
		{
			RequeueAttrRankUps(list);
		}
	}

	internal void RequeueAttrRankUps(IReadOnlyList<SolarSchoolAttrRankUpInfo> infos)
	{
		if (!IsInGamePlay)
		{
			return;
		}
		int num = 0;
		foreach (SolarSchoolAttrRankUpInfo info in infos)
		{
			bool flag = false;
			for (int i = 0; i < PendingAttrRankUps.Count; i++)
			{
				if (PendingAttrRankUps[i].Attr == info.Attr)
				{
					SolarSchoolAttrRankUpInfo value = PendingAttrRankUps[i];
					value.OldValue = info.OldValue;
					PendingAttrRankUps[i] = value;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				PendingAttrRankUps.Insert(num++, info);
			}
		}
	}

	public bool IsViewAllowRewardTip(string viewName, bool isChildView)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (!ViewNameSet.Contains(viewName))
		{
			return false;
		}
		Nullable viewInfo = SolarSchoolConfig.Instance.GetViewInfo(viewName);
		if (viewInfo.HasValue)
		{
			SolarSchoolViewInfo value = viewInfo.Value;
			if (value.IsChildView == isChildView)
			{
				value = viewInfo.Value;
				return value.AllowTip;
			}
		}
		return false;
	}

	public bool HasRootView()
	{
		if (RootViewId != 0)
		{
			return UiManager.Instance.GetView(RootViewId) is SolarSchoolRootView;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CEnsureRootViewAsync_003Ed__331))]
	public UniTask<SolarSchoolRootView?> EnsureRootViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureRootViewAsync_003Ed__331 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<SolarSchoolRootView>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureRootViewAsync_003Ed__331>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenRewardTipViewAsync_003Ed__332))]
	public UniTask OpenRewardTipViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenRewardTipViewAsync_003Ed__332 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenRewardTipViewAsync_003Ed__332>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private SolarSchoolRewardTipView? GetRewardTipView()
	{
		return UiManager.Instance.GetViewByName(EUiViewName.SolarSchoolRewardTipView) as SolarSchoolRewardTipView;
	}

	private SolarSchoolRootView? GetRootView()
	{
		if (RootViewId == 0)
		{
			return null;
		}
		SolarSchoolRootView obj = UiManager.Instance.GetView(RootViewId) as SolarSchoolRootView;
		if (obj == null)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] RootView 取不到，导航失败", new ReadOnlySpan<(string, object)>(("rootViewId", (object)RootViewId)));
		}
		return obj;
	}

	public void OpenMapView(SolarSchoolMapPanelParam? viewParam = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OpenMapViewAsync(viewParam));
	}

	[AsyncStateMachine(typeof(_003COpenMapViewAsync_003Ed__336))]
	public UniTask OpenMapViewAsync(SolarSchoolMapPanelParam? viewParam = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenMapViewAsync_003Ed__336 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewParam = viewParam;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenMapViewAsync_003Ed__336>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenQuestView()
	{
		GetRootView()?.OpenChildView(ECommonChildViewName.SolarSchoolQuest);
	}

	public void MarkCurrentLocationPresentFinished()
	{
		GetRootView()?.MarkCurrentLocationPresentFinished();
	}

	[AsyncStateMachine(typeof(_003COpenBehaviorExecuteViewAsync_003Ed__339))]
	public UniTask<bool> OpenBehaviorExecuteViewAsync(SolarSchoolBehaviorExecuteParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenBehaviorExecuteViewAsync_003Ed__339 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenBehaviorExecuteViewAsync_003Ed__339>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseBehaviorExecuteView()
	{
		SolarSchoolRootView rootView = GetRootView();
		if (rootView != null && rootView.CurrentChildViewName == ECommonChildViewName.SolarSchoolBehaviorExecute)
		{
			rootView.CloseCurChildView();
		}
	}

	public void CloseFinishedPresentView()
	{
		GetRootView()?.CloseCurChildViewIfNotKeep();
	}

	public void RefreshMapView()
	{
		GetRootView()?.RefreshMapPanel();
	}

	public void PushRootHudHide()
	{
		GetRootView()?.PushHudHide();
	}

	public void PopRootHudHide()
	{
		GetRootView()?.PopHudHide();
	}

	[AsyncStateMachine(typeof(_003COpenHomeViewAsync_003Ed__347))]
	public UniTask OpenHomeViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenHomeViewAsync_003Ed__347 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenHomeViewAsync_003Ed__347>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenLocationViewAsync_003Ed__348))]
	public UniTask OpenLocationViewAsync(int locationId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenLocationViewAsync_003Ed__348 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.locationId = locationId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenLocationViewAsync_003Ed__348>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool TryNotifyConfirmPopupClosed()
	{
		SolarSchoolTaskBase solarSchoolTaskBase = CurrentTaskState?.GetRunningTask();
		if (solarSchoolTaskBase != null && solarSchoolTaskBase.HandlerHasWork)
		{
			solarSchoolTaskBase.ActionSequenceFinished -= OnConfirmPopupSequenceFinished;
			solarSchoolTaskBase.ActionSequenceFinished += OnConfirmPopupSequenceFinished;
			return true;
		}
		return false;
	}

	private void OnConfirmPopupSequenceFinished(SolarSchoolTaskBase task)
	{
		task.ActionSequenceFinished -= OnConfirmPopupSequenceFinished;
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "SolarSchoolConfirmPopupSequenceFinished");
	}

	public bool TryInjectActionToCurrentTask(SolarSchoolActionBase action)
	{
		if (action == null)
		{
			return false;
		}
		return CurrentTaskState?.TryPushActionToCurrentTask(action) ?? false;
	}

	public bool TryInjectTipsPopup(int itemId, int count)
	{
		if (IsInEndingStage)
		{
			return false;
		}
		return TryInjectPopupAction(new Dictionary<string, string>
		{
			["PopupType"] = "Tips",
			["ItemId"] = itemId.ToString(CultureInfo.InvariantCulture),
			["Count"] = count.ToString(CultureInfo.InvariantCulture)
		});
	}

	public bool TryInjectFavorPopup(int roleId, int previousLevel, int finalLevel)
	{
		if (finalLevel <= previousLevel || IsInEndingStage)
		{
			return false;
		}
		return TryInjectPopupAction(new Dictionary<string, string>
		{
			["PopupType"] = "Favor",
			["RoleId"] = roleId.ToString(CultureInfo.InvariantCulture),
			["PreviousLevel"] = previousLevel.ToString(CultureInfo.InvariantCulture),
			["FinalLevel"] = finalLevel.ToString(CultureInfo.InvariantCulture)
		});
	}

	public bool TryInjectBuildPopup(string tipsKey, string iconPath)
	{
		return TryInjectPopupAction(new Dictionary<string, string>
		{
			["PopupType"] = "Build",
			["TipsKey"] = tipsKey,
			["IconPath"] = iconPath
		});
	}

	public bool TryInjectBehaviorDonePopup(int behaviorId, string textKey = "", bool showAttrList = true)
	{
		return TryInjectPopupAction(SolarSchoolPopupAction.CreateBehaviorDonePopupParams(behaviorId, textKey, showAttrList));
	}

	private bool TryInjectAttrRankUpPopup(IReadOnlyList<SolarSchoolAttrRankUpInfo> attributeRankUps)
	{
		return TryInjectPopupAction(SolarSchoolPopupAction.CreateAttrRankUpPopupParams(attributeRankUps));
	}

	private bool TryInjectPopupAction(IReadOnlyDictionary<string, string> parameters)
	{
		SolarSchoolActionBase solarSchoolActionBase = CreateAction(EActivityActionType.SolarSchoolPopup, parameters);
		if (solarSchoolActionBase != null && TryInjectActionToCurrentTask(solarSchoolActionBase))
		{
			return true;
		}
		return false;
	}

	public bool GmRunActionNow(int actionId)
	{
		return false;
	}

	public bool GmSetBehaviorForcedResult(int behaviorId, bool? forcedResult)
	{
		return false;
	}

	public bool GmSetAllFavorMax()
	{
		return false;
	}

	public UniTask<bool> GmEnterEnding()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.FromResult<bool>(false);
	}

	public UniTask<bool> GmJumpToDay(int dayIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.FromResult<bool>(false);
	}

	private void AbortCurrentStateTask()
	{
		CurrentTaskState?.AbortCurrentTask();
	}

	[AsyncStateMachine(typeof(_003CSwitchToSaveAsync_003Ed__366))]
	public UniTask<bool> SwitchToSaveAsync(int activityId, int slotId, SolarSchoolSavePb save)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchToSaveAsync_003Ed__366 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.activityId = activityId;
		obj.slotId = slotId;
		obj.save = save;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchToSaveAsync_003Ed__366>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitTimerSystem()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		if (TimerHandle != null)
		{
			ClearTimerHandle();
		}
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTick, 20f, 1f, (Stat)null, (string)null, true);
	}

	private void OnTick(float deltaTime)
	{
		StageFsm?.Tick(deltaTime);
		FlushAttrRankUps();
	}

	private void ClearTimerSystem()
	{
		ClearTimerHandle();
	}

	private void ClearTimerHandle()
	{
		if (TimerSystem.GameplayTimeInstance.Has(TimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	public bool HasLocalRecord(ESolarSchoolLocalRecordType recordType, int recordId)
	{
		if (!CheckLocalRecordKey(recordType, recordId))
		{
			return false;
		}
		if (CurrentLocalRecord.Records.TryGetValue(recordType, out HashSet<int> value))
		{
			return value.Contains(recordId);
		}
		return false;
	}

	public bool MarkLocalRecord(ESolarSchoolLocalRecordType recordType, int recordId)
	{
		if (!CheckLocalRecordKey(recordType, recordId))
		{
			return false;
		}
		if (CurrentLocalRecord.Records.TryGetValue(recordType, out HashSet<int> value) && value.Contains(recordId))
		{
			return true;
		}
		CurrentLocalRecord = SolarSchoolUtils.AddLocalRecord(CurrentLocalRecord, recordType, recordId);
		return true;
	}

	private bool CheckLocalRecordKey(ESolarSchoolLocalRecordType recordType, int recordId)
	{
		if (recordType != ESolarSchoolLocalRecordType.None)
		{
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("recordType", recordType);
		buffer[1] = ("recordId", recordId);
		instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 操作本地记录失败：记录键非法", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	public void RegisterRecordData(SolarSchoolRecordBase data)
	{
		RecordDataSet.Add(data);
	}

	public void LoadRecord(SolarSchoolSaveGamePb gameData)
	{
		foreach (SolarSchoolRecordBase item in RecordDataSet)
		{
			item.Deserialize(gameData);
		}
	}

	private void RestoreRuntimeAfterLoad()
	{
		RebuildSpecialItemBonuses();
		ReconcileFavorPermanentBuffs();
		RebuildActiveBuffDerivedEffects(silentAttributeChanges: true);
		ShopData.Refresh(ActivityId, TimeData.GetCurrentWeek());
		ScheduleData.EnsureWeekInstanceIdsSaved(TimeData.CurrentMondayDayIndex);
		SolarSchoolSpecialBehaviorCenter.Instance.RestoreFromSave(ActivityId);
		RestoreWeekScheduleFromSave();
		ShopData.Refresh(ActivityId, TimeData.GetCurrentWeek());
		SolarSchoolQuestCenter.Instance.RestoreFromSave(ActivityId);
		PlayerData.MarkWeeklyRewardSettled(TimeData.CurrentMondayDayIndex);
	}

	private void RebuildSpecialItemBonuses()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<ESolarSchoolSecondAttr, int> dictionary = new Dictionary<ESolarSchoolSecondAttr, int>();
		foreach (SolarSchoolItem item3 in SolarSchoolConfig.Instance.GetItemListByActivityId(ActivityId))
		{
			SolarSchoolItem current = item3;
			if (current.ItemType != 2 || !InventoryData.HasAcquiredItem(current.Id))
			{
				continue;
			}
			foreach (var itemAttrDelta in GetItemAttrDeltas(current))
			{
				ESolarSchoolSecondAttr item = itemAttrDelta.Attr;
				int item2 = itemAttrDelta.Delta;
				dictionary[item] = dictionary.GetValueOrDefault(item, 0) + item2;
			}
		}
		PlayerData.ReplaceAttrBonuses(dictionary);
	}

	private void RebuildActiveBuffDerivedEffects(bool silentAttributeChanges)
	{
		Dictionary<(int, int), int> effectValues = new Dictionary<(int, int), int>();
		foreach (int activeBuffId in PlayerData.GetActiveBuffIds())
		{
			if (!TryPrepareBuff(activeBuffId, out SolarSchoolBuff _, out List<BuffEffectInfo> effects, out string error))
			{
				PlayerData.RemoveBuff(activeBuffId);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("buffId", activeBuffId);
				buffer[1] = ("error", error);
				instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 活动 Buff 配置失效，已从运行态移除", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			foreach (BuffEffectInfo item in effects)
			{
				if (item.BehaviorIds.Length == 0)
				{
					AccumulateBuffEffect(effectValues, item.Type, 0, item.Value);
					continue;
				}
				int[] behaviorIds = item.BehaviorIds;
				foreach (int behaviorId in behaviorIds)
				{
					AccumulateBuffEffect(effectValues, item.Type, behaviorId, item.Value);
				}
			}
		}
		PlayerData.ReplaceBuffEffects(effectValues, silentAttributeChanges);
	}

	private static void AccumulateBuffEffect(Dictionary<(int Type, int BehaviorId), int> effectValues, int type, int behaviorId, int value)
	{
		(int, int) key = (type, behaviorId);
		int num = effectValues.GetValueOrDefault(key, 0) + value;
		if (num == 0)
		{
			effectValues.Remove(key);
		}
		else
		{
			effectValues[key] = num;
		}
	}

	private void RestoreWeekScheduleFromSave()
	{
		if (TimeData.DayOfWeek == DayOfWeek.Monday)
		{
			ScheduleData.SaveWeekInstanceIds(TimeData.DayIndex);
			SetScheduleFromSpan(TimeData.DayIndex);
			LastResetMondayDayIndex = TimeData.CurrentMondayDayIndex;
		}
	}

	public SolarSchoolSavePb BuildSavePb()
	{
		SolarSchoolSavePb val = SolarSchoolSavePb.Create();
		val.ActivityId = ActivityId;
		val.Version = SolarSchoolConfig.Instance.GetParamInt(ActivityId, "SolarSchoolCsCheckResVersion");
		val.TraceId = TraceId;
		val.Preview = BuildSavePreviewPb();
		val.Game = BuildSaveGamePb();
		return val;
	}

	private SolarSchoolSaveGamePb BuildSaveGamePb()
	{
		SolarSchoolSaveGamePb val = SolarSchoolSaveGamePb.Create();
		foreach (SolarSchoolRecordBase item in RecordDataSet)
		{
			item.Serialize(val);
		}
		return val;
	}

	private SolarSchoolSavePreviewPb BuildSavePreviewPb()
	{
		SolarSchoolSavePreviewPb val = SolarSchoolSavePreviewPb.Create();
		val.CycleCount = CycleCount;
		val.GameDay = TimeData.DayIndex;
		ESolarSchoolSecondAttr[] values = Enum.GetValues<ESolarSchoolSecondAttr>();
		foreach (ESolarSchoolSecondAttr eSolarSchoolSecondAttr in values)
		{
			if (eSolarSchoolSecondAttr != ESolarSchoolSecondAttr.None)
			{
				SolarSchoolAttrPb val2 = SolarSchoolAttrPb.Create();
				val2.AttrType = (SolarSchoolAttrType)eSolarSchoolSecondAttr;
				val2.Value = PlayerData.GetAttr(eSolarSchoolSecondAttr);
				val.Attr.Add(val2);
			}
		}
		return val;
	}

	public void CaptureWeekSnapshot(SolarSchoolSaveReason reason, bool uploadAutoSave = true, Action<bool>? onUploadFinish = null)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Invalid comparison between Unknown and I4
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		if (!InGamePlay)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 定格存档快照失败：游戏未开始", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CurWeekSnapshot = BuildSavePb();
		WeekSnapshotLocalRecord = SolarSchoolUtils.CloneLocalSlot(CurrentLocalRecord);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("dayIndex", TimeData.DayIndex);
		buffer[1] = ("cycleCount", CycleCount);
		buffer[2] = ("reason", reason);
		instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 已定格本周存档快照", (ReadOnlySpan<(string, object)>)buffer);
		if (uploadAutoSave)
		{
			if ((int)reason == 2)
			{
				SolarSchoolController.Instance.DiscardPendingSyncBeforeNewCycle();
			}
			else
			{
				SolarSchoolController.Instance.FlushBatchSync();
			}
			SolarSchoolController.Instance.SendAutoSave(reason, onUploadFinish);
		}
	}

	private int CreateTraceId()
	{
		return (int)TimeUtil.Instance.GetServerTime();
	}

	public SolarSchoolSavePb? GetWeekSnapshot()
	{
		return CurWeekSnapshot;
	}

	public SolarSchoolSlotLocalData GetWeekLocalRecordSnapshot()
	{
		return SolarSchoolUtils.CloneLocalSlot(WeekSnapshotLocalRecord);
	}

	public static SolarSchoolGamePlayModel GetOrCreateInstance()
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
		_Instance = new SolarSchoolGamePlayModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SolarSchoolGamePlayModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
