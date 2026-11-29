using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleQuestPopView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IExtraUiPopFrameType
{
	private enum EChildType
	{
		Empty,
		TypeIcon,
		Title,
		Picture,
		UnlockConditions,
		Description,
		Reward,
		Finished,
		Locked,
		Goto,
		Previous,
		Next
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleQuestPopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleQuestPopView chronicleQuestPopView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					chronicleQuestPopView.Group = ((chronicleQuestPopView.OpenParam is ChronicleQuestPopViewParams chronicleQuestPopViewParams) ? ChronicleConfig.Instance.GetBranchGroupById(chronicleQuestPopViewParams.GroupId) : ((Nullable)null));
					Nullable val = chronicleQuestPopView.Group;
					if (val.HasValue)
					{
						WanderingTrailsBGroup valueOrDefault = val.GetValueOrDefault();
						chronicleQuestPopView.GroupList = ChronicleModel.Instance.GetBranchGroupsInListOrder(valueOrDefault.ZoneId, valueOrDefault.QuestType);
					}
					val = chronicleQuestPopView.Group;
					WanderingTrailsBGroup valueOrDefault2 = default;
					int num2;
					if (val.HasValue)
					{
						valueOrDefault2 = val.GetValueOrDefault();
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
					bool flag = (byte)num2 != 0;
					if (flag)
					{
						EChronicleQuestType questType = (EChronicleQuestType)valueOrDefault2.QuestType;
						bool flag2 = (uint)(questType - 101) <= 1u;
						flag = flag2;
					}
					bool flag3 = flag;
					chronicleQuestPopView.GetItem(0).SetUIActive(flag3);
					chronicleQuestPopView.GetItem(3).SetUIActive(flag3);
					chronicleQuestPopView.Description = new ChronicleQuestPopDescription();
					chronicleQuestPopView.Reward = new ChronicleQuestPopReward();
					chronicleQuestPopView.Conditions = new ChronicleQuestPopConditions
					{
						OnClickCondition = chronicleQuestPopView.OnClickUnlockCondition
					};
					chronicleQuestPopView.GotoButton = new ButtonItem();
					List<UniTask> list = new List<UniTask>
					{
						chronicleQuestPopView.Description.CreateThenShowByActorAsync(((UActorComponent)chronicleQuestPopView.GetItem(5)).GetOwner()),
						chronicleQuestPopView.Reward.CreateThenShowByActorAsync(((UActorComponent)chronicleQuestPopView.GetItem(6)).GetOwner()),
						chronicleQuestPopView.Conditions.CreateThenShowByActorAsync(((UActorComponent)chronicleQuestPopView.GetItem(4)).GetOwner()),
						chronicleQuestPopView.GotoButton.CreateThenShowByActorAsync(((UActorComponent)chronicleQuestPopView.GetItem(9)).GetOwner())
					};
					if (flag3)
					{
						chronicleQuestPopView.Image = new ChronicleQuestPopImage();
						list.Add(chronicleQuestPopView.Image.CreateThenShowByActorAsync(((UActorComponent)chronicleQuestPopView.GetItem(3)).GetOwner()));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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

	private Nullable Group;

	private ChronicleQuestPopImage? Image;

	private ChronicleQuestPopDescription? Description;

	private ChronicleQuestPopReward? Reward;

	private ChronicleQuestPopConditions? Conditions;

	private ButtonItem? GotoButton;

	private IReadOnlyList<WanderingTrailsBGroup> GroupList = Array.Empty<WanderingTrailsBGroup>();

	private UUIText? LockedText;

	private EChronicleQuestState? State;

	private int DisplayQuestId;

	private int GotoQuestId;

	private TimerHandle? StateRefreshTimer;

	public EUiBehaviourPopType? GetExtraPopFrameType(object? param = null)
	{
		if (ViewInfo.ConfigCommonPopBg != 0)
		{
			return null;
		}
		return EUiBehaviourPopType.Middle;
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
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
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (10, (Action)(() =>
		{
			SwitchQuest(-1);
		}));
		num++;
		span2[num] = (11, (Action)(() =>
		{
			SwitchQuest(1);
		}));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		GotoButton.SetLocalTextNew("HandBook_Prefab_BtnGo");
		GotoButton.SetRedDotVisible(bVisible: false);
		GotoButton.SetFunction((int _) =>
		{
			OnClickGoto();
		});
		((ULGUIBehaviour)GetButton(10)).GetRootComponent().SetUIActive(GroupList.Count > 1);
		((ULGUIBehaviour)GetButton(11)).GetRootComponent().SetUIActive(GroupList.Count > 1);
		LguiUtil instance = LguiUtil.Instance;
		UActorComponent componentInChildren = ULGUIBPLibrary.GetComponentInChildren(((UActorComponent)GetItem(7)).GetOwner(), TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass()), false);
		instance.SetLocalTextNew((UUIText?)(object)((componentInChildren is UUIText) ? componentInChildren : null), "QuestTree_Status_Complete");
		UActorComponent componentInChildren2 = ULGUIBPLibrary.GetComponentInChildren(((UActorComponent)GetItem(8)).GetOwner(), TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass()), false);
		LockedText = (UUIText?)(object)((componentInChildren2 is UUIText) ? componentInChildren2 : null);
		LockedText.OnSelfLanguageChange.Bind((Action)RefreshContent);
		RefreshGroup();
	}

	protected override void OnBeforeShow()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		RefreshContent();
		TimerHandle? stateRefreshTimer = StateRefreshTimer;
		if (stateRefreshTimer != null)
		{
			stateRefreshTimer.Remove();
		}
		StateRefreshTimer = TimerSystem.RealTimeInstance.Forever((TTimerAction)((float _) =>
		{
			RefreshState();
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnBeforeHide()
	{
		TimerHandle? stateRefreshTimer = StateRefreshTimer;
		if (stateRefreshTimer != null)
		{
			stateRefreshTimer.Remove();
		}
		StateRefreshTimer = null;
	}

	protected override void OnBeforeDestroy()
	{
		TimerHandle? stateRefreshTimer = StateRefreshTimer;
		if (stateRefreshTimer != null)
		{
			stateRefreshTimer.Remove();
		}
		StateRefreshTimer = null;
		Image?.Destroy();
		Description?.Destroy();
		Reward?.Destroy();
		Conditions?.Destroy();
		GotoButton?.Destroy();
		UUIText? lockedText = LockedText;
		if (lockedText != null)
		{
			((FScriptDelegate)lockedText.OnSelfLanguageChange).Unbind();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, bool>(EEventName.UpdateQuestDetails, OnQuestDetailsChanged);
		EventSystem.Instance.Add(EEventName.ChronicleDataUpdated, (Action)OnServerDataUpdated);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdateQuestDetails, (Delegate)new Action<int, bool>(OnQuestDetailsChanged));
		EventSystem.Instance.Remove(EEventName.ChronicleDataUpdated, (Action)OnServerDataUpdated);
	}

	private void OnServerDataUpdated()
	{
		if (IsShowOrShowing && !IsPendingDestroy)
		{
			RefreshContent();
		}
	}

	private void OnQuestDetailsChanged(int questId, bool isUpdate)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Group;
		if (val.HasValue)
		{
			WanderingTrailsBGroup valueOrDefault = val.GetValueOrDefault();
			if (valueOrDefault.GetQuestTreeNodeIdsBytes().Contains(questId))
			{
				RefreshContent();
			}
		}
	}

	private void RefreshState()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Group;
		if (!val.HasValue)
		{
			return;
		}
		WanderingTrailsBGroup valueOrDefault = val.GetValueOrDefault();
		if (IsShowOrShowing && !IsPendingDestroy && ChronicleModel.Instance.HasServerData)
		{
			ChronicleModel instance = ChronicleModel.Instance;
			if (State != instance.GetBranchGroupState(valueOrDefault) || DisplayQuestId != instance.GetBranchGroupDisplayQuestId(valueOrDefault) || GotoQuestId != instance.GetBranchGroupGotoQuestId(valueOrDefault))
			{
				RefreshContent();
			}
			if (Conditions.IsShowOrShowing)
			{
				Conditions.RefreshStates();
			}
			if (valueOrDefault.QuestType == 103 && Description.IsShowOrShowing)
			{
				Description.RefreshTitle();
			}
		}
	}

	private void RefreshGroup()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Group;
		if (val.HasValue)
		{
			WanderingTrailsBGroup valueOrDefault = val.GetValueOrDefault();
			LguiUtil.Instance.SetLocalTextNew(GetText(2), ChronicleConfig.Instance.GetBranchGroupNameTextId(valueOrDefault));
			string text = ((valueOrDefault.QuestTreeNodeIdsLength > 0) ? QuestUtil.Instance.GetQuestMarkIconPathByQuestId(valueOrDefault.QuestTreeNodeIds(0)) : string.Empty);
			UUISprite sprite = GetSprite(1);
			((UUIItem)sprite).SetUIActive(!string.IsNullOrEmpty(text));
			if (!string.IsNullOrEmpty(text))
			{
				SetSpriteByPath(text, sprite, setSize: false);
			}
			Image?.RefreshImage(valueOrDefault.QuestImage);
			RefreshContent();
		}
	}

	private void RefreshContent()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Group;
		if (!val.HasValue)
		{
			return;
		}
		WanderingTrailsBGroup valueOrDefault = val.GetValueOrDefault();
		ChronicleModel instance = ChronicleModel.Instance;
		if (!instance.HasServerData)
		{
			GetItem(7).SetUIActive(false);
			GetItem(8).SetUIActive(false);
			GotoButton.SetActive(visibility: false);
			Conditions.SetActive(visibility: false);
			Description.SetActive(visibility: false);
			Reward.SetActive(visibility: false);
			return;
		}
		Reward.SetActive(visibility: true);
		EChronicleQuestState branchGroupState = instance.GetBranchGroupState(valueOrDefault);
		State = branchGroupState;
		DisplayQuestId = instance.GetBranchGroupDisplayQuestId(valueOrDefault);
		GotoQuestId = instance.GetBranchGroupGotoQuestId(valueOrDefault);
		bool flag = branchGroupState == EChronicleQuestState.Finished;
		bool flag2 = branchGroupState == EChronicleQuestState.Locked;
		bool flag3 = !flag && !flag2 && GotoQuestId == 0;
		GetItem(7).SetUIActive(flag);
		GetItem(8).SetUIActive(flag2 | flag3);
		if (flag3)
		{
			LockedText.SetText("完成解锁条件后可继续推进任务", true);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(LockedText, "QuestTree_Status_Locked");
		}
		GotoButton.SetActive(!flag && !flag2 && GotoQuestId > 0);
		if (flag2 | flag3)
		{
			Conditions.Refresh(DisplayQuestId);
		}
		Conditions.SetActive(flag2 | flag3);
		Image?.RefreshState(branchGroupState);
		Description.Refresh(valueOrDefault, branchGroupState, DisplayQuestId);
		Description.SetActive(!flag2 && !flag3);
		Reward.Refresh(instance.GetBranchGroupRewardList(valueOrDefault), flag);
	}

	private void OnClickGoto()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Group;
		if (val.HasValue)
		{
			WanderingTrailsBGroup valueOrDefault = val.GetValueOrDefault();
			ChronicleController.Instance.GotoBranchQuest(valueOrDefault.Id);
		}
	}

	private void OnClickUnlockCondition(ChronicleUnlockConditionData condition)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Group;
		if (val.HasValue)
		{
			WanderingTrailsBGroup valueOrDefault = val.GetValueOrDefault();
			ChronicleController instance = ChronicleController.Instance;
			WanderingTrailsBGroup val2 = valueOrDefault;
			int displayQuestId = DisplayQuestId;
			Condition conditionConfig = condition.ConditionConfig;
			instance.ReportBranchQuestUnlockClick(val2, displayQuestId, conditionConfig.Id);
			ChronicleController.Instance.GotoBranchUnlockCondition(condition, valueOrDefault.ZoneId);
		}
	}

	private void SwitchQuest(int direction)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Group;
		if (!val.HasValue)
		{
			return;
		}
		WanderingTrailsBGroup valueOrDefault = val.GetValueOrDefault();
		if (GroupList.Count < 2)
		{
			return;
		}
		GroupList = ChronicleModel.Instance.GetBranchGroupsInListOrder(valueOrDefault.ZoneId, valueOrDefault.QuestType);
		for (int i = 0; i < GroupList.Count; i++)
		{
			WanderingTrailsBGroup val2 = GroupList[i];
			if (val2.Id == valueOrDefault.Id)
			{
				Group = GroupList[(i + direction + GroupList.Count) % GroupList.Count];
				RefreshGroup();
				PlayOrReplaySequence("Switch");
				break;
			}
		}
	}
}
