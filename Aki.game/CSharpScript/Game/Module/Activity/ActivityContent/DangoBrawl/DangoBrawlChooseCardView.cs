using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlChooseCardView : UiViewBase
{
	private enum EComponent
	{
		PnlSelf,
		PnlHLayout,
		CardItem1,
		BtnConfirmB,
		BtnHide,
		ItemTips,
		BtnMask,
		CardItem2,
		CardItem3
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlChooseCardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlChooseCardView dangoBrawlChooseCardView = _003C_003E4__this;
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
						goto IL_0158;
					}
					dangoBrawlChooseCardView.DataController?.SetViewIsInThreeChoose(value: true);
					val2 = UniTask.WhenAll(dangoBrawlChooseCardView.CreateCardItems());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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
				dangoBrawlChooseCardView.ItemTips = new DangoBrawlItemTipsBase();
				dangoBrawlChooseCardView.ItemTips.SetMaskAttach(dangoBrawlChooseCardView.GetButton(6));
				dangoBrawlChooseCardView.ItemTips.OnCombineInfoClick = dangoBrawlChooseCardView.OnItemTipsCombineInfoClick;
				UUIButtonComponent? button = dangoBrawlChooseCardView.GetButton(6);
				if (button != null)
				{
					UUIItem val3 = ((ULGUIBehaviour)button).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(false);
					}
				}
				dangoBrawlChooseCardView.InitUiBlur();
				val2 = dangoBrawlChooseCardView.ItemTips.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlChooseCardView.GetItem(5)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_0158;
				IL_0158:
				val.GetResult();
				dangoBrawlChooseCardView.ItemTips.SetTipsVisible(isVisible: false);
				EventSystem.Instance.Add(EEventName.OnDangoBrawlThreeChooseRecover, (Action)dangoBrawlChooseCardView.OnDangoBrawlChooseUiRecover);
				EventSystem.Instance.Add(EEventName.OnDangoBrawlChooseCardRefresh, (Delegate)new Action<int>(dangoBrawlChooseCardView.RefreshSingleCard));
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
	private struct _003CShowItemTipsAdaptive_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlChooseCardView _003C_003E4__this;

		public int itemId;

		public UUIItem anchor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlChooseCardView dangoBrawlChooseCardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
				}
				if (dangoBrawlChooseCardView.ItemTips != null)
				{
					UniTask val2 = dangoBrawlChooseCardView.ItemTips.Refresh(new DangoBrawlItemTipsData
					{
						ItemId = itemId,
						From = EDangoBrawlItemTipsFrom.Fixed,
						ShowCombine = true,
						ShowSell = false,
						OperationMode = EDangoBrawlTipsOperationMode.Selected
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowItemTipsAdaptive_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_00b8;
				}
				goto end_IL_000e;
				IL_00b8:
				val.GetResult();
				UUIItem rootItem = dangoBrawlChooseCardView.ItemTips.GetRootItem();
				if (rootItem != null)
				{
					Vector adaptiveTipsPosition = LguiUtil.Instance.GetAdaptiveTipsPosition(anchor, rootItem);
					FVector val3 = adaptiveTipsPosition.ToUeVectorOld();
					rootItem.SetUIWorldLocation(ref val3);
					dangoBrawlChooseCardView.ItemTips.SetTipsVisible(isVisible: true);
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

	private int SelectedCardIndex = -1;

	private readonly DangoBrawlCardItem?[] CardItems = new DangoBrawlCardItem[3];

	private List<DangoBrawlCardItemData> CardDataList = new List<DangoBrawlCardItemData>();

	private readonly EComponent[] CardItemComponents = new EComponent[3]
	{
		EComponent.CardItem1,
		EComponent.CardItem2,
		EComponent.CardItem3
	};

	private TsUiBlur? UiBlur;

	private DangoBrawlItemTipsBase? ItemTips;

	private DangoBrawlDataController? DataController => DangoBrawlModel.Instance.GetDataController();

	public DangoBrawlChooseCardView(UiViewInfo viewInfo)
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
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickConfirm));
		num++;
		span2[num] = (4, new Action(OnClickHide));
		num++;
		span2[num] = (6, new Action(OnClickMask));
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
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlThreeChooseStateChanged, p1: true);
		SetUiBlurEnabled(enabled: true);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlThreeChooseStateChanged, p1: false);
		SetUiBlurEnabled(enabled: false);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlThreeChooseRecover, (Action)OnDangoBrawlChooseUiRecover);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlChooseCardRefresh, (Delegate)new Action<int>(RefreshSingleCard));
		ItemTips?.SetTipsVisible(isVisible: false);
		DataController?.SetViewIsInThreeChoose(value: false);
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlThreeChooseClosed);
	}

	private UniTask[] CreateCardItems()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		UniTask[] array = new UniTask[CardItems.Length];
		for (int i = 0; i < CardItems.Length; i++)
		{
			DangoBrawlCardItem dangoBrawlCardItem = CreateCardItem();
			CardItems[i] = dangoBrawlCardItem;
			array[i] = dangoBrawlCardItem.CreateThenShowByActorAsync(((UActorComponent)GetItem((int)CardItemComponents[i])).GetOwner());
		}
		return array;
	}

	private DangoBrawlCardItem CreateCardItem()
	{
		DangoBrawlCardItem dangoBrawlCardItem = new DangoBrawlCardItem();
		dangoBrawlCardItem.ClickCardCallBack = OnClickCard;
		dangoBrawlCardItem.ClickCardHyperlinkCallBack = OnClickCardHyperlink;
		dangoBrawlCardItem.BindCanToggleExecuteChange(CanToggleExecuteChange);
		return dangoBrawlCardItem;
	}

	protected override void OnAddEventListener()
	{
	}

	protected override void OnRemoveEventListener()
	{
	}

	protected override void OnStart()
	{
		RefreshCardList();
	}

	private void InitUiBlur()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor? rootActor = RootActor;
		UiBlur = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur;
	}

	private void RefreshCardList()
	{
		BuildCardItemDataList();
		for (int i = 0; i < CardItems.Length; i++)
		{
			RefreshCardAt(i);
		}
	}

	private void RefreshSingleCard(int index)
	{
		if (index >= 0 && index < CardItems.Length)
		{
			BuildCardItemDataList();
			RefreshCardAt(index);
		}
	}

	private void RefreshCardAt(int index)
	{
		DangoBrawlCardItem dangoBrawlCardItem = CardItems[index];
		if (dangoBrawlCardItem == null)
		{
			return;
		}
		if (index < CardDataList.Count)
		{
			UUIItem? rootItem = dangoBrawlCardItem.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(true);
			}
			dangoBrawlCardItem.Refresh(CardDataList[index], SelectedCardIndex == index, index);
		}
		else
		{
			UUIItem? rootItem2 = dangoBrawlCardItem.GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(false);
			}
		}
	}

	private void BuildCardItemDataList()
	{
		CardDataList.Clear();
		List<CardInfo> list = ActivityDangoBrawlController.Instance.MyActivityData?.EventSelectServerData.CardInfos;
		if (list == null)
		{
			return;
		}
		foreach (CardInfo item in list)
		{
			CardDataList.Add(new DangoBrawlCardItemData(item.CardId, item.RemainRefreshCount));
		}
	}

	private void SetUiBlurEnabled(bool enabled)
	{
		if (UiBlur != null)
		{
			UiBlur.EnableUiBlur = enabled;
			RefreshUiBlurBehaviour();
		}
	}

	private void OnClickCard(int index)
	{
		if (SelectedCardIndex != index)
		{
			DangoBrawlCardItem? obj = ((SelectedCardIndex >= 0 && SelectedCardIndex < CardItems.Length) ? CardItems[SelectedCardIndex] : null);
			SelectedCardIndex = index;
			obj?.SetToggleState(bSelectOn: false, bFireEvent: false);
		}
	}

	private void OnClickCardHyperlink(int itemId, UUIItem anchor)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(ShowItemTipsAdaptive(itemId, anchor));
	}

	[AsyncStateMachine(typeof(_003CShowItemTipsAdaptive_003Ed__28))]
	private UniTask ShowItemTipsAdaptive(int itemId, UUIItem anchor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CShowItemTipsAdaptive_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemId = itemId;
		obj.anchor = anchor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowItemTipsAdaptive_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnItemTipsCombineInfoClick(DangoBrawlItemTipsData data)
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlCombineView, new DangoBrawlCombineViewOpenData
		{
			FocusConfigId = data.ItemId,
			AllowCombine = false,
			UseActData = false,
			ShowIntoSelf = true,
			ShowSelfIntoOther = true
		});
	}

	private bool CanToggleExecuteChange(int cardIndex)
	{
		return cardIndex != SelectedCardIndex;
	}

	private void OnClickConfirm()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedCardIndex < 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlTips001");
			return;
		}
		ItemTips?.SetTipsVisible(isVisible: false);
		UniTaskExtensions.Forget<bool>(ActivityDangoBrawlController.Instance.RequestEventSelect(SelectedCardIndex));
		((SelectedCardIndex >= 0 && SelectedCardIndex < CardItems.Length) ? CardItems[SelectedCardIndex] : null)?.PlayChooseSeq();
		CloseMe();
	}

	private void OnClickHide()
	{
		Hide();
	}

	private void OnClickMask()
	{
		ItemTips?.SetTipsVisible(isVisible: false);
	}

	private void OnDangoBrawlChooseUiRecover()
	{
		Show();
	}
}
