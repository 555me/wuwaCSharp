using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchDungeonSelectView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int TextTitle = 0;

		public const int BtnClose = 1;

		public const int BtnStart = 2;

		public const int ItemRightPanel = 3;

		public const int ItemHistoryPanel = 4;

		public const int TextHistoryDay = 5;

		public const int TextHistoryCoin = 6;

		public const int SpineRole = 7;

		public const int ItemSKill = 8;

		public const int ScrollLayoutDungeon = 9;

		public const int ItemLockPanel = 10;

		public const int MaskPanel = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchDungeonSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchDungeonSelectView floroRanchDungeonSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					floroRanchDungeonSelectView.ActivityData = FloroRanchModel.Instance.GetActivityData();
					List<UniTask> list = new List<UniTask>();
					floroRanchDungeonSelectView.DungeonScrollLayout = new GenericScrollViewNew<FloroRanchDungeonItem, FloroRanchDungeonData>(floroRanchDungeonSelectView.GetScrollViewWithScrollbar(9), floroRanchDungeonSelectView.CreateDungeonItem);
					List<FloroRanchDungeonData> floroRanchDungeonDataList = floroRanchDungeonSelectView.ActivityData.GetFloroRanchDungeonDataList();
					list.Add(floroRanchDungeonSelectView.DungeonScrollLayout.RefreshByDataAsync(floroRanchDungeonDataList, playGridAnim: true));
					floroRanchDungeonSelectView.RightPanel = new FloroRanchDungeonSelectRightPanel();
					floroRanchDungeonSelectView.RightPanel.OnSelectDifficultyCallBack = floroRanchDungeonSelectView.SetSubDungeonId;
					list.Add(floroRanchDungeonSelectView.RightPanel.CreateThenShowByActorAsync(((UActorComponent)floroRanchDungeonSelectView.GetItem(3)).GetOwner()));
					floroRanchDungeonSelectView.PanelLock = new FunctionalPanelConditionLock();
					list.Add(floroRanchDungeonSelectView.PanelLock.CreateThenShowByActorAsync(((UActorComponent)floroRanchDungeonSelectView.GetItem(10)).GetOwner()));
					floroRanchDungeonSelectView.SkillItem = new FloroRanchSkillItem();
					floroRanchDungeonSelectView.SkillItem.ActivityDataType = EFloroRanchActivityDataType.Normal;
					list.Add(floroRanchDungeonSelectView.SkillItem.CreateThenShowByActorAsync(((UActorComponent)floroRanchDungeonSelectView.GetItem(8)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
				FloroRanchSubDungeonData latestUnlockSubDungeon = floroRanchDungeonSelectView.ActivityData.GetLatestUnlockSubDungeon();
				FloroRanchDungeonData floroRanchDungeonData = floroRanchDungeonSelectView.ActivityData.GetFloroRanchDungeonData(latestUnlockSubDungeon.InstanceId);
				floroRanchDungeonSelectView.RefreshView(floroRanchDungeonData, latestUnlockSubDungeon);
				int player = LocalStorage.GetPlayer(FloroRanchModel.Instance.GetSkillStorageKeyByActivityType(EFloroRanchActivityDataType.Normal), 0);
				floroRanchDungeonSelectView.RefreshSkillItem(player);
				bool flag = floroRanchDungeonSelectView.ActivityData.ActivityDataType == EFloroRanchActivityDataType.Weekly;
				float num2 = 0.96f * (flag ? 0.255f : 1f);
				UActorComponent componentByClass = ((UActorComponent)floroRanchDungeonSelectView.GetSpine(7)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				((USceneComponent)((componentByClass is UUIItem) ? componentByClass : null)).SetRelativeScale3D(new FVector(num2, num2, num2));
				USpineSkeletonAnimationComponent? spine = floroRanchDungeonSelectView.GetSpine(7);
				if (spine != null)
				{
					spine.SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
				}
				UUIItem? item = floroRanchDungeonSelectView.GetItem(11);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				floroRanchDungeonSelectView.IsStartClick = false;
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

	private FloroRanchActivityData? ActivityData;

	private int SubDungeonId;

	private int SkillId;

	private List<int> RaceIds = new List<int>();

	private GenericScrollViewNew<FloroRanchDungeonItem, FloroRanchDungeonData> DungeonScrollLayout;

	private FloroRanchDungeonSelectRightPanel? RightPanel;

	private FunctionalPanelConditionLock? PanelLock;

	private FloroRanchSkillItem? SkillItem;

	private bool IsStartClick;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnStartBtnClick));
		num++;
		span2[num] = (1, new Action(OnCloseBtnClick));
		BtnBindInfo = list2;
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.FloroRanchRaceRedDot, RefreshRaceList);
		EventSystem.Instance.Add<EFloroRanchActivityDataType, int>(EEventName.FloroRanchSkillChange, OnSkillChange);
		EventSystem.Instance.Add<EFloroRanchActivityDataType>(EEventName.FloroRanchSkillRedDotRefresh, OnSkillRedDotRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.FloroRanchRaceRedDot, (Delegate)new Action<IReadOnlyList<int>>(RefreshRaceList));
		EventSystem.Instance.Remove(EEventName.FloroRanchSkillChange, (Delegate)new Action<EFloroRanchActivityDataType, int>(OnSkillChange));
		EventSystem.Instance.Remove(EEventName.FloroRanchSkillRedDotRefresh, (Delegate)new Action<EFloroRanchActivityDataType>(OnSkillRedDotRefresh));
	}

	private void RefreshView(FloroRanchDungeonData dungeonData)
	{
		RefreshView(dungeonData, null);
	}

	private void RefreshView(FloroRanchDungeonData dungeonData, FloroRanchSubDungeonData? subDungeonData = null)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		DungeonScrollLayout.LateScrollTo(DungeonScrollLayout.GetItemByKey(dungeonData.Id));
		DungeonScrollLayout.SelectGridProxy(DungeonScrollLayout.GetScrollItemByKey(dungeonData.Id)?.GridIndex ?? 0);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(dungeonData.IsUnLock);
		}
		RightPanel?.RefreshDungeonInfo(dungeonData, subDungeonData);
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(dungeonData.IsUnLock);
		}
		if (!dungeonData.IsUnLock)
		{
			UUIItem? item2 = GetItem(10);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	public void RefreshRaceList(IReadOnlyList<int> raceIds)
	{
		RaceIds = new List<int>(raceIds);
		RightPanel?.RefreshRaceList(raceIds);
	}

	public void RefreshSkillItem(int skillId)
	{
		SkillId = skillId;
		SkillItem?.Refresh(skillId);
	}

	public void RefreshSkillItemRedDot()
	{
		SkillItem?.RefreshRedDot();
	}

	private void OnSkillChange(EFloroRanchActivityDataType activityDataType, int skillId)
	{
		if (activityDataType == EFloroRanchActivityDataType.Normal)
		{
			RefreshSkillItem(skillId);
		}
	}

	private void OnSkillRedDotRefresh(EFloroRanchActivityDataType activityDataType)
	{
		if (activityDataType == EFloroRanchActivityDataType.Normal)
		{
			RefreshSkillItemRedDot();
		}
	}

	private void SetSubDungeonId(int subDungeonId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		SubDungeonId = subDungeonId;
		FloroRanchSubDungeonData floroRanchSubDungeonData = ActivityData.GetFloroRanchSubDungeonData(subDungeonId);
		RaceIds = floroRanchSubDungeonData.SelectedRaceIds;
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(floroRanchSubDungeonData.IsUnLock);
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(!floroRanchSubDungeonData.IsUnLock);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "FloroRanchDayNum", new _003C_003Ez__ReadOnlySingleElementList<object>(floroRanchSubDungeonData.MaxDays));
		long maxCoin = floroRanchSubDungeonData.MaxCoin;
		string coinText = FloroRanchModel.Instance.GetCoinText(maxCoin);
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText(coinText, true);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(floroRanchSubDungeonData.HasHistory);
		}
		if (!floroRanchSubDungeonData.IsUnLock)
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(floroRanchSubDungeonData.ConditionId);
			PanelLock?.SetTextByTextId(conditionGroupHintText);
		}
	}

	private FloroRanchDungeonItem CreateDungeonItem()
	{
		FloroRanchDungeonItem floroRanchDungeonItem = new FloroRanchDungeonItem();
		floroRanchDungeonItem.SetToggleCallBack(RefreshView);
		return floroRanchDungeonItem;
	}

	private void OnCloseBtnClick()
	{
		if (!IsStartClick)
		{
			CloseMe();
		}
	}

	private void OnStartBtnClick()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (IsStartClick)
		{
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ConnectBan");
			return;
		}
		if (RaceIds.Contains(0))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ChooseRace");
			return;
		}
		if (SkillId == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ChooseSkill");
			return;
		}
		IsStartClick = true;
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		FloroRanchController.Instance.SendFloroRanchStartPlayRequest(ActivityData.Id, SubDungeonId, RaceIds.ToArray(), SkillId, (FloroRanchStartPlayResponse? _) =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			IsStartClick = false;
			UUIButtonComponent? button2 = GetButton(2);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
			}
			UUIItem? item2 = GetItem(11);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			CloseMe();
		});
	}

	protected override void OnBeforeDestroy()
	{
		IsStartClick = false;
	}
}
