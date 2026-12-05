using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.BigStuffedDoll.View;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll;

public class BigStuffedDollView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EViewComponent
	{
		public const int GameUiRoot = 0;

		public const int BackBtn = 1;

		public const int ProgressItem = 2;

		public const int QteLeftBtn = 3;

		public const int QteRightBtn = 4;

		public const int RingItemRoot = 5;

		public const int RingItem = 6;

		public const int QteTipItem = 7;

		public const int BtnSingleQte = 8;
	}

	private enum EBonusBtnType
	{
		Left,
		Right
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGameFailed_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BigStuffedDollView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BigStuffedDollView bigStuffedDollView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.BrokenRock, "BrokenRock_GameFailed", 3f);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGameFailed_003Ed__52>(ref val2, ref this);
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
				bigStuffedDollView.GameFailItem.ShowTip("Text_RoleChallengeFail_Text");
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
	private struct _003CInitFailItem_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BigStuffedDollView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BigStuffedDollView bigStuffedDollView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e4;
					}
					UniTask val2 = bigStuffedDollView.GameFailItem.CreateByResourceIdAsync("UiView_Challenge_Failed_Prefab", bigStuffedDollView.RootItem);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitFailItem_003Ed__45>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				val = bigStuffedDollView.GameFailItem.HideAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitFailItem_003Ed__45>(ref val, ref this);
					return;
				}
				goto IL_00e4;
				IL_00e4:
				val.GetResult();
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
	private struct _003CInitGameCountDownItem_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BigStuffedDollView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BigStuffedDollView bigStuffedDollView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e4;
					}
					UniTask val2 = bigStuffedDollView.GameCountDownItem.CreateByResourceIdAsync("UiView_CountDown_Prefab", bigStuffedDollView.RootItem);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitGameCountDownItem_003Ed__43>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				val = bigStuffedDollView.GameCountDownItem.HideAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitGameCountDownItem_003Ed__43>(ref val, ref this);
					return;
				}
				goto IL_00e4;
				IL_00e4:
				val.GetResult();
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
	private struct _003CInitPrepareCountDownItem_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BigStuffedDollView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BigStuffedDollView bigStuffedDollView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e4;
					}
					UniTask val2 = bigStuffedDollView.PrepareCountDownItem.CreateByResourceIdAsync("UiView_PrepareCountdownFloatTips_Prefab", bigStuffedDollView.RootItem);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPrepareCountDownItem_003Ed__42>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				val = bigStuffedDollView.PrepareCountDownItem.HideAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitPrepareCountDownItem_003Ed__42>(ref val, ref this);
					return;
				}
				goto IL_00e4;
				IL_00e4:
				val.GetResult();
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
	private struct _003CInitProgressItem_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BigStuffedDollView _003C_003E4__this;

		public Nullable config;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BigStuffedDollView bigStuffedDollView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = bigStuffedDollView.GetItem(2);
					UniTask val = bigStuffedDollView.ProgressItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitProgressItem_003Ed__41>(ref val2, ref this);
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
				if (config.HasValue)
				{
					if (config.Value.IsT1)
					{
						bigStuffedDollView.ProgressItem.Init(config.Value.AsT1);
					}
					else if (config.Value.IsT2)
					{
						bigStuffedDollView.ProgressItem.Init(config.Value.AsT2);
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
	private struct _003CInitRings_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BigStuffedDollView _003C_003E4__this;

		public Nullable config;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BigStuffedDollView bigStuffedDollView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02f8;
				}
				bigStuffedDollView.RingItems.Clear();
				BrokenRockConfig asT;
				if (!config.HasValue)
				{
					Log.Instance.Error((ELogModule)101, (ELogAuthor)19, "[BigStuffedDoll]config == null", default(ReadOnlySpan<(string, object)>));
				}
				else if (config.Value.IsT1)
				{
					asT = config.Value.AsT1;
					if (asT.RingsLength != 0)
					{
						goto IL_00f9;
					}
					Log.Instance.Error((ELogModule)101, (ELogAuthor)19, "[BigStuffedDoll]玩法配置的环数量为0", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (!config.Value.IsT2 || config.Value.AsT2.Rings.Length != 0)
					{
						goto IL_00f9;
					}
					Log.Instance.Error((ELogModule)101, (ELogAuthor)19, "[BigStuffedDoll]玩法配置的环数量为0", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_00f9:
				UUIItem item = bigStuffedDollView.GetItem(6);
				UUIItem item2 = bigStuffedDollView.GetItem(5);
				List<BigStuffedRingItem> list = new List<BigStuffedRingItem>();
				if (config.Value.IsT1)
				{
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						asT = config.Value.AsT1;
						if (num3 < asT.RingsLength)
						{
							UUIItem val2 = item;
							if (num2 != 0)
							{
								val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
							}
							asT = config.Value.AsT1;
							int num4 = asT.Rings(num2);
							BigStuffedRingItem bigStuffedRingItem = new BigStuffedRingItem(num4, ((UActorComponent)val2).GetOwner());
							bigStuffedDollView.RingItems[num4] = bigStuffedRingItem;
							list.Add(bigStuffedRingItem);
							num2++;
							continue;
						}
						break;
					}
				}
				else if (config.Value.IsT2)
				{
					for (int i = 0; i < config.Value.AsT2.Rings.Length; i++)
					{
						UUIItem val3 = item;
						if (i != 0)
						{
							val3 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
						}
						int num5 = config.Value.AsT2.Rings[i];
						BigStuffedRingItem bigStuffedRingItem2 = new BigStuffedRingItem(num5, ((UActorComponent)val3).GetOwner());
						bigStuffedDollView.RingItems[num5] = bigStuffedRingItem2;
						list.Add(bigStuffedRingItem2);
					}
				}
				List<UniTask> list2 = new List<UniTask>();
				List<BigStuffedRingItem>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						BigStuffedRingItem current = enumerator.Current;
						list2.Add(current.InitAsync());
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				UniTask val4 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
				val = val4.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRings_003Ed__40>(ref val, ref this);
					return;
				}
				goto IL_02f8;
				IL_02f8:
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
	private struct _003CInitSuccessItem_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BigStuffedDollView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BigStuffedDollView bigStuffedDollView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e4;
					}
					UniTask val2 = bigStuffedDollView.GameSuccessItem.CreateByResourceIdAsync("UiView_Challenge_Success_Prefab", bigStuffedDollView.RootItem);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSuccessItem_003Ed__44>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				val = bigStuffedDollView.GameSuccessItem.HideAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitSuccessItem_003Ed__44>(ref val, ref this);
					return;
				}
				goto IL_00e4;
				IL_00e4:
				val.GetResult();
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
	private struct _003CInitTipItem_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BigStuffedDollView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BigStuffedDollView bigStuffedDollView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e9;
					}
					UUIItem item = bigStuffedDollView.GetItem(7);
					UniTask val2 = bigStuffedDollView.TipItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTipItem_003Ed__46>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				val = bigStuffedDollView.TipItem.HideAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitTipItem_003Ed__46>(ref val, ref this);
					return;
				}
				goto IL_00e9;
				IL_00e9:
				val.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BigStuffedDollView _003C_003E4__this;

		private OneOf<BrokenRockConfig, BrokenRockConfig> _003Cconfig_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0419: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_0330: Unknown result type (might be due to invalid IL or missing references)
			//IL_0385: Unknown result type (might be due to invalid IL or missing references)
			//IL_038a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Unknown result type (might be due to invalid IL or missing references)
			//IL_0355: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_043c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BigStuffedDollView bigStuffedDollView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003Cconfig_003E5__2 = BigStuffedDollModel.Instance.Config;
					if (!(_003Cconfig_003E5__2 == OneOf<BrokenRockConfig, BrokenRockConfig>.op_Implicit((BrokenRockConfig)null)))
					{
						UUIButtonComponent? button = bigStuffedDollView.GetButton(8);
						if (button != null)
						{
							((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
						}
						bigStuffedDollView.QteLeftBtn = bigStuffedDollView.GetButton(3);
						bigStuffedDollView.QteLeftBtnLevelSequence = new LevelSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)bigStuffedDollView.QteLeftBtn).RootUIComp));
						bigStuffedDollView.QteLeftBtnLevelSequence.BindSequenceCloseEvent(bigStuffedDollView.OnQteLeftBtnSequenceClose);
						((ULGUIBehaviour)bigStuffedDollView.QteLeftBtn).RootUIComp.Get().SetUIActive(false);
						bigStuffedDollView.QteRightBtn = bigStuffedDollView.GetButton(4);
						bigStuffedDollView.QteRightBtnLevelSequence = new LevelSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)bigStuffedDollView.QteRightBtn).RootUIComp));
						bigStuffedDollView.QteRightBtnLevelSequence.BindSequenceCloseEvent(bigStuffedDollView.OnQteRightBtnSequenceClose);
						((ULGUIBehaviour)bigStuffedDollView.QteRightBtn).RootUIComp.Get().SetUIActive(false);
						val2 = bigStuffedDollView.InitRings(_003Cconfig_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
							return;
						}
						goto IL_01ac;
					}
					Log.Instance.Error((ELogModule)101, (ELogAuthor)19, "[BigStuffedDoll]找不到玩法配置", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ac;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0219;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_027b;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02dd;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_033f;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03a1;
				case 6:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_02dd:
					val.GetResult();
					val2 = bigStuffedDollView.InitTipItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_033f;
					IL_0219:
					val.GetResult();
					val2 = bigStuffedDollView.InitPrepareCountDownItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_027b;
					IL_027b:
					val.GetResult();
					val2 = bigStuffedDollView.InitGameCountDownItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_02dd;
					IL_03a1:
					val.GetResult();
					val2 = bigStuffedDollView.InitFailItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
						return;
					}
					break;
					IL_033f:
					val.GetResult();
					val2 = bigStuffedDollView.InitSuccessItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_03a1;
					IL_01ac:
					val.GetResult();
					val2 = bigStuffedDollView.InitProgressItem(_003Cconfig_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_0219;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfig_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfig_003E5__2 = default;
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
	private struct _003COnGameEnd_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool success;

		public BigStuffedDollView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BigStuffedDollView bigStuffedDollView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016d;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_020e;
				}
				if (!success)
				{
					UniTask val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.BrokenRock, ELoadingPerform.CameraFade, "BrokenRock_GameFailed");
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnGameEnd_003Ed__50>(ref val, ref this);
						return;
					}
					goto IL_016d;
				}
				bigStuffedDollView.FinishCallback = bigStuffedDollView.OpenParam as Action;
				UUIItem? item = bigStuffedDollView.GetItem(0);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				BigStuffedDollController.Instance.SetBooleanValueThenSendEvent(bigStuffedDollView.EntityId, "GameOver", value: true);
				Entity val4 = EntitySystem.Instance.Get(bigStuffedDollView.EntityId);
				CharacterSkillComponent obj = ((val4 != null) ? val4.GetComponent<CharacterSkillComponent>() : null);
				int skillId = 0;
				OneOf<BrokenRockConfig, BrokenRockConfig> config = BigStuffedDollModel.Instance.Config;
				if (config.HasValue)
				{
					if (config.IsT1)
					{
						BrokenRockConfig asT = config.AsT1;
						skillId = asT.FinishSkill;
					}
					else if (config.IsT2)
					{
						skillId = config.AsT2.FinishSkill;
					}
				}
				obj?.BeginSkill(skillId);
				bigStuffedDollView.GameCountDownItem.Hide(() =>
				{
					BigStuffedDollModel.Instance.EnterNextGameStage();
				});
				goto end_IL_000e;
				IL_020e:
				val2.GetResult();
				EventSystem.Instance.Add(EEventName.GeneralLogicTreePrepareRollbackFinish, (Delegate)new Action<int>(bigStuffedDollView.OnRollbackFinish));
				goto end_IL_000e;
				IL_016d:
				val.GetResult();
				BigStuffedDollController.Instance.SetBooleanValueThenSendEvent(bigStuffedDollView.EntityId, "GameOver", value: true);
				LevelGeneralNetworks.RequestEntitySendEvent(BigStuffedDollModel.Instance.BrokenRockEntityCreatureDataId, "DboQTEFailed");
				UUIItem? item2 = bigStuffedDollView.GetItem(0);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				val2 = bigStuffedDollView.GameCountDownItem.HideAsync().GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnGameEnd_003Ed__50>(ref val2, ref this);
					return;
				}
				goto IL_020e;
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

	private const int BONUS_TIME_TIPSTAYTIME = 3000;

	private const string COUNTDOWNSTART = "CountDownStart";

	private const string COUNTDOWNOVER = "CountDownOver";

	private const string GAMEOVER = "GameOver";

	private const string PRESS_FAIL_COUNT = "PressFailCount";

	private const string PRESS_COMMONAREA_SUCCESS_COUNT = "PressCommonAreaSuccessCount";

	private const string PRESS_PERFECTAREA_SUCCESS_COUNT = "PressPerfectAreaSuccessCount";

	private const string PRESS_BONUSAREA_SUCCESS_COUNT = "PressBonusAreaSuccessCount";

	private const string FINISH_SKILL_OVER = "FinishSkillOver";

	private const string DELAY_FINISH_TIME = "DelayFinishTime";

	private const string QTE_ROCK_DESTORY_EVENT = "BrokenRockEventKey6";

	private readonly Dictionary<int, BigStuffedRingItem> RingItems = new Dictionary<int, BigStuffedRingItem>();

	private readonly BigStuffedDollProgressItem ProgressItem = new BigStuffedDollProgressItem();

	private readonly PrepareCountDownItem PrepareCountDownItem = new PrepareCountDownItem();

	private readonly GameCountDownItem GameCountDownItem = new GameCountDownItem();

	private readonly BigStuffedDollTipItem TipItem = new BigStuffedDollTipItem();

	private readonly BigStuffedDollChallengeSuccessItem GameSuccessItem = new BigStuffedDollChallengeSuccessItem();

	private readonly BigStuffedDollChallengeFailItem GameFailItem = new BigStuffedDollChallengeFailItem();

	private double LastClickAreaTime;

	private bool IsInBonusTime;

	private UUIButtonComponent? QteLeftBtn;

	private UUIButtonComponent? QteRightBtn;

	private LevelSequencePlayer? QteLeftBtnLevelSequence;

	private LevelSequencePlayer? QteRightBtnLevelSequence;

	private int EntityId = -1;

	private int PressCommonSuccessCount;

	private int PressBonusSuccessCount;

	private int PressFailCount;

	private Action? FinishCallback;

	private bool IsExecutedFinish;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickBack));
		num++;
		span2[num] = (3, new Action(OnClickLeftBonusQte));
		num++;
		span2[num] = (4, new Action(OnClickRightBonusQte));
		num++;
		span2[num] = (8, new Action(OnClickCommonQte));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__34))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		BigStuffedDollModel.Instance.EnterNextGameStage();
	}

	protected override void OnBeforeDestroy()
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		QteLeftBtnLevelSequence?.Clear();
		QteLeftBtnLevelSequence = null;
		QteRightBtnLevelSequence?.Clear();
		QteRightBtnLevelSequence = null;
		QteLeftBtn = null;
		QteRightBtn = null;
		BlackboardController.Instance.RemoveValueByEntity(EntityId, "CountDownStart");
		BlackboardController.Instance.RemoveValueByEntity(EntityId, "CountDownOver");
		BlackboardController.Instance.RemoveValueByEntity(EntityId, "GameOver");
		BlackboardController.Instance.RemoveValueByEntity(EntityId, "PressFailCount");
		BlackboardController.Instance.RemoveValueByEntity(EntityId, "PressCommonAreaSuccessCount");
		BlackboardController.Instance.RemoveValueByEntity(EntityId, "PressPerfectAreaSuccessCount");
		BlackboardController.Instance.RemoveValueByEntity(EntityId, "PressBonusAreaSuccessCount");
		BlackboardController.Instance.RemoveValueByEntity(EntityId, "FinishSkillOver");
		Entity val = EntitySystem.Instance.Get(EntityId);
		CharacterSkillComponent characterSkillComponent = ((val != null) ? val.GetComponent<CharacterSkillComponent>() : null);
		if (characterSkillComponent == null)
		{
			return;
		}
		int skillId = 0;
		OneOf<BrokenRockConfig, BrokenRockConfig> config = BigStuffedDollModel.Instance.Config;
		if (config.HasValue)
		{
			if (config.IsT1)
			{
				BrokenRockConfig asT = config.AsT1;
				skillId = asT.NormalSkill;
			}
			else if (config.IsT2)
			{
				skillId = config.AsT2.NormalSkill;
			}
		}
		characterSkillComponent.EndSkill(skillId, "BigStuffedDollView.OnBeforeDestroy");
	}

	protected override void OnAfterDestroy()
	{
		if (FinishCallback != null)
		{
			FinishCallback();
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected Obj, but got Unknown
		ProgressItem.OnTick(delta);
		GameCountDownItem.OnTick(delta);
		foreach (KeyValuePair<int, BigStuffedRingItem> ringItem in RingItems)
		{
			BigStuffedRingItem value = ringItem.Value;
			value.OnTick(delta);
			int currentArrowStayCellIndex = value.GetCurrentArrowStayCellIndex();
			if (currentArrowStayCellIndex != 0)
			{
				BigStuffedDollModel.Instance.GameInfo.CurrentArrowStayCellIndex = currentArrowStayCellIndex;
			}
		}
		bool? booleanValueByEntity = BlackboardModel.Instance.GetBooleanValueByEntity(EntityId, "FinishSkillOver");
		EGameStage gameStage = BigStuffedDollModel.Instance.GetGameStage();
		if (booleanValueByEntity.HasValue && booleanValueByEntity.Value && gameStage == EGameStage.GameEndAnim && !IsExecutedFinish)
		{
			LevelGeneralCommons.PrechangeStateTag(BigStuffedDollModel.Instance.BrokenRockEntityPbDataId, GameplayTagDefine.EGameplayTagId["关卡.打击机关.状态6"], "大个布偶坚固岩石玩法：终结一拳播放完毕");
			LevelGeneralNetworks.RequestEntitySendEvent(BigStuffedDollModel.Instance.BrokenRockEntityCreatureDataId, "BrokenRockEventKey6");
			float num = BlackboardModel.Instance.GetFloatValueByEntity(EntityId, "DelayFinishTime") ?? 0.02f;
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				GameSuccessItem.ShowTip();
			}), num * 1000f, (Stat)null, (string)null, true, 1f);
			IsExecutedFinish = true;
		}
	}

	[AsyncStateMachine(typeof(_003CInitRings_003Ed__40))]
	private UniTask InitRings(Nullable config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRings_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRings_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitProgressItem_003Ed__41))]
	private UniTask InitProgressItem(Nullable config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitProgressItem_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitProgressItem_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPrepareCountDownItem_003Ed__42))]
	private UniTask InitPrepareCountDownItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPrepareCountDownItem_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPrepareCountDownItem_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitGameCountDownItem_003Ed__43))]
	private UniTask InitGameCountDownItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitGameCountDownItem_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitGameCountDownItem_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSuccessItem_003Ed__44))]
	private UniTask InitSuccessItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSuccessItem_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSuccessItem_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitFailItem_003Ed__45))]
	private UniTask InitFailItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitFailItem_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitFailItem_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTipItem_003Ed__46))]
	private UniTask InitTipItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTipItem_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTipItem_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnBigStuffedDollGameStageUpdate, (Delegate)new Action<EGameStage>(OnGameStageUpdate));
		EventSystem.Instance.Add(EEventName.OnBigStuffedDollArrowStayAreaUpdate, (Delegate)new Action<int, int, int>(OnArrowStayAreaUpdate));
		EventSystem.Instance.Add(EEventName.OnBigStuffedDollRingItemSequencePlayStart, (Delegate)new Action<int, EAreaType, int>(RingItemSequenceStart));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnBigStuffedDollGameStageUpdate, (Delegate)new Action<EGameStage>(OnGameStageUpdate));
		EventSystem.Instance.Remove(EEventName.OnBigStuffedDollArrowStayAreaUpdate, (Delegate)new Action<int, int, int>(OnArrowStayAreaUpdate));
		EventSystem.Instance.Remove(EEventName.OnBigStuffedDollRingItemSequencePlayStart, (Delegate)new Action<int, EAreaType, int>(RingItemSequenceStart));
		EventSystem.Instance.Remove(EEventName.GeneralLogicTreePrepareRollbackFinish, (Delegate)new Action<int>(OnRollbackFinish));
	}

	private void OnGameStageUpdate(EGameStage currentGameStage)
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		BigStuffedDollModel instance = BigStuffedDollModel.Instance;
		SceneTeamModel instance2 = SceneTeamModel.Instance;
		EntityHandle getCurrentEntity = instance2.GetCurrentEntity;
		if (instance2.IsPhantomTeam && instance2.IsTeamReady && getCurrentEntity != null && getCurrentEntity.Entity != null)
		{
			EntityId = ((ObjectBase)getCurrentEntity.Entity).Id;
		}
		switch (currentGameStage)
		{
		case EGameStage.GameReady:
		{
			UUIButtonComponent? button2 = GetButton(1);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelfInteractive(false);
			}
			UUIButtonComponent? button3 = GetButton(8);
			if (button3 != null)
			{
				((UUISelectableComponent)button3).SetSelfInteractive(false);
			}
			BigStuffedDollController.Instance.SetBooleanValueThenSendEvent(EntityId, "CountDownStart", value: true);
			PrepareCountDownItem.StartCountDown();
			TipItem.ShowTips("TeddyBear_Intro", 3000);
			foreach (KeyValuePair<int, BigStuffedRingItem> ringItem in RingItems)
			{
				ringItem.Value.OnArrowExit();
			}
			instance.ArrowEnterNextValidArea();
			break;
		}
		case EGameStage.GamePlaying:
		{
			if (instance.LastGameStage == EGameStage.GamePause)
			{
				break;
			}
			PrepareCountDownItem.Hide();
			int globalTime = instance.GetGlobalTime();
			GameCountDownItem.StartCountDown(globalTime);
			UUIButtonComponent? button4 = GetButton(8);
			if (button4 != null)
			{
				((UUISelectableComponent)button4).SetSelfInteractive(true);
			}
			UUIButtonComponent? button5 = GetButton(1);
			if (button5 != null)
			{
				((UUISelectableComponent)button5).SetSelfInteractive(true);
			}
			if (EntityId == -1)
			{
				break;
			}
			BigStuffedDollController.Instance.SetBooleanValueThenSendEvent(EntityId, "CountDownOver", value: true);
			CharacterSkillComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterSkillComponent>();
			if (component == null)
			{
				break;
			}
			OneOf<BrokenRockConfig, BrokenRockConfig> config = instance.Config;
			if (config.HasValue)
			{
				if (config.IsT1)
				{
					BrokenRockConfig asT = config.AsT1;
					component.BeginSkill(asT.NormalSkill);
				}
				else if (config.IsT2)
				{
					component.BeginSkill(config.AsT2.NormalSkill);
				}
			}
			break;
		}
		case EGameStage.GameEnd:
		{
			UUIButtonComponent? button = GetButton(1);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
			OnGameEnd(instance.GameResult);
			break;
		}
		case EGameStage.Destroy:
			CloseMe();
			break;
		case EGameStage.GameEndAnim:
			break;
		}
	}

	[AsyncStateMachine(typeof(_003COnGameEnd_003Ed__50))]
	private UniTask OnGameEnd(bool success)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnGameEnd_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.success = success;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnGameEnd_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRollbackFinish(int treeConfigId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (treeConfigId == BigStuffedDollModel.Instance.BehaviorTreeConfigId)
		{
			GameFailed();
		}
	}

	[AsyncStateMachine(typeof(_003CGameFailed_003Ed__52))]
	private UniTask GameFailed()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGameFailed_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGameFailed_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnArrowStayAreaUpdate(int lastRingId, int ringId, int relativeValidAreaIndex)
	{
		foreach (KeyValuePair<int, BigStuffedRingItem> ringItem in RingItems)
		{
			BigStuffedRingItem value = ringItem.Value;
			if (lastRingId != ringId)
			{
				if (value.Id == lastRingId)
				{
					value.OnArrowExit();
				}
				if (value.Id == ringId)
				{
					value.OnArrowEnter();
				}
			}
			value.OnArrowStayAreaUpdate(relativeValidAreaIndex);
		}
	}

	private void RingItemSequenceStart(int ringId, EAreaType areaType, int continuousIndex)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		if (!RingItems.TryGetValue(ringId, out BigStuffedRingItem value))
		{
			Log.Instance.Error((ELogModule)101, (ELogAuthor)19, "[BigStuffedDoll]RingItemAreaClick:找不到当前的RingItem", new ReadOnlySpan<(string, object)>(("ringId", (object)ringId)));
			return;
		}
		OneOf<BrokenRockRing, BrokenRockRingConfig> config = value.Config;
		if (config == OneOf<BrokenRockRing, BrokenRockRingConfig>.op_Implicit((BrokenRockRingConfig)null))
		{
			Log.Instance.Error((ELogModule)101, (ELogAuthor)19, "[BigStuffedDoll]RingItemAreaClick:找不到当前的RingConfig", new ReadOnlySpan<(string, object)>(("ringId", (object)ringId)));
			return;
		}
		BigStuffedDollModel instance = BigStuffedDollModel.Instance;
		BrokenRockRing asT;
		switch (areaType)
		{
		case EAreaType.BlankArea:
			ProgressItem.AddScore(-instance.GetScoreDown());
			PressFailCount++;
			BigStuffedDollController.Instance.SetIntValueThenSendEvent(EntityId, "PressFailCount", PressFailCount);
			break;
		case EAreaType.GoodArea:
		{
			int num2 = 0;
			if (config.HasValue)
			{
				if (config.IsT1)
				{
					asT = config.AsT1;
					num2 = asT.GoodScore;
				}
				else if (config.IsT2)
				{
					num2 = config.AsT2.GoodScore;
				}
			}
			ProgressItem.AddScore(num2);
			instance.ArrowEnterNextValidArea();
			value.SpawnContinuousArea(continuousIndex);
			PressCommonSuccessCount++;
			BigStuffedDollController.Instance.SetIntValueThenSendEvent(EntityId, "PressCommonAreaSuccessCount", PressCommonSuccessCount);
			break;
		}
		case EAreaType.PerfectArea:
		{
			int num3 = 0;
			if (config.HasValue)
			{
				if (config.IsT1)
				{
					asT = config.AsT1;
					num3 = asT.PerfectScore;
				}
				else if (config.IsT2)
				{
					num3 = config.AsT2.PerfectScore;
				}
			}
			ProgressItem.AddScore(num3);
			instance.ArrowEnterNextValidArea();
			value.SpawnContinuousArea(continuousIndex);
			PressCommonSuccessCount++;
			BigStuffedDollController.Instance.SetIntValueThenSendEvent(EntityId, "PressPerfectAreaSuccessCount", PressCommonSuccessCount);
			break;
		}
		case EAreaType.BonusArea:
		{
			int num = 0;
			if (config.HasValue)
			{
				if (config.IsT1)
				{
					asT = config.AsT1;
					num = asT.BonusScore;
				}
				else if (config.IsT2)
				{
					num = config.AsT2.BonusScore;
				}
			}
			ProgressItem.AddScore(num);
			PressBonusSuccessCount++;
			BigStuffedDollController.Instance.SetIntValueThenSendEvent(EntityId, "PressBonusAreaSuccessCount", PressBonusSuccessCount);
			EnterBonusState();
			break;
		}
		}
	}

	private void EnterBonusState()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		IsInBonusTime = true;
		TipItem.ShowTips("TeddyBear_Bonus", 3000);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		UUIButtonComponent? qteLeftBtn = QteLeftBtn;
		if (qteLeftBtn != null)
		{
			((ULGUIBehaviour)qteLeftBtn).RootUIComp.Get().SetUIActive(true);
		}
		QteLeftBtnLevelSequence?.PlayLevelSequenceByName("Start");
		UUIButtonComponent? qteRightBtn = QteRightBtn;
		if (qteRightBtn != null)
		{
			((ULGUIBehaviour)qteRightBtn).RootUIComp.Get().SetUIActive(true);
		}
		QteRightBtnLevelSequence?.PlayLevelSequenceByName("Start");
	}

	private void OnClickBack()
	{
		BigStuffedDollModel model = BigStuffedDollModel.Instance;
		model.SetGameStage(EGameStage.GamePause);
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BigStuffedBrokenRock);
		confirmBoxDataNew.FunctionMap[2] = OnConfirmExit;
		confirmBoxDataNew.SetCloseFunction(() =>
		{
			model.SetGameStage(model.LastGameStage);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnConfirmExit()
	{
		BigStuffedDollModel.Instance.GameResult = false;
		BigStuffedDollModel.Instance.SetGameStage(EGameStage.GameEnd);
	}

	private void OnClickCommonQte()
	{
		Log.Instance.Info((ELogModule)101, (ELogAuthor)19, "[BigStuffedDoll]QteButton Click", default(ReadOnlySpan<(string, object)>));
		BigStuffedGameInfo gameInfo = BigStuffedDollModel.Instance.GameInfo;
		int currentArrowStayRingId = gameInfo.CurrentArrowStayRingId;
		BigStuffedRingInfo ringInfo = gameInfo.GetRingInfo(currentArrowStayRingId);
		if (ringInfo == null)
		{
			Log.Instance.Error((ELogModule)101, (ELogAuthor)19, "[BigStuffedDoll]QteButtonClick:找不到当前所在的圆环", new ReadOnlySpan<(string, object)>(("ringId", (object)gameInfo.CurrentArrowStayRingId)));
			return;
		}
		int currentArrowStayCellIndex = gameInfo.CurrentArrowStayCellIndex;
		ContinuousArea continuousArea = CheckInArea(ringInfo.GetBonusAreas(), currentArrowStayCellIndex);
		if (continuousArea != null)
		{
			OnAreaClick(EAreaType.BonusArea, continuousArea);
			return;
		}
		ContinuousArea continuousArea2 = CheckInArea(ringInfo.GetPerfectAreas(), currentArrowStayCellIndex);
		if (continuousArea2 != null)
		{
			OnAreaClick(EAreaType.PerfectArea, continuousArea2);
			return;
		}
		ContinuousArea continuousArea3 = CheckInArea(ringInfo.GetGoodAreas(), currentArrowStayCellIndex);
		if (continuousArea3 != null)
		{
			OnAreaClick(EAreaType.GoodArea, continuousArea3);
		}
		else
		{
			OnAreaClick(EAreaType.BlankArea, null);
		}
	}

	private void OnClickLeftBonusQte()
	{
		OnClickBonusBtn(EBonusBtnType.Left);
	}

	private void OnClickRightBonusQte()
	{
		OnClickBonusBtn(EBonusBtnType.Right);
	}

	private void OnClickBonusBtn(EBonusBtnType buttonType)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInBonusTime)
		{
			return;
		}
		int currentArrowStayRingId = BigStuffedDollModel.Instance.GameInfo.CurrentArrowStayRingId;
		RingItems.TryGetValue(currentArrowStayRingId, out BigStuffedRingItem value);
		Nullable val = value?.Config;
		if (val.HasValue)
		{
			int num = 0;
			if (val.HasValue)
			{
				if (val.Value.IsT1)
				{
					BrokenRockRing asT = val.Value.AsT1;
					num = asT.BonusScore;
				}
				else if (val.Value.IsT2)
				{
					num = val.Value.AsT2.BonusScore;
				}
			}
			ProgressItem.AddScore(num);
		}
		switch (buttonType)
		{
		case EBonusBtnType.Left:
			QteLeftBtnLevelSequence?.StopCurrentSequence(needEvent: false, toLastFrame: true);
			QteLeftBtnLevelSequence?.PlayLevelSequenceByName("Press");
			break;
		case EBonusBtnType.Right:
			QteRightBtnLevelSequence?.StopCurrentSequence(needEvent: false, toLastFrame: true);
			QteRightBtnLevelSequence?.PlayLevelSequenceByName("Press");
			break;
		}
	}

	private ContinuousArea? CheckInArea(Dictionary<int, ContinuousArea> areas, int currentArrowStayCellIndex)
	{
		foreach (KeyValuePair<int, ContinuousArea> area in areas)
		{
			ContinuousArea value = area.Value;
			int startCellIndex = value.StartCellIndex;
			int endCellIndex = value.EndCellIndex;
			if (endCellIndex >= startCellIndex)
			{
				if (currentArrowStayCellIndex >= startCellIndex && currentArrowStayCellIndex <= endCellIndex)
				{
					return value;
				}
				continue;
			}
			bool num = currentArrowStayCellIndex >= startCellIndex && currentArrowStayCellIndex <= 36;
			bool flag = currentArrowStayCellIndex >= 1 && currentArrowStayCellIndex <= endCellIndex;
			if (num | flag)
			{
				return value;
			}
		}
		return null;
	}

	private void OnAreaClick(EAreaType areaType, ContinuousArea? area)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Obj, but got Unknown
		BigStuffedGameInfo gameInfo = BigStuffedDollModel.Instance.GameInfo;
		int currentArrowStayRingId = gameInfo.CurrentArrowStayRingId;
		if (!RingItems.TryGetValue(currentArrowStayRingId, out BigStuffedRingItem value))
		{
			Log.Instance.Error((ELogModule)101, (ELogAuthor)19, "[BigStuffedDoll]OnAreaClick:找不到当前的RingItem", new ReadOnlySpan<(string, object)>(("ringId", (object)gameInfo.CurrentArrowStayRingId)));
			return;
		}
		OneOf<BrokenRockRing, BrokenRockRingConfig> config = value.Config;
		if (config == OneOf<BrokenRockRing, BrokenRockRingConfig>.op_Implicit((BrokenRockRingConfig)null))
		{
			Log.Instance.Error((ELogModule)101, (ELogAuthor)19, "[BigStuffedDoll]OnAreaClick:找不到当前的RingConfig", new ReadOnlySpan<(string, object)>(("ringId", (object)gameInfo.CurrentArrowStayRingId)));
			return;
		}
		int num = 0;
		if (config.HasValue)
		{
			if (config.IsT1)
			{
				BrokenRockRing asT = config.AsT1;
				num = asT.ColdTime;
			}
			else if (config.IsT2)
			{
				num = config.AsT2.ColdTime;
			}
		}
		if (TimeUtil.Instance.GetServerStopTimeStamp() - LastClickAreaTime <= (double)num)
		{
			return;
		}
		LastClickAreaTime = TimeUtil.Instance.GetServerStopTimeStamp();
		UUIButtonComponent button = GetButton(8);
		UUIButtonComponent val = button;
		if (val != null)
		{
			((UUISelectableComponent)val).SetSelfInteractive(false);
		}
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			UUIButtonComponent val2 = button;
			if (val2 != null)
			{
				((UUISelectableComponent)val2).SetSelfInteractive(true);
			}
		}), (float)num, (Stat)null, (string)null, true, 1f);
		value.OnAreaClick(areaType, area);
	}

	private void OnQteLeftBtnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Start" || sequenceName == "Press")
		{
			QteLeftBtnLevelSequence.PlayLevelSequenceByName("Loop");
		}
	}

	private void OnQteRightBtnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Start" || sequenceName == "Press")
		{
			QteRightBtnLevelSequence.PlayLevelSequenceByName("Loop");
		}
	}
}
