using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

[Model(0)]
public class PhantomArenaBattleModel : ModelBase
{
	public PhantomBattleEnterCtx? LoadingConfig;

	public int InstId;

	public PhantomArenaReplaceCardData ReplaceCardData;

	public PhantomArenaOwnData OwnData;

	public PhantomArenaOpponentData OpponentData;

	public PhantomArenaBattleData BattleData;

	public PhantomArenaBuffEffectData BuffEffectData;

	public PhantomArenaSelectCardData SelectCardData;

	public bool IsNeedShowTimeEndConfirm = true;

	private int RoundInternal;

	private int SpeedUpIndex;

	private readonly List<float> SpeedList;

	private bool IsInBattle;

	private bool TurnCountResultEnd;

	private PhantomBattleDealCardNotify? PhantomBattleDealCardNotify;

	private PhantomBattleBoardSettleNotify? PhantomBattleSettleNotify;

	private bool PhantomTagInited;

	private readonly Dictionary<int, int> PhantomTagMap = new Dictionary<int, int>();

	private int ChallengeIdInternal;

	public bool IsOldBvb;

	public bool IsBattleLoading;

	public int CurrentLoading;

	private readonly Dictionary<int, int> WaitCallCardIdMap = new Dictionary<int, int>();

	private readonly Dictionary<int, int> WaitReconstructCardIdMap = new Dictionary<int, int>();

	private static PhantomArenaBattleModel? _Instance;

	public int Round => RoundInternal;

	public int ChallengeId => ChallengeIdInternal;

	public static PhantomArenaBattleModel Instance => _Instance;

	public PhantomArenaBattleModel()
	{
		SpeedList = new List<float>(CommonConfig.Instance.GetPhantomArenaBattleSpeed());
	}

	public void InitData()
	{
		RoundInternal = 1;
		ReplaceCardData = new PhantomArenaReplaceCardData();
		OwnData = new PhantomArenaOwnData();
		OpponentData = new PhantomArenaOpponentData();
		BattleData = new PhantomArenaBattleData();
		BuffEffectData = new PhantomArenaBuffEffectData();
		SelectCardData = new PhantomArenaSelectCardData();
	}

	public void SetChallengeId(int challengeId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		ChallengeIdInternal = challengeId;
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
		Nullable activityConfig = ActivityConfig.Instance.GetActivityConfig(phantomBattleChallenge.ActivityId);
		int isOldBvb;
		if (!activityConfig.HasValue)
		{
			isOldBvb = 0;
		}
		else
		{
			Activity valueOrDefault = activityConfig.GetValueOrDefault();
			isOldBvb = ((valueOrDefault.Type == 52) ? 1 : 0);
		}
		IsOldBvb = (byte)isOldBvb != 0;
	}

	public void SetRound(int round)
	{
		RoundInternal = round;
		EventSystem.Instance.Emit(EEventName.RefreshRound);
	}

	public void SetReplaceCardToHandCard(PhantomBattleDealCardReplaceResponse response)
	{
		ReplaceCardData.ClearReplaceCardData();
		OwnData.RefreshCardLibraryNum(response.CurCardLibraryNum);
		PhantomBattleHandCardInfo[] array = new PhantomBattleHandCardInfo[response.PhantomBattleHandCardInfos.Count];
		response.PhantomBattleHandCardInfos.CopyTo(array, 0);
		OwnData.InitHandData(array);
		EventSystem.Instance.Emit(EEventName.ReplaceCardFinish);
	}

	public void SetReplaceCardToHandCardWithoutChange(IReadOnlyList<PhantomBattleHandCardInfo> dataList)
	{
		PhantomBattleHandCardInfo[] array = new PhantomBattleHandCardInfo[dataList.Count];
		for (int i = 0; i < dataList.Count; i++)
		{
			array[i] = dataList[i];
		}
		OwnData.InitHandData(array);
	}

	public void RefreshFighterAttr(int fightId, Dictionary<int, int> battleAttrMap)
	{
		if (fightId == OwnData.FightId)
		{
			OwnData.RefreshBattleAttr(battleAttrMap);
			return;
		}
		if (fightId == OpponentData.FightId)
		{
			OpponentData.RefreshBattleAttr(battleAttrMap);
			return;
		}
		OpponentData.RefreshCardAttr(fightId, battleAttrMap);
		OwnData.RefreshCardAttr(fightId, battleAttrMap);
	}

	public void InitTaskData(IReadOnlyList<PhantomBattleGamerFourCTaskInfo> dataList)
	{
		foreach (PhantomBattleGamerFourCTaskInfo data in dataList)
		{
			if (data.GamerIndex == 0)
			{
				OpponentData.InitTaskData(data);
			}
			else
			{
				OwnData.InitTaskData(data);
			}
		}
	}

	public void InitFieldData()
	{
		OpponentData.InitFieldData();
		OwnData.InitFieldData();
	}

	public void InitRecycleData()
	{
		OpponentData.InitRecycleData();
		OwnData.InitRecycleData();
	}

