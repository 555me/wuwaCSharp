using System;
using System.Collections.Generic;
using Aki.Config;

public class DiceGamePrepareView
{
	private int _instanceId;

	private int _requestedInstanceId;

	private int _betAmount;

	private int _loadoutIndex = -1;

	private bool _userSelectedChallenge;

	private bool _invalid;

	internal static readonly (int Bet, int Loadout) TutorialParams = (Bet: 0, Loadout: 0);

	public int ActivityId { get; private set; }

	public int NpcId { get; private set; }

	public DiceGameNpcSnapshot? Npc { get; private set; }

	public DiceGameNpcDungeonSnapshot? Dungeon { get; private set; }

	public DiceGameViewData? Activity { get; private set; }

	public IReadOnlyList<DiceGameNpcDungeonSnapshot> Challenges => Npc?.DungeonInfo ?? Array.Empty<DiceGameNpcDungeonSnapshot>();

	public int MinimumBet { get; private set; }

	public int MaximumBet { get; private set; }

	public int CurrencyItemId { get; private set; }

	public int CurrencyBalance { get; private set; }

	public string ValidationMessage { get; private set; } = string.Empty;

	public bool CanEnter
	{
		get
		{
			if (!_invalid)
			{
				return Dungeon != null;
			}
			return false;
		}
	}

	public bool CanChangeBet
	{
		get
		{
			if (CanEnter)
			{
				return MaximumBet > MinimumBet;
			}
			return false;
		}
	}

	public bool HasEmptySlots { get; private set; }

	public DiceGameLoadoutSnapshot? SelectedLoadout
	{
		get
		{
			if (Activity == null || _loadoutIndex < 0 || _loadoutIndex >= Activity.Loadouts.Count)
			{
				return null;
			}
			return Activity.Loadouts[_loadoutIndex];
		}
	}

	internal (int InstanceId, int Bet, int Loadout) Current => (InstanceId: _instanceId, Bet: _betAmount, Loadout: _loadoutIndex);

	public void Setup(int instanceId, int betAmount, int loadoutIndex)
	{
		_instanceId = instanceId;
		_requestedInstanceId = instanceId;
		_betAmount = betAmount;
		_loadoutIndex = loadoutIndex;
		_userSelectedChallenge = true;
	}

	public void Initialize(DiceGameViewData? activity, DiceGamePrepareOpenParam? openParam)
	{
		ActivityId = ((openParam != null && openParam.ActivityId > 0) ? openParam.ActivityId : (activity?.ActivityId ?? 0));
		Activity = activity;
		NpcId = openParam?.NpcId ?? 0;
		_requestedInstanceId = openParam?.InstanceId ?? 0;
		_instanceId = _requestedInstanceId;
		_loadoutIndex = openParam?.LoadoutIndex ?? activity?.CurLoadoutIndex ?? (-1);
		_betAmount = (openParam?.BetAmount).GetValueOrDefault();
		_userSelectedChallenge = false;
		ResolveSelection();
	}

	public void UpdateActivity(DiceGameViewData? activity)
	{
		Activity = activity;
		ResolveSelection();
	}

	private void ResolveSelection()
	{
		Npc = null;
		Dungeon = null;
		if (Activity == null || Activity.ActivityId != ActivityId)
		{
			Validate();
			return;
		}
		foreach (DiceGameNpcSnapshot npc in Activity.NpcList)
		{
			if (npc.NpcId == NpcId || NpcId == 0)
			{
				Npc = npc;
				NpcId = npc.NpcId;
				break;
			}
		}
		if (Npc != null)
		{
			int num = (_userSelectedChallenge ? _instanceId : _requestedInstanceId);
			if (num > 0)
			{
				foreach (DiceGameNpcDungeonSnapshot item in Npc.DungeonInfo)
				{
					if (DiceGameEntryController.ResolveInstanceId(NpcId, item) == num)
					{
						Dungeon = item;
						break;
					}
				}
			}
			if (Dungeon == null)
			{
				DiceGameNpcDungeonSnapshot diceGameNpcDungeonSnapshot = (Dungeon = DiceGameMapData.ChooseDefaultChallenge(Npc.DungeonInfo));
			}
			_instanceId = ((Dungeon != null) ? DiceGameEntryController.ResolveInstanceId(NpcId, Dungeon) : 0);
		}
		if (SelectedLoadout == null && Activity.Loadouts.Count > 0)
		{
			_loadoutIndex = Math.Clamp(Activity.CurLoadoutIndex, 0, Activity.Loadouts.Count - 1);
		}
		Validate();
	}

	public void SelectChallenge(int index)
	{
		if (index >= 0 && index < Challenges.Count)
		{
			Dungeon = Challenges[index];
			_instanceId = DiceGameEntryController.ResolveInstanceId(NpcId, Dungeon);
			_userSelectedChallenge = true;
			_betAmount = 0;
			Validate();
		}
	}

