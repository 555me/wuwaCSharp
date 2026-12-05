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

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Collect;

public class PhantomArenaCollectBadgeTabView : UiTabViewBase
{
	private static class EComponents
	{
		public const int TextArtNum = 0;

		public const int SpriteBar = 1;

		public const int LayoutReward = 2;

		public const int PanelReward = 3;

		public const int ScrollBadge = 4;

		public const int ItemBadgeType = 5;

		public const int TextName = 6;

		public const int IconBadge = 7;

		public const int LayoutSkill = 8;

		public const int PanelDesc = 9;

		public const int TextDesc = 10;

		public const int PanelUnlock = 11;

		public const int PanelLock = 12;

		public const int TextGroupTitle = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCollectBadgeTabView _003C_003E4__this;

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
			PhantomArenaCollectBadgeTabView phantomArenaCollectBadgeTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaCollectBadgeTabView.ActivityId = (int)phantomArenaCollectBadgeTabView.ExtraParams;
					phantomArenaCollectBadgeTabView.RewardPopup = new CollectRewardPopup();
					UniTask val = phantomArenaCollectBadgeTabView.RewardPopup.CreateByResourceIdAsync("UiItem_SoundRemnantArenaRewardPopup", phantomArenaCollectBadgeTabView.RootItem);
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

	private int CurrentBadge;

	private CollectBadgeGroupItem CurrentGroup;

	private GenericLayout<CollectBadgeSkillItem, BadgeGroupSkillData> SkillLayout;

	private GenericLayout<CollectRewardItem, int> RewardLayout;

	private CollectRewardPopup RewardPopup;

