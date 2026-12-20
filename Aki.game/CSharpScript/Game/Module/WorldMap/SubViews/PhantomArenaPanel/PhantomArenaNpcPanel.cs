using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.PhantomArena;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.PhantomArenaPanel;

public class PhantomArenaNpcPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int PhantomArenaNpcPanel = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaNpcPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaNpcPanel phantomArenaNpcPanel = _003C_003E4__this;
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
						goto IL_00e8;
					}
					phantomArenaNpcPanel.RewardsView = new RewardItemBar();
					val2 = phantomArenaNpcPanel.RewardsView.CreateThenShowByActorAsync(((UActorComponent)phantomArenaNpcPanel.GetItem(8)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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
				val2 = ((WorldMapSecondaryUiLayoutA)phantomArenaNpcPanel).OnBeforeStartAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_00e8;
				IL_00e8:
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

	private int ChallengeId;

	private RewardItemBar? RewardsView;

	private bool IsNeedGuideQuest;

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		base.SetupWorldMapSecondaryUiLayout();
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIItem? item3 = GetItem(32);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		if (param.Length == 0 || !(param[0] is PhantomArenaNpcMarkItem phantomArenaNpcMarkItem))
		{
			return;
		}
		LayoutContext.MarkItem = phantomArenaNpcMarkItem;
		Nullable val = PhantomArenaConfig.Instance?.GetPhantomBattleChallengeByMarkId(phantomArenaNpcMarkItem.MarkId);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)272, (ELogAuthor)88, "获取挑战信息失败", new ReadOnlySpan<(string, object)>(("MarkId", (object)phantomArenaNpcMarkItem.MarkId)));
			return;
		}
		PhantomBattleChallenge value = val.Value;
		ChallengeId = value.Id;
		PhantomArenaModel instance = PhantomArenaModel.Instance;
		bool? flag;
		if (instance == null)
		{
			flag = null;
		}
		else
		{
			PhantomBattleChallengeInfo? permanentChallengeData = instance.GetPermanentChallengeData(ChallengeId);
			flag = ((permanentChallengeData != null) ? new bool?(permanentChallengeData.IsUncover) : ((bool?)null));
		}
		bool flag2 = flag ?? true;
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? title = LayoutContext.Title;
		string textStringId;
		MapMark value2;
		if (!flag2)
		{
			textStringId = EPhantomArenaTextId.TextMysteryNpcName.ToString();
		}
		else
		{
			value2 = phantomArenaNpcMarkItem.MarkConfig.Value;
			textStringId = value2.MarkTitle;
		}
		instance2.TrySetLocalTextNew(title, textStringId);
		WorldMapSecondaryUiLayoutHelper.UpdateIcon(LayoutContext);
		UpdateTopRightIconActive();
		WorldMapSecondaryUiLayoutHelper.UpdateAreaAndIconByConfigOrDynamicConfigMarkItem(LayoutContext);
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? descriptionText = LayoutContext.DescriptionText;
		string textStringId2;
		if (!flag2)
		{
			textStringId2 = EPhantomArenaTextId.TextMysteryNpcDesc.ToString();
		}
		else
		{
			value2 = phantomArenaNpcMarkItem.MarkConfig.Value;
			textStringId2 = value2.MarkDesc;
		}
		instance3.TrySetLocalTextNew(descriptionText, textStringId2);
		List<TItem> permanentRewardListByChallengeId = PhantomArenaModel.Instance.GetPermanentRewardListByChallengeId(ChallengeId);
		bool flag3 = PhantomArenaModel.Instance.GetPermanentChallengeStateById(ChallengeId) == EChallengeState.Finish;
		RewardsView?.RebuildRewardsByData(permanentRewardListByChallengeId);
		RewardsView?.SetTitleNewTxt((flag3 ? EPhantomArenaTextId.TextReChallengeRewardTitle : EPhantomArenaTextId.TextFirstPassRewardTitle).ToString());
		WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
		UpdateCondition(val.Value);
	}

	private void UpdateCondition(PhantomBattleChallenge config)
	{
		if (config.MapId == 1)
		{
			LayoutContext?.SetConfirmBtnActive(active: true);
			string text = TextConfig.Instance?.GetTextContentIdById("TeleportFastMove");
			bool flag = PhantomArenaModel.Instance.GetPermanentChallengeStateById(ChallengeId) == EChallengeState.Finish;
			IsNeedGuideQuest = GetUnFinishPreGuideQuestId() > 0 && !flag;
			LayoutContext?.SetConfirmBtnText(IsNeedGuideQuest ? EPhantomArenaTextId.TextGotoQuest.ToString() : text);
			MapTipsActivateTipPanel?.SetUiActive(IsNeedGuideQuest);
			if (IsNeedGuideQuest)
			{
				MapTipsActivateTipPanel?.SetActivatedTip(EPhantomArenaTextId.TextGuideQuestTip.ToString(), false);
			}
			return;
		}
		int[] array = ConditionConfig.Instance?.GetGroupConditionIds(config.OpenConditionGroupId);
		if (array == null)
		{
			Log.Instance.Error((ELogModule)272, (ELogAuthor)88, "获取条件组失败", new ReadOnlySpan<(string, object)>(("OpenConditionGroupId", (object)config.OpenConditionGroupId)));
			return;
		}
		string firstUnFinishCondition = GetFirstUnFinishCondition(array);
		EChallengeState permanentChallengeStateById = PhantomArenaModel.Instance.GetPermanentChallengeStateById(ChallengeId);
		if (!string.IsNullOrEmpty(firstUnFinishCondition) && permanentChallengeStateById == EChallengeState.Lock)
		{
			LayoutContext?.SetConfirmBtnActive(active: false);
			MapTipsActivateTipPanel?.SetUiActive(visibility: true);
			MapTipsActivateTipPanel?.SetActivatedTip(firstUnFinishCondition, false);
		}
		else
		{
			LayoutContext?.SetConfirmBtnActive(active: true);
			MapTipsActivateTipPanel?.SetUiActive(visibility: false);
		}
	}

	private string? GetFirstUnFinishCondition(int[] conditionIdList)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleChallengeInfo val = PhantomArenaModel.Instance?.GetPermanentChallengeData(ChallengeId);
		foreach (int num in conditionIdList)
		{
			if (val == null || !val.FinishConditions.Contains(num))
			{
				Nullable val2 = ConditionConfig.Instance?.GetConditionConfig(num);
				if (!val2.HasValue)
				{
					return null;
				}
				Condition valueOrDefault = val2.GetValueOrDefault();
				return valueOrDefault.Description;
			}
		}
		return null;
	}

	protected override void OnConfirmBtnClick(int index)
	{
		if (IsNeedGuideQuest)
		{
			int unFinishPreGuideQuestId = GetUnFinishPreGuideQuestId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
		}
		else
		{
			PhantomArenaBattleController.TryTeleportChallenge(ChallengeId, OnTeleport);
		}
	}

	private void OnTeleport()
	{
		UiManager.Instance.ResetToBattleView();
	}

	public int GetUnFinishPreGuideQuestId()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		Nullable val = PhantomArenaConfig.Instance?.GetPhantomBattleChallenge(ChallengeId);
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			PhantomBattleChallenge valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.GetPreGuideQuestArray();
		}
		int[] array = (int[])obj;
		if (array == null || array.Length == 0)
		{
			return 0;
		}
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			if ((int)QuestNewModel.Instance.GetQuestState(array[i]) < 3)
			{
				return array[i];
			}
		}
		return 0;
	}
}