	public void SelectLoadout(int index)
	{
		if (Activity != null && index >= 0 && index < Activity.Loadouts.Count)
		{
			_loadoutIndex = index;
			Validate();
		}
	}

	public void SetBetAmount(int amount)
	{
		_betAmount = Math.Clamp(amount, MinimumBet, MaximumBet);
	}

	public void Validate()
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Invalid comparison between Unknown and I4
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Invalid comparison between Unknown and I4
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Invalid comparison between Unknown and I4
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Invalid comparison between Unknown and I4
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		_invalid = false;
		ValidationMessage = string.Empty;
		int num = (CurrencyBalance = 0);
		int num3 = (CurrencyItemId = num);
		int minimumBet = (MaximumBet = num3);
		MinimumBet = minimumBet;
		HasEmptySlots = false;
		if (Activity == null)
		{
			_invalid = true;
			return;
		}
		DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(ActivityId);
		if (activityData == null || !activityData.CheckIfInOpenTime() || !activityData.IsUnLock())
		{
			SetValidationMessage(ConfigMultiTextLang.GetLocalTextNew("DiceGame_ActivityUnavailable", (string)null) ?? string.Empty);
			return;
		}
		if (Dungeon == null || _instanceId <= 0)
		{
			SetValidationMessage(ConfigMultiTextLang.GetLocalTextNew("DiceGame_NoChallenge", (string)null) ?? string.Empty);
			return;
		}
		Nullable dungeon = DiceGameConfig.Instance.GetDungeon(_instanceId);
		if (!dungeon.HasValue)
		{
			SetValidationMessage(ConfigMultiTextLang.GetLocalTextNew("DiceGame_ConfigUnavailable", (string)null) ?? string.Empty);
			return;
		}
		DiceGameDungeon value = dungeon.Value;
		CurrencyItemId = value.ChallengeCostItemId;
		if (CurrencyItemId == 0)
		{
			Nullable challengeGroup = DiceGameEntryController.GetChallengeGroup(NpcId, Dungeon);
			int currencyItemId;
			if (!challengeGroup.HasValue)
			{
				currencyItemId = 0;
			}
			else
			{
				DiceGameDungeonGroup valueOrDefault = challengeGroup.GetValueOrDefault();
				currencyItemId = valueOrDefault.ChallengeCostItemId;
			}
			CurrencyItemId = currencyItemId;
		}
		CurrencyBalance = ((CurrencyItemId > 0) ? (InventoryModel.Instance?.GetItemCountByConfigId(CurrencyItemId) ?? 0) : 0);
		if ((int)Dungeon.ChallengeStatus == 2)
		{
			SetValidationMessage(ConfigMultiTextLang.GetLocalTextNew(((int)Dungeon.ChallengeType == 2) ? "FateDice_Preparation_UnlockSparring" : "DiceGame_ChallengeLocked", (string)null) ?? string.Empty);
		}
		if (Dungeon.RewardPool < 0 || Dungeon.CostCurrency < 0)
		{
			SetValidationMessage(ConfigMultiTextLang.GetLocalTextNew("DiceGame_BetConfigUnavailable", (string)null) ?? string.Empty);
		}
		else if ((int)Dungeon.ChallengeType == 2 && Dungeon.HasCost && Dungeon.RewardPool > 0)
		{
			int? npcMinimumBet = DiceGamePresentationConfig.GetNpcMinimumBet(NpcId, _instanceId);
			if (!npcMinimumBet.HasValue || npcMinimumBet < 0 || CurrencyItemId <= 0)
			{
				SetValidationMessage(ConfigMultiTextLang.GetLocalTextNew("DiceGame_BetConfigUnavailable", (string)null) ?? string.Empty);
			}
			else
			{
				int val = (int)Math.Min(Dungeon.RewardPool, 2147483647L);
				MinimumBet = Math.Min(npcMinimumBet.Value, val);
				MaximumBet = Math.Max(MinimumBet, Math.Min(CurrencyBalance, val));
				if (CurrencyBalance < MinimumBet)
				{
					SetValidationMessage(ConfigMultiTextLang.GetLocalTextNew("FateDice_Preparation_CannotStart", (string)null) ?? string.Empty);
				}
			}
		}
		else if ((int)Dungeon.ChallengeType != 2 && Dungeon.HasCost)
		{
			minimumBet = (MaximumBet = Dungeon.CostCurrency);
			MinimumBet = minimumBet;
			if (CurrencyItemId <= 0)
			{
				SetValidationMessage(ConfigMultiTextLang.GetLocalTextNew("DiceGame_BetConfigUnavailable", (string)null) ?? string.Empty);
			}
		}
		_betAmount = Math.Clamp(_betAmount, MinimumBet, MaximumBet);
		DiceGameLoadoutSnapshot selectedLoadout = SelectedLoadout;
		if (selectedLoadout == null)
		{
			SetValidationMessage(ConfigMultiTextLang.GetLocalTextNew("DiceGame_NoSavedLoadout", (string)null) ?? string.Empty);
			return;
		}
		Nullable activity = DiceGameConfig.Instance.GetActivity(ActivityId);
		if (!activity.HasValue)
		{
			SetValidationMessage(ConfigMultiTextLang.GetLocalTextNew("DiceGame_ConfigUnavailable", (string)null) ?? string.Empty);
			return;
		}
		int num6 = 0;
		foreach (int diceConfId in selectedLoadout.DiceConfIds)
		{
			if (diceConfId > 0)
			{
				num6++;
			}
		}
		int unlockedBadgeSlots = DiceGameEntryController.GetUnlockedBadgeSlots(ActivityId, Activity.RankInfo?.RankLevel ?? 0);
		int num7 = 0;
		foreach (int badgeId in selectedLoadout.BadgeIds)
		{
			if (badgeId > 0)
			{
				num7++;
			}
		}
		int num8 = num6;
		DiceGameActivity value2 = activity.Value;
		int hasEmptySlots;
		if (num8 >= value2.DiceEquipMaxCount)
		{
			value2 = activity.Value;
			if (value2.CoreBadgeEquipMaxCount <= 0 || selectedLoadout.CoreBadgeId != 0)
			{
				hasEmptySlots = ((num7 < unlockedBadgeSlots) ? 1 : 0);
				goto IL_048f;
			}
		}
		hasEmptySlots = 1;
		goto IL_048f;
		IL_048f:
		HasEmptySlots = (byte)hasEmptySlots != 0;
	}

	private void SetValidationMessage(string message)
	{
		if (!_invalid)
		{
			_invalid = true;
			ValidationMessage = message;
		}
	}

	public DiceGameEntryContext? CreateEntryContext()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Invalid comparison between Unknown and I4
		Validate();
		if (!CanEnter || Activity == null || Dungeon == null)
		{
			return null;
		}
		Nullable dungeon = DiceGameConfig.Instance.GetDungeon(_instanceId);
		Nullable challengeGroup = DiceGameEntryController.GetChallengeGroup(NpcId, Dungeon);
		DiceGameEntryContext diceGameEntryContext = new DiceGameEntryContext
		{
			ActivityId = ActivityId,
			NpcId = NpcId,
			InstanceId = _instanceId
		};
		int dungeonGroupId;
		if (!challengeGroup.HasValue)
		{
			dungeonGroupId = 0;
		}
		else
		{
			DiceGameDungeonGroup valueOrDefault = challengeGroup.GetValueOrDefault();
			dungeonGroupId = valueOrDefault.Id;
		}
		diceGameEntryContext.DungeonGroupId = dungeonGroupId;
		diceGameEntryContext.ChallengeType = Dungeon.ChallengeType;
		diceGameEntryContext.RankLevel = Activity.RankInfo?.RankLevel ?? 0;
		int npcRankLevel;
		DiceGameDungeon valueOrDefault2;
		if (!dungeon.HasValue)
		{
			npcRankLevel = 0;
		}
		else
		{
			valueOrDefault2 = dungeon.GetValueOrDefault();
			npcRankLevel = valueOrDefault2.Rank;
		}
		diceGameEntryContext.NpcRankLevel = npcRankLevel;
		diceGameEntryContext.BetAmount = _betAmount;
		diceGameEntryContext.LoadoutIndex = _loadoutIndex;
		diceGameEntryContext.SelfLoadout = SelectedLoadout;
		diceGameEntryContext.NpcLoadout = Dungeon.Loadout;
		diceGameEntryContext.RewardPool = Dungeon.RewardPool;
		int weatherId;
		if (!dungeon.HasValue)
		{
			weatherId = 0;
		}
		else
		{
			valueOrDefault2 = dungeon.GetValueOrDefault();
			weatherId = valueOrDefault2.WeatherId;
		}
		diceGameEntryContext.WeatherId = weatherId;
		diceGameEntryContext.CostItemId = CurrencyItemId;
		Nullable npc = DiceGameConfig.Instance.GetNpc(NpcId);
		int isBoss;
		if (!npc.HasValue)
		{
			isBoss = 0;
		}
		else
		{
			DiceGameNpc valueOrDefault3 = npc.GetValueOrDefault();
			isBoss = (valueOrDefault3.IsBoss ? 1 : 0);
		}
		diceGameEntryContext.IsBoss = (byte)isBoss != 0;
		diceGameEntryContext.IsFirstClear = (int)Dungeon.ChallengeStatus != 1;
		return diceGameEntryContext;
	}

	public void SetupTutorialDefault(DiceGameViewData viewData)
	{
		if (viewData.NpcList.Count != 0 && viewData.NpcList[0].DungeonInfo.Count != 0)
		{
			Setup(viewData.NpcList[0].DungeonInfo[0].Id, TutorialParams.Bet, TutorialParams.Loadout);
		}
	}

	internal bool IsTutorialDefaultApplied()
	{
		if (_instanceId > 0 && _betAmount == TutorialParams.Bet)
		{
			return _loadoutIndex == TutorialParams.Loadout;
		}
		return false;
	}
}
