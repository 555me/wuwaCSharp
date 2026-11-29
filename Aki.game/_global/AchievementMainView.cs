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

public class AchievementMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		CurrentStarNumText,
		AchievementProgressText,
		CaptionItem,
		RecentFinishScroller,
		CategoryScroller,
		RecentFinishItem,
		EmptyAchievementItem,
		BtnOneClickReceive
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = AchievementController.Instance.RequestUpdateAchievementInfo();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__10>(ref val2, ref this);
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

	private UUIText? AchievementProgressText;

	private UUIText? CurrentStarNumText;

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<AchievementCategoryItem, AchievementCategoryData>? ScrollView;

	private LoopScrollView<AchievementSmallItem, AchievementData>? AchievementRecentScroller;

	private List<int>? CachedRecentFinishedIds;

	private int CachedFocusGridIndex = -1;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickOneClickReceive));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__10))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		CurrentStarNumText = GetText(0);
		AchievementProgressText = GetText(1);
		CaptionItem = new PopupCaptionItem(GetItem(2));
		CaptionItem.SetCloseCallBack(OnClickBackBtn);
		AchievementRecentScroller = new LoopScrollView<AchievementSmallItem, AchievementData>(GetLoopScrollViewComponent(3), (AUIBaseActor)((UActorComponent)GetItem(5)).GetOwner(), OnRecentScrollerItemCreate);
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(4);
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass()));
		ScrollView = new GenericLayout<AchievementCategoryItem, AchievementCategoryData>((UUILayoutBase)(object)((componentByClass is UUILayoutBase) ? componentByClass : null), UpdateItem);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnAchievementDataNotify, (Action)OnAchievementDataNotify);
	}

	protected override void OnBeforeShow()
	{
		RefreshRecentRewardScroller();
		RefreshCategoryScroller();
		RefreshStar();
		RefreshOneClickBtn();
		UpdateProgressText();
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAchievementDataNotify, (Action)OnAchievementDataNotify);
	}

	protected override void OnBeforeDestroy()
	{
		if (CaptionItem != null)
		{
			CaptionItem.Destroy();
			CaptionItem = null;
		}
		if (AchievementRecentScroller != null)
		{
			AchievementRecentScroller.ClearGridProxies();
			AchievementRecentScroller = null;
		}
		if (AchievementProgressText != null)
		{
			AchievementProgressText = null;
		}
		if (CurrentStarNumText != null)
		{
			CurrentStarNumText = null;
		}
	}

	private void RefreshStar()
	{
		int achievementFinishedStar = AchievementModel.Instance.GetAchievementFinishedStar();
		CurrentStarNumText.SetText(achievementFinishedStar.ToString(), true);
	}

	private void RefreshOneClickBtn()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		IReadOnlyList<RogueSeason> rogueSeasonConfigList = RoguelikeConfig.Instance.GetRogueSeasonConfigList();
		if (rogueSeasonConfigList != null)
		{
			for (int i = 0; i < rogueSeasonConfigList.Count; i++)
			{
				RogueSeason val = rogueSeasonConfigList[i];
				hashSet.Add(val.Achievement);
			}
		}
		AchievementConfig instance = AchievementConfig.Instance;
		Dictionary<int, AchievementData> allAchievementData = AchievementModel.Instance.GetAllAchievementData();
		Dictionary<int, AchievementGroupData> allAchievementGroupData = AchievementModel.Instance.GetAllAchievementGroupData();
		bool flag = false;
		foreach (AchievementData value in allAchievementData.Values)
		{
			if (value.GetFinishState() == EAchievementStateEnum.CanGetReward)
			{
				int achievementGroupCategory = instance.GetAchievementGroupCategory(value.GetGroupId());
				if (!hashSet.Contains(achievementGroupCategory))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			allAchievementGroupData.GetEnumerator();
			foreach (AchievementGroupData value2 in allAchievementGroupData.Values)
			{
				if (value2.GetFinishState() == EAchievementStateEnum.CanGetReward)
				{
					int achievementGroupCategory2 = instance.GetAchievementGroupCategory(value2.GetId());
					if (!hashSet.Contains(achievementGroupCategory2) && value2.GetRewards().Count > 0)
					{
						flag = true;
						break;
					}
				}
			}
		}
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(flag);
	}

	private void UpdateProgressText()
	{
		int finishedAchievementNum = AchievementModel.Instance.GetFinishedAchievementNum();
		UUIText? achievementProgressText = AchievementProgressText;
		if (achievementProgressText != null)
		{
			achievementProgressText.SetText(finishedAchievementNum.ToString(), true);
		}
	}

	private void RefreshRecentRewardScroller()
	{
		AchievementModel instance = AchievementModel.Instance;
		List<int> recentFinishedAchievementList = AchievementModel.Instance.GetRecentFinishedAchievementList();
		bool flag = recentFinishedAchievementList.Count > 0;
		List<AchievementData> list = new List<AchievementData>();
		for (int i = 0; i < recentFinishedAchievementList.Count; i++)
		{
			list.Add(instance.GetAchievementData(recentFinishedAchievementList[i]));
		}
		AchievementRecentScroller.RefreshByData(list, keepContentPosition: false, null, playGridAnim: true);
		AchievementRecentScroller.SetTargetRootComponentActive(flag);
		GetItem(6).SetUIActive(!flag);
		List<int> list2 = new List<int>(recentFinishedAchievementList);
		if (flag)
		{
			if (IsRecentFinishedListChanged(list2))
			{
				CachedFocusGridIndex = 0;
				AchievementRecentScroller.ScrollToGridIndex(0, playGridAnim: false);
				UUIItem gridByDisplayIndex = AchievementRecentScroller.GetGridByDisplayIndex(0);
				if (gridByDisplayIndex != null)
				{
					UiNavigationNewController.Instance.SetNavigationFocusForView(gridByDisplayIndex, checkDirty: true);
				}
			}
			else if (CachedFocusGridIndex > 0)
			{
				AchievementRecentScroller.ScrollToGridIndex(CachedFocusGridIndex, playGridAnim: false);
				UUIItem grid = AchievementRecentScroller.GetGrid(CachedFocusGridIndex);
				if (grid != null)
				{
					UiNavigationNewController.Instance.SetNavigationFocusForView(grid, checkDirty: true);
				}
			}
		}
		CachedRecentFinishedIds = list2;
	}

	private bool IsRecentFinishedListChanged(List<int> currentIds)
	{
		List<int> cachedRecentFinishedIds = CachedRecentFinishedIds;
		if (cachedRecentFinishedIds == null)
		{
			return true;
		}
		if (cachedRecentFinishedIds.Count != currentIds.Count)
		{
			return true;
		}
		for (int i = 0; i < cachedRecentFinishedIds.Count; i++)
		{
			if (cachedRecentFinishedIds[i] != currentIds[i])
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshCategoryScroller()
	{
		List<AchievementCategoryData> achievementCategoryArray = AchievementModel.Instance.GetAchievementCategoryArray();
		ScrollView.RefreshByData(achievementCategoryArray);
	}

	private AchievementCategoryItem UpdateItem()
	{
		return new AchievementCategoryItem();
	}

	private void OnAchievementDataNotify()
	{
		RefreshRecentRewardScroller();
		RefreshStar();
		UpdateProgressText();
		RefreshOneClickBtn();
	}

	private AchievementSmallItem OnRecentScrollerItemCreate()
	{
		return new AchievementSmallItem
		{
			OnClickButtonCallback = OnClickGrid
		};
	}

	private void OnClickGrid(int index)
	{
		CachedFocusGridIndex = index;
	}

	protected override void OnBeforeHide()
	{
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void OnClickOneClickReceive()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		IReadOnlyList<RogueSeason> rogueSeasonConfigList = RoguelikeConfig.Instance.GetRogueSeasonConfigList();
		if (rogueSeasonConfigList != null)
		{
			for (int i = 0; i < rogueSeasonConfigList.Count; i++)
			{
				RogueSeason val = rogueSeasonConfigList[i];
				hashSet.Add(val.Achievement);
			}
		}
		Dictionary<int, AchievementData> allAchievementData = AchievementModel.Instance.GetAllAchievementData();
		AchievementConfig instance = AchievementConfig.Instance;
		foreach (KeyValuePair<int, AchievementData> item in allAchievementData)
		{
			int key = item.Key;
			AchievementData value = item.Value;
			int achievementGroupCategory = instance.GetAchievementGroupCategory(value.GetGroupId());
			if (value.GetFinishState() == EAchievementStateEnum.CanGetReward && !hashSet.Contains(achievementGroupCategory))
			{
				list.Add(key);
			}
		}
		foreach (KeyValuePair<int, AchievementGroupData> allAchievementGroupDatum in AchievementModel.Instance.GetAllAchievementGroupData())
		{
			int key2 = allAchievementGroupDatum.Key;
			AchievementGroupData value2 = allAchievementGroupDatum.Value;
			int category = value2.GetCategory();
			if (value2.GetFinishState() == EAchievementStateEnum.CanGetReward && !hashSet.Contains(category) && value2.GetRewards().Count > 0)
			{
				list2.Add(key2);
			}
		}
		AchievementController.Instance.RequestGetMultiAchievementReward(list.ToArray(), list2.ToArray());
	}
}
