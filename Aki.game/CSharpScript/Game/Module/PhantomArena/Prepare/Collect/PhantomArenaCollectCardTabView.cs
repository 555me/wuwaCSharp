using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Collect;

public class PhantomArenaCollectCardTabView : UiTabViewBase
{
	private static class EComponents
	{
		public const int TextArtNum = 0;

		public const int SpriteBar = 1;

		public const int LayoutReward = 2;

		public const int PanelReward = 3;

		public const int LoopCard = 4;

		public const int ItemCard = 5;

		public const int LayoutElement = 6;

		public const int TextPhysical = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCollectCardTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCollectCardTabView phantomArenaCollectCardTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaCollectCardTabView.ActivityId = (int)phantomArenaCollectCardTabView.ExtraParams;
					phantomArenaCollectCardTabView.RewardPopup = new CollectRewardPopup();
					UniTask val = phantomArenaCollectCardTabView.RewardPopup.CreateByResourceIdAsync("UiItem_SoundRemnantArenaRewardPopup", phantomArenaCollectCardTabView.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	protected int ActivityId;

	protected LoopScrollView<CollectGridCardItem, CollectGridCardData> CardScrollView;

	private GenericLayout<CollectRewardItem, int> RewardLayout;

	private GenericLayout<CardElementCountItem, CardElementCount> ElementLayout;

	private CollectRewardPopup RewardPopup;

	private UUIInturnAnimController InturnAniComponent;

	private int SelectedElementId = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUILoopScrollViewComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIHorizontalLayout)),
			(7, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(4);
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		CardScrollView = new LoopScrollView<CollectGridCardItem, CollectGridCardData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateCardItem);
		RewardLayout = new GenericLayout<CollectRewardItem, int>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateRewardItem);
		ElementLayout = new GenericLayout<CardElementCountItem, CardElementCount>((UUILayoutBase)(object)GetHorizontalLayout(6), CreateElementItem);
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)GetLoopScrollViewComponent(4)).GetContent()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		InturnAniComponent = (UUIInturnAnimController)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
	}

	protected override void OnBeforeShow()
	{
		RefreshCard(keepContentPosition: true);
		RefreshElement();
		RefreshReward();
	}

	protected override void OnAfterShow()
	{
		UiViewSequence.PlaySequence("Start");
		UUIInturnAnimController inturnAniComponent = InturnAniComponent;
		if (inturnAniComponent != null)
		{
			inturnAniComponent.Play("", -1, false);
		}
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnPhantomArenaCardRewardUpdate, OnCardRewardUpdate);
		EventSystem.Instance.Add(EEventName.OnPhantomArenaCardUnlock, (Delegate)new Action<int>(OnCardInfoUpdate));
		EventSystem.Instance.Add(EEventName.OnPhantomArenaCardOutlookUnlock, (Delegate)new Action<int>(OnCardInfoUpdate));
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaCardRewardUpdate, (Delegate)new Action<int>(OnCardRewardUpdate));
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaCardUnlock, (Delegate)new Action<int>(OnCardInfoUpdate));
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaCardOutlookUnlock, (Delegate)new Action<int>(OnCardInfoUpdate));
	}

	private void RefreshCard(bool keepContentPosition)
	{
		List<CollectGridCardData> collectCardDataList = PhantomArenaModel.Instance.GetCollectCardDataList(ActivityId, SelectedElementId);
		CardScrollView.RefreshByData(collectCardDataList, keepContentPosition);
	}

	private void RefreshElement()
	{
		List<CardElementCount> collectCardElementDataList = PhantomArenaModel.Instance.GetCollectCardElementDataList(ActivityId);
		ElementLayout.RefreshByData(collectCardElementDataList, () =>
		{
			ElementLayout?.SelectGridProxyByKey(SelectedElementId);
		});
		if (PhantomArenaModel.Instance.IsNewPhantomArenaActivity(ActivityId))
		{
			UUIText? text = GetText(7);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		UUIText? text2 = GetText(7);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("PhantomBattle_1123", "");
		Dictionary<int, int[]> collectCardElementCount = PhantomArenaModel.Instance.GetCollectCardElementCount(ActivityId);
		int[] array = (collectCardElementCount.ContainsKey(0) ? collectCardElementCount[0] : null);
		int num = ((array != null && array.Length != 0) ? array[0] : 0);
		int num2 = ((array != null && array.Length > 1) ? array[1] : 0);
		GetText(7).SetText(StringUtils.Format("{0} {1}/{2}", new string[3]
		{
			multiTextByKey,
			num.ToString(),
			num2.ToString()
		}), true);
	}

	private void RefreshReward()
	{
		List<int> cardRewardConfigList = PhantomArenaModel.Instance.GetCardRewardConfigList(ActivityId);
		RewardLayout.RefreshByData(cardRewardConfigList);
		int cardUnlockCount = PhantomArenaModel.Instance.GetCardUnlockCount(ActivityId);
		GetArtText(0).SetText(cardUnlockCount.ToString());
		float cardRewardProgress = PhantomArenaModel.Instance.GetCardRewardProgress(ActivityId);
		GetSprite(1).SetFillAmount(cardRewardProgress);
	}

	private void RequestReward()
	{
		List<int> cardRewardConfigList = PhantomArenaModel.Instance.GetCardRewardConfigList(ActivityId);
		List<int> list = new List<int>();
		foreach (int item in cardRewardConfigList)
		{
			if (PhantomArenaModel.Instance.GetCardRewardStateById(item) == ECollectRewardState.Finish)
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			PhantomArenaController.Instance.CardRewardRequest(list.ToArray(), ActivityId);
		}
	}

	private void OnClickReward(int rewardId, UUIItem root)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (PhantomArenaModel.Instance.GetCardRewardStateById(rewardId) == ECollectRewardState.Finish)
		{
			RequestReward();
			return;
		}
		List<RewardTuple> cardRewardPopupTupleData = PhantomArenaModel.Instance.GetCardRewardPopupTupleData(rewardId);
		RewardPopupData data = new RewardPopupData
		{
			RewardLists = cardRewardPopupTupleData,
			MountItem = root,
			PosBias = new FVector(0f, 30f, 0f)
		};
		RewardPopup.Refresh(data);
	}

	private void OnClickCard(int cardId)
	{
		CollectCardDetailViewOpenParam param = new CollectCardDetailViewOpenParam
		{
			CardId = cardId,
			ActivityId = ActivityId,
			CallbackOnClose = OnCloseDetailView
		};
		UiManager.Instance.OpenView(EUiViewName.CollectCardDetailView, param);
	}

	private void OnCardRewardUpdate(int activityId)
	{
		RefreshReward();
	}

	private void OnCardInfoUpdate(int cardId)
	{
		RefreshCard(keepContentPosition: true);
		RefreshElement();
		RefreshReward();
	}

	private void OnCloseDetailView(int cardId)
	{
	}

	private CollectGridCardItem CreateCardItem()
	{
		return new CollectGridCardItem
		{
			CallbackOnClick = OnClickCard
		};
	}

	private CollectRewardItem CreateRewardItem()
	{
		return new CollectRewardItem
		{
			RewardType = ECollectRewardType.Card,
			CallbackClickReward = OnClickReward
		};
	}

	private CardElementCountItem CreateElementItem()
	{
		return new CardElementCountItem
		{
			SelectCallBack = OnSelectElement
		};
	}

	private void OnSelectElement(int elementId)
	{
		SelectedElementId = elementId;
		RefreshCard(keepContentPosition: false);
	}

	protected override void OnBeforeHide()
	{
		RewardPopup.SetActive(visibility: false);
	}
}
