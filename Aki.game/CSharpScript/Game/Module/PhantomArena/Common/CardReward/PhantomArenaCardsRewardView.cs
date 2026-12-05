using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardReward;

public class PhantomArenaCardsRewardView(UiViewInfo uiViewInfo) : UiViewBase(uiViewInfo), IUiViewResource
{
	private class EComponent
	{
		public const int TitleText = 0;

		public const int CloseButton = 1;

		public const int CardItem = 2;

		public const int PanelCard = 3;

		public const int PanelCards = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCardsRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCardsRewardView phantomArenaCardsRewardView = _003C_003E4__this;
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
						goto IL_0195;
					}
					BattleResultCardsViewOpenParam battleResultCardsViewOpenParam = phantomArenaCardsRewardView.OpenParam as BattleResultCardsViewOpenParam;
					phantomArenaCardsRewardView.CallbackOnClose = battleResultCardsViewOpenParam.CallbackOnClose;
					phantomArenaCardsRewardView.CardIdList = battleResultCardsViewOpenParam.CardIdList;
					PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(phantomArenaCardsRewardView.CardIdList[0]);
					int activityId = phantomBattleCardConfig.ActivityId;
					phantomArenaCardsRewardView.IsNewPhantomArenaActivity = PhantomArenaModel.Instance.IsNewPhantomArenaActivity(activityId);
					LguiUtil.Instance.SetLocalTextNew(phantomArenaCardsRewardView.GetText(0), "PhantomBattle_1089");
					phantomArenaCardsRewardView.CardLayout = new GenericLayout<RewardGridCardItem, CollectGridCardData>((UUILayoutBase)(object)phantomArenaCardsRewardView.GetHorizontalLayout(4), phantomArenaCardsRewardView.CreateCardItem);
					phantomArenaCardsRewardView.CardItem = new RewardGridCardItem();
					phantomArenaCardsRewardView.CardItem.IsNewPhantomArenaActivity = phantomArenaCardsRewardView.IsNewPhantomArenaActivity;
					val2 = phantomArenaCardsRewardView.CardItem.CreateByActorAsync(((UActorComponent)phantomArenaCardsRewardView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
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
				val2 = phantomArenaCardsRewardView.RefreshCardList();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_0195;
				IL_0195:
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
	private struct _003CRefreshCardList_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCardsRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCardsRewardView phantomArenaCardsRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015d;
				}
				int num2 = Math.Min(5, phantomArenaCardsRewardView.CardIdList.Count);
				List<int> list = new List<int>(num2);
				for (int i = 0; i < num2; i++)
				{
					list.Add(phantomArenaCardsRewardView.CardIdList[i]);
				}
				for (int j = 0; j < num2; j++)
				{
					phantomArenaCardsRewardView.CardIdList.RemoveAt(0);
				}
				List<CollectGridCardData> collectCardDataListByIdList = PhantomArenaModel.Instance.GetCollectCardDataListByIdList(list);
				GenericLayout<RewardGridCardItem, CollectGridCardData> cardLayout = phantomArenaCardsRewardView.CardLayout;
				if (cardLayout != null)
				{
					UUIItem? rootUiItem = cardLayout.GetRootUiItem();
					if (rootUiItem != null)
					{
						rootUiItem.SetUIActive(collectCardDataListByIdList.Count > 1);
					}
				}
				phantomArenaCardsRewardView.GetItem(3).SetUIActive(collectCardDataListByIdList.Count == 1);
				phantomArenaCardsRewardView.CardItem.SetActive(collectCardDataListByIdList.Count == 1);
				if (collectCardDataListByIdList.Count == 1)
				{
					phantomArenaCardsRewardView.CardItem.Refresh(collectCardDataListByIdList[0]);
				}
				else if (collectCardDataListByIdList.Count > 1)
				{
					UniTask val2 = phantomArenaCardsRewardView.CardLayout.RefreshByDataAsync(collectCardDataListByIdList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCardList_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_015d;
				}
				goto end_IL_000e;
				IL_015d:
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

	private const int MAX_CARD_NUM = 5;

	private RewardGridCardItem CardItem;

	private GenericLayout<RewardGridCardItem, CollectGridCardData> CardLayout;

	private Action CallbackOnClose;

	private List<int> CardIdList = new List<int>();

	private bool IsNewPhantomArenaActivity;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIHorizontalLayout))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnCloseButtonClick)) };
	}

	private RewardGridCardItem CreateCardItem()
	{
		return new RewardGridCardItem
		{
			IsNewPhantomArenaActivity = IsNewPhantomArenaActivity
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshCardList_003Ed__11))]
	protected UniTask RefreshCardList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCardList_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCardList_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnSeqEvent));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnSeqEvent));
	}

	private void OnSeqEvent(string seqName)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (seqName == "CardChange")
		{
			UniTaskExtensions.Forget(RefreshCardList());
		}
	}

	private void OnCloseButtonClick()
	{
		if (CardIdList.Count > 0)
		{
			PlaySequence("Switch", null, blockClick: true);
			return;
		}
		CloseMe((bool _) =>
		{
			CallbackOnClose();
		});
	}

	public string GetExtraResourceId(object param = null)
	{
		BattleResultCardsViewOpenParam obj = param as BattleResultCardsViewOpenParam;
		if (obj != null && obj.IsNewPhantomArenaActivity)
		{
			return "UiView_CardUnlockNew";
		}
		return "UiView_CardUnlock";
	}
}
