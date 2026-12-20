using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DiceGameBattleTipsView : UiViewBase
{
	private static class EComponents
	{
		public const int BtnClose = 0;

		public const int Content = 1;

		public const int PnlRight = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleTipsView CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals4.DiceTips = new DiceGameDiceTipsPanel
					{
						CloseRequested = () =>
						{
							CS_0024_003C_003E8__locals4.CloseMe();
						}
					};
					UniTask val = CS_0024_003C_003E8__locals4.DiceTips.CreateThenShowByPathAsync(DiceGameDiceTipsPanel.GetResourcePath(), CS_0024_003C_003E8__locals4.GetItem(2));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private DiceGameDiceTipsPanel? DiceTips;

	private DiceGameTipItem? Item;

	public DiceGameBattleTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	internal static void ShowEntity(DiceGameEntityDataComponent entityData)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (entityData.IsWeather())
		{
			DiceGameBattlePopups.ShowWeather(entityData.ConfId);
		}
		else if (UiManager.Instance.IsViewOpen(EUiViewName.DiceGameBattleTipsView))
		{
			UiManager.Instance.CloseView(EUiViewName.DiceGameBattleTipsView);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.DiceGameBattleTipsView, new DiceGameTipItem(entityData.ConfId, entityData.Type, EDiceGameTipsSource.Battle, entityData.IsCore(), entityData.GetBadgeLevel(), entityData));
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, (Action)(() =>
		{
			CloseMe();
		}));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		Item = OpenParam as DiceGameTipItem;
		RefreshRuntime();
	}

	internal void RefreshRuntime()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		DiceGameTipItem diceGameTipItem = Item;
		if (diceGameTipItem == null)
		{
			return;
		}
		if (diceGameTipItem.Entity != null)
		{
			DiceGameMatchModel? currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
			if (currentMatch != null && currentMatch.EntitiesByIncId.TryGetValue(diceGameTipItem.Entity.IncId, out DiceGameEntityDataComponent value))
			{
				diceGameTipItem = (Item = diceGameTipItem with
				{
					Id = value.ConfId,
					Type = value.Type,
					IsCore = value.IsCore(),
					Level = value.GetBadgeLevel(),
					Entity = value
				});
			}
		}
		DiceTips?.Refresh(diceGameTipItem);
	}
}
