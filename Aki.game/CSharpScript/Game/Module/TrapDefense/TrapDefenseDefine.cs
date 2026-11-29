using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.TrapDefense;

public static class TrapDefenseDefine
{
	public enum ETrapDefenseMarkType
	{
		Player = 1,
		PhantomPoint,
		Phantom,
		Camp
	}

	public const int PLAYER_MARK_ID = 0;

	public const int CAMP_MARK_ID = 1;

	public const int PHANTOM_POINT_MARK_ID = 10000;

	public const int PHANTOM_MARK_ID = 20000;

	public const int BIG_MAP_CENTER_OFFSET_MULTIPLIER = 2;

	public const string MARK_PREFAB_PATH = "/Game/Aki/UI/UIResources/UiFight/Prefabs/Activity/TowerDefense/DynMapIcon.DynMapIcon";

	public const string ROUTE_POINT_PATH = "/Game/Aki/UI/UIResources/UiFight/Prefabs/Activity/TowerDefense/DynMapPointIcon.DynMapPointIcon";

	public const float MINI_MAP_MARK_SCALE = 0.5f;

	public const string CAMP_ICON_PATH = "/Game/Aki/UI/UIResources/UiFight/Atlas/TowerDefense/SP_IconTowerDefenseMapIcon3.SP_IconTowerDefenseMapIcon3";

	public const string PHANTOM_POINT_ICON_PATH = "/Game/Aki/UI/UIResources/UiFight/Atlas/TowerDefense/SP_IconTowerDefenseMapIcon1.SP_IconTowerDefenseMapIcon1";

	public const string PHANTOM_POINT_ACTIVATED_ICON_PATH = "/Game/Aki/UI/UIResources/UiFight/Atlas/TowerDefense/SP_IconTowerDefenseMapIcon2.SP_IconTowerDefenseMapIcon2";

	public const string ROUTE_POINT_ICON_PATH = "/Game/Aki/UI/UIResources/Common/Image/Com/T_ComPointWhite.T_ComPointWhite";

	public const int TRAP_DEFENSE_BATTLE_ITEM_TYPE_LIMIT = 8;

	public static readonly Vector worldToTrapDefenseUiUnit;

	public static readonly Dictionary<ETrapDefenseDifficultyLevel, ITrapDefenseDifficultyLevelInfo> trapDefenseDifficultyLevelRecord;

	public static readonly Dictionary<ETrapDefenseLevelTarget, ITrapDefenseLevelTargetInfo> trapDefenseLevelTargetRecord;

	public static readonly Dictionary<ConditionTaskState, ETrapDefenseRewardState> trapDefenseRewardServerState2ClientState;

	public static readonly Dictionary<ETrapDefenseRewardType, string> rewardTypeNames;

	public static readonly Dictionary<ETrapDefenseTalentTreeType, string> trapDefenseTalentTreeTypeNames;

	public static readonly Dictionary<ETrapDefenseShopGoodsType, string> trapDefenseGoodsTypeNames;

	public static readonly Dictionary<ETrapDefenseEnemyType, string> enemyResourceBattleRecord;

	public static readonly Dictionary<ETrapDefenseEnemyType, string> enemyResourcePreviewRecord;

	public static readonly Dictionary<ETrapDefenseMarkType, ETrapDefenseMapComponent[]> markAssembleRegisterMap;

	public static readonly Dictionary<ETrapDefenseMapComponent, Func<TrapMapEntity, TrapMapComponentBase>> towerMapComponentConstructors;

