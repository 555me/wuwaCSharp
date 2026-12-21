using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchCardGroupSelectView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int LayoutCard = 0;

		public const int ItemCard = 1;

		public const int ButtonRefresh = 2;

		public const int ButtonConfirm = 3;

		public const int ButtonSkip = 4;

		public const int HideButton = 5;

		public const int ItemCost = 6;

		public const int ItemHidePanel = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchCardGroupSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchCardGroupSelectView floroRanchCardGroupSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					floroRanchCardGroupSelectView.ItemCost = new FloroRanchCurrencyItem();
					UUIItem item = floroRanchCardGroupSelectView.GetItem(6);
					UniTask val = floroRanchCardGroupSelectView.ItemCost.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				FloroRanchCurrencyData diamondData = FloroRanchGamePlayModel.Instance.DiamondData;
				floroRanchCardGroupSelectView.ItemCost.SetCurrencyData(diamondData);
				floroRanchCardGroupSelectView.CardIdList = (floroRanchCardGroupSelectView.OpenParam as List<int>) ?? new List<int>();
				floroRanchCardGroupSelectView.CardLayout = new GenericLayout<FloroRanchCardItem, int>((UUILayoutBase)(object)floroRanchCardGroupSelectView.GetHorizontalLayout(0), floroRanchCardGroupSelectView.CreateCardItem);
				floroRanchCardGroupSelectView.InitUiBlur();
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

	private GenericLayout<FloroRanchCardItem, int> CardLayout;

	private List<int> CardIdList = new List<int>();

	private readonly HashSet<int> SelectedGridIndexSet = new HashSet<int>();

	private FloroRanchCurrencyItem ItemCost;

	private TimerHandle? TimerId;

	private TsUiBlur? UiBlur;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickConfirmBtn));
		num++;
		span2[num] = (4, new Action(OnCloseView));
		num++;
		span2[num] = (5, new Action(OnClickHideButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SetUiBlurEnabled(enabled: true);
	}

	protected override void OnBeforeHide()
	{
		SetUiBlurEnabled(enabled: false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnAnimEvent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnAnimEvent));
	}

	private void RefreshCardList()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(CardLayout.RefreshByDataAsync(CardIdList), (Action)(() =>
		{
			PlayCardAppearAnim();
			SelectedGridIndexSet.Clear();
			for (int i = 0; i < CardIdList.Count; i++)
			{
				SelectedGridIndexSet.Add(i);
			}
			((UUISelectableComponent)GetButton(3)).SetSelfInteractive(SelectedGridIndexSet.Count > 0);
			foreach (FloroRanchCardItem layoutItem in CardLayout.GetLayoutItemList())
			{
				layoutItem.SetToggleState(isSelect: true);
			}
		}));
	}

	private void PlayCardAppearAnim()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		if (TimerId != null)
		{
			ClearTimerId();
		}
		List<FloroRanchCardItem> itemList = CardLayout.GetLayoutItemList();
		int totalCount = itemList.Count;
		if (totalCount == 0)
		{
			return;
		}
		int curIndex = 0;
		TimerId = TimerSystem.GameplayTimeInstance.Loop((TTimerAction)((float _) =>
		{
			if (curIndex < totalCount)
			{
				itemList[curIndex].PlayAppearAnim();
				curIndex++;
			}
		}), 50f, totalCount, 1f, (Stat)null, (string)null, true);
	}

	private void ClearTimerId()
	{
		if (TimerSystem.GameplayTimeInstance.Has(TimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
		}
		TimerId = null;
	}

	protected override void OnBeforeDestroy()
	{
		ClearTimerId();
	}

	private void InitUiBlur()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor? rootActor = RootActor;
		UiBlur = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur;
	}

	private void SetUiBlurEnabled(bool enabled)
	{
		if (UiBlur != null)
		{
			UiBlur.EnableUiBlur = enabled;
			RefreshUiBlurBehaviour();
		}
	}

	private FloroRanchCardItem CreateCardItem()
	{
		FloroRanchCardItem floroRanchCardItem = new FloroRanchCardItem();
		floroRanchCardItem.SetActivityDataType(FloroRanchGamePlayModel.Instance.GetCurrentActivityData()?.ActivityDataType ?? EFloroRanchActivityDataType.Normal);
		floroRanchCardItem.SetToggleCallBack(CardToggleClick);
		return floroRanchCardItem;
	}

	public void CardToggleClick(int gridIndex, int cardId)
	{
		if (SelectedGridIndexSet.Contains(gridIndex))
		{
			SelectedGridIndexSet.Remove(gridIndex);
		}
		else
		{
			SelectedGridIndexSet.Add(gridIndex);
		}
		((UUISelectableComponent)GetButton(3)).SetSelfInteractive(SelectedGridIndexSet.Count > 0);
	}

	private void OnClickConfirmBtn()
	{
		FloroRanchActivityData activityData = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
		if (activityData == null)
		{
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FloroRanchCardGroupSelect);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			List<int> list = new List<int>();
			foreach (int item in SelectedGridIndexSet)
			{
				list.Add(CardIdList[item]);
			}
			HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.FloroRanchCardInGameRedDot) ?? new HashSet<int>();
			foreach (int item2 in list)
			{
				if (!hashSet.Contains(item2))
				{
					hashSet.Add(item2);
				}
			}
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.FloroRanchCardInGameRedDot, hashSet);
			int id = activityData.Id;
			int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
			FloroRanchController.Instance.SendFloroRanchPlaySelectCardGroupRequest(id, subInstanceId, list.ToArray(), (FloroRanchPlaySelectCardGroupResponse? response) =>
			{
				OnCloseView();
			});
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnAnimEvent(string param)
	{
		if (param == EFloroRanchAnimEvent.ListShow.ToString())
		{
			RefreshCardList();
		}
	}

	private void OnCloseView()
	{
		CloseMe();
	}

	private void OnClickHideButton()
	{
		FloroRanchGamePlayModel.Instance.HideRecordView();
	}
}
