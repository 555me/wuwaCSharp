using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.LevelConditions;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.MusicalInstrument;

public class GuqinSubController : MusicalInstrumentSubController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateView_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public GuqinSubController _003C_003E4__this;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuqinSubController guqinSubController = _003C_003E4__this;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.ChineseZitherView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CCreateView_003Ed__40>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				int? result = val.GetResult();
				guqinSubController.ViewId = result;
				hasValue = guqinSubController.ViewId.HasValue;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(hasValue);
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
	private struct _003CEnsureBattleViewReset_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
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
				if (!UiManager.Instance.IsViewOpen(EUiViewName.BattleView))
				{
					CustomPromise resetBattleViewPromise = new CustomPromise();
					UiManager.Instance.ResetToBattleView((bool _) =>
					{
						resetBattleViewPromise.SetResult();
					});
					UniTask promise = resetBattleViewPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureBattleViewReset_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00a0;
				}
				goto end_IL_0007;
				IL_00a0:
				val.GetResult();
				Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:进入-BattleView已重置", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CEnterInternal_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public GuqinSubController _003C_003E4__this;

		public MusicalInstrumentQteData qteData;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_034b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_039e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03be: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_032d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuqinSubController guqinSubController = _003C_003E4__this;
			bool result;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				bool flag;
				GuQinActivityParam value;
				string uiCameraId;
				switch (num)
				{
				default:
					if (!guqinSubController.CheckAborted() && (qteData != null || !guqinSubController.CheckRestrictedWithTip()))
					{
						val3 = guqinSubController.EnsureBattleViewReset();
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterInternal_003Ed__23>(ref val2, ref this);
							return;
						}
						goto IL_00a6;
					}
					result = false;
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011f;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ee;
				case 3:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02a0;
				case 4:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0362;
				case 5:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_02a0:
					val2.GetResult();
					goto IL_02a7;
					IL_01ee:
					val2.GetResult();
					Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:进入-已到Start段", default(ReadOnlySpan<(string, object)>));
					if (!guqinSubController.CheckAborted())
					{
						float currentMontageBlendInTime = guqinSubController.GetCurrentMontageBlendInTime();
						if (currentMontageBlendInTime > 0f)
						{
							val3 = TimerSystem.Instance.Wait(currentMontageBlendInTime * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null);
							val2 = val3.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterInternal_003Ed__23>(ref val2, ref this);
								return;
							}
							goto IL_02a0;
						}
						goto IL_02a7;
					}
					result = false;
					goto end_IL_000e;
					IL_011f:
					flag = val.GetResult();
					goto IL_0132;
					IL_0132:
					if (flag)
					{
						val3 = guqinSubController.WaitMontageSection(CharacterNameDefines.Instance.START_SECTION);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterInternal_003Ed__23>(ref val2, ref this);
							return;
						}
						goto IL_01ee;
					}
					value = ConfigGuQinActivityParamById.GetConfig(111400001, true).Value;
					uiCameraId = value.UiCameraId;
					guqinSubController.CameraHandle = UiCameraModel.Instance.PushCameraHandleByHandleName(uiCameraId, blend: false);
					guqinSubController.CurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
					guqinSubController.PlayQtePreMontage();
					result = false;
					goto end_IL_000e;
					IL_00a6:
					val2.GetResult();
					if (!guqinSubController.CheckAborted())
					{
						if (qteData == null)
						{
							val = guqinSubController.PrepareNormalEnter().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterInternal_003Ed__23>(ref val, ref this);
								return;
							}
							goto IL_011f;
						}
						flag = guqinSubController.PrepareQteEnter();
						goto IL_0132;
					}
					result = false;
					goto end_IL_000e;
					IL_02a7:
					if (!guqinSubController.CheckAborted())
					{
						LevelLoadingController.Instance.CloseLoading((qteData == null) ? ELoadingReason.MusicalInstrument : ELoadingReason.Common, "GuqinSubController.Enter", null, 0.5f);
						Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:进入-黑幕已关闭", default(ReadOnlySpan<(string, object)>));
						val3 = guqinSubController.WaitMontageSection(CharacterNameDefines.Instance.LOOP_SECTION);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterInternal_003Ed__23>(ref val2, ref this);
							return;
						}
						goto IL_0362;
					}
					result = false;
					goto end_IL_000e;
					IL_0362:
					val2.GetResult();
					Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:进入-已到Loop段", default(ReadOnlySpan<(string, object)>));
					if (!guqinSubController.CheckAborted())
					{
						val = guqinSubController.CreateView().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterInternal_003Ed__23>(ref val, ref this);
							return;
						}
						break;
					}
					result = false;
					goto end_IL_000e;
				}
				bool result2 = val.GetResult();
				if (guqinSubController.CheckAborted())
				{
					result = false;
				}
				else if (!result2)
				{
					Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:进入-打开界面失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:进入完成", default(ReadOnlySpan<(string, object)>));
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
	private struct _003COnEnter_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public GuqinSubController _003C_003E4__this;

		private MusicalInstrumentQteData _003CqteData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuqinSubController guqinSubController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e0;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0165;
				}
				_003CqteData_003E5__2 = guqinSubController.GetSubModel()?.GetQteData();
				if (!guqinSubController.CheckAborted() && (_003CqteData_003E5__2 != null || !guqinSubController.CheckRestrictedWithTip()))
				{
					guqinSubController.LockInput();
					guqinSubController.AddExitEvents();
					UniTask val3 = LevelLoadingController.Instance.WaitOpenLoading((_003CqteData_003E5__2 == null) ? ELoadingReason.MusicalInstrument : ELoadingReason.Common, ELoadingPerform.CameraFade, "GuqinSubController.Enter", 0.5f);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnEnter_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00e0;
				}
				result = false;
				goto end_IL_000e;
				IL_00e0:
				val.GetResult();
				Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:进入-黑幕已打开", default(ReadOnlySpan<(string, object)>));
				val2 = guqinSubController.EnterInternal(_003CqteData_003E5__2).GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnEnter_003Ed__17>(ref val2, ref this);
					return;
				}
				goto IL_0165;
				IL_0165:
				bool result2 = val2.GetResult();
				if (!result2)
				{
					guqinSubController.RollbackEnter(_003CqteData_003E5__2);
				}
				result = result2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CqteData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CqteData_003E5__2 = null;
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
	private struct _003COnExit_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public GuqinSubController _003C_003E4__this;

		private MusicalInstrumentQteData _003CqteData_003E5__2;

		private float? _003CendTime_003E5__3;

		private float _003CblendOutTime_003E5__4;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_0450: Unknown result type (might be due to invalid IL or missing references)
			//IL_0455: Unknown result type (might be due to invalid IL or missing references)
			//IL_045d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0505: Unknown result type (might be due to invalid IL or missing references)
			//IL_050a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0512: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0412: Unknown result type (might be due to invalid IL or missing references)
			//IL_0417: Unknown result type (might be due to invalid IL or missing references)
			//IL_041b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0420: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0435: Unknown result type (might be due to invalid IL or missing references)
			//IL_0437: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuqinSubController guqinSubController = _003C_003E4__this;
			bool result;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				Log instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer;
				switch (num)
				{
				default:
					_003CqteData_003E5__2 = guqinSubController.GetSubModel()?.GetQteData();
					Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:退出开始", new ReadOnlySpan<(string, object)>(("HasQte", (object)(_003CqteData_003E5__2 != null))));
					guqinSubController.RemoveExitEvents();
					guqinSubController.CancelWaitMontage();
					guqinSubController.DestroyView();
					if (_003CqteData_003E5__2 == null)
					{
						ItemInfo value = InventoryConfig.Instance.GetItemConfig(80700051).Value;
						int restrictConditionGroupId = value.RestrictConditionGroupId;
						LevelConditionRegistry.Instance.UnRegisterConditionGroup(restrictConditionGroupId, guqinSubController.ConditionPassCallback);
						if (guqinSubController.IsEntityOnStage())
						{
							guqinSubController.EndSkill();
							val3 = guqinSubController.WaitMontageSection(CharacterNameDefines.Instance.END_SECTION);
							val2 = val3.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExit_003Ed__43>(ref val2, ref this);
								return;
							}
							goto IL_0142;
						}
						goto IL_029e;
					}
					if (guqinSubController.IsEntityOnStage())
					{
						guqinSubController.PlayQtePostMontage();
						val3 = guqinSubController.WaitQteAudioFinish();
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExit_003Ed__43>(ref val2, ref this);
							return;
						}
						goto IL_01da;
					}
					goto IL_0201;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0142;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01da;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0277;
				case 3:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0343;
				case 4:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_046c;
				case 5:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0521;
					}
					IL_01da:
					val2.GetResult();
					Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:退出-QTE音频已结束", default(ReadOnlySpan<(string, object)>));
					goto IL_0201;
					IL_0201:
					if (guqinSubController.IsEntityOnStage())
					{
						guqinSubController.PlayQteEndSection();
						val3 = guqinSubController.WaitMontageSection(CharacterNameDefines.Instance.END_SECTION);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExit_003Ed__43>(ref val2, ref this);
							return;
						}
						goto IL_0277;
					}
					goto IL_029e;
					IL_0521:
					val.GetResult();
					Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:退出-服务器已应答", default(ReadOnlySpan<(string, object)>));
					LevelLoadingController.Instance.CloseLoading(ELoadingReason.MusicalInstrument, "GuqinSubController.Exit", null, 0.5f);
					break;
					IL_0343:
					val2.GetResult();
					instance = Log.Instance;
					buffer = default;
					buffer[0] = ("EndTime", _003CendTime_003E5__3);
					buffer[1] = ("BlendOutTime", _003CblendOutTime_003E5__4);
					instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:退出-已到淡出位置", (ReadOnlySpan<(string, object)>)buffer);
					goto IL_03b4;
					IL_0277:
					val2.GetResult();
					Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:退出-已到End段", default(ReadOnlySpan<(string, object)>));
					goto IL_029e;
					IL_029e:
					_003CendTime_003E5__3 = guqinSubController.GetMontageSectionEndTime(CharacterNameDefines.Instance.END_SECTION);
					_003CblendOutTime_003E5__4 = guqinSubController.GetCurrentMontageBlendOutTime();
					if (_003CendTime_003E5__3.HasValue)
					{
						val3 = guqinSubController.WaitMontagePosition(_003CendTime_003E5__3.Value - _003CblendOutTime_003E5__4 - 0.5f);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExit_003Ed__43>(ref val2, ref this);
							return;
						}
						goto IL_0343;
					}
					goto IL_03b4;
					IL_0142:
					val2.GetResult();
					Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:退出-已到End段", default(ReadOnlySpan<(string, object)>));
					goto IL_029e;
					IL_03b4:
					if (EventSystem.Instance.Has<int, int>(EEventName.OnSkillEnd, guqinSubController.OnSkillEnd))
					{
						EventSystem.Instance.Remove<int, int>(EEventName.OnSkillEnd, guqinSubController.OnSkillEnd);
					}
					val3 = LevelLoadingController.Instance.WaitOpenLoading((_003CqteData_003E5__2 == null) ? ELoadingReason.MusicalInstrument : ELoadingReason.Common, ELoadingPerform.CameraFade, "GuqinSubController.Exit", 0.5f);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExit_003Ed__43>(ref val2, ref this);
						return;
					}
					goto IL_046c;
					IL_046c:
					val2.GetResult();
					Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:退出-黑幕已打开", default(ReadOnlySpan<(string, object)>));
					if (_003CqteData_003E5__2 != null)
					{
						UiCameraModel.Instance.PopCameraHandle(guqinSubController.CameraHandle);
					}
					guqinSubController.HandleBattleViewVisible(visible: true);
					guqinSubController.UnlockInput();
					if (_003CqteData_003E5__2 == null)
					{
						val = guqinSubController.RequestPlayState((ZitherOpState)1).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnExit_003Ed__43>(ref val, ref this);
							return;
						}
						goto IL_0521;
					}
					if (guqinSubController.IsEntityOnStage())
					{
						GeneralLogicTreeController.Instance.RequestFinishUiGameplay((UiGamePlayType)11, $"{_003CqteData_003E5__2.QteId}");
					}
					else
					{
						LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "GuqinSubController.Exit", null, 0.5f);
					}
					guqinSubController.GetSubModel()?.ClearQteData();
					break;
				}
				Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:退出完成", default(ReadOnlySpan<(string, object)>));
				result = true;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CqteData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CqteData_003E5__2 = null;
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
	private struct _003CPrepareNormalEnter_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public GuqinSubController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuqinSubController guqinSubController = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_015d;
					}
					val = guqinSubController.RequestPlayState((ZitherOpState)0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareNormalEnter_003Ed__21>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:进入-服务器应答", new ReadOnlySpan<(string, object)>(("Success", (object)result)));
				if (!result)
				{
					result2 = false;
				}
				else
				{
					guqinSubController.IsServerEntered = true;
					if (guqinSubController.CheckAborted() || guqinSubController.CheckRestrictedWithTip())
					{
						result2 = false;
					}
					else
					{
						guqinSubController.HandleBattleViewVisible(visible: false);
						if (guqinSubController.CaptureCurrentEntity())
						{
							EventSystem.Instance.Add<int, int>(EEventName.OnSkillEnd, guqinSubController.OnSkillEnd);
							val = guqinSubController.UseSkill().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareNormalEnter_003Ed__21>(ref val, ref this);
								return;
							}
							goto IL_015d;
						}
						result2 = false;
					}
				}
				goto end_IL_000e;
				IL_015d:
				if (!val.GetResult())
				{
					result2 = false;
				}
				else
				{
					guqinSubController.IsSkillStarted = true;
					Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:进入-技能已释放", default(ReadOnlySpan<(string, object)>));
					ItemInfo value = InventoryConfig.Instance.GetItemConfig(80700051).Value;
					int restrictConditionGroupId = value.RestrictConditionGroupId;
					guqinSubController.ConditionPassCallback = new ConditionPassCallback(guqinSubController.OnRestrictConditionCallback);
					LevelConditionRegistry.Instance.RegisterConditionGroup(restrictConditionGroupId, guqinSubController.ConditionPassCallback);
					result2 = true;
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
	private struct _003CRequestPlayState_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ZitherOpState state;

		private Awaiter<IMessage> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						goto IL_00db;
					}
					ZitherPlayStateRequest val = ZitherPlayStateRequest.Create();
					val.State = state;
					val2 = Net.Instance.CallAsync((ERequestMessageId)18062, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestPlayState_003Ed__58>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ZitherPlayStateResponse val3 = (ZitherPlayStateResponse)val2.GetResult();
				GameModePromise loadTeamPromise = default;
				bool flag;
				if (val3 == null)
				{
					result = false;
				}
				else
				{
					if (!ErrorCodeController.Instance.CheckErrorCode(val3.ErrCode, (EResponseMessageId)18455))
					{
						loadTeamPromise = SceneTeamModel.Instance.LoadTeamPromise;
						if (loadTeamPromise != null)
						{
							flag = false;
							goto IL_00db;
						}
						goto IL_0174;
					}
					result = false;
				}
				goto end_IL_0007;
				IL_00db:
				try
				{
					Awaiter<bool> val4;
					if (num != 1)
					{
						val4 = loadTeamPromise.Promise.GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestPlayState_003Ed__58>(ref val4, ref this);
							return;
						}
					}
					else
					{
						val4 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
					}
					flag = val4.GetResult();
				}
				catch
				{
					flag = false;
				}
				if (flag)
				{
					goto IL_0174;
				}
				Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:等待编队期间场景或模式已切换", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_0007;
				IL_0174:
				result = true;
				end_IL_0007:;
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
	private struct _003CUseSkill_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cc;
				}
				EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
				bool flag;
				if (getCurrentEntity != null && getCurrentEntity.Valid && getCurrentEntity.Entity != null)
				{
					CharacterSkillComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterSkillComponent>();
					flag = component != null;
					if (flag)
					{
						val = component.BeginSkillAsync(800030).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUseSkill_003Ed__44>(ref val, ref this);
							return;
						}
						goto IL_00cc;
					}
					goto IL_00d5;
				}
				Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:获取不到当前实体", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_0007;
				IL_00cc:
				flag = val.GetResult();
				goto IL_00d5;
				IL_00d5:
				bool flag2 = flag;
				if (!flag2)
				{
					Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:弹琴技能释放失败", default(ReadOnlySpan<(string, object)>));
				}
				result = flag2;
				end_IL_0007:;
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
	private struct _003CWaitMontagePosition_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuqinSubController _003C_003E4__this;

		public float targetPosition;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Expected Obj, but got Unknown
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Expected Obj, but got Unknown
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuqinSubController guqinSubController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014f;
				}
				GuqinSubController guqinSubController2 = _003C_003E4__this;
				float targetPosition = this.targetPosition;
				if (!(targetPosition <= 0f) && !guqinSubController.IsSkillEnded && guqinSubController.IsEntityOnStage())
				{
					EntityHandle? currentEntity = guqinSubController.CurrentEntity;
					object obj;
					if (currentEntity == null)
					{
						obj = null;
					}
					else
					{
						WorldEntity? entity = currentEntity.Entity;
						obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAnimationComponent>() : null);
					}
					CharacterAnimationComponent characterAnimationComponent = (CharacterAnimationComponent)obj;
					if (characterAnimationComponent != null)
					{
						guqinSubController.CancelWaitMontage();
						CustomPromise val2 = (guqinSubController.MontagePromise = new CustomPromise());
						UAnimInstance animInst = characterAnimationComponent.MainAnimInstance;
						bool played = false;
						guqinSubController.MontageTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
						{
							UAnimInstance val3 = animInst;
							UAnimMontage val4 = ((val3 != null) ? val3.GetCurrentActiveMontage() : null);
							if (val4 == null || animInst == null)
							{
								if (played)
								{
									guqinSubController2.CancelWaitMontage();
								}
							}
							else
							{
								played = true;
								if (animInst.Montage_GetPosition(val4) >= targetPosition)
								{
									guqinSubController2.CancelWaitMontage();
								}
							}
						}), 20f, 1f, (Stat)null, (string)null, true);
						UniTask promise = val2.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitMontagePosition_003Ed__53>(ref val, ref this);
							return;
						}
						goto IL_014f;
					}
					Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:获取不到动画组件", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_014f:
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
	private struct _003CWaitMontageSection_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuqinSubController _003C_003E4__this;

		public FName sectionName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected Obj, but got Unknown
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Expected Obj, but got Unknown
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuqinSubController guqinSubController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013d;
				}
				GuqinSubController guqinSubController2 = _003C_003E4__this;
				FName sectionName = this.sectionName;
				if (!guqinSubController.IsSkillEnded && guqinSubController.IsEntityOnStage())
				{
					EntityHandle? currentEntity = guqinSubController.CurrentEntity;
					object obj;
					if (currentEntity == null)
					{
						obj = null;
					}
					else
					{
						WorldEntity? entity = currentEntity.Entity;
						obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAnimationComponent>() : null);
					}
					CharacterAnimationComponent characterAnimationComponent = (CharacterAnimationComponent)obj;
					if (characterAnimationComponent != null)
					{
						guqinSubController.CancelWaitMontage();
						CustomPromise val2 = (guqinSubController.MontagePromise = new CustomPromise());
						UAnimInstance animInst = characterAnimationComponent.MainAnimInstance;
						bool played = false;
						guqinSubController.MontageTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
						{
							//IL_0040: Unknown result type (might be due to invalid IL or missing references)
							//IL_0045: Unknown result type (might be due to invalid IL or missing references)
							//IL_0049: Unknown result type (might be due to invalid IL or missing references)
							UAnimInstance val3 = animInst;
							UAnimMontage val4 = ((val3 != null) ? val3.GetCurrentActiveMontage() : null);
							if (val4 == null || animInst == null)
							{
								if (played)
								{
									guqinSubController2.CancelWaitMontage();
								}
							}
							else
							{
								played = true;
								FName val5 = animInst.Montage_GetCurrentSection(val4);
								if (val5.Equals(sectionName))
								{
									guqinSubController2.CancelWaitMontage();
								}
							}
						}), 20f, 1f, (Stat)null, (string)null, true);
						UniTask promise = val2.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitMontageSection_003Ed__50>(ref val, ref this);
							return;
						}
						goto IL_013d;
					}
					Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:获取不到动画组件", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_013d:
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
	private struct _003CWaitQteAudioFinish_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuqinSubController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected Obj, but got Unknown
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuqinSubController guqinSubController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010a;
				}
				string text = guqinSubController.GetSubModel()?.GetQteData()?.AudioEvent;
				if (!string.IsNullOrEmpty(text))
				{
					CustomPromise promise = new CustomPromise();
					AudioSystem.Instance.PostEvent(text, (AActor)null, (Nullable)new PostEventArgs
					{
						CallbackMask = (ECallbackMask)1,
						CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
						{
							//IL_0000: Unknown result type (might be due to invalid IL or missing references)
							if ((int)callbackType == 0)
							{
								promise.SetResult();
							}
						}
					});
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitQteAudioFinish_003Ed__47>(ref val, ref this);
						return;
					}
					goto IL_010a;
				}
				Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:获取不到QTE音频事件", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_010a:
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

	private const int SKILL_ID = 800030;

	private const int ACTIVITYID = 111400001;

	private const string END_GUQIN_TAG_NAME = "系统.活动.弹琴玩法.结束弹琴";

	private const float BLACK_FADE_TIME = 0.5f;

	private CustomPromise? MontagePromise;

	private TimerHandle? MontageTimer;

	private UiCameraHandleData? CameraHandle;

	private int? ViewId;

	private ConditionPassCallback ConditionPassCallback;

	private EntityHandle? CurrentEntity;

	private bool IsSkillEnded;

	private bool IsEnterCancelled;

	private bool IsSkillStarted;

	private bool IsServerEntered;

	public override EInstrumentType GetType()
	{
		return (EInstrumentType)0;
	}

	private string? GetAbortReason()
	{
		GameModeModel instance = GameModeModel.Instance;
		if (!instance.WorldDone)
		{
			return "世界未就绪";
		}
		if (instance.IsTeleport)
		{
			return "传送中";
		}
		if (instance.ChangeModeState)
		{
			return "切换世界模式中";
		}
		if (IsEnterCancelled)
		{
			return "进入已被取消";
		}
		if (IsEntityChanged())
		{
			return "弹琴实体已被换下";
		}
		if (IsSkillStarted && !IsSkillPlaying())
		{
			return "弹琴技能已被打断";
		}
		return null;
	}

	private bool CheckAborted()
	{
		string abortReason = GetAbortReason();
		if (abortReason == null)
		{
			return false;
		}
		Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:进入中止", new ReadOnlySpan<(string, object)>(("Reason", (object)abortReason)));
		return true;
	}

	[AsyncStateMachine(typeof(_003COnEnter_003Ed__17))]
	public override UniTask<bool> OnEnter(MusicalInstrumentEnterParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnEnter_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnEnter_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void CancelEnter()
	{
		IsEnterCancelled = true;
		EndSkill();
		CancelWaitMontage();
	}

	private bool CheckRestrictedWithTip()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo value = InventoryConfig.Instance.GetItemConfig(80700051).Value;
		int restrictConditionGroupId = value.RestrictConditionGroupId;
		if (restrictConditionGroupId <= 0)
		{
			return false;
		}
		if (!LevelGeneralController.Instance.CheckCondition(restrictConditionGroupId.ToString(), null, false))
		{
			return false;
		}
		Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:进入-限制条件已满足,取消进入", new ReadOnlySpan<(string, object)>(("ConditionGroupId", (object)restrictConditionGroupId)));
		string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(restrictConditionGroupId);
		if (conditionGroupHintText != null)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(conditionGroupHintText);
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CEnsureBattleViewReset_003Ed__20))]
	private UniTask EnsureBattleViewReset()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureBattleViewReset_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureBattleViewReset_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareNormalEnter_003Ed__21))]
	private UniTask<bool> PrepareNormalEnter()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareNormalEnter_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareNormalEnter_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool PrepareQteEnter()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		HandleBattleViewVisible(visible: false);
		GuQinActivityParam value = ConfigGuQinActivityParamById.GetConfig(111400001, true).Value;
		string uiCameraId = value.UiCameraId;
		CameraHandle = UiCameraModel.Instance.PushCameraHandleByHandleName(uiCameraId, blend: false);
		if (!CaptureCurrentEntity())
		{
			return false;
		}
		PlayQtePreMontage();
		return true;
	}

	[AsyncStateMachine(typeof(_003CEnterInternal_003Ed__23))]
	private UniTask<bool> EnterInternal(MusicalInstrumentQteData? qteData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterInternal_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.qteData = qteData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterInternal_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RollbackEnter(MusicalInstrumentQteData? qteData)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		RemoveExitEvents();
		if (IsServerEntered)
		{
			UniTaskExtensions.Forget<bool>(RequestPlayState((ZitherOpState)1));
			IsServerEntered = false;
		}
		if (EventSystem.Instance.Has<int, int>(EEventName.OnSkillEnd, OnSkillEnd))
		{
			EventSystem.Instance.Remove<int, int>(EEventName.OnSkillEnd, OnSkillEnd);
		}
		EndSkill();
		CancelWaitMontage();
		DestroyView();
		if (qteData == null)
		{
			if (ConditionPassCallback != null)
			{
				ItemInfo value = InventoryConfig.Instance.GetItemConfig(80700051).Value;
				int restrictConditionGroupId = value.RestrictConditionGroupId;
				LevelConditionRegistry.Instance.UnRegisterConditionGroup(restrictConditionGroupId, ConditionPassCallback);
			}
		}
		else if (CameraHandle != null)
		{
			PlayQteEndSection();
			UiCameraModel.Instance.PopCameraHandle(CameraHandle);
			CameraHandle = null;
		}
		HandleBattleViewVisible(visible: true);
		LevelLoadingController.Instance.CloseLoading((qteData == null) ? ELoadingReason.MusicalInstrument : ELoadingReason.Common, "GuqinSubController.Enter", null, 0.5f);
		UnlockInput();
	}

	private void RefreshInputTag(EInputControllerMainType last, EInputControllerMainType now)
	{
		InputDistributeController.Instance.RefreshInputTag();
	}

	private void LockInput()
	{
		InputManager.Instance.RegisterLockShortcutKeyReason("MusicalInstrument.ChineseZither");
		SetInputRestricted(restricted: true);
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, RefreshInputTag);
		InputDistributeController.Instance.RefreshInputTag();
	}

	private void UnlockInput()
	{
		InputManager.Instance.RemoveLockShortcutKeyReason("MusicalInstrument.ChineseZither");
		SetInputRestricted(restricted: false);
		EventSystem.Instance.Remove<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, RefreshInputTag);
		InputDistributeController.Instance.RefreshInputTag();
	}

	private void SetInputRestricted(bool restricted)
	{
		MusicalInstrumentSubModel subModel = GetSubModel();
		if (subModel == null)
		{
			Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:获取不到SubModel", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			subModel.IsInputRestricted = restricted;
		}
	}

	private void AddExitEvents()
	{
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnFormationChanged);
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Add<int>(EEventName.CharOnRoleDead, OnRoleDead);
		EventSystem.Instance.Add(EEventName.ChangeMode, (Action)OnGameModeChanged);
	}

	private void RemoveExitEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnFormationChanged);
		EventSystem.Instance.Remove<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Remove<int>(EEventName.CharOnRoleDead, OnRoleDead);
		EventSystem.Instance.Remove(EEventName.ChangeMode, (Action)OnGameModeChanged);
	}

	private bool CaptureCurrentEntity()
	{
		CurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (CurrentEntity == null)
		{
			Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:进入-取不到弹琴实体", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	private bool IsEntityOnStage()
	{
		if (CurrentEntity != null)
		{
			return CurrentEntity == SceneTeamModel.Instance.GetCurrentEntity;
		}
		return false;
	}

	private bool IsEntityChanged()
	{
		if (CurrentEntity != null)
		{
			return CurrentEntity != SceneTeamModel.Instance.GetCurrentEntity;
		}
		return false;
	}

	private void OnFormationChanged()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (IsEntityChanged())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Old", CurrentEntity?.Id);
			buffer[1] = ("New", SceneTeamModel.Instance.GetCurrentEntity?.Id);
			instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:弹琴实体已被换下,触发退出", (ReadOnlySpan<(string, object)>)buffer);
			UniTaskExtensions.Forget<bool>(MusicalInstrumentController.Instance.Exit(new MusicalInstrumentExitParam
			{
				Type = GetType()
			}));
		}
	}

	private void OnGameModeChanged()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:世界模式已切换,触发退出", default(ReadOnlySpan<(string, object)>));
		UniTaskExtensions.Forget<bool>(MusicalInstrumentController.Instance.Exit(new MusicalInstrumentExitParam
		{
			Type = GetType()
		}));
	}

	private void OnRestrictConditionCallback(object[]? parameters)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo value = InventoryConfig.Instance.GetItemConfig(80700051).Value;
		int restrictConditionGroupId = value.RestrictConditionGroupId;
		if (restrictConditionGroupId > 0)
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(restrictConditionGroupId);
			if (conditionGroupHintText != null)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId(conditionGroupHintText);
			}
		}
		UniTaskExtensions.Forget<bool>(MusicalInstrumentController.Instance.Exit(new MusicalInstrumentExitParam
		{
			Type = GetType()
		}));
	}

	private void OnTeleportStart(bool loading)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(MusicalInstrumentController.Instance.Exit(new MusicalInstrumentExitParam
		{
			Type = GetType()
		}));
	}

	private void OnRoleDead(int charId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (charId == CurrentEntity?.Id)
		{
			CurrentEntity = null;
			UniTaskExtensions.Forget<bool>(MusicalInstrumentController.Instance.Exit(new MusicalInstrumentExitParam
			{
				Type = GetType()
			}));
		}
	}

	private void OnSkillEnd(int entityId, int skillId)
	{
		if (entityId == CurrentEntity?.Id && skillId == 800030)
		{
			IsSkillEnded = true;
			CancelWaitMontage();
		}
	}

	[AsyncStateMachine(typeof(_003CCreateView_003Ed__40))]
	private UniTask<bool> CreateView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateView_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateView_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyView()
	{
		if (ViewId.HasValue)
		{
			UiManager.Instance.CloseViewById(ViewId.Value);
			ViewId = null;
		}
	}

	private void HandleBattleViewVisible(bool visible)
	{
		if (visible)
		{
			BattleUiModel.Instance.ChildViewData?.ShowBattleView(EBattleUiVisibleReason.UiControl);
			return;
		}
		BattleUiModel.Instance.ChildViewData?.HideBattleView(EBattleUiVisibleReason.UiControl, new List<EBattleUiChild> { EBattleUiChild.GuideTipsView });
	}

	[AsyncStateMachine(typeof(_003COnExit_003Ed__43))]
	public override UniTask<bool> OnExit(MusicalInstrumentExitParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExit_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExit_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUseSkill_003Ed__44))]
	private UniTask<bool> UseSkill()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CUseSkill_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUseSkill_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool IsSkillPlaying()
	{
		EntityHandle? currentEntity = CurrentEntity;
		object obj;
		if (currentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = currentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterSkillComponent>() : null);
		}
		if (obj == null)
		{
			return false;
		}
		return ((BaseSkillComponent)obj).CurrentSkill?.SkillId == 800030;
	}

	private void EndSkill()
	{
		EntityHandle? currentEntity = CurrentEntity;
		object obj;
		if (currentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = currentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterSkillComponent>() : null);
		}
		if (obj == null || ((BaseSkillComponent)obj).CurrentSkill?.SkillId != 800030)
		{
			return;
		}
		EntityHandle? currentEntity2 = CurrentEntity;
		object obj2;
		if (currentEntity2 == null)
		{
			obj2 = null;
		}
		else
		{
			WorldEntity? entity2 = currentEntity2.Entity;
			obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj2;
		if (baseTagComponent == null)
		{
			Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:获取不到Tag组件", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int tagIdByName = GameplayTagUtils.GetTagIdByName("系统.活动.弹琴玩法.结束弹琴");
		if (!baseTagComponent.HasTag(tagIdByName))
		{
			baseTagComponent.AddTag(tagIdByName);
		}
	}

	[AsyncStateMachine(typeof(_003CWaitQteAudioFinish_003Ed__47))]
	private UniTask WaitQteAudioFinish()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitQteAudioFinish_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitQteAudioFinish_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnQteCompleted()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(MusicalInstrumentController.Instance.Exit(new MusicalInstrumentExitParam
		{
			Type = GetType()
		}));
	}

	private void PlayQtePreMontage()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigGuQinActivityParamById.GetConfig(111400001, true);
		if (config.HasValue)
		{
			GuQinActivityParam valueOrDefault = config.GetValueOrDefault();
			string montagePath = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? valueOrDefault.MaleMontagePaths(0) : valueOrDefault.FemaleMontagePaths(0));
			EntityHandle? currentEntity = CurrentEntity;
			object obj;
			if (currentEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = currentEntity.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAnimationComponent>() : null);
			}
			CharacterAnimationComponent characterAnimationComponent = (CharacterAnimationComponent)obj;
			if (characterAnimationComponent == null)
			{
				Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:获取不到动画组件", default(ReadOnlySpan<(string, object)>));
				return;
			}
			characterAnimationComponent.MontageManager.PlayMontage(new IPlayMontageParam
			{
				MontagePath = montagePath,
				InSectionToStartMontageAt = CharacterNameDefines.Instance.START_SECTION
			});
		}
		else
		{
			Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:获取不到活动配置", new ReadOnlySpan<(string, object)>(("ActivityId", (object)111400001)));
		}
	}

	[AsyncStateMachine(typeof(_003CWaitMontageSection_003Ed__50))]
	private UniTask WaitMontageSection(FName sectionName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitMontageSection_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sectionName = sectionName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitMontageSection_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelWaitMontage()
	{
		TimerHandle? montageTimer = MontageTimer;
		if (montageTimer != null && montageTimer.Valid())
		{
			MontageTimer.Remove();
		}
		MontageTimer = null;
		CustomPromise? montagePromise = MontagePromise;
		if (montagePromise != null)
		{
			montagePromise.SetResult();
		}
		MontagePromise = null;
	}

	private float? GetMontageSectionEndTime(FName sectionName)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEntityOnStage())
		{
			return null;
		}
		EntityHandle? currentEntity = CurrentEntity;
		object obj;
		if (currentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = currentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAnimationComponent>() : null);
		}
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			UAnimInstance? mainAnimInstance = ((BaseAnimationComponent)obj).MainAnimInstance;
			obj2 = ((mainAnimInstance != null) ? mainAnimInstance.GetCurrentActiveMontage() : null);
		}
		UAnimMontage val = (UAnimMontage)obj2;
		if (val == null)
		{
			return null;
		}
		TArray<FCompositeSection> compositeSections = val.CompositeSections;
		int num = compositeSections.Num();
		for (int i = 0; i < num; i++)
		{
			FName sectionName2 = compositeSections.Get(i).SectionName;
			if (sectionName2.Equals(sectionName))
			{
				return (i + 1 < num) ? ((FAnimLinkableElement)compositeSections.Get(i + 1)).SegmentBeginTime : ((UAnimSequenceBase)val).SequenceLength;
			}
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CWaitMontagePosition_003Ed__53))]
	private UniTask WaitMontagePosition(float targetPosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitMontagePosition_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetPosition = targetPosition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitMontagePosition_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private float GetCurrentMontageBlendInTime()
	{
		if (!IsEntityOnStage())
		{
			return 0f;
		}
		EntityHandle? currentEntity = CurrentEntity;
		object obj;
		if (currentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = currentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAnimationComponent>() : null);
		}
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			UAnimInstance? mainAnimInstance = ((BaseAnimationComponent)obj).MainAnimInstance;
			obj2 = ((mainAnimInstance != null) ? mainAnimInstance.GetCurrentActiveMontage() : null);
		}
		if (obj2 == null)
		{
			return 0f;
		}
		return ((UAnimMontage)obj2).BlendIn.BlendTime;
	}

	private void PlayQtePostMontage()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigGuQinActivityParamById.GetConfig(111400001, true);
		if (config.HasValue)
		{
			GuQinActivityParam valueOrDefault = config.GetValueOrDefault();
			string montagePath = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? valueOrDefault.MaleMontagePaths(1) : valueOrDefault.FemaleMontagePaths(1));
			EntityHandle? currentEntity = CurrentEntity;
			object obj;
			if (currentEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = currentEntity.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAnimationComponent>() : null);
			}
			CharacterAnimationComponent characterAnimationComponent = (CharacterAnimationComponent)obj;
			if (characterAnimationComponent == null)
			{
				Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:获取不到动画组件", default(ReadOnlySpan<(string, object)>));
				return;
			}
			characterAnimationComponent.MontageManager.PlayMontage(new IPlayMontageParam
			{
				MontagePath = montagePath,
				InSectionToStartMontageAt = CharacterNameDefines.Instance.LOOP_SECTION
			});
		}
		else
		{
			Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:获取不到活动配置", new ReadOnlySpan<(string, object)>(("ActivityId", (object)111400001)));
		}
	}

	private void PlayQteEndSection()
	{
		EntityHandle? currentEntity = CurrentEntity;
		object obj;
		if (currentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = currentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAnimationComponent>() : null);
		}
		CharacterAnimationComponent characterAnimationComponent = (CharacterAnimationComponent)obj;
		if (characterAnimationComponent == null)
		{
			Log.Instance.Info((ELogModule)343, (ELogAuthor)88, "古琴玩法:获取不到动画组件", default(ReadOnlySpan<(string, object)>));
			return;
		}
		characterAnimationComponent.MontageManager.StopMontage(new IStopMontageParam
		{
			Method = EStopMethod.BlendToEndSection
		});
	}

	private float GetCurrentMontageBlendOutTime()
	{
		if (!IsEntityOnStage())
		{
			return 0f;
		}
		EntityHandle? currentEntity = CurrentEntity;
		object obj;
		if (currentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = currentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAnimationComponent>() : null);
		}
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			UAnimInstance? mainAnimInstance = ((BaseAnimationComponent)obj).MainAnimInstance;
			obj2 = ((mainAnimInstance != null) ? mainAnimInstance.GetCurrentActiveMontage() : null);
		}
		if (obj2 == null)
		{
			return 0f;
		}
		return ((UAnimMontage)obj2).BlendOut.BlendTime;
	}

	[AsyncStateMachine(typeof(_003CRequestPlayState_003Ed__58))]
	private UniTask<bool> RequestPlayState(ZitherOpState state)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestPlayState_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.state = state;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestPlayState_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public GuqinView? GetView()
	{
		if (!ViewId.HasValue)
		{
			return null;
		}
		return UiManager.Instance.GetView(ViewId.Value) as GuqinView;
	}

	public void OnGamepadCameraZoom(string axisName, float value)
	{
		if (Info.Instance.IsInGamepad() && GetSubModel()?.GetQteData() == null && !UiManager.Instance.IsViewOpen(EUiViewName.HelpView))
		{
			EntityHandle? currentEntity = CurrentEntity;
			object obj;
			if (currentEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = currentEntity.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterInputComponent>() : null);
			}
			CharacterInputComponent characterInputComponent = (CharacterInputComponent)obj;
			if (characterInputComponent != null)
			{
				float value2 = value * 80f;
				characterInputComponent.HandleInputAxis(EInputAxis.Zoom, value2);
			}
		}
	}
}
