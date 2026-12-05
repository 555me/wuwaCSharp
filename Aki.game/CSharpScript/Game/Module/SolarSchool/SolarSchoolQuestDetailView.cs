using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestDetailView : UiViewBase
{
	private class EComponents
	{
		public const int Caption = 0;

		public const int SpineItem = 1;

		public const int TxtName = 2;

		public const int QuestScroll = 3;

		public const int QuestItem = 4;

		public const int PanelItemReward = 5;

		public const int ItemRewardGrid = 6;

		public const int TxtItemName = 7;

		public const int TxtProgressName = 8;

		public const int TxtProgressDoing = 9;

		public const int PanelProgressDone = 10;

		public const int TexProgressRewardIcon = 11;

		public const int TxtProgressCount = 12;

		public const int BarProgress = 13;

		public const int BtnItemRewardGet = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestDetailView solarSchoolQuestDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0173;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022f;
				}
				if (solarSchoolQuestDetailView.OpenParam is SolarSchoolQuestDetailViewParam solarSchoolQuestDetailViewParam)
				{
					solarSchoolQuestDetailView.QuestId = solarSchoolQuestDetailViewParam.QuestId;
					solarSchoolQuestDetailView.Caption = new SolarSchoolCaptionItem();
					solarSchoolQuestDetailView.SpineItem = new SolarSchoolCharacterSpineItem();
					solarSchoolQuestDetailView.SpineItem.EnablePortraitTransform();
					solarSchoolQuestDetailView.RewardItemGrid = new SolarSchoolQuestRewardItemGrid();
					solarSchoolQuestDetailView.GetBtn = new SolarSchoolBtnItem();
					UniTask val3 = UniTask.WhenAll(new UniTask[4]
					{
						solarSchoolQuestDetailView.Caption.CreateThenShowByActorAsync(((UActorComponent)solarSchoolQuestDetailView.GetItem(0)).GetOwner()),
						solarSchoolQuestDetailView.SpineItem.CreateByActorAsync(((UActorComponent)solarSchoolQuestDetailView.GetItem(1)).GetOwner()),
						solarSchoolQuestDetailView.RewardItemGrid.CreateThenShowByActorAsync(((UActorComponent)solarSchoolQuestDetailView.GetItem(6)).GetOwner()),
						solarSchoolQuestDetailView.GetBtn.CreateThenShowByActorAsync(((UActorComponent)solarSchoolQuestDetailView.GetItem(14)).GetOwner())
					});
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0173;
				}
				Log.Instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool] 任务详情界面打开参数缺失或类型错误", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_022f:
				val2.GetResult();
				solarSchoolQuestDetailView.GetBtn.SetClickCallback(solarSchoolQuestDetailView.OnBtnGetClick);
				solarSchoolQuestDetailView.Caption.SetNavCallbacks(null, solarSchoolQuestDetailView.CloseSelf);
				solarSchoolQuestDetailView.Caption.SetCloseVisible(visible: true);
				solarSchoolQuestDetailView.Caption.SetOverviewVisible(visible: true);
				solarSchoolQuestDetailView.Caption.SetBackpackVisible(visible: true);
				goto end_IL_000e;
				IL_0173:
				val.GetResult();
				Nullable quest = SolarSchoolConfig.Instance.GetQuest(solarSchoolQuestDetailView.QuestId);
				SolarSchoolConfig instance = SolarSchoolConfig.Instance;
				SolarSchoolQuest value = quest.Value;
				Nullable roleSpine = instance.GetRoleSpine(value.RoleSpineId);
				if (quest.HasValue && roleSpine.HasValue)
				{
					SolarSchoolCharacterSpineItem? spineItem = solarSchoolQuestDetailView.SpineItem;
					SolarSchoolRoleSpine value2 = roleSpine.Value;
					val2 = spineItem.ShowByRoleSpineAsync(value2.Id).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
						return;
					}
					goto IL_022f;
				}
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

	private SolarSchoolCaptionItem? Caption;

	private SolarSchoolCharacterSpineItem? SpineItem;

	private SolarSchoolQuestRewardItemGrid? RewardItemGrid;

	private SolarSchoolBtnItem? GetBtn;

	private GenericScrollViewNew<SolarSchoolQuestItem, SolarSchoolQuestItemData>? QuestScroll;

	private int QuestId;

	public SolarSchoolQuestDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		Func<SolarSchoolQuestItem> gridProxyCreateFunction = CreateQuestItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		QuestScroll = new GenericScrollViewNew<SolarSchoolQuestItem, SolarSchoolQuestItemData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		MarkQuestUnlockRedDot();
	}

	protected override void OnBeforeShow()
	{
		RefreshAll();
	}

	private SolarSchoolQuestItem CreateQuestItem()
	{
		return new SolarSchoolQuestItem
		{
			JumpCallback = OnRewardJump,
			HelpCallback = OnRewardHelp
		};
	}

	private void RefreshAll()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (QuestId == 0)
		{
			return;
		}
		Nullable quest = SolarSchoolConfig.Instance.GetQuest(QuestId);
		SolarSchoolConfig instance = SolarSchoolConfig.Instance;
		SolarSchoolQuest value = quest.Value;
		Nullable roleSpine = instance.GetRoleSpine(value.RoleSpineId);
		if (quest.HasValue && roleSpine.HasValue)
		{
			SolarSchoolConfig instance2 = SolarSchoolConfig.Instance;
			SolarSchoolRoleSpine value2 = roleSpine.Value;
			Nullable role = instance2.GetRole(value2.RoleId);
			if (role.HasValue)
			{
				LguiUtil instance3 = LguiUtil.Instance;
				UUIText? text = GetText(2);
				SolarSchoolRole value3 = role.Value;
				instance3.TrySetLocalTextNew(text, value3.Name);
				RefreshQuestScroll(quest.Value);
				RefreshBottom(quest.Value);
			}
		}
	}

	private void MarkQuestUnlockRedDot()
	{
		SolarSchoolGamePlayModel.Instance.QuestData.GetQuestData(QuestId)?.MarkQuestUnlockRedDot();
	}

	private void RefreshQuestScroll(SolarSchoolQuest quest)
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		SolarSchoolSingleQuestData questData = instance.QuestData.GetQuestData(QuestId);
		bool allowJump = instance.CanPlayerFreeChoose() && instance.InstanceType == ESolarSchoolInstanceType.Normal;
		List<SolarSchoolQuestItemData> list = new List<SolarSchoolQuestItemData>();
		int[] questRewardListArray = quest.GetQuestRewardListArray();
		foreach (int num in questRewardListArray)
		{
			if (SolarSchoolConfig.Instance.GetQuestReward(num).HasValue)
			{
				list.Add(new SolarSchoolQuestItemData
				{
					QuestId = QuestId,
					RewardId = num,
					AllowJump = allowJump
				});
			}
		}
		List<SolarSchoolQuestItemData> data = NoLinq.PartitionToList<SolarSchoolQuestItemData>((IEnumerable<SolarSchoolQuestItemData>)list, (Func<SolarSchoolQuestItemData, bool>)((SolarSchoolQuestItemData item) => questData?.IsRewardFinished(item.RewardId) ?? false));
		QuestScroll?.RefreshByData(data, null, playGridAnim: true);
	}

	private void RefreshBottom(SolarSchoolQuest quest)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolSingleQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData.GetQuestData(QuestId);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(quest.RewardItem > 0);
		}
		if (quest.RewardItem > 0 && questData != null)
		{
			int showItemId = quest.ShowItemId;
			RewardItemGrid?.Refresh(showItemId, 0);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(7);
			Nullable item2 = SolarSchoolConfig.Instance.GetItem(showItemId);
			object textStringId;
			if (!item2.HasValue)
			{
				textStringId = null;
			}
			else
			{
				SolarSchoolItem valueOrDefault = item2.GetValueOrDefault();
				textStringId = valueOrDefault.Name;
			}
			instance.SetLocalTextNew(text, (string?)textStringId);
			int rewardProgress = questData.GetRewardProgress();
			int targetProgress = questData.GetTargetProgress();
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "SolarSchool_QuestTree_Main", new _003C_003Ez__ReadOnlySingleElementList<object>(targetProgress));
			LguiUtil.Instance.SetLocalTextNew(GetText(12), "SolarSchool_QuestTree_Check", new int[2] { rewardProgress, targetProgress });
			ApplyBarFill(rewardProgress, targetProgress);
			bool progressRewarded = questData.ProgressRewarded;
			bool flag = questData.CanClaimProgressReward();
			UUIText? text2 = GetText(9);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(!flag && !progressRewarded);
			}
			GetBtn?.SetUiActive(flag);
			UUIItem? item3 = GetItem(10);
			if (item3 != null)
			{
				item3.SetUIActive(progressRewarded);
			}
		}
	}

	private void ApplyBarFill(int current, int target)
	{
		double value = ((target <= 0) ? 0.0 : ((double)current / (double)target));
		UUISprite? sprite = GetSprite(13);
		if (sprite != null)
		{
			sprite.SetFillAmount((float)Math.Clamp(value, 0.0, 1.0));
		}
	}

	private void OnBtnGetClick()
	{
		if (SolarSchoolGamePlayModel.Instance.QuestData.TryClaimProgressReward(QuestId))
		{
			RefreshAll();
		}
	}

	private void OnRewardJump(int rewardId)
	{
		List<SolarSchoolJumpAccessInfo> list = SolarSchoolUtils.CollectQuestRewardJumps(rewardId);
		if (list.Count != 0)
		{
			SolarSchoolUtils.ShowJumpAccessPopup(list, OnJumpAccessSelected);
		}
	}

	private void OnJumpAccessSelected(SolarSchoolJumpAccessInfo info)
	{
		CloseSelf();
		SolarSchoolModel.Instance.CloseSettingView();
		SolarSchoolUtils.RunQuestRewardJump(info);
	}

	private void OnRewardHelp(int rewardId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable questReward = SolarSchoolConfig.Instance.GetQuestReward(rewardId);
		object obj;
		if (!questReward.HasValue)
		{
			obj = null;
		}
		else
		{
			SolarSchoolQuestReward valueOrDefault = questReward.GetValueOrDefault();
			obj = valueOrDefault.TxtHelpInfo;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(text);
		}
	}
}
