using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchCardSelectView(UiViewInfo info) : UiViewBase(info)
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

		public const int RefreshTexture = 8;

		public const int RefreshPrice = 9;

		public const int RefreshButtonText = 10;

		public const int RefreshTimePanel = 11;

		public const int RefreshTimeText = 12;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public int curIndex;

		public int totalCount;

		public List<FloroRanchCardItem> itemList;

		internal void _003CRefreshCardLayout_003Eb__0(float _)
		{
			if (curIndex < totalCount)
			{
				itemList[curIndex].PlayAppearAnim();
				curIndex++;
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchCardSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchCardSelectView floroRanchCardSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					FloroRanchCardSelectViewParam floroRanchCardSelectViewParam = (FloroRanchCardSelectViewParam)floroRanchCardSelectView.OpenParam;
					floroRanchCardSelectView.GachaData = floroRanchCardSelectViewParam.GachaData;
					floroRanchCardSelectView.CloseCallback = floroRanchCardSelectViewParam.CloseCallback;
					floroRanchCardSelectView.CardLayout = new GenericLayout<FloroRanchCardItem, int>((UUILayoutBase)(object)floroRanchCardSelectView.GetHorizontalLayout(0), floroRanchCardSelectView.CreateCardItem);
					floroRanchCardSelectView.CurrencyItem = new FloroRanchCurrencyItem();
					UniTask val = floroRanchCardSelectView.CurrencyItem.CreateThenShowByActorAsync(((UActorComponent)floroRanchCardSelectView.GetItem(6)).GetOwner());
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
				floroRanchCardSelectView.InitUiBlur();
				floroRanchCardSelectView.RefreshView();
				UUIButtonComponent? button = floroRanchCardSelectView.GetButton(3);
				if (button != null)
				{
					((UUISelectableComponent)button).SetSelfInteractive(floroRanchCardSelectView.SelectedCardId != 0);
				}
				UniTaskExtensions.Forget(floroRanchCardSelectView.RefreshCardLayout());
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
	private struct _003CRefreshCardLayout_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchCardSelectView _003C_003E4__this;

		private _003C_003Ec__DisplayClass15_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Expected Obj, but got Unknown
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchCardSelectView floroRanchCardSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass15_0();
					if (floroRanchCardSelectView.TimerId != null)
					{
						floroRanchCardSelectView.ClearTimerId();
					}
					_003C_003E8__1.itemList = floroRanchCardSelectView.CardLayout.GetLayoutItemList();
					List<FloroRanchCardItem>.Enumerator enumerator = _003C_003E8__1.itemList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current.StopAppearAnim();
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = floroRanchCardSelectView.CardLayout.RefreshByDataAsync((IReadOnlyList<int>)floroRanchCardSelectView.GachaData.CardIds);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCardLayout_003Ed__15>(ref val2, ref this);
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
				_003C_003E8__1.itemList = floroRanchCardSelectView.CardLayout.GetLayoutItemList();
				_003C_003E8__1.totalCount = _003C_003E8__1.itemList.Count;
				if (_003C_003E8__1.totalCount == 0)
				{
					Log.Instance.Error((ELogModule)249, (ELogAuthor)79, "刷新卡牌布局，卡牌列表为空，不播放动画", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					_003C_003E8__1.curIndex = 0;
					floroRanchCardSelectView.TimerId = TimerSystem.GameplayTimeInstance.Loop((TTimerAction)((float _) =>
					{
						if (_003C_003E8__1.curIndex < _003C_003E8__1.totalCount)
						{
							_003C_003E8__1.itemList[_003C_003E8__1.curIndex].PlayAppearAnim();
							_003C_003E8__1.curIndex++;
						}
					}), 50f, _003C_003E8__1.totalCount, 1f, (Stat)null, (string)null, true);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private FloroRanchGacha? GachaData;

	private Action? CloseCallback;

	private GenericLayout<FloroRanchCardItem, int>? CardLayout;

	private FloroRanchCurrencyItem? CurrencyItem;

	private int SelectedCardId;

	private TimerHandle? TimerId;

	private TsUiBlur? UiBlur;

	private bool IsFreeClick = true;

	protected override void OnRegisterComponent()
	{
		int num = 13;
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
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickRefreshBtn));
		num++;
		span2[num] = (3, new Action(OnClickConfirmBtn));
		num++;
		span2[num] = (4, new Action(OnClickSkipBtn));
		num++;
		span2[num] = (5, new Action(OnClickHideButton));
		BtnBindInfo = list2;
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

	protected override void OnBeforeShow()
	{
		RefreshView();
		SetUiBlurEnabled(enabled: true);
	}

	protected override void OnBeforeHide()
	{
		SetUiBlurEnabled(enabled: false);
	}

	private void RefreshView()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchGacha? gachaData = GachaData;
		bool flag = gachaData != null && gachaData.AllowedRefresh;
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
		}
		if (flag)
		{
			FloroRanchCurrencyData diamondData = FloroRanchGamePlayModel.Instance.DiamondData;
			SetTextureByPath(diamondData.ConfigData.GetSmallIcon(), GetTexture(8));
			int freeTimes = GachaData.FreeTimes;
			UUIText? text = GetText(10);
			if (text != null)
			{
				text.ShowTextNew((freeTimes > 0) ? "Farm_Edit5" : "Farm_Edit4");
			}
			UUIText text2 = GetText(9);
			if (freeTimes > 0)
			{
				text2.SetText("-0", true);
				((UUIItem)text2).useChangeColor = false;
				UUIItem? item = GetItem(11);
				if (item != null)
				{
					item.SetUIActive(true);
				}
				UUIText? text3 = GetText(12);
				if (text3 != null)
				{
					text3.SetText($"{freeTimes}", true);
				}
			}
			else
			{
				long amount = diamondData.GetAmount();
				int count = GachaData.Cost[0].Count;
				bool flag2 = amount >= count;
				text2.SetText($"-{count}", true);
				((UUIItem)text2).useChangeColor = !flag2;
				UUIItem? item2 = GetItem(11);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
			}
		}
		CurrencyItem.SetCurrencyData(FloroRanchGamePlayModel.Instance.DiamondData);
	}

	[AsyncStateMachine(typeof(_003CRefreshCardLayout_003Ed__15))]
	private UniTask RefreshCardLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCardLayout_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCardLayout_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	private void OnRefreshCacheResponse(FloroRanchPlayGachaRefreshResponse response)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (response == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)72, "刷新抽卡请求，返回数据为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GachaData = response.Task;
		DeselectCard();
		RefreshView();
		UniTaskExtensions.Forget(RefreshCardLayout());
		UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
	}

	private FloroRanchCardItem CreateCardItem()
	{
		FloroRanchCardItem floroRanchCardItem = new FloroRanchCardItem();
		floroRanchCardItem.SetActivityDataType(FloroRanchGamePlayModel.Instance.GetCurrentActivityData()?.ActivityDataType ?? EFloroRanchActivityDataType.Normal);
		floroRanchCardItem.SetToggleCallBack(CardToggleClick);
		floroRanchCardItem.SetCanToggleExecuteFunction(CanCardToggleExecuteChange);
		return floroRanchCardItem;
	}

	public void CardToggleClick(int gridIndex, int cardId)
	{
		if (CardLayout.GetSelectedGridIndex() != gridIndex)
		{
			SelectedCardId = cardId;
			CardLayout.SelectGridProxy(gridIndex);
			UUIButtonComponent? button = GetButton(3);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(true);
			}
		}
	}

	private void DeselectCard()
	{
		CardLayout.DeselectCurrentGridProxy();
		SelectedCardId = 0;
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(false);
		}
	}

	private bool CanCardToggleExecuteChange(int gridIndex)
	{
		return CardLayout.GetSelectedGridIndex() != gridIndex;
	}

	private void OnClickRefreshBtn()
	{
		if (!IsFreeClick)
		{
			return;
		}
		if (!GachaData.AllowedRefresh)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)79, "抽卡刷新 allowedRefresh 为 false", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (FloroRanchGamePlayModel.Instance.DiamondData.GetAmount() < GachaData.Cost[0].Count)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_MoneyNotEnough");
			return;
		}
		int id = FloroRanchGamePlayModel.Instance.GetCurrentActivityData().Id;
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		IsFreeClick = false;
		FloroRanchController.Instance.FloroRanchPlayRefreshGachaRequest(id, subInstanceId, GachaData.IncId, (FloroRanchPlayGachaRefreshResponse? response) =>
		{
			OnRefreshCacheResponse(response);
			IsFreeClick = true;
		});
	}

	private void OnClickConfirmBtn()
	{
		if (!IsFreeClick)
		{
			return;
		}
		FloroRanchActivityData currentActivityData = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
		int id = currentActivityData.Id;
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		if (SelectedCardId == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ChooseCard");
			return;
		}
		if (FloroRanchGamePlayModel.Instance.OwnCardEntityCount >= currentActivityData.CardLimitCount)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhrolovaFarm_AnimalMax");
			return;
		}
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.FloroRanchCardInGameRedDot) ?? new HashSet<int>();
		if (!hashSet.Contains(SelectedCardId))
		{
			hashSet.Add(SelectedCardId);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.FloroRanchCardInGameRedDot, hashSet);
		}
		IsFreeClick = false;
		FloroRanchController.Instance.FloroRanchPlayGachaRequest(id, subInstanceId, SelectedCardId, GachaData.IncId, (FloroRanchPlayGachaResponse? _) =>
		{
			CloseMe();
			CloseCallback?.Invoke();
			IsFreeClick = true;
		});
	}

	private void OnClickSkipBtn()
	{
		if (!IsFreeClick)
		{
			return;
		}
		CloseMe();
		CloseCallback?.Invoke();
		if (GachaData != null)
		{
			int activityId = FloroRanchGamePlayModel.Instance.ActivityId;
			int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
			IsFreeClick = false;
			FloroRanchController.Instance.SendFloroRanchCloseTaskRequest(activityId, subInstanceId, GachaData.IncId, (FloroRanchCloseTaskResponse? response) =>
			{
				IsFreeClick = true;
			});
		}
	}

	private void OnClickHideButton()
	{
		if (IsFreeClick)
		{
			FloroRanchGamePlayModel.Instance.HideRecordView();
		}
	}
}
