using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal class NewPlayerAdventureV2AdventureItem : GridProxyAbstract<int>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewPlayerAdventureV2AdventureItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewPlayerAdventureV2AdventureItem newPlayerAdventureV2AdventureItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					newPlayerAdventureV2AdventureItem.AdventureTag = new NewPlayerAdventureV2Tag();
					UniTask val = newPlayerAdventureV2AdventureItem.AdventureTag.CreateByActorAsync(((UActorComponent)newPlayerAdventureV2AdventureItem.GetItem(6)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private DungeonDetectionRecord? DataDungeon;

	private SilentAreaDetectionRecord? DataSilent;

	private int GetGachaRoleDevelopInsId;

	private GenericLayout<NewSoundDetectRewardItem, INewSoundDetectRewardItemData>? RewardLayout;

	private NewPlayerAdventureV2Tag? AdventureTag;

	public Action? OnClickJumpToCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClickJumpToBtn)),
			(8, new Action(OnClickLockBtn))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RewardLayout = new GenericLayout<NewSoundDetectRewardItem, INewSoundDetectRewardItemData>((UUILayoutBase)(object)GetHorizontalLayout(3), InitRewardItem);
	}

	private NewSoundDetectRewardItem InitRewardItem()
	{
		return new NewSoundDetectRewardItem();
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		Nullable gachaRoleDevelopIns = ActivityRegressConfig.Instance.GetGachaRoleDevelopIns(data);
		if (!gachaRoleDevelopIns.HasValue)
		{
			return;
		}
		GachaRoleDevelopIns value = gachaRoleDevelopIns.Value;
		GetGachaRoleDevelopInsId = data;
		SoundAreaDetectionRecord recordById = AdventureGuideModel.Instance.GetRecordById(value.AdventureGuide);
		DataDungeon = recordById.DungeonDetectionRecord;
		DataSilent = recordById.SilentAreaDetectionRecord;
		if (DataDungeon == null && DataSilent == null)
		{
			return;
		}
		EDungeonType? eDungeonType = (EDungeonType)recordById.Secondary;
		if (eDungeonType == EDungeonType.NoSoundArea)
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(value.DungeonDetection);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				InstanceDungeon valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.MapName;
			}
			if (obj == null)
			{
				obj = "";
			}
			string textStringId = (string)obj;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), recordById.Name);
		}
		UUITexture texture = GetTexture(0);
		UUIText text = GetText(2);
		bool flag = ((DataDungeon != null) ? AdventureGuideModel.Instance.GetIsDetectionPreOpenByRecord(DataDungeon) : AdventureGuideModel.Instance.GetIsDetectionPreOpenByRecord(DataSilent));
		bool flag2 = eDungeonType.HasValue && AdventureGuideModel.Instance.CheckTargetDungeonTypeCanShow(eDungeonType.Value);
		SetButtonUiActive(5, flag2);
		GetItem(7).SetUIActive(!flag2);
		if (DataSilent != null && (eDungeonType == EDungeonType.NightMare || eDungeonType == EDungeonType.VisionSettlement))
		{
			SilentAreaDetection conf = DataSilent.Conf;
			(long, int) valueTuple;
			if (!flag)
			{
				AdventureGuideModel instance = AdventureGuideModel.Instance;
				int? instId = conf.MapId;
				int[] levelPlayListArray = conf.GetLevelPlayListArray();
				(int, int) nightMareTarget = instance.GetNightMareTarget(instId, (levelPlayListArray != null && levelPlayListArray.Length != 0) ? conf.GetLevelPlayListArray()[0] : 0);
				valueTuple = (nightMareTarget.Item1, nightMareTarget.Item2);
			}
			else
			{
				valueTuple = AdventureGuideModel.Instance.GetNightMarePreOpenTarget(value.DungeonDetection);
			}
			(long, int) tuple = valueTuple;
			if (tuple.Item2 < 0)
			{
				if (text != null)
				{
					((UUIItem)text).SetUIActive(false);
				}
			}
			else
			{
				if (text != null)
				{
					((UUIItem)text).SetUIActive(true);
				}
				LguiUtil.Instance.SetLocalTextNew(text, "NightMareLeftTimes", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { tuple.Item1, tuple.Item2 }));
			}
			SetTextureShowUntilLoaded(recordById.BigIcon, texture);
		}
		else
		{
			string text2 = ConfigMultiTextLang.GetLocalTextNew(recordById.InstanceSubTypeDescription, (string)null) ?? "";
			if (StringUtils.IsEmpty(text2))
			{
				if (text != null)
				{
					((UUIItem)text).SetUIActive(false);
				}
			}
			else
			{
				if (text != null)
				{
					((UUIItem)text).SetUIActive(true);
				}
				if (text != null)
				{
					text.SetText(text2, true);
				}
			}
			SetTextureShowUntilLoaded(recordById.BigIcon, texture);
		}
		if (eDungeonType == EDungeonType.NoSoundArea)
		{
			SilentAreaDetectionRecord silentAreaDetectData = AdventureGuideModel.Instance.GetSilentAreaDetectData(recordById.Id);
			MapModel instance2 = MapModel.Instance;
			SilentAreaDetection conf2 = silentAreaDetectData.Conf;
			bool flag3 = instance2.MapMarkIsCanTeleport(conf2.MarkId);
			GetItem(6).SetUIActive(!flag3);
			AdventureTag?.RefreshItem(isActivity: true);
		}
		else
		{
			GetItem(6).SetUIActive(flag);
			AdventureTag?.RefreshItem(isActivity: false);
		}
		if (DataDungeon != null)
		{
			RefreshRewardLayout(DataDungeon);
		}
		else
		{
			RefreshRewardLayout(DataSilent);
		}
	}

	private void ReportJumpLog()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		Nullable gachaRoleDevelopIns = ActivityRegressConfig.Instance.GetGachaRoleDevelopIns(GetGachaRoleDevelopInsId);
		if (!gachaRoleDevelopIns.HasValue)
		{
			return;
		}
		int num;
		if (DataDungeon == null)
		{
			SilentAreaDetectionRecord? dataSilent = DataSilent;
			if (dataSilent == null)
			{
				num = 0;
			}
			else
			{
				SilentAreaDetection conf = dataSilent.Conf;
				num = conf.Secondary;
			}
		}
		else
		{
			DungeonDetection conf2 = DataDungeon.Conf;
			num = conf2.Secondary;
		}
		int i_inst_type = num;
		NewPlayerAdventureJumpLogEvent newPlayerAdventureJumpLogEvent = new NewPlayerAdventureJumpLogEvent();
		GachaRoleDevelopIns value = gachaRoleDevelopIns.Value;
		newPlayerAdventureJumpLogEvent.i_roleid_id = value.RoleId;
		newPlayerAdventureJumpLogEvent.i_inst_type = i_inst_type;
		value = gachaRoleDevelopIns.Value;
		int i_inst_id;
		if (value.DungeonEntranceId <= 0)
		{
			value = gachaRoleDevelopIns.Value;
			i_inst_id = value.DungeonDetection;
		}
		else
		{
			value = gachaRoleDevelopIns.Value;
			i_inst_id = value.DungeonEntranceId;
		}
		newPlayerAdventureJumpLogEvent.i_inst_id = i_inst_id;
		newPlayerAdventureJumpLogEvent.i_time_left = GetActivityTimeLeft();
		LogReportController.Instance.LogReport(newPlayerAdventureJumpLogEvent);
	}

	private int GetActivityTimeLeft()
	{
		ActivityNewPlayerSupportActivityV2Data activityNewPlayerSupportActivityV2Data = (ActivityManager.GetActivityController((ActivityType)108) as ActivityNewPlayerSupportActivityV2Controller)?.ActivityData;
		if (activityNewPlayerSupportActivityV2Data == null)
		{
			return 0;
		}
		return (int)Math.Round(Math.Max(0.0, (double)activityNewPlayerSupportActivityV2Data.GetDisplayRemainEndTime() - TimeUtil.Instance.GetServerTime()));
	}

	private void OnClickLockBtn()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		int? num = null;
		if (DataDungeon != null)
		{
			DungeonDetection conf = DataDungeon.Conf;
			num = conf.Secondary;
		}
		else if (DataSilent != null)
		{
			SilentAreaDetection conf2 = DataSilent.Conf;
			num = conf2.Secondary;
		}
		int num2;
		if (!num.HasValue)
		{
			num2 = 0;
		}
		else
		{
			AdventureGuideConfig instance = AdventureGuideConfig.Instance;
			int? num3;
			if (instance == null)
			{
				num3 = null;
			}
			else
			{
				Nullable secondaryGuideDataConf = instance.GetSecondaryGuideDataConf(num.Value);
				if (!secondaryGuideDataConf.HasValue)
				{
					num3 = null;
				}
				else
				{
					SecondaryGuideData valueOrDefault = secondaryGuideDataConf.GetValueOrDefault();
					num3 = valueOrDefault.ConditionGroupId;
				}
			}
			int? num4 = num3;
			num2 = num4.GetValueOrDefault();
		}
		int num5 = num2;
		if ((DataDungeon == null && DataSilent == null) || num5 <= 0)
		{
			return;
		}
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		int[] groupConditionIds = ConditionConfig.Instance.GetGroupConditionIds(num5);
		foreach (int conditionId in groupConditionIds)
		{
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId);
			int accessType = -1;
			Condition value;
			if (conditionConfig.HasValue)
			{
				value = conditionConfig.Value;
				if (value.AccessId != 0)
				{
					GetWayConfig instance2 = GetWayConfig.Instance;
					value = conditionConfig.Value;
					Nullable configById = instance2.GetConfigById(value.AccessId);
					int num6;
					if (!configById.HasValue)
					{
						num6 = -1;
					}
					else
					{
						AccessPath value2 = configById.Value;
						num6 = value2.SkipName;
					}
					accessType = num6;
				}
			}
			ActivityConditionData activityConditionData = new ActivityConditionData
			{
				ConditionId = conditionId
			};
			value = conditionConfig.Value;
			activityConditionData.ConditionTextId = value.Description;
			activityConditionData.IsFinished = false;
			value = conditionConfig.Value;
			activityConditionData.AccessId = value.AccessId;
			activityConditionData.AccessType = accessType;
			ActivityConditionData item = activityConditionData;
			list.Add(item);
		}
		ConditionGroupData param = new ConditionGroupData(num5, list);
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, param);
	}

	private void RefreshRewardLayout(DungeonDetectionRecord record)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		RefreshRewardLayoutInternal(record.Conf);
	}

	private void RefreshRewardLayout(SilentAreaDetectionRecord record)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		RefreshRewardLayoutInternal(record.Conf);
	}

	private void RefreshRewardLayoutInternal(object recordConf)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		SoundAreaDetectionRecord record = ((DataDungeon != null) ? new SoundAreaDetectionRecord(ESoundAreaDataType.Dungeon, DataDungeon) : new SoundAreaDetectionRecord(ESoundAreaDataType.SilentArea, null, DataSilent));
		bool haveFinish = AdventureGuideModel.Instance.IsDetectionFinished(record);
		Dictionary<int, int> dictionary = null;
		if (recordConf is DungeonDetection val && val.Secondary == 22)
		{
			Nullable gachaRoleDevelopIns = ActivityRegressConfig.Instance.GetGachaRoleDevelopIns(GetGachaRoleDevelopInsId);
			if (gachaRoleDevelopIns.HasValue)
			{
				InstanceDungeonConfig instance = InstanceDungeonConfig.Instance;
				GachaRoleDevelopIns value = gachaRoleDevelopIns.Value;
				int? instanceRewardId = instance.GetInstanceRewardId(value.DungeonDetection);
				List<TItem> exchangeRewardPreviewRewardList = ExchangeRewardConfig.Instance.GetExchangeRewardPreviewRewardList(instanceRewardId.Value);
				List<INewSoundDetectRewardItemData> list = new List<INewSoundDetectRewardItemData>();
				for (int i = 0; i < exchangeRewardPreviewRewardList.Count; i++)
				{
					TItem itemData = exchangeRewardPreviewRewardList[i];
					NewSoundDetectRewardItemData item = new NewSoundDetectRewardItemData
					{
						ItemData = itemData,
						HaveFinish = haveFinish
					};
					list.Add(item);
				}
				RewardLayout.RefreshByData(list);
			}
			return;
		}
		if (recordConf is SilentAreaDetection val2)
		{
			dictionary = ((val2.Secondary != 63 && val2.Secondary != 64) ? AdventureGuideConfig.Instance.GetShowReward(val2.ShowRewardMap(), curWorldLevel) : AdventureGuideConfig.Instance.GetNightMareShowReward(val2.ShowRewardMapCalabash()));
		}
		else if (recordConf is DungeonDetection val3)
		{
			dictionary = AdventureGuideConfig.Instance.GetShowReward(val3.ShowRewardMap(), curWorldLevel);
		}
		if (dictionary == null)
		{
			return;
		}
		List<INewSoundDetectRewardItemData> list2 = new List<INewSoundDetectRewardItemData>();
		foreach (int key in dictionary.Keys)
		{
			int count = dictionary[key];
			TItem itemData2 = new TItem(new InventoryDefine.GetItemData(key, 0), count);
			NewSoundDetectRewardItemData item2 = new NewSoundDetectRewardItemData
			{
				ItemData = itemData2,
				HaveFinish = haveFinish
			};
			list2.Add(item2);
		}
		RewardLayout.RefreshByData(list2);
	}

	private void OnClickJumpToBtn()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		ReportJumpLog();
		OnClickJumpToCallBack?.Invoke();
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
			return;
		}
		bool flag = ((DataDungeon != null) ? AdventureGuideModel.Instance.GetIsDetectionPreOpenByRecord(DataDungeon) : AdventureGuideModel.Instance.GetIsDetectionPreOpenByRecord(DataSilent));
		bool isMulti = GameModeModel.Instance.IsMulti;
		int secondary;
		if (DataDungeon == null)
		{
			SilentAreaDetection conf = DataSilent.Conf;
			secondary = conf.Secondary;
		}
		else
		{
			DungeonDetection conf2 = DataDungeon.Conf;
			secondary = conf2.Secondary;
		}
		if ((secondary == 22) & flag & isMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_2000015_Text");
		}
		else if (!flag)
		{
			AdventureGuideModel.Instance.HandleGachaRoleDevelopEntranceJump(GetGachaRoleDevelopInsId);
		}
		else
		{
			HandlePreOpenDetection();
		}
	}

	private void HandlePreOpenDetection()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (OnlineModel.Instance.GetIsTeamModel())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("CantUseInMultiplayerMode");
			return;
		}
		Nullable val = null;
		if (DataDungeon != null)
		{
			DungeonDetection conf = DataDungeon.Conf;
			val = AdventureGuideModel.Instance.GetPreOpenDetectionConf(conf.Id, ESoundAreaDataType.Dungeon, conf.PreOpenId);
		}
		else
		{
			SilentAreaDetection conf2 = DataSilent.Conf;
			val = AdventureGuideModel.Instance.GetPreOpenDetectionConf(conf2.Id, ESoundAreaDataType.SilentArea, conf2.PreOpenId);
		}
		bool flag = false;
		if (val.HasValue)
		{
			PreOpenDetection value = val.Value;
			flag = value.Spoiler;
		}
		if (flag)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PreOpenSpoilConfirmBox);
			confirmBoxDataNew.FunctionMap[2] = ConfirmFunction;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			HandlePreOpenDetectionConfirmAction();
		}
		void ConfirmFunction()
		{
			HandlePreOpenDetectionConfirmAction();
		}
	}

	private void HandlePreOpenDetectionConfirmAction()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (DataDungeon != null)
		{
			DungeonDetection conf = DataDungeon.Conf;
			AdventureGuideController.Instance.HandlePreOpenDetection(conf.Id, ESoundAreaDataType.Dungeon, conf.PreOpenId);
		}
		else
		{
			SilentAreaDetection conf2 = DataSilent.Conf;
			AdventureGuideController.Instance.HandlePreOpenDetection(conf2.Id, ESoundAreaDataType.SilentArea, conf2.PreOpenId);
		}
	}
}
