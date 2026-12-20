using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.RoleDevelop;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class NewSoundDetectItem : GridProxyAbstract<NewSoundDetectItemData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewSoundDetectItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewSoundDetectItem newSoundDetectItem = _003C_003E4__this;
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
						goto IL_0293;
					}
					newSoundDetectItem.ConfirmButton = new ButtonItem();
					val2 = newSoundDetectItem.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)newSoundDetectItem.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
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
				newSoundDetectItem.ConfirmButton.SetFunction(newSoundDetectItem.OnTrackClick);
				newSoundDetectItem.LevelSequencePlay = new LevelSequencePlayer(newSoundDetectItem.RootItem);
				newSoundDetectItem.RewardScroll = new GenericScrollViewNew<NewSoundDetectRewardItem, INewSoundDetectRewardItemData>(newSoundDetectItem.GetScrollViewWithScrollbar(0), newSoundDetectItem.OnRewardLayoutUpdater);
				newSoundDetectItem.NewSoundLordItem = new NewSoundLordItem();
				newSoundDetectItem.NewSoundNormalItem = new NewSoundNormalItem();
				newSoundDetectItem.NewSoundTeachItem = new NewSoundTeachItem();
				newSoundDetectItem.NewSoundTowerItem = new NewSoundTowerItem();
				newSoundDetectItem.NewSoundWeeklyRogueItem = new NewSoundWeeklyRogueItem();
				newSoundDetectItem.NewSoundVisionItem = new NewSoundVisionItem();
				newSoundDetectItem.NewSoundNoSoundAreaItem = new NewSoundNoSoundAreaItem();
				newSoundDetectItem.ItemRoleBadge = new RoleDevelopItemRoleBadge();
				val2 = UniTask.WhenAll(new UniTask[8]
				{
					newSoundDetectItem.NewSoundLordItem.CreateByActorAsync(((UActorComponent)newSoundDetectItem.GetItem(2)).GetOwner()),
					newSoundDetectItem.NewSoundNormalItem.CreateByActorAsync(((UActorComponent)newSoundDetectItem.GetItem(5)).GetOwner()),
					newSoundDetectItem.NewSoundTeachItem.CreateByActorAsync(((UActorComponent)newSoundDetectItem.GetItem(4)).GetOwner()),
					newSoundDetectItem.NewSoundTowerItem.CreateByActorAsync(((UActorComponent)newSoundDetectItem.GetItem(3)).GetOwner()),
					newSoundDetectItem.NewSoundWeeklyRogueItem.CreateByActorAsync(((UActorComponent)newSoundDetectItem.GetItem(10)).GetOwner()),
					newSoundDetectItem.NewSoundVisionItem.CreateByActorAsync(((UActorComponent)newSoundDetectItem.GetItem(13)).GetOwner()),
					newSoundDetectItem.NewSoundNoSoundAreaItem.CreateByActorAsync(((UActorComponent)newSoundDetectItem.GetItem(14)).GetOwner()),
					newSoundDetectItem.ItemRoleBadge.CreateByActorAsync(((UActorComponent)newSoundDetectItem.GetItem(15)).GetOwner())
				});
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_0293;
				IL_0293:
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

	private GenericScrollViewNew<NewSoundDetectRewardItem, INewSoundDetectRewardItemData>? RewardScroll;

	private SoundAreaDetectionRecord? Data;

	private bool IsRequestingLockConditions;

	private ButtonItem? ConfirmButton;

	private INewSoundItem? LeftItem;

	private NewSoundLordItem? NewSoundLordItem;

	private NewSoundNormalItem? NewSoundNormalItem;

	private NewSoundTeachItem? NewSoundTeachItem;

	private NewSoundTowerItem? NewSoundTowerItem;

	private NewSoundWeeklyRogueItem? NewSoundWeeklyRogueItem;

	private NewSoundVisionItem? NewSoundVisionItem;

	private NewSoundNoSoundAreaItem? NewSoundNoSoundAreaItem;

	private LevelSequencePlayer? LevelSequencePlay;

	private RoleDevelopItemRoleBadge? ItemRoleBadge;

	private const int FocusSearchMaxDepth = 16;

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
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
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action(OnClickLockBtn));
		num++;
		span2[num] = (16, new Action(OnMapClick));
		num++;
		span2[num] = (17, new Action(OnMapClick));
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

	public void SyncStart()
	{
		ConfirmButton = new ButtonItem();
		ConfirmButton.CreateThenShowByActor(((UActorComponent)GetItem(1)).GetOwner());
		ConfirmButton.SetFunction(OnTrackClick);
		LevelSequencePlay = new LevelSequencePlayer(RootItem);
		RewardScroll = new GenericScrollViewNew<NewSoundDetectRewardItem, INewSoundDetectRewardItemData>(GetScrollViewWithScrollbar(0), OnRewardLayoutUpdater);
		NewSoundLordItem = new NewSoundLordItem();
		NewSoundNormalItem = new NewSoundNormalItem();
		NewSoundTeachItem = new NewSoundTeachItem();
		NewSoundTowerItem = new NewSoundTowerItem();
		NewSoundWeeklyRogueItem = new NewSoundWeeklyRogueItem();
		NewSoundVisionItem = new NewSoundVisionItem();
		NewSoundNoSoundAreaItem = new NewSoundNoSoundAreaItem();
		ItemRoleBadge = new RoleDevelopItemRoleBadge();
		NewSoundLordItem.CreateByActor(((UActorComponent)GetItem(2)).GetOwner());
		NewSoundNormalItem.CreateByActor(((UActorComponent)GetItem(5)).GetOwner());
		NewSoundTeachItem.CreateByActor(((UActorComponent)GetItem(4)).GetOwner());
		NewSoundTowerItem.CreateByActor(((UActorComponent)GetItem(3)).GetOwner());
		NewSoundWeeklyRogueItem.CreateByActor(((UActorComponent)GetItem(10)).GetOwner());
		NewSoundVisionItem.CreateByActor(((UActorComponent)GetItem(13)).GetOwner());
		NewSoundNoSoundAreaItem.CreateByActor(((UActorComponent)GetItem(14)).GetOwner());
		ItemRoleBadge.CreateByActor(((UActorComponent)GetItem(15)).GetOwner());
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<int>(EEventName.NewSoundAreaRefreshReward, NewSoundAreaRefreshReward);
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
		EventSystem.Instance.Add(EEventName.UpdateNavigationListener, (Action)OnNavigationFocusChange);
		EventSystem.Instance.Add(EEventName.ResetNavigationListener, (Action)OnNavigationFocusChange);
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		if (Data != null && IsUiActiveInHierarchy())
		{
			RefreshButtonState();
		}
	}

	private void OnNavigationFocusChange()
	{
		if (Data != null && IsUiActiveInHierarchy())
		{
			RefreshButtonState();
		}
	}

	private void RefreshButtonState()
	{
		bool flag = AdventureGuideModel.Instance.GetIsDetectionPreOpenByData(Data) || Data.IsLock == false;
		ConfirmButton?.SetUiActive(flag);
		ConfirmButton?.SetLocalTextNew(GetConfirmButtonTextId());
		RefreshMapButtonState();
		if (Data.Secondary == 63 || Data.Secondary == 64 || Data.Secondary == 61)
		{
			GetItem(6).SetUIActive(false);
			GetItem(11).SetUIActive(!flag);
		}
		else
		{
			GetItem(6).SetUIActive(!flag);
			GetItem(11).SetUIActive(false);
		}
	}

	private bool IsNavigationFocusOnSelf()
	{
		AActor rootActor = GetRootActor();
		if (rootActor == null || !((UnrealObject)rootActor).IsValid())
		{
			return false;
		}
		TsUiNavigationBehaviorListener? currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		AActor val = ((currentNavigationFocusListener != null) ? ((UActorComponent)currentNavigationFocusListener).GetOwner() : null);
		int num = 0;
		while (val != null && num < 16)
		{
			if (val == rootActor)
			{
				return true;
			}
			val = val.GetAttachParentActor();
			num++;
		}
		return false;
	}

	private void RefreshMapButtonState()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ShouldShowMapButton();
		UUIButtonComponent? button = GetButton(16);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag && !Info.Instance.IsInGamepad());
			}
		}
		UUIButtonComponent? button2 = GetButton(17);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(flag && Info.Instance.IsInGamepad() && IsNavigationFocusOnSelf());
			}
		}
	}

	private NewSoundDetectRewardItem OnRewardLayoutUpdater()
	{
		return new NewSoundDetectRewardItem();
	}

	private void TryPlayTrackSequence(NewSoundDetectItemData data)
	{
		List<int>? tracingList = data.TracingList;
		if (tracingList != null && tracingList.Contains(data.DetectRecordData.Id))
		{
			LevelSequencePlay?.PlayLevelSequenceByName("Track");
		}
	}

	public void TryPlayJumpToGridSquence(NewSoundDetectItemData data)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		if (data.DetectRecordData.Id != data.JumpToGridId)
		{
			LevelSequencePlay.StopSequenceByKey("Position", needEvent: false, toLastFrame: true);
			return;
		}
		LevelSequencePlay.PlayOrReplaySequenceByName("Position");
		UUIItem? rootItem = RootItem;
		AActor obj = ((rootItem != null) ? ((UActorComponent)rootItem).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		object obj3;
		if (obj2 == null)
		{
			obj3 = null;
		}
		else
		{
			ALevelSequenceActor sequencePlayerByKey = ((AUIBaseActor)obj2).GetSequencePlayerByKey("Position");
			obj3 = ((sequencePlayerByKey != null) ? sequencePlayerByKey.SequencePlayer : null);
		}
		ULevelSequencePlayer val = (ULevelSequencePlayer)obj3;
		if (val == null)
		{
			return;
		}
		if (!data.JumpToGridSquenceStartTimeSecond.HasValue || data.JumpToGridSquenceStartTimeSecond.Value == 0.0)
		{
			data.JumpToGridSquenceStartTimeSecond = Time.Instance.SystemNowSeconds;
		}
		double value = data.JumpToGridSquenceStartTimeSecond.Value;
		double num = Time.Instance.SystemNowSeconds - value;
		FQualifiedFrameTime duration = ((UMovieSceneSequencePlayer)val).GetDuration();
		float num2 = (float)duration.Time.FrameNumber.Value + duration.Time.SubFrame;
		if (!(num2 < 1f))
		{
			float num3 = (float)duration.Rate.Denominator / (float)duration.Rate.Numerator;
			float num4 = num2 * num3;
			if (num > (double)num4)
			{
				LevelSequencePlay.StopSequenceByKey("Position", needEvent: false, toLastFrame: true);
				data.JumpToGridId = 0;
			}
			else
			{
				((UMovieSceneSequencePlayer)val).JumpToSeconds((float)num);
			}
		}
	}

	public override void Refresh(NewSoundDetectItemData sourceData, bool isSelected, int gridIndex)
	{
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		SoundAreaDetectionRecord soundAreaDetectionRecord = (Data = sourceData.DetectRecordData);
		(LeftItem as UiPanelBase)?.SetUiActive(visibility: false);
		EDungeonType secondary = (EDungeonType)soundAreaDetectionRecord.Secondary;
		switch (secondary)
		{
		case EDungeonType.LordGym:
			NewSoundLordItem?.SetUiActive(visibility: true);
			LeftItem = NewSoundLordItem;
			break;
		case EDungeonType.Tower:
		case EDungeonType.ShipTower:
			NewSoundTowerItem?.SetUiActive(visibility: true);
			LeftItem = NewSoundTowerItem;
			break;
		case EDungeonType.Tutorial:
			NewSoundTeachItem?.SetUiActive(visibility: true);
			LeftItem = NewSoundTeachItem;
			break;
		case EDungeonType.WeeklyRogue:
			NewSoundWeeklyRogueItem?.SetUiActive(visibility: true);
			LeftItem = NewSoundWeeklyRogueItem;
			break;
		case EDungeonType.Weekly:
		case EDungeonType.Boss:
			NewSoundVisionItem?.SetUiActive(visibility: true);
			LeftItem = NewSoundVisionItem;
			break;
		case EDungeonType.NoSoundArea:
			NewSoundNoSoundAreaItem?.SetUiActive(visibility: true);
			LeftItem = NewSoundNoSoundAreaItem;
			break;
		default:
			NewSoundNormalItem?.SetUiActive(visibility: true);
			LeftItem = NewSoundNormalItem;
			break;
		}
		LeftItem?.Update(sourceData);
		RoleDevelopModel instance = RoleDevelopModel.Instance;
		bool flag = ItemRoleBadge != null && instance != null && instance.DevTargetRoleId != 0 && instance.GetDevelopRoleDeficitDetectionIdSet().Contains(soundAreaDetectionRecord.Id);
		ItemRoleBadge?.SetUiActive(flag);
		if (flag)
		{
			ItemRoleBadge.SetRoleHeadIconPath(instance.GetDevelopRoleSmallIconPath());
		}
		bool isDetectionPreOpenByData = AdventureGuideModel.Instance.GetIsDetectionPreOpenByData(soundAreaDetectionRecord);
		GetItem(7).SetUIActive(false);
		RefreshButtonState();
		if (secondary == EDungeonType.Tutorial || secondary == EDungeonType.SkillTeach)
		{
			bool uIActive = AdventureGuideModel.Instance.IsRoleTutorialNew(soundAreaDetectionRecord.Id) && !AdventureGuideModel.Instance.IsDetectionFinished(Data);
			GetItem(9).SetUIActive(uIActive);
		}
		else
		{
			bool flag2 = AdventureGuideModel.Instance.IsDetectionNewContentOpen(soundAreaDetectionRecord);
			bool flag3 = !isDetectionPreOpenByData & flag2;
			GetItem(9).SetUIActive(flag3);
			if (flag3 && secondary != EDungeonType.LordGym)
			{
				AdventureGuideModel.Instance.SetAdventureItemNew(soundAreaDetectionRecord.Id);
			}
		}
		Nullable val = null;
		int num = 0;
		if (soundAreaDetectionRecord.Type == ESoundAreaDataType.Dungeon)
		{
			DungeonDetection val2 = (DungeonDetection)soundAreaDetectionRecord.Conf.Value;
			if (val2.SubDungeonId != 0 && !InstanceDungeonConfig.Instance.GetConfig(val2.SubDungeonId).HasValue && soundAreaDetectionRecord.Secondary == 6)
			{
				return;
			}
		}
		else
		{
			SilentAreaDetection val3 = (SilentAreaDetection)soundAreaDetectionRecord.Conf.Value;
			if (soundAreaDetectionRecord.Secondary == 61)
			{
				num = val3.AdditionalId;
			}
		}
		int num2 = 0;
		if (num != 0)
		{
			num2 = LordGymModel.Instance.GetHasFinishLord(num) + 1;
		}
		num2 = ((num2 != 0) ? num2 : AdventureGuideModel.Instance.CurrentShowLevel);
		Dictionary<int, int> dictionary = ((Data.Secondary == 63 || Data.Secondary == 64) ? AdventureGuideConfig.Instance.GetNightMareShowReward(Data.ShowRewardMapCalabash) : AdventureGuideConfig.Instance.GetShowReward(soundAreaDetectionRecord.ShowRewardMap, num2));
		if (dictionary == null)
		{
			return;
		}
		bool haveFinish = AdventureGuideModel.Instance.IsDetectionFinished(Data);
		List<INewSoundDetectRewardItemData> list = new List<INewSoundDetectRewardItemData>();
		foreach (int key in dictionary.Keys)
		{
			TItem itemData = new TItem(new InventoryDefine.GetItemData(key, 0), dictionary[key]);
			NewSoundDetectRewardItemData item = new NewSoundDetectRewardItemData
			{
				ItemData = itemData,
				HaveFinish = haveFinish
			};
			list.Add(item);
		}
		RewardScroll.RefreshByData(list, RewardScrollRefreshCallBack);
		TryPlayTrackSequence(sourceData);
		TryPlayJumpToGridSquence(sourceData);
		if (sourceData.NightMareParam == sourceData.DetectRecordData.Id)
		{
			SoundAreaDetectionRecord? detectRecordData = sourceData.DetectRecordData;
			if (detectRecordData != null && detectRecordData.IsLock == true)
			{
				OnClickLockBtn();
			}
		}
	}

	private void OnTrackClick(int _)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
			return;
		}
		AdventureGuideModel.Instance.SendAdventureGuideBtnClickLogData((GetConfirmButtonTextId() == "NewSoundDetectGoTo") ? EAdventureGuideBtnClickType.GoTo : EAdventureGuideBtnClickType.DirectChallenge, Data.Id, Data.Secondary, GetLogComboType());
		if (Data.Secondary == 6 || Data.Secondary == 62)
		{
			DungeonDetection val = (DungeonDetection)Data.Conf.Value;
			int dungeonId = val.SubDungeonId;
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleTeachTip);
			val = (DungeonDetection)Data.Conf.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(val.Name, (string)null);
			confirmBoxDataNew.SetTextArgs(localTextNew);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
				InstanceDungeon value4 = InstanceDungeonConfig.Instance.GetConfig(dungeonId).Value;
				int fightFormationId = value4.FightFormationId;
				Nullable fightFormationConfig = FormationConfig.Instance.GetFightFormationConfig(fightFormationId);
				object obj;
				if (!fightFormationConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					FightFormation valueOrDefault = fightFormationConfig.GetValueOrDefault();
					obj = valueOrDefault.AutoRole();
				}
				int[] array2 = (int[])obj;
				if ((array2?.Length ?? 0) > 0)
				{
					List<int> list = new List<int>();
					int[] array3 = array2;
					foreach (int id in array3)
					{
						list.Add(RoleConfig.Instance.GetTrialRoleIdConfigByGroupId(id));
					}
					AdventureGuideCtx val3 = AdventureGuideCtx.Create();
					val3.DungeonDetectionId = Data.Id;
					InstanceDungeonModel.Instance.InstanceEnterContentText.AdventureGuideCtx = val3;
					InstanceDungeonController.Instance.PrewarTeamFightRequest(dungeonId, list);
					if (Data.Secondary == 6 || Data.Secondary == 62)
					{
						AdventureGuideModel.Instance.SetRoleTutorialNew(Data.Id);
					}
					else
					{
						AdventureGuideModel.Instance.SetAdventureItemNew(Data.Id);
					}
				}
				else
				{
					Log.Instance.Error((ELogModule)65, (ELogAuthor)5, "未配置出战人物", default(ReadOnlySpan<(string, object)>));
				}
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return;
		}
		if (Data.Secondary == 29)
		{
			WeeklyRogueData activityData = WeeklyRogueModel.Instance.ActivityData;
			if (activityData == null)
			{
				Log.Instance.Error((ELogModule)265, (ELogAuthor)35, "点击周常肉鸽追踪 活动数据为空", default(ReadOnlySpan<(string, object)>));
				return;
			}
			Nullable cycleConfig = activityData.GetCycleConfig();
			WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams();
			RogueWeeklyCycle value = cycleConfig.Value;
			worldMapViewOpenParams.MarkId = value.MapMark;
			worldMapViewOpenParams.MarkType = EMarkType.SmallTeleport;
			WorldMapViewOpenParams param = worldMapViewOpenParams;
			UiManager.Instance.OpenView(EUiViewName.WorldMapView, param);
			return;
		}
		if (Data.Secondary == 61)
		{
			if (OnlineModel.Instance.GetIsTeamModel())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_600064_Text");
				return;
			}
			if (GameModeController.Instance.IsInInstance())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_200172_Text");
				return;
			}
			if (GetJumpTye() == EDetectionJumpType.MarkThenEntrance)
			{
				int? markIdForJumpType = GetMarkIdForJumpType();
				if (!markIdForJumpType.HasValue || !MapModel.Instance.MapMarkIsCanTeleport(markIdForJumpType.Value))
				{
					OpenMapForDetection();
					return;
				}
			}
			SilentAreaDetection val2 = (SilentAreaDetection)Data.Conf.Value;
			int additionalId = val2.AdditionalId;
			Nullable lordGymEntranceConfig = LordGymConfig.Instance.GetLordGymEntranceConfig(additionalId);
			if (!lordGymEntranceConfig.HasValue)
			{
				return;
			}
			LordGymModel.Instance.EntranceEntityId = additionalId;
			LordGymModel.Instance.EntryChallengeId = additionalId;
			LordGymEntrance value2 = lordGymEntranceConfig.Value;
			int[] array = value2.LordGymList();
			if (array.Length == 0)
			{
				return;
			}
			Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(array[0]);
			if (!lordGymConfig.HasValue)
			{
				return;
			}
			LordGym value3 = lordGymConfig.Value;
			if (value3.Version == 3)
			{
				LordGymModel.Instance.SkipBossSelectInFlow = true;
				InstanceDungeonEntranceController.Instance.EnterEntrance(3924);
				return;
			}
			value3 = lordGymConfig.Value;
			if (value3.Version == 1)
			{
				LordGymModel.Instance.SkipBossSelectInFlow = true;
				LordGymController.Instance.OpenLordGymViaGuide(ELordGymVersion.First, additionalId);
				return;
			}
			value3 = lordGymConfig.Value;
			if (value3.Version == 2)
			{
				LordGymModel.Instance.SkipBossSelectInFlow = true;
				LordGymController.Instance.OpenLordGymViaGuide(ELordGymVersion.Second, additionalId);
				return;
			}
			value3 = lordGymConfig.Value;
			if (value3.Version == 4)
			{
				LordGymModel.Instance.SkipBossSelectInFlow = true;
				InstanceDungeonEntranceController.Instance.EnterEntrance(3925);
				return;
			}
			value3 = lordGymConfig.Value;
			if (value3.Version == 5)
			{
				LordGymModel.Instance.SkipBossSelectInFlow = true;
				InstanceDungeonEntranceController.Instance.EnterEntrance(4100);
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

	private void NewSoundAreaRefreshReward(int worldLevel)
	{
		if (Data == null || Data.Secondary == 63 || Data.Secondary == 64)
		{
			return;
		}
		Dictionary<int, int> showReward = AdventureGuideConfig.Instance.GetShowReward(Data.ShowRewardMap, worldLevel);
		bool haveFinish = AdventureGuideModel.Instance.IsDetectionFinished(Data);
		List<INewSoundDetectRewardItemData> list = new List<INewSoundDetectRewardItemData>();
		foreach (int key in showReward.Keys)
		{
			TItem itemData = new TItem(new InventoryDefine.GetItemData(key, 0), showReward[key]);
			NewSoundDetectRewardItemData item = new NewSoundDetectRewardItemData
			{
				ItemData = itemData,
				HaveFinish = haveFinish
			};
			list.Add(item);
		}
		RewardScroll.RefreshByData(list, RewardScrollRefreshCallBack);
	}

	private void RewardScrollRefreshCallBack()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (RewardScroll?.ContentItem?.Get() != null)
		{
			RewardScroll?.ScrollToLeft(0);
		}
	}

	private void HandleDungeonDetection()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (AdventureGuideModel.Instance.GetIsDetectionPreOpenByData(Data))
		{
			HandlePreOpenDetection();
		}
		else
		{
			if (AdventureGuideModel.Instance.TryAdventureJumpByDungeon(Data.DungeonDetectionRecord))
			{
				return;
			}
			DungeonDetectionRecord soundAreaDetectData = AdventureGuideModel.Instance.GetSoundAreaDetectData(Data.Id);
			DungeonDetection val = (DungeonDetection)Data.Conf.Value;
			int jumpType = val.JumpType;
			DungeonDetection conf = soundAreaDetectData.Conf;
			int dungeonId = conf.DungeonId;
			if (jumpType == 2)
			{
				AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
				AdventureGuideController instance = AdventureGuideController.Instance;
				conf = soundAreaDetectData.Conf;
				instance.RequestForDetection((DetectionType)((conf.Secondary != 2) ? 1 : 2), new int[1] { dungeonId }, Data.Id);
				return;
			}
			Nullable config = InstanceDungeonEntranceConfig.Instance.GetConfig(dungeonId);
			AdventureGuideController instance2 = AdventureGuideController.Instance;
			InstanceDungeonEntrance value = config.Value;
			if (instance2.IsMarkUnlock(value.MarkId))
			{
				AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
				AdventureGuideController instance3 = AdventureGuideController.Instance;
				conf = soundAreaDetectData.Conf;
				instance3.RequestForDetection((DetectionType)((conf.Secondary != 2) ? 1 : 2), new int[1] { dungeonId }, Data.Id);
			}
		}
	}

	private void HandlePreOpenDetection()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (OnlineModel.Instance.GetIsTeamModel())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("CantUseInMultiplayerMode");
			return;
		}
		bool flag = false;
		Nullable preOpenDetectionConf = AdventureGuideModel.Instance.GetPreOpenDetectionConf(Data.Id, Data.Type.Value, Data.PreOpenId);
		if (preOpenDetectionConf.HasValue)
		{
			PreOpenDetection value = preOpenDetectionConf.Value;
			flag = value.Spoiler;
		}
		if (flag)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PreOpenSpoilConfirmBox);
			confirmBoxDataNew.FunctionMap.Add(2, HandlePreOpenDetectionConfirmAction);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			HandlePreOpenDetectionConfirmAction();
		}
	}

	private void HandleSilentAreaDetection()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (AdventureGuideModel.Instance.GetIsDetectionPreOpenByData(Data))
		{
			HandlePreOpenDetection();
		}
		else
		{
			if (AdventureGuideModel.Instance.TryAdventureJumpBySilent(Data.SilentAreaDetectionRecord))
			{
				return;
			}
			SilentAreaDetectionRecord silentAreaDetectData = AdventureGuideModel.Instance.GetSilentAreaDetectData(Data.Id);
			SilentAreaDetection val = (SilentAreaDetection)Data.Conf.Value;
			SilentAreaDetection conf;
			if (val.JumpType == 2)
			{
				AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
				AdventureGuideController instance = AdventureGuideController.Instance;
				conf = silentAreaDetectData.Conf;
				instance.RequestForDetection((DetectionType)2, conf.LevelPlayList(), Data.Id);
				return;
			}
			AdventureGuideController instance2 = AdventureGuideController.Instance;
			conf = silentAreaDetectData.Conf;
			if (instance2.IsMarkUnlock(conf.MarkId))
			{
				AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
				AdventureGuideController instance3 = AdventureGuideController.Instance;
				conf = silentAreaDetectData.Conf;
				instance3.RequestForDetection((DetectionType)2, conf.LevelPlayList(), Data.Id);
			}
		}
	}

	private int? GetMarkIdForJumpType()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (Data.Type == ESoundAreaDataType.Dungeon)
		{
			DungeonDetectionRecord soundAreaDetectData = AdventureGuideModel.Instance.GetSoundAreaDetectData(Data.Id);
			if (soundAreaDetectData == null)
			{
				return null;
			}
			InstanceDungeonEntranceConfig instance = InstanceDungeonEntranceConfig.Instance;
			DungeonDetection conf = soundAreaDetectData.Conf;
			Nullable config = instance.GetConfig(conf.DungeonId);
			if (!config.HasValue)
			{
				return null;
			}
			InstanceDungeonEntrance value = config.Value;
			return value.MarkId;
		}
		SilentAreaDetectionRecord silentAreaDetectData = AdventureGuideModel.Instance.GetSilentAreaDetectData(Data.Id);
		if (silentAreaDetectData == null)
		{
			return null;
		}
		SilentAreaDetection conf2 = silentAreaDetectData.Conf;
		return conf2.MarkId;
	}

	private string GetConfirmButtonTextId()
	{
		switch (GetJumpTye())
		{
		case EDetectionJumpType.MapMark:
			return "NewSoundDetectGoTo";
		case EDetectionJumpType.DirectEntrance:
			return "NewSoundDetectDirectChallenge";
		default:
		{
			int? markIdForJumpType = GetMarkIdForJumpType();
			if (markIdForJumpType.HasValue && MapModel.Instance.MapMarkIsCanTeleport(markIdForJumpType.Value))
			{
				return "NewSoundDetectDirectChallenge";
			}
			if (!AdventureGuideModel.Instance.GetIsDetectionPreOpenByData(Data))
			{
				return "NewSoundDetectGoTo";
			}
			return "NewSoundDetectDirectChallenge";
		}
		}
	}

	private void HandlePreOpenDetectionConfirmAction()
	{
		AdventureGuideController.Instance.HandlePreOpenDetection(Data.Id, Data.Type.Value, Data.PreOpenId);
	}

	protected override void OnBeforeDestroy()
	{
		NewSoundLordItem?.Destroy();
		NewSoundNormalItem?.Destroy();
		NewSoundTeachItem?.Destroy();
		NewSoundTowerItem?.Destroy();
		NewSoundWeeklyRogueItem?.Destroy();
		EventSystem.Instance.Remove(EEventName.NewSoundAreaRefreshReward, (Delegate)new Action<int>(NewSoundAreaRefreshReward));
		EventSystem.Instance.Remove<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
		EventSystem.Instance.Remove(EEventName.UpdateNavigationListener, (Action)OnNavigationFocusChange);
		EventSystem.Instance.Remove(EEventName.ResetNavigationListener, (Action)OnNavigationFocusChange);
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
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		int[] groupConditionIds = ConditionConfig.Instance.GetGroupConditionIds(conditionGroupId);
		foreach (int num in groupConditionIds)
		{
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(num);
			int accessType = -1;
			Condition value = conditionConfig.Value;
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
		ConditionGroupData param = new ConditionGroupData(conditionGroupId, list, null);
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, param);
	}

	private EDetectionJumpType GetJumpTye()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (Data.Type != ESoundAreaDataType.Dungeon)
		{
			SilentAreaDetection val = (SilentAreaDetection)Data.Conf.Value;
			return (EDetectionJumpType)val.JumpType;
		}
		DungeonDetection val2 = (DungeonDetection)Data.Conf.Value;
		return (EDetectionJumpType)val2.JumpType;
	}

	private bool ShouldShowMapButton()
	{
		bool isDetectionPreOpenByData = AdventureGuideModel.Instance.GetIsDetectionPreOpenByData(Data);
		if (!isDetectionPreOpenByData && Data.IsLock == true)
		{
			return false;
		}
		switch (GetJumpTye())
		{
		case EDetectionJumpType.MapMark:
			return false;
		case EDetectionJumpType.DirectEntrance:
			return true;
		default:
		{
			int? markIdForJumpType = GetMarkIdForJumpType();
			if (markIdForJumpType.HasValue && MapModel.Instance.MapMarkIsCanTeleport(markIdForJumpType.Value))
			{
				return true;
			}
			return isDetectionPreOpenByData;
		}
		}
	}

	private EAdventureGuideBtnComboType GetLogComboType()
	{
		if (!ShouldShowMapButton())
		{
			return EAdventureGuideBtnComboType.OnlyGoTo;
		}
		return EAdventureGuideBtnComboType.ChallengeAndMapJump;
	}

	private void OnMapClick()
	{
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
			return;
		}
		AdventureGuideModel.Instance.SendAdventureGuideBtnClickLogData(EAdventureGuideBtnClickType.MapJump, Data.Id, Data.Secondary, GetLogComboType());
		OpenMapForDetection();
	}

	private void OpenMapForDetection()
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		int? markIdForJumpType = GetMarkIdForJumpType();
		if (!markIdForJumpType.HasValue || markIdForJumpType.Value == 0)
		{
			Log.Instance.Error((ELogModule)163, (ELogAuthor)109, "点击地图跳转按钮但未找到对应地图标记", new ReadOnlySpan<(string, object)>(("Id:", (object)Data.Id)));
			return;
		}
		Nullable val = MapConfig.Instance?.GetConfigMark(markIdForJumpType.Value);
		if (!val.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id:", Data.Id);
			buffer[1] = ("MarkId:", markIdForJumpType.Value);
			instance.Error((ELogModule)163, (ELogAuthor)109, "地图标记配置不存在", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams();
			MapMark value = val.Value;
			worldMapViewOpenParams.MarkId = value.MarkId;
			value = val.Value;
			worldMapViewOpenParams.MarkType = (EMarkType)value.ObjectType;
			worldMapViewOpenParams.OpenFogId = 0;
			WorldMapViewOpenParams data = worldMapViewOpenParams;
			WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
		}
	}
}
