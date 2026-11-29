using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerResultBossList : UiPanelBase
{
	private class BossSmallItem : GridProxyAbstract<IBossItemData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnBeforeStartAsync_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public BossSmallItem _003C_003E4__this;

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
				BossSmallItem bossSmallItem = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						bossSmallItem.BossItem = new WheelTowerBossItem();
						UniTask val = bossSmallItem.BossItem.CreateThenShowByActorAsync(((UActorComponent)bossSmallItem.GetItem(0)).GetOwner());
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__2>(ref val2, ref this);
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

		private WheelTowerBossItem? BossItem;

		protected override void OnRegisterComponent()
		{
			int num = 3;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUIText));
			ComponentRegisterInfos = list;
		}

		[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__2))]
		protected override UniTask OnBeforeStartAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003COnBeforeStartAsync_003Ed__2 obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__2>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		public override void Refresh(IBossItemData data, bool isSelected, int gridIndex)
		{
			BossItem?.Refresh(data, isSelected, gridIndex);
			BossItem?.SetTagVisible(isVisible: false);
		}
	}

	private GenericLayout<BossSmallItem, IBossItemData>? GridLayout;

	private LevelSequencePlayer? Player;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIGridLayout gridLayout = GetGridLayout(1);
		if (gridLayout != null)
		{
			GridLayout = new GenericLayout<BossSmallItem, IBossItemData>((UUILayoutBase)(object)gridLayout, CreateBossSmallItem);
		}
		Player = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		Player?.Clear();
	}

	private BossSmallItem CreateBossSmallItem()
	{
		return new BossSmallItem();
	}

	public void Refresh(List<IBossItemData> bossList)
	{
		SetUiActive(visibility: true);
		GridLayout?.RefreshByData(bossList);
		Player?.PlaySequencePurely("Start");
	}
}
