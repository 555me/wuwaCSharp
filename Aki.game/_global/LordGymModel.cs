using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.GI;
using CSharpScript.Game.Common;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Render;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Model(0)]
public class LordGymModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateLordGymThirdBossSequence_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymModel _003C_003E4__this;

		public bool isStart;

		private Awaiter<ULevelSequence> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Expected Obj, but got Unknown
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			LordGymModel lordGymModel = _003C_003E4__this;
			try
			{
				Awaiter<ULevelSequence> val;
				if (num != 0)
				{
					lordGymModel.DestroyLordGymThirdBossSequenceActor();
					val = new LoadAsyncPromise<ULevelSequence>("/Game/Aki/Sequence/LevelA_Seq/POI/03/P0038/P0038_Cam001.P0038_Cam001", (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULevelSequence>, _003CCreateLordGymThirdBossSequence_003Ed__54>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ULevelSequence result = val.GetResult();
				if (result != null && (lordGymModel.LordGymThirdBossSequenceActor == null || !((UnrealObject)lordGymModel.LordGymThirdBossSequenceActor).IsValid()))
				{
					ALevelSequenceActor lordGymThirdBossSequenceActor = null;
					ULevelSequencePlayer.CreateLevelSequencePlayer((UObject)(object)GlobalData.World, result, new FMovieSceneSequencePlaybackSettings(), ref lordGymThirdBossSequenceActor);
					lordGymModel.LordGymThirdBossSequenceActor = lordGymThirdBossSequenceActor;
					FMovieSceneSequencePlaybackSettings val2 = new FMovieSceneSequencePlaybackSettings();
					val2.bRestoreState = false;
					val2.bPauseAtEnd = true;
					lordGymModel.LordGymThirdBossSequenceActor.PlaybackSettings = val2;
					((AActor)lordGymModel.LordGymThirdBossSequenceActor).SetTickableWhenPaused(true);
					lordGymModel.LordGymThirdBossSequenceActor.SetSequence(result);
					lordGymModel.PlaybackPosition(isStart);
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterLordGymThirdBossScene_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymModel _003C_003E4__this;

		public bool isStart;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymModel lordGymModel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = lordGymModel.CreateLordGymThirdBossSequence(isStart);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterLordGymThirdBossScene_003Ed__55>(ref val2, ref this);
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
				UKuroGISystem kuroGISystem = UKuroGISystem.GetKuroGISystem(GlobalData.World);
				if (kuroGISystem != null)
				{
					BP_GlobalGI_C bP_GlobalGI_C = kuroGISystem.GetKuroGlobalGIActor() as BP_GlobalGI_C;
					bP_GlobalGI_C.UINeedLerpData = true;
					if (bP_GlobalGI_C.GlobalUiScenePostProcess != null)
					{
						((UPostProcessComponent)bP_GlobalGI_C.GlobalUiScenePostProcess).bEnabled = false;
					}
					if (bP_GlobalGI_C.GlobalPostProcessVolume != null)
					{
						bP_GlobalGI_C.GlobalPostProcessVolume.bIsUISceneRendering = true;
					}
				}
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

	protected Dictionary<int, int>? LordId2EntranceIdMap;

	public List<int> UnLockLordGym = new List<int>();

	public List<int> ReadLoadGymIds = new List<int>();

	public List<int> FirstUnLockLordGym = new List<int>();

	public int EntranceEntityId;

	public int EntranceSetId;

	public int EntryChallengeId;

	public int LastChallengeLordEntranceId;

	public int CurrentChallengeLordGymId;

	public bool IsDeadInChallenge;

	public int LastChallengeLordId;

	public bool SkipBossSelectInFlow;

	public bool LastChallengeEntryFromGuide;

	public bool IsCurrentChallengeFromGuide;

	public Dictionary<int, LordGymPassRecord> LordGymRecord = new Dictionary<int, LordGymPassRecord>();

	public Dictionary<int, int> LordGymGroupPassDiff = new Dictionary<int, int>();

	public List<LordGymEntranceInfo> LordGymEntranceInfo = new List<LordGymEntranceInfo>();

	public List<int> LordGymEntrancesWithNewTag = new List<int>();

	public List<int>? NewLordGymEntranceIdRecord;

	public FTransform CacheTransform;

	public FVector CacheLocation;

	public FRotator CacheRotator;

	public FVector CacheScale;

	private ALevelSequenceActor? LordGymThirdBossSequenceActor;

	private int Third5SceneEffectHandle;

	private int FourthSceneEffectHandle;

	private readonly FTransformDouble Third5SceneEffectTransform;

	private readonly FTransformDouble FourthSceneEffectTransform;

	private static LordGymModel? _Instance;

	public static LordGymModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		LordId2EntranceIdMap = new Dictionary<int, int>();
		foreach (LordGymEntrance item in LordGymConfig.Instance.GetLordGymEntranceAllConfig())
		{
			LordGymEntrance current = item;
			int[] array = current.LordGymList();
			foreach (int key in array)
			{
				LordId2EntranceIdMap.Add(key, current.Id);
			}
		}
		return true;
	}

	public bool GetLordGymIsUnLock(int lordId)
	{
		return UnLockLordGym.Contains(lordId);
	}

	public bool IsLordGymUnlockedByGroup(int lordId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(lordId);
		if (!lordGymConfig.HasValue)
		{
			return false;
		}
		Dictionary<int, int> lordGymGroupPassDiff = LordGymGroupPassDiff;
		LordGym value = lordGymConfig.Value;
		if (!lordGymGroupPassDiff.TryGetValue(value.FilterType, out var value2))
		{
			return false;
		}
		value = lordGymConfig.Value;
		return value.Difficulty <= value2 + 1;
	}

	public void UpdateLordGymGroupInfos(List<LordGymGroupInfo>? infos)
	{
		LordGymGroupPassDiff.Clear();
		if (infos == null)
		{
			return;
		}
		foreach (LordGymGroupInfo info in infos)
		{
			LordGymGroupPassDiff[info.GroupId] = info.PassDiff;
		}
	}

	public bool GetLordGymHasRead(int lordId)
	{
		return ReadLoadGymIds.Contains(lordId);
	}

	public void ReadLordGym(int lordId)
	{
		ReadLoadGymIds.Add(lordId);
	}

	public int[]? GetLordGymEntranceList(int lordEntranceId)
	{
		return LordGymConfig.Instance.GetLordGymEntranceLordList(lordEntranceId);
	}

	public bool GetLastGymFinish(int lordId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		LordGym value = LordGymConfig.Instance.GetLordGymConfig(lordId).Value;
		if (value.Difficulty <= 1)
		{
			return true;
		}
		if (IsLordGymUnlockedByGroup(lordId))
		{
			return true;
		}
		foreach (LordGym item in LordGymConfig.Instance.GetLordGymAllConfigByDifficulty(value.Difficulty - 1))
		{
			LordGym current = item;
			if (current.PlayId == value.PlayId)
			{
				return LordGymRecord.ContainsKey(current.Id);
			}
		}
		return false;
	}

	public int? GetNextGymId(int lordId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		LordGym value = LordGymConfig.Instance.GetLordGymConfig(lordId).Value;
		IReadOnlyList<LordGym> lordGymAllConfigByDifficulty = LordGymConfig.Instance.GetLordGymAllConfigByDifficulty(value.Difficulty + 1);
		if (lordGymAllConfigByDifficulty == null)
		{
			return null;
		}
		foreach (LordGym item in lordGymAllConfigByDifficulty)
		{
			LordGym current = item;
			if (current.PlayId == value.PlayId)
			{
				return current.Id;
			}
		}
		return null;
	}

	public bool GetLordGymIsFinish(int lordId)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (lordId == 0)
		{
			return false;
		}
		if (LordGymRecord.ContainsKey(lordId))
		{
			return true;
		}
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(lordId);
		if (!lordGymConfig.HasValue)
		{
			return false;
		}
		foreach (int key in LordGymRecord.Keys)
		{
			Nullable lordGymConfig2 = LordGymConfig.Instance.GetLordGymConfig(key);
			if (!lordGymConfig2.HasValue)
			{
				continue;
			}
			LordGym value = lordGymConfig2.Value;
			int playId = value.PlayId;
			value = lordGymConfig.Value;
			if (playId == value.PlayId)
			{
				value = lordGymConfig2.Value;
				int difficulty = value.Difficulty;
				value = lordGymConfig.Value;
				if (difficulty >= value.Difficulty)
				{
					return true;
				}
			}
		}
		return false;
	}

	public int? GetMarkIdByLordGymId(int gymId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (LordId2EntranceIdMap.TryGetValue(gymId, out var value))
		{
			Nullable lordGymEntranceConfig = LordGymConfig.Instance.GetLordGymEntranceConfig(value);
			if (!lordGymEntranceConfig.HasValue)
			{
				return null;
			}
			LordGymEntrance valueOrDefault = lordGymEntranceConfig.GetValueOrDefault();
			return valueOrDefault.MarkId;
		}
		return null;
	}

	public int GetEntranceIdByLordId(int lordId)
	{
		if (LordId2EntranceIdMap != null && LordId2EntranceIdMap.TryGetValue(lordId, out var value))
		{
			return value;
		}
		return 0;
	}

	public string? GetLordGymEntranceFinish(int gymEntranceId)
	{
		int? gymCanFightMaxLevelWithoutLockCondition = GetGymCanFightMaxLevelWithoutLockCondition(gymEntranceId);
		string text = GetHasFinishLord(gymEntranceId).ToString();
		int? num = gymCanFightMaxLevelWithoutLockCondition;
		return text + "/" + num;
	}

	public int GetHasFinishLord(int gymEntranceId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable lordGymEntranceConfig = LordGymConfig.Instance.GetLordGymEntranceConfig(gymEntranceId);
		if (!lordGymEntranceConfig.HasValue)
		{
			return 0;
		}
		LordGymEntrance value = lordGymEntranceConfig.Value;
		int[] array = value.LordGymList();
		int num = 0;
		int[] array2 = array;
		foreach (int lordId in array2)
		{
			if (GetLordGymIsFinish(lordId))
			{
				num++;
			}
		}
		return num;
	}

	public int? GetMaxDifficultyLordGymEntrance(int gymEntranceId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Nullable lordGymEntranceConfig = LordGymConfig.Instance.GetLordGymEntranceConfig(gymEntranceId);
		if (!lordGymEntranceConfig.HasValue)
		{
			return null;
		}
		int num = 0;
		LordGymEntrance value = lordGymEntranceConfig.Value;
		int[] array = value.LordGymList();
		foreach (int lordId in array)
		{
			Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(lordId);
			if (GetLordGymIsUnLock(lordId))
			{
				LordGym value2 = lordGymConfig.Value;
				if (value2.Difficulty > num)
				{
					value2 = lordGymConfig.Value;
					num = value2.Difficulty;
				}
			}
		}
		return num;
	}

	public int? GetMaxDifficultyLordGymEntranceCanFight(int gymEntranceId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		Nullable lordGymEntranceConfig = LordGymConfig.Instance.GetLordGymEntranceConfig(gymEntranceId);
		if (!lordGymEntranceConfig.HasValue)
		{
			return null;
		}
		int num = 1;
		LordGymEntrance value = lordGymEntranceConfig.Value;
		int[] array = value.LordGymList();
		foreach (int num2 in array)
		{
			Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(num2);
			LordGym value2 = lordGymConfig.Value;
			if (value2.Difficulty > 1 && GetLordGymIsUnLock(num2) && GetLordGymIsFinish(num2 - 1))
			{
				value2 = lordGymConfig.Value;
				if (value2.Difficulty > num)
				{
					value2 = lordGymConfig.Value;
					num = value2.Difficulty;
				}
			}
		}
		return num;
	}

	public int GetCanFightLordGym(bool isNewLordGym = false)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		foreach (int item in UnLockLordGym)
		{
			LordGym value = LordGymConfig.Instance.GetLordGymConfig(item).Value;
			bool lordGymIsUnLock = GetLordGymIsUnLock(item);
			bool flag = value.Difficulty == 1 || GetLordGymIsFinish(item - 1);
			bool lordGymIsFinish = GetLordGymIsFinish(item);
			if ((lordGymIsUnLock & flag) && !lordGymIsFinish)
			{
				return item;
			}
		}
		return 0;
	}

	public bool GetGymEntranceAllFinish(int gymEntranceId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable lordGymEntranceConfig = LordGymConfig.Instance.GetLordGymEntranceConfig(gymEntranceId);
		if (!lordGymEntranceConfig.HasValue)
		{
			return false;
		}
		LordGymEntrance value = lordGymEntranceConfig.Value;
		int[] array = value.LordGymList();
		foreach (int lordId in array)
		{
			if (!GetLordGymIsFinish(lordId))
			{
				return false;
			}
		}
		return true;
	}

	public int? GetGymCanFightMaxLevelWithoutLockCondition(int gymEntranceId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Nullable lordGymEntranceConfig = LordGymConfig.Instance.GetLordGymEntranceConfig(gymEntranceId);
		if (!lordGymEntranceConfig.HasValue)
		{
			return null;
		}
		int num = 1;
		LordGymEntrance value = lordGymEntranceConfig.Value;
		int[] array = value.LordGymList();
		foreach (int lordId in array)
		{
			Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(lordId);
			LordGym value2 = lordGymConfig.Value;
			if (value2.Difficulty > 1 && GetLordGymIsUnLock(lordId))
			{
				value2 = lordGymConfig.Value;
				if (value2.Difficulty > num)
				{
					value2 = lordGymConfig.Value;
					num = value2.Difficulty;
				}
			}
		}
		return num;
	}

	public int? GetGymCanFightMaxLevel(int gymEntranceId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Nullable lordGymEntranceConfig = LordGymConfig.Instance.GetLordGymEntranceConfig(gymEntranceId);
		if (!lordGymEntranceConfig.HasValue)
		{
			return null;
		}
		int num = 1;
		LordGymEntrance value = lordGymEntranceConfig.Value;
		int[] array = value.LordGymList();
		foreach (int lordId in array)
		{
			Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(lordId);
			LordGym value2 = lordGymConfig.Value;
			if (value2.Difficulty > 1)
			{
				value2 = lordGymConfig.Value;
				if (value2.Difficulty > num)
				{
					value2 = lordGymConfig.Value;
					num = value2.Difficulty;
				}
			}
		}
		return num;
	}

	public (int, int) GetLordGymCurrencyRewardAndTotalCount(int gymEntranceSetId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		LordGymEntranceSet value = ConfigLordGymEntranceSetById.GetConfig(gymEntranceSetId, true).Value;
		int[] array = value.LordEntranceList();
		int num = 0;
		int num2 = 0;
		LordGymConfig instance = LordGymConfig.Instance;
		ExchangeRewardConfig instance2 = ExchangeRewardConfig.Instance;
		int[] array2 = array;
		foreach (int lordEntranceId in array2)
		{
			LordGymEntrance value2 = instance.GetLordGymEntranceConfig(lordEntranceId).Value;
			int[] array3 = value2.LordGymList();
			foreach (int lordId in array3)
			{
				LordGym value3 = instance.GetLordGymConfig(lordId).Value;
				int rewardId = value3.RewardId;
				List<TItem> exchangeRewardPreviewRewardList = instance2.GetExchangeRewardPreviewRewardList(rewardId);
				bool lordGymIsFinish = GetLordGymIsFinish(lordId);
				foreach (TItem item in exchangeRewardPreviewRewardList)
				{
					if (item.ItemData.ItemId == 34 || item.ItemData.ItemId == 63 || item.ItemData.ItemId == 11 || item.ItemData.ItemId == 82)
					{
						if (lordGymIsFinish)
						{
							num += item.Count;
						}
						num2 += item.Count;
					}
				}
			}
		}
		return (num, num2);
	}

	public bool IsChallenging()
	{
		return CurrentChallengeLordGymId > 0;
	}

	public void InitNewLordGymEntranceIdRecord()
	{
		NewLordGymEntranceIdRecord = LocalStorage.GetPlayer<List<int>>(ELocalStoragePlayerKey.NewLordGymEntranceIdRecord) ?? new List<int>();
	}

	public void RecordNewLordGymEntrance(int entranceId)
	{
		if (NewLordGymEntranceIdRecord != null && !IsNewLordGymEntranceRecord(entranceId))
		{
			NewLordGymEntranceIdRecord.Add(entranceId);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.NewLordGymEntranceIdRecord, NewLordGymEntranceIdRecord);
		}
	}

	public bool IsNewLordGymEntranceRecord(int entranceId)
	{
		return NewLordGymEntranceIdRecord?.Contains(entranceId) ?? false;
	}

	public void PhraseEntranceInfo(List<LordGymEntranceInfo> info)
	{
		if (info == null)
		{
			return;
		}
		LordGymEntranceInfo.Clear();
		foreach (LordGymEntranceInfo item in info)
		{
			LordGymEntranceInfo lordGymEntranceInfo = new LordGymEntranceInfo();
			lordGymEntranceInfo.Phrase(item);
			LordGymEntranceInfo.Add(lordGymEntranceInfo);
		}
	}

	public List<int> GetLordGymEntranceWithNewTag()
	{
		LordGymEntrancesWithNewTag.Clear();
		foreach (LordGymEntranceInfo item in LordGymEntranceInfo)
		{
			double serverTime = TimeUtil.Instance.GetServerTime();
			if (serverTime >= item.EffectBeginTime && serverTime <= item.EffectEndTime)
			{
				LordGymEntrancesWithNewTag.Add(item.Id);
			}
		}
		return LordGymEntrancesWithNewTag;
	}

	public ALevelSequenceActor? GetLordGymThirdBossSequenceActor()
	{
		return LordGymThirdBossSequenceActor;
	}

	public void DestroyLordGymThirdBossSequenceActor()
	{
		if (LordGymThirdBossSequenceActor != null && ((UnrealObject)LordGymThirdBossSequenceActor).IsValid())
		{
			ULevelSequencePlayer sequencePlayer = LordGymThirdBossSequenceActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).Stop();
			}
			((AActor)LordGymThirdBossSequenceActor).K2_DestroyActor();
			LordGymThirdBossSequenceActor = null;
		}
	}

	protected void PlaybackPosition(bool isStart)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		if (LordGymThirdBossSequenceActor == null || !((UnrealObject)LordGymThirdBossSequenceActor).IsValid())
		{
			return;
		}
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroSceneInteractionActorSystem.StaticClass()));
		UKuroSceneInteractionActorSystem val = (UKuroSceneInteractionActorSystem)(object)((subsystem is UKuroSceneInteractionActorSystem) ? subsystem : null);
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("MonsterCase").Value, (ECollectActorType)1);
		if (actorWithTag != null && ((UnrealObject)actorWithTag).IsValid() && val != null)
		{
			val.SetSequenceWithTargetLevelActor(LordGymThirdBossSequenceActor, LordGymThirdBossSequenceActor.GetSequence(), actorWithTag);
		}
		UKuroSequenceRuntimeFunctionLibrary.SetSequenceInUiScene((UMovieSceneSequence)(object)LordGymThirdBossSequenceActor.GetSequence(), true);
		LordGymThirdBossSequenceActor.bOverrideInstanceData = true;
		UObject defaultInstanceData = LordGymThirdBossSequenceActor.DefaultInstanceData;
		UObject obj = ((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
		FTransform transformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(RenderModuleController.Instance.GetKuroCurrentUiSceneTransform().Value);
		((UDefaultLevelSequenceInstanceData)obj).TransformOrigin = transformOrigin;
		object obj2;
		if (!isStart)
		{
			ALevelSequenceActor? lordGymThirdBossSequenceActor = LordGymThirdBossSequenceActor;
			if (lordGymThirdBossSequenceActor == null)
			{
				obj2 = null;
			}
			else
			{
				ULevelSequencePlayer sequencePlayer = lordGymThirdBossSequenceActor.SequencePlayer;
				obj2 = ((sequencePlayer != null) ? ((UMovieSceneSequencePlayer)sequencePlayer).GetEndTime().Time : null);
			}
		}
		else
		{
			ALevelSequenceActor? lordGymThirdBossSequenceActor2 = LordGymThirdBossSequenceActor;
			if (lordGymThirdBossSequenceActor2 == null)
			{
				obj2 = null;
			}
			else
			{
				ULevelSequencePlayer sequencePlayer2 = lordGymThirdBossSequenceActor2.SequencePlayer;
				obj2 = ((sequencePlayer2 != null) ? ((UMovieSceneSequencePlayer)sequencePlayer2).GetStartTime().Time : null);
			}
		}
		FFrameTime val2 = (FFrameTime)obj2;
		if (!((UnrealScriptStructProxy)(object)val2 != (UnrealScriptStructProxy)null))
		{
			return;
		}
		FMovieSceneSequencePlaybackParams playbackPosition = new FMovieSceneSequencePlaybackParams
		{
			Frame = val2,
			PositionType = (EMovieScenePositionType)0,
			UpdateMethod = (EUpdatePositionMethod)0
		};
		ALevelSequenceActor? lordGymThirdBossSequenceActor3 = LordGymThirdBossSequenceActor;
		if (lordGymThirdBossSequenceActor3 != null)
		{
			ULevelSequencePlayer sequencePlayer3 = lordGymThirdBossSequenceActor3.SequencePlayer;
			if (sequencePlayer3 != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer3).SetPlaybackPosition(playbackPosition);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCreateLordGymThirdBossSequence_003Ed__54))]
	private UniTask CreateLordGymThirdBossSequence(bool isStart)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateLordGymThirdBossSequence_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isStart = isStart;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateLordGymThirdBossSequence_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnterLordGymThirdBossScene_003Ed__55))]
	public UniTask EnterLordGymThirdBossScene(bool isStart)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterLordGymThirdBossScene_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isStart = isStart;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterLordGymThirdBossScene_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ExitLordGymThirdBossScene()
	{
		UKuroGISystem kuroGISystem = UKuroGISystem.GetKuroGISystem(GlobalData.World);
		if (kuroGISystem != null)
		{
			BP_GlobalGI_C bP_GlobalGI_C = kuroGISystem.GetKuroGlobalGIActor() as BP_GlobalGI_C;
			bP_GlobalGI_C.UINeedLerpData = false;
			if (bP_GlobalGI_C.GlobalUiScenePostProcess != null)
			{
				((UPostProcessComponent)bP_GlobalGI_C.GlobalUiScenePostProcess).bEnabled = true;
			}
			if (bP_GlobalGI_C.GlobalPostProcessVolume != null)
			{
				bP_GlobalGI_C.GlobalPostProcessVolume.bIsUISceneRendering = false;
			}
		}
	}

	private void PreloadLordGymSceneEffect(int entranceId, FTransformDouble transform)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigLordGymEntranceById.GetConfig(entranceId, true);
		if (config.HasValue)
		{
			LordGymEntrance value = config.Value;
			if (!string.IsNullOrEmpty(value.LordUISceneEffect))
			{
				EffectSystem instance = EffectSystem.Instance;
				UWorld? world = GlobalData.World;
				Nullable transform2 = transform;
				value = config.Value;
				instance.SpawnEffect((UObject?)(object)world, in transform2, value.LordUISceneEffect, "LordGymSceneEffect", null, EEffectType.UiScene3D, null, null, null, prepare: true);
			}
		}
	}

	private void PlayLordGymSceneEffect(int entranceId, FTransformDouble transform, string audioEvent, ref int effectHandle)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (EffectSystem.Instance.IsValid(effectHandle))
		{
			EffectSystem.Instance.StopEffectById(effectHandle, "[LordGymModel.PlayLordGymSceneEffect]", immediately: true);
			effectHandle = 0;
		}
		Nullable config = ConfigLordGymEntranceById.GetConfig(entranceId, true);
		if (config.HasValue)
		{
			LordGymEntrance value = config.Value;
			if (!string.IsNullOrEmpty(value.LordUISceneEffect))
			{
				EffectSystem instance = EffectSystem.Instance;
				UWorld? world = GlobalData.World;
				Nullable transform2 = transform;
				value = config.Value;
				effectHandle = instance.SpawnEffect((UObject?)(object)world, in transform2, value.LordUISceneEffect, "LordGymSceneEffect", null, EEffectType.UiScene3D);
				AudioSystem.Instance.PostEvent(audioEvent);
				return;
			}
		}
		AudioSystem.Instance.PostEvent(audioEvent);
	}

	private void EnterLordGymBossScene()
	{
		UKuroGISystem kuroGISystem = UKuroGISystem.GetKuroGISystem(GlobalData.World);
		if (kuroGISystem != null && kuroGISystem.GetKuroGlobalGIActor() is BP_GlobalGI_C bP_GlobalGI_C)
		{
			bP_GlobalGI_C.UINeedLerpData = true;
			if (bP_GlobalGI_C.GlobalUiScenePostProcess != null)
			{
				((UPostProcessComponent)bP_GlobalGI_C.GlobalUiScenePostProcess).bEnabled = false;
			}
			if (bP_GlobalGI_C.GlobalPostProcessVolume != null)
			{
				bP_GlobalGI_C.GlobalPostProcessVolume.bIsUISceneRendering = true;
			}
		}
	}

	private void ExitLordGymBossScene(ref int effectHandle)
	{
		UKuroGISystem kuroGISystem = UKuroGISystem.GetKuroGISystem(GlobalData.World);
		if (kuroGISystem != null && kuroGISystem.GetKuroGlobalGIActor() is BP_GlobalGI_C bP_GlobalGI_C)
		{
			bP_GlobalGI_C.UINeedLerpData = false;
			if (bP_GlobalGI_C.GlobalUiScenePostProcess != null)
			{
				((UPostProcessComponent)bP_GlobalGI_C.GlobalUiScenePostProcess).bEnabled = true;
			}
			if (bP_GlobalGI_C.GlobalPostProcessVolume != null)
			{
				bP_GlobalGI_C.GlobalPostProcessVolume.bIsUISceneRendering = false;
			}
			if (EffectSystem.Instance.IsValid(effectHandle))
			{
				EffectSystem.Instance.StopEffectById(effectHandle, "[LordGymModel.ExitLordGymBossScene]", immediately: true);
				effectHandle = 0;
			}
		}
	}

	public void PreloadThird5SceneEffect(int entranceId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		PreloadLordGymSceneEffect(entranceId, Third5SceneEffectTransform);
	}

	public void PlayThird5SceneEffect(int entranceId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		PlayLordGymSceneEffect(entranceId, Third5SceneEffectTransform, "play_ui_daoguan_3_5_efx_scene", ref Third5SceneEffectHandle);
	}

	public void EnterLordGymThird5BossScene()
	{
		EnterLordGymBossScene();
	}

	public void ExitLordGymThird5BossScene()
	{
		ExitLordGymBossScene(ref Third5SceneEffectHandle);
	}

	public void PreloadFourthSceneEffect(int entranceId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		PreloadLordGymSceneEffect(entranceId, FourthSceneEffectTransform);
	}

	public void PlayFourthSceneEffect(int entranceId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		PlayLordGymSceneEffect(entranceId, FourthSceneEffectTransform, "play_ui_lordgym40_scene", ref FourthSceneEffectHandle);
	}

	public void EnterLordGymFourthBossScene()
	{
		EnterLordGymBossScene();
	}

	public void ExitLordGymFourthBossScene()
	{
		ExitLordGymBossScene(ref FourthSceneEffectHandle);
	}

	public void EnterLordGymFirstBossScene()
	{
		UKuroGISystem kuroGISystem = UKuroGISystem.GetKuroGISystem(GlobalData.World);
		if (kuroGISystem != null)
		{
			BP_GlobalGI_C bP_GlobalGI_C = kuroGISystem.GetKuroGlobalGIActor() as BP_GlobalGI_C;
			bP_GlobalGI_C.UINeedLerpData = true;
			if (bP_GlobalGI_C.GlobalUiScenePostProcess != null)
			{
				((UPostProcessComponent)bP_GlobalGI_C.GlobalUiScenePostProcess).bEnabled = false;
			}
			if (bP_GlobalGI_C.GlobalPostProcessVolume != null)
			{
				bP_GlobalGI_C.GlobalPostProcessVolume.bIsUISceneRendering = true;
			}
		}
	}

	public void ExitLordGymFirstBossScene()
	{
		UKuroGISystem kuroGISystem = UKuroGISystem.GetKuroGISystem(GlobalData.World);
		if (kuroGISystem != null)
		{
			BP_GlobalGI_C bP_GlobalGI_C = kuroGISystem.GetKuroGlobalGIActor() as BP_GlobalGI_C;
			bP_GlobalGI_C.UINeedLerpData = false;
			if (bP_GlobalGI_C.GlobalUiScenePostProcess != null)
			{
				((UPostProcessComponent)bP_GlobalGI_C.GlobalUiScenePostProcess).bEnabled = true;
			}
			if (bP_GlobalGI_C.GlobalPostProcessVolume != null)
			{
				bP_GlobalGI_C.GlobalPostProcessVolume.bIsUISceneRendering = false;
			}
		}
	}

	public static LordGymModel GetOrCreateInstance()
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
		_Instance = new LordGymModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LordGymModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public LordGymModel()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		FRotator val = new FRotator(0f, 0f, 0f);
		FVectorDouble val2 = new FVectorDouble(0.0, 0.0, 0.0);
		FVectorDouble val3 = new FVectorDouble(1.0, 1.0, 1.0);
		FVector val4 = FVectorDouble.op_Implicit(ref val3);
		Third5SceneEffectTransform = new FTransformDouble(ref val, ref val2, ref val4);
		val = new FRotator(0f, 0f, 0f);
		val2 = new FVectorDouble(0.0, 0.0, 0.0);
		val3 = new FVectorDouble(1.0, 1.0, 1.0);
		val4 = FVectorDouble.op_Implicit(ref val3);
		FourthSceneEffectTransform = new FTransformDouble(ref val, ref val2, ref val4);
		((ModelBase)this)._002Ector();
	}
}
