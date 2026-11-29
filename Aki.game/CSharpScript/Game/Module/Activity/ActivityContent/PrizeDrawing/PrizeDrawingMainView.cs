using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing.Components;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing;

public class PrizeDrawingMainView : UiTickViewBase
{
	private enum EComp
	{
		Caption,
		PrizeS1,
		PrizeS2,
		PrizeS3,
		PrizeS4,
		PrizeA,
		PrizeB,
		PrizeC,
		PrizeD,
		PrizeE,
		PrizeF,
		TxtProgress,
		TxtDelTime,
		TxtQuestName,
		TxtQuestProgress,
		QuestRewardItem,
		SkipQuestBtn,
		TipsFinish,
		FunctionBtn,
		QuestItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateFinalRewardItem_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int itemId;

		public int count;

		public PrizeDrawingMainView _003C_003E4__this;

		public EComp itemIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PrizeDrawingMainView prizeDrawingMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					PrizeDrawingFinalRewardItem prizeDrawingFinalRewardItem = new PrizeDrawingFinalRewardItem(itemId, count);
					prizeDrawingMainView.FinalRewardItemList.Add(prizeDrawingFinalRewardItem);
					UniTask val = prizeDrawingFinalRewardItem.CreateThenShowByActorAsync(((UActorComponent)prizeDrawingMainView.GetItem((int)itemIndex)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateFinalRewardItem_003Ed__28>(ref val2, ref this);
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
	private struct _003CCreateRewardItem_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int itemId;

		public int count;

		public int maxAmount;

		public PrizeDrawingMainView _003C_003E4__this;

		public EComp itemIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PrizeDrawingMainView prizeDrawingMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					PrizeDrawingRewardItem prizeDrawingRewardItem = new PrizeDrawingRewardItem(itemId, count, maxAmount);
					prizeDrawingMainView.RewardItemList.Add(prizeDrawingRewardItem);
					UniTask val = prizeDrawingRewardItem.CreateThenShowByActorAsync(((UActorComponent)prizeDrawingMainView.GetItem((int)itemIndex)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRewardItem_003Ed__29>(ref val2, ref this);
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
	private struct _003CCreateRewardList_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PrizeDrawingMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PrizeDrawingMainView prizeDrawingMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<IKujiAwardData> allAwardItem = prizeDrawingMainView.Data.GetAllAwardItem();
					EComp[] array = new EComp[4]
					{
						EComp.PrizeS1,
						EComp.PrizeS2,
						EComp.PrizeS3,
						EComp.PrizeS4
					};
					EComp[] array2 = new EComp[6]
					{
						EComp.PrizeA,
						EComp.PrizeB,
						EComp.PrizeC,
						EComp.PrizeD,
						EComp.PrizeE,
						EComp.PrizeF
					};
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < array.Length; i++)
					{
						EComp itemIndex = array[i];
						IKujiAwardData kujiAwardData = allAwardItem[i];
						list.Add(prizeDrawingMainView.CreateFinalRewardItem(itemIndex, kujiAwardData.ItemId, kujiAwardData.Count));
					}
					for (int j = 0; j < array2.Length; j++)
					{
						EComp itemIndex2 = array2[j];
						IKujiAwardData kujiAwardData2 = allAwardItem[j + array.Length];
						list.Add(prizeDrawingMainView.CreateRewardItem(itemIndex2, kujiAwardData2.ItemId, kujiAwardData2.Count, kujiAwardData2.Times));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRewardList_003Ed__27>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PrizeDrawingMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PrizeDrawingMainView prizeDrawingMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					prizeDrawingMainView.TimeTxtItem = prizeDrawingMainView.GetText(12);
					prizeDrawingMainView.CaptionItem = new PopupCaptionItem();
					list.Add(prizeDrawingMainView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)prizeDrawingMainView.GetItem(0)).GetOwner()));
					prizeDrawingMainView.ActivityButton = new ActivityButtonItem();
					list.Add(prizeDrawingMainView.ActivityButton.CreateThenShowByActorAsync(((UActorComponent)prizeDrawingMainView.GetItem(18)).GetOwner()));
					prizeDrawingMainView.QuestItem = new PrizeDrawingQuestItem();
					list.Add(prizeDrawingMainView.QuestItem.CreateThenShowByActorAsync(((UActorComponent)prizeDrawingMainView.GetItem(19)).GetOwner()));
					list.Add(prizeDrawingMainView.CreateRewardList());
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private ActivityButtonItem? ActivityButton;

	private PrizeDrawingQuestItem? QuestItem;

	private UUIText? TimeTxtItem;

	private readonly List<PrizeDrawingFinalRewardItem> FinalRewardItemList = new List<PrizeDrawingFinalRewardItem>();

	private readonly List<PrizeDrawingRewardItem> RewardItemList = new List<PrizeDrawingRewardItem>();

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool IsRewardStatusChanged;

	private ActivityPrizeDrawingData Data => ActivityPrizeDrawingController.Instance.ActivityData;

	public PrizeDrawingMainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 20;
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
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshCaption();
		RefreshRewardList(animBanned: true);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceCloseEvent);
	}

	private void RefreshView()
	{
		RefreshRewardList();
		RefreshProgress();
		RefreshTime();
		RefreshButton();
		RefreshQuest();
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
	}

	protected override void OnTick(float delta)
	{
		RefreshTime();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add(EEventName.OnPrizeDrawingRewardStatusChanged, (Action)OnRewardStatusChanged);
		EventSystem.Instance.Add(EEventName.OnPrizeDrawingQuestUpdated, (Action)OnPrizeDrawingQuestUpdated);
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnOpenAnimationEvent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Remove(EEventName.OnPrizeDrawingRewardStatusChanged, (Action)OnRewardStatusChanged);
		EventSystem.Instance.Remove(EEventName.OnPrizeDrawingQuestUpdated, (Action)OnPrizeDrawingQuestUpdated);
		EventSystem.Instance.Remove<string>(EEventName.OnActivitySequenceEmitEvent, OnOpenAnimationEvent);
	}

