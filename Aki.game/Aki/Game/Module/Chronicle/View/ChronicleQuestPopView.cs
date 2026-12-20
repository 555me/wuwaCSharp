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
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleQuestPopView chronicleQuestPopView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					chronicleQuestPopView.Group = ((chronicleQuestPopView.OpenParam is ChronicleQuestPopViewParams chronicleQuestPopViewParams) ? ChronicleConfig.Instance.GetBranchGroupById(chronicleQuestPopViewParams.GroupId) : ((Nullable)null));
					Nullable val = chronicleQuestPopView.Group;
					WanderingTrailsBGroup valueOrDefault = default;
					int num2;
					if (val.HasValue)
					{
						valueOrDefault = val.GetValueOrDefault();
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
					bool flag = (byte)num2 != 0;
					if (flag)
					{
						EChronicleQuestType questType = (EChronicleQuestType)valueOrDefault.QuestType;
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
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		GotoButton.SetLocalTextNew("HandBook_Prefab_BtnGo");
		GotoButton.SetRedDotVisible(bVisible: false);
		GotoButton.SetFunction((int _) =>
		{
			OnClickGoto();
		});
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
			RefreshNavigation();
			if (Conditions.IsShowOrShowing)
			{
				Conditions.RefreshStates();
			}
			if (State == EChronicleQuestState.Unlocked && Description.IsShowOrShowing)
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
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		RefreshNavigation();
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
		LguiUtil.Instance.SetLocalTextNew(LockedText, flag3 ? "WanderingTrails_Common_3" : "WanderingTrails_Common_2");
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

	private int RefreshNavigation()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Group;
		IReadOnlyList<WanderingTrailsBGroup> groupList;
		if (val.HasValue)
		{
			WanderingTrailsBGroup valueOrDefault = val.GetValueOrDefault();
			groupList = ChronicleModel.Instance.GetBranchGroupsInListOrder(valueOrDefault.ZoneId, valueOrDefault.QuestType);
		}
		else
		{
			IReadOnlyList<WanderingTrailsBGroup> readOnlyList = Array.Empty<WanderingTrailsBGroup>();
			groupList = readOnlyList;
		}
		GroupList = groupList;
		int num = -1;
		for (int i = 0; i < GroupList.Count; i++)
		{
			WanderingTrailsBGroup val2 = GroupList[i];
			int id = val2.Id;
			ref Nullable reference = ref Group;
			int? num2;
			if (!reference.HasValue)
			{
				num2 = null;
			}
			else
			{
				val2 = reference.GetValueOrDefault();
				num2 = val2.Id;
			}
			if (id == num2)
			{
				num = i;
				break;
			}
		}
		((ULGUIBehaviour)GetButton(10)).GetRootComponent().SetUIActive(num > 0);
		((ULGUIBehaviour)GetButton(11)).GetRootComponent().SetUIActive(num >= 0 && num < GroupList.Count - 1);
		return num;
	}

	private void SwitchQuest(int direction)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		int num = RefreshNavigation();
		int num2 = num + direction;
		if (num >= 0 && num2 >= 0 && num2 < GroupList.Count)
		{
			Group = GroupList[num2];
			RefreshGroup();
			PlayOrReplaySequence("Switch");
		}
	}
}
