using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.KuroSimpleCombat.PB;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball;

[Controller(0)]
public class PinballController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		public PinballController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballController pinballController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (!(viewName == EUiViewName.PinballMainRootView))
					{
						goto IL_0081;
					}
					val = pinballController.OpenMainRootView().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnOpenSubView_003Ed__5>(ref val, ref this);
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
				goto IL_0081;
				IL_0081:
				result = false;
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
	private struct _003COpenDailyLevelView_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PinballController _003C_003E4__this;

		public bool isFromInstanceDungeon;

		private Awaiter<int?> _003C_003Eu__1;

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
			PinballController pinballController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b1;
				}
				if (!pinballController.IsBlockedEnterPinballMainInMulti())
				{
					PinballMainRootViewOpenParam param = new PinballMainRootViewOpenParam
					{
						ChildView = "PinballDailyLevelView",
						IsFromInstanceDungeon = isFromInstanceDungeon
					};
					val = UiManager.Instance.OpenViewAsync(EUiViewName.PinballMainRootView, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenDailyLevelView_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00b1;
				}
				result = false;
				goto end_IL_000e;
				IL_00b1:
				result = val.GetResult().HasValue;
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
	private struct _003COpenLevelView_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PinballController _003C_003E4__this;

		public int levelId;

		public bool isFromInstanceDungeon;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballController pinballController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c2;
				}
				if (!pinballController.IsBlockedEnterPinballMainInMulti())
				{
					PinballMainRootViewOpenParam param = new PinballMainRootViewOpenParam
					{
						ChildView = "PinballLevelView",
						LevelId = levelId,
						IsFromInstanceDungeon = isFromInstanceDungeon
					};
					val = UiManager.Instance.OpenViewAsync(EUiViewName.PinballMainRootView, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenLevelView_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00c2;
				}
				result = false;
				goto end_IL_000e;
				IL_00c2:
				result = val.GetResult().HasValue;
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
	private struct _003COpenLevelViewByType_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int levelId;

		public PinballController _003C_003E4__this;

		public bool isFromInstanceDungeon;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballController pinballController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				switch (num)
				{
				default:
				{
					Nullable val2 = PinballConfig.Instance?.GetPinballLevelConfigById(levelId);
					if (val2.HasValue)
					{
						PinballLevelConfig value = val2.Value;
						switch ((EPinballLevelShowType)value.Type)
						{
						case EPinballLevelShowType.Tower:
							break;
						case EPinballLevelShowType.Daily:
							goto IL_00f5;
						default:
							goto IL_0163;
						}
						val = pinballController.OpenTowerLevelView(levelId, isFromInstanceDungeon).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLevelViewByType_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_00e8;
					}
					result = false;
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e8;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0156;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0163:
					val = pinballController.OpenLevelView(levelId, isFromInstanceDungeon).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLevelViewByType_003Ed__14>(ref val, ref this);
						return;
					}
					break;
					IL_0156:
					result = val.GetResult();
					goto end_IL_000e;
					IL_00e8:
					result = val.GetResult();
					goto end_IL_000e;
					IL_00f5:
					val = pinballController.OpenDailyLevelView(isFromInstanceDungeon).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLevelViewByType_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0156;
				}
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
	private struct _003COpenMainRootView_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PinballController _003C_003E4__this;

		public IPinballMainRootViewOpenParam openParam;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballController pinballController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a7;
				}
				if (!pinballController.IsBlockedEnterPinballMainInMulti())
				{
					IPinballMainRootViewOpenParam pinballMainRootViewOpenParam = openParam;
					if (pinballMainRootViewOpenParam == null)
					{
						pinballMainRootViewOpenParam = new PinballMainRootViewOpenParam
						{
							ChildView = "PinballMainView"
						};
					}
					val = UiManager.Instance.OpenViewAsync(EUiViewName.PinballMainRootView, pinballMainRootViewOpenParam).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenMainRootView_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_00a7;
				}
				result = false;
				goto end_IL_000e;
				IL_00a7:
				result = val.GetResult().HasValue;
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
	private struct _003COpenMonsterDetailView_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int levelId;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool hasValue;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.PinballMonsterDetailView, levelId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenMonsterDetailView_003Ed__19>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				hasValue = val.GetResult().HasValue;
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
	private struct _003COpenTowerLevelView_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PinballController _003C_003E4__this;

		public int levelId;

		public bool isFromInstanceDungeon;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballController pinballController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c2;
				}
				if (!pinballController.IsBlockedEnterPinballMainInMulti())
				{
					PinballMainRootViewOpenParam param = new PinballMainRootViewOpenParam
					{
						ChildView = "PinballTowerLevelView",
						LevelId = levelId,
						IsFromInstanceDungeon = isFromInstanceDungeon
					};
					val = UiManager.Instance.OpenViewAsync(EUiViewName.PinballMainRootView, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenTowerLevelView_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_00c2;
				}
				result = false;
				goto end_IL_000e;
				IL_00c2:
				result = val.GetResult().HasValue;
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
	private struct _003CPinballRoleLevelUpRequestAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int roleId;

		public int addLevel;

		public int activityId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Expected Obj, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PinballRoleLevelUpRequest val = new PinballRoleLevelUpRequest();
					val.RoleId = roleId;
					val.AddLv = addLevel;
					val2 = Net.Instance.CallAsync((ERequestMessageId)20427, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CPinballRoleLevelUpRequestAsync_003Ed__7>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PinballRoleLevelUpResponse val3 = (PinballRoleLevelUpResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode == 0)
				{
					PinballActivityData activityDataByActivityId = PinballModel.Instance.GetActivityDataByActivityId(activityId);
					if (activityDataByActivityId != null)
					{
						PinballRoleData roleData = activityDataByActivityId.GetRoleData(roleId);
						if (roleData != null)
						{
							roleData.SetLevel(roleData.GetLevel() + addLevel);
							EventSystem.Instance.Emit(EEventName.OnPinballRoleLevelUp, activityId, roleId, addLevel);
						}
					}
					result = true;
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 29568);
					result = false;
				}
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
	private struct _003CPinballWeaponWearRequestAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int roleId;

		public int weaponIncId;

		public int activityId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Expected Obj, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					PinballWeaponWearRequest val = new PinballWeaponWearRequest();
					val.RoleId = roleId;
					val.WeaponInc = weaponIncId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)22578, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CPinballWeaponWearRequestAsync_003Ed__8>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PinballWeaponWearResponse val3 = (PinballWeaponWearResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 17279);
					result = false;
				}
				else
				{
					PinballActivityData activityDataByActivityId = PinballModel.Instance.GetActivityDataByActivityId(activityId);
					if (activityDataByActivityId == null)
					{
						result = false;
					}
					else
					{
						PinballRoleData roleData = activityDataByActivityId.GetRoleData(roleId);
						if (roleData == null)
						{
							result = false;
						}
						else
						{
							PinballWeaponData weaponData = roleData.GetWeaponData();
							PinballWeaponData weaponDataByIncId = activityDataByActivityId.GetWeaponDataByIncId(weaponIncId);
							if (weaponDataByIncId == null)
							{
								result = false;
							}
							else
							{
								int num2 = weaponDataByIncId.RoleId;
								((num2 > 0) ? activityDataByActivityId.GetRoleData(num2) : null)?.SetWeaponData(weaponData);
								roleData.SetWeaponData(weaponDataByIncId);
								weaponDataByIncId.RoleId = roleId;
								if (weaponData != null)
								{
									weaponData.RoleId = num2;
								}
								result = true;
							}
						}
					}
				}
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
	private struct _003CRequestMyRankData_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballController _003C_003E4__this;

		public PinballActivityData activityData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballController pinballController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = pinballController.RequestRankDataList(activityData);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestMyRankData_003Ed__39>(ref val2, ref this);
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
	private struct _003CRequestRankDataList_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballActivityData activityData;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Expected Obj, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Invalid comparison between Unknown and I4
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Invalid comparison between Unknown and I4
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Invalid comparison between Unknown and I4
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0080;
				}
				if (activityData != null)
				{
					PinballFriendRankRequest val2 = PinballFriendRankRequest.Create();
					val = Net.Instance.CallAsync((ERequestMessageId)27697, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRankDataList_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0080;
				}
				goto end_IL_0007;
				IL_0080:
				PinballFriendRankResponse val3 = (PinballFriendRankResponse)val.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode == 1900362)
					{
						if (val3.PlayerSelf != null)
						{
							activityData.SetMyRankData(val3.PlayerSelf);
						}
					}
					else if ((int)val3.ErrorCode == 1900361 || (int)val3.ErrorCode == 1900363)
					{
						activityData.SetRankDataList(new List<PinballRankData>());
						activityData.SetMyRankData(null);
					}
					else if ((int)val3.ErrorCode == 0)
					{
						activityData.SetRankDataList(new List<PinballRankData>((IEnumerable<PinballRankData>)val3.RankData));
						if (val3.PlayerSelf != null)
						{
							activityData.SetMyRankData(val3.PlayerSelf);
						}
					}
				}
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
	private struct _003CRequestTaskReward_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballController _003C_003E4__this;

		public PinballActivityData activityData;

		public int taskId;

		public Action finishCallback;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballController pinballController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = pinballController.RequestTaskRewardByTaskIds(activityData, new List<int> { taskId }, finishCallback);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestTaskReward_003Ed__36>(ref val2, ref this);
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
	private struct _003CRequestTaskRewardByTaskIds_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballActivityData activityData;

		public List<int> taskIds;

		public Action finishCallback;

		private List<int> _003CvalidIds_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Expected Obj, but got Unknown
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fa;
				}
				if (activityData != null)
				{
					_003CvalidIds_003E5__2 = new List<int>();
					List<int>.Enumerator enumerator = taskIds.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (current > 0)
							{
								_003CvalidIds_003E5__2.Add(current);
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
					if (_003CvalidIds_003E5__2.Count != 0)
					{
						PinballTaskRewardRequest val2 = PinballTaskRewardRequest.Create();
						val2.TaskIds.AddRange((IEnumerable<int>)_003CvalidIds_003E5__2);
						val = Net.Instance.CallAsync((ERequestMessageId)17084, (IMessage)(object)val2, 0).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTaskRewardByTaskIds_003Ed__37>(ref val, ref this);
							return;
						}
						goto IL_00fa;
					}
				}
				goto end_IL_0007;
				IL_00fa:
				PinballTaskRewardResponse val3 = (PinballTaskRewardResponse)val.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 16536);
					}
					else
					{
						List<int>.Enumerator enumerator = _003CvalidIds_003E5__2.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current2 = enumerator.Current;
								PinballTaskData taskDataById = activityData.GetTaskDataById(current2);
								ConditionTask val4 = new ConditionTask
								{
									Id = current2,
									Status = (ConditionTaskState)2
								};
								int current3;
								if (taskDataById == null)
								{
									int? num2;
									if (taskDataById == null)
									{
										num2 = null;
									}
									else
									{
										ConditionTask? data = taskDataById.Data;
										num2 = ((data != null) ? new int?(data.Current) : ((int?)null));
									}
									int? num3 = num2;
									current3 = num3.GetValueOrDefault();
								}
								else
								{
									current3 = taskDataById.Current;
								}
								val4.Current = current3;
								int target;
								if (taskDataById == null)
								{
									int? num4;
									if (taskDataById == null)
									{
										num4 = null;
									}
									else
									{
										ConditionTask? data2 = taskDataById.Data;
										num4 = ((data2 != null) ? new int?(data2.Target) : ((int?)null));
									}
									int? num3 = num4;
									target = num3.GetValueOrDefault();
								}
								else
								{
									target = taskDataById.Target;
								}
								val4.Target = target;
								ConditionTask taskInfo = val4;
								activityData.UpdateTaskData(taskInfo);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
						finishCallback?.Invoke();
					}
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CvalidIds_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CvalidIds_003E5__2 = null;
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
	private struct _003CRequestWeaponDecompose_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PinballWeaponDegradeResponse> _003C_003Et__builder;

		public HashSet<int> selection;

		private PinballWeaponDegradeRequest _003Crequest_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Expected Obj, but got Unknown
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballWeaponDegradeResponse result;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					_003Crequest_003E5__2 = PinballWeaponDegradeRequest.Create();
					HashSet<int>.Enumerator enumerator = selection.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							_003Crequest_003E5__2.WeaponIncIds.Add(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = Net.Instance.CallAsync((ERequestMessageId)15550, (IMessage)(object)_003Crequest_003E5__2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestWeaponDecompose_003Ed__20>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PinballWeaponDegradeResponse val2 = (PinballWeaponDegradeResponse)val.GetResult();
				if (val2 == null)
				{
					result = null;
				}
				else if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24456);
					result = null;
				}
				else
				{
					PinballModel.Instance.ActivityData?.RemoveWeaponData(new List<int>((IEnumerable<int>)_003Crequest_003E5__2.WeaponIncIds));
					result = val2;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crequest_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crequest_003E5__2 = null;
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
	private struct _003CRequestWeaponDecompose_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PinballWeaponDegradeResponse> _003C_003Et__builder;

		public IEnumerable<int> weaponIncIdList;

		public PinballController _003C_003E4__this;

		private Awaiter<PinballWeaponDegradeResponse?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballController pinballController = _003C_003E4__this;
			PinballWeaponDegradeResponse result;
			try
			{
				Awaiter<PinballWeaponDegradeResponse> val;
				if (num != 0)
				{
					HashSet<int> selection = new HashSet<int>(weaponIncIdList);
					val = pinballController.RequestWeaponDecompose(selection).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PinballWeaponDegradeResponse>, _003CRequestWeaponDecompose_003Ed__21>(ref val, ref this);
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

	private static PinballController? _Instance;

	public static PinballController Instance => _Instance;

	private bool IsBlockedEnterPinballMainInMulti()
	{
		GameModeModel instance = GameModeModel.Instance;
		if (instance == null || !instance.IsMulti)
		{
			return false;
		}
		ScrollingTipsController.Instance.ShowTipsByTextId("PinballMultiTips");
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)19395, (Action<IMessage, CallbackStatus>)OnPinballUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)19395);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.OnQuestRedDotStateChange, OnQuestRedDotStateChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnQuestRedDotStateChange, (Delegate)new Action<int>(OnQuestRedDotStateChange));
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__5))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnPinballUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PinballUpdateNotify val = (PinballUpdateNotify)msg;
		PinballActivityData activityData = PinballModel.Instance.ActivityData;
		if (activityData == null)
		{
			return;
		}
		ConditionTask conditionTask = val.ConditionTask;
		if (conditionTask != null)
		{
			activityData.UpdateTaskData(conditionTask);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
		}
		PinballLevelData levelData = val.LevelData;
		if (levelData != null)
		{
			activityData.UpdateLevelData(levelData);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
		}
		PinballRoles newRole = val.NewRole;
		RepeatedField<PinballRoleData> val2 = ((newRole != null) ? newRole.Roles : null);
		if (val2 != null && val2.Count > 0)
		{
			foreach (PinballRoleData item in val2)
			{
				activityData.UpdateRoleByServerData(item);
			}
		}
		PinballWeapons newWeapon = val.NewWeapon;
		RepeatedField<PinballWeapon> val3 = ((newWeapon != null) ? newWeapon.PinballWeaponList : null);
		if (val3 != null && val3.Count > 0)
		{
			foreach (PinballWeapon item2 in val3)
			{
				activityData.UpdateWeaponData(item2);
			}
		}
		GroupFormation groupFormation = val.GroupFormation;
		if (groupFormation != null)
		{
			activityData.UpDateLevelFormationData(groupFormation);
		}
		activityData.UpdateRoleWeaponRedDot();
	}

	[AsyncStateMachine(typeof(_003CPinballRoleLevelUpRequestAsync_003Ed__7))]
	public UniTask<bool> PinballRoleLevelUpRequestAsync(int activityId, int roleId, int addLevel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPinballRoleLevelUpRequestAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.activityId = activityId;
		obj.roleId = roleId;
		obj.addLevel = addLevel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPinballRoleLevelUpRequestAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPinballWeaponWearRequestAsync_003Ed__8))]
	public UniTask<bool> PinballWeaponWearRequestAsync(int activityId, int roleId, int weaponIncId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPinballWeaponWearRequestAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.activityId = activityId;
		obj.roleId = roleId;
		obj.weaponIncId = weaponIncId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPinballWeaponWearRequestAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityCatapultStoryGuide";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new PinballActivitySubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new PinballActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003COpenLevelViewByType_003Ed__14))]
	public UniTask<bool> OpenLevelViewByType(int levelId, bool isFromInstanceDungeon = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenLevelViewByType_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.levelId = levelId;
		obj.isFromInstanceDungeon = isFromInstanceDungeon;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenLevelViewByType_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenLevelView_003Ed__15))]
	public UniTask<bool> OpenLevelView(int levelId, bool isFromInstanceDungeon = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenLevelView_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.levelId = levelId;
		obj.isFromInstanceDungeon = isFromInstanceDungeon;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenLevelView_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenTowerLevelView_003Ed__16))]
	public UniTask<bool> OpenTowerLevelView(int levelId, bool isFromInstanceDungeon = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenTowerLevelView_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.levelId = levelId;
		obj.isFromInstanceDungeon = isFromInstanceDungeon;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenTowerLevelView_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenDailyLevelView_003Ed__17))]
	public UniTask<bool> OpenDailyLevelView(bool isFromInstanceDungeon = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenDailyLevelView_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.isFromInstanceDungeon = isFromInstanceDungeon;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenDailyLevelView_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenMainRootView_003Ed__18))]
	public UniTask<bool> OpenMainRootView(IPinballMainRootViewOpenParam? openParam = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenMainRootView_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.openParam = openParam;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenMainRootView_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenMonsterDetailView_003Ed__19))]
	public UniTask<bool> OpenMonsterDetailView(int levelId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenMonsterDetailView_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.levelId = levelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenMonsterDetailView_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestWeaponDecompose_003Ed__20))]
	public UniTask<PinballWeaponDegradeResponse?> RequestWeaponDecompose(HashSet<int> selection)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestWeaponDecompose_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<PinballWeaponDegradeResponse>.Create();
		obj.selection = selection;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestWeaponDecompose_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestWeaponDecompose_003Ed__21))]
	public UniTask<PinballWeaponDegradeResponse?> RequestWeaponDecompose(IEnumerable<int> weaponIncIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestWeaponDecompose_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<PinballWeaponDegradeResponse>.Create();
		obj._003C_003E4__this = this;
		obj.weaponIncIdList = weaponIncIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestWeaponDecompose_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestWeaponLock(int incId, bool bLock)
	{
		ItemLockRequest val = ItemLockRequest.Create();
		val.IncrId = incId;
		val.Oper = (bLock ? 1 : 2);
		Net.Instance.Call((ERequestMessageId)26312, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ItemLockResponse val2 = (ItemLockResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 22732);
				}
				else
				{
					if (!bLock)
					{
						ScrollingTipsController.Instance.ShowTipsById("ItemUnlockSuccess");
					}
					else
					{
						ScrollingTipsController.Instance.ShowTipsById("ItemLockSuccess");
					}
					PinballModel.Instance.GetWeaponDataByIncId(incId)?.SetIsLock(bLock);
					EventSystem.Instance.Emit(EEventName.OnPinballWeaponLockChanged, incId, bLock);
				}
			}
		}), 0);
	}

	public void OpenPinballSmallConfirmBoxView(ConfirmBoxDataNew data)
	{
		data.CustomPopType = EUiBehaviourPopType.PinballSmall;
		data.CustomResourceId = "UiItem_ComConfirmPopup";
		ConfirmBoxController.Instance.ShowConfirmBoxNew(data);
	}

	public void ShowBossTips(int bossTypeId)
	{
		PinballBattleBossComingTipsParam param = new PinballBattleBossComingTipsParam
		{
			BossTypeId = bossTypeId,
			AddMask = true,
			CloseTime = GetTipsCloseTime(EPinballGameTipsType.BossComing)
		};
		UiManager.Instance.OpenView(EUiViewName.PinballBossComingTipsView, param);
	}

	public void ShowFailureTips(Action? callBack = null)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		OpenGameMainViewMask();
		Nullable val = (KuroSimpleCombatController.Instance.CurSubModel as PinballBattleSubModel)?.WorldConfigCache;
		int num;
		if (val.HasValue)
		{
			PinballWorldConfig valueOrDefault = val.GetValueOrDefault();
			num = valueOrDefault.SettleDelay;
		}
		else
		{
			num = 0;
		}
		int num2 = num;
		TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float _) =>
		{
			PinballBattleTipsParam param = new PinballBattleTipsParam
			{
				CloseCallback = callBack,
				AddMask = true,
				CloseTime = GetTipsCloseTime(EPinballGameTipsType.Failure)
			};
			UiManager.Instance.OpenView(EUiViewName.PinballFailureTipsView, param);
		}), (float)num2, (Stat)null, (string)null, true, 1f);
	}

	public void ShowRoleSkillTips(int roleId, Action? callBack = null)
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.PinballRoleSkillReleaseTipsView) is PinballBattleRoleSkillReleaseTips pinballBattleRoleSkillReleaseTips)
		{
			pinballBattleRoleSkillReleaseTips.AddNewRole(roleId);
			return;
		}
		PinballBattleRoleSkillReleaseTipsControllerParam param = new PinballBattleRoleSkillReleaseTipsControllerParam
		{
			RoleId = roleId,
			CloseTime = GetTipsCloseTime(EPinballGameTipsType.RoleSkillRelease),
			CloseCallback = callBack
		};
		UiManager.Instance.OpenView(EUiViewName.PinballRoleSkillReleaseTipsView, param);
	}

	public void ShowSuccessTips(Action? callBack = null)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		OpenGameMainViewMask();
		Nullable val = (KuroSimpleCombatController.Instance.CurSubModel as PinballBattleSubModel)?.WorldConfigCache;
		int num;
		if (val.HasValue)
		{
			PinballWorldConfig valueOrDefault = val.GetValueOrDefault();
			num = valueOrDefault.SettleDelay;
		}
		else
		{
			num = 0;
		}
		int num2 = num;
		TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float _) =>
		{
			PinballBattleTipsParam param = new PinballBattleTipsParam
			{
				CloseCallback = callBack,
				AddMask = true,
				CloseTime = GetTipsCloseTime(EPinballGameTipsType.Success)
			};
			UiManager.Instance.OpenView(EUiViewName.PinballSuccessTipsView, param);
		}), (float)num2, (Stat)null, (string)null, true, 1f);
	}

	private void OpenGameMainViewMask()
	{
		(UiManager.Instance.GetViewByName(EUiViewName.CommonGameMainView) as CommonGameMainView)?.SetMaskItemActive(active: true);
	}

	public void ShowBossSkillTips(string tipsTextId)
	{
		PinballBattleBossSkillTipsControllerParam param = new PinballBattleBossSkillTipsControllerParam
		{
			TextId = tipsTextId,
			CloseTime = GetTipsCloseTime(EPinballGameTipsType.BossSkill)
		};
		UiManager.Instance.OpenView(EUiViewName.PinballBossSkillTipsView, param);
	}

	public void ShowRoleSkillMaxTips(int roleId)
	{
		PinballBattleRoleSkillMaxTipsControllerParam param = new PinballBattleRoleSkillMaxTipsControllerParam
		{
			RoleId = roleId,
			CloseTime = GetTipsCloseTime(EPinballGameTipsType.RoleEnergyMax),
			MoveToBehind = true
		};
		UiManager.Instance.OpenView(EUiViewName.PinballRoleSkillMaxTipsView, param);
	}

	public void ShowLevelStartTips(int curWave, int maxWave, Action? callback = null)
	{
		PinballBattleLevelStartTipsControllerParam param = new PinballBattleLevelStartTipsControllerParam
		{
			CurWave = curWave,
			MaxWave = maxWave,
			CloseCallback = callback,
			AddMask = true,
			CloseTime = GetTipsCloseTime(EPinballGameTipsType.WaveStart)
		};
		UiManager.Instance.OpenView(EUiViewName.PinballWaveStartTipsView, param);
	}

	private int? GetTipsCloseTime(EPinballGameTipsType tipsType)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = (KuroSimpleCombatController.Instance.CurSubModel as PinballBattleSubModel)?.WorldConfigCache;
		if (val.HasValue)
		{
			PinballWorldConfig valueOrDefault = val.GetValueOrDefault();
			for (int i = 0; i < valueOrDefault.TipsTimeLength; i++)
			{
				Nullable val2 = valueOrDefault.TipsTime(i);
				if (val2.HasValue)
				{
					DicIntInt value = val2.Value;
					if (value.Key == (int)tipsType)
					{
						value = val2.Value;
						return value.Value;
					}
				}
			}
			return null;
		}
		return null;
	}

	private PinballActivityData? GetPinballActivityData(ActivityBaseData data)
	{
		if (data is PinballActivityData result)
		{
			return result;
		}
		return null;
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityUnlockTipCatapultStoryView);
	}

	private void OnQuestRedDotStateChange(int questId)
	{
		PinballActivityData pinballActivityData = PinballModel.Instance?.ActivityData;
		if (pinballActivityData != null)
		{
			List<int> preGuideQuestIds = pinballActivityData.GetPreGuideQuestIds();
			if (preGuideQuestIds != null && preGuideQuestIds.Count != 0 && (questId == 0 || preGuideQuestIds.Contains(questId)))
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, pinballActivityData.Id);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRequestTaskReward_003Ed__36))]
	public UniTask RequestTaskReward(PinballActivityData activityData, int taskId, Action? finishCallback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTaskReward_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.activityData = activityData;
		obj.taskId = taskId;
		obj.finishCallback = finishCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTaskReward_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestTaskRewardByTaskIds_003Ed__37))]
	public UniTask RequestTaskRewardByTaskIds(PinballActivityData activityData, List<int> taskIds, Action? finishCallback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTaskRewardByTaskIds_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.activityData = activityData;
		obj.taskIds = taskIds;
		obj.finishCallback = finishCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTaskRewardByTaskIds_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestRankDataList_003Ed__38))]
	public UniTask RequestRankDataList(PinballActivityData activityData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRankDataList_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.activityData = activityData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRankDataList_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestMyRankData_003Ed__39))]
	public UniTask RequestMyRankData(PinballActivityData activityData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestMyRankData_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.activityData = activityData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestMyRankData_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenConfirmBackWorld()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ShipTowerFromViewLeaveInst);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			LeaveBattle();
		};
		OpenPinballSmallConfirmBoxView(confirmBoxDataNew);
	}

	private bool LeaveBattle()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckInPinballBattleDungeon())
		{
			return false;
		}
		UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
		return true;
	}

	public bool CheckInPinballBattleDungeon()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 45)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckToSetRoleRedDotAsRead(int activityId, int roleId)
	{
		if (!PinballModel.Instance.GetRoleRedDot(activityId, roleId))
		{
			return false;
		}
		SetRoleRedDotAsRead(activityId, roleId);
		return true;
	}

	public void SetRoleRedDotAsRead(int activityId, int roleId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		ActivityModel instance = ActivityModel.Instance;
		PinballActivityData activityDataByActivityId = PinballModel.Instance.GetActivityDataByActivityId(activityId);
		if (activityDataByActivityId != null)
		{
			PinballRoleData roleData = activityDataByActivityId.GetRoleData(roleId);
			if (roleData != null)
			{
				PinballRoleConfig config = roleData.GetConfig();
				int subId = config.SubId;
				instance.SaveActivityData(activityId, subId, 0, 0, 1);
				EventSystem.Instance.Emit(EEventName.RefreshPinballRoleRedDot, roleId);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
			}
		}
	}

	public void OpenBubbleView(CustomPromise promise)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.PinballBubbleView))
		{
			promise.SetResult();
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.PinballBubbleView, promise);
		}
	}

	public static PinballController GetOrCreateInstance()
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
		_Instance = new PinballController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PinballController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
