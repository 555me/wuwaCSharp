using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.UI.View.Morale;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Morale;
using CSharpScript.Game.Module.Morale.Data;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.TrainingDegree;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;

[Model(0)]
public class MoraleModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestProgressReward_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isAll;

		public int id;

		public MoraleModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleModel moraleModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008b;
				}
				if (num != 1)
				{
					UniTask val2;
					if (!isAll)
					{
						val2 = MoraleController.Instance.RequestProgressReward(new int[1] { id });
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestProgressReward_003Ed__29>(ref val, ref this);
							return;
						}
						goto IL_008b;
					}
					List<int> list = new List<int>();
					for (int i = 0; i < moraleModel.ProgressRewardList.Count; i++)
					{
						MoraleProgressRewardData moraleProgressRewardData = moraleModel.ProgressRewardList[i];
						if (moraleProgressRewardData.IsCanReceived)
						{
							list.Add(moraleProgressRewardData.Id);
						}
					}
					val2 = MoraleController.Instance.RequestProgressReward(list.ToArray());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestProgressReward_003Ed__29>(ref val, ref this);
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
				goto end_IL_000e;
				IL_008b:
				val.GetResult();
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

	public readonly Dictionary<int, MoraleAreaData> AreaDataMap = new Dictionary<int, MoraleAreaData>();

	public readonly List<MoraleAreaData> AreaDataList = new List<MoraleAreaData>();

	public readonly List<MoraleProgressRewardData> ProgressRewardList = new List<MoraleProgressRewardData>();

	public readonly Dictionary<int, MoraleProgressRewardData> ProgressRewardMap = new Dictionary<int, MoraleProgressRewardData>();

	public readonly Dictionary<int, MoraleAreaFlagData> FlagMap = new Dictionary<int, MoraleAreaFlagData>();

	public readonly Dictionary<int, int> MarkIdToFlagId = new Dictionary<int, int>();

	public readonly List<MoraleBuffData> BuffList = new List<MoraleBuffData>();

	public readonly Dictionary<int, MoraleBuffData> BuffMap = new Dictionary<int, MoraleBuffData>();

	public readonly List<MoraleBuffActiveTipsInfo> BuffActiveTipsList = new List<MoraleBuffActiveTipsInfo>();

	public bool IsInitData;

	public HashSet<int> UnlockFlagSet = new HashSet<int>();

	public int PlayerMoraleAreaId;

	public HashSet<int> ActiveAreaBuffSet = new HashSet<int>();

	public HashSet<int> TipsAreaBuffSet = new HashSet<int>();

	public readonly int GamePlayFinishTeamBuffId = 632400160;

	public BP_MoraleEffectConfig_C? UiEnterConfig;

	public BP_MoraleEffectConfig_C? UiLoopConfig;

	public int[]? ExploreBoxEntityIds;

	public List<int> CacheAreaBuffIdList = new List<int>();

	private static MoraleModel? _Instance;

	public static MoraleModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		return true;
	}

	public void InitData()
	{
		if (!IsInitData)
		{
			IsInitData = true;
			InitLocalData();
			InitAreaData();
			InitProgressRewardList();
			InitBuffData();
			CheckCacheAreaBuffIdList();
		}
	}

	private void InitLocalData()
	{
		HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.MoraleAreaUnlockFlagSet);
		UnlockFlagSet = player ?? new HashSet<int>();
		HashSet<int> player2 = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.MoraleActiveAreaBuff);
		ActiveAreaBuffSet = player2 ?? new HashSet<int>();
		HashSet<int> player3 = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.MoraleTipsAreaBuff);
		TipsAreaBuffSet = player3 ?? new HashSet<int>();
	}

	public void SaveLocalData()
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.MoraleAreaUnlockFlagSet, UnlockFlagSet);
	}

	private void InitAreaData()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MoraleArea> allAreaConfigList = MoraleConfig.Instance.GetAllAreaConfigList();
		for (int i = 0; i < allAreaConfigList.Count; i++)
		{
			MoraleAreaData moraleAreaData = MoraleAreaData.Create(allAreaConfigList[i]);
			AreaDataMap[moraleAreaData.Id] = moraleAreaData;
			AreaDataList.Add(moraleAreaData);
			IReadOnlyList<MoraleAreaFlagData> flagList = moraleAreaData.GetFlagList();
			for (int j = 0; j < flagList.Count; j++)
			{
				MoraleAreaFlagData moraleAreaFlagData = flagList[j];
				FlagMap[moraleAreaFlagData.Id] = moraleAreaFlagData;
				if (moraleAreaFlagData.Config.MarkId > 0)
				{
					MarkIdToFlagId[moraleAreaFlagData.Config.MarkId] = moraleAreaFlagData.Id;
				}
			}
		}
		AreaDataList.Sort((MoraleAreaData a, MoraleAreaData b) => a.Id - b.Id);
	}

	private void InitProgressRewardList()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<OccupyScore> allScoreConfigList = MoraleConfig.Instance.GetAllScoreConfigList();
		int currentProgressScore = GetCurrentProgressScore();
		for (int i = 0; i < allScoreConfigList.Count; i++)
		{
			OccupyScore val = allScoreConfigList[i];
			int scoreReward = val.ScoreReward;
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(scoreReward);
			int itemId = 2;
			int itemNum = 0;
			if (dropPackagePreviewItemList != null && dropPackagePreviewItemList.Count > 0)
			{
				TItem tItem = dropPackagePreviewItemList[0];
				itemId = tItem.ItemData.ItemId;
				itemNum = tItem.Count;
			}
			int needScore = val.NeedScore;
			int num;
			if (i <= 0)
			{
				num = 0;
			}
			else
			{
				OccupyScore val2 = allScoreConfigList[i - 1];
				num = val2.NeedScore;
			}
			int num2 = num;
			MoraleProgressRewardData moraleProgressRewardData = new MoraleProgressRewardData
			{
				Id = val.Id,
				IsReceived = false,
				IsCanReceived = (currentProgressScore >= needScore),
				ItemId = itemId,
				ItemNum = itemNum,
				TargetScore = needScore,
				LastTargetScore = num2,
				IsInCurrentStage = (currentProgressScore >= num2 && currentProgressScore < needScore),
				StartScore = currentProgressScore
			};
			ProgressRewardList.Add(moraleProgressRewardData);
			ProgressRewardMap[moraleProgressRewardData.Id] = moraleProgressRewardData;
		}
		ProgressRewardList.Sort((MoraleProgressRewardData a, MoraleProgressRewardData b) => a.Id - b.Id);
		CheckProgressScoreEnd(currentProgressScore);
	}

	private void InitBuffData()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MoraleLvPower> allMoraleLvPowerConfigList = MoraleConfig.Instance.GetAllMoraleLvPowerConfigList();
		for (int i = 0; i < allMoraleLvPowerConfigList.Count; i++)
		{
			MoraleBuffData moraleBuffData = MoraleBuffData.Create(allMoraleLvPowerConfigList[i]);
			BuffMap[moraleBuffData.Id] = moraleBuffData;
			BuffList.Add(moraleBuffData);
		}
		BuffList.Sort((MoraleBuffData a, MoraleBuffData b) => a.Id - b.Id);
		for (int num = 1; num < BuffList.Count; num++)
		{
			MoraleBuffData moraleBuffData2 = BuffList[num];
			MoraleBuffData moraleBuffData3 = BuffList[num - 1];
			moraleBuffData2.SetStartStageLv(moraleBuffData3.EndStageLv + 1);
			moraleBuffData2.SetIndex(num);
		}
	}

	public MoraleAreaData? GetAreaData(int areaId)
	{
		if (!AreaDataMap.TryGetValue(areaId, out MoraleAreaData value))
		{
			return null;
		}
		return value;
	}

	[AsyncStateMachine(typeof(_003CRequestProgressReward_003Ed__29))]
	public UniTask RequestProgressReward(int id, bool isAll = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestProgressReward_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.isAll = isAll;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestProgressReward_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ProtoProgressRewardResponse(OccupyRewardResponse response)
	{
		RepeatedField<int> ids = response.Ids;
		for (int i = 0; i < ids.Count; i++)
		{
			int key = ids[i];
			if (ProgressRewardMap.TryGetValue(key, out MoraleProgressRewardData value))
			{
				value.IsCanReceived = false;
				value.IsReceived = true;
			}
		}
		EventSystem.Instance.Emit(EEventName.MoraleProgressRewardUpdate);
		EventSystem.Instance.Emit(EEventName.RedDotUpdateMoraleScoreBox);
		ActivityMoraleController.Instance.RefreshActivityRedDot();
	}

	public void ProtoMoralePosResponse(MoralePosResponse response)
	{
		PlayerMoraleAreaId = ((response != null) ? response.AreaPos : 0);
	}

	public int GetProgressTotalScore()
	{
		List<MoraleProgressRewardData> progressRewardList = ProgressRewardList;
		if (progressRewardList.Count <= 0)
		{
			return 1;
		}
		return progressRewardList[progressRewardList.Count - 1].TargetScore;
	}

	public bool IsFinishProgress()
	{
		return GetCurrentProgressScore() >= GetProgressTotalScore();
	}

	public int GetCurrentProgressScore()
	{
		return GetProgressScoreFormFlag() + GetProgressScoreFormBox();
	}

	public int GetProgressScoreFormFlag()
	{
		return InventoryModel.Instance.GetItemCountByConfigId(50);
	}

	public int GetProgressScoreFormBox()
	{
		return InventoryModel.Instance.GetItemCountByConfigId(52);
	}

	public bool IsProgressScoreId(int id)
	{
		if (!IsProgressScoreFlag(id))
		{
			return IsProgressScoreBox(id);
		}
		return true;
	}

	public bool IsProgressScoreFlag(int id)
	{
		return id == 50;
	}

	public bool IsProgressScoreBox(int id)
	{
		return id == 52;
	}

	public float GetProgressRewardPercent()
	{
		return Math.Min(1f, (float)GetCurrentProgressScore() / (float)GetProgressTotalScore());
	}

	public int GetUnbreakableLvExp()
	{
		return InventoryModel.Instance.GetItemCountByConfigId(47);
	}

	public int GetMoraleLvExp()
	{
		return InventoryModel.Instance.GetItemCountByConfigId(48);
	}

	public bool IsExistScoreBoxRewardCanGet()
	{
		for (int i = 0; i < ProgressRewardList.Count; i++)
		{
			if (ProgressRewardList[i].IsCanReceived)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAllScoreBoxRewardReceived()
	{
		for (int i = 0; i < ProgressRewardList.Count; i++)
		{
			if (!ProgressRewardList[i].IsReceived)
			{
				return false;
			}
		}
		return true;
	}

	public bool RedDotScoreBox()
	{
		return IsExistScoreBoxRewardCanGet();
	}

	public bool RedDotAreaBuff()
	{
		if (ActiveAreaBuffSet.Count > 0)
		{
			return false;
		}
		return IsExistNewActiveAreaBuff();
	}

	public bool RedDotFlagBox()
	{
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			IReadOnlyList<MoraleAreaFlagData> uiFlagList = AreaDataList[i].GetUiFlagList();
			for (int j = 0; j < uiFlagList.Count; j++)
			{
				if (uiFlagList[j].HasBoxCanGet())
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsExistNewActiveAreaBuff()
	{
		if (IsMoraleGameOver())
		{
			return false;
		}
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			if (AreaDataList[i].IsNewActiveAreaBuff)
			{
				return true;
			}
		}
		return false;
	}

	public void ClearNewActiveAreaBuff()
	{
		List<MoraleAreaData> list = new List<MoraleAreaData>();
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			if (AreaDataList[i].IsNewActiveAreaBuff)
			{
				list.Add(AreaDataList[i]);
			}
		}
		if (list.Count > 0)
		{
			for (int j = 0; j < list.Count; j++)
			{
				MoraleAreaData moraleAreaData = list[j];
				moraleAreaData.SetNewActiveAreaBuff(isNewActive: false);
				ActiveAreaBuffSet.Add(moraleAreaData.Id);
			}
			EventSystem.Instance.Emit(EEventName.RedDotUpdateMoraleAreaBuff);
			ActivityMoraleController.Instance.RefreshActivityRedDot();
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.MoraleActiveAreaBuff, ActiveAreaBuffSet);
		}
	}

	public void InitActivityData(MoraleActivityData activityData)
	{
		InitData();
		foreach (MoraleAreaFlagData value4 in FlagMap.Values)
		{
			value4.SetActiveState(isActive: false);
			value4.SetBoxReceivedCount(0);
		}
		RepeatedField<FlagToBoxInfo> flagToBoxInfos = activityData.FlagToBoxInfos;
		for (int i = 0; i < flagToBoxInfos.Count; i++)
		{
			FlagToBoxInfo val = flagToBoxInfos[i];
			if (FlagMap.TryGetValue(val.FlagId, out MoraleAreaFlagData value))
			{
				if (!UnlockFlagSet.Contains(value.Id))
				{
					value.SetNewUnlockState(isNewUnlock: true);
				}
				UnlockFlagSet.Add(value.Id);
				value.SetActiveState(isActive: true);
				value.SetBoxReceivedCount(val.BoxGetCount);
			}
		}
		RepeatedField<int> rewardedIds = activityData.RewardedIds;
		for (int j = 0; j < rewardedIds.Count; j++)
		{
			if (ProgressRewardMap.TryGetValue(rewardedIds[j], out MoraleProgressRewardData value2))
			{
				value2.IsCanReceived = false;
				value2.IsReceived = true;
			}
		}
		RepeatedField<MoraleAreaInfo> moraleAreaInfos = activityData.MoraleAreaInfos;
		for (int k = 0; k < moraleAreaInfos.Count; k++)
		{
			MoraleAreaInfo val2 = moraleAreaInfos[k];
			if (AreaDataMap.TryGetValue(val2.MoraleArea, out MoraleAreaData value3))
			{
				value3.UpdateExploreBoxReceived(val2.ExploreBoxGetCount);
			}
		}
	}

	public void ClearAllFlagNewUnlockState()
	{
		foreach (MoraleAreaFlagData value in FlagMap.Values)
		{
			value.SetNewUnlockState(isNewUnlock: false);
		}
	}

	public MoraleAreaFlagData? GetFlagDataByMarkId(int markId)
	{
		if (!MarkIdToFlagId.TryGetValue(markId, out var value))
		{
			return null;
		}
		if (!FlagMap.TryGetValue(value, out MoraleAreaFlagData value2))
		{
			return null;
		}
		return value2;
	}

	public void UpdateProgressScore()
	{
		int currentProgressScore = GetCurrentProgressScore();
		for (int i = 0; i < ProgressRewardList.Count; i++)
		{
			MoraleProgressRewardData moraleProgressRewardData = ProgressRewardList[i];
			moraleProgressRewardData.StartScore = currentProgressScore;
			moraleProgressRewardData.IsInCurrentStage = currentProgressScore >= moraleProgressRewardData.LastTargetScore && currentProgressScore < moraleProgressRewardData.TargetScore;
			if (!moraleProgressRewardData.IsReceived && !moraleProgressRewardData.IsCanReceived && moraleProgressRewardData.TargetScore <= currentProgressScore)
			{
				moraleProgressRewardData.IsCanReceived = true;
			}
		}
		CheckProgressScoreEnd(currentProgressScore);
		EventSystem.Instance.Emit(EEventName.MoraleProgressScoreUpdate);
		EventSystem.Instance.Emit(EEventName.RedDotUpdateMoraleScoreBox);
		ActivityMoraleController.Instance.RefreshActivityRedDot();
	}

	private void CheckProgressScoreEnd(int currentScore)
	{
		if (ProgressRewardList.Count > 0)
		{
			MoraleProgressRewardData moraleProgressRewardData = ProgressRewardList[ProgressRewardList.Count - 1];
			if (moraleProgressRewardData.TargetScore <= currentScore)
			{
				moraleProgressRewardData.IsInCurrentStage = true;
			}
		}
	}

	public void UpdateProgressScoreByFlag(int add, int? targetNum = null)
	{
		UpdateProgressScoreByKey("Morale_title_27", add, targetNum);
	}

	public void UpdateProgressScoreByBox(int add, int? targetNum = null)
	{
		UpdateProgressScoreByKey("Morale_title_28", add, targetNum);
	}

	private void UpdateProgressScoreByKey(string key, int add, int? targetNum = null)
	{
		if (ProgressRewardList.Count > 0)
		{
			int num = (targetNum ?? GetCurrentProgressScore()) - add;
			List<MoraleAreaProgressData> list = new List<MoraleAreaProgressData>();
			for (int i = 0; i < ProgressRewardList.Count; i++)
			{
				MoraleProgressRewardData moraleProgressRewardData = ProgressRewardList[i];
				list.Add(new MoraleAreaProgressData
				{
					TargetScore = moraleProgressRewardData.TargetScore,
					LastTargetScore = moraleProgressRewardData.LastTargetScore,
					StartScore = num
				});
			}
			UiManager.Instance.OpenView(EUiViewName.MoraleAreaProgressTips, new MoraleAreaProgressTips.Params
			{
				StartNum = num,
				AddNum = add,
				SourceDescKey = key,
				InfoList = list,
				IsMultipleView = true
			});
		}
	}

	public void CheckProgressScoreChange(int id, int add, int? targetNum = null)
	{
		UpdateProgressScore();
		if (IsProgressScoreFlag(id))
		{
			UpdateProgressScoreByFlag(add, targetNum);
		}
		else if (IsProgressScoreBox(id))
		{
			UpdateProgressScoreByBox(add, targetNum);
		}
	}

	public float GetStageProgressPercent(MoraleProgressRewardData data)
	{
		int currentProgressScore = GetCurrentProgressScore();
		int lastTargetScore = data.LastTargetScore;
		if (lastTargetScore >= currentProgressScore)
		{
			return 0f;
		}
		return (float)(currentProgressScore - lastTargetScore) / (float)(data.TargetScore - lastTargetScore);
	}

	public bool IsOccupyAllArea()
	{
		if (AreaDataList.Count <= 0)
		{
			return false;
		}
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			if (!AreaDataList[i].IsAllUiFlagActive())
			{
				return false;
			}
		}
		return true;
	}

	public bool IsRichTargetMoraleLv(int targetLv)
	{
		return GetSumMoraleLv() >= targetLv;
	}

	public List<IMoraleBuffAddItemData> GetAllRoleAttrAddList()
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		int num = MoraleBattleModel.Instance?.GetMoraleLevel() ?? 0;
		int num2 = MoraleBattleModel.Instance?.GetTempMoraleLevel() ?? 0;
		int num3 = num + num2;
		Nullable val = MoraleConfig.Instance?.GetRoleAttrAddConfigByLv(num3);
		if (!val.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("士气等级", num);
			buffer[1] = ("临时士气等级", num2);
			buffer[2] = ("总士气等级", num3);
			instance.Error((ELogModule)277, (ELogAuthor)70, "通过士气等级得到属性成长配置-未找到", (ReadOnlySpan<(string, object)>)buffer);
			return new List<IMoraleBuffAddItemData>();
		}
		IReadOnlyList<int> allAttrAddIdList = MoraleConfig.Instance.GetAllAttrAddIdList();
		int[] array = new int[3];
		MoraleRoleGrowth value = val.Value;
		array[0] = value.LifeMaxRatio;
		value = val.Value;
		array[1] = value.AtkRatio;
		value = val.Value;
		array[2] = value.DefRatio;
		int[] array2 = array;
		List<IMoraleBuffAddItemData> list = new List<IMoraleBuffAddItemData>();
		int num4 = 10000;
		for (int i = 0; i < array2.Length; i++)
		{
			int num5 = array2[i];
			if (num5 > num4)
			{
				int id = allAttrAddIdList[i];
				Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(id);
				MoraleBuffAddItemData moraleBuffAddItemData = new MoraleBuffAddItemData();
				object obj;
				PropertyIndex valueOrDefault;
				if (!propertyIndexInfo.HasValue)
				{
					obj = null;
				}
				else
				{
					valueOrDefault = propertyIndexInfo.GetValueOrDefault();
					obj = valueOrDefault.Icon;
				}
				if (obj == null)
				{
					obj = "";
				}
				moraleBuffAddItemData.IconPath = (string)obj;
				object obj2;
				if (!propertyIndexInfo.HasValue)
				{
					obj2 = null;
				}
				else
				{
					valueOrDefault = propertyIndexInfo.GetValueOrDefault();
					obj2 = valueOrDefault.Name;
				}
				if (obj2 == null)
				{
					obj2 = "";
				}
				moraleBuffAddItemData.NameKey = (string)obj2;
				moraleBuffAddItemData.Value = $"+{(num5 - num4) / 100}%";
				list.Add(moraleBuffAddItemData);
			}
		}
		return list;
	}

	public MoraleBuffData GetStageBuffDataByLv(int lv)
	{
		for (int i = 0; i < BuffList.Count; i++)
		{
			MoraleBuffData moraleBuffData = BuffList[i];
			if (moraleBuffData.StartStageLv <= lv && moraleBuffData.EndStageLv >= lv)
			{
				return moraleBuffData;
			}
		}
		return BuffList[BuffList.Count - 1];
	}

	public MoraleBuffData GetStageBuffData()
	{
		return GetStageBuffDataByLv(GetSumMoraleLv());
	}

	public int GetSumMoraleLv()
	{
		int num = MoraleBattleModel.Instance?.GetMoraleLevel() ?? 0;
		int num2 = MoraleBattleModel.Instance?.GetTempMoraleLevel() ?? 0;
		return num + num2;
	}

	public IBattleUiHoverTipsC GetInTheBattleBuffInfo()
	{
		return new BattleUiHoverTipsC
		{
			TitleKey = "Morale_title_15",
			DescInfoList = new List<IBattleUiHoverTipsDescInfoC>
			{
				new BattleUiHoverTipsDescInfoC
				{
					DescKey = "Morale_title_23"
				}
			}
		};
	}

	public bool GetBattleIsShowBuff()
	{
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(CreatureModel.Instance.GetPlayerId());
		return ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerBuffComponent>() : null)?.HasBuff(GamePlayFinishTeamBuffId) ?? false;
	}

	public void CheckSumLevelChanged(int oldLevel, int newLevel)
	{
		List<MoraleBuffActiveTipsInfo> buffActiveTipsInfoListByLv = GetBuffActiveTipsInfoListByLv(oldLevel, newLevel);
		if (buffActiveTipsInfoListByLv.Count > 0)
		{
			for (int i = 0; i < buffActiveTipsInfoListByLv.Count; i++)
			{
				BuffActiveTipsList.Add(buffActiveTipsInfoListByLv[i]);
			}
			EUiViewName moraleBuffActiveTips = EUiViewName.MoraleBuffActiveTips;
			if (!UiManager.Instance.IsViewOpen(moraleBuffActiveTips))
			{
				UiManager.Instance.OpenView(moraleBuffActiveTips);
			}
		}
	}

	public List<MoraleBuffActiveTipsInfo> GetBuffActiveTipsInfoListByLv(int oldLevel, int newLevel)
	{
		if (oldLevel >= newLevel)
		{
			return new List<MoraleBuffActiveTipsInfo>();
		}
		List<MoraleBuffActiveTipsInfo> list = new List<MoraleBuffActiveTipsInfo>();
		for (int i = 0; i < BuffList.Count; i++)
		{
			MoraleBuffData moraleBuffData = BuffList[i];
			if (oldLevel < moraleBuffData.EndStageLv)
			{
				if (newLevel < moraleBuffData.EndStageLv)
				{
					break;
				}
				list.Add(new MoraleBuffActiveTipsInfo
				{
					BuffId = moraleBuffData.Id,
					State = moraleBuffData.GetActiveState()
				});
			}
		}
		return list;
	}

	public List<TrainingData> GetMoraleBuffDataList()
	{
		TrainingData item = new TrainingData
		{
			Icon = "SP_IconDeathExplore",
			NameId = "Morale_title_30"
		};
		TrainingData item2 = new TrainingData
		{
			Icon = "SP_IconDeathKillEnemy",
			NameId = "Morale_title_31"
		};
		TrainingData item3 = new TrainingData
		{
			Icon = "SP_IconDeathCapturePoint",
			NameId = "Morale_title_32"
		};
		return new List<TrainingData> { item3, item, item2 };
	}

	public bool IsExistAreaFlagRewardCanGet()
	{
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			if (AreaDataList[i].IsExistFlagRewardCanGet())
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAllAreaFlagRewardReceived()
	{
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			if (!AreaDataList[i].IsAllFlagRewardReceived())
			{
				return false;
			}
		}
		return true;
	}

	public bool IsAllAreaFlagActive()
	{
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			if (!AreaDataList[i].IsAllFlagActive())
			{
				return false;
			}
		}
		return true;
	}

	public bool IsProgressScoreReachTarget()
	{
		int scoreProgressRichValue = MoraleConfig.Instance.GetScoreProgressRichValue();
		if (GetCurrentProgressScore() < scoreProgressRichValue)
		{
			return false;
		}
		return !IsMoraleGameOver();
	}

	public bool IsMoraleGameOver()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		int moraleGameOverQuestId = MoraleConfig.Instance.GetMoraleGameOverQuestId();
		return (int)QuestNewModel.Instance.GetQuestState(moraleGameOverQuestId) >= 3;
	}

	public List<MoraleAreaPlotData> GetAllUnlockPlotList()
	{
		List<MoraleAreaPlotData> list = new List<MoraleAreaPlotData>();
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			list.AddRange(AreaDataList[i].GetUnlockPlotList());
		}
		if (list.Count > 2)
		{
			list = new List<MoraleAreaPlotData>(MathUtils.Instance.Shuffle<MoraleAreaPlotData>(list.ToArray()));
		}
		return list;
	}

	public List<MoraleAreaPlotData> GetAllNewUnlockPlotList()
	{
		List<MoraleAreaPlotData> list = new List<MoraleAreaPlotData>();
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			list.AddRange(AreaDataList[i].GetNewUnlockPlotList());
		}
		return list;
	}

	public void TryAddAreaBuffActiveState(int buffId)
	{
		if (!IsInitData)
		{
			CacheAreaBuffIdList.Add(buffId);
			return;
		}
		MoraleAreaData moraleAreaData = null;
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			if (AreaDataList[i].Config.BuffId == buffId)
			{
				moraleAreaData = AreaDataList[i];
				break;
			}
		}
		if (moraleAreaData != null && !moraleAreaData.IsNewActiveAreaBuff && !ActiveAreaBuffSet.Contains(moraleAreaData.Id))
		{
			moraleAreaData.SetNewActiveAreaBuff(isNewActive: true);
			UpdateAreaBuffActiveByAreaId(moraleAreaData.Id);
			if (ActiveAreaBuffSet.Count <= 0)
			{
				EventSystem.Instance.Emit(EEventName.RedDotUpdateMoraleAreaBuff);
				ActivityMoraleController.Instance.RefreshActivityRedDot();
			}
		}
	}

	public void CheckCacheAreaBuffIdList()
	{
		if (CacheAreaBuffIdList.Count > 0)
		{
			for (int i = 0; i < CacheAreaBuffIdList.Count; i++)
			{
				TryAddAreaBuffActiveState(CacheAreaBuffIdList[i]);
			}
			CacheAreaBuffIdList.Clear();
		}
	}

	public void CheckAreaBuffRedDotState()
	{
		bool flag = false;
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			if (AreaDataList[i].IsNewActiveAreaBuff)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			ClearNewActiveAreaBuff();
		}
	}

	public void UpdateAreaBuffActiveByAreaId(int areaId)
	{
		if (!TipsAreaBuffSet.Contains(areaId) && AreaDataMap.TryGetValue(areaId, out MoraleAreaData value))
		{
			string buffActiveDesc = value.Config.BuffActiveDesc;
			OpenViewAreaBuffActiveTips("Morale_title_38", buffActiveDesc);
			TipsAreaBuffSet.Add(areaId);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.MoraleTipsAreaBuff, TipsAreaBuffSet);
		}
	}

	public void OpenViewAreaBuffActiveTips(string titleKey, string descKey)
	{
		UiManager.Instance.OpenView(EUiViewName.MoraleAreaBuffActiveTips, new MoraleAreaBuffActiveTipsParams
		{
			TitleKey = titleKey,
			DescKey = descKey,
			IsMultipleView = true
		});
	}

	public void TrackAreaExploreBox(int areaId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!AreaDataMap.TryGetValue(areaId, out MoraleAreaData value) || !value.ExploreBoxIsAllGet())
		{
			UniTaskExtensions.Forget(MoraleController.Instance.RequestGetExplorerBoxTrackList(areaId));
		}
	}

	public void ProtoMoraleTreasureBoxTraceResponse(MoraleTreasureBoxTraceResponse response)
	{
		int[] array = new int[response.EntityIds.Count];
		response.EntityIds.CopyTo(array, 0);
		ExploreBoxEntityIds = array;
		if (response.EntityIds.Count > 0)
		{
			CalcExploreBoxDistance();
			OpenMapTrackExploreBox();
		}
	}

	public void OpenMapTrackExploreBox(int? entityId = null)
	{
		int? num = entityId ?? ((ExploreBoxEntityIds != null && ExploreBoxEntityIds.Length != 0) ? new int?(ExploreBoxEntityIds[0]) : ((int?)null));
		if (num.HasValue)
		{
			EMarkType markType = EMarkType.MoraleExploreBox;
			int configId = 7591;
			int num2 = MapModel.Instance.CreateDyMarkByEntity(num.Value, markType, configId, 8);
			MapController.Instance.RequestTrackMapMark(new TrackMapMarkParams
			{
				MarkType = markType,
				MarkId = num2,
				Track = true,
				TrackMode = ETrackMapMarkMode.Local
			});
			WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, new WorldMapViewOpenParams
			{
				MarkId = num2,
				MarkType = markType
			});
		}
	}

	public void CheckExplorerBoxOpen(int entityId)
	{
		int? num = CreatureModel.Instance?.GetCreaturePbDataId(entityId);
		if (ExploreBoxEntityIds == null || ExploreBoxEntityIds.Length == 0 || ExploreBoxEntityIds[0] != num)
		{
			if (ExploreBoxEntityIds == null)
			{
				return;
			}
			int num2 = -1;
			for (int i = 0; i < ExploreBoxEntityIds.Length; i++)
			{
				if (ExploreBoxEntityIds[i] == num)
				{
					num2 = i;
					break;
				}
			}
			if (num2 >= 0)
			{
				List<int> list = new List<int>(ExploreBoxEntityIds);
				list.RemoveAt(num2);
				ExploreBoxEntityIds = list.ToArray();
			}
			return;
		}
		List<int> list2 = new List<int>(ExploreBoxEntityIds);
		list2.RemoveAt(0);
		ExploreBoxEntityIds = list2.ToArray();
		if (ExploreBoxEntityIds.Length != 0)
		{
			CalcExploreBoxDistance();
			OpenMapTrackExploreBox();
			return;
		}
		TrackMapMarkParams curTrackMark = MapModel.Instance.GetCurTrackMark();
		if (curTrackMark != null && curTrackMark.MarkType == EMarkType.MoraleExploreBox)
		{
			MapController.Instance.RequestTrackMapMark(new TrackMapMarkParams
			{
				MarkType = EMarkType.MoraleExploreBox,
				MarkId = curTrackMark.MarkId,
				Track = false,
				TrackMode = ETrackMapMarkMode.Local
			});
		}
	}

	public void CalcExploreBoxDistance()
	{
		if (ExploreBoxEntityIds == null || ExploreBoxEntityIds.Length < 2)
		{
			return;
		}
		int num = 1000;
		int mapConfigId = 8;
		Vector playerPosition = WorldMapModel.Instance.GetPlayerPosition();
		playerPosition.DivisionEqual((double)num);
		double num2 = double.MaxValue;
		int num3 = 0;
		for (int i = 0; i < ExploreBoxEntityIds.Length; i++)
		{
			Vector entityPosition = WorldMapModel.Instance.GetEntityPosition(ExploreBoxEntityIds[i], mapConfigId);
			entityPosition.DivisionEqual((double)(num * 100));
			double num4 = Vector.DistSquared(playerPosition, entityPosition);
			if (num4 < num2)
			{
				num2 = num4;
				num3 = i;
			}
		}
		if (num3 > 0)
		{
			int item = ExploreBoxEntityIds[num3];
			List<int> list = new List<int>(ExploreBoxEntityIds);
			list.RemoveAt(num3);
			list.Insert(0, item);
			ExploreBoxEntityIds = list.ToArray();
		}
	}

	public void TestSetOccupyAllArea()
	{
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			IReadOnlyList<MoraleAreaFlagData> uiFlagList = AreaDataList[i].GetUiFlagList();
			for (int j = 0; j < uiFlagList.Count; j++)
			{
				uiFlagList[j].SetActiveState(isActive: true);
			}
		}
		AreaDataList[0].GetUiFlagList()[0].SetNewUnlockState(isNewUnlock: true);
	}

	public int GetAllHighMonsterProgress()
	{
		int num = 0;
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			num += AreaDataList[i].GetHighMonsterProgress();
		}
		return num;
	}

	public int GetAllHighMonsterProgressExcludeNew()
	{
		int num = 0;
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			num += AreaDataList[i].GetHighMonsterProgressExcludeNew();
		}
		return num;
	}

	public int GetAllHighMonsterTotal()
	{
		int num = 0;
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			num += AreaDataList[i].GetHighMonsterTotal();
		}
		return num;
	}

	public MoraleAreaData? GetRecommendHighFlagUnActiveArea()
	{
		for (int i = 0; i < AreaDataList.Count; i++)
		{
			if (AreaDataList[i].HighDifficultyFlagSomeUnActive())
			{
				return AreaDataList[i];
			}
		}
		return null;
	}

	[Conditional("DEBUG")]
	public void LogInfo()
	{
	}

	public static MoraleModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MoraleModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoraleModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