	public void RefreshFieldAndRecycleLockData(IReadOnlyList<AreaSealInfo> sealInfos)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		foreach (AreaSealInfo sealInfo in sealInfos)
		{
			if ((int)sealInfo.AreaType == 0)
			{
				if (sealInfo.UId == OpponentData.FightId)
				{
					OpponentData.RefreshRecycleLockData(sealInfo.UnLockRound);
				}
				else
				{
					OwnData.RefreshRecycleLockData(sealInfo.UnLockRound);
				}
			}
			else if ((int)sealInfo.AreaType == 1)
			{
				if (sealInfo.UId == OpponentData.FightId)
				{
					OpponentData.RefreshFieldLockData(sealInfo.UnLockRound);
				}
				else
				{
					OwnData.RefreshFieldLockData(sealInfo.UnLockRound);
				}
			}
		}
	}

	public void RefreshTaskData(IReadOnlyList<PhantomBattleGamerFourCTaskInfo> dataList)
	{
		foreach (PhantomBattleGamerFourCTaskInfo data in dataList)
		{
			if (data.GamerIndex == 0)
			{
				OpponentData.RefreshTaskData(data);
			}
			else if (data.GamerIndex == 1)
			{
				OwnData.RefreshTaskData(data);
			}
		}
	}

	public bool CheckSkillEnoughCost(int skillId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int battleStatusValue = OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)2);
		PhantomBattleSkill phantomBattleSkillConfig = PhantomArenaConfig.Instance.GetPhantomBattleSkillConfig(skillId);
		int costConsume = phantomBattleSkillConfig.CostConsume;
		if (battleStatusValue - costConsume >= 0)
		{
			return true;
		}
		return false;
	}

	public List<int> GetFightIdList(List<int> cardIdList)
	{
		List<int> list = new List<int>();
		list.AddRange(OwnData.GetFightIdList(cardIdList));
		list.AddRange(OpponentData.GetFightIdList(cardIdList));
		return list;
	}

	public void SetSpeedUp()
	{
		SpeedUpIndex++;
		if (SpeedUpIndex >= SpeedList.Count)
		{
			SpeedUpIndex = 0;
		}
		ApplySpeedUp();
	}

	public void ApplySpeedUp()
	{
		if (IsInBattle)
		{
			GameModeController.Instance.SetTimeDilation(SpeedList[SpeedUpIndex], ETimeDilationType.PhantomBattleArena);
			ApplySpeedBuff(SpeedList[SpeedUpIndex]);
		}
	}

	public float GetSpeedUpText()
	{
		if (SpeedUpIndex < SpeedList.Count)
		{
			return SpeedList[SpeedUpIndex];
		}
		return 1f;
	}

	public void SetNormalSpeed()
	{
		ApplySpeedBuff(1f);
		GameModeController.Instance.SetTimeDilation(1f, ETimeDilationType.PhantomBattleArena);
	}

	protected void ApplySpeedBuff(float speed)
	{
		float timeScale = 1f / speed;
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null && ((UnrealObject)baseCharacter).IsValid())
		{
			int entityId = baseCharacter.EntityId;
			EntitySystem.Instance.GetComponent<PawnTimeScaleComponent>(entityId)?.SetForeverTimeScale(ETimeScaleSourceType.PhantomArenaBattle, timeScale);
		}
	}

	public void SetIsInBattle(bool inBattle)
	{
		IsInBattle = inBattle;
		if (inBattle)
		{
			SetTurnCountResultEnd(value: false);
			SetDealCardNotify(null);
			SetPhantomBattleBoardSettleNotify(null);
			ApplySpeedUp();
		}
		else
		{
			SetNormalSpeed();
		}
	}

	public bool GetTurnCountResultEnd()
	{
		return TurnCountResultEnd;
	}

	public void SetTurnCountResultEnd(bool value)
	{
		TurnCountResultEnd = value;
	}

	public void SetDealCardNotify(PhantomBattleDealCardNotify? notify)
	{
		PhantomBattleDealCardNotify = notify;
	}

	public void SetPhantomBattleBoardSettleNotify(PhantomBattleBoardSettleNotify? notify)
	{
		PhantomBattleSettleNotify = notify;
		if (notify != null)
		{
			EventSystem.Instance.Emit(EEventName.PhantomBattleBoardSettleNotify);
		}
	}

	public PhantomBattleDealCardNotify? GetDealCardNotify()
	{
		return PhantomBattleDealCardNotify;
	}

	public PhantomBattleBoardSettleNotify? GetPhantomBattleSettleNotify()
	{
		return PhantomBattleSettleNotify;
	}

	public void TryPhantomBattleDealCardNotify()
	{
		SetTurnCountResultEnd(value: true);
		PhantomBattleDealCardNotify dealCardNotify = GetDealCardNotify();
		PhantomBattleBoardSettleNotify phantomBattleSettleNotify = GetPhantomBattleSettleNotify();
		Log instance = Log.Instance;
		(string, object) reference = ("canNext", dealCardNotify != null || phantomBattleSettleNotify != null);
		instance.Info((ELogModule)272, (ELogAuthor)78, "声骸竞技场BvB结算表现结束", new ReadOnlySpan<(string, object)>(in reference));
		if (dealCardNotify != null)
		{
			PhantomArenaBattleController.PhantomBattleDealCardNotify((IMessage?)(object)dealCardNotify, null);
		}
		else if (phantomBattleSettleNotify != null)
		{
			PhantomArenaBattleController.TriggerPhantomBattleBoardSettle();
		}
	}

	public void OnClickExitButtonConfirm()
	{
		SetIsInBattle(inBattle: false);
		AudioSystem.Instance.ExecuteAction("play_music_arena_battle", (EAudioActionType)0, (Nullable)null);
	}

	public Dictionary<int, int> GetPhantomTagMap()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (PhantomTagInited)
		{
			return PhantomTagMap;
		}
		PhantomTagInited = true;
		foreach (PhantomBattleFactor item in PhantomArenaConfig.Instance.GetPhantomBattleAllFactor())
		{
			PhantomBattleFactor current = item;
			if (!current.IsBeforeBattle && !StringUtils.IsBlank(current.Tag))
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(current.Tag);
				PhantomTagMap[tagIdByName] = current.Id;
			}
		}
		return PhantomTagMap;
	}

	public void AddWaitCallCardIdList(List<int> cardIdList)
	{
		foreach (int cardId in cardIdList)
		{
			PhantomCardData battleCardByCardId = OwnData.GetBattleCardByCardId(cardId);
			WaitCallCardIdMap[cardId] = battleCardByCardId.Index;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("CardIdList", cardIdList);
		buffer[1] = ("WaitCallCardIdMap", WaitCallCardIdMap.Count);
		instance.Info((ELogModule)272, (ELogAuthor)10, "添加等待召唤卡牌ID列表", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void RemoveWaitCallCardIdList(List<int> cardIdList)
	{
		foreach (int cardId in cardIdList)
		{
			WaitCallCardIdMap.Remove(cardId);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("CardIdList", cardIdList);
		buffer[1] = ("WaitCallCardIdMap", WaitCallCardIdMap.Count);
		instance.Info((ELogModule)272, (ELogAuthor)10, "移除等待召唤卡牌ID列表", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool InWaitCallCardIdList(int cardId)
	{
		return WaitCallCardIdMap.ContainsKey(cardId);
	}

	private void ClearWaitCallCardIdList()
	{
		WaitCallCardIdMap.Clear();
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "清空等待召唤卡牌ID列表", default(ReadOnlySpan<(string, object)>));
	}

	public void AddWaitReconstructCardIdList(IEnumerable<int> cardIdList)
	{
		foreach (int cardId in cardIdList)
		{
			PhantomCardData battleCardByCardId = OwnData.GetBattleCardByCardId(cardId);
			WaitReconstructCardIdMap[cardId] = battleCardByCardId.Index;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("CardIdList", cardIdList);
		buffer[1] = ("WaitReconstructCardIdSet", WaitReconstructCardIdMap.Count);
		instance.Info((ELogModule)272, (ELogAuthor)10, "添加等待重构卡牌ID列表", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void RemoveWaitReconstructCardIdList(IEnumerable<int> cardIdList)
	{
		foreach (int cardId in cardIdList)
		{
			WaitReconstructCardIdMap.Remove(cardId);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("CardIdList", cardIdList);
		buffer[1] = ("WaitReconstructCardIdMap", WaitReconstructCardIdMap.Count);
		instance.Info((ELogModule)272, (ELogAuthor)10, "移除等待重构卡牌ID列表", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool InWaitReconstructCardIdList(int cardId)
	{
		return WaitReconstructCardIdMap.ContainsKey(cardId);
	}

	private void ClearWaitReconstructCardIdList()
	{
		WaitReconstructCardIdMap.Clear();
		Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "清空等待重构卡牌ID列表", default(ReadOnlySpan<(string, object)>));
	}

	public bool CanSetSlotIndex(int slotIndex)
	{
		foreach (int value in WaitCallCardIdMap.Values)
		{
			if (value == slotIndex)
			{
				return false;
			}
		}
		foreach (int value2 in WaitReconstructCardIdMap.Values)
		{
			if (value2 == slotIndex)
			{
				return false;
			}
		}
		return true;
	}

	public bool CanDragCard(int cardId)
	{
		if (InWaitCallCardIdList(cardId))
		{
			return false;
		}
		if (InWaitReconstructCardIdList(cardId))
		{
			return false;
		}
		return true;
	}

	public void ClearWaitBattleData()
	{
		ClearWaitCallCardIdList();
		ClearWaitReconstructCardIdList();
	}

	public static PhantomArenaBattleModel GetOrCreateInstance()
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
		_Instance = new PhantomArenaBattleModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhantomArenaBattleModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
