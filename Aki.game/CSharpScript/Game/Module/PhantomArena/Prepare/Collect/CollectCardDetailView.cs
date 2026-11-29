using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Collect;

public class CollectCardDetailView(UiViewInfo info) : UiViewBase(info)
{
	private static class EComponents
	{
		public const int TabLayout = 0;

		public const int CaptionItem = 1;

		public const int LeftArrowButton = 2;

		public const int RightArrowButton = 3;

		public const int ContentItem = 4;

		public const int ItemTabPanel = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CollectCardDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CollectCardDetailView CS_0024_003C_003E8__locals29 = _003C_003E4__this;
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
						goto IL_028d;
					}
					ICollectCardDetailViewOpenParam collectCardDetailViewOpenParam = CS_0024_003C_003E8__locals29.OpenParam as ICollectCardDetailViewOpenParam;
					CS_0024_003C_003E8__locals29.CardId = collectCardDetailViewOpenParam?.CardId ?? (-1);
					CS_0024_003C_003E8__locals29.ActivityId = collectCardDetailViewOpenParam.ActivityId;
					CS_0024_003C_003E8__locals29.CallbackOnClose = collectCardDetailViewOpenParam.CallbackOnClose;
					CS_0024_003C_003E8__locals29.DataList = PhantomArenaModel.Instance.GetCollectCardDataList(CS_0024_003C_003E8__locals29.ActivityId);
					CS_0024_003C_003E8__locals29.CardIndex = CS_0024_003C_003E8__locals29.DataList.FindIndex((CollectGridCardData data) => data.CardId == CS_0024_003C_003E8__locals29.CardId);
					CS_0024_003C_003E8__locals29.TabLayout = new GenericLayout<CollectCardDetailTabItem, CollectCardDetailViewTabData>(CS_0024_003C_003E8__locals29.GetLayoutBase(0), CS_0024_003C_003E8__locals29.CreateTabItem);
					List<CollectCardDetailViewTabData> detailViewTabDataList = PhantomArenaModel.Instance.GetDetailViewTabDataList();
					CS_0024_003C_003E8__locals29.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals29.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals29.OnClickClose);
					CS_0024_003C_003E8__locals29.DetailPanel = new CollectCardDetailPanel();
					bool flag = PhantomArenaModel.Instance.IsNewPhantomArenaActivity(CS_0024_003C_003E8__locals29.ActivityId);
					CS_0024_003C_003E8__locals29.DetailPanel.IsNewPhantomArenaActivity = flag;
					string resourceId = (flag ? "UiItem_CardDetailNew" : "UiItem_CardDetail");
					CS_0024_003C_003E8__locals29.OutlookPanel = new DeckBuilderCardOutlookUnlockPanel();
					UUIItem? item = CS_0024_003C_003E8__locals29.GetItem(5);
					if (item != null)
					{
						item.SetUIActive(!flag);
					}
					val2 = UniTask.WhenAll(new UniTask[4]
					{
						CS_0024_003C_003E8__locals29.TabLayout.RefreshByDataAsync(detailViewTabDataList),
						CS_0024_003C_003E8__locals29.DetailPanel.CreateByResourceIdAsync(resourceId, CS_0024_003C_003E8__locals29.GetItem(4)),
						CS_0024_003C_003E8__locals29.OutlookPanel.CreateByResourceIdAsync("UiItem_CardLevelUp", CS_0024_003C_003E8__locals29.GetItem(4)),
						CS_0024_003C_003E8__locals29.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(1)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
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
				int dustItemId = PhantomArenaModel.Instance.GetDustItemId(CS_0024_003C_003E8__locals29.ActivityId);
				val2 = CS_0024_003C_003E8__locals29.CaptionItem.SetCurrencyItemList(new int[1] { dustItemId });
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_028d;
				IL_028d:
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

	private int CardId = -1;

	private int ActivityId;

	private int CardIndex = -1;

	private int TabIndex = -1;

	private List<CollectGridCardData> DataList = new List<CollectGridCardData>();

	private CollectCardDetailPanel DetailPanel;

	private DeckBuilderCardOutlookUnlockPanel OutlookPanel;

	private PopupCaptionItem CaptionItem;

	private GenericLayout<CollectCardDetailTabItem, CollectCardDetailViewTabData> TabLayout;

	private Action<int> CallbackOnClose;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILayoutBase)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickLeft)),
			(3, new Action(OnClickRight))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CollectCardDetailTabItem CreateTabItem()
	{
		return new CollectCardDetailTabItem
		{
			CallbackOnClick = OnClickTab
		};
	}

	protected override void OnStart()
	{
		if (DataList.Count <= 0)
		{
			Log.Instance.Error((ELogModule)272, (ELogAuthor)76, "获取卡牌图鉴数据错误", default(ReadOnlySpan<(string, object)>));
		}
		if (CardId < 0 || CardIndex < 0)
		{
			CardIndex = 0;
			CardId = DataList[0].CardId;
		}
		RefreshTabView();
		TabIndex = 0;
		TabLayout.SelectGridProxyByKey((ECollectCardDetailViewTab)TabIndex, fireEvent: true);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPhantomArenaCardUnlock, (Delegate)new Action<int>(OnUnlockCard));
		EventSystem.Instance.Add(EEventName.OnPhantomArenaCardOutlookUnlock, (Delegate)new Action<int>(OnUnlockOutlook));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaCardUnlock, (Delegate)new Action<int>(OnUnlockCard));
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaCardOutlookUnlock, (Delegate)new Action<int>(OnUnlockOutlook));
	}

	private void RefreshTabView()
	{
		DetailPanel?.Refresh(CardId);
		DeckBuilderCardOutlookUnlockPanelData data = new DeckBuilderCardOutlookUnlockPanelData
		{
			CardId = CardId
		};
		OutlookPanel?.Refresh(data);
	}

	private void RefreshSwitchSequence()
	{
		if (TabIndex == 0)
		{
			DetailPanel?.PlaySwitchSequence();
		}
		else
		{
			OutlookPanel?.PlaySwitchSequence();
		}
	}

	private void SetTabViewState(ECollectCardDetailViewTab index, bool activeState)
	{
		if (index == ECollectCardDetailViewTab.Detail)
		{
			DetailPanel?.SetActive(activeState);
			if (activeState)
			{
				DetailPanel?.PlayShowSequence();
			}
		}
		else
		{
			OutlookPanel?.SetActive(activeState);
			if (activeState)
			{
				OutlookPanel?.PlayShowSequence();
			}
		}
	}

	private void OnClickTab(ECollectCardDetailViewTab index)
	{
		if (TabIndex >= 0)
		{
			SetTabViewState((ECollectCardDetailViewTab)TabIndex, activeState: false);
		}
		TabIndex = (int)index;
		TabLayout.SelectGridProxy(TabIndex);
		SetTabViewState((ECollectCardDetailViewTab)TabIndex, activeState: true);
	}

	private void OnClickLeft()
	{
		int cardIndex = (CardIndex - 1 + DataList.Count) % DataList.Count;
		CardIndex = cardIndex;
		CardId = DataList[CardIndex].CardId;
		RefreshTabView();
		RefreshSwitchSequence();
	}

	private void OnClickRight()
	{
		int cardIndex = (CardIndex + 1) % DataList.Count;
		CardIndex = cardIndex;
		CardId = DataList[CardIndex].CardId;
		RefreshTabView();
		RefreshSwitchSequence();
	}

	private void OnClickClose()
	{
		CloseMe(OnCloseSuccess);
	}

	private void OnCloseSuccess(bool result)
	{
		if (CallbackOnClose != null)
		{
			CallbackOnClose(CardId);
		}
	}

	private void OnUnlockCard(int cardId)
	{
		if (cardId == CardId)
		{
			RefreshTabView();
			RefreshSwitchSequence();
		}
	}

	private void OnUnlockOutlook(int cardId)
	{
		if (cardId == CardId)
		{
			RefreshTabView();
			RefreshSwitchSequence();
		}
	}
}
