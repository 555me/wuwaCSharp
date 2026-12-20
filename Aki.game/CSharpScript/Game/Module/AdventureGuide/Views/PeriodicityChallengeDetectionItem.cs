using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class PeriodicityChallengeDetectionItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PeriodicityChallengeDetectionItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PeriodicityChallengeDetectionItem periodicityChallengeDetectionItem = _003C_003E4__this;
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
						goto IL_0106;
					}
					periodicityChallengeDetectionItem.ShipTowerLastItem = new ShipTowerItem();
					val2 = periodicityChallengeDetectionItem.ShipTowerLastItem.CreateByActorAsync(((UActorComponent)periodicityChallengeDetectionItem.GetItem(16)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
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
				periodicityChallengeDetectionItem.WheelTowerInfoPanel = new WheelTowerInfoPanel();
				val2 = periodicityChallengeDetectionItem.WheelTowerInfoPanel.CreateByActorAsync(((UActorComponent)periodicityChallengeDetectionItem.GetItem(18)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_0106;
				IL_0106:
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

	private SoundAreaDetectionRecord? Data;

	private bool IsRequestingLockConditions;

	private EPeriodicityChallengeType Type;

	private GenericLayout<TowerItem, int>? TowerLayout;

	private GenericScrollViewNew<ShipTowerItem, int>? ShipTowerLayout;

	private ShipTowerItem? ShipTowerLastItem;

	private WheelTowerInfoPanel? WheelTowerInfoPanel;

	protected override void OnRegisterComponent()
	{
		int num = 21;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickTrackBtn));
		num++;
		span2[num] = (17, new Action(OnClickLockBtn));
		BtnBindInfo = list2;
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
		GetItem(4).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		((UUIItem)GetSprite(2)).SetUIActive(false);
		TowerLayout = new GenericLayout<TowerItem, int>((UUILayoutBase)(object)GetVerticalLayout(7), OnTowerLayoutUpdater);
		ShipTowerLayout = new GenericScrollViewNew<ShipTowerItem, int>(GetScrollViewWithScrollbar(13), OnShipTowerLayoutUpdater);
	}

	public void RefreshItem(SoundAreaDetectionRecord data)
	{
		Data = data;
		Type = (EPeriodicityChallengeType)Data.PeriodicityChallengeType;
		RefreshTitle();
		RefreshTraceBtn();
		RefreshSubItem();
	}

	private void RefreshTitle()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		SoundAreaDetectionRecord data = Data;
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(data.LeftBgTexture);
		SetTextureByPath(resourcePath, GetTexture(19));
		SetSpriteByPath(data.LeftBgSprite, GetSprite(0), setSize: false);
		SetSpriteByPath(data.RightBgSprite, GetSprite(1), setSize: false);
		if (AdventureGuideModel.Instance.IsWeeklyRogueType(Type))
		{
			WeeklyRogueData activityData = WeeklyRogueModel.Instance.ActivityData;
			object obj;
			if (activityData == null)
			{
				obj = null;
			}
			else
			{
				Nullable cycleConfig = activityData.GetCycleConfig();
				if (!cycleConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					RogueWeeklyCycle valueOrDefault = cycleConfig.GetValueOrDefault();
					obj = valueOrDefault.CycleName;
				}
			}
			if (obj == null)
			{
				obj = "";
			}
			string textStringId = (string)obj;
			LguiUtil.Instance.SetLocalTextNew(GetText(3), textStringId);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(3), data.Name);
		}
	}

	private void RefreshTraceBtn()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		bool flag = AdventureGuideModel.Instance.GetIsDetectionPreOpenByData(Data) || Data.IsLock == false;
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(flag);
		GetItem(6).SetUIActive(!flag);
	}

	private void RefreshSubItem()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		bool flag = AdventureGuideModel.Instance.IsTowerType(Type);
		bool flag2 = AdventureGuideModel.Instance.IsShipTowerType(Type);
		bool flag3 = AdventureGuideModel.Instance.IsWeeklyRogueType(Type);
		bool flag4 = AdventureGuideModel.Instance.IsWheelTowerType(Type);
		((ULGUIBehaviour)GetVerticalLayout(7)).RootUIComp.Get().SetUIActive(flag);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(13)).RootUIComp.Get().SetUIActive(flag2);
		ShipTowerLastItem.SetUiActive(flag2);
		GetItem(9).SetUIActive(flag3);
		WheelTowerInfoPanel?.SetUiActive(flag4);
		if (flag)
		{
			int num = AdventureDefine.periodicityChallengeTypeToTarget[Type];
			int[] difficultyAllAreaFirstFloor = TowerModel.Instance.GetDifficultyAllAreaFirstFloor(num);
			TowerLayout.RefreshByData(difficultyAllAreaFirstFloor);
			int maxDifficulty = TowerModel.Instance.GetMaxDifficulty();
			GetItem(4).SetUIActive(maxDifficulty == num);
		}
		else if (flag2)
		{
			List<int> list = new List<int>(AdventureGuideModel.Instance.GetShipTowerStateListByType(Type));
			if (Type == EPeriodicityChallengeType.ShipTowerNormal)
			{
				ShipTowerLastItem.SetUiActive(visibility: false);
			}
			else
			{
				int data = ((list.Count <= 0) ? 1 : list[list.Count - 1]);
				list.RemoveAt(list.Count - 1);
				ShipTowerLastItem.SetUiActive(visibility: true);
				ShipTowerLastItem.Refresh(data, isSelected: false, list.Count - 1);
			}
			ShipTowerLayout?.RefreshByData(list, () =>
			{
				List<ShipTowerItem> scrollItemList = ShipTowerLayout.GetScrollItemList();
				for (int num4 = scrollItemList.Count - 1; num4 >= 0; num4--)
				{
					scrollItemList[num4].GetRootItem().SetHierarchyIndex(0);
				}
				if (Type == EPeriodicityChallengeType.ShipTowerNormal)
				{
					scrollItemList[scrollItemList.Count - 1].SetNextItemClose();
				}
			});
			ShipTowerStageData? currentStage = ShipTowerModel.Instance.GetCurrentStage();
			if (currentStage != null && currentStage.BelongToSeason == 0)
			{
				GetItem(4).SetUIActive(Type == EPeriodicityChallengeType.ShipTowerNormal);
			}
			else
			{
				GetItem(4).SetUIActive(Type == EPeriodicityChallengeType.ShipTowerPeriodicity);
			}
		}
		else if (flag3)
		{
			Nullable cycleConfig = WeeklyRogueModel.Instance.ActivityData.GetCycleConfig();
			int score = WeeklyRogueModel.Instance.ActivityData.Score;
			UUIText? text = GetText(12);
			if (text != null)
			{
				text.SetText(score.ToString(), true);
			}
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text2 = GetText(20);
			RogueWeeklyCycle value = cycleConfig.Value;
			instance.SetLocalTextNew(text2, "PeriodicityChallengeItem_MaxScoreText", new _003C_003Ez__ReadOnlySingleElementList<object>(value.MaxScore.ToString()));
			UUIItem? item = GetItem(10);
			int num2 = score;
			value = cycleConfig.Value;
			item.SetUIActive(num2 < value.MaxScore);
			UUIItem? item2 = GetItem(11);
			int num3 = score;
			value = cycleConfig.Value;
			item2.SetUIActive(num3 >= value.MaxScore);
			GetItem(4).SetUIActive(false);
		}
		else if (flag4)
		{
			bool flag5 = Type == EPeriodicityChallengeType.WheelTowerEndless;
			WheelTowerInfoPanel?.Refresh(flag5);
			bool flag6 = WheelTowerModel.Instance.ActivityData.IsLevelUnlocked(endless: true);
			GetItem(4).SetUIActive((!flag5 && !flag6) || (flag5 & flag6));
		}
	}

	private TowerItem OnTowerLayoutUpdater()
	{
		return new TowerItem();
	}

	private ShipTowerItem OnShipTowerLayoutUpdater()
	{
		return new ShipTowerItem();
	}

	private void OnClickTrackBtn()
	{
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
			return;
		}
		if (Type == EPeriodicityChallengeType.WeeklyRogue)
		{
			if (OnlineModel.Instance.GetIsTeamModel())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_600064_Text");
				return;
			}
			WeeklyRogueData activityData = WeeklyRogueModel.Instance.ActivityData;
			if (activityData == null)
			{
				Log.Instance.Error((ELogModule)265, (ELogAuthor)5, "点击周常肉鸽追踪 活动数据为空", default(ReadOnlySpan<(string, object)>));
			}
			else if (!activityData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = activityData.GetUnFinishPreGuideQuestId();
				if (unFinishPreGuideQuestId > 0)
				{
					UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
				}
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.WeeklyRogueActivityView, EWeeklyRogueOpenWay.UI);
			}
			return;
		}
		if (AdventureGuideModel.Instance.IsWheelTowerType(Type))
		{
			if (OnlineModel.Instance.GetIsTeamModel())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_600064_Text");
				return;
			}
			bool endlessMode = Type == EPeriodicityChallengeType.WheelTowerEndless;
			WheelTowerModel.Instance.SetEndlessMode(endlessMode);
			UiManager.Instance.OpenView(EUiViewName.WheelTowerModeDetailView);
			return;
		}
		if (AdventureGuideModel.Instance.IsTowerType(Type))
		{
			if (OnlineModel.Instance.GetIsTeamModel())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_600064_Text");
				return;
			}
			if (Type == EPeriodicityChallengeType.TowerVariation)
			{
				UiManager.Instance.OpenView(EUiViewName.TowerVariationView, null, (bool isSuccess, int _) =>
				{
					if (isSuccess)
					{
						TowerModel.Instance.OpenReviewView();
					}
				});
				return;
			}
			int num = AdventureDefine.periodicityChallengeTypeToTarget[Type];
			UiManager.Instance.OpenView(EUiViewName.TowerNormalView, num, (bool isSuccess, int _) =>
			{
				if (isSuccess)
				{
					TowerModel.Instance.OpenReviewView();
				}
			});
			return;
		}
		if (AdventureGuideModel.Instance.IsShipTowerType(Type))
		{
			int[] shipTowerStateListByType = AdventureGuideModel.Instance.GetShipTowerStateListByType(Type);
			if (shipTowerStateListByType.Length != 0)
			{
				ShipTowerModel.Instance.OpenViewMain(new ShipTowerViewParams
				{
					StageId = shipTowerStateListByType[0]
				});
				return;
			}
		}
		if (Data.Type == ESoundAreaDataType.Dungeon)
		{
			HandleDungeonDetection();
		}
		else
		{
			HandleSilentAreaDetection();
		}
	}

	private void HandleDungeonDetection()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		DungeonDetectionRecord soundAreaDetectData = AdventureGuideModel.Instance.GetSoundAreaDetectData(Data.Id);
		InstanceDungeonEntranceConfig instance = InstanceDungeonEntranceConfig.Instance;
		DungeonDetection conf = soundAreaDetectData.Conf;
		Nullable config = instance.GetConfig(conf.DungeonId);
		AdventureGuideController instance2 = AdventureGuideController.Instance;
		InstanceDungeonEntrance value = config.Value;
		if (instance2.IsMarkUnlock(value.MarkId))
		{
			AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
			AdventureGuideController instance3 = AdventureGuideController.Instance;
			int[] array = new int[1];
			conf = soundAreaDetectData.Conf;
			array[0] = conf.DungeonId;
			instance3.RequestForDetection((DetectionType)1, array, Data.Id);
		}
	}

	private void HandleSilentAreaDetection()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		SilentAreaDetectionRecord silentAreaDetectData = AdventureGuideModel.Instance.GetSilentAreaDetectData(Data.Id);
		AdventureGuideController instance = AdventureGuideController.Instance;
		SilentAreaDetection conf = silentAreaDetectData.Conf;
		if (instance.IsMarkUnlock(conf.MarkId))
		{
			AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
			AdventureGuideController instance2 = AdventureGuideController.Instance;
			conf = silentAreaDetectData.Conf;
			instance2.RequestForDetection((DetectionType)2, conf.LevelPlayList(), Data.Id);
		}
	}

	private void OnClickLockBtn()
	{
		if (Data == null || IsRequestingLockConditions)
		{
			return;
		}
		SoundAreaDetectionRecord detectionData = Data;
		int conditionGroupId = detectionData.LockCon;
		IsRequestingLockConditions = true;
		AdventureGuideController.Instance.RequestDetectionConditionGroupState(conditionGroupId, (HashSet<int>? finishedConditionIds) =>
		{
			IsRequestingLockConditions = false;
			if (finishedConditionIds != null && !IsDestroyOrDestroying && IsUiActiveInHierarchy() && Data == detectionData && detectionData.LockCon == conditionGroupId)
			{
				OpenLockConditionView(conditionGroupId, finishedConditionIds);
			}
		});
	}

	private void OpenLockConditionView(int conditionGroupId, HashSet<int> finishedConditionIds)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		int[] groupConditionIds = ConditionConfig.Instance.GetGroupConditionIds(conditionGroupId);
		foreach (int num in groupConditionIds)
		{
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(num);
			int accessType = -1;
			Condition value = conditionConfig.Value;
			if (!StringUtils.IsEmpty(value.Description))
			{
				value = conditionConfig.Value;
				if (value.AccessId != 0)
				{
					GetWayConfig instance = GetWayConfig.Instance;
					value = conditionConfig.Value;
					AccessPath value2 = instance.GetConfigById(value.AccessId).Value;
					accessType = value2.SkipName;
				}
				ActivityConditionData activityConditionData = new ActivityConditionData
				{
					ConditionId = num
				};
				value = conditionConfig.Value;
				activityConditionData.ConditionTextId = value.Description;
				activityConditionData.IsFinished = finishedConditionIds.Contains(num);
				value = conditionConfig.Value;
				activityConditionData.AccessId = value.AccessId;
				activityConditionData.AccessType = accessType;
				ActivityConditionData item = activityConditionData;
				list.Add(item);
			}
		}
		ConditionGroupData param = new ConditionGroupData(conditionGroupId, list, null);
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, param);
	}
}