	private void OnOpenAnimationEvent(string param)
	{
		if (param == "Guide")
		{
			RefreshButtonAnimation();
		}
	}

	private void OnSequenceCloseEvent(string seqName)
	{
		if (seqName == "TransIn")
		{
			RefreshButtonAnimation();
		}
	}

	private void RefreshButtonAnimation()
	{
		if (Data.ShouldShowButtonRedDot())
		{
			LevelSequencePlayer?.PlayOrReplaySequenceByName("GuideLoop");
		}
		else
		{
			LevelSequencePlayer?.PlaySequencePurely("GuideDefault");
		}
	}

	private void OnRewardStatusChanged()
	{
		IsRewardStatusChanged = true;
		RefreshButton();
		RefreshProgress();
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.PrizeDrawingTearView)
		{
			if (IsRewardStatusChanged)
			{
				RefreshRewardList();
				IsRewardStatusChanged = false;
			}
			LevelSequencePlayer?.PlaySequencePurely("TransIn", blockClick: true);
		}
	}

	private void OnPrizeDrawingQuestUpdated()
	{
		RefreshView();
	}

	[AsyncStateMachine(typeof(_003CCreateRewardList_003Ed__27))]
	private UniTask CreateRewardList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRewardList_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRewardList_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateFinalRewardItem_003Ed__28))]
	private UniTask CreateFinalRewardItem(EComp itemIndex, int itemId, int count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateFinalRewardItem_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemIndex = itemIndex;
		obj.itemId = itemId;
		obj.count = count;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateFinalRewardItem_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateRewardItem_003Ed__29))]
	private UniTask CreateRewardItem(EComp itemIndex, int itemId, int count, int maxAmount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRewardItem_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemIndex = itemIndex;
		obj.itemId = itemId;
		obj.count = count;
		obj.maxAmount = maxAmount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRewardItem_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRewardList(bool animBanned = false)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KujiAwardsGroup> allAwardGroup = Data.GetAllAwardGroup();
		KujiAwardsGroup val;
		for (int i = 0; i < FinalRewardItemList.Count; i++)
		{
			PrizeDrawingFinalRewardItem prizeDrawingFinalRewardItem = FinalRewardItemList[i];
			ActivityPrizeDrawingData data = Data;
			val = allAwardGroup[i];
			prizeDrawingFinalRewardItem.Refresh(data.IsGotAward(val.Id), animBanned);
		}
		for (int j = 0; j < RewardItemList.Count; j++)
		{
			PrizeDrawingRewardItem prizeDrawingRewardItem = RewardItemList[j];
			ActivityPrizeDrawingData data2 = Data;
			val = allAwardGroup[j + FinalRewardItemList.Count];
			prizeDrawingRewardItem.Refresh(data2.GetAwardCurrentAmount(val.Id), animBanned);
		}
	}

	private void RefreshCaption()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem.SetTitleLocalText(Data.GetTitleTextId());
		CaptionItem.SetCloseCallBack(OnCloseCallback);
		CaptionItem?.SetCurrencyItemList(new int[1] { Data.GetCostCoinId() });
	}

	private void RefreshProgress()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(11), "Ichiban_Kuji_Progress_Reward", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			Data.GetCurrentProgress(),
			Data.GetTotalProgress()
		}));
	}

	private void RefreshTime()
	{
		(bool, string, long) timeVisibleAndRemainTime = ActivityModel.Instance.GetTimeVisibleAndRemainTime(Data);
		bool item = timeVisibleAndRemainTime.Item1;
		string item2 = timeVisibleAndRemainTime.Item2;
		TimeTxtItem = GetText(12);
		((UUIItem)TimeTxtItem).SetUIActive(item);
		TimeTxtItem.SetText(item2, true);
	}

	private void RefreshButton()
	{
		UUIItem item = GetItem(17);
		ActivityPrizeDrawingData data = Data;
		if (data != null && data.IsAllFinished())
		{
			ActivityButton?.SetUiActive(visibility: false);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			return;
		}
		ActivityButton?.SetUiActive(visibility: true);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		ActivityButton?.SetShowText("Ichiban_Kuji_Start");
		ActivityButton?.SetFunction(OnClickRoll);
		ActivityButton?.SetRedDotVisible(Data.ShouldShowButtonRedDot());
	}

	private void RefreshQuest()
	{
		if (Data.IsQuestAllCompleted())
		{
			QuestItem?.RefreshFinishState(isFinished: true);
			return;
		}
		QuestItem?.RefreshFinishState(isFinished: false);
		int? currentQuestId = Data.GetCurrentQuestId();
		if (currentQuestId.HasValue && currentQuestId != 0)
		{
			QuestItem?.RefreshByQuestId(currentQuestId.Value, Data.GetQuestProgress(), Data.GetQuestTotalProgress());
		}
	}

	private void OnClickRoll()
	{
		if (!ActivityPrizeDrawingController.Instance.ActivityData.HaveEnoughCoinToRoll())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Ichiban_Kuji_NotEnoughTips");
			return;
		}
		LevelSequencePlayer?.PlaySequencePurely("TransOut", blockClick: true);
		LevelSequencePlayer?.StopSequenceByKey("GuideLoop");
		LevelSequencePlayer?.PlaySequencePurely("GuideDefault");
		UiManager.Instance.OpenView(EUiViewName.PrizeDrawingTearView);
	}

	private void OnCloseCallback()
	{
		CloseMe();
	}
}