	private GenericScrollViewNew<CollectBadgeGroupItem, CollectBadgeGroupData> BadgeScroll;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIScrollViewWithScrollbarComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIVerticalLayout)),
			(9, typeof(UUIVerticalLayout)),
			(10, typeof(UUIText)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText))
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
		RewardLayout = new GenericLayout<CollectRewardItem, int>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateRewardItem);
		BadgeScroll = new GenericScrollViewNew<CollectBadgeGroupItem, CollectBadgeGroupData>(GetScrollViewWithScrollbar(4), CreateBadgeGroupItem);
		SkillLayout = new GenericLayout<CollectBadgeSkillItem, BadgeGroupSkillData>((UUILayoutBase)(object)GetVerticalLayout(8), CreateSkillItem);
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPhantomArenaBadgeRewardUpdate, (Action)OnBadgeRewardUpdate);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaBadgeRewardUpdate, (Action)OnBadgeRewardUpdate);
	}

	private CollectRewardItem CreateRewardItem()
	{
		return new CollectRewardItem
		{
			RewardType = ECollectRewardType.Badge,
			CallbackClickReward = OnClickReward
		};
	}

	private CollectBadgeGroupItem CreateBadgeGroupItem()
	{
		return new CollectBadgeGroupItem
		{
			CallbackClickBadge = OnClickBadge,
			CallbackCanChange = OnCanChange
		};
	}

	private CollectBadgeSkillItem CreateSkillItem()
	{
		return new CollectBadgeSkillItem();
	}

	protected override void OnBeforeShow()
	{
		RefreshBadge();
		RefreshReward();
	}

	protected override void OnAfterShow()
	{
		UiViewSequence.PlaySequence("Start");
	}

	private void OnRefreshBadgeFinish()
	{
		int num = 0;
		int num2 = 0;
		List<CollectBadgeGroupData> collectBadgeGroupDataList = PhantomArenaModel.Instance.GetCollectBadgeGroupDataList(ActivityId);
		int currentBadge = ((collectBadgeGroupDataList != null && collectBadgeGroupDataList.Count > num && collectBadgeGroupDataList[num].BadgeIdList.Count > num2) ? collectBadgeGroupDataList[num].BadgeIdList[num2] : 0);
		CollectBadgeGroupItem scrollItemByIndex = BadgeScroll.GetScrollItemByIndex(num);
		CurrentBadge = currentBadge;
		CurrentGroup = scrollItemByIndex;
		scrollItemByIndex?.SetSelectByIndex(num2);
		RefreshInfo();
	}

	private void RefreshBadge()
	{
		List<CollectBadgeGroupData> collectBadgeGroupDataList = PhantomArenaModel.Instance.GetCollectBadgeGroupDataList(ActivityId);
		BadgeScroll.RefreshByData(collectBadgeGroupDataList, OnRefreshBadgeFinish);
	}

	private void RefreshInfo()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentBadge > 0)
		{
			int phantomBattleBadgeGroupIdById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeGroupIdById(CurrentBadge);
			List<BadgeGroupSkillData> badgeSkillByGroupId = PhantomArenaModel.Instance.GetBadgeSkillByGroupId(phantomBattleBadgeGroupIdById);
			SkillLayout.RefreshByData(badgeSkillByGroupId);
			PhantomBattleBadge phantomBattleBadgeById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeById(CurrentBadge);
			LguiUtil.Instance.SetLocalTextNew(GetText(6), phantomBattleBadgeById.Name);
			bool flag = PhantomArenaModel.Instance.IsBadgeUnlock(CurrentBadge);
			GetItem(12).SetUIActive(!flag);
			GetItem(11).SetUIActive(flag);
			string textStringId = phantomBattleBadgeById.Desc;
			if (!flag)
			{
				ConditionGroup value = ConditionConfig.Instance.GetConditionGroupConfig(phantomBattleBadgeById.ConditionGroup).Value;
				textStringId = value.HintText;
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(10), textStringId);
			BadgeGroupCollectCountData badgeCollectCountByGroupId = PhantomArenaModel.Instance.GetBadgeCollectCountByGroupId(phantomBattleBadgeGroupIdById);
			LguiUtil.Instance.SetLocalTextNew(GetText(13), "PrefabTextItem_3661046131_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { badgeCollectCountByGroupId.Now, badgeCollectCountByGroupId.Need }));
			UUISprite sprite = GetSprite(7);
			bool flag2 = !flag;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag2, ref val);
			SetSpriteByPath(phantomBattleBadgeById.ShowIcon, sprite, setSize: false);
		}
	}

	private void RefreshReward()
	{
		List<int> badgeRewardConfigList = PhantomArenaModel.Instance.GetBadgeRewardConfigList(ActivityId);
		RewardLayout.RefreshByData(badgeRewardConfigList);
		int badgeUnlockCount = PhantomArenaModel.Instance.GetBadgeUnlockCount(ActivityId);
		GetArtText(0).SetText(badgeUnlockCount.ToString());
		float badgeRewardProgress = PhantomArenaModel.Instance.GetBadgeRewardProgress(ActivityId);
		GetSprite(1).SetFillAmount(badgeRewardProgress);
	}

	private void RequestReward()
	{
		List<int> badgeRewardConfigList = PhantomArenaModel.Instance.GetBadgeRewardConfigList(ActivityId);
		List<int> list = new List<int>();
		foreach (int item in badgeRewardConfigList)
		{
			if (PhantomArenaModel.Instance.GetBadgeRewardStateById(item) == ECollectRewardState.Finish)
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			PhantomArenaController.Instance.BadgeRewardRequest(list.ToArray(), ActivityId);
		}
	}

	private void OnClickReward(int rewardId, UUIItem root)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (PhantomArenaModel.Instance.GetBadgeRewardStateById(rewardId) == ECollectRewardState.Finish)
		{
			RequestReward();
			return;
		}
		List<RewardTuple> badgeRewardPopupTupleData = PhantomArenaModel.Instance.GetBadgeRewardPopupTupleData(rewardId);
		RewardPopupData data = new RewardPopupData
		{
			RewardLists = badgeRewardPopupTupleData,
			MountItem = root,
			PosBias = new FVector(0f, 30f, 0f)
		};
		RewardPopup.Refresh(data);
	}

	private void OnBadgeRewardUpdate()
	{
		RefreshReward();
	}

	private void OnClickBadge(int badgeId, CollectBadgeGroupItem groupItem)
	{
		if (CurrentGroup != null && CurrentBadge != badgeId)
		{
			CurrentGroup.SetDeselect();
		}
		CurrentBadge = badgeId;
		CurrentGroup = groupItem;
		CurrentGroup.SetSelect(CurrentBadge);
		RefreshInfo();
	}

	private bool OnCanChange(int badgeId, EToggleState state)
	{
		return true;
	}
}
