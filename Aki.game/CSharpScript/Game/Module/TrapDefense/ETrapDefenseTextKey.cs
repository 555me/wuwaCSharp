using System;

namespace CSharpScript.Game.Module.TrapDefense;

public readonly struct ETrapDefenseTextKey : IEquatable<ETrapDefenseTextKey>
{
	private readonly string _Value;

	public static readonly ETrapDefenseTextKey BdSumTabBdProgress = new ETrapDefenseTextKey("TrapDefense_BdSumTab_BdProgress");

	public static readonly ETrapDefenseTextKey BdSumTabBuffSum = new ETrapDefenseTextKey("TrapDefense_BdSumTab_BuffSum");

	public static readonly ETrapDefenseTextKey GoToMainView = new ETrapDefenseTextKey("TrapDefense_GoToMainView");

	public static readonly ETrapDefenseTextKey BdSumBdItemProgressRichText = new ETrapDefenseTextKey("TrapDefense_BdSumBdItem_ProgressRichText");

	public static readonly ETrapDefenseTextKey BdBuffSelectRefreshDesc = new ETrapDefenseTextKey("TrapDefense_BdBuffSelect_RefreshDesc");

	public static readonly ETrapDefenseTextKey BdBuffSelectPurpleBuffToPool = new ETrapDefenseTextKey("TrapDefense_BdBuffSelect_PurpleBuffToPool");

	public static readonly ETrapDefenseTextKey BdBuffSelectGoldBuffToPool = new ETrapDefenseTextKey("TrapDefense_BdBuffSelect_GoldBuffToPool");

	public static readonly ETrapDefenseTextKey BdBuffLockShowName = new ETrapDefenseTextKey("TrapDefense_BdBuff_LockShowName");

	public static readonly ETrapDefenseTextKey MonsterType = new ETrapDefenseTextKey("TrapDefense_MonsterType");

	public static readonly ETrapDefenseTextKey MonsterWave = new ETrapDefenseTextKey("TrapDefense_MonsterWave");

	public static readonly ETrapDefenseTextKey XValueShow = new ETrapDefenseTextKey("XValueShow");

	public static readonly ETrapDefenseTextKey LevelDifficultyNormal = new ETrapDefenseTextKey("TrapDefenseLevelDifficultyNormal");

	public static readonly ETrapDefenseTextKey LevelDifficultyNightmare = new ETrapDefenseTextKey("TrapDefenseLevelDifficultyNightmare");

	public static readonly ETrapDefenseTextKey LevelDifficultyHell = new ETrapDefenseTextKey("TrapDefenseLevelDifficultyHell");

	public static readonly ETrapDefenseTextKey LevelTargetHp = new ETrapDefenseTextKey("TrapDefenseLevelTargetHp");

	public static readonly ETrapDefenseTextKey LevelTargetWave = new ETrapDefenseTextKey("TrapDefenseLevelTargetWave");

	public static readonly ETrapDefenseTextKey LevelDescTitle = new ETrapDefenseTextKey("TrapDefenseLevelDescTitle");

	public static readonly ETrapDefenseTextKey LevelRewardTitleTalent = new ETrapDefenseTextKey("TrapDefenseLevelRewardTitleTalent");

	public static readonly ETrapDefenseTextKey LevelRewardTitleMachine = new ETrapDefenseTextKey("TrapDefenseLevelRewardTitleMachine");

	public static readonly ETrapDefenseTextKey LevelRewardTitleBdBuff = new ETrapDefenseTextKey("TrapDefenseLevelRewardTitleBdBuff");

	public static readonly ETrapDefenseTextKey LevelCanSaveTitle = new ETrapDefenseTextKey("TrapDefenseLevelCanSaveTitle");

	public static readonly ETrapDefenseTextKey LevelExistSaveTitle = new ETrapDefenseTextKey("TrapDefenseLevelExistSaveTitle");

	public static readonly ETrapDefenseTextKey BdBuffSelectEmptyListTips = new ETrapDefenseTextKey("TrapDefenseBdBuffSelectEmptyListTips");

	public static readonly ETrapDefenseTextKey RougeModeNotOpen = new ETrapDefenseTextKey("TrapDefenseRougeModeNotOpen");

	public static readonly ETrapDefenseTextKey TalentNodeUnlock = new ETrapDefenseTextKey("TrapDefenseTalentNodeUnlock");

	public static readonly ETrapDefenseTextKey TalentNodeUnlocked = new ETrapDefenseTextKey("TrapDefenseTalentNodeUnlocked");

	public static readonly ETrapDefenseTextKey TalentNodeNeedUnlockPre = new ETrapDefenseTextKey("TrapDefenseTalentNodeNeedUnlockPre");

	public static readonly ETrapDefenseTextKey TalentNodeUpgradeTips = new ETrapDefenseTextKey("TrapDefenseTalentNodeUpgradeTips");

	public static readonly ETrapDefenseTextKey EndlessRogueBestRecord = new ETrapDefenseTextKey("TrapDefenseEndlessRogueBestRecord");

	public static readonly ETrapDefenseTextKey EndlessRogueBestWaves = new ETrapDefenseTextKey("TrapDefenseEndlessRogueBestWaves");

	public static readonly ETrapDefenseTextKey RougeModeUnlockTargetStar = new ETrapDefenseTextKey("TrapDefenseRougeModeUnlockTargetStar");

	public static readonly ETrapDefenseTextKey Purchase = new ETrapDefenseTextKey("TrapDefenseShopPurchase");

	public static readonly ETrapDefenseTextKey ShopGoodsItem = new ETrapDefenseTextKey("TrapDefenseShopGoodsItem");

	public static readonly ETrapDefenseTextKey ShopGoodsBuff = new ETrapDefenseTextKey("TrapDefenseShopGoodsBuff");

	public static readonly ETrapDefenseTextKey ShopBuffViewEntry = new ETrapDefenseTextKey("TrapDefenseShopBuffViewEntry");

	public static readonly ETrapDefenseTextKey ShopGoodsRefresh = new ETrapDefenseTextKey("TrapDefenseShopGoodsRefresh");

	public static readonly ETrapDefenseTextKey RogueUnlockTimeLimit = new ETrapDefenseTextKey("TrapDefense_RougeUnlock_TimeLimit");

	public static readonly ETrapDefenseTextKey RogueUnlockStageLimit = new ETrapDefenseTextKey("TrapDefense_RougeUnlock_StageLimit");

	public static readonly ETrapDefenseTextKey ShopGoodsSoldOut = new ETrapDefenseTextKey("TrapDefenseShopGoodsSoldOut");

	public static readonly ETrapDefenseTextKey ShopGoodsInventoryCountReachLimit = new ETrapDefenseTextKey("TrapDefenseShopGoodsInventoryCountReachLimit");

	public static readonly ETrapDefenseTextKey ShopPurchaseSuccess = new ETrapDefenseTextKey("TrapDefenseShopPurchaseSuccess");

	public static readonly ETrapDefenseTextKey ShopPurchaseNum = new ETrapDefenseTextKey("Text_ItemSelectShopQuantityTip_text");

	public static readonly ETrapDefenseTextKey ShopRefreshSuccess = new ETrapDefenseTextKey("TrapDefenseShopRefreshSuccess");

	public static readonly ETrapDefenseTextKey TrapDefenseShopNoCost = new ETrapDefenseTextKey("TrapDefenseShopNoCost");

	public static readonly ETrapDefenseTextKey BdBuffSelectAfterTips = new ETrapDefenseTextKey("TrapDefenseBdBuffSelectAfterTips");

	public static readonly ETrapDefenseTextKey RogueUnlockCountDown = new ETrapDefenseTextKey("TrapDefense_RougeUnlock_Countdown");

	private ETrapDefenseTextKey(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(ETrapDefenseTextKey other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ETrapDefenseTextKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ETrapDefenseTextKey left, ETrapDefenseTextKey right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ETrapDefenseTextKey left, ETrapDefenseTextKey right)
	{
		return !left.Equals(right);
	}
}
