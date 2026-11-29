using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerResultView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateResultContent_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerResultView wheelTowerResultView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					wheelTowerResultView.Content = ((UUIScrollViewComponent)wheelTowerResultView.GetScrollViewWithScrollbar(3)).GetContent().GetUIItem();
					wheelTowerResultView.RoundItem = new WheelTowerResultRoundItem();
					wheelTowerResultView.ScoreList = new WheelTowerResultScoreList();
					wheelTowerResultView.BossList = new WheelTowerResultBossList();
					val2 = wheelTowerResultView.RoundItem.CreateByResourceIdAsync("UiItem_WheelTowerRoundDescInfo", wheelTowerResultView.Content);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateResultContent_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_00c0;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012f;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_012f:
					val.GetResult();
					val2 = wheelTowerResultView.BossList.CreateByResourceIdAsync("UiItem_WheelTowerBossRushGrid", wheelTowerResultView.Content);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateResultContent_003Ed__23>(ref val, ref this);
						return;
					}
					break;
					IL_00c0:
					val.GetResult();
					val2 = wheelTowerResultView.ScoreList.CreateByResourceIdAsync("UiItem_WheelTowerScoreList", wheelTowerResultView.Content);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateResultContent_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_012f;
				}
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerResultView wheelTowerResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerResultView.Data = wheelTowerResultView.OpenParam as IWheelTowerResultViewData;
					wheelTowerResultView.BtnLeft = new ButtonItem();
					wheelTowerResultView.BtnCenter = new ButtonItem();
					wheelTowerResultView.BtnRight = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						wheelTowerResultView.CreateResultContent(),
						wheelTowerResultView.BtnLeft.CreateThenShowByActorAsync(((UActorComponent)wheelTowerResultView.GetItem(4)).GetOwner()),
						wheelTowerResultView.BtnCenter.CreateThenShowByActorAsync(((UActorComponent)wheelTowerResultView.GetItem(5)).GetOwner()),
						wheelTowerResultView.BtnRight.CreateThenShowByActorAsync(((UActorComponent)wheelTowerResultView.GetItem(6)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private UUIItem? Content;

	private WheelTowerResultRoundItem? RoundItem;

	private WheelTowerResultScoreList? ScoreList;

	private WheelTowerResultBossList? BossList;

	private IWheelTowerResultViewData? Data;

	private LevelSequencePlayer? SeqPlayer;

	private ButtonItem? BtnLeft;

	private ButtonItem? BtnCenter;

	private ButtonItem? BtnRight;

	public WheelTowerResultView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUINiagara));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
		SeqPlayer.PlaySequencePurely("Success");
		RefreshButton();
		RefreshEndlessUnlockTipsVisibility();
	}

	protected override void OnBeforeDestroy()
	{
		SeqPlayer?.Clear();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, Refresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<string>(EEventName.OnActivitySequenceEmitEvent, Refresh);
	}

	private void RefreshEndlessUnlockTipsVisibility()
	{
		bool valueOrDefault = Data?.ShowEndlessUnlockTips == true;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(valueOrDefault);
		}
	}

	private void RefreshButton()
	{
		if (Data?.LeftButtonData != null)
		{
			BtnLeft?.SetShowText(Data.LeftButtonData.Name);
		}
		if (Data?.CenterButtonData != null)
		{
			BtnCenter?.SetShowText(Data.CenterButtonData.Name);
		}
		if (Data?.RightButtonData != null)
		{
			BtnRight?.SetShowText(Data.RightButtonData.Name);
		}
		BtnLeft?.SetUiActive(Data?.LeftButtonData != null);
		BtnCenter?.SetUiActive(Data?.CenterButtonData != null);
		BtnRight?.SetUiActive(Data?.RightButtonData != null);
		BtnLeft?.SetFunction(ClickBackCallback);
		BtnCenter?.SetFunction(ClickRetryCallback);
		BtnRight?.SetFunction(ClickContinueCallback);
	}

	private void Refresh(string eventName)
	{
		if (!(eventName != "EnterS") && Data != null)
		{
			RoundItem?.Refresh(Data.EndlessMode, Data.CurrentRound, Data.TotalRound);
			ScoreList?.Refresh(Data.TotalScore, Data.CurrentScore);
			BossList?.Refresh(Data.BossInfoList);
		}
	}

	private void ClickBackCallback(int _)
	{
		HandleButtonClick(Data?.LeftButtonData);
	}

	private void ClickRetryCallback(int _)
	{
		HandleButtonClick(Data?.CenterButtonData);
	}

	private void ClickContinueCallback(int _)
	{
		HandleButtonClick(Data?.RightButtonData);
	}

	private void HandleButtonClick(IWheelTowerResultViewButtonData? buttonData)
	{
		IWheelTowerResultViewButtonData? wheelTowerResultViewButtonData = buttonData;
		if (wheelTowerResultViewButtonData != null && wheelTowerResultViewButtonData.ConfirmBoxId.HasValue)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(buttonData.ConfirmBoxId.Value);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				buttonData.OnClick();
				CloseMe();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			buttonData?.OnClick();
			CloseMe();
		}
	}

	[AsyncStateMachine(typeof(_003CCreateResultContent_003Ed__23))]
	private UniTask CreateResultContent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateResultContent_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateResultContent_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
