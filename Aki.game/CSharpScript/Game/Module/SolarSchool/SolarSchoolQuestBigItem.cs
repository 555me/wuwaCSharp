using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.ActivityCondition;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestBigItem : SolarSchoolQuestNodeItemBase
{
	private class EComponents
	{
		public const int BtnRoot = 0;

		public const int PnlUnLock = 1;

		public const int TexUnlock = 2;

		public const int TexIconInfluence = 3;

		public const int TexRole = 4;

		public const int TexIconInfluenceSmall = 5;

		public const int PnlLock = 6;

		public const int TxtTitle = 7;

		public const int SprProgress = 8;

		public const int TxtProgress = 9;

		public const int SprProgressDone = 10;

		public const int TexProgressUnfinished = 11;

		public const int SprTagBg = 12;

		public const int TxtTag = 13;

		public const int TxtDate = 14;

		public const int ItemRedPoint = 15;

		public const int PnlTag = 16;

		public const int PnlProgress = 17;

		public const int PnlSolarSchoolGift = 18;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayUnlockAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestBigItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestBigItem solarSchoolQuestBigItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolQuestBigItem.GetItem(1).SetUIActive(true);
					solarSchoolQuestBigItem.GetItem(6).SetUIActive(false);
					UniTask val = solarSchoolQuestBigItem.PlayNodeSequenceAsync("Unlock");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUnlockAsync_003Ed__4>(ref val2, ref this);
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
				solarSchoolQuestBigItem.CompleteUnlock();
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

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnRootClick));
		BtnBindInfo = list2;
	}

	protected override void OnRefreshNode(SolarSchoolQuest quest, SolarSchoolSingleQuestData questData)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ShouldShowUnlocked(questData);
		bool progressRewarded = questData.ProgressRewarded;
		if (questData.IsExpired)
		{
			SnapNodeSequence("Gray");
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		RefreshIcon(quest, progressRewarded, questData.IsExpired);
		RefreshText(quest);
		UUIText? text = GetText(14);
		string dateStr = GetDateStr(quest.EndDayIndex, questData.IsExpired);
		if (text != null)
		{
			text.SetText(dateStr, true);
		}
		RefreshProgress(questData);
		RefreshGift(questData);
	}

	protected override UUIItem? GetQuestRedDotItem()
	{
		return GetItem(15);
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockAsync_003Ed__4))]
	public override UniTask PlayUnlockAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshIcon(SolarSchoolQuest quest, bool isFinished, bool isExpired)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		bool flag = quest.ShowType == 3;
		ESolarSchoolInfluence influence = (ESolarSchoolInfluence)quest.Influence;
		bool flag2 = influence != ESolarSchoolInfluence.None;
		UUITexture texture = GetTexture(3);
		UUITexture texture2 = GetTexture(4);
		Nullable val = (flag2 ? SolarSchoolConfig.Instance.GetInfluence(influence) : ((Nullable)null));
		flag2 = val.HasValue;
		object obj;
		SolarSchoolInfluence val2;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			val2 = val.GetValueOrDefault();
			obj = val2.Icon;
		}
		if (obj == null)
		{
			obj = null;
		}
		string path = (string)obj;
		if (flag)
		{
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
			UUITexture? texture3 = GetTexture(5);
			if (texture3 != null)
			{
				((UUIItem)texture3).SetUIActive(false);
			}
			TrySetTextureByPath(path, texture);
			return;
		}
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		TrySetTextureByPath(path, GetTexture(5));
		string path2;
		if (isExpired)
		{
			path2 = quest.RoleExpireIcon;
		}
		else
		{
			path2 = (isFinished ? quest.RoleFinishIcon : quest.RoleIcon);
		}
		TrySetTextureByPath(path2, texture2);
		if (flag2)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(13);
			val2 = val.Value;
			instance.SetLocalTextNew(text, val2.Desc);
		}
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
	}

	private void RefreshText(SolarSchoolQuest quest)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(7), quest.Name);
	}

	private bool ShouldShowUnlocked(SolarSchoolSingleQuestData questData)
	{
		if (!questData.IsExpired)
		{
			if (questData.IsUnlocked)
			{
				return !PendingUnlock;
			}
			return false;
		}
		return true;
	}

	private void RefreshProgress(SolarSchoolSingleQuestData questData)
	{
		bool uIActive = ShouldShowUnlocked(questData);
		bool isExpired = questData.IsExpired;
		bool progressRewarded = questData.ProgressRewarded;
		bool inShowTime = questData.InShowTime;
		int rewardProgress = questData.GetRewardProgress();
		int targetProgress = questData.GetTargetProgress();
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUISprite? sprite = GetSprite(10);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(progressRewarded);
		}
		UUITexture? texture = GetTexture(11);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!progressRewarded & isExpired);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(9), "SolarSchool_QuestTree_Check", new int[2] { rewardProgress, targetProgress });
		UUIText? text = GetText(9);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(inShowTime);
		}
	}

	private void RefreshGift(SolarSchoolSingleQuestData questData)
	{
		bool uIActive = questData.CanClaimProgressReward();
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void OnBtnRootClick()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolSingleQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData.GetQuestData(QuestId);
		if (questData == null)
		{
			return;
		}
		bool isUnlocked = questData.IsUnlocked;
		bool inShowTime = questData.InShowTime;
		bool isExpired = questData.IsExpired;
		if (!inShowTime && !isExpired)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_QuestTree_NotStart");
		}
		else if (isExpired)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_QuestTree_Completed");
		}
		else if (!isUnlocked)
		{
			Nullable conditionGroupConfig = ActivityConditionConfig.Instance.GetConditionGroupConfig(questData.UnlockConditionGroupId);
			if (conditionGroupConfig.HasValue)
			{
				ScrollingTipsController instance = ScrollingTipsController.Instance;
				ActivityConditionGroup value = conditionGroupConfig.Value;
				instance.ShowTipsByTextId(value.HintText);
			}
		}
		else
		{
			NotifyClick();
		}
	}
}
