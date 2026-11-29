using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Mowing;
using CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.TowerDefence;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonInfoItem : UiPanelBase
{
	private enum EChildType
	{
		TopItem,
		BottomItem,
		ButtonItem,
		RewardItem,
		BottomTipLayout
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CUpdateInstanceDungeonMowingDropDownItem_003Eb__40_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonInfoItem instanceDungeonInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					instanceDungeonInfoItem.InstanceDungeonMowingDropDownItem.SkipDestroyActor = true;
					UniTask val = instanceDungeonInfoItem.InstanceDungeonMowingDropDownItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_DropItem", instanceDungeonInfoItem.GetItem(1));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateInstanceDungeonMowingDropDownItem_003Eb__40_0_003Ed>(ref val2, ref this);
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
				instanceDungeonInfoItem.InstanceDungeonMowingDropDownItem.RefreshItem(instanceDungeonInfoItem.InstanceId);
				instanceDungeonInfoItem.AddChild(instanceDungeonInfoItem.InstanceDungeonMowingDropDownItem);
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
	private struct _003C_003CUpdateRankTimeItem_003Eb__48_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonInfoItem instanceDungeonInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = instanceDungeonInfoItem.InstanceDungeonRankTimeItem.CreateThenShowByResourceIdAsync("UiItem_CheckpointsRInfoTitle", instanceDungeonInfoItem.GetItem(1));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateRankTimeItem_003Eb__48_0_003Ed>(ref val2, ref this);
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
				instanceDungeonInfoItem.InstanceDungeonRankTimeItem?.SetUiActive(visibility: true);
				instanceDungeonInfoItem.InstanceDungeonRankTimeItem?.Refresh();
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
	private struct _003C_003CUpdateRewardItem_003Eb__35_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonInfoItem instanceDungeonInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = instanceDungeonInfoItem.InstanceDungeonEntranceRewardItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_Reward", instanceDungeonInfoItem.GetItem(1));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateRewardItem_003Eb__35_0_003Ed>(ref val2, ref this);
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
				instanceDungeonInfoItem.InstanceDungeonEntranceRewardItem.RefreshItem(instanceDungeonInfoItem.InstanceId);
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
	private struct _003C_003CUpdateRogueBlackFlowerItem_003Eb__43_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonInfoItem instanceDungeonInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = instanceDungeonInfoItem.RogueBlackFlowerItem.CreateThenShowByResourceIdAsync("UiItem_CheckpointsRReward", instanceDungeonInfoItem.GetItem(3));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateRogueBlackFlowerItem_003Eb__43_0_003Ed>(ref val2, ref this);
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
				RoguelikeBlackFlowerInstanceItem? rogueBlackFlowerItem = instanceDungeonInfoItem.RogueBlackFlowerItem;
				if (rogueBlackFlowerItem != null)
				{
					rogueBlackFlowerItem.GetRootItem().SetHierarchyIndex(0);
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass30_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdateInstanceDungeonBuffItem_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass30_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass30_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.InstanceDungeonBuffItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_Buff", obj._003C_003E4__this.GetItem(0));
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateInstanceDungeonBuffItem_003Eb__0_003Ed>(ref val2, ref this);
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
					obj._003C_003E4__this.InstanceDungeonBuffItem?.RefreshItem(obj.monsterTips, obj.showMonsterPreview, obj.showType);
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

		public InstanceDungeonInfoItem _003C_003E4__this;

		public string monsterTips;

		public bool showMonsterPreview;

		public InstanceDungeonBuffItem.EBuffInfoType showType;

		[AsyncStateMachine(typeof(_003C_003CUpdateInstanceDungeonBuffItem_003Eb__0_003Ed))]
		internal UniTask _003CUpdateInstanceDungeonBuffItem_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdateInstanceDungeonBuffItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdateInstanceDungeonBuffItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass31_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdateInstanceDungeonEntranceTowerDefenceItem_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass31_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass31_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.InstanceDungeonEntranceTowerDefenceItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_Reward", obj._003C_003E4__this.GetItem(0));
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateInstanceDungeonEntranceTowerDefenceItem_003Eb__0_003Ed>(ref val2, ref this);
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
					obj._003C_003E4__this.InstanceDungeonEntranceTowerDefenceItem.RefreshItem(obj.data);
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

		public InstanceDungeonInfoItem _003C_003E4__this;

		public List<TItem> data;

		[AsyncStateMachine(typeof(_003C_003CUpdateInstanceDungeonEntranceTowerDefenceItem_003Eb__0_003Ed))]
		internal UniTask _003CUpdateInstanceDungeonEntranceTowerDefenceItem_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdateInstanceDungeonEntranceTowerDefenceItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdateInstanceDungeonEntranceTowerDefenceItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass32_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdateLineItem_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass32_0 _003C_003E4__this;

			private Awaiter<AActor?> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0070: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				//IL_009a: Unknown result type (might be due to invalid IL or missing references)
				//IL_009f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass32_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<AActor> val;
					if (num != 0)
					{
						val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_InstanceDungeon_Rline", obj._003C_003E4__this.GetItem(1), null, (EResourceLoadPriority)100).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003C_003CUpdateLineItem_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					AActor result = val.GetResult();
					if (result != null)
					{
						InstanceDungeonInfoItem instanceDungeonInfoItem = obj._003C_003E4__this;
						UActorComponent componentByClass = result.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
						instanceDungeonInfoItem.LineItem = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
						obj._003C_003E4__this.LineItem.SetUIActive(obj.isNeedLineItem);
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

		public InstanceDungeonInfoItem _003C_003E4__this;

		public bool isNeedLineItem;

		[AsyncStateMachine(typeof(_003C_003CUpdateLineItem_003Eb__0_003Ed))]
		internal UniTask _003CUpdateLineItem_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdateLineItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdateLineItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass33_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdateInstanceDungeonRecommendLevelItem_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass33_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass33_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.InstanceDungeonRecommendLevelItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_RecommenLevel", obj._003C_003E4__this.GetItem(1));
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateInstanceDungeonRecommendLevelItem_003Eb__0_003Ed>(ref val2, ref this);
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
					obj._003C_003E4__this.InstanceDungeonRecommendLevelItem.RefreshItem(obj.level);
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

		public InstanceDungeonInfoItem _003C_003E4__this;

		public TowerDefenseRecommendLevel level;

		[AsyncStateMachine(typeof(_003C_003CUpdateInstanceDungeonRecommendLevelItem_003Eb__0_003Ed))]
		internal UniTask _003CUpdateInstanceDungeonRecommendLevelItem_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdateInstanceDungeonRecommendLevelItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdateInstanceDungeonRecommendLevelItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass34_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass34_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass34_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.InstanceDungeonTimeCountAndCostItem.CreateThenShowByResourceIdAsync("UiItem_CheckpointsRCountAndCost", obj._003C_003E4__this.GetItem(1));
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__0_003Ed>(ref val2, ref this);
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
					obj._003C_003E4__this.InstanceDungeonTimeCountAndCostItem.RefreshItem(obj.costItem[0], obj._003C_003E4__this.InstanceId);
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
		private struct _003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass34_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass34_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.InstanceDungeonCostItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_Cost", obj._003C_003E4__this.GetItem(1));
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__1_003Ed>(ref val2, ref this);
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
					obj._003C_003E4__this.InstanceDungeonCostItem.RefreshItem(obj.costItem[0]);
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

		public InstanceDungeonInfoItem _003C_003E4__this;

		public List<TItem> costItem;

		[AsyncStateMachine(typeof(_003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__0_003Ed))]
		internal UniTask _003CUpdateInstanceDungeonTimeCountCostItem_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__1_003Ed))]
		internal UniTask _003CUpdateInstanceDungeonTimeCountCostItem_003Eb__1()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass36_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdateBottomTips_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass36_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00da: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass36_0 obj = _003C_003E4__this;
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
							goto IL_010b;
						}
						val2 = obj._003C_003E4__this.LoadInstanceDungeonBottomTipTemplateItem();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateBottomTips_003Eb__0_003Ed>(ref val, ref this);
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
					obj._003C_003E4__this.InitInstanceDungeonBottomTipLayout();
					if (obj._003C_003E4__this.InstanceDungeonBottomTipLayout != null)
					{
						val2 = obj._003C_003E4__this.InstanceDungeonBottomTipLayout.RefreshByDataAsync(obj.dataList ?? new List<InstanceDungeonBottomTipItemData>());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateBottomTips_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_010b;
					}
					goto end_IL_000e;
					IL_010b:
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

		public InstanceDungeonInfoItem _003C_003E4__this;

		public List<InstanceDungeonBottomTipItemData> dataList;

		[AsyncStateMachine(typeof(_003C_003CUpdateBottomTips_003Eb__0_003Ed))]
		internal UniTask _003CUpdateBottomTips_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdateBottomTips_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdateBottomTips_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass44_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdatePictureItem_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass44_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass44_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.InstanceDungeonPicItem.CreateThenShowByResourceIdAsync("UiItem_CheckpointsRPic", obj._003C_003E4__this.GetItem(0));
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdatePictureItem_003Eb__0_003Ed>(ref val2, ref this);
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
					obj._003C_003E4__this.InstanceDungeonPicItem?.SetUiActive(visibility: true);
					obj._003C_003E4__this.InstanceDungeonPicItem?.RefreshItem(obj.dataGetter());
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

		public InstanceDungeonInfoItem _003C_003E4__this;

		public TPictureItemDataGetter dataGetter;

		[AsyncStateMachine(typeof(_003C_003CUpdatePictureItem_003Eb__0_003Ed))]
		internal UniTask _003CUpdatePictureItem_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdatePictureItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdatePictureItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass45_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdateDescWidelyItem_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass45_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass45_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.InstanceDungeonDescWidelyItem.CreateThenShowByResourceIdAsync("UiItem_CheckpointsRText", obj._003C_003E4__this.GetItem(0));
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateDescWidelyItem_003Eb__0_003Ed>(ref val2, ref this);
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
					obj._003C_003E4__this.InstanceDungeonDescWidelyItem?.SetUiActive(visibility: true);
					obj._003C_003E4__this.InstanceDungeonDescWidelyItem?.RefreshItem(obj.dataGetter());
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

		public InstanceDungeonInfoItem _003C_003E4__this;

		public TDescWidelyItemDataGetter dataGetter;

		[AsyncStateMachine(typeof(_003C_003CUpdateDescWidelyItem_003Eb__0_003Ed))]
		internal UniTask _003CUpdateDescWidelyItem_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdateDescWidelyItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdateDescWidelyItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass46_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdateTitleWidelyItem_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass46_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass46_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.InstanceDungeonTitleWidelyItem.CreateThenShowByResourceIdAsync("UiItem_CheckpointsRTitleA", obj._003C_003E4__this.GetItem(0));
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateTitleWidelyItem_003Eb__0_003Ed>(ref val2, ref this);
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
					obj._003C_003E4__this.InstanceDungeonTitleWidelyItem?.SetUiActive(visibility: true);
					obj._003C_003E4__this.InstanceDungeonTitleWidelyItem?.RefreshItem(obj.dataGetter());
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

		public InstanceDungeonInfoItem _003C_003E4__this;

		public TTitleWidelyItemDataGetter dataGetter;

		[AsyncStateMachine(typeof(_003C_003CUpdateTitleWidelyItem_003Eb__0_003Ed))]
		internal UniTask _003CUpdateTitleWidelyItem_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdateTitleWidelyItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdateTitleWidelyItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass47_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdateScoreListItem_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass47_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass47_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.InstanceDungeonScoreListItem.CreateThenShowByResourceIdAsync("UiItem_CheckpointsRRaceScore", obj._003C_003E4__this.GetItem(1));
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateScoreListItem_003Eb__0_003Ed>(ref val2, ref this);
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
					obj._003C_003E4__this.InstanceDungeonScoreListItem?.SetUiActive(visibility: true);
					obj._003C_003E4__this.InstanceDungeonScoreListItem?.RefreshItem(obj.dataGetter());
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

		public InstanceDungeonInfoItem _003C_003E4__this;

		public TScoreListItemDataGetter dataGetter;

		[AsyncStateMachine(typeof(_003C_003CUpdateScoreListItem_003Eb__0_003Ed))]
		internal UniTask _003CUpdateScoreListItem_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdateScoreListItem_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdateScoreListItem_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadInstanceDungeonBottomTipTemplateItem_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonInfoItem instanceDungeonInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				}
				if (instanceDungeonInfoItem.InstanceDungeonBottomTipTemplateItem == null)
				{
					instanceDungeonInfoItem.InstanceDungeonBottomTipTemplateItem = new InstanceDungeonBottomTipItem();
					UniTask val2 = instanceDungeonInfoItem.InstanceDungeonBottomTipTemplateItem.CreateByResourceIdAsync("UiItem_InstanceDungeon_Rtips", TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)instanceDungeonInfoItem.GetVerticalLayout(4)).RootUIComp));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadInstanceDungeonBottomTipTemplateItem_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_0099;
				}
				goto end_IL_000e;
				IL_0099:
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
	private struct _003COnBeforeStartAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonInfoItem instanceDungeonInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					instanceDungeonInfoItem.InstanceDungeonRightTitleItem = new InstanceDungeonRightTitleItem();
					list.Add(instanceDungeonInfoItem.InstanceDungeonRightTitleItem.CreateByResourceIdAsync("UiItem_InstanceDungeon_RightTitle", instanceDungeonInfoItem.GetItem(0)));
					instanceDungeonInfoItem.InstanceDungeonStartButtonItem = new InstanceDungeonStartButtonItem();
					list.Add(instanceDungeonInfoItem.InstanceDungeonStartButtonItem.CreateByResourceIdAsync("UiItem_InstanceDungeon_StartButton", instanceDungeonInfoItem.GetItem(2)));
					instanceDungeonInfoItem.InstanceDungeonMatchingItem = new InstanceDungeonMatchingItem();
					list.Add(instanceDungeonInfoItem.InstanceDungeonMatchingItem.CreateByResourceIdAsync("UiItem_InstanceDungeon_MatchingItem", instanceDungeonInfoItem.GetItem(2)));
					instanceDungeonInfoItem.InstanceDungeonLockItem = new InstanceDungeonLockItem();
					list.Add(instanceDungeonInfoItem.InstanceDungeonLockItem.CreateByResourceIdAsync("UiItem_InstanceDungeon_Lock", instanceDungeonInfoItem.GetItem(2)));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val2, ref this);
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
	private struct _003CRefreshItem_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonInfoItem _003C_003E4__this;

		public int instanceId;

		private List<Func<UniTask>>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonInfoItem instanceDungeonInfoItem = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_01a6;
				}
				instanceDungeonInfoItem.InstanceId = instanceId;
				Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
				if (config.HasValue)
				{
					InstanceDungeon value;
					if (InstanceDungeonEntranceController.Instance.CheckRightTitleAvailableByInstanceId(instanceId))
					{
						InstanceDungeonRightTitleItem? instanceDungeonRightTitleItem = instanceDungeonInfoItem.InstanceDungeonRightTitleItem;
						value = config.Value;
						string mapName = value.MapName;
						value = config.Value;
						string dungeonDesc = value.DungeonDesc;
						value = config.Value;
						instanceDungeonRightTitleItem.RefreshItem(mapName, dungeonDesc, new List<int>(value.RecommendElementIter()));
					}
					InstanceDungeonStartButtonItem? instanceDungeonStartButtonItem = instanceDungeonInfoItem.InstanceDungeonStartButtonItem;
					value = config.Value;
					instanceDungeonStartButtonItem.RefreshItem(value.OnlineType);
					instanceDungeonInfoItem.UpdateRogueBlackFlowerItem(config.Value);
					InstanceDungeon value2 = config.Value;
					value = config.Value;
					string monsterTips = value.MonsterTips;
					value = config.Value;
					instanceDungeonInfoItem.UpdateInstanceDungeonBuffItem(value2, monsterTips, value.MonsterPreviewLength > 0);
					value = config.Value;
					instanceDungeonInfoItem.UpdateInstanceDungeonEntranceTowerDefenceItem((EDungeonSubType)value.InstSubType);
					value = config.Value;
					instanceDungeonInfoItem.UpdateLineItem((EDungeonSubType)value.InstSubType);
					instanceDungeonInfoItem.UpdateRankTimeItem(instanceId);
					value = config.Value;
					instanceDungeonInfoItem.UpdateInstanceDungeonRecommendLevelItem((EDungeonSubType)value.InstSubType);
					instanceDungeonInfoItem.UpdateRewardItem();
					value = config.Value;
					instanceDungeonInfoItem.UpdateBottomTips((EDungeonSubType)value.InstSubType);
					instanceDungeonInfoItem.UpdateInstanceDungeonLockItemAndCostItem();
					value = config.Value;
					instanceDungeonInfoItem.UpdateInstanceDungeonMowingDropDownItem((EDungeonSubType)value.InstSubType);
					instanceDungeonInfoItem.UpdateTitleWidelyItem(instanceId);
					instanceDungeonInfoItem.UpdatePictureItem(instanceId);
					instanceDungeonInfoItem.UpdateDescWidelyItem(instanceId);
					instanceDungeonInfoItem.UpdateScoreListItem(instanceId);
					_003C_003E7__wrap1 = instanceDungeonInfoItem.LoadList.GetEnumerator();
					goto IL_01a6;
				}
				goto end_IL_000e;
				IL_01a6:
				try
				{
					if (num != 0)
					{
						goto IL_0217;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0210;
					IL_0210:
					val.GetResult();
					goto IL_0217;
					IL_0217:
					if (_003C_003E7__wrap1.MoveNext())
					{
						UniTask val2 = _003C_003E7__wrap1.Current();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshItem_003Ed__29>(ref val, ref this);
							return;
						}
						goto IL_0210;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
				instanceDungeonInfoItem.LoadList.Clear();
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

	private int InstanceId;

	private InstanceDungeonRightTitleItem? InstanceDungeonRightTitleItem;

	private InstanceDungeonBuffItem? InstanceDungeonBuffItem;

	private InstanceDungeonEntranceTowerDefenceItem? InstanceDungeonEntranceTowerDefenceItem;

	private InstanceDungeonRecommendLevelItem? InstanceDungeonRecommendLevelItem;

	private InstanceDungeonCostItem? InstanceDungeonCostItem;

	private InstanceDungeonTimeCountAndCostItem? InstanceDungeonTimeCountAndCostItem;

	private InstanceDungeonEntranceRewardItem? InstanceDungeonEntranceRewardItem;

	private InstanceDungeonMowingDropDownItem? InstanceDungeonMowingDropDownItem;

	private InstanceDungeonStartButtonItem? InstanceDungeonStartButtonItem;

	private InstanceDungeonMatchingItem? InstanceDungeonMatchingItem;

	private InstanceDungeonLockItem? InstanceDungeonLockItem;

	private RoguelikeBlackFlowerInstanceItem? RogueBlackFlowerItem;

	private UUIItem? LineItem;

	private InstanceDungeonBottomTipItem? InstanceDungeonBottomTipTemplateItem;

	private GenericLayout<InstanceDungeonBottomTipItem, InstanceDungeonBottomTipItemData>? InstanceDungeonBottomTipLayout;

	private InstanceDungeonPicItem? InstanceDungeonPicItem;

	private InstanceDungeonDescWidelyItem? InstanceDungeonDescWidelyItem;

	private InstanceDungeonTitleWidelyItem? InstanceDungeonTitleWidelyItem;

	private InstanceDungeonScoreListItem? InstanceDungeonScoreListItem;

	private InstanceDungeonRankTimeItem? InstanceDungeonRankTimeItem;

	private List<Func<UniTask>> LoadList = new List<Func<UniTask>>();

	private InstanceDungeonViewModelBase ParentModel;

	protected override void OnRegisterComponent()
	{
		ParentModel = (OpenParam as InstanceDungeonViewModelBase) ?? throw new ArgumentNullException("OpenParam");
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__25))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshInstancedRecommendLevel, (Action)OnRefreshInstancedRecommendLevel);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshInstancedRecommendLevel, (Action)OnRefreshInstancedRecommendLevel);
	}

	public void InitButton(Action onClickBtnSoloCallBack, Action onClickBtnMultipleCallBack, Action onClickBtnTeamCallBack)
	{
		InstanceDungeonStartButtonItem.OnClickBtnSoloCallBack = onClickBtnSoloCallBack;
		InstanceDungeonStartButtonItem.OnClickBtnMultipleCallBack = onClickBtnMultipleCallBack;
		InstanceDungeonStartButtonItem.OnClickBtnTeamCallBack = onClickBtnTeamCallBack;
	}

	[AsyncStateMachine(typeof(_003CRefreshItem_003Ed__29))]
	public UniTask RefreshItem(int instanceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshItem_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.instanceId = instanceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshItem_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateInstanceDungeonBuffItem(InstanceDungeon config, string monsterTips, bool showMonsterPreview)
	{
		_003C_003Ec__DisplayClass30_0 CS_0024_003C_003E8__locals10 = new _003C_003Ec__DisplayClass30_0();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.monsterTips = monsterTips;
		CS_0024_003C_003E8__locals10.showMonsterPreview = showMonsterPreview;
		if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals10.monsterTips) && !CS_0024_003C_003E8__locals10.showMonsterPreview)
		{
			InstanceDungeonBuffItem?.SetActive(visibility: false);
			return;
		}
		bool flag = config.InstSubType == 4;
		CS_0024_003C_003E8__locals10.showType = (flag ? CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent.InstanceDungeonBuffItem.EBuffInfoType.Resistance : CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent.InstanceDungeonBuffItem.EBuffInfoType.Buff);
		if (InstanceDungeonBuffItem == null)
		{
			InstanceDungeonBuffItem = new InstanceDungeonBuffItem();
			LoadList.Add([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass30_0._003C_003CUpdateInstanceDungeonBuffItem_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass30_0._003C_003CUpdateInstanceDungeonBuffItem_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals10;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass30_0._003C_003CUpdateInstanceDungeonBuffItem_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
		else
		{
			InstanceDungeonBuffItem?.SetActive(visibility: true);
			InstanceDungeonBuffItem?.RefreshItem(CS_0024_003C_003E8__locals10.monsterTips, CS_0024_003C_003E8__locals10.showMonsterPreview, CS_0024_003C_003E8__locals10.showType);
		}
	}

	private void UpdateInstanceDungeonEntranceTowerDefenceItem(EDungeonSubType subType)
	{
		_003C_003Ec__DisplayClass31_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass31_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if (subType != EDungeonSubType.TowerDefense)
		{
			InstanceDungeonEntranceTowerDefenceItem?.SetActive(visibility: false);
			return;
		}
		CS_0024_003C_003E8__locals4.data = TowerDefenseController.Instance.BuildPhantomForInstanceDungeonEntranceData(InstanceId);
		if (InstanceDungeonEntranceTowerDefenceItem == null)
		{
			InstanceDungeonEntranceTowerDefenceItem = new InstanceDungeonEntranceTowerDefenceItem();
			LoadList.Add([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass31_0._003C_003CUpdateInstanceDungeonEntranceTowerDefenceItem_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass31_0._003C_003CUpdateInstanceDungeonEntranceTowerDefenceItem_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass31_0._003C_003CUpdateInstanceDungeonEntranceTowerDefenceItem_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
		else
		{
			InstanceDungeonEntranceTowerDefenceItem.SetActive(visibility: true);
			InstanceDungeonEntranceTowerDefenceItem.RefreshItem(CS_0024_003C_003E8__locals4.data);
		}
	}

	private void UpdateLineItem(EDungeonSubType subType)
	{
		_003C_003Ec__DisplayClass32_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass32_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.isNeedLineItem = subType == EDungeonSubType.MowingRisk;
		if (!CS_0024_003C_003E8__locals4.isNeedLineItem && LineItem != null)
		{
			LineItem.SetUIActive(false);
		}
		else if (LineItem == null)
		{
			LoadList.Add([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass32_0._003C_003CUpdateLineItem_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass32_0._003C_003CUpdateLineItem_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass32_0._003C_003CUpdateLineItem_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
		else
		{
			LineItem.SetUIActive(true);
		}
	}

	private void UpdateInstanceDungeonRecommendLevelItem(EDungeonSubType subType)
	{
		_003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass33_0();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		if (subType != EDungeonSubType.TowerDefense && subType != EDungeonSubType.Mowing && subType != EDungeonSubType.MowingRisk)
		{
			InstanceDungeonRecommendLevelItem?.SetActive(visibility: false);
			return;
		}
		CS_0024_003C_003E8__locals8.level = new TowerDefenseRecommendLevel
		{
			TextId = "RecommendLevel",
			Level = 0
		};
		switch (subType)
		{
		case EDungeonSubType.TowerDefense:
			CS_0024_003C_003E8__locals8.level = TowerDefenseController.Instance.BuildRecommendLevelForInstanceDungeonEntranceData(InstanceId);
			break;
		case EDungeonSubType.MowingRisk:
		{
			IMowingRiskInstanceRecommendData mowingRiskInstanceRecommendData = MowingRiskModel.Instance.BuildInstanceRecommendDataByInstanceId(InstanceId);
			CS_0024_003C_003E8__locals8.level.TextId = mowingRiskInstanceRecommendData.TextId;
			CS_0024_003C_003E8__locals8.level.Level = mowingRiskInstanceRecommendData.RecommendLevel;
			break;
		}
		default:
		{
			int? num = ActivityMowingController.Instance.GetMowingActivityData()?.GetLevelDiffRecommendLevel(InstanceId);
			CS_0024_003C_003E8__locals8.level.Level = num.GetValueOrDefault();
			break;
		}
		}
		if (InstanceDungeonRecommendLevelItem == null)
		{
			InstanceDungeonRecommendLevelItem = new InstanceDungeonRecommendLevelItem();
			LoadList.Add([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass33_0._003C_003CUpdateInstanceDungeonRecommendLevelItem_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass33_0._003C_003CUpdateInstanceDungeonRecommendLevelItem_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass33_0._003C_003CUpdateInstanceDungeonRecommendLevelItem_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
		else
		{
			InstanceDungeonRecommendLevelItem.SetActive(visibility: true);
			InstanceDungeonRecommendLevelItem.RefreshItem(CS_0024_003C_003E8__locals8.level);
		}
	}

	private void UpdateInstanceDungeonTimeCountCostItem()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass34_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass34_0();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(InstanceId);
		if (!config.HasValue)
		{
			return;
		}
		InstanceDungeon value = config.Value;
		bool flag = value.InstSubType == 4;
		int? instancePowerCost = InstanceDungeonEntranceModel.Instance.GetInstancePowerCost(InstanceId);
		if (!instancePowerCost.HasValue || instancePowerCost <= 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals6.costItem = ExchangeRewardModel.Instance.GetExchangeNormalConsume(InstanceId);
		if (flag)
		{
			if (InstanceDungeonTimeCountAndCostItem == null)
			{
				InstanceDungeonTimeCountAndCostItem = new InstanceDungeonTimeCountAndCostItem();
				LoadList.Add([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass34_0._003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__0_003Ed))] () =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass34_0._003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__0_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
					obj._003C_003E4__this = CS_0024_003C_003E8__locals6;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass34_0._003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__0_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				});
			}
			else
			{
				InstanceDungeonTimeCountAndCostItem.SetActive(visibility: true);
				InstanceDungeonTimeCountAndCostItem.RefreshItem(CS_0024_003C_003E8__locals6.costItem[0], InstanceId);
			}
		}
		else if (InstanceDungeonCostItem == null)
		{
			InstanceDungeonCostItem = new InstanceDungeonCostItem();
			LoadList.Add([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass34_0._003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__1_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass34_0._003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__1_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals6;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass34_0._003C_003CUpdateInstanceDungeonTimeCountCostItem_003Eb__1_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
		else
		{
			InstanceDungeonCostItem.SetActive(visibility: true);
			InstanceDungeonCostItem.RefreshItem(CS_0024_003C_003E8__locals6.costItem[0]);
		}
	}

	private void UpdateRewardItem()
	{
		if (InstanceDungeonEntranceModel.Instance.GetInstanceDungeonReward(InstanceId).Item1.Count <= 0)
		{
			InstanceDungeonEntranceRewardItem?.SetActive(visibility: false);
		}
		else if (InstanceDungeonEntranceRewardItem == null)
		{
			InstanceDungeonEntranceRewardItem = new InstanceDungeonEntranceRewardItem();
			LoadList.Add([AsyncStateMachine(typeof(_003C_003CUpdateRewardItem_003Eb__35_0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003CUpdateRewardItem_003Eb__35_0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003CUpdateRewardItem_003Eb__35_0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
		else
		{
			InstanceDungeonEntranceRewardItem.SetActive(visibility: true);
			InstanceDungeonEntranceRewardItem.RefreshItem(InstanceId);
		}
	}

	private void UpdateBottomTips(EDungeonSubType subType)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass36_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass36_0();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.dataList = null;
		if (subType == EDungeonSubType.MowingRisk)
		{
			CS_0024_003C_003E8__locals8.dataList = new List<InstanceDungeonBottomTipItemData>();
			MowingRiskModel instance = MowingRiskModel.Instance;
			RiskHarvestInst riskHarvestInstConfigByInstanceId = instance.GetRiskHarvestInstConfigByInstanceId(InstanceId);
			int maxScoreByInstanceId = instance.GetMaxScoreByInstanceId(InstanceId);
			InstanceDungeonBottomTipItemData instanceDungeonBottomTipItemData = new InstanceDungeonBottomTipItemData();
			instanceDungeonBottomTipItemData.TextId = "riskofrain_total_num";
			instanceDungeonBottomTipItemData.TextArgs = new string[1] { maxScoreByInstanceId.ToString() };
			InstanceDungeonBottomTipItemData item = instanceDungeonBottomTipItemData;
			CS_0024_003C_003E8__locals8.dataList.Add(item);
			if (!riskHarvestInstConfigByInstanceId.Accumulate)
			{
				int monsterRatioByInstanceId = instance.GetMonsterRatioByInstanceId(InstanceId);
				instanceDungeonBottomTipItemData = new InstanceDungeonBottomTipItemData();
				instanceDungeonBottomTipItemData.TextId = "riskofrain_ratio_num";
				instanceDungeonBottomTipItemData.TextArgs = new string[1] { monsterRatioByInstanceId.ToString() };
				InstanceDungeonBottomTipItemData item2 = instanceDungeonBottomTipItemData;
				CS_0024_003C_003E8__locals8.dataList.Add(item2);
			}
		}
		if (CS_0024_003C_003E8__locals8.dataList == null || CS_0024_003C_003E8__locals8.dataList.Count == 0)
		{
			((ULGUIBehaviour)GetVerticalLayout(4)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		((ULGUIBehaviour)GetVerticalLayout(4)).RootUIComp.Get().SetUIActive(true);
		LoadList.Add([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass36_0._003C_003CUpdateBottomTips_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass36_0._003C_003CUpdateBottomTips_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass36_0._003C_003CUpdateBottomTips_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	[AsyncStateMachine(typeof(_003CLoadInstanceDungeonBottomTipTemplateItem_003Ed__37))]
	private UniTask LoadInstanceDungeonBottomTipTemplateItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadInstanceDungeonBottomTipTemplateItem_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadInstanceDungeonBottomTipTemplateItem_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitInstanceDungeonBottomTipLayout()
	{
		if (InstanceDungeonBottomTipLayout == null)
		{
			UUIVerticalLayout verticalLayout = GetVerticalLayout(4);
			InstanceDungeonBottomTipLayout = new GenericLayout<InstanceDungeonBottomTipItem, InstanceDungeonBottomTipItemData>((UUILayoutBase)(object)verticalLayout, CreateInstanceDungeonBottomTipItem);
		}
	}

	private InstanceDungeonBottomTipItem CreateInstanceDungeonBottomTipItem()
	{
		return new InstanceDungeonBottomTipItem();
	}

	private void UpdateInstanceDungeonMowingDropDownItem(EDungeonSubType subType)
	{
		bool flag = subType == EDungeonSubType.Mowing;
		bool flag2 = InstanceDungeonEntranceModel.Instance.CheckInstanceUnlock(InstanceId);
		if (!flag || !flag2)
		{
			InstanceDungeonMowingDropDownItem?.SetActive(visibility: false);
		}
		else if (InstanceDungeonMowingDropDownItem == null)
		{
			InstanceDungeonMowingDropDownItem = new InstanceDungeonMowingDropDownItem();
			LoadList.Add([AsyncStateMachine(typeof(_003C_003CUpdateInstanceDungeonMowingDropDownItem_003Eb__40_0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003CUpdateInstanceDungeonMowingDropDownItem_003Eb__40_0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003CUpdateInstanceDungeonMowingDropDownItem_003Eb__40_0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
		else
		{
			InstanceDungeonMowingDropDownItem.SetActive(visibility: true);
			InstanceDungeonMowingDropDownItem.RefreshItem(InstanceId);
		}
	}

	public void SetMatchingItemActive(bool isShow)
	{
		bool flag = InstanceDungeonEntranceModel.Instance.CheckInstanceUnlock(InstanceId);
		InstanceDungeonStartButtonItem?.SetActive(!isShow & flag);
		InstanceDungeonMatchingItem?.SetActive(isShow);
	}

	public void UpdateInstanceDungeonLockItemAndCostItem()
	{
		bool flag = InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Matching;
		InstanceDungeonTimeCountAndCostItem?.SetActive(visibility: false);
		if (ParentModel.CheckInstanceUnlock(InstanceId))
		{
			UpdateInstanceDungeonTimeCountCostItem();
			InstanceDungeonStartButtonItem.SetActive(!flag);
			InstanceDungeonLockItem.SetActive(visibility: false);
			InstanceDungeonMatchingItem?.SetActive(flag);
			return;
		}
		TableTextArgNew unlockConditionTextId = ParentModel.GetUnlockConditionTextId(InstanceId);
		if (unlockConditionTextId != null)
		{
			InstanceDungeonLockItem.RefreshItem(unlockConditionTextId);
		}
		InstanceDungeonStartButtonItem.SetActive(visibility: false);
		InstanceDungeonLockItem.SetActive(visibility: true);
		InstanceDungeonMatchingItem?.SetActive(visibility: false);
	}

	private void UpdateRogueBlackFlowerItem(InstanceDungeon dungeonConfig)
	{
		bool flag = dungeonConfig.InstSubType == 15;
		bool flag2 = RoguelikeModel.Instance.HasBlackFlowerExchanged(InstanceId);
		if (!(flag & flag2))
		{
			RogueBlackFlowerItem?.SetActive(visibility: false);
		}
		else if (RogueBlackFlowerItem == null)
		{
			RogueBlackFlowerItem = new RoguelikeBlackFlowerInstanceItem();
			LoadList.Add([AsyncStateMachine(typeof(_003C_003CUpdateRogueBlackFlowerItem_003Eb__43_0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003CUpdateRogueBlackFlowerItem_003Eb__43_0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003CUpdateRogueBlackFlowerItem_003Eb__43_0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
		else
		{
			RogueBlackFlowerItem.SetActive(visibility: true);
		}
	}

	private void UpdatePictureItem(int uid)
	{
		_003C_003Ec__DisplayClass44_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass44_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.dataGetter = InstanceDungeonEntranceController.Instance.GetPictureItemDataGetter(uid);
		if (CS_0024_003C_003E8__locals5.dataGetter == null)
		{
			InstanceDungeonPicItem?.SetUiActive(visibility: false);
		}
		else if (InstanceDungeonPicItem == null)
		{
			InstanceDungeonPicItem = new InstanceDungeonPicItem();
			LoadList.Add([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass44_0._003C_003CUpdatePictureItem_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass44_0._003C_003CUpdatePictureItem_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass44_0._003C_003CUpdatePictureItem_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
		else
		{
			InstanceDungeonPicItem.SetUiActive(visibility: true);
			InstanceDungeonPicItem.RefreshItem(CS_0024_003C_003E8__locals5.dataGetter());
		}
	}

	private void UpdateDescWidelyItem(int uid)
	{
		_003C_003Ec__DisplayClass45_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass45_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.dataGetter = InstanceDungeonEntranceController.Instance.GetDescWidelyItemDataGetter(uid);
		if (CS_0024_003C_003E8__locals5.dataGetter == null)
		{
			InstanceDungeonDescWidelyItem?.SetUiActive(visibility: false);
		}
		else if (InstanceDungeonDescWidelyItem == null)
		{
			InstanceDungeonDescWidelyItem = new InstanceDungeonDescWidelyItem();
			LoadList.Add([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass45_0._003C_003CUpdateDescWidelyItem_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass45_0._003C_003CUpdateDescWidelyItem_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass45_0._003C_003CUpdateDescWidelyItem_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
		else
		{
			InstanceDungeonDescWidelyItem.SetUiActive(visibility: true);
			InstanceDungeonDescWidelyItem.RefreshItem(CS_0024_003C_003E8__locals5.dataGetter());
		}
	}

	private void UpdateTitleWidelyItem(int uid)
	{
		_003C_003Ec__DisplayClass46_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass46_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.dataGetter = InstanceDungeonEntranceController.Instance.GetTitleWidelyItemDataGetter(uid);
		if (CS_0024_003C_003E8__locals5.dataGetter == null)
		{
			InstanceDungeonTitleWidelyItem?.SetUiActive(visibility: false);
		}
		else if (InstanceDungeonTitleWidelyItem == null)
		{
			InstanceDungeonTitleWidelyItem = new InstanceDungeonTitleWidelyItem();
			LoadList.Add([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass46_0._003C_003CUpdateTitleWidelyItem_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass46_0._003C_003CUpdateTitleWidelyItem_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass46_0._003C_003CUpdateTitleWidelyItem_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
		else
		{
			InstanceDungeonTitleWidelyItem.SetUiActive(visibility: true);
			InstanceDungeonTitleWidelyItem.RefreshItem(CS_0024_003C_003E8__locals5.dataGetter());
		}
	}

	private void UpdateScoreListItem(int uid)
	{
		_003C_003Ec__DisplayClass47_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass47_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.dataGetter = InstanceDungeonEntranceController.Instance.GetScoreListItemDataGetter(uid);
		if (CS_0024_003C_003E8__locals5.dataGetter == null)
		{
			InstanceDungeonScoreListItem?.SetUiActive(visibility: false);
		}
		else if (InstanceDungeonScoreListItem == null)
		{
			InstanceDungeonScoreListItem = new InstanceDungeonScoreListItem();
			LoadList.Add([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass47_0._003C_003CUpdateScoreListItem_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass47_0._003C_003CUpdateScoreListItem_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass47_0._003C_003CUpdateScoreListItem_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
		else
		{
			InstanceDungeonScoreListItem.SetUiActive(visibility: true);
			InstanceDungeonScoreListItem.RefreshItem(CS_0024_003C_003E8__locals5.dataGetter());
		}
	}

	private void UpdateRankTimeItem(int instanceId)
	{
		if (ParentModel.RankItemModel == null)
		{
			InstanceDungeonRankTimeItem?.SetUiActive(visibility: false);
			return;
		}
		ParentModel.RankItemModel.RefreshInstance(instanceId);
		if (InstanceDungeonRankTimeItem == null)
		{
			InstanceDungeonRankTimeItem = new InstanceDungeonRankTimeItem();
			InstanceDungeonRankTimeItem.OpenParam = ParentModel.RankItemModel;
			LoadList.Add([AsyncStateMachine(typeof(_003C_003CUpdateRankTimeItem_003Eb__48_0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003CUpdateRankTimeItem_003Eb__48_0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003CUpdateRankTimeItem_003Eb__48_0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
		}
		else
		{
			InstanceDungeonRankTimeItem.SetUiActive(visibility: true);
			InstanceDungeonRankTimeItem.Refresh();
		}
	}

	public void SetLockText(string lockText)
	{
		InstanceDungeonLockItem.SetActive(visibility: true);
		InstanceDungeonLockItem.SetLockText(lockText);
	}

	private void OnRefreshInstancedRecommendLevel()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(InstanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			UpdateInstanceDungeonRecommendLevelItem((EDungeonSubType)value.InstSubType);
		}
	}
}