	static TrapDefenseDefine()
	{
		worldToTrapDefenseUiUnit = Vector.Create(1.0, -1.0, 1.0);
		trapDefenseDifficultyLevelRecord = new Dictionary<ETrapDefenseDifficultyLevel, ITrapDefenseDifficultyLevelInfo>
		{
			{
				ETrapDefenseDifficultyLevel.None,
				new TrapDefenseDifficultyLevelInfo
				{
					DifficultyLevel = ETrapDefenseDifficultyLevel.None,
					NameKey = ETrapDefenseTextKey.LevelDifficultyNormal.ToString(),
					BgKey = "T_TitleBgFrameGray",
					NameBgKey = "SP_MapDifficultyNormal",
					BgLightKey = "T_TitleBgLightGray",
					BgTitleKey = "SP_LevelTitleBgFrameGray",
					BgFlowerColor = "#FFFFFF1E",
					ArtTextShadowColor = "#FFFFFF4C"
				}
			},
			{
				ETrapDefenseDifficultyLevel.Normal,
				new TrapDefenseDifficultyLevelInfo
				{
					DifficultyLevel = ETrapDefenseDifficultyLevel.Normal,
					NameKey = ETrapDefenseTextKey.LevelDifficultyNormal.ToString(),
					BgKey = "T_TitleBgFrameBlue",
					NameBgKey = "SP_MapDifficultyNormal",
					BgLightKey = "T_TitleBgLightBlue",
					BgTitleKey = "SP_LevelTitleBgFrameBlue",
					BgFlowerColor = "#28F2FF1E",
					ArtTextShadowColor = "#00FFFF7F"
				}
			},
			{
				ETrapDefenseDifficultyLevel.Nightmare,
				new TrapDefenseDifficultyLevelInfo
				{
					DifficultyLevel = ETrapDefenseDifficultyLevel.Nightmare,
					NameKey = ETrapDefenseTextKey.LevelDifficultyNightmare.ToString(),
					BgKey = "T_TitleBgFrameYellow",
					NameBgKey = "SP_MapDifficultyNightmare",
					BgLightKey = "T_TitleBgLightYellow",
					BgTitleKey = "SP_LevelTitleBgFrameYellow",
					BgFlowerColor = "#FBC2021E",
					ArtTextShadowColor = "#FFEA487F"
				}
			},
			{
				ETrapDefenseDifficultyLevel.Hell,
				new TrapDefenseDifficultyLevelInfo
				{
					DifficultyLevel = ETrapDefenseDifficultyLevel.Hell,
					NameKey = ETrapDefenseTextKey.LevelDifficultyHell.ToString(),
					BgKey = "T_TitleBgFrameRed",
					NameBgKey = "SP_MapDifficultyHell",
					BgLightKey = "T_TitleBgLightRed",
					BgTitleKey = "SP_LevelTitleBgFrameRed",
					BgFlowerColor = "#FE39392E",
					ArtTextShadowColor = "#FF82837F"
				}
			}
		};
		trapDefenseLevelTargetRecord = new Dictionary<ETrapDefenseLevelTarget, ITrapDefenseLevelTargetInfo>
		{
			{
				ETrapDefenseLevelTarget.Hp,
				new TrapDefenseLevelTargetInfo
				{
					TargetType = ETrapDefenseLevelTarget.Hp,
					NameKey = ETrapDefenseTextKey.LevelTargetHp.ToString(),
					IconKey = ETrapDefenseResKey.LevelTargetHp.ToString()
				}
			},
			{
				ETrapDefenseLevelTarget.Wave,
				new TrapDefenseLevelTargetInfo
				{
					TargetType = ETrapDefenseLevelTarget.Wave,
					NameKey = ETrapDefenseTextKey.LevelTargetWave.ToString(),
					IconKey = ETrapDefenseResKey.LevelTargetWave.ToString()
				}
			}
		};
		trapDefenseRewardServerState2ClientState = new Dictionary<ConditionTaskState, ETrapDefenseRewardState>
		{
			{
				(ConditionTaskState)0,
				ETrapDefenseRewardState.InProgress
			},
			{
				(ConditionTaskState)1,
				ETrapDefenseRewardState.CanClaim
			},
			{
				(ConditionTaskState)2,
				ETrapDefenseRewardState.Claimed
			}
		};
		rewardTypeNames = new Dictionary<ETrapDefenseRewardType, string>
		{
			{
				ETrapDefenseRewardType.Default,
				""
			},
			{
				ETrapDefenseRewardType.Main,
				"TrapDefense_RewardType_Main"
			},
			{
				ETrapDefenseRewardType.Level,
				"TrapDefense_RewardType_Level"
			},
			{
				ETrapDefenseRewardType.Endless,
				"TrapDefense_RewardType_Endless"
			},
			{
				ETrapDefenseRewardType.Other,
				"TrapDefense_RewardType_Other"
			},
			{
				ETrapDefenseRewardType.Length,
				""
			}
		};
		trapDefenseTalentTreeTypeNames = new Dictionary<ETrapDefenseTalentTreeType, string>
		{
			{
				ETrapDefenseTalentTreeType.Economy,
				"TrapDefense_TalentTree_Economy"
			},
			{
				ETrapDefenseTalentTreeType.Build,
				"TrapDefense_TalentTree_Build"
			},
			{
				ETrapDefenseTalentTreeType.Ability,
				"TrapDefense_TalentTree_Ability"
			},
			{
				ETrapDefenseTalentTreeType.Length,
				""
			}
		};
		trapDefenseGoodsTypeNames = new Dictionary<ETrapDefenseShopGoodsType, string>
		{
			{
				ETrapDefenseShopGoodsType.Item,
				"TrapDefense_Shop_GoodsType_Item"
			},
			{
				ETrapDefenseShopGoodsType.Buff,
				"TrapDefense_Shop_GoodsType_Buff"
			}
		};
		enemyResourceBattleRecord = new Dictionary<ETrapDefenseEnemyType, string>
		{
			{
				ETrapDefenseEnemyType.None,
				""
			},
			{
				ETrapDefenseEnemyType.Phantom,
				"/Game/Aki/UI/UIResources/UiFight/Atlas/TowerDefense/SP_IconTowerDefenseMapIconS3.SP_IconTowerDefenseMapIconS3"
			},
			{
				ETrapDefenseEnemyType.ElitePhantom,
				"/Game/Aki/UI/UIResources/UiFight/Atlas/TowerDefense/SP_IconTowerDefenseMapIconM2.SP_IconTowerDefenseMapIconM2"
			},
			{
				ETrapDefenseEnemyType.Money,
				"/Game/Aki/UI/UIResources/UiFight/Atlas/TowerDefense/SP_IconTowerDefenseMapIconS2.SP_IconTowerDefenseMapIconS2"
			}
		};
		enemyResourcePreviewRecord = new Dictionary<ETrapDefenseEnemyType, string>
		{
			{
				ETrapDefenseEnemyType.None,
				""
			},
			{
				ETrapDefenseEnemyType.Phantom,
				"/Game/Aki/UI/UIResources/UiFight/Atlas/TowerDefense/SP_IconTowerDefenseMapIconS1.SP_IconTowerDefenseMapIconS1"
			},
			{
				ETrapDefenseEnemyType.ElitePhantom,
				"/Game/Aki/UI/UIResources/UiFight/Atlas/TowerDefense/SP_IconTowerDefenseMapIconM1.SP_IconTowerDefenseMapIconM1"
			},
			{
				ETrapDefenseEnemyType.Money,
				"/Game/Aki/UI/UIResources/UiFight/Atlas/TowerDefense/SP_IconTowerDefenseMapIconS2.SP_IconTowerDefenseMapIconS2"
			}
		};
		markAssembleRegisterMap = new Dictionary<ETrapDefenseMarkType, ETrapDefenseMapComponent[]>
		{
			{
				ETrapDefenseMarkType.Player,
				Array.Empty<ETrapDefenseMapComponent>()
			},
			{
				ETrapDefenseMarkType.PhantomPoint,
				Array.Empty<ETrapDefenseMapComponent>()
			},
			{
				ETrapDefenseMarkType.Phantom,
				Array.Empty<ETrapDefenseMapComponent>()
			},
			{
				ETrapDefenseMarkType.Camp,
				Array.Empty<ETrapDefenseMapComponent>()
			}
		};
		towerMapComponentConstructors = new Dictionary<ETrapDefenseMapComponent, Func<TrapMapEntity, TrapMapComponentBase>>
		{
			{
				ETrapDefenseMapComponent.EntityPosSyncComponent,
				(TrapMapEntity parent) => new EntityPosSyncComponent(parent)
			},
			{
				ETrapDefenseMapComponent.MarkTransformComponent,
				(TrapMapEntity parent) => new MarkTransformComponent(parent)
			}
		};
	}

	public static int LineIndex2NodeIndex(int lineIndex)
	{
		if (lineIndex >= 18)
		{
			return lineIndex - 18;
		}
		if (lineIndex >= 12)
		{
			return lineIndex - 12;
		}
		if (lineIndex >= 6)
		{
			return lineIndex - 6;
		}
		return lineIndex;
	}
}
