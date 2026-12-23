using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ErrorCode
{
	[OriginalName("Success")]
	Success = 0,
	[OriginalName("RequestParamError")]
	RequestParamError = 1,
	[OriginalName("InternalError")]
	InternalError = 2,
	[OriginalName("UnKnownError")]
	UnKnownError = 3,
	[OriginalName("ServerNotReady")]
	ServerNotReady = 4,
	[OriginalName("ServerFullLoad")]
	ServerFullLoad = 5,
	[OriginalName("InvalidUserId")]
	InvalidUserId = 6,
	[OriginalName("InvalidToken")]
	InvalidToken = 7,
	[OriginalName("InvalidRequest")]
	InvalidRequest = 8,
	[OriginalName("GmFail")]
	GmFail = 9,
	[OriginalName("GmParamError")]
	GmParamError = 10,
	[OriginalName("GmException")]
	GmException = 11,
	[OriginalName("NotEnableGm")]
	NotEnableGm = 12,
	[OriginalName("NotElegantName")]
	NotElegantName = 13,
	[OriginalName("ContainsDirtyWord")]
	ContainsDirtyWord = 14,
	[OriginalName("DirtyWordServerError")]
	DirtyWordServerError = 15,
	[OriginalName("DirtyWordServerReturnEmpty")]
	DirtyWordServerReturnEmpty = 16,
	[OriginalName("DirtyWordCheckException")]
	DirtyWordCheckException = 17,
	[OriginalName("ComponentNotExist")]
	ComponentNotExist = 18,
	[OriginalName("ServerFullLoadGame")]
	ServerFullLoadGame = 19,
	[OriginalName("ServerFullLoadGate")]
	ServerFullLoadGate = 20,
	[OriginalName("PlayerLoggingInFlag")]
	PlayerLoggingInFlag = 21,
	[OriginalName("GateLoginException")]
	GateLoginException = 22,
	[OriginalName("GateLoginSeverSelectErr")]
	GateLoginSeverSelectErr = 23,
	[OriginalName("GateTokenAccessErr")]
	GateTokenAccessErr = 24,
	[OriginalName("GateTokenAccessException")]
	GateTokenAccessException = 25,
	[OriginalName("GateLoginUserIdErr")]
	GateLoginUserIdErr = 26,
	[OriginalName("GateLoginNodeIdErr")]
	GateLoginNodeIdErr = 27,
	[OriginalName("GateLoginCreateCharacterErr")]
	GateLoginCreateCharacterErr = 28,
	[OriginalName("GateCreateCharacterException")]
	GateCreateCharacterException = 29,
	[OriginalName("GateEnterGameAddressNotFound")]
	GateEnterGameAddressNotFound = 30,
	[OriginalName("GateEnterGameException")]
	GateEnterGameException = 31,
	[OriginalName("GateEnterGameCreatePlayerErr")]
	GateEnterGameCreatePlayerErr = 32,
	[OriginalName("GateEnterGameAddPlayerErr")]
	GateEnterGameAddPlayerErr = 33,
	[OriginalName("GameGateNodeNotFound")]
	GameGateNodeNotFound = 34,
	[OriginalName("GamePlayerAdminExist")]
	GamePlayerAdminExist = 35,
	[OriginalName("GameReloginGateNodeNotFound")]
	GameReloginGateNodeNotFound = 36,
	[OriginalName("GameReloginPlayerNotFound")]
	GameReloginPlayerNotFound = 37,
	[OriginalName("ServerNotOpen")]
	ServerNotOpen = 38,
	[OriginalName("ServerMaintenance")]
	ServerMaintenance = 39,
	[OriginalName("InvalidLoginType")]
	InvalidLoginType = 40,
	[OriginalName("InvalidGateway")]
	InvalidGateway = 41,
	[OriginalName("SDKServerError")]
	SdkserverError = 42,
	[OriginalName("TokenNotAuthrized")]
	TokenNotAuthrized = 43,
	[OriginalName("HadBan")]
	HadBan = 44,
	[OriginalName("NotInUserIdWhiteList")]
	NotInUserIdWhiteList = 45,
	[OriginalName("NoHealthyGamesvr")]
	NoHealthyGamesvr = 46,
	[OriginalName("NoHealthyGateway")]
	NoHealthyGateway = 47,
	[OriginalName("GarFailed")]
	GarFailed = 48,
	[OriginalName("GarSdkCheckFail")]
	GarSdkCheckFail = 49,
	[OriginalName("GarNoneUserInfo")]
	GarNoneUserInfo = 50,
	[OriginalName("GarQueryUserInfoError")]
	GarQueryUserInfoError = 51,
	[OriginalName("GarNoRegion")]
	GarNoRegion = 52,
	[OriginalName("InternalExceptionCode")]
	InternalExceptionCode = 53,
	[OriginalName("DecodeExceptionCode")]
	DecodeExceptionCode = 54,
	[OriginalName("EncodeExceptionCode")]
	EncodeExceptionCode = 55,
	[OriginalName("InvalidRequestExceptionCode")]
	InvalidRequestExceptionCode = 56,
	[OriginalName("MessageOutOfLimitExceptionCode")]
	MessageOutOfLimitExceptionCode = 57,
	[OriginalName("MessageNoHandler")]
	MessageNoHandler = 58,
	[OriginalName("EncryptionNoCreate")]
	EncryptionNoCreate = 59,
	[OriginalName("DecryptFail")]
	DecryptFail = 60,
	[OriginalName("PlayerNotInTheScene")]
	PlayerNotInTheScene = 61,
	[OriginalName("NonReentrantExceptionCode")]
	NonReentrantExceptionCode = 62,
	[OriginalName("PlayerLoggedOut")]
	PlayerLoggedOut = 63,
	[OriginalName("MsgFunctionClose")]
	MsgFunctionClose = 64,
	[OriginalName("SeqNoError")]
	SeqNoError = 65,
	[OriginalName("InvalidMessageType")]
	InvalidMessageType = 66,
	[OriginalName("InvalidMessageHeader")]
	InvalidMessageHeader = 67,
	[OriginalName("InvalidSeqNo")]
	InvalidSeqNo = 68,
	[OriginalName("InvalidMessageId")]
	InvalidMessageId = 69,
	[OriginalName("ProtobufDecodeFailed")]
	ProtobufDecodeFailed = 70,
	[OriginalName("ErrProtoSeedCheck")]
	ErrProtoSeedCheck = 71,
	[OriginalName("MessageCouldNotBeRouted")]
	MessageCouldNotBeRouted = 72,
	[OriginalName("ErrPlayerLogined")]
	ErrPlayerLogined = 73,
	[OriginalName("ClosedRegister")]
	ClosedRegister = 100000,
	[OriginalName("RegisterOutOfLimit")]
	RegisterOutOfLimit = 100001,
	[OriginalName("HaveNoCharacter")]
	HaveNoCharacter = 100002,
	[OriginalName("InvalidCharacterName")]
	InvalidCharacterName = 100003,
	[OriginalName("CreateCharacterFailed")]
	CreateCharacterFailed = 100004,
	[OriginalName("CreateCharacterDuplicateKey")]
	CreateCharacterDuplicateKey = 100005,
	[OriginalName("PlayerAlreadyLogin")]
	PlayerAlreadyLogin = 100006,
	[OriginalName("PlayerLoggingIn")]
	PlayerLoggingIn = 100007,
	[OriginalName("ErrLoginGWReconnecting")]
	ErrLoginGwreconnecting = 100008,
	[OriginalName("LoginRetry")]
	LoginRetry = 100009,
	[OriginalName("QueryPlayerDataFailed")]
	QueryPlayerDataFailed = 100010,
	[OriginalName("CheckPlayerDataFailed")]
	CheckPlayerDataFailed = 100011,
	[OriginalName("CheckPlayerDataFailedDebug")]
	CheckPlayerDataFailedDebug = 100012,
	[OriginalName("LogoutUnknownError")]
	LogoutUnknownError = 100013,
	[OriginalName("AccountLoggedInElsewhere")]
	AccountLoggedInElsewhere = 100014,
	[OriginalName("AccountIsBlocked")]
	AccountIsBlocked = 100015,
	[OriginalName("DataOverflow")]
	DataOverflow = 100016,
	[OriginalName("AccountBeKick")]
	AccountBeKick = 100017,
	[OriginalName("AppVersionNotMatch")]
	AppVersionNotMatch = 100018,
	[OriginalName("LauncherVersionIsTooLow")]
	LauncherVersionIsTooLow = 100019,
	[OriginalName("ResourceVersionIsTooLow")]
	ResourceVersionIsTooLow = 100020,
	[OriginalName("CloseConnection")]
	CloseConnection = 100021,
	[OriginalName("ErrAcquirePlayerLockFailed")]
	ErrAcquirePlayerLockFailed = 100022,
	[OriginalName("ErrPlayerLoggingOut")]
	ErrPlayerLoggingOut = 100023,
	[OriginalName("MessageChecksumFailed")]
	MessageChecksumFailed = 100024,
	[OriginalName("LoginTimeout")]
	LoginTimeout = 100025,
	[OriginalName("ErrWeaponDefault")]
	ErrWeaponDefault = 200000,
	[OriginalName("ErrWeaponLevelLimit")]
	ErrWeaponLevelLimit = 200001,
	[OriginalName("ErrWeaponBreachLimit")]
	ErrWeaponBreachLimit = 200002,
	[OriginalName("ErrWeaponConsumeInvalid")]
	ErrWeaponConsumeInvalid = 200003,
	[OriginalName("ErrWeaponPkgFull")]
	ErrWeaponPkgFull = 200004,
	[OriginalName("ErrRoleNoConfig")]
	ErrRoleNoConfig = 200005,
	[OriginalName("ErrRoleIsActive")]
	ErrRoleIsActive = 200006,
	[OriginalName("ErrRoleNotActive")]
	ErrRoleNotActive = 200007,
	[OriginalName("ErrRoleOverNotEnough")]
	ErrRoleOverNotEnough = 200008,
	[OriginalName("ErrRoleLevelNotEnough")]
	ErrRoleLevelNotEnough = 200009,
	[OriginalName("ErrRoleException")]
	ErrRoleException = 200010,
	[OriginalName("ErrRoleNotExchange")]
	ErrRoleNotExchange = 200011,
	[OriginalName("ErrRoleResonNotActive")]
	ErrRoleResonNotActive = 200012,
	[OriginalName("ErrRoleResonIsActive")]
	ErrRoleResonIsActive = 200013,
	[OriginalName("ErrRoleConfigNotRight")]
	ErrRoleConfigNotRight = 200014,
	[OriginalName("ErrRoleLevelMax")]
	ErrRoleLevelMax = 200015,
	[OriginalName("ErrRolePerResonNotActive")]
	ErrRolePerResonNotActive = 200016,
	[OriginalName("ErrRoleConditionNotFind")]
	ErrRoleConditionNotFind = 200017,
	[OriginalName("ErrRoleConditionNoEnough")]
	ErrRoleConditionNoEnough = 200018,
	[OriginalName("ErrRoleInvalidNameLength")]
	ErrRoleInvalidNameLength = 200019,
	[OriginalName("ErrRoleExpInvalid")]
	ErrRoleExpInvalid = 200020,
	[OriginalName("ErrRoleActiveNeedNoEnough")]
	ErrRoleActiveNeedNoEnough = 200021,
	[OriginalName("ErrRoleResonMaxLevel")]
	ErrRoleResonMaxLevel = 200022,
	[OriginalName("ErrRoleProtoError")]
	ErrRoleProtoError = 200023,
	[OriginalName("ErrRoleItemListEmpty")]
	ErrRoleItemListEmpty = 200024,
	[OriginalName("ErrRoleItemListCountOutRange")]
	ErrRoleItemListCountOutRange = 200025,
	[OriginalName("ErrRoleItemExpError")]
	ErrRoleItemExpError = 200026,
	[OriginalName("ErrRolePhantPosError")]
	ErrRolePhantPosError = 200027,
	[OriginalName("ErrRolePhantSameError")]
	ErrRolePhantSameError = 200028,
	[OriginalName("ErrRolePhantEmptyError")]
	ErrRolePhantEmptyError = 200029,
	[OriginalName("ErrRoleItemListNoEnough")]
	ErrRoleItemListNoEnough = 200030,
	[OriginalName("ErrRoleGetSkillByIdFailed")]
	ErrRoleGetSkillByIdFailed = 200031,
	[OriginalName("ErrRoleFavorLevelNotEnough")]
	ErrRoleFavorLevelNotEnough = 200032,
	[OriginalName("ErrRolSkillNodeType")]
	ErrRolSkillNodeType = 200033,
	[OriginalName("ErrRolSkillNodeTypeActive")]
	ErrRolSkillNodeTypeActive = 200034,
	[OriginalName("ErrRolSkillNodeTypeUlock")]
	ErrRolSkillNodeTypeUlock = 200035,
	[OriginalName("ErrRolSkillPointsNotEnough")]
	ErrRolSkillPointsNotEnough = 200036,
	[OriginalName("ErrTrialRoleExist")]
	ErrTrialRoleExist = 200037,
	[OriginalName("ErrTrialRoleNotExist")]
	ErrTrialRoleNotExist = 200038,
	[OriginalName("ErrTrialRoleRegionDataExist")]
	ErrTrialRoleRegionDataExist = 200039,
	[OriginalName("ErrTrialRoleBtObjDataExist")]
	ErrTrialRoleBtObjDataExist = 200040,
	[OriginalName("ErrTrialRoleRegionExist")]
	ErrTrialRoleRegionExist = 200041,
	[OriginalName("ErrTrialRoleRegionNotExist")]
	ErrTrialRoleRegionNotExist = 200042,
	[OriginalName("ErrLoadEquipDefault")]
	ErrLoadEquipDefault = 200043,
	[OriginalName("ErrLoadEquipInvalidPos")]
	ErrLoadEquipInvalidPos = 200044,
	[OriginalName("ErrLoadEquipInvalidRole")]
	ErrLoadEquipInvalidRole = 200045,
	[OriginalName("ErrLoadEquipRoleConfig")]
	ErrLoadEquipRoleConfig = 200046,
	[OriginalName("ErrPhantomIdNotExist")]
	ErrPhantomIdNotExist = 200047,
	[OriginalName("ErrPhantomNotExist")]
	ErrPhantomNotExist = 200048,
	[OriginalName("ErrPhantomLvupMax")]
	ErrPhantomLvupMax = 200049,
	[OriginalName("ErrPhantomLvupMismatchItemId")]
	ErrPhantomLvupMismatchItemId = 200050,
	[OriginalName("ErrPhantomLvupNoItem")]
	ErrPhantomLvupNoItem = 200051,
	[OriginalName("ErrPhantomLvupLimit")]
	ErrPhantomLvupLimit = 200052,
	[OriginalName("ErrPhantomItemType")]
	ErrPhantomItemType = 200053,
	[OriginalName("ErrPhantomInvalidPos")]
	ErrPhantomInvalidPos = 200054,
	[OriginalName("ErrPhantomConfigNotFound")]
	ErrPhantomConfigNotFound = 200055,
	[OriginalName("ErrPhantomItemNotExist")]
	ErrPhantomItemNotExist = 200056,
	[OriginalName("ErrPhantomPropNotExist")]
	ErrPhantomPropNotExist = 200057,
	[OriginalName("ErrPhantomQaulityNotExist")]
	ErrPhantomQaulityNotExist = 200058,
	[OriginalName("ErrPhantomBreachNotExist")]
	ErrPhantomBreachNotExist = 200059,
	[OriginalName("ErrPhantomLevelNotEnough")]
	ErrPhantomLevelNotEnough = 200060,
	[OriginalName("ErrPhantomExpItemNotExist")]
	ErrPhantomExpItemNotExist = 200061,
	[OriginalName("ErrPhantomSubPropRandomErr")]
	ErrPhantomSubPropRandomErr = 200062,
	[OriginalName("ErrPhantomSubPropNotEnough")]
	ErrPhantomSubPropNotEnough = 200063,
	[OriginalName("ErrPhantomSubPropGenDupicate")]
	ErrPhantomSubPropGenDupicate = 200064,
	[OriginalName("ErrPhantomSubStrengthenPropNotExist")]
	ErrPhantomSubStrengthenPropNotExist = 200065,
	[OriginalName("ErrPhantomLevelConfigNotExist")]
	ErrPhantomLevelConfigNotExist = 200066,
	[OriginalName("ErrPhantomLevelUpConsumeItemNotEnough")]
	ErrPhantomLevelUpConsumeItemNotEnough = 200067,
	[OriginalName("ErrPhantomLevelUpMaterialLock")]
	ErrPhantomLevelUpMaterialLock = 200068,
	[OriginalName("ErrPhantomLevelUpConsumeItemErr")]
	ErrPhantomLevelUpConsumeItemErr = 200069,
	[OriginalName("ErrPhantomLevelUpRepeatItem")]
	ErrPhantomLevelUpRepeatItem = 200070,
	[OriginalName("ErrPhantomMainPropNotExist")]
	ErrPhantomMainPropNotExist = 200071,
	[OriginalName("ErrPhantomGrowthNotExist")]
	ErrPhantomGrowthNotExist = 200072,
	[OriginalName("ErrPhantomBreachItemCount")]
	ErrPhantomBreachItemCount = 200073,
	[OriginalName("ErrPhantomBreachRepeatItem")]
	ErrPhantomBreachRepeatItem = 200074,
	[OriginalName("ErrPhantomDecomposeEquiped")]
	ErrPhantomDecomposeEquiped = 200075,
	[OriginalName("ErrPhantomDecomposeFail")]
	ErrPhantomDecomposeFail = 200076,
	[OriginalName("ErrPhantomBreachBindItem")]
	ErrPhantomBreachBindItem = 200077,
	[OriginalName("ErrPhantomBreachErrItem")]
	ErrPhantomBreachErrItem = 200078,
	[OriginalName("ErrPhantomRecommendNoData")]
	ErrPhantomRecommendNoData = 200079,
	[OriginalName("ErrPhantomCannotTakeOff")]
	ErrPhantomCannotTakeOff = 200080,
	[OriginalName("ErrPhantomCannotReplace")]
	ErrPhantomCannotReplace = 200081,
	[OriginalName("ErrVisionSkillFavoriteTypeLimit")]
	ErrVisionSkillFavoriteTypeLimit = 200082,
	[OriginalName("ErrVisionSkillFavoriteCountLimit")]
	ErrVisionSkillFavoriteCountLimit = 200083,
	[OriginalName("ErrVisionSkillCfgNotFound")]
	ErrVisionSkillCfgNotFound = 200084,
	[OriginalName("ErrVisionSkillNotFound")]
	ErrVisionSkillNotFound = 200085,
	[OriginalName("ErrVisionSkillLevelUpMax")]
	ErrVisionSkillLevelUpMax = 200086,
	[OriginalName("ErrVisionSkillLevelUpLimit")]
	ErrVisionSkillLevelUpLimit = 200087,
	[OriginalName("ErrVisionSkillSlotNotFound")]
	ErrVisionSkillSlotNotFound = 200088,
	[OriginalName("ErrVisionSkillEquipTypeLimit")]
	ErrVisionSkillEquipTypeLimit = 200089,
	[OriginalName("ErrVisionSkillUnEquipLimit")]
	ErrVisionSkillUnEquipLimit = 200090,
	[OriginalName("ErrVisionSkillGemCfgNotFound")]
	ErrVisionSkillGemCfgNotFound = 200091,
	[OriginalName("ErrVisionSkillEquipLimit")]
	ErrVisionSkillEquipLimit = 200092,
	[OriginalName("ErrVisionSkillGemLimit")]
	ErrVisionSkillGemLimit = 200093,
	[OriginalName("ErrVisionSkillOperFail")]
	ErrVisionSkillOperFail = 200094,
	[OriginalName("ErrVisionSkillSlotEquipLimit")]
	ErrVisionSkillSlotEquipLimit = 200095,
	[OriginalName("ErrExploreSkillRouletteRepeat")]
	ErrExploreSkillRouletteRepeat = 200096,
	[OriginalName("ErrItemCfgNotFound")]
	ErrItemCfgNotFound = 200097,
	[OriginalName("ErrItemNotFound")]
	ErrItemNotFound = 200098,
	[OriginalName("ErrItemNotEnough")]
	ErrItemNotEnough = 200099,
	[OriginalName("ErrItemDecomposeLimit")]
	ErrItemDecomposeLimit = 200100,
	[OriginalName("ErrItemUseLevelLimit")]
	ErrItemUseLevelLimit = 200101,
	[OriginalName("ErrItemLockLimit")]
	ErrItemLockLimit = 200102,
	[OriginalName("ErrItemInvalidParams")]
	ErrItemInvalidParams = 200103,
	[OriginalName("ErrItemDecomposeFail")]
	ErrItemDecomposeFail = 200104,
	[OriginalName("ErrItemUseFail")]
	ErrItemUseFail = 200105,
	[OriginalName("ErrExchangeRewardCostItemNotEnough")]
	ErrExchangeRewardCostItemNotEnough = 200106,
	[OriginalName("ExchangeRewardSuccess")]
	ExchangeRewardSuccess = 200107,
	[OriginalName("ErrPkgCapacityNotEnough")]
	ErrPkgCapacityNotEnough = 200108,
	[OriginalName("ErrGiftOptionalCount")]
	ErrGiftOptionalCount = 200109,
	[OriginalName("ErrGiftOptionalNotExists")]
	ErrGiftOptionalNotExists = 200110,
	[OriginalName("ErrGiftNotExists")]
	ErrGiftNotExists = 200111,
	[OriginalName("ErrItemCount")]
	ErrItemCount = 200112,
	[OriginalName("ErrItemIdNotContain")]
	ErrItemIdNotContain = 200113,
	[OriginalName("ErrItemTypeNotContain")]
	ErrItemTypeNotContain = 200114,
	[OriginalName("ErrCalabashMaxLevel")]
	ErrCalabashMaxLevel = 200115,
	[OriginalName("ErrCalabashConfig")]
	ErrCalabashConfig = 200116,
	[OriginalName("ErrCalabashLevelUp")]
	ErrCalabashLevelUp = 200117,
	[OriginalName("ErrCalabashExp")]
	ErrCalabashExp = 200118,
	[OriginalName("ErrCalabashDevelopNoReward")]
	ErrCalabashDevelopNoReward = 200119,
	[OriginalName("ErrCalabashMonsterNotFound")]
	ErrCalabashMonsterNotFound = 200120,
	[OriginalName("PropRewardTips")]
	PropRewardTips = 200121,
	[OriginalName("ErrEnergyMaxCharge")]
	ErrEnergyMaxCharge = 200122,
	[OriginalName("ErrStateCanotTeleport")]
	ErrStateCanotTeleport = 200123,
	[OriginalName("ErrStateCannotEnterInst")]
	ErrStateCannotEnterInst = 200124,
	[OriginalName("ErrStateCannotOnline")]
	ErrStateCannotOnline = 200125,
	[OriginalName("ErrStateCannotChangeFormation")]
	ErrStateCannotChangeFormation = 200126,
	[OriginalName("ErrReportPlayerCountLimit")]
	ErrReportPlayerCountLimit = 200127,
	[OriginalName("ErrReportPlayerReasonNotFound")]
	ErrReportPlayerReasonNotFound = 200128,
	[OriginalName("ErrReportMessageLengthLimit")]
	ErrReportMessageLengthLimit = 200129,
	[OriginalName("ErrCookingToolFixed")]
	ErrCookingToolFixed = 200130,
	[OriginalName("ErrCookingFormulaNotFound")]
	ErrCookingFormulaNotFound = 200131,
	[OriginalName("ErrCookingCount")]
	ErrCookingCount = 200132,
	[OriginalName("ErrCookingProcessNotFound")]
	ErrCookingProcessNotFound = 200133,
	[OriginalName("ErrCookingLevelNotFound")]
	ErrCookingLevelNotFound = 200134,
	[OriginalName("ErrCookingLevelLimt")]
	ErrCookingLevelLimt = 200135,
	[OriginalName("ErrCookingInteractiveNotFound")]
	ErrCookingInteractiveNotFound = 200136,
	[OriginalName("ErrCookingFuncNotOpen")]
	ErrCookingFuncNotOpen = 200137,
	[OriginalName("ErrChallengeNotFound")]
	ErrChallengeNotFound = 200138,
	[OriginalName("ErrChallengeNoTeam")]
	ErrChallengeNoTeam = 200139,
	[OriginalName("ErrChallengeTeamLimit")]
	ErrChallengeTeamLimit = 200140,
	[OriginalName("ErrChallengeTeamMemLimit")]
	ErrChallengeTeamMemLimit = 200141,
	[OriginalName("ErrChallengeChangeFormation")]
	ErrChallengeChangeFormation = 200142,
	[OriginalName("ErrChallengeFunNotOpen")]
	ErrChallengeFunNotOpen = 200143,
	[OriginalName("ErrChallengeSeasonUpdate")]
	ErrChallengeSeasonUpdate = 200144,
	[OriginalName("ErrChallengeLockRoleLimit")]
	ErrChallengeLockRoleLimit = 200145,
	[OriginalName("ErrChallengeRoleLocked")]
	ErrChallengeRoleLocked = 200146,
	[OriginalName("ErrChallengeNoRoleAlive")]
	ErrChallengeNoRoleAlive = 200147,
	[OriginalName("ErrChallengeFormationEmpty")]
	ErrChallengeFormationEmpty = 200148,
	[OriginalName("ErrCycleChallengeNoRoleAlive")]
	ErrCycleChallengeNoRoleAlive = 200149,
	[OriginalName("ErrCycleChallengeFormationEmpty")]
	ErrCycleChallengeFormationEmpty = 200150,
	[OriginalName("ErrInfluenceLocked")]
	ErrInfluenceLocked = 200151,
	[OriginalName("ErrInfluenceRewardNotFound")]
	ErrInfluenceRewardNotFound = 200152,
	[OriginalName("ErrInfluenceConfigNotFound")]
	ErrInfluenceConfigNotFound = 200153,
	[OriginalName("ErrReputationLimit")]
	ErrReputationLimit = 200154,
	[OriginalName("ErrInfluenceRewardFailed")]
	ErrInfluenceRewardFailed = 200155,
	[OriginalName("ErrInfluenceFunNotOpen")]
	ErrInfluenceFunNotOpen = 200156,
	[OriginalName("ErrForgeFuncNotOpen")]
	ErrForgeFuncNotOpen = 200157,
	[OriginalName("ErrForgeCountLimit")]
	ErrForgeCountLimit = 200158,
	[OriginalName("ErrForgeLocked")]
	ErrForgeLocked = 200159,
	[OriginalName("ErrForgeConfigNotFound")]
	ErrForgeConfigNotFound = 200160,
	[OriginalName("ErrForgeUnlocked")]
	ErrForgeUnlocked = 200161,
	[OriginalName("ErrSynthesisFuncNotOpen")]
	ErrSynthesisFuncNotOpen = 200162,
	[OriginalName("ErrSynthesisConfigNotFound")]
	ErrSynthesisConfigNotFound = 200163,
	[OriginalName("ErrSynthesisCountLimit")]
	ErrSynthesisCountLimit = 200164,
	[OriginalName("ErrSynthesisLocked")]
	ErrSynthesisLocked = 200165,
	[OriginalName("ErrSynthesisLevelNotFound")]
	ErrSynthesisLevelNotFound = 200166,
	[OriginalName("ErrSynthesisLevelLimit")]
	ErrSynthesisLevelLimit = 200167,
	[OriginalName("ErrSynthesisCannotUnlock")]
	ErrSynthesisCannotUnlock = 200168,
	[OriginalName("ErrSynthesisUnlocked")]
	ErrSynthesisUnlocked = 200169,
	[OriginalName("ErrTrialRoleCannotMatch")]
	ErrTrialRoleCannotMatch = 200170,
	[OriginalName("ErrPhantomFormationTeleport")]
	ErrPhantomFormationTeleport = 200171,
	[OriginalName("ErrPhantomFormationEnterInst")]
	ErrPhantomFormationEnterInst = 200172,
	[OriginalName("ErrPhantomFormationMultiPlay")]
	ErrPhantomFormationMultiPlay = 200173,
	[OriginalName("ErrPhantomFormationAdvice")]
	ErrPhantomFormationAdvice = 200174,
	[OriginalName("ErrPhantomFormationChangeFormation")]
	ErrPhantomFormationChangeFormation = 200175,
	[OriginalName("ErrPhantomFormationRepeat")]
	ErrPhantomFormationRepeat = 200176,
	[OriginalName("ErrPhantomFormationChangeFailed")]
	ErrPhantomFormationChangeFailed = 200177,
	[OriginalName("ErrRoleChangeRoleCreateFailed")]
	ErrRoleChangeRoleCreateFailed = 200178,
	[OriginalName("ErrRoleChangeRoleUpdateCreateFailed")]
	ErrRoleChangeRoleUpdateCreateFailed = 200179,
	[OriginalName("ErrRoleChangeRoleNotUnlock")]
	ErrRoleChangeRoleNotUnlock = 200180,
	[OriginalName("ErrRoleChangeMultiPlay")]
	ErrRoleChangeMultiPlay = 200181,
	[OriginalName("ErrRoleChangeInst")]
	ErrRoleChangeInst = 200182,
	[OriginalName("ErrRoleChangeElementFunc")]
	ErrRoleChangeElementFunc = 200183,
	[OriginalName("ErrPhantomFormationCannotJoin")]
	ErrPhantomFormationCannotJoin = 200184,
	[OriginalName("ErrPhantomFormationHost")]
	ErrPhantomFormationHost = 200185,
	[OriginalName("ErrRoleChangeShowAllRole")]
	ErrRoleChangeShowAllRole = 200186,
	[OriginalName("ErrInteractBoardEntityNotFound")]
	ErrInteractBoardEntityNotFound = 200187,
	[OriginalName("ErrInteractBoardRange")]
	ErrInteractBoardRange = 200188,
	[OriginalName("ErrInteractBoardSystemNotFound")]
	ErrInteractBoardSystemNotFound = 200189,
	[OriginalName("ErrInteractBoardEntityConfig")]
	ErrInteractBoardEntityConfig = 200190,
	[OriginalName("ErrInteractEntranceNotFound")]
	ErrInteractEntranceNotFound = 200191,
	[OriginalName("ErrInteractEntranceNotMatch")]
	ErrInteractEntranceNotMatch = 200192,
	[OriginalName("ErrItemMaxUseCount")]
	ErrItemMaxUseCount = 200193,
	[OriginalName("ErrFuncNotExist")]
	ErrFuncNotExist = 200194,
	[OriginalName("ErrPhantomChangeInBattle")]
	ErrPhantomChangeInBattle = 200195,
	[OriginalName("ErrItemCanNotDestroy")]
	ErrItemCanNotDestroy = 200196,
	[OriginalName("ErrPhantomEquipSourceCost")]
	ErrPhantomEquipSourceCost = 200197,
	[OriginalName("ErrPhantomEquipTargetCost")]
	ErrPhantomEquipTargetCost = 200198,
	[OriginalName("ErrPhantomEquipDuplicate")]
	ErrPhantomEquipDuplicate = 200199,
	[OriginalName("ErrPhantomAutoEquipFromOther")]
	ErrPhantomAutoEquipFromOther = 200200,
	[OriginalName("ErrPhantomConsumeItemCount")]
	ErrPhantomConsumeItemCount = 200201,
	[OriginalName("ErrPhantomConsumeItemDuplicate")]
	ErrPhantomConsumeItemDuplicate = 200202,
	[OriginalName("ErrPhantomConsumeItemIncrDuplicate")]
	ErrPhantomConsumeItemIncrDuplicate = 200203,
	[OriginalName("ErrPhantomConsumeItem")]
	ErrPhantomConsumeItem = 200204,
	[OriginalName("ErrPhantomConsumeNoExp")]
	ErrPhantomConsumeNoExp = 200205,
	[OriginalName("ErrPhantomBreachPos")]
	ErrPhantomBreachPos = 200206,
	[OriginalName("ErrPhantomBreachSuspend")]
	ErrPhantomBreachSuspend = 200207,
	[OriginalName("ErrPhantomBreachQuality")]
	ErrPhantomBreachQuality = 200208,
	[OriginalName("ErrPhantomBreachExp")]
	ErrPhantomBreachExp = 200209,
	[OriginalName("ErrPhantomBreachConsumeItem")]
	ErrPhantomBreachConsumeItem = 200210,
	[OriginalName("ErrPhantomBreachNoSuspend")]
	ErrPhantomBreachNoSuspend = 200211,
	[OriginalName("ErrPhantomSpecialSkillRole")]
	ErrPhantomSpecialSkillRole = 200212,
	[OriginalName("ErrPhantomNotEquip")]
	ErrPhantomNotEquip = 200213,
	[OriginalName("ErrPhantomSpecilSkillPos")]
	ErrPhantomSpecilSkillPos = 200214,
	[OriginalName("ErrPhantomSubPropPlanConfig")]
	ErrPhantomSubPropPlanConfig = 200215,
	[OriginalName("ErrPhantomMainPropGenFail")]
	ErrPhantomMainPropGenFail = 200216,
	[OriginalName("ErrLivenessFuncNotOpen")]
	ErrLivenessFuncNotOpen = 200217,
	[OriginalName("ErrLivenessTaskNotFound")]
	ErrLivenessTaskNotFound = 200218,
	[OriginalName("ErrLivenessTaskDataNotFound")]
	ErrLivenessTaskDataNotFound = 200219,
	[OriginalName("ErrLivenessTaskNotFinish")]
	ErrLivenessTaskNotFinish = 200220,
	[OriginalName("ErrLivenessTaskRewarded")]
	ErrLivenessTaskRewarded = 200221,
	[OriginalName("ErrLivenessRewardNotFound")]
	ErrLivenessRewardNotFound = 200222,
	[OriginalName("ErrLivenessGoalNotReach")]
	ErrLivenessGoalNotReach = 200223,
	[OriginalName("ErrLivenessRewardParam")]
	ErrLivenessRewardParam = 200224,
	[OriginalName("ErrLivenessTaskRewardParam")]
	ErrLivenessTaskRewardParam = 200225,
	[OriginalName("ErrWeaponLevelUpComsumeCount")]
	ErrWeaponLevelUpComsumeCount = 200226,
	[OriginalName("ErrWeaponConsumeSelf")]
	ErrWeaponConsumeSelf = 200227,
	[OriginalName("ErrWeaponConsumeItemNotFound")]
	ErrWeaponConsumeItemNotFound = 200228,
	[OriginalName("ErrWeaponConsumeItemIdNotFound")]
	ErrWeaponConsumeItemIdNotFound = 200229,
	[OriginalName("ErrWeaponLocked")]
	ErrWeaponLocked = 200230,
	[OriginalName("ErrWeaponConsumeDuplicate")]
	ErrWeaponConsumeDuplicate = 200231,
	[OriginalName("ErrWeaponEquiped")]
	ErrWeaponEquiped = 200232,
	[OriginalName("ErrWeaponLevelUpItemDuplicate")]
	ErrWeaponLevelUpItemDuplicate = 200233,
	[OriginalName("ErrWeaponLevelUpNoExp")]
	ErrWeaponLevelUpNoExp = 200234,
	[OriginalName("ErrWeaponLevelUpLevel")]
	ErrWeaponLevelUpLevel = 200235,
	[OriginalName("ErrPhantomMainPropNotMatch")]
	ErrPhantomMainPropNotMatch = 200236,
	[OriginalName("ErrPhantomSubPropNotMatch")]
	ErrPhantomSubPropNotMatch = 200237,
	[OriginalName("ErrPhantomEquiped")]
	ErrPhantomEquiped = 200238,
	[OriginalName("ErrAdviceNotInit")]
	ErrAdviceNotInit = 200239,
	[OriginalName("ErrTowerChallengeNotOpen")]
	ErrTowerChallengeNotOpen = 200240,
	[OriginalName("ErrTowerNotInChallenge")]
	ErrTowerNotInChallenge = 200241,
	[OriginalName("ErrTowerConfigNotFound")]
	ErrTowerConfigNotFound = 200242,
	[OriginalName("ErrTowerChallengeNotInOpenTime")]
	ErrTowerChallengeNotInOpenTime = 200243,
	[OriginalName("ErrTowerInChallenge")]
	ErrTowerInChallenge = 200244,
	[OriginalName("ErrTowerFormationCount")]
	ErrTowerFormationCount = 200245,
	[OriginalName("ErrTowerFormationRoleDuplicate")]
	ErrTowerFormationRoleDuplicate = 200246,
	[OriginalName("ErrTowerRoleCost")]
	ErrTowerRoleCost = 200247,
	[OriginalName("ErrTowerDifficultyNotClear")]
	ErrTowerDifficultyNotClear = 200248,
	[OriginalName("ErrTowerFloorNotClear")]
	ErrTowerFloorNotClear = 200249,
	[OriginalName("ErrTowerAreaNotClear")]
	ErrTowerAreaNotClear = 200250,
	[OriginalName("ErrTowerRecommendNotSettle")]
	ErrTowerRecommendNotSettle = 200251,
	[OriginalName("ErrTowerRewardNotFound")]
	ErrTowerRewardNotFound = 200252,
	[OriginalName("ErrTowerNoReward")]
	ErrTowerNoReward = 200253,
	[OriginalName("ErrTowerRewarded")]
	ErrTowerRewarded = 200254,
	[OriginalName("ErrTowerRewardTarget")]
	ErrTowerRewardTarget = 200255,
	[OriginalName("ErrTowerSeasonUpdate")]
	ErrTowerSeasonUpdate = 200256,
	[OriginalName("ErrLordGymConfigNotFound")]
	ErrLordGymConfigNotFound = 200257,
	[OriginalName("ErrLordGymNotInPlay")]
	ErrLordGymNotInPlay = 200258,
	[OriginalName("ErrLordGymLock")]
	ErrLordGymLock = 200259,
	[OriginalName("ErrLordGymBtTreeNotFound")]
	ErrLordGymBtTreeNotFound = 200260,
	[OriginalName("ErrRoleSexFuncNotOpen")]
	ErrRoleSexFuncNotOpen = 200261,
	[OriginalName("ErrPhantomSubPropLocked")]
	ErrPhantomSubPropLocked = 200262,
	[OriginalName("ErrPhantomIdentifyNoCost")]
	ErrPhantomIdentifyNoCost = 200263,
	[OriginalName("ErrGiftPackType")]
	ErrGiftPackType = 200264,
	[OriginalName("ErrGiftPackUseLimit")]
	ErrGiftPackUseLimit = 200265,
	[OriginalName("ErrCdKeyNotEnable")]
	ErrCdKeyNotEnable = 200266,
	[OriginalName("ErrCdKeyRequestCount")]
	ErrCdKeyRequestCount = 200267,
	[OriginalName("ErrCdKeyRequestErr")]
	ErrCdKeyRequestErr = 200268,
	[OriginalName("ErrCdKeyRequestDataErr")]
	ErrCdKeyRequestDataErr = 200269,
	[OriginalName("ErrCdKeyException")]
	ErrCdKeyException = 200270,
	[OriginalName("ErrCdKeyProcessCount")]
	ErrCdKeyProcessCount = 200271,
	[OriginalName("ErrCdKeyNotFound")]
	ErrCdKeyNotFound = 200272,
	[OriginalName("ErrCdKeyBatchNotFound")]
	ErrCdKeyBatchNotFound = 200273,
	[OriginalName("ErrCdKeyNotInValidTime")]
	ErrCdKeyNotInValidTime = 200274,
	[OriginalName("ErrCdKeyBatchMaxCount")]
	ErrCdKeyBatchMaxCount = 200275,
	[OriginalName("ErrCdKeyEachPlayerMaxCount")]
	ErrCdKeyEachPlayerMaxCount = 200276,
	[OriginalName("ErrCdKeyGroupCount")]
	ErrCdKeyGroupCount = 200277,
	[OriginalName("ErrCdKeyCondition")]
	ErrCdKeyCondition = 200278,
	[OriginalName("ErrCdKeyAddCountFail")]
	ErrCdKeyAddCountFail = 200279,
	[OriginalName("ErrCdKeyLength")]
	ErrCdKeyLength = 200280,
	[OriginalName("ErrCdKeyCharacter")]
	ErrCdKeyCharacter = 200281,
	[OriginalName("ErrGiftPackRandomErr")]
	ErrGiftPackRandomErr = 200282,
	[OriginalName("ErrReconnectUserWhiteList")]
	ErrReconnectUserWhiteList = 200283,
	[OriginalName("ErrReconnectChannelWhiteList")]
	ErrReconnectChannelWhiteList = 200284,
	[OriginalName("ErrReconnectIpInvalid")]
	ErrReconnectIpInvalid = 200285,
	[OriginalName("ErrReconnectIpWhiteList")]
	ErrReconnectIpWhiteList = 200286,
	[OriginalName("ErrCdKeyExpire")]
	ErrCdKeyExpire = 200287,
	[OriginalName("ErrWeaponResonLevelLimit")]
	ErrWeaponResonLevelLimit = 200288,
	[OriginalName("ErrWeaponConfigNotFound")]
	ErrWeaponConfigNotFound = 200289,
	[OriginalName("ErrWeaponResonConfigNotFound")]
	ErrWeaponResonConfigNotFound = 200290,
	[OriginalName("ErrWeaponResonConsumeItem")]
	ErrWeaponResonConsumeItem = 200291,
	[OriginalName("ErrWeaponResonConsumeGold")]
	ErrWeaponResonConsumeGold = 200292,
	[OriginalName("ErrDestroyItemDuplicate")]
	ErrDestroyItemDuplicate = 200293,
	[OriginalName("ErrDestroyWeapon")]
	ErrDestroyWeapon = 200294,
	[OriginalName("ErrCannotDestroyItem")]
	ErrCannotDestroyItem = 200295,
	[OriginalName("ErrCannotDestroyPhantom")]
	ErrCannotDestroyPhantom = 200296,
	[OriginalName("ErrCannotDestroyWeaponForm")]
	ErrCannotDestroyWeaponForm = 200297,
	[OriginalName("ErrCannotDestroyItemUnknown")]
	ErrCannotDestroyItemUnknown = 200298,
	[OriginalName("ErrWeaponConsumeQuality")]
	ErrWeaponConsumeQuality = 200299,
	[OriginalName("ErrPhantomSkinChangeCd")]
	ErrPhantomSkinChangeCd = 200300,
	[OriginalName("ErrPhantomSkinUnlock")]
	ErrPhantomSkinUnlock = 200301,
	[OriginalName("ErrPhantomSkinMatch")]
	ErrPhantomSkinMatch = 200302,
	[OriginalName("ErrLoginGameTainted")]
	ErrLoginGameTainted = 200303,
	[OriginalName("ErrCookLimitCount")]
	ErrCookLimitCount = 200304,
	[OriginalName("ErrCookLimitTime")]
	ErrCookLimitTime = 200305,
	[OriginalName("ErrForgeLimitCount")]
	ErrForgeLimitCount = 200306,
	[OriginalName("ErrForgeLimitTime")]
	ErrForgeLimitTime = 200307,
	[OriginalName("ErrSynthesisLimitCount")]
	ErrSynthesisLimitCount = 200308,
	[OriginalName("ErrSynthesisLimitTime")]
	ErrSynthesisLimitTime = 200309,
	[OriginalName("ErrLoginIpBan")]
	ErrLoginIpBan = 200310,
	[OriginalName("ErrLoginDeviceBan")]
	ErrLoginDeviceBan = 200311,
	[OriginalName("ErrRoleNameEmpty")]
	ErrRoleNameEmpty = 200312,
	[OriginalName("ErrAdviceLength")]
	ErrAdviceLength = 200313,
	[OriginalName("ErrPhantomRefiningCount")]
	ErrPhantomRefiningCount = 200314,
	[OriginalName("ErrPhantomRefiningScore")]
	ErrPhantomRefiningScore = 200315,
	[OriginalName("ErrPhantomRefiningTotalScore")]
	ErrPhantomRefiningTotalScore = 200316,
	[OriginalName("ErrPhantomRefiningDeveloped")]
	ErrPhantomRefiningDeveloped = 200317,
	[OriginalName("ErrPhotoMemoryCollectConfig")]
	ErrPhotoMemoryCollectConfig = 200318,
	[OriginalName("ErrPhotoMemoryFuncNotOpen")]
	ErrPhotoMemoryFuncNotOpen = 200319,
	[OriginalName("ErrPhotoMemoryCollectLock")]
	ErrPhotoMemoryCollectLock = 200320,
	[OriginalName("ErrPhotoMemoryCollectRewarded")]
	ErrPhotoMemoryCollectRewarded = 200321,
	[OriginalName("ErrRoleCount")]
	ErrRoleCount = 200322,
	[OriginalName("ErrCookFormulaUnlocked")]
	ErrCookFormulaUnlocked = 200323,
	[OriginalName("ErrForgeFormulaUnlocked")]
	ErrForgeFormulaUnlocked = 200324,
	[OriginalName("ErrSynthesisFormulaUnlocked")]
	ErrSynthesisFormulaUnlocked = 200325,
	[OriginalName("ErrCookFormulaBuyCount")]
	ErrCookFormulaBuyCount = 200326,
	[OriginalName("ErrForgeFormulaBuyCount")]
	ErrForgeFormulaBuyCount = 200327,
	[OriginalName("ErrSynthesisFormulaBuyCount")]
	ErrSynthesisFormulaBuyCount = 200328,
	[OriginalName("ErrCdKeyDailyVerifyCount")]
	ErrCdKeyDailyVerifyCount = 200329,
	[OriginalName("ErrLongShanTaskNotFound")]
	ErrLongShanTaskNotFound = 200330,
	[OriginalName("ErrLongShanActivityClosed")]
	ErrLongShanActivityClosed = 200331,
	[OriginalName("ErrLongShanTaskNotAccept")]
	ErrLongShanTaskNotAccept = 200332,
	[OriginalName("ErrLongShanTaskNotComplete")]
	ErrLongShanTaskNotComplete = 200333,
	[OriginalName("ErrLongShanTaskRewarded")]
	ErrLongShanTaskRewarded = 200334,
	[OriginalName("ErrTowerDefenceRewardParamErr")]
	ErrTowerDefenceRewardParamErr = 200335,
	[OriginalName("ErrTowerDefenceInstanceNotFound")]
	ErrTowerDefenceInstanceNotFound = 200336,
	[OriginalName("ErrTowerDefenceActivityNotOpen")]
	ErrTowerDefenceActivityNotOpen = 200337,
	[OriginalName("ErrTowerDefenceActivityDataNotFound")]
	ErrTowerDefenceActivityDataNotFound = 200338,
	[OriginalName("ErrTowerDefenceInstDataNotFound")]
	ErrTowerDefenceInstDataNotFound = 200339,
	[OriginalName("ErrTowerDefenceInstRewarded")]
	ErrTowerDefenceInstRewarded = 200340,
	[OriginalName("ErrTowerDefenceInstScoreNotEnough")]
	ErrTowerDefenceInstScoreNotEnough = 200341,
	[OriginalName("ErrTowerDefenceScoreRewarded")]
	ErrTowerDefenceScoreRewarded = 200342,
	[OriginalName("ErrTowerDefenceScoreRewardNotEnough")]
	ErrTowerDefenceScoreRewardNotEnough = 200343,
	[OriginalName("ErrTowerDefenceScoreRewardNotFound")]
	ErrTowerDefenceScoreRewardNotFound = 200344,
	[OriginalName("ErrTowerDefenceInstBuffNotEnable")]
	ErrTowerDefenceInstBuffNotEnable = 200345,
	[OriginalName("ErrTowerDefencePhantomDuplicate")]
	ErrTowerDefencePhantomDuplicate = 200346,
	[OriginalName("ErrTowerDefencePhantomNotSelect")]
	ErrTowerDefencePhantomNotSelect = 200347,
	[OriginalName("ErrorTowerDefenceInstNotOpen")]
	ErrorTowerDefenceInstNotOpen = 200348,
	[OriginalName("ErrorTowerDefenceInstCondition")]
	ErrorTowerDefenceInstCondition = 200349,
	[OriginalName("ErrNameModifyCd")]
	ErrNameModifyCd = 200350,
	[OriginalName("ErrNameVerifying")]
	ErrNameVerifying = 200351,
	[OriginalName("ErrTimePointRewardActivityConfigNotFound")]
	ErrTimePointRewardActivityConfigNotFound = 200352,
	[OriginalName("ErrTimePointRewardActivityNotOpen")]
	ErrTimePointRewardActivityNotOpen = 200353,
	[OriginalName("ErrTimePointRewardActivityRewarded")]
	ErrTimePointRewardActivityRewarded = 200354,
	[OriginalName("ErrTimePointRewardActivityTime")]
	ErrTimePointRewardActivityTime = 200355,
	[OriginalName("ErrCDKeyVerifying")]
	ErrCdkeyVerifying = 200356,
	[OriginalName("ErrorTowerDefenceInstLocked")]
	ErrorTowerDefenceInstLocked = 200357,
	[OriginalName("ErrTrackMoonEntrustLocked")]
	ErrTrackMoonEntrustLocked = 200358,
	[OriginalName("ErrTrackMoonRoleLocked")]
	ErrTrackMoonRoleLocked = 200359,
	[OriginalName("ErrTrackMoonBuildLocked")]
	ErrTrackMoonBuildLocked = 200360,
	[OriginalName("ErrTrackMoonBuildEntity")]
	ErrTrackMoonBuildEntity = 200361,
	[OriginalName("ErrCopyUserRequestErr")]
	ErrCopyUserRequestErr = 200362,
	[OriginalName("ErrCopyUserInserting")]
	ErrCopyUserInserting = 200363,
	[OriginalName("ErrCopyUserErr")]
	ErrCopyUserErr = 200364,
	[OriginalName("ErrCopyUserDataErr")]
	ErrCopyUserDataErr = 200365,
	[OriginalName("ErrCopyUserInsertErr")]
	ErrCopyUserInsertErr = 200366,
	[OriginalName("ErrCopyUserInsertFailed")]
	ErrCopyUserInsertFailed = 200367,
	[OriginalName("ErrRiskHarvestBuffGroupNotFound")]
	ErrRiskHarvestBuffGroupNotFound = 200368,
	[OriginalName("ErrRiskHarvestActivityClosePlay")]
	ErrRiskHarvestActivityClosePlay = 200369,
	[OriginalName("ErrRiskHarvestModeChangeClosePlay")]
	ErrRiskHarvestModeChangeClosePlay = 200370,
	[OriginalName("ErrRiskHarvestLeaveClosePlay")]
	ErrRiskHarvestLeaveClosePlay = 200371,
	[OriginalName("ErrRiskHarvestInstNotFound")]
	ErrRiskHarvestInstNotFound = 200372,
	[OriginalName("ErrRiskHarvestActivityNotOpen")]
	ErrRiskHarvestActivityNotOpen = 200373,
	[OriginalName("ErrRiskHarvestInstDataNotFound")]
	ErrRiskHarvestInstDataNotFound = 200374,
	[OriginalName("ErrRiskHarvestInstRewarded")]
	ErrRiskHarvestInstRewarded = 200375,
	[OriginalName("ErrRiskHarvestInstNotPass")]
	ErrRiskHarvestInstNotPass = 200376,
	[OriginalName("ErrRiskHarvestScoreRewardNotFound")]
	ErrRiskHarvestScoreRewardNotFound = 200377,
	[OriginalName("ErrRiskHarvestScoreRewarded")]
	ErrRiskHarvestScoreRewarded = 200378,
	[OriginalName("ErrRiskHarvestScoreNotEnough")]
	ErrRiskHarvestScoreNotEnough = 200379,
	[OriginalName("ErrRiskHarvestRoleTrial")]
	ErrRiskHarvestRoleTrial = 200380,
	[OriginalName("ErrRiskHarvestMatching")]
	ErrRiskHarvestMatching = 200381,
	[OriginalName("ErrRiskHarvestNotDefaultWorld")]
	ErrRiskHarvestNotDefaultWorld = 200382,
	[OriginalName("ErrRiskHarvestMultiMode")]
	ErrRiskHarvestMultiMode = 200383,
	[OriginalName("ErrRiskHarvestInstLocked")]
	ErrRiskHarvestInstLocked = 200384,
	[OriginalName("ErrRiskHarvestInstTeleportEntityNotFound")]
	ErrRiskHarvestInstTeleportEntityNotFound = 200385,
	[OriginalName("ErrRiskHarvestInstOpen")]
	ErrRiskHarvestInstOpen = 200386,
	[OriginalName("ErrRiskHarvestPlayOpenFailed")]
	ErrRiskHarvestPlayOpenFailed = 200387,
	[OriginalName("ErrRiskHarvestPlayDataNotFound")]
	ErrRiskHarvestPlayDataNotFound = 200388,
	[OriginalName("ErrRiskHarvestBuffNoReward")]
	ErrRiskHarvestBuffNoReward = 200389,
	[OriginalName("ErrRiskHarvestBuffRewarded")]
	ErrRiskHarvestBuffRewarded = 200390,
	[OriginalName("ErrRiskHarvestBuffLocked")]
	ErrRiskHarvestBuffLocked = 200391,
	[OriginalName("ErrRiskHarvestBuffCountRewardNotFound")]
	ErrRiskHarvestBuffCountRewardNotFound = 200392,
	[OriginalName("ErrRiskHarvestBuffCountRewarded")]
	ErrRiskHarvestBuffCountRewarded = 200393,
	[OriginalName("ErrRiskHarvestBuffCountNotEnough")]
	ErrRiskHarvestBuffCountNotEnough = 200394,
	[OriginalName("ErrRiskHarvestInstScoreNotEnough")]
	ErrRiskHarvestInstScoreNotEnough = 200395,
	[OriginalName("ErrItemDisuseLimit")]
	ErrItemDisuseLimit = 200396,
	[OriginalName("ErrItemDisuseFunc")]
	ErrItemDisuseFunc = 200397,
	[OriginalName("ErrPhantomRefiningMaxCount")]
	ErrPhantomRefiningMaxCount = 200398,
	[OriginalName("ErrPhantomRefiningDulplicate")]
	ErrPhantomRefiningDulplicate = 200399,
	[OriginalName("ErrPhantomNotNormal")]
	ErrPhantomNotNormal = 200400,
	[OriginalName("ErrGetSelfPsnOnlineId")]
	ErrGetSelfPsnOnlineId = 200401,
	[OriginalName("ErrGetPsnUserPlayerErr")]
	ErrGetPsnUserPlayerErr = 200402,
	[OriginalName("ErrTowerDefenceHostLeave")]
	ErrTowerDefenceHostLeave = 200403,
	[OriginalName("ErrRiskHarvestNotInInst")]
	ErrRiskHarvestNotInInst = 200404,
	[OriginalName("ErrEnterInstTypeErr")]
	ErrEnterInstTypeErr = 200405,
	[OriginalName("ErrInputSettingCount")]
	ErrInputSettingCount = 200406,
	[OriginalName("ErrInputSettingDeviceType")]
	ErrInputSettingDeviceType = 200407,
	[OriginalName("ErrInputSettingActionCount")]
	ErrInputSettingActionCount = 200408,
	[OriginalName("ErrInputSettingAxisCount")]
	ErrInputSettingAxisCount = 200409,
	[OriginalName("ErrInputCombinationActionCount")]
	ErrInputCombinationActionCount = 200410,
	[OriginalName("ErrInputCombinationAxisCount")]
	ErrInputCombinationAxisCount = 200411,
	[OriginalName("ErrInputSettingActionName")]
	ErrInputSettingActionName = 200412,
	[OriginalName("ErrInputSettingAxisName")]
	ErrInputSettingAxisName = 200413,
	[OriginalName("ErrInputCombinationActionName")]
	ErrInputCombinationActionName = 200414,
	[OriginalName("ErrInputCombinationAxisName")]
	ErrInputCombinationAxisName = 200415,
	[OriginalName("ErrInputActionKeyNameLength")]
	ErrInputActionKeyNameLength = 200416,
	[OriginalName("ErrInputActionKeyLength")]
	ErrInputActionKeyLength = 200417,
	[OriginalName("ErrInputAxisKeyNameLength")]
	ErrInputAxisKeyNameLength = 200418,
	[OriginalName("ErrInputAxisKeyLength")]
	ErrInputAxisKeyLength = 200419,
	[OriginalName("ErrInputCombinationActionKeyNameLength")]
	ErrInputCombinationActionKeyNameLength = 200420,
	[OriginalName("ErrInputCombinationActionKeyLength")]
	ErrInputCombinationActionKeyLength = 200421,
	[OriginalName("ErrInputCombinationActionKeyListLength")]
	ErrInputCombinationActionKeyListLength = 200422,
	[OriginalName("ErrInputCombinationAxisKeyNameLength")]
	ErrInputCombinationAxisKeyNameLength = 200423,
	[OriginalName("ErrInputCombinationAxisKeyLength")]
	ErrInputCombinationAxisKeyLength = 200424,
	[OriginalName("ErrInputCombinationAxisKeyListLength")]
	ErrInputCombinationAxisKeyListLength = 200425,
	[OriginalName("ErrInputDeviceSubTypeLength")]
	ErrInputDeviceSubTypeLength = 200426,
	[OriginalName("ErrPSNAccountBlocked")]
	ErrPsnaccountBlocked = 200427,
	[OriginalName("ErrRoleNameInvalid")]
	ErrRoleNameInvalid = 200428,
	[OriginalName("ErrMailBindRewardNotBind")]
	ErrMailBindRewardNotBind = 200429,
	[OriginalName("ErrMailBindRewarded")]
	ErrMailBindRewarded = 200430,
	[OriginalName("ErrInputSettingNull")]
	ErrInputSettingNull = 200431,
	[OriginalName("ErrMultiInstExchangeCountErr")]
	ErrMultiInstExchangeCountErr = 200432,
	[OriginalName("ErrMultiInstExchangeFirstPass")]
	ErrMultiInstExchangeFirstPass = 200433,
	[OriginalName("ErrMultiInstExchangeActivity")]
	ErrMultiInstExchangeActivity = 200434,
	[OriginalName("ErrMultiInstExchangeFuncNotOpen")]
	ErrMultiInstExchangeFuncNotOpen = 200435,
	[OriginalName("ErrMultiInstExchangeTypeErr")]
	ErrMultiInstExchangeTypeErr = 200436,
	[OriginalName("ErrMultiInstExchangeLevelTypeErr")]
	ErrMultiInstExchangeLevelTypeErr = 200437,
	[OriginalName("ErrRoleSkinLocked")]
	ErrRoleSkinLocked = 200438,
	[OriginalName("ErrRoleSkinConfig")]
	ErrRoleSkinConfig = 200439,
	[OriginalName("ErrRoleSkinNotMatch")]
	ErrRoleSkinNotMatch = 200440,
	[OriginalName("ErrRoleSkinWeaponNotSuit")]
	ErrRoleSkinWeaponNotSuit = 200441,
	[OriginalName("ErrSdkLoginResetByPeer")]
	ErrSdkLoginResetByPeer = 200442,
	[OriginalName("ErrSdkLoginHttpRequestException")]
	ErrSdkLoginHttpRequestException = 200443,
	[OriginalName("ErrSdkLoginTaskTimeout")]
	ErrSdkLoginTaskTimeout = 200444,
	[OriginalName("ErrSdkLoginTaskCanceled")]
	ErrSdkLoginTaskCanceled = 200445,
	[OriginalName("ErrSexChangeCd")]
	ErrSexChangeCd = 200446,
	[OriginalName("ErrSexChangeLogout")]
	ErrSexChangeLogout = 200447,
	[OriginalName("ErrSexChangeTrialActive")]
	ErrSexChangeTrialActive = 200448,
	[OriginalName("ErrLobbyListRequestLimit")]
	ErrLobbyListRequestLimit = 200449,
	[OriginalName("ErrLobbyQueryPlayerRequestLimit")]
	ErrLobbyQueryPlayerRequestLimit = 200450,
	[OriginalName("ErrPlayerBasicInfoRequestLimit")]
	ErrPlayerBasicInfoRequestLimit = 200451,
	[OriginalName("ErrBlockPlayerRequestLimit")]
	ErrBlockPlayerRequestLimit = 200452,
	[OriginalName("ErrPsnPlayerInfoRequestLimit")]
	ErrPsnPlayerInfoRequestLimit = 200453,
	[OriginalName("ErrFishingPosInvalidX")]
	ErrFishingPosInvalidX = 200454,
	[OriginalName("ErrFishingPosInvalidY")]
	ErrFishingPosInvalidY = 200455,
	[OriginalName("ErrFishingPosOverlap")]
	ErrFishingPosOverlap = 200456,
	[OriginalName("ErrFishingParamLengthCabinLeft")]
	ErrFishingParamLengthCabinLeft = 200457,
	[OriginalName("ErrFishingParamLengthCabinRight")]
	ErrFishingParamLengthCabinRight = 200458,
	[OriginalName("ErrFishingCabinNotOpen")]
	ErrFishingCabinNotOpen = 200459,
	[OriginalName("ErrFishingCabinNotFound")]
	ErrFishingCabinNotFound = 200460,
	[OriginalName("ErrFishingCountNotMatch")]
	ErrFishingCountNotMatch = 200461,
	[OriginalName("ErrFishingDuplicate")]
	ErrFishingDuplicate = 200462,
	[OriginalName("ErrFishingRemoveItemErr")]
	ErrFishingRemoveItemErr = 200463,
	[OriginalName("ErrFishingItemNotFound")]
	ErrFishingItemNotFound = 200464,
	[OriginalName("ErrFishingCountNotMatchRequest")]
	ErrFishingCountNotMatchRequest = 200465,
	[OriginalName("ErrFishingCountNotMatchCabin")]
	ErrFishingCountNotMatchCabin = 200466,
	[OriginalName("ErrFishingHandInNotMatch")]
	ErrFishingHandInNotMatch = 200467,
	[OriginalName("ErrFishingQuickSellNoItem")]
	ErrFishingQuickSellNoItem = 200468,
	[OriginalName("ErrFishingNoQuickSell")]
	ErrFishingNoQuickSell = 200469,
	[OriginalName("ErrFishingQuickSellConfig")]
	ErrFishingQuickSellConfig = 200470,
	[OriginalName("ErrFishingQuickSellNotFilled")]
	ErrFishingQuickSellNotFilled = 200471,
	[OriginalName("ErrFishingQuickSellItemErr")]
	ErrFishingQuickSellItemErr = 200472,
	[OriginalName("ErrFishingNoSellItem")]
	ErrFishingNoSellItem = 200473,
	[OriginalName("ErrFishingCanNotSell")]
	ErrFishingCanNotSell = 200474,
	[OriginalName("ErrFishingItemConfigNotFound")]
	ErrFishingItemConfigNotFound = 200475,
	[OriginalName("ErrFishingSellItemDuplicate")]
	ErrFishingSellItemDuplicate = 200476,
	[OriginalName("ErrFishingPriceCalFailed")]
	ErrFishingPriceCalFailed = 200477,
	[OriginalName("ErrFishingSellCount")]
	ErrFishingSellCount = 200478,
	[OriginalName("ErrFishingPointNotOpen")]
	ErrFishingPointNotOpen = 200479,
	[OriginalName("ErrFishingPointConfig")]
	ErrFishingPointConfig = 200480,
	[OriginalName("ErrFishingPointCount")]
	ErrFishingPointCount = 200481,
	[OriginalName("ErrFishingTempCabinMax")]
	ErrFishingTempCabinMax = 200482,
	[OriginalName("ErrFishingPointGenFail")]
	ErrFishingPointGenFail = 200483,
	[OriginalName("ErrFishingTechLevel")]
	ErrFishingTechLevel = 200484,
	[OriginalName("ErrFishingPreNodeLock")]
	ErrFishingPreNodeLock = 200485,
	[OriginalName("ErrFishingTechLock")]
	ErrFishingTechLock = 200486,
	[OriginalName("ErrFishingTechConfig")]
	ErrFishingTechConfig = 200487,
	[OriginalName("ErrFishingLevelMax")]
	ErrFishingLevelMax = 200488,
	[OriginalName("ErrFishingSkinConfig")]
	ErrFishingSkinConfig = 200489,
	[OriginalName("ErrFishingPortConfig")]
	ErrFishingPortConfig = 200490,
	[OriginalName("ErrFishingEntrustConfig")]
	ErrFishingEntrustConfig = 200491,
	[OriginalName("ErrFishingEntrustNotAccepted")]
	ErrFishingEntrustNotAccepted = 200492,
	[OriginalName("ErrFishingEntrustNotFound")]
	ErrFishingEntrustNotFound = 200493,
	[OriginalName("ErrFishingEntrustDestination")]
	ErrFishingEntrustDestination = 200494,
	[OriginalName("ErrFishingEntrustItemNotEnough")]
	ErrFishingEntrustItemNotEnough = 200495,
	[OriginalName("ErrFishingEntrustItemTotalNotMatch")]
	ErrFishingEntrustItemTotalNotMatch = 200496,
	[OriginalName("ErrFishingEntrustDumplicate")]
	ErrFishingEntrustDumplicate = 200497,
	[OriginalName("ErrFishingEntrustEmptyItem")]
	ErrFishingEntrustEmptyItem = 200498,
	[OriginalName("ErrFishingEntrustItemNotMatch")]
	ErrFishingEntrustItemNotMatch = 200499,
	[OriginalName("ErrFishingEntrustRefreshInitial")]
	ErrFishingEntrustRefreshInitial = 200500,
	[OriginalName("ErrFishingEntrustRefreshPrice")]
	ErrFishingEntrustRefreshPrice = 200501,
	[OriginalName("ErrFishingEntrustNotAcceptable")]
	ErrFishingEntrustNotAcceptable = 200502,
	[OriginalName("ErrFishingNotInBigWorld")]
	ErrFishingNotInBigWorld = 200503,
	[OriginalName("ErrFishingMultiMode")]
	ErrFishingMultiMode = 200504,
	[OriginalName("ErrFishingNotOwner")]
	ErrFishingNotOwner = 200505,
	[OriginalName("ErrFishingSkinLock")]
	ErrFishingSkinLock = 200506,
	[OriginalName("ErrFishingPortLock")]
	ErrFishingPortLock = 200507,
	[OriginalName("ErrFishingCageLock")]
	ErrFishingCageLock = 200508,
	[OriginalName("ErrFishingCageConfig")]
	ErrFishingCageConfig = 200509,
	[OriginalName("ErrFishingHandInConfig")]
	ErrFishingHandInConfig = 200510,
	[OriginalName("ErrFishingHandInCountNotMatch")]
	ErrFishingHandInCountNotMatch = 200511,
	[OriginalName("ErrFishingTempPointData")]
	ErrFishingTempPointData = 200512,
	[OriginalName("ErrFishingTempPointConfig")]
	ErrFishingTempPointConfig = 200513,
	[OriginalName("ErrFishingBombItem")]
	ErrFishingBombItem = 200514,
	[OriginalName("ErrFishingBombNoPoint")]
	ErrFishingBombNoPoint = 200515,
	[OriginalName("ErrFishingBaitArea")]
	ErrFishingBaitArea = 200516,
	[OriginalName("ErrFishingNotSailing")]
	ErrFishingNotSailing = 200517,
	[OriginalName("ErrFishingInPort")]
	ErrFishingInPort = 200518,
	[OriginalName("ErrFishingInShip")]
	ErrFishingInShip = 200519,
	[OriginalName("ErrFishingIllustratedRewardNotFound")]
	ErrFishingIllustratedRewardNotFound = 200520,
	[OriginalName("ErrFishingIllustratedRewarded")]
	ErrFishingIllustratedRewarded = 200521,
	[OriginalName("ErrFishingIllustratedCondition")]
	ErrFishingIllustratedCondition = 200522,
	[OriginalName("ErrFishingTechOutputNotFound")]
	ErrFishingTechOutputNotFound = 200523,
	[OriginalName("ErrFishingShipNotFound")]
	ErrFishingShipNotFound = 200524,
	[OriginalName("ErrFishingPortTech")]
	ErrFishingPortTech = 200525,
	[OriginalName("ErrFishingRemoveFuncNotOpen")]
	ErrFishingRemoveFuncNotOpen = 200526,
	[OriginalName("ErrFishingIllustratedFuncNotOpen")]
	ErrFishingIllustratedFuncNotOpen = 200527,
	[OriginalName("ErrFishingSellFuncNotOpen")]
	ErrFishingSellFuncNotOpen = 200528,
	[OriginalName("ErrFishingTechFuncNotOpen")]
	ErrFishingTechFuncNotOpen = 200529,
	[OriginalName("ErrFishingEntrustHandInQuickSell")]
	ErrFishingEntrustHandInQuickSell = 200530,
	[OriginalName("ErrActivityPreOpenLock")]
	ErrActivityPreOpenLock = 200531,
	[OriginalName("ErrActivityShowLock")]
	ErrActivityShowLock = 200532,
	[OriginalName("ErrShopGoodsVisibleCondition")]
	ErrShopGoodsVisibleCondition = 200533,
	[OriginalName("ErrShopGoodsDisableCondition")]
	ErrShopGoodsDisableCondition = 200534,
	[OriginalName("ErrFishingEntrustRefreshFail")]
	ErrFishingEntrustRefreshFail = 200535,
	[OriginalName("ErrPlayerDataVersion")]
	ErrPlayerDataVersion = 200536,
	[OriginalName("ErrBrokenCircuitRejected")]
	ErrBrokenCircuitRejected = 200537,
	[OriginalName("ErrRateLimiterRejected")]
	ErrRateLimiterRejected = 200538,
	[OriginalName("ErrTimeoutRejected")]
	ErrTimeoutRejected = 200539,
	[OriginalName("ErrLoginEnvironment")]
	ErrLoginEnvironment = 200540,
	[OriginalName("ErrLoginUserEmpty")]
	ErrLoginUserEmpty = 200541,
	[OriginalName("ErrOldGameNodeLogoutFail")]
	ErrOldGameNodeLogoutFail = 200542,
	[OriginalName("ErrOldGameNodeLogoutOffline")]
	ErrOldGameNodeLogoutOffline = 200543,
	[OriginalName("ErrReloginBranchNameNotMatch")]
	ErrReloginBranchNameNotMatch = 200544,
	[OriginalName("ErrReLoginFightDataInConsistent")]
	ErrReLoginFightDataInConsistent = 200545,
	[OriginalName("ErrCreatePlayerData")]
	ErrCreatePlayerData = 200546,
	[OriginalName("ErrReLoginPlayerLoggingOut")]
	ErrReLoginPlayerLoggingOut = 200547,
	[OriginalName("ErrAccountLoggedInElsewhere")]
	ErrAccountLoggedInElsewhere = 200548,
	[OriginalName("ErrTowerChallengeTeleportLocked")]
	ErrTowerChallengeTeleportLocked = 200551,
	[OriginalName("ErrTowerDefenceGroupConfig")]
	ErrTowerDefenceGroupConfig = 200552,
	[OriginalName("ErrTowerDefencePreInstNotPass")]
	ErrTowerDefencePreInstNotPass = 200553,
	[OriginalName("ErrTowerDefenceRankCd")]
	ErrTowerDefenceRankCd = 200554,
	[OriginalName("ErrFishingFixItemNotEnough")]
	ErrFishingFixItemNotEnough = 200549,
	[OriginalName("ErrFishingEntrustUpdateItemNotEnough")]
	ErrFishingEntrustUpdateItemNotEnough = 200550,
	[OriginalName("ErrTowerDefenceGroupActivityC")]
	ErrTowerDefenceGroupActivityC = 200555,
	[OriginalName("ErrTowerDefenceGroupActivity")]
	ErrTowerDefenceGroupActivity = 200556,
	[OriginalName("ErrAbyssComNotFound")]
	ErrAbyssComNotFound = 200557,
	[OriginalName("ErrAbyssInstConfig")]
	ErrAbyssInstConfig = 200558,
	[OriginalName("ErrAbyssRoomConfig")]
	ErrAbyssRoomConfig = 200559,
	[OriginalName("ErrAbyssEnterCtx")]
	ErrAbyssEnterCtx = 200560,
	[OriginalName("ErrAbyssActivityNotOpen")]
	ErrAbyssActivityNotOpen = 200561,
	[OriginalName("ErrAbyssRewardConfig")]
	ErrAbyssRewardConfig = 200562,
	[OriginalName("ErrAbyssRewardNotOpen")]
	ErrAbyssRewardNotOpen = 200563,
	[OriginalName("ErrAbyssRewardClosed")]
	ErrAbyssRewardClosed = 200564,
	[OriginalName("ErrAbyssRewarded")]
	ErrAbyssRewarded = 200565,
	[OriginalName("ErrAbyssRewardCondition")]
	ErrAbyssRewardCondition = 200566,
	[OriginalName("ErrAbyssLastActionNotFinish")]
	ErrAbyssLastActionNotFinish = 200567,
	[OriginalName("ErrAbyssNextRoomNotFound")]
	ErrAbyssNextRoomNotFound = 200568,
	[OriginalName("ErrAbyssRoleNotEquip")]
	ErrAbyssRoleNotEquip = 200569,
	[OriginalName("ErrAbyssEquipRoleNotExist")]
	ErrAbyssEquipRoleNotExist = 200570,
	[OriginalName("ErrAbyssEquipRoleDuplicate")]
	ErrAbyssEquipRoleDuplicate = 200571,
	[OriginalName("ErrAbyssRoomNoBox")]
	ErrAbyssRoomNoBox = 200572,
	[OriginalName("ErrAbyssRewardPlayerCount")]
	ErrAbyssRewardPlayerCount = 200573,
	[OriginalName("ErrAbyssRewardBoxEntityIncId")]
	ErrAbyssRewardBoxEntityIncId = 200574,
	[OriginalName("ErrAbyssBoxRewarded")]
	ErrAbyssBoxRewarded = 200575,
	[OriginalName("ErrAbyssBoxNotBelong")]
	ErrAbyssBoxNotBelong = 200576,
	[OriginalName("ErrAbyssBoxConfigNotFound")]
	ErrAbyssBoxConfigNotFound = 200577,
	[OriginalName("ErrAbyssBoxDropFailed")]
	ErrAbyssBoxDropFailed = 200578,
	[OriginalName("ErrAbyssChallengeLocked")]
	ErrAbyssChallengeLocked = 200579,
	[OriginalName("ErrAbyssChallengeNoConsume")]
	ErrAbyssChallengeNoConsume = 200580,
	[OriginalName("ErrAbyssChallengeUnlockItem")]
	ErrAbyssChallengeUnlockItem = 200581,
	[OriginalName("ErrAbyssLikePlayerNotInScene")]
	ErrAbyssLikePlayerNotInScene = 200582,
	[OriginalName("ErrAbyssLikeDuplicate")]
	ErrAbyssLikeDuplicate = 200583,
	[OriginalName("ErrAbyssRoleItemNotFound")]
	ErrAbyssRoleItemNotFound = 200584,
	[OriginalName("ErrAbyssRoleConfig")]
	ErrAbyssRoleConfig = 200585,
	[OriginalName("ErrAbyssRoleLevelConfig")]
	ErrAbyssRoleLevelConfig = 200586,
	[OriginalName("ErrAbyssRoleMaxPluginCount")]
	ErrAbyssRoleMaxPluginCount = 200587,
	[OriginalName("ErrAbyssRoleLevelMaxPlugin")]
	ErrAbyssRoleLevelMaxPlugin = 200588,
	[OriginalName("ErrAbyssPutOnDuplicate")]
	ErrAbyssPutOnDuplicate = 200589,
	[OriginalName("ErrAbyssEquipOldRoleFailed")]
	ErrAbyssEquipOldRoleFailed = 200590,
	[OriginalName("ErrAbyssSysthesisMaxCount")]
	ErrAbyssSysthesisMaxCount = 200591,
	[OriginalName("ErrAbyssSysthesisItemDuplicate")]
	ErrAbyssSysthesisItemDuplicate = 200592,
	[OriginalName("ErrAbyssPluginItemNotFound")]
	ErrAbyssPluginItemNotFound = 200593,
	[OriginalName("ErrAbyssPluginItemLocked")]
	ErrAbyssPluginItemLocked = 200594,
	[OriginalName("ErrAbyssPluginConfigNotFound")]
	ErrAbyssPluginConfigNotFound = 200595,
	[OriginalName("ErrAbyssPluginEquipped")]
	ErrAbyssPluginEquipped = 200596,
	[OriginalName("ErrAbyssQuialityConfig")]
	ErrAbyssQuialityConfig = 200597,
	[OriginalName("ErrAbyssSysthesisConsumeItemDuplicate")]
	ErrAbyssSysthesisConsumeItemDuplicate = 200598,
	[OriginalName("ErrAbyssRankListCd")]
	ErrAbyssRankListCd = 200599,
	[OriginalName("ErrAbyssRoleUpLevel")]
	ErrAbyssRoleUpLevel = 200600,
	[OriginalName("ErrAbyssRoleUpItem")]
	ErrAbyssRoleUpItem = 200601,
	[OriginalName("ErrAbyssRoleUpNoComsume")]
	ErrAbyssRoleUpNoComsume = 200602,
	[OriginalName("ErrAbyssPreChallengeNotPass")]
	ErrAbyssPreChallengeNotPass = 200603,
	[OriginalName("ErrAbyssSlotConfig")]
	ErrAbyssSlotConfig = 200604,
	[OriginalName("ErrAbyssSlotNotMatch")]
	ErrAbyssSlotNotMatch = 200605,
	[OriginalName("ErrAbyssInstUnlockTime")]
	ErrAbyssInstUnlockTime = 200606,
	[OriginalName("ErrAbyssSettled")]
	ErrAbyssSettled = 200607,
	[OriginalName("ErrFormationTrailGender")]
	ErrFormationTrailGender = 200608,
	[OriginalName("ErrLongShanStageLocked")]
	ErrLongShanStageLocked = 200609,
	[OriginalName("ErrAbyssRewardIdRepeated")]
	ErrAbyssRewardIdRepeated = 200610,
	[OriginalName("ErrAbyssRewardCount")]
	ErrAbyssRewardCount = 200611,
	[OriginalName("ErrOtherPlayerCondition")]
	ErrOtherPlayerCondition = 200612,
	[OriginalName("ErrAbyssItemSkillBelongTo")]
	ErrAbyssItemSkillBelongTo = 200613,
	[OriginalName("ErrLongShanScoreRewardCount")]
	ErrLongShanScoreRewardCount = 200614,
	[OriginalName("ErrLongShanScoreRewardDuplicate")]
	ErrLongShanScoreRewardDuplicate = 200615,
	[OriginalName("ErrLongShanScoreRewardConfig")]
	ErrLongShanScoreRewardConfig = 200616,
	[OriginalName("ErrLongShanScoreRewardActivity")]
	ErrLongShanScoreRewardActivity = 200617,
	[OriginalName("ErrLongShanScoreRewarded")]
	ErrLongShanScoreRewarded = 200618,
	[OriginalName("ErrLongShanScoreNotEnough")]
	ErrLongShanScoreNotEnough = 200619,
	[OriginalName("ErrAbyssDuplicatePassive")]
	ErrAbyssDuplicatePassive = 200620,
	[OriginalName("ErrActivityLifePointChallengeNotFound")]
	ErrActivityLifePointChallengeNotFound = 200621,
	[OriginalName("ErrActivityLifePointNotOpen")]
	ErrActivityLifePointNotOpen = 200622,
	[OriginalName("ErrActivityLifePointPreLocked")]
	ErrActivityLifePointPreLocked = 200623,
	[OriginalName("ErrPhantomSettingRuleDuplicate")]
	ErrPhantomSettingRuleDuplicate = 200624,
	[OriginalName("ErrPhantomSettingRuleNotFound")]
	ErrPhantomSettingRuleNotFound = 200625,
	[OriginalName("ErrPhantomSettingEmpty")]
	ErrPhantomSettingEmpty = 200626,
	[OriginalName("ErrPhantomSettingType")]
	ErrPhantomSettingType = 200627,
	[OriginalName("ErrPhantomSettingNameLength")]
	ErrPhantomSettingNameLength = 200628,
	[OriginalName("ErrPhantomSettingNull")]
	ErrPhantomSettingNull = 200629,
	[OriginalName("ErrPhantomSettingIndexRange")]
	ErrPhantomSettingIndexRange = 200630,
	[OriginalName("ErrPhantomRuleIndexRange")]
	ErrPhantomRuleIndexRange = 200631,
	[OriginalName("ErrPhantomRuleCount")]
	ErrPhantomRuleCount = 200632,
	[OriginalName("ErrPhantomBathchOperCount")]
	ErrPhantomBathchOperCount = 200633,
	[OriginalName("ErrPhantomBathchType")]
	ErrPhantomBathchType = 200634,
	[OriginalName("ErrMobileSettingRequestParam")]
	ErrMobileSettingRequestParam = 200635,
	[OriginalName("ErrMobileSettingParamDuplicate")]
	ErrMobileSettingParamDuplicate = 200636,
	[OriginalName("ErrCommonUiSettingRequestParam")]
	ErrCommonUiSettingRequestParam = 200637,
	[OriginalName("ErrCommonUiSettingParamDuplicate")]
	ErrCommonUiSettingParamDuplicate = 200638,
	[OriginalName("ErrCommonUiSettingConfig")]
	ErrCommonUiSettingConfig = 200639,
	[OriginalName("ErrActivityNotOpenTip")]
	ErrActivityNotOpenTip = 200640,
	[OriginalName("ErrLineCrossChallengeNotFound")]
	ErrLineCrossChallengeNotFound = 200641,
	[OriginalName("ErrActivitylineCrossNotOpen")]
	ErrActivitylineCrossNotOpen = 200642,
	[OriginalName("ErrActivitylineCrossPreLocked")]
	ErrActivitylineCrossPreLocked = 200643,
	[OriginalName("ErrPhantomSettingFuncNotOpen")]
	ErrPhantomSettingFuncNotOpen = 200644,
	[OriginalName("ErrTowerSeasonConfig")]
	ErrTowerSeasonConfig = 200645,
	[OriginalName("ErrAccountDeactivation")]
	ErrAccountDeactivation = 200646,
	[OriginalName("ErrPlayerAccountDeactivation")]
	ErrPlayerAccountDeactivation = 200647,
	[OriginalName("ErrPlayerSkinChange")]
	ErrPlayerSkinChange = 200648,
	[OriginalName("ErrTrapDefenseNotMulti")]
	ErrTrapDefenseNotMulti = 200649,
	[OriginalName("ErrNotInTrapDefenseInst")]
	ErrNotInTrapDefenseInst = 200650,
	[OriginalName("ErrBossRushTaskNoConfig")]
	ErrBossRushTaskNoConfig = 200651,
	[OriginalName("ErrBossRushRequestActivityNotMatch")]
	ErrBossRushRequestActivityNotMatch = 200652,
	[OriginalName("ErrPhantomBatchPolishCount")]
	ErrPhantomBatchPolishCount = 200653,
	[OriginalName("ErrPhantomBatchPolishDuplicate")]
	ErrPhantomBatchPolishDuplicate = 200654,
	[OriginalName("ErrPhantomBatchPolishPropNotMatch")]
	ErrPhantomBatchPolishPropNotMatch = 200655,
	[OriginalName("ErrPhantomBatchPolishNoValidItem")]
	ErrPhantomBatchPolishNoValidItem = 200656,
	[OriginalName("ErrLoginEmptyToken")]
	ErrLoginEmptyToken = 200657,
	[OriginalName("ErrPhantomVicePolishLimit")]
	ErrPhantomVicePolishLimit = 200658,
	[OriginalName("ErrPhantomVicePolishParam")]
	ErrPhantomVicePolishParam = 200659,
	[OriginalName("ErrPhantomVicePolishItemPropLimit")]
	ErrPhantomVicePolishItemPropLimit = 200660,
	[OriginalName("ErrPhantomVicePolishItemLevelLimit")]
	ErrPhantomVicePolishItemLevelLimit = 200661,
	[OriginalName("ErrPhantomVicePolishParamDuplicate")]
	ErrPhantomVicePolishParamDuplicate = 200662,
	[OriginalName("ErrPhantomVicePolishPropGen")]
	ErrPhantomVicePolishPropGen = 200663,
	[OriginalName("ErrPhantomVicePolishNoneProp")]
	ErrPhantomVicePolishNoneProp = 200664,
	[OriginalName("ErrSkinRewardNotFound")]
	ErrSkinRewardNotFound = 200665,
	[OriginalName("ErrSkinRewardState")]
	ErrSkinRewardState = 200666,
	[OriginalName("ErrTowerForbidRechallenge")]
	ErrTowerForbidRechallenge = 200667,
	[OriginalName("ErrInputSettingActoinType")]
	ErrInputSettingActoinType = 200668,
	[OriginalName("ErrCreateCharacterGender")]
	ErrCreateCharacterGender = 200669,
	[OriginalName("ErrSkillBranchRoleValid")]
	ErrSkillBranchRoleValid = 200670,
	[OriginalName("ErrSkillBranchNotValid")]
	ErrSkillBranchNotValid = 200671,
	[OriginalName("ErrTrailRoleSkillBranchNotValid")]
	ErrTrailRoleSkillBranchNotValid = 200672,
	[OriginalName("ErrRoleDevConfigVersion")]
	ErrRoleDevConfigVersion = 200673,
	[OriginalName("ErrRoleDevConfigVersionTime")]
	ErrRoleDevConfigVersionTime = 200674,
	[OriginalName("ErrRoleDevConfigNoUpdate")]
	ErrRoleDevConfigNoUpdate = 200675,
	[OriginalName("ErrMotorDevelopRequestParam")]
	ErrMotorDevelopRequestParam = 200676,
	[OriginalName("ErrMotorDevelopParamDuplicate")]
	ErrMotorDevelopParamDuplicate = 200677,
	[OriginalName("ErrMotorDevelopTaskNotFound")]
	ErrMotorDevelopTaskNotFound = 200678,
	[OriginalName("ErrMotorDevelopActivityNotOpen")]
	ErrMotorDevelopActivityNotOpen = 200679,
	[OriginalName("ErrMotorDevelopTaskNotComplete")]
	ErrMotorDevelopTaskNotComplete = 200680,
	[OriginalName("ErrPhantomVicePolishNoAck")]
	ErrPhantomVicePolishNoAck = 200681,
	[OriginalName("ErrClientStorageSystemCount")]
	ErrClientStorageSystemCount = 200682,
	[OriginalName("ErrClientStorageSystemDuplicate")]
	ErrClientStorageSystemDuplicate = 200683,
	[OriginalName("ErrClientStorageSystem")]
	ErrClientStorageSystem = 200684,
	[OriginalName("ErrClientStorageStringLength")]
	ErrClientStorageStringLength = 200685,
	[OriginalName("ErrClientStorageType")]
	ErrClientStorageType = 200686,
	[OriginalName("ErrClientStorageCapacity")]
	ErrClientStorageCapacity = 200687,
	[OriginalName("ErrClientStorageSystemTypeErr")]
	ErrClientStorageSystemTypeErr = 200688,
	[OriginalName("ErrXboxRegionNotFound")]
	ErrXboxRegionNotFound = 200689,
	[OriginalName("ErrNotXboxChannelId")]
	ErrNotXboxChannelId = 200690,
	[OriginalName("ErrXboxRegionSet")]
	ErrXboxRegionSet = 200691,
	[OriginalName("ErrXboxRegionSetException")]
	ErrXboxRegionSetException = 200692,
	[OriginalName("ErrXboxRegionGetException")]
	ErrXboxRegionGetException = 200693,
	[OriginalName("ErrXboxRegionGetFailed")]
	ErrXboxRegionGetFailed = 200694,
	[OriginalName("ErrQuestBranchPageNotFound")]
	ErrQuestBranchPageNotFound = 200695,
	[OriginalName("ErrQuestBranchQuestState")]
	ErrQuestBranchQuestState = 200696,
	[OriginalName("ErrQuestBranchComplete")]
	ErrQuestBranchComplete = 200697,
	[OriginalName("ErrQuestBranchNotComplete")]
	ErrQuestBranchNotComplete = 200698,
	[OriginalName("ErrFightFormationNameChangeCd")]
	ErrFightFormationNameChangeCd = 200699,
	[OriginalName("ErrFightFormationNameLength")]
	ErrFightFormationNameLength = 200700,
	[OriginalName("ErrRoleSkillLevel")]
	ErrRoleSkillLevel = 200701,
	[OriginalName("ErrQuestBranchConfig")]
	ErrQuestBranchConfig = 200702,
	[OriginalName("ErrConditionStateRequestParam")]
	ErrConditionStateRequestParam = 200703,
	[OriginalName("ErrConditionStateRequestModule")]
	ErrConditionStateRequestModule = 200704,
	[OriginalName("ErrPolishPhantomStackKey")]
	ErrPolishPhantomStackKey = 200705,
	[OriginalName("ErrSplitPhantomStackKey")]
	ErrSplitPhantomStackKey = 200706,
	[OriginalName("ErrConsumePhantomStackKey")]
	ErrConsumePhantomStackKey = 200707,
	[OriginalName("ErrBatchPolishPhantomStackKey")]
	ErrBatchPolishPhantomStackKey = 200708,
	[OriginalName("ErrPhantomMaxStackCount")]
	ErrPhantomMaxStackCount = 200709,
	[OriginalName("ErrReturnPhantomStackKey")]
	ErrReturnPhantomStackKey = 200710,
	[OriginalName("ErrRefiningPhantomStackKey")]
	ErrRefiningPhantomStackKey = 200711,
	[OriginalName("ErrPhantomPkgFull")]
	ErrPhantomPkgFull = 200712,
	[OriginalName("ErrWeaponConsumeCount")]
	ErrWeaponConsumeCount = 200721,
	[OriginalName("ErrWeaponResonConsumeItemNotValid")]
	ErrWeaponResonConsumeItemNotValid = 200722,
	[OriginalName("ErrMapDefault")]
	ErrMapDefault = 300000,
	[OriginalName("ErrMapMarkNumLimit")]
	ErrMapMarkNumLimit = 300001,
	[OriginalName("ErrMapNoFogConfig")]
	ErrMapNoFogConfig = 300002,
	[OriginalName("ErrMapFogAlreadyUnlock")]
	ErrMapFogAlreadyUnlock = 300003,
	[OriginalName("ErrFormationEmpty")]
	ErrFormationEmpty = 300004,
	[OriginalName("ErrFormationUnknown")]
	ErrFormationUnknown = 300005,
	[OriginalName("ErrFormationDead")]
	ErrFormationDead = 300006,
	[OriginalName("ErrFormationRoleRepeat")]
	ErrFormationRoleRepeat = 300007,
	[OriginalName("ErrFormationRoleNotActive")]
	ErrFormationRoleNotActive = 300008,
	[OriginalName("ErrFormationRoleIndexOut")]
	ErrFormationRoleIndexOut = 300009,
	[OriginalName("ErrFormationRoleCountOut")]
	ErrFormationRoleCountOut = 300010,
	[OriginalName("ErrFightFormationRoleNotExist")]
	ErrFightFormationRoleNotExist = 300011,
	[OriginalName("ErrFightFormationRoleIdNotMatch")]
	ErrFightFormationRoleIdNotMatch = 300012,
	[OriginalName("ErrFightFormationRoleCountNotMatch")]
	ErrFightFormationRoleCountNotMatch = 300013,
	[OriginalName("ErrFightFormationRoleCareerNotMatch")]
	ErrFightFormationRoleCareerNotMatch = 300014,
	[OriginalName("ErrFightFormationRoleElementNotMatch")]
	ErrFightFormationRoleElementNotMatch = 300015,
	[OriginalName("ErrFightFormationCannotTrial")]
	ErrFightFormationCannotTrial = 300016,
	[OriginalName("ErrFightFormationTrialRoleNotMatch")]
	ErrFightFormationTrialRoleNotMatch = 300017,
	[OriginalName("ErrFormationOverSize")]
	ErrFormationOverSize = 300018,
	[OriginalName("ErrSwitchRoleIsDead")]
	ErrSwitchRoleIsDead = 300019,
	[OriginalName("ErrUpdateFormationCurRoleIsDead")]
	ErrUpdateFormationCurRoleIsDead = 300020,
	[OriginalName("ErrUpdateFormationRoleIdsIsNull")]
	ErrUpdateFormationRoleIdsIsNull = 300021,
	[OriginalName("ErrFormationIdOutOfRange")]
	ErrFormationIdOutOfRange = 300022,
	[OriginalName("ErrCanNotCancelCurFormation")]
	ErrCanNotCancelCurFormation = 300023,
	[OriginalName("ErrCurRoleNotInFormationRoleIds")]
	ErrCurRoleNotInFormationRoleIds = 300024,
	[OriginalName("ErrUpateFormationNotInSingleWorld")]
	ErrUpateFormationNotInSingleWorld = 300025,
	[OriginalName("ErrSwitchRoleTypeSignleWorld")]
	ErrSwitchRoleTypeSignleWorld = 300026,
	[OriginalName("ErrSwitchRoleTypeMultiWorld")]
	ErrSwitchRoleTypeMultiWorld = 300027,
	[OriginalName("ErrSwitchRoleTypeFbInstance")]
	ErrSwitchRoleTypeFbInstance = 300028,
	[OriginalName("ErrSwitchRoleTypeUndefine")]
	ErrSwitchRoleTypeUndefine = 300029,
	[OriginalName("ErrSingWorldCanNotUpdateFightRoles")]
	ErrSingWorldCanNotUpdateFightRoles = 300030,
	[OriginalName("ErrUpdateFightRolesIsNull")]
	ErrUpdateFightRolesIsNull = 300031,
	[OriginalName("ErrUpdateFightRolesCurIdNotExist")]
	ErrUpdateFightRolesCurIdNotExist = 300032,
	[OriginalName("ErrInStroyCharacterCanNotSwitchRole")]
	ErrInStroyCharacterCanNotSwitchRole = 300033,
	[OriginalName("ErrSwitchRoleNotInFightRoles")]
	ErrSwitchRoleNotInFightRoles = 300034,
	[OriginalName("ErrCanNotSwitchRepeat")]
	ErrCanNotSwitchRepeat = 300035,
	[OriginalName("ErrSwitchRoleEntityIdNotExist")]
	ErrSwitchRoleEntityIdNotExist = 300036,
	[OriginalName("ErrSwitchRoleEntityNotExist")]
	ErrSwitchRoleEntityNotExist = 300037,
	[OriginalName("ErrSitchRoleEntityIsDead")]
	ErrSitchRoleEntityIsDead = 300038,
	[OriginalName("ErrorTeamOperaFail")]
	ErrorTeamOperaFail = 300039,
	[OriginalName("ErrorPlayerAlreadyHaveTeam")]
	ErrorPlayerAlreadyHaveTeam = 300040,
	[OriginalName("ErrorTeamInviteContentInvalid")]
	ErrorTeamInviteContentInvalid = 300041,
	[OriginalName("ErrorPlayerInBanTime")]
	ErrorPlayerInBanTime = 300042,
	[OriginalName("ErrorPlayerInInviteCd")]
	ErrorPlayerInInviteCd = 300043,
	[OriginalName("ErrorPlayerAlreadyInTeam")]
	ErrorPlayerAlreadyInTeam = 300044,
	[OriginalName("ErrorKickOutPermissionNotEnough")]
	ErrorKickOutPermissionNotEnough = 300045,
	[OriginalName("ErrorTeamIsFull")]
	ErrorTeamIsFull = 300046,
	[OriginalName("ErrorTeamServiceNotReady")]
	ErrorTeamServiceNotReady = 300047,
	[OriginalName("ErrorTeamPlayerJoinRepeat")]
	ErrorTeamPlayerJoinRepeat = 300048,
	[OriginalName("ErrorPlayerNotInTeam")]
	ErrorPlayerNotInTeam = 300049,
	[OriginalName("ErrorInvitePlayerNotExist")]
	ErrorInvitePlayerNotExist = 300050,
	[OriginalName("ErrorKickPlayerNotInTeam")]
	ErrorKickPlayerNotInTeam = 300051,
	[OriginalName("ErrorDismissPermissionNotEnough")]
	ErrorDismissPermissionNotEnough = 300052,
	[OriginalName("ErrorTeamRoleIdNotActive")]
	ErrorTeamRoleIdNotActive = 300053,
	[OriginalName("ErrorTeamRoleIdRepeat")]
	ErrorTeamRoleIdRepeat = 300054,
	[OriginalName("ErrorJoinOtherWorldOtherNotExist")]
	ErrorJoinOtherWorldOtherNotExist = 300055,
	[OriginalName("ErrorJoinOtherWorldOtherNotInScene")]
	ErrorJoinOtherWorldOtherNotInScene = 300056,
	[OriginalName("ErrorJoinOtherWorldSceneNotExist")]
	ErrorJoinOtherWorldSceneNotExist = 300057,
	[OriginalName("ErrorTeamNotExist")]
	ErrorTeamNotExist = 300058,
	[OriginalName("ErrRewardCfgNotFound")]
	ErrRewardCfgNotFound = 300059,
	[OriginalName("ErrTeleportIdNotExist")]
	ErrTeleportIdNotExist = 300060,
	[OriginalName("ErrTeleportIdNotActivate")]
	ErrTeleportIdNotActivate = 300061,
	[OriginalName("ErrTeleportCreatureIdNotExist")]
	ErrTeleportCreatureIdNotExist = 300062,
	[OriginalName("ErrTeleportIdAlreadyActivate")]
	ErrTeleportIdAlreadyActivate = 300063,
	[OriginalName("ErrTeleportGmGetPlayerFailed")]
	ErrTeleportGmGetPlayerFailed = 300064,
	[OriginalName("ErrTeleportGmGetCreatureGenCfgFailed")]
	ErrTeleportGmGetCreatureGenCfgFailed = 300065,
	[OriginalName("ErrTgmNotExitst")]
	ErrTgmNotExitst = 300066,
	[OriginalName("ErrTgmNotPlayer")]
	ErrTgmNotPlayer = 300067,
	[OriginalName("ErrTgmNotGenCfg")]
	ErrTgmNotGenCfg = 300068,
	[OriginalName("ErrTgmInsId")]
	ErrTgmInsId = 300069,
	[OriginalName("ErrTeleportEntityNotExist")]
	ErrTeleportEntityNotExist = 300070,
	[OriginalName("ErrTeleportComponentNotExist")]
	ErrTeleportComponentNotExist = 300071,
	[OriginalName("ErrTeleportComponentNotMatch")]
	ErrTeleportComponentNotMatch = 300072,
	[OriginalName("ErrAreaEnterRepeated")]
	ErrAreaEnterRepeated = 300073,
	[OriginalName("ErrAreaIdNotExist")]
	ErrAreaIdNotExist = 300074,
	[OriginalName("ErrAreaIdNoNeedRecord")]
	ErrAreaIdNoNeedRecord = 300075,
	[OriginalName("ErrPlayerIsNotDead")]
	ErrPlayerIsNotDead = 300076,
	[OriginalName("ErrPlayerCanNotRevive")]
	ErrPlayerCanNotRevive = 300077,
	[OriginalName("ErrPlayerReviveCountReachMax")]
	ErrPlayerReviveCountReachMax = 300078,
	[OriginalName("ErrPlayerReviveDelayNotReach")]
	ErrPlayerReviveDelayNotReach = 300079,
	[OriginalName("ErrAutoReviveNotRequest")]
	ErrAutoReviveNotRequest = 300080,
	[OriginalName("ErrReviveRegionExisted")]
	ErrReviveRegionExisted = 300081,
	[OriginalName("ErrReviveRegionNotExisted")]
	ErrReviveRegionNotExisted = 300082,
	[OriginalName("ErrReviveRegionConfigNotExist")]
	ErrReviveRegionConfigNotExist = 300083,
	[OriginalName("ErrCanNotUseItemRevive")]
	ErrCanNotUseItemRevive = 300084,
	[OriginalName("ErrIsMatching")]
	ErrIsMatching = 300085,
	[OriginalName("ErrNotInMatcing")]
	ErrNotInMatcing = 300086,
	[OriginalName("ErrMatchPoolNotExist")]
	ErrMatchPoolNotExist = 300087,
	[OriginalName("ErrNotFindMatchResult")]
	ErrNotFindMatchResult = 300088,
	[OriginalName("ErrConfirmResultRepeat")]
	ErrConfirmResultRepeat = 300089,
	[OriginalName("ErrAlreadyHaveFbTeam")]
	ErrAlreadyHaveFbTeam = 300090,
	[OriginalName("ErrFbTeamNotExist")]
	ErrFbTeamNotExist = 300091,
	[OriginalName("ErrPlayerNotInFbTeam")]
	ErrPlayerNotInFbTeam = 300092,
	[OriginalName("ErrHostCanNotReady")]
	ErrHostCanNotReady = 300093,
	[OriginalName("ErrChangeReadyRepeat")]
	ErrChangeReadyRepeat = 300094,
	[OriginalName("ErrFbTeamHaveSameRole")]
	ErrFbTeamHaveSameRole = 300095,
	[OriginalName("ErrReadyStateCanNotChangeRole")]
	ErrReadyStateCanNotChangeRole = 300096,
	[OriginalName("ErrChangeSameRole")]
	ErrChangeSameRole = 300097,
	[OriginalName("ErrNotHaveKickPermission")]
	ErrNotHaveKickPermission = 300098,
	[OriginalName("ErrBeKickNotInFbTeam")]
	ErrBeKickNotInFbTeam = 300099,
	[OriginalName("ErrNotHaveFightPermission")]
	ErrNotHaveFightPermission = 300100,
	[OriginalName("ErrFbTeamNotAllReady")]
	ErrFbTeamNotAllReady = 300101,
	[OriginalName("ErrFbInstIdNotExist")]
	ErrFbInstIdNotExist = 300102,
	[OriginalName("ErrFbMatchRoleNotMatch")]
	ErrFbMatchRoleNotMatch = 300103,
	[OriginalName("ErrSingleInstCanNotMatch")]
	ErrSingleInstCanNotMatch = 300104,
	[OriginalName("ErrWaitOtherEnterSceneForbidMatch")]
	ErrWaitOtherEnterSceneForbidMatch = 300105,
	[OriginalName("ErrIsEnteringOtherSceneForbidMatch")]
	ErrIsEnteringOtherSceneForbidMatch = 300106,
	[OriginalName("InstPlayBtObjNotFound")]
	InstPlayBtObjNotFound = 300107,
	[OriginalName("InstPlayNotSuccess")]
	InstPlayNotSuccess = 300108,
	[OriginalName("InstPlayAlreadyGetReward")]
	InstPlayAlreadyGetReward = 300109,
	[OriginalName("InstPlayExchangeRewardFail")]
	InstPlayExchangeRewardFail = 300110,
	[OriginalName("InstPlaySetterRepeat")]
	InstPlaySetterRepeat = 300111,
	[OriginalName("InstEntranceNotUnlock")]
	InstEntranceNotUnlock = 300112,
	[OriginalName("InstEntranceNotOpen")]
	InstEntranceNotOpen = 300113,
	[OriginalName("EnterInstLevelNotEnough")]
	EnterInstLevelNotEnough = 300114,
	[OriginalName("EnterInstWorldLevelNotEnough")]
	EnterInstWorldLevelNotEnough = 300115,
	[OriginalName("EnterInstQuestNotEnough")]
	EnterInstQuestNotEnough = 300116,
	[OriginalName("ErrForbidEnterInstInMatch")]
	ErrForbidEnterInstInMatch = 300117,
	[OriginalName("ErrForbidEnterInstInEnteringOtherWorld")]
	ErrForbidEnterInstInEnteringOtherWorld = 300118,
	[OriginalName("ErrForbidEnterInstInWaitingOtherEnterWorld")]
	ErrForbidEnterInstInWaitingOtherEnterWorld = 300119,
	[OriginalName("ErrEnterInstTypeNotMatch")]
	ErrEnterInstTypeNotMatch = 300120,
	[OriginalName("ErrNotHaveGetRewardCount")]
	ErrNotHaveGetRewardCount = 300121,
	[OriginalName("ErrInMatching")]
	ErrInMatching = 300122,
	[OriginalName("ErrNotInMatching")]
	ErrNotInMatching = 300123,
	[OriginalName("ErrNotFindValidMatchServer")]
	ErrNotFindValidMatchServer = 300124,
	[OriginalName("ErrNotFindMatchServerPrx")]
	ErrNotFindMatchServerPrx = 300125,
	[OriginalName("ErrNotHaveMatchTeamInfo")]
	ErrNotHaveMatchTeamInfo = 300126,
	[OriginalName("ErrAlreadyConfirmMatchResult")]
	ErrAlreadyConfirmMatchResult = 300127,
	[OriginalName("ErrMatchTeamNotInReadyState")]
	ErrMatchTeamNotInReadyState = 300128,
	[OriginalName("ErrMatchRoleNotActive")]
	ErrMatchRoleNotActive = 300129,
	[OriginalName("ErrMatchReadyRepeat")]
	ErrMatchReadyRepeat = 300130,
	[OriginalName("ErrMatchPlayerNotReady")]
	ErrMatchPlayerNotReady = 300131,
	[OriginalName("ErrMatchNotHostCanNotKick")]
	ErrMatchNotHostCanNotKick = 300132,
	[OriginalName("ErrMatchNotHostCanNotSetMatching")]
	ErrMatchNotHostCanNotSetMatching = 300133,
	[OriginalName("ErrSetMatchFlagRepeat")]
	ErrSetMatchFlagRepeat = 300134,
	[OriginalName("ErrPlayerNotInMatchTeam")]
	ErrPlayerNotInMatchTeam = 300135,
	[OriginalName("ErrGetMatchPoolFail")]
	ErrGetMatchPoolFail = 300136,
	[OriginalName("ErrPlayerInMatchPool")]
	ErrPlayerInMatchPool = 300137,
	[OriginalName("ErrPlayerNotInMatchPool")]
	ErrPlayerNotInMatchPool = 300138,
	[OriginalName("ErrPlayerInMatchTeamCanNotCancel")]
	ErrPlayerInMatchTeamCanNotCancel = 300139,
	[OriginalName("ErrPlayerIsConfirmResult")]
	ErrPlayerIsConfirmResult = 300140,
	[OriginalName("ErrNotFindMatchTeam")]
	ErrNotFindMatchTeam = 300141,
	[OriginalName("ErrPlayerIsReadyCanNotChangeRole")]
	ErrPlayerIsReadyCanNotChangeRole = 300142,
	[OriginalName("ErrNotHostCanNotSetMultRoles")]
	ErrNotHostCanNotSetMultRoles = 300143,
	[OriginalName("ErrCanNotSetRepeatRole")]
	ErrCanNotSetRepeatRole = 300144,
	[OriginalName("ErrPlayerNotReadyCanNotCancel")]
	ErrPlayerNotReadyCanNotCancel = 300145,
	[OriginalName("ErrRoleRepeatCanNotReady")]
	ErrRoleRepeatCanNotReady = 300146,
	[OriginalName("ErrBeKickNotInMatchTeam")]
	ErrBeKickNotInMatchTeam = 300147,
	[OriginalName("ErrNotHostCanNotKick")]
	ErrNotHostCanNotKick = 300148,
	[OriginalName("ErrNotHostCanNotSetTeamState")]
	ErrNotHostCanNotSetTeamState = 300149,
	[OriginalName("ErrTeamMatchingCanNotStartInst")]
	ErrTeamMatchingCanNotStartInst = 300150,
	[OriginalName("ErrMatchTeamHavePlayerNotReady")]
	ErrMatchTeamHavePlayerNotReady = 300151,
	[OriginalName("ErrNotHostCanNotEnterInst")]
	ErrNotHostCanNotEnterInst = 300152,
	[OriginalName("ErrMatchTeamIsNotEnterInstState")]
	ErrMatchTeamIsNotEnterInstState = 300153,
	[OriginalName("ErrMatchInstIdNotExist")]
	ErrMatchInstIdNotExist = 300154,
	[OriginalName("ErrSingleInstanceCanNotMatch")]
	ErrSingleInstanceCanNotMatch = 300155,
	[OriginalName("ErrOnlineStateCanNotMatch")]
	ErrOnlineStateCanNotMatch = 300156,
	[OriginalName("ErrTeamHaveSameRoleCanNotBegin")]
	ErrTeamHaveSameRoleCanNotBegin = 300157,
	[OriginalName("ErrNotJoinChatChannel")]
	ErrNotJoinChatChannel = 300158,
	[OriginalName("ErrChatChannelNotFound")]
	ErrChatChannelNotFound = 300159,
	[OriginalName("ErrChatChannelTypeNotMatch")]
	ErrChatChannelTypeNotMatch = 300160,
	[OriginalName("ErrChatContentTooLong")]
	ErrChatContentTooLong = 300161,
	[OriginalName("ErrFightRoleIsAllDied")]
	ErrFightRoleIsAllDied = 300162,
	[OriginalName("ErrLoadingSceneIdNotMatch")]
	ErrLoadingSceneIdNotMatch = 300163,
	[OriginalName("ErrLoadingPlayerNotInScene")]
	ErrLoadingPlayerNotInScene = 300164,
	[OriginalName("ErrPlayerIsSceneLoadingCanNotBeKick")]
	ErrPlayerIsSceneLoadingCanNotBeKick = 300165,
	[OriginalName("ErrTeamPlayerIsSceneLoadingCanNotDissolve")]
	ErrTeamPlayerIsSceneLoadingCanNotDissolve = 300166,
	[OriginalName("ErrIsSceneLoadingCanNotDissolve")]
	ErrIsSceneLoadingCanNotDissolve = 300167,
	[OriginalName("ErrSceneLoadingCanNotEnterInst")]
	ErrSceneLoadingCanNotEnterInst = 300168,
	[OriginalName("ErrActivateResetPointNotEntity")]
	ErrActivateResetPointNotEntity = 300169,
	[OriginalName("ErrHostIsLoadingScene")]
	ErrHostIsLoadingScene = 300170,
	[OriginalName("ErrHostIsLoadingSceneCanNotApply")]
	ErrHostIsLoadingSceneCanNotApply = 300171,
	[OriginalName("ErrIsLoadingSceneCanNotAcceptApply")]
	ErrIsLoadingSceneCanNotAcceptApply = 300172,
	[OriginalName("ErrNotFindHostWorldScene")]
	ErrNotFindHostWorldScene = 300173,
	[OriginalName("ErrCanNotRepeatCreateNeedSaveScene")]
	ErrCanNotRepeatCreateNeedSaveScene = 300174,
	[OriginalName("DeadStateCanNotAgreeOherEnter")]
	DeadStateCanNotAgreeOherEnter = 300175,
	[OriginalName("HostIsDeadStateCanNotEnter")]
	HostIsDeadStateCanNotEnter = 300176,
	[OriginalName("ErrSceneIsLoadingCanNotLeave")]
	ErrSceneIsLoadingCanNotLeave = 300177,
	[OriginalName("ErrInstCanNotReChallenge")]
	ErrInstCanNotReChallenge = 300178,
	[OriginalName("ErrInstMemberNotEnoughCanNotReChallenge")]
	ErrInstMemberNotEnoughCanNotReChallenge = 300179,
	[OriginalName("ErrInstHavePlayerLeaveCanNotReChallenge")]
	ErrInstHavePlayerLeaveCanNotReChallenge = 300180,
	[OriginalName("ErrInstHavePlayerNotDeadCanNotReChallenge")]
	ErrInstHavePlayerNotDeadCanNotReChallenge = 300181,
	[OriginalName("ErrInstNotSettleCanNotReChallenge")]
	ErrInstNotSettleCanNotReChallenge = 300182,
	[OriginalName("ErrInstCanNotRepetApplyRechallenge")]
	ErrInstCanNotRepetApplyRechallenge = 300183,
	[OriginalName("ErrInstCanNotRepetReceiveRechallenge")]
	ErrInstCanNotRepetReceiveRechallenge = 300184,
	[OriginalName("ErrInstOwnerCanIniviteRechallenge")]
	ErrInstOwnerCanIniviteRechallenge = 300185,
	[OriginalName("ErrInstOwnerCanNotReceiveRechallenge")]
	ErrInstOwnerCanNotReceiveRechallenge = 300186,
	[OriginalName("ErrPlayerIsLogoutCanNotCreateScene")]
	ErrPlayerIsLogoutCanNotCreateScene = 300187,
	[OriginalName("ErrPlayerIsCreatingScene")]
	ErrPlayerIsCreatingScene = 300188,
	[OriginalName("ErrPlayerCreateSceneFail")]
	ErrPlayerCreateSceneFail = 300189,
	[OriginalName("ErrBigWorldCanNotReset")]
	ErrBigWorldCanNotReset = 300190,
	[OriginalName("ErrMultiGameModeCanNotReset")]
	ErrMultiGameModeCanNotReset = 300191,
	[OriginalName("ErrIsEnterSceneApplyingCanNotDoRepeate")]
	ErrIsEnterSceneApplyingCanNotDoRepeate = 300192,
	[OriginalName("ErrIsQueryLobbyFriendDetailCanNotDoRepeate")]
	ErrIsQueryLobbyFriendDetailCanNotDoRepeate = 300193,
	[OriginalName("ErrIsQueryLobbyPlayerDetailCanNotDoRepeate")]
	ErrIsQueryLobbyPlayerDetailCanNotDoRepeate = 300194,
	[OriginalName("ErrPlayerIsLoadingCanNotDoTeleport")]
	ErrPlayerIsLoadingCanNotDoTeleport = 300195,
	[OriginalName("ErrPlayerIsTeleportCanNotDoTeleport")]
	ErrPlayerIsTeleportCanNotDoTeleport = 300196,
	[OriginalName("ErrTeleportPositionIllegal")]
	ErrTeleportPositionIllegal = 300197,
	[OriginalName("ErrPlayerIsLoadingCanNotRevive")]
	ErrPlayerIsLoadingCanNotRevive = 300198,
	[OriginalName("ErrPlayerIsTeleportCanNotRevive")]
	ErrPlayerIsTeleportCanNotRevive = 300199,
	[OriginalName("ErrPlayerIsInTeleportCanNotBeKick")]
	ErrPlayerIsInTeleportCanNotBeKick = 300200,
	[OriginalName("ErrTeamPlayerIsInTeleportCanNotDissolve")]
	ErrTeamPlayerIsInTeleportCanNotDissolve = 300201,
	[OriginalName("ErrHostIsInTeleportCanNotApply")]
	ErrHostIsInTeleportCanNotApply = 300202,
	[OriginalName("ErrIsInTeleportCanNotAcceptApply")]
	ErrIsInTeleportCanNotAcceptApply = 300203,
	[OriginalName("ErrStrNotIllegal")]
	ErrStrNotIllegal = 400000,
	[OriginalName("ErrBasicInfoPhotoUnlocked")]
	ErrBasicInfoPhotoUnlocked = 400001,
	[OriginalName("ErrBasicInfoFrameUnlocked")]
	ErrBasicInfoFrameUnlocked = 400002,
	[OriginalName("ErrCanNotGetSelfBasicInfo")]
	ErrCanNotGetSelfBasicInfo = 400003,
	[OriginalName("ErrMailNotExist")]
	ErrMailNotExist = 400004,
	[OriginalName("ErrMailAlreadyRead")]
	ErrMailAlreadyRead = 400005,
	[OriginalName("ErrNoMailCanGet")]
	ErrNoMailCanGet = 400006,
	[OriginalName("ErrMailNoAttachment")]
	ErrMailNoAttachment = 400007,
	[OriginalName("ErrMailAttachmentIsGet")]
	ErrMailAttachmentIsGet = 400008,
	[OriginalName("ErrMailAttachmentNotGet")]
	ErrMailAttachmentNotGet = 400009,
	[OriginalName("ErrMailNotRead")]
	ErrMailNotRead = 400010,
	[OriginalName("ErrNoMailCanDelete")]
	ErrNoMailCanDelete = 400011,
	[OriginalName("ErrMailItemBagFull")]
	ErrMailItemBagFull = 400012,
	[OriginalName("ErrMailFuncNotOpen")]
	ErrMailFuncNotOpen = 400013,
	[OriginalName("ErrMailOverSize")]
	ErrMailOverSize = 400014,
	[OriginalName("ErrMailTakeLimit")]
	ErrMailTakeLimit = 400015,
	[OriginalName("ErrMailAttachmentItemInvalidCount")]
	ErrMailAttachmentItemInvalidCount = 400016,
	[OriginalName("ErrMailAttachmentItemNoConf")]
	ErrMailAttachmentItemNoConf = 400017,
	[OriginalName("ErrMailNoConf")]
	ErrMailNoConf = 400018,
	[OriginalName("ErrShopIdNotExit")]
	ErrShopIdNotExit = 400019,
	[OriginalName("ErrShopInfoExist")]
	ErrShopInfoExist = 400020,
	[OriginalName("ErrShopTimeLimit")]
	ErrShopTimeLimit = 400021,
	[OriginalName("ErrShopMoneyId")]
	ErrShopMoneyId = 400022,
	[OriginalName("ErrShopNumLimit")]
	ErrShopNumLimit = 400023,
	[OriginalName("ErrShopCondLimit")]
	ErrShopCondLimit = 400024,
	[OriginalName("ErrShopBankNoExit")]
	ErrShopBankNoExit = 400025,
	[OriginalName("ErrShopNoShow")]
	ErrShopNoShow = 400026,
	[OriginalName("ErrShopVersion")]
	ErrShopVersion = 400027,
	[OriginalName("ErrShopIlligalParam")]
	ErrShopIlligalParam = 400028,
	[OriginalName("ErrDragonPoolConf")]
	ErrDragonPoolConf = 400029,
	[OriginalName("ErrFullLevel")]
	ErrFullLevel = 400030,
	[OriginalName("ErrItemConf")]
	ErrItemConf = 400031,
	[OriginalName("ErrNotEnoughItem")]
	ErrNotEnoughItem = 400032,
	[OriginalName("NotMingSuTi")]
	NotMingSuTi = 400033,
	[OriginalName("HadFinishMingSuTi")]
	HadFinishMingSuTi = 400034,
	[OriginalName("MingSuCallEntityFail")]
	MingSuCallEntityFail = 400035,
	[OriginalName("ErrDragonPoolFuncNotOpen")]
	ErrDragonPoolFuncNotOpen = 400036,
	[OriginalName("ErrWorldLevelHadDown")]
	ErrWorldLevelHadDown = 400037,
	[OriginalName("ErrWorldLevelNotDown")]
	ErrWorldLevelNotDown = 400038,
	[OriginalName("ErrWorldLevelMin")]
	ErrWorldLevelMin = 400039,
	[OriginalName("ErrWorldLevelCd")]
	ErrWorldLevelCd = 400040,
	[OriginalName("ErrIsBlockedPlayer")]
	ErrIsBlockedPlayer = 400041,
	[OriginalName("ErrIsNotBlockedPlayer")]
	ErrIsNotBlockedPlayer = 400042,
	[OriginalName("ErrBlockListCountMax")]
	ErrBlockListCountMax = 400043,
	[OriginalName("ErrYouAreBlocked")]
	ErrYouAreBlocked = 400044,
	[OriginalName("ErrAlreadyOnFriendList")]
	ErrAlreadyOnFriendList = 400045,
	[OriginalName("ErrNotOnFriendList")]
	ErrNotOnFriendList = 400046,
	[OriginalName("ErrAlreadyOnFriendApplyList")]
	ErrAlreadyOnFriendApplyList = 400047,
	[OriginalName("ErrFriendApplyNotExists")]
	ErrFriendApplyNotExists = 400048,
	[OriginalName("ErrFriendListCountMax")]
	ErrFriendListCountMax = 400049,
	[OriginalName("ErrInitiatorFriendListCountMax")]
	ErrInitiatorFriendListCountMax = 400050,
	[OriginalName("ErrReceiverApplyListCountMax")]
	ErrReceiverApplyListCountMax = 400051,
	[OriginalName("ErrCanNotFriendApplySendToSelf")]
	ErrCanNotFriendApplySendToSelf = 400052,
	[OriginalName("ErrFriendApplySended")]
	ErrFriendApplySended = 400053,
	[OriginalName("ErrFriendRemarkLengthLimit")]
	ErrFriendRemarkLengthLimit = 400054,
	[OriginalName("ErrFriendApplyRequestLimit")]
	ErrFriendApplyRequestLimit = 400055,
	[OriginalName("ErrFriendRequestEmpty")]
	ErrFriendRequestEmpty = 400056,
	[OriginalName("ErrFriendRequestOverSize")]
	ErrFriendRequestOverSize = 400057,
	[OriginalName("ErrPayShopNotExists")]
	ErrPayShopNotExists = 400058,
	[OriginalName("ErrPayShopDisabled")]
	ErrPayShopDisabled = 400059,
	[OriginalName("ErrPayShopGoodsNotExists")]
	ErrPayShopGoodsNotExists = 400060,
	[OriginalName("ErrPayShopGoodsDisabled")]
	ErrPayShopGoodsDisabled = 400061,
	[OriginalName("ErrPayShopGoodsLocked")]
	ErrPayShopGoodsLocked = 400062,
	[OriginalName("ErrPayShopGoodsOutSellTime")]
	ErrPayShopGoodsOutSellTime = 400063,
	[OriginalName("ErrPayShopGoodsBuyLimit")]
	ErrPayShopGoodsBuyLimit = 400064,
	[OriginalName("ErrPayShopDataChanged")]
	ErrPayShopDataChanged = 400065,
	[OriginalName("ErrPayShopIllegalBuyCount")]
	ErrPayShopIllegalBuyCount = 400066,
	[OriginalName("ErrPayShopIsDirect")]
	ErrPayShopIsDirect = 400067,
	[OriginalName("ErrPayShopIsNotDirect")]
	ErrPayShopIsNotDirect = 400068,
	[OriginalName("ErrPayShopTabDisabled")]
	ErrPayShopTabDisabled = 400069,
	[OriginalName("ErrMonthCardWithoutValidity")]
	ErrMonthCardWithoutValidity = 400070,
	[OriginalName("ErrMonthCardUpdateConfNotExist")]
	ErrMonthCardUpdateConfNotExist = 400071,
	[OriginalName("ErrMonthCardDaysMax")]
	ErrMonthCardDaysMax = 400072,
	[OriginalName("ErrMonthCardRewardGot")]
	ErrMonthCardRewardGot = 400073,
	[OriginalName("ErrMonthCardConfNotExist")]
	ErrMonthCardConfNotExist = 400074,
	[OriginalName("ErrIsNotSpecialItem")]
	ErrIsNotSpecialItem = 400075,
	[OriginalName("ErrNoEquipSpecialItem")]
	ErrNoEquipSpecialItem = 400076,
	[OriginalName("ErrNoValidBattlePass")]
	ErrNoValidBattlePass = 400077,
	[OriginalName("ErrBattlePassRewardNotFound")]
	ErrBattlePassRewardNotFound = 400078,
	[OriginalName("ErrBattlePassNotPaid")]
	ErrBattlePassNotPaid = 400079,
	[OriginalName("ErrBattlePassIsPaid")]
	ErrBattlePassIsPaid = 400080,
	[OriginalName("ErrBattlePassRewardLocked")]
	ErrBattlePassRewardLocked = 400081,
	[OriginalName("ErrBattlePassRewardTaken")]
	ErrBattlePassRewardTaken = 400082,
	[OriginalName("ErrBattlePassCanNotRepeatActive")]
	ErrBattlePassCanNotRepeatActive = 400083,
	[OriginalName("BattlePassNoRecurringReward")]
	BattlePassNoRecurringReward = 400084,
	[OriginalName("ErrBattlePassIsAdvanced")]
	ErrBattlePassIsAdvanced = 400085,
	[OriginalName("ErrBattlePassTaskNotFound")]
	ErrBattlePassTaskNotFound = 400086,
	[OriginalName("ErrBattlePassTaskNotFinished")]
	ErrBattlePassTaskNotFinished = 400087,
	[OriginalName("ErrBattlePassTaskTaken")]
	ErrBattlePassTaskTaken = 400088,
	[OriginalName("ErrBattlePassExpIsFull")]
	ErrBattlePassExpIsFull = 400089,
	[OriginalName("ErrAdviceNotFound")]
	ErrAdviceNotFound = 400090,
	[OriginalName("ErrConjunctionCanNotWord")]
	ErrConjunctionCanNotWord = 400091,
	[OriginalName("ErrAdviceTextNotExists")]
	ErrAdviceTextNotExists = 400092,
	[OriginalName("ErrAdviceWordNotExists")]
	ErrAdviceWordNotExists = 400093,
	[OriginalName("ErrAdviceTemplateNotExists")]
	ErrAdviceTemplateNotExists = 400094,
	[OriginalName("ErrAdviceCellCalcException")]
	ErrAdviceCellCalcException = 400095,
	[OriginalName("ErrIsNotAdviceEntity")]
	ErrIsNotAdviceEntity = 400096,
	[OriginalName("ErrAdviceCreateLimit")]
	ErrAdviceCreateLimit = 400097,
	[OriginalName("ErrAdviceContentCanNotEmpty")]
	ErrAdviceContentCanNotEmpty = 400098,
	[OriginalName("ErrAdviceEntityNotFount")]
	ErrAdviceEntityNotFount = 400099,
	[OriginalName("ErrAdviceVoteLimit")]
	ErrAdviceVoteLimit = 400100,
	[OriginalName("ErrAdviceIsVoteUp")]
	ErrAdviceIsVoteUp = 400101,
	[OriginalName("ErrAdviceIsVoteDown")]
	ErrAdviceIsVoteDown = 400102,
	[OriginalName("ErrNoAdviceItem")]
	ErrNoAdviceItem = 400103,
	[OriginalName("ErrAdviceCreateNotOpen")]
	ErrAdviceCreateNotOpen = 400104,
	[OriginalName("ErrAdviceCanNotCreateByVisitor")]
	ErrAdviceCanNotCreateByVisitor = 400105,
	[OriginalName("ErrAdviceSetingIsShow")]
	ErrAdviceSetingIsShow = 400106,
	[OriginalName("ErrAdviceSetingIsNoShow")]
	ErrAdviceSetingIsNoShow = 400107,
	[OriginalName("ErrAdviceUpMaxValue")]
	ErrAdviceUpMaxValue = 400108,
	[OriginalName("ErrAdviceDownMaxValue")]
	ErrAdviceDownMaxValue = 400109,
	[OriginalName("ProtoVersionCheckFail")]
	ProtoVersionCheckFail = 400110,
	[OriginalName("ProtoMd5CheckFail")]
	ProtoMd5CheckFail = 400111,
	[OriginalName("ConfigVersionCheckFail")]
	ConfigVersionCheckFail = 400112,
	[OriginalName("ConfigMd5CheckFail")]
	ConfigMd5CheckFail = 400113,
	[OriginalName("ErrInvalidMonthCardDays")]
	ErrInvalidMonthCardDays = 400114,
	[OriginalName("ErrMonthCardExtendedDaysMax")]
	ErrMonthCardExtendedDaysMax = 400115,
	[OriginalName("ErrMobileButtonNoCfg")]
	ErrMobileButtonNoCfg = 400116,
	[OriginalName("ErrMoneyWrongPayCount")]
	ErrMoneyWrongPayCount = 400117,
	[OriginalName("ErrMailTextSenderNotFound")]
	ErrMailTextSenderNotFound = 400118,
	[OriginalName("ErrMailTextTitleNotFound")]
	ErrMailTextTitleNotFound = 400119,
	[OriginalName("ErrMailTextContentNotFound")]
	ErrMailTextContentNotFound = 400120,
	[OriginalName("ErrAdviceIsNotVoteUp")]
	ErrAdviceIsNotVoteUp = 400121,
	[OriginalName("ErrParkourChallengeNoConf")]
	ErrParkourChallengeNoConf = 400122,
	[OriginalName("ErrParkourLocationNoConf")]
	ErrParkourLocationNoConf = 400123,
	[OriginalName("ErrParkourChallengeNotOpen")]
	ErrParkourChallengeNotOpen = 400124,
	[OriginalName("ErrParkourChallengeNoData")]
	ErrParkourChallengeNoData = 400125,
	[OriginalName("ErrParkourChallengeTaken")]
	ErrParkourChallengeTaken = 400126,
	[OriginalName("ErrParkourChallengeUnderscore")]
	ErrParkourChallengeUnderscore = 400127,
	[OriginalName("ErrParkourChallengeScoreNoConf")]
	ErrParkourChallengeScoreNoConf = 400128,
	[OriginalName("ErrParkourTakeFail")]
	ErrParkourTakeFail = 400129,
	[OriginalName("ErrShopIllegalBuyCount")]
	ErrShopIllegalBuyCount = 400130,
	[OriginalName("ErrQuestErrTaskId")]
	ErrQuestErrTaskId = 500000,
	[OriginalName("ErrQuestErrStepId")]
	ErrQuestErrStepId = 500001,
	[OriginalName("ErrQuestErrTaskBag")]
	ErrQuestErrTaskBag = 500002,
	[OriginalName("ErrQuestStepStatusNotCanAccept")]
	ErrQuestStepStatusNotCanAccept = 500003,
	[OriginalName("ErrQuestStepStatusNotCanCommit")]
	ErrQuestStepStatusNotCanCommit = 500004,
	[OriginalName("ErrQuestStepConf")]
	ErrQuestStepConf = 500005,
	[OriginalName("ErrQuestStepData")]
	ErrQuestStepData = 500006,
	[OriginalName("ErrQuestCanNotAccept")]
	ErrQuestCanNotAccept = 500007,
	[OriginalName("ErrAreaQuestDelegationBoardRequest")]
	ErrAreaQuestDelegationBoardRequest = 500008,
	[OriginalName("ErrAreaQuestAreaIdErr")]
	ErrAreaQuestAreaIdErr = 500009,
	[OriginalName("ErrAreaQuestExpired")]
	ErrAreaQuestExpired = 500010,
	[OriginalName("ErrDevoteLevel")]
	ErrDevoteLevel = 500011,
	[OriginalName("ErrDevoteRewardReceived")]
	ErrDevoteRewardReceived = 500012,
	[OriginalName("ErrQuestNotFinish")]
	ErrQuestNotFinish = 500013,
	[OriginalName("ErrDevoteId")]
	ErrDevoteId = 500014,
	[OriginalName("ErrAreaQuestLimit")]
	ErrAreaQuestLimit = 500015,
	[OriginalName("ErrQuestNodeNotActive")]
	ErrQuestNodeNotActive = 500016,
	[OriginalName("ErrQuestNotActiveId")]
	ErrQuestNotActiveId = 500017,
	[OriginalName("ErrQuestNodeNotFound")]
	ErrQuestNodeNotFound = 500018,
	[OriginalName("ErrQuestComNotFound")]
	ErrQuestComNotFound = 500019,
	[OriginalName("ErrQuestTraceType")]
	ErrQuestTraceType = 500020,
	[OriginalName("ErrQuestNotProgress")]
	ErrQuestNotProgress = 500021,
	[OriginalName("ErrQuestNoCombatState")]
	ErrQuestNoCombatState = 500022,
	[OriginalName("ErrQuestNodeData")]
	ErrQuestNodeData = 500023,
	[OriginalName("ErrQuestNotChildQuestNode")]
	ErrQuestNotChildQuestNode = 500024,
	[OriginalName("ErrQuestNotClientSubmit")]
	ErrQuestNotClientSubmit = 500025,
	[OriginalName("ErrQuestAccepted")]
	ErrQuestAccepted = 500026,
	[OriginalName("ErrResourceOccupation")]
	ErrResourceOccupation = 500027,
	[OriginalName("ErrRequestOccupationType")]
	ErrRequestOccupationType = 500028,
	[OriginalName("ErrNotFoundOccupation")]
	ErrNotFoundOccupation = 500029,
	[OriginalName("ErrNotOnlineQuestAccept")]
	ErrNotOnlineQuestAccept = 500030,
	[OriginalName("ErrQuestDestroy")]
	ErrQuestDestroy = 500031,
	[OriginalName("ErrTreeNodeNotFind")]
	ErrTreeNodeNotFind = 500032,
	[OriginalName("ErrTreeNodeNotActive")]
	ErrTreeNodeNotActive = 500033,
	[OriginalName("ErrIsNotChildQuestNode")]
	ErrIsNotChildQuestNode = 500034,
	[OriginalName("ErrChildQuestConditionCanNotSubmit")]
	ErrChildQuestConditionCanNotSubmit = 500035,
	[OriginalName("ErrNodeNotFindAction")]
	ErrNodeNotFindAction = 500036,
	[OriginalName("ErrNodeActionIsFinish")]
	ErrNodeActionIsFinish = 500037,
	[OriginalName("ErrNodeActionGetItemIsNotQuestItem")]
	ErrNodeActionGetItemIsNotQuestItem = 500038,
	[OriginalName("ErrNodeActionGetItemHasNotFreeSize")]
	ErrNodeActionGetItemHasNotFreeSize = 500039,
	[OriginalName("ErrInvalidBtType")]
	ErrInvalidBtType = 500040,
	[OriginalName("ErrTimerNotFind")]
	ErrTimerNotFind = 500041,
	[OriginalName("ErrPreCondition")]
	ErrPreCondition = 500042,
	[OriginalName("ErrHandIdItemData")]
	ErrHandIdItemData = 500043,
	[OriginalName("ErrTreeNotFailedNode")]
	ErrTreeNotFailedNode = 500044,
	[OriginalName("ErrTreeNotFailConf")]
	ErrTreeNotFailConf = 500045,
	[OriginalName("ErrTreeNotGiveUpConf")]
	ErrTreeNotGiveUpConf = 500046,
	[OriginalName("ErrTreeNotRollback")]
	ErrTreeNotRollback = 500047,
	[OriginalName("ErrNodeNotFindNpcId")]
	ErrNodeNotFindNpcId = 500048,
	[OriginalName("ErrNotRollbackPermission")]
	ErrNotRollbackPermission = 500049,
	[OriginalName("ErrNotRollbackRepeat")]
	ErrNotRollbackRepeat = 500050,
	[OriginalName("ErrTreeSuspend")]
	ErrTreeSuspend = 500051,
	[OriginalName("ErrPlayerNotInQuestMap")]
	ErrPlayerNotInQuestMap = 500052,
	[OriginalName("ErrSaveNewNotRollback")]
	ErrSaveNewNotRollback = 500053,
	[OriginalName("ErrUiPlayType")]
	ErrUiPlayType = 500054,
	[OriginalName("ErrOccupationTime")]
	ErrOccupationTime = 500055,
	[OriginalName("ErrReleaseTime")]
	ErrReleaseTime = 500056,
	[OriginalName("ErrActionSetTime")]
	ErrActionSetTime = 500057,
	[OriginalName("ErrForcedOccupationResource")]
	ErrForcedOccupationResource = 500058,
	[OriginalName("ErrAddPlayBubble")]
	ErrAddPlayBubble = 500059,
	[OriginalName("ErrDisableSwitchOccupation")]
	ErrDisableSwitchOccupation = 500060,
	[OriginalName("ErrOpenSystemBoardResultFail")]
	ErrOpenSystemBoardResultFail = 500061,
	[OriginalName("ErrEntityNoInhaledComponent")]
	ErrEntityNoInhaledComponent = 500062,
	[OriginalName("ErrEntityInhaledStrength")]
	ErrEntityInhaledStrength = 500063,
	[OriginalName("ErrDisableSwitchGender")]
	ErrDisableSwitchGender = 500064,
	[OriginalName("ErrTapeDefault")]
	ErrTapeDefault = 600000,
	[OriginalName("ErrTapeInvalidPos")]
	ErrTapeInvalidPos = 600001,
	[OriginalName("ErrTapeIsNotActiveRole")]
	ErrTapeIsNotActiveRole = 600002,
	[OriginalName("ErrTapeItemTypeFail")]
	ErrTapeItemTypeFail = 600003,
	[OriginalName("ErrTapeNotExistTapeItem")]
	ErrTapeNotExistTapeItem = 600004,
	[OriginalName("ErrTapeNotExistTapeConfig")]
	ErrTapeNotExistTapeConfig = 600005,
	[OriginalName("ErrTapeNotExistTapeProps")]
	ErrTapeNotExistTapeProps = 600006,
	[OriginalName("ErrTapeHasTakeOnTape")]
	ErrTapeHasTakeOnTape = 600007,
	[OriginalName("ErrTapeHasNotTakeOnTape")]
	ErrTapeHasNotTakeOnTape = 600008,
	[OriginalName("ErrTapeNotExistTapeQualityConfig")]
	ErrTapeNotExistTapeQualityConfig = 600009,
	[OriginalName("ErrTapeNotExistLevelUpExpConfig")]
	ErrTapeNotExistLevelUpExpConfig = 600010,
	[OriginalName("ErrTapeInvalidLevelUpExpValue")]
	ErrTapeInvalidLevelUpExpValue = 600011,
	[OriginalName("ErrTapeNotExistExpDecayRatioConfig")]
	ErrTapeNotExistExpDecayRatioConfig = 600012,
	[OriginalName("ErrTapeLevelUpEqualItem")]
	ErrTapeLevelUpEqualItem = 600013,
	[OriginalName("ErrTapeLevelUpRepeatItem")]
	ErrTapeLevelUpRepeatItem = 600014,
	[OriginalName("ErrTapeLevelUpInvalidExpItemNum")]
	ErrTapeLevelUpInvalidExpItemNum = 600015,
	[OriginalName("ErrTapeLevelUpInvalidExpRate")]
	ErrTapeLevelUpInvalidExpRate = 600016,
	[OriginalName("ErrTapeLevelUpInvalidAddExp")]
	ErrTapeLevelUpInvalidAddExp = 600017,
	[OriginalName("ErrTapeLevelUpMaxLevel")]
	ErrTapeLevelUpMaxLevel = 600018,
	[OriginalName("ErrTapeLevelUpConsumeItemNotEnough")]
	ErrTapeLevelUpConsumeItemNotEnough = 600019,
	[OriginalName("ErrTapeLevelUpMaterialLock")]
	ErrTapeLevelUpMaterialLock = 600020,
	[OriginalName("ErrTapeTransferEqualItem")]
	ErrTapeTransferEqualItem = 600021,
	[OriginalName("ErrTapeTransferQualityNotEqual")]
	ErrTapeTransferQualityNotEqual = 600022,
	[OriginalName("ErrTapeTransferSuitNotEqual")]
	ErrTapeTransferSuitNotEqual = 600023,
	[OriginalName("ErrTapeTransferMaterialLock")]
	ErrTapeTransferMaterialLock = 600024,
	[OriginalName("ErrTapeTransferMaterialEquipped")]
	ErrTapeTransferMaterialEquipped = 600025,
	[OriginalName("ErrTapeNotExistTransferPropNumConfig")]
	ErrTapeNotExistTransferPropNumConfig = 600026,
	[OriginalName("ErrTapeTransferPropNumIsMax")]
	ErrTapeTransferPropNumIsMax = 600027,
	[OriginalName("ErrTapeTransferRandomSubPropFail")]
	ErrTapeTransferRandomSubPropFail = 600028,
	[OriginalName("ErrTapeResetTransferHasNotProp")]
	ErrTapeResetTransferHasNotProp = 600029,
	[OriginalName("ErrTapeResetTransferMaterialNotEnough")]
	ErrTapeResetTransferMaterialNotEnough = 600030,
	[OriginalName("ErrTapeNotExistTapeExpItem")]
	ErrTapeNotExistTapeExpItem = 600031,
	[OriginalName("ErrTapeNotExistTapeExpItemConfig")]
	ErrTapeNotExistTapeExpItemConfig = 600032,
	[OriginalName("ErrCollectEntityNotExist")]
	ErrCollectEntityNotExist = 600033,
	[OriginalName("ErrCollectInvalidEntityMainType")]
	ErrCollectInvalidEntityMainType = 600034,
	[OriginalName("ErrRunningLevelPlayNotFind")]
	ErrRunningLevelPlayNotFind = 600035,
	[OriginalName("ErrLevelPlayInteractionEntity")]
	ErrLevelPlayInteractionEntity = 600036,
	[OriginalName("ErrLevelPlayNotExistByConfId")]
	ErrLevelPlayNotExistByConfId = 600037,
	[OriginalName("ErrLevelPlayNotCreate")]
	ErrLevelPlayNotCreate = 600038,
	[OriginalName("ErrLevelPlayRewarded")]
	ErrLevelPlayRewarded = 600039,
	[OriginalName("ErrLevelPlayInteractionType")]
	ErrLevelPlayInteractionType = 600040,
	[OriginalName("ErrLevelPlayNotPlayer")]
	ErrLevelPlayNotPlayer = 600041,
	[OriginalName("ErrLevelPlayNotComplete")]
	ErrLevelPlayNotComplete = 600042,
	[OriginalName("ErrLevelPlayRewardFail")]
	ErrLevelPlayRewardFail = 600043,
	[OriginalName("ErrLevelPlayNotWaitState")]
	ErrLevelPlayNotWaitState = 600044,
	[OriginalName("ErrLevelPlayAction")]
	ErrLevelPlayAction = 600045,
	[OriginalName("ErrLevelPlayGetRewardLimit")]
	ErrLevelPlayGetRewardLimit = 600046,
	[OriginalName("ErrFlowNotExist")]
	ErrFlowNotExist = 600047,
	[OriginalName("ErrFlowHaveNotActionWait")]
	ErrFlowHaveNotActionWait = 600048,
	[OriginalName("ErrFlowHaveNotTalkWait")]
	ErrFlowHaveNotTalkWait = 600049,
	[OriginalName("ErrFlowHaveNotOptionWait")]
	ErrFlowHaveNotOptionWait = 600050,
	[OriginalName("ErrFlowInvalidOptionId")]
	ErrFlowInvalidOptionId = 600051,
	[OriginalName("ErrInteractFlowCanNotPlay")]
	ErrInteractFlowCanNotPlay = 600052,
	[OriginalName("ErrInteractInvalidFlowState")]
	ErrInteractInvalidFlowState = 600053,
	[OriginalName("ErrInteractOptionOwnerIsNotFlowOwner")]
	ErrInteractOptionOwnerIsNotFlowOwner = 600054,
	[OriginalName("ErrInteractOptionOwnerIsNotActionOwner")]
	ErrInteractOptionOwnerIsNotActionOwner = 600055,
	[OriginalName("ErrActionOwnerIsNotEntity")]
	ErrActionOwnerIsNotEntity = 600056,
	[OriginalName("ErrActionOwnerNotFound")]
	ErrActionOwnerNotFound = 600057,
	[OriginalName("ErrActionSceneNotFound")]
	ErrActionSceneNotFound = 600058,
	[OriginalName("ErrActionGroupNotFound")]
	ErrActionGroupNotFound = 600059,
	[OriginalName("ErrFinishClientActionFail")]
	ErrFinishClientActionFail = 600060,
	[OriginalName("ErrActionHostPlayerNotFound")]
	ErrActionHostPlayerNotFound = 600061,
	[OriginalName("ErrActionFail")]
	ErrActionFail = 600062,
	[OriginalName("ErrActionPlayerNotFound")]
	ErrActionPlayerNotFound = 600063,
	[OriginalName("ErrInteractMultiGameMode")]
	ErrInteractMultiGameMode = 600064,
	[OriginalName("ErrInteractAddFlowFail")]
	ErrInteractAddFlowFail = 600065,
	[OriginalName("ErrBehaviorTreeOwnerNotFound")]
	ErrBehaviorTreeOwnerNotFound = 600066,
	[OriginalName("ErrBehaviorTreeNotFound")]
	ErrBehaviorTreeNotFound = 600067,
	[OriginalName("ErrBehaviorTreePending")]
	ErrBehaviorTreePending = 600068,
	[OriginalName("ErrBehaviorTreeTimerTypeNotFound")]
	ErrBehaviorTreeTimerTypeNotFound = 600069,
	[OriginalName("ErrBehaviorTreeStopTimerFail")]
	ErrBehaviorTreeStopTimerFail = 600070,
	[OriginalName("ErrBehaviorTreeTimerCompNotFound")]
	ErrBehaviorTreeTimerCompNotFound = 600071,
	[OriginalName("ErrInteractCd")]
	ErrInteractCd = 600072,
	[OriginalName("ErrInteractRange")]
	ErrInteractRange = 600073,
	[OriginalName("ErrDropPickRange")]
	ErrDropPickRange = 600074,
	[OriginalName("ErrBtTmpItemContextNotExist")]
	ErrBtTmpItemContextNotExist = 600075,
	[OriginalName("ErrBtTmpItemBtObjNotExist")]
	ErrBtTmpItemBtObjNotExist = 600076,
	[OriginalName("ErrPlayerBigWorldNotExist")]
	ErrPlayerBigWorldNotExist = 600077,
	[OriginalName("ErrRoleEntityNotExist")]
	ErrRoleEntityNotExist = 600078,
	[OriginalName("ErrAddFlowFail")]
	ErrAddFlowFail = 600079,
	[OriginalName("ErrInteracting")]
	ErrInteracting = 600080,
	[OriginalName("ErrInteractCollectBagFull")]
	ErrInteractCollectBagFull = 600081,
	[OriginalName("ErrBtObjIsNotInstPlay")]
	ErrBtObjIsNotInstPlay = 600082,
	[OriginalName("ErrReviveConfigNotExist")]
	ErrReviveConfigNotExist = 600083,
	[OriginalName("ErrFinishFlowFail")]
	ErrFinishFlowFail = 600084,
	[OriginalName("ErrFlowActionFail")]
	ErrFlowActionFail = 600085,
	[OriginalName("ErrGmSubmitChildQuestNodeMaxDepth")]
	ErrGmSubmitChildQuestNodeMaxDepth = 600086,
	[OriginalName("ErrGmSubmitChildQuestNodeIsNotProgress")]
	ErrGmSubmitChildQuestNodeIsNotProgress = 600087,
	[OriginalName("ErrEntityPatrolComponentNotExist")]
	ErrEntityPatrolComponentNotExist = 600088,
	[OriginalName("ErrInteractIsNotParticipant")]
	ErrInteractIsNotParticipant = 600089,
	[OriginalName("ErrVisionEntityInteractFail")]
	ErrVisionEntityInteractFail = 600090,
	[OriginalName("ErrMaxDropTimes")]
	ErrMaxDropTimes = 600091,
	[OriginalName("ErrStateEntityMultiHang")]
	ErrStateEntityMultiHang = 600092,
	[OriginalName("ErrPlayerLoading")]
	ErrPlayerLoading = 600093,
	[OriginalName("ErrPlayerTeleporting")]
	ErrPlayerTeleporting = 600094,
	[OriginalName("ErrInteractBtPending")]
	ErrInteractBtPending = 600095,
	[OriginalName("ErrInteractDead")]
	ErrInteractDead = 600096,
	[OriginalName("ErrMultiHangEntity")]
	ErrMultiHangEntity = 600097,
	[OriginalName("ErrRenjuCanNotResetWhenComplete")]
	ErrRenjuCanNotResetWhenComplete = 600098,
	[OriginalName("ErrRenjuCanNotMove")]
	ErrRenjuCanNotMove = 600099,
	[OriginalName("ErrEntityNotFound")]
	ErrEntityNotFound = 600100,
	[OriginalName("ErrSceneHostPlayerNotMatch")]
	ErrSceneHostPlayerNotMatch = 600101,
	[OriginalName("ErrVehicleComponentNotFound")]
	ErrVehicleComponentNotFound = 600102,
	[OriginalName("ErrVehicleSeatNotFound")]
	ErrVehicleSeatNotFound = 600103,
	[OriginalName("ErrVehicleGettingOn")]
	ErrVehicleGettingOn = 600104,
	[OriginalName("ErrPortalEntityNotFound")]
	ErrPortalEntityNotFound = 600105,
	[OriginalName("ErrPortalCompNotFound")]
	ErrPortalCompNotFound = 600106,
	[OriginalName("ErrPortalTeleportPosNotEqual")]
	ErrPortalTeleportPosNotEqual = 600107,
	[OriginalName("ErrPlayerNotInVehicle")]
	ErrPlayerNotInVehicle = 600108,
	[OriginalName("ErrVehiclePassengerRoleExist")]
	ErrVehiclePassengerRoleExist = 600109,
	[OriginalName("ErrCreateVehiclePassengerEntityFail")]
	ErrCreateVehiclePassengerEntityFail = 600110,
	[OriginalName("ErrVehiclePassengerNotFound")]
	ErrVehiclePassengerNotFound = 600111,
	[OriginalName("ErrCanNotMovePlacement")]
	ErrCanNotMovePlacement = 600112,
	[OriginalName("ErrGmSetLimitTeleportDungeon")]
	ErrGmSetLimitTeleportDungeon = 600113,
	[OriginalName("ErrMaxSetTagIdDepth")]
	ErrMaxSetTagIdDepth = 600114,
	[OriginalName("ErrBeforeSetStateTagId")]
	ErrBeforeSetStateTagId = 600115,
	[OriginalName("ErrSetStateTagIdLock")]
	ErrSetStateTagIdLock = 600116,
	[OriginalName("ErrDangoMonopolyActivityDataNotFound")]
	ErrDangoMonopolyActivityDataNotFound = 600117,
	[OriginalName("ErrDangoMonopolyReqTaskRewardMax")]
	ErrDangoMonopolyReqTaskRewardMax = 600118,
	[OriginalName("ErrDangoMonopolyTaskConfigNotFound")]
	ErrDangoMonopolyTaskConfigNotFound = 600119,
	[OriginalName("ErrDangoMonopolyTaskNotCompleted")]
	ErrDangoMonopolyTaskNotCompleted = 600120,
	[OriginalName("ErrDangoMonopolyTaskRewardHasGet")]
	ErrDangoMonopolyTaskRewardHasGet = 600121,
	[OriginalName("ErrDangoMonopolyBoardConfigNotFound")]
	ErrDangoMonopolyBoardConfigNotFound = 600122,
	[OriginalName("ErrDangoMonopolyGridRewardNotGet")]
	ErrDangoMonopolyGridRewardNotGet = 600123,
	[OriginalName("ErrDangoMonopolyHasNotDiceItem")]
	ErrDangoMonopolyHasNotDiceItem = 600124,
	[OriginalName("ErrDangoMonopolyHasNotGridReward")]
	ErrDangoMonopolyHasNotGridReward = 600125,
	[OriginalName("ErrDangoMonopolyGridConfigNotFound")]
	ErrDangoMonopolyGridConfigNotFound = 600126,
	[OriginalName("ErrDangoMonopolyReqBoardRewardMax")]
	ErrDangoMonopolyReqBoardRewardMax = 600127,
	[OriginalName("ErrDangoMonopolyBoardNotCompleted")]
	ErrDangoMonopolyBoardNotCompleted = 600128,
	[OriginalName("ErrDangoMonopolyBoardRewardHasGet")]
	ErrDangoMonopolyBoardRewardHasGet = 600129,
	[OriginalName("ErrDangoMonopolyActivityConfigNotFound")]
	ErrDangoMonopolyActivityConfigNotFound = 600130,
	[OriginalName("ErrDangoMonopolyBoardLock")]
	ErrDangoMonopolyBoardLock = 600131,
	[OriginalName("ErrChangeEntityStateActionEntityNotFound")]
	ErrChangeEntityStateActionEntityNotFound = 600132,
	[OriginalName("ErrDangoMonopolyDiceNumInvalid")]
	ErrDangoMonopolyDiceNumInvalid = 600133,
	[OriginalName("ErrDangoMonopolyBoardCompleted")]
	ErrDangoMonopolyBoardCompleted = 600134,
	[OriginalName("ErrLevelSequenceFrameEventCompNotFound")]
	ErrLevelSequenceFrameEventCompNotFound = 600135,
	[OriginalName("ErrLevelSequenceFrameEventDataNotFound")]
	ErrLevelSequenceFrameEventDataNotFound = 600136,
	[OriginalName("ErrLevelSequenceFrameEventSectionsNotFound")]
	ErrLevelSequenceFrameEventSectionsNotFound = 600137,
	[OriginalName("ErrActionCtxInvalid")]
	ErrActionCtxInvalid = 600138,
	[OriginalName("ErrActionOwnerInvalid")]
	ErrActionOwnerInvalid = 600139,
	[OriginalName("ErrGlobalFixCfgNotFound")]
	ErrGlobalFixCfgNotFound = 600140,
	[OriginalName("ErrActionGetItemIsNotQuestItem")]
	ErrActionGetItemIsNotQuestItem = 600141,
	[OriginalName("ErrGlobalFixExecuteCountMax")]
	ErrGlobalFixExecuteCountMax = 600142,
	[OriginalName("ErrActionGroupCreateTooFrequently")]
	ErrActionGroupCreateTooFrequently = 600143,
	[OriginalName("ErrActionGroupParallelTooMuch")]
	ErrActionGroupParallelTooMuch = 600144,
	[OriginalName("ErrCanNotRemoveLastTrialRole")]
	ErrCanNotRemoveLastTrialRole = 600145,
	[OriginalName("ErrEntityIsNotActivateState")]
	ErrEntityIsNotActivateState = 600146,
	[OriginalName("ErrRestoreTrialRoleNotInRegion")]
	ErrRestoreTrialRoleNotInRegion = 600147,
	[OriginalName("ErrRemoveTrialRoleNotExist")]
	ErrRemoveTrialRoleNotExist = 600148,
	[OriginalName("ErrRemoveLastTrialRole")]
	ErrRemoveLastTrialRole = 600149,
	[OriginalName("ErrSaveNodeDeActiveTrialRoleEmpty")]
	ErrSaveNodeDeActiveTrialRoleEmpty = 600150,
	[OriginalName("ErrNewHandInItemTypeInvalid")]
	ErrNewHandInItemTypeInvalid = 600151,
	[OriginalName("ErrIGameObjectHostIsNotIPlayer")]
	ErrIgameObjectHostIsNotIplayer = 600152,
	[OriginalName("ErrHostPlayerSceneModeIsNotMulti")]
	ErrHostPlayerSceneModeIsNotMulti = 600153,
	[OriginalName("ErrSceneWorldNotExist")]
	ErrSceneWorldNotExist = 700000,
	[OriginalName("ErrPlayerNotInScene")]
	ErrPlayerNotInScene = 700001,
	[OriginalName("ErrDropEntityNotExist")]
	ErrDropEntityNotExist = 700002,
	[OriginalName("ErrDropComponentNotExist")]
	ErrDropComponentNotExist = 700003,
	[OriginalName("ErrDropOwnerError")]
	ErrDropOwnerError = 700004,
	[OriginalName("ErrPlayerAlreadyInScene")]
	ErrPlayerAlreadyInScene = 700005,
	[OriginalName("ErrSceneIdParseError")]
	ErrSceneIdParseError = 700006,
	[OriginalName("ErrJoinSceneIdNotExist")]
	ErrJoinSceneIdNotExist = 700007,
	[OriginalName("ErrSceneInviteFail")]
	ErrSceneInviteFail = 700008,
	[OriginalName("ErrSceneInvitePlayerNotExist")]
	ErrSceneInvitePlayerNotExist = 700009,
	[OriginalName("ErrSceneInviteTokenInvalid")]
	ErrSceneInviteTokenInvalid = 700010,
	[OriginalName("ErrSceneInviterNotExist")]
	ErrSceneInviterNotExist = 700011,
	[OriginalName("ErrSceneInviteeIdNotMatch")]
	ErrSceneInviteeIdNotMatch = 700012,
	[OriginalName("ErrSceneTeamIsFull")]
	ErrSceneTeamIsFull = 700013,
	[OriginalName("ErrScenePlayerIsInTeam")]
	ErrScenePlayerIsInTeam = 700014,
	[OriginalName("ErrSceneInviteerIsInPlayeInst")]
	ErrSceneInviteerIsInPlayeInst = 700015,
	[OriginalName("ErrBeKickerNotInScene")]
	ErrBeKickerNotInScene = 700016,
	[OriginalName("ErrorCanNotSceneKickSelf")]
	ErrorCanNotSceneKickSelf = 700017,
	[OriginalName("ErrCanNotKickOtherInPlayInst")]
	ErrCanNotKickOtherInPlayInst = 700018,
	[OriginalName("ErrCanNotKickOtherWhoIsInPlayInst")]
	ErrCanNotKickOtherWhoIsInPlayInst = 700019,
	[OriginalName("ErrNoSceneKickPermission")]
	ErrNoSceneKickPermission = 700020,
	[OriginalName("ErrInviterIsInOtherScene")]
	ErrInviterIsInOtherScene = 700021,
	[OriginalName("ErrInOtherSceneCanNotInvite")]
	ErrInOtherSceneCanNotInvite = 700022,
	[OriginalName("ErrSceneBackSceneFlagError")]
	ErrSceneBackSceneFlagError = 700023,
	[OriginalName("ErrLeaveSceneIdNotMatch")]
	ErrLeaveSceneIdNotMatch = 700024,
	[OriginalName("ErrPrewarTeamAlreadyExist")]
	ErrPrewarTeamAlreadyExist = 700025,
	[OriginalName("ErrPrewarTeamNotExist")]
	ErrPrewarTeamNotExist = 700026,
	[OriginalName("ErrCreatePrewarTeamPermissionNotEnough")]
	ErrCreatePrewarTeamPermissionNotEnough = 700027,
	[OriginalName("ErrPrewarTeamInvitePermissionNotEnough")]
	ErrPrewarTeamInvitePermissionNotEnough = 700028,
	[OriginalName("ErrPrewarBeInviterNotInScene")]
	ErrPrewarBeInviterNotInScene = 700029,
	[OriginalName("ErrPrewarBeInviterInInstance")]
	ErrPrewarBeInviterInInstance = 700030,
	[OriginalName("ErrPlayerAlreadyInPrewarTeam")]
	ErrPlayerAlreadyInPrewarTeam = 700031,
	[OriginalName("ErrPlayerNotInPrewarTeam")]
	ErrPlayerNotInPrewarTeam = 700032,
	[OriginalName("ErrPlayerSetPrewarReadyStateRepeat")]
	ErrPlayerSetPrewarReadyStateRepeat = 700033,
	[OriginalName("ErrPrewarTeamBeKickerNotInScene")]
	ErrPrewarTeamBeKickerNotInScene = 700034,
	[OriginalName("ErrPrewarTeamKickPermissionNotEnough")]
	ErrPrewarTeamKickPermissionNotEnough = 700035,
	[OriginalName("ErrPrewarIniviteTooFrequently")]
	ErrPrewarIniviteTooFrequently = 700036,
	[OriginalName("ErrPrewarJoinInstanceIdNotMatch")]
	ErrPrewarJoinInstanceIdNotMatch = 700037,
	[OriginalName("ErrPrewarCaptainCanNotLeave")]
	ErrPrewarCaptainCanNotLeave = 700038,
	[OriginalName("ErrPrewarReadyStateCanNotChangeRole")]
	ErrPrewarReadyStateCanNotChangeRole = 700039,
	[OriginalName("ErrScenePrewarTeamHavePlayerNotReady")]
	ErrScenePrewarTeamHavePlayerNotReady = 700040,
	[OriginalName("ErrAlreadyInMultiScene")]
	ErrAlreadyInMultiScene = 700041,
	[OriginalName("ErrOnlyCaptainCanDissolvePrewarTeam")]
	ErrOnlyCaptainCanDissolvePrewarTeam = 700042,
	[OriginalName("ErrMultiChangeRoleIndexInvalid")]
	ErrMultiChangeRoleIndexInvalid = 700043,
	[OriginalName("ErrMultiCanNotChangeOtherRole")]
	ErrMultiCanNotChangeOtherRole = 700044,
	[OriginalName("ErrMultiChangeRoleEntityNorExist")]
	ErrMultiChangeRoleEntityNorExist = 700045,
	[OriginalName("ErrSceneCanNotUseThisFunc")]
	ErrSceneCanNotUseThisFunc = 700046,
	[OriginalName("ErrSceneCanNotUseThisItem")]
	ErrSceneCanNotUseThisItem = 700047,
	[OriginalName("ErrSceneFightRoleIdRepeat")]
	ErrSceneFightRoleIdRepeat = 700048,
	[OriginalName("ErrShieldAddEntityNotExist")]
	ErrShieldAddEntityNotExist = 700049,
	[OriginalName("ErrShieldAddShieldIdExisted")]
	ErrShieldAddShieldIdExisted = 700050,
	[OriginalName("ErrShieldChangeEntityNotExist")]
	ErrShieldChangeEntityNotExist = 700051,
	[OriginalName("ErrShieldChangeShieldIdNotExist")]
	ErrShieldChangeShieldIdNotExist = 700052,
	[OriginalName("ErrShieldRemoveEntityNotExist")]
	ErrShieldRemoveEntityNotExist = 700053,
	[OriginalName("ErrShieldRemoveShieldIdNotExist")]
	ErrShieldRemoveShieldIdNotExist = 700054,
	[OriginalName("ErrHardnessModeChangedEntityNotExist")]
	ErrHardnessModeChangedEntityNotExist = 700055,
	[OriginalName("ErrSceneEntityNotExist")]
	ErrSceneEntityNotExist = 700056,
	[OriginalName("ErrSceneEntityNotHavePartData")]
	ErrSceneEntityNotHavePartData = 700057,
	[OriginalName("ErrsceneEntityNotHavePartId")]
	ErrsceneEntityNotHavePartId = 700058,
	[OriginalName("ErrChangeControlRoleRepeat")]
	ErrChangeControlRoleRepeat = 700059,
	[OriginalName("ErrVisionSkillCallEntityFail")]
	ErrVisionSkillCallEntityFail = 700060,
	[OriginalName("ErrSceneDataLoadError")]
	ErrSceneDataLoadError = 700061,
	[OriginalName("ErrCreatureDataError")]
	ErrCreatureDataError = 700062,
	[OriginalName("ErrCreatureGenIsExist")]
	ErrCreatureGenIsExist = 700063,
	[OriginalName("ErrCreatureGenIsNotExist")]
	ErrCreatureGenIsNotExist = 700064,
	[OriginalName("ErrCreatureGenIsControlByOther")]
	ErrCreatureGenIsControlByOther = 700065,
	[OriginalName("ErrCreatureGenNotHaveControlPerm")]
	ErrCreatureGenNotHaveControlPerm = 700066,
	[OriginalName("ErrCreatureReachMaxCount")]
	ErrCreatureReachMaxCount = 700067,
	[OriginalName("ErrCreatureConditionNotMatch")]
	ErrCreatureConditionNotMatch = 700068,
	[OriginalName("ErrCreatureTimeIntervalError")]
	ErrCreatureTimeIntervalError = 700069,
	[OriginalName("ErrCreatureCfgNotExist")]
	ErrCreatureCfgNotExist = 700070,
	[OriginalName("ErrCreatureEntityIsNotValidity")]
	ErrCreatureEntityIsNotValidity = 700071,
	[OriginalName("ErrUniqueEntityCanNotCreateTwice")]
	ErrUniqueEntityCanNotCreateTwice = 700072,
	[OriginalName("ErrRoleNotHaveVisionSkill")]
	ErrRoleNotHaveVisionSkill = 700073,
	[OriginalName("ErrHitGearEntityNotExist")]
	ErrHitGearEntityNotExist = 700074,
	[OriginalName("ErrHitGearHaveNotEntityConfig")]
	ErrHitGearHaveNotEntityConfig = 700075,
	[OriginalName("ErrHitGearHaveNotGearConfig")]
	ErrHitGearHaveNotGearConfig = 700076,
	[OriginalName("ErrHitGearHaveNotGameplayConfig")]
	ErrHitGearHaveNotGameplayConfig = 700077,
	[OriginalName("ErrHitGearHaveNotStepConfig")]
	ErrHitGearHaveNotStepConfig = 700078,
	[OriginalName("ErrHitGearHaveEntityCommonTag")]
	ErrHitGearHaveEntityCommonTag = 700079,
	[OriginalName("ErrHitGearEntityFunctionTypeFail")]
	ErrHitGearEntityFunctionTypeFail = 700080,
	[OriginalName("ErrHitGearAcceptStepFail")]
	ErrHitGearAcceptStepFail = 700081,
	[OriginalName("ErrCreateInstanceNotContainEntrance")]
	ErrCreateInstanceNotContainEntrance = 700082,
	[OriginalName("ErrCreateInstanceHaveNotEntranceConfig")]
	ErrCreateInstanceHaveNotEntranceConfig = 700083,
	[OriginalName("ErrCreateInstanceEntranceLock")]
	ErrCreateInstanceEntranceLock = 700084,
	[OriginalName("ErrCreateInstanceHaveNotConfig")]
	ErrCreateInstanceHaveNotConfig = 700085,
	[OriginalName("ErrCreateInstanceEnterCountNotEnough")]
	ErrCreateInstanceEnterCountNotEnough = 700086,
	[OriginalName("ErrCreateInstanceConditionNotMatch")]
	ErrCreateInstanceConditionNotMatch = 700087,
	[OriginalName("ErrEnterCountRequestHaveNotConfig")]
	ErrEnterCountRequestHaveNotConfig = 700088,
	[OriginalName("ErrUnlockInstanceEntranceHaveNotConfig")]
	ErrUnlockInstanceEntranceHaveNotConfig = 700089,
	[OriginalName("ErrUnlockInstanceEntranceNotNeedUnlock")]
	ErrUnlockInstanceEntranceNotNeedUnlock = 700090,
	[OriginalName("ErrUnlockInstanceEntranceUnlocked")]
	ErrUnlockInstanceEntranceUnlocked = 700091,
	[OriginalName("ErrUnlockInstanceEntranceCondiitonNotMatch")]
	ErrUnlockInstanceEntranceCondiitonNotMatch = 700092,
	[OriginalName("ErrEnterSceneGameplayRequestHaveNotConfig")]
	ErrEnterSceneGameplayRequestHaveNotConfig = 700093,
	[OriginalName("ErrEnterSceneGameplayRequestAccepted")]
	ErrEnterSceneGameplayRequestAccepted = 700094,
	[OriginalName("ErrEnterSceneGameplayRequestAcceptFail")]
	ErrEnterSceneGameplayRequestAcceptFail = 700095,
	[OriginalName("ErrStoryCharacterCreatFail")]
	ErrStoryCharacterCreatFail = 700096,
	[OriginalName("ErrStoryCharacterCreatRepeat")]
	ErrStoryCharacterCreatRepeat = 700097,
	[OriginalName("ErrStoryCharacterNotExist")]
	ErrStoryCharacterNotExist = 700098,
	[OriginalName("ErrCheckGearEntityNotExist")]
	ErrCheckGearEntityNotExist = 700099,
	[OriginalName("ErrCheckGearType")]
	ErrCheckGearType = 700100,
	[OriginalName("ErrCheckGearNotEntityConfig")]
	ErrCheckGearNotEntityConfig = 700101,
	[OriginalName("ErrCheckGearActive")]
	ErrCheckGearActive = 700102,
	[OriginalName("ErrCheckGearInactive")]
	ErrCheckGearInactive = 700103,
	[OriginalName("ErrTargetGearGroupEntityNotExist")]
	ErrTargetGearGroupEntityNotExist = 700104,
	[OriginalName("ErrTargetGearGroupConfigNotExist")]
	ErrTargetGearGroupConfigNotExist = 700105,
	[OriginalName("ErrTargetGearEntityNotExist")]
	ErrTargetGearEntityNotExist = 700106,
	[OriginalName("ErrTargetGearConfigNotExist")]
	ErrTargetGearConfigNotExist = 700107,
	[OriginalName("ErrTargetGearStartTypeIsNotHit")]
	ErrTargetGearStartTypeIsNotHit = 700108,
	[OriginalName("ErrTargetGearStartTypeIsNotAction")]
	ErrTargetGearStartTypeIsNotAction = 700109,
	[OriginalName("ErrTargetGearStarted")]
	ErrTargetGearStarted = 700110,
	[OriginalName("ErrTargetGearFinished")]
	ErrTargetGearFinished = 700111,
	[OriginalName("ErrTargetGearIsNotInCreatedConsole")]
	ErrTargetGearIsNotInCreatedConsole = 700112,
	[OriginalName("ErrTargetGearGroupEntityIsNotAllInit")]
	ErrTargetGearGroupEntityIsNotAllInit = 700113,
	[OriginalName("ErrLanternCatNotExit")]
	ErrLanternCatNotExit = 700114,
	[OriginalName("ErrLanternCatConfNotExit")]
	ErrLanternCatConfNotExit = 700115,
	[OriginalName("ErrLanternCatType")]
	ErrLanternCatType = 700116,
	[OriginalName("ErrLanternActived")]
	ErrLanternActived = 700117,
	[OriginalName("ErrLanternTargetNotExit")]
	ErrLanternTargetNotExit = 700118,
	[OriginalName("ErrCaptureFail")]
	ErrCaptureFail = 700119,
	[OriginalName("ErrDyingFail")]
	ErrDyingFail = 700120,
	[OriginalName("ErrThrowDamageEntityNotExit")]
	ErrThrowDamageEntityNotExit = 700121,
	[OriginalName("ErrThrowDamageCalculateId")]
	ErrThrowDamageCalculateId = 700122,
	[OriginalName("ErrThrowDamageIdNotExit")]
	ErrThrowDamageIdNotExit = 700123,
	[OriginalName("ErrThrowDamageRoleIdConf")]
	ErrThrowDamageRoleIdConf = 700124,
	[OriginalName("ErrThrowDamageTypeNotExit")]
	ErrThrowDamageTypeNotExit = 700125,
	[OriginalName("InstIdNotExist")]
	InstIdNotExist = 700126,
	[OriginalName("ErrControlObjectEntityNotExist")]
	ErrControlObjectEntityNotExist = 700127,
	[OriginalName("ErrControlObjectConfigNotExist")]
	ErrControlObjectConfigNotExist = 700128,
	[OriginalName("ErrControlGroupConfigNotExist")]
	ErrControlGroupConfigNotExist = 700129,
	[OriginalName("ErrControlObjectLocked")]
	ErrControlObjectLocked = 700130,
	[OriginalName("ErrControlGroupLocked")]
	ErrControlGroupLocked = 700131,
	[OriginalName("ErrControlCanNotPutTarget")]
	ErrControlCanNotPutTarget = 700132,
	[OriginalName("ErrControlTargetOccupied")]
	ErrControlTargetOccupied = 700133,
	[OriginalName("ErrControlObjectCatching")]
	ErrControlObjectCatching = 700134,
	[OriginalName("ErrControlObjectNotCatching")]
	ErrControlObjectNotCatching = 700135,
	[OriginalName("ErrControlObjectOtherCatching")]
	ErrControlObjectOtherCatching = 700136,
	[OriginalName("ErrEntityPositionIllegal")]
	ErrEntityPositionIllegal = 700137,
	[OriginalName("ErrTreasureBoxNot")]
	ErrTreasureBoxNot = 700138,
	[OriginalName("ErrTreasureBoxNotInit")]
	ErrTreasureBoxNotInit = 700139,
	[OriginalName("ErrTreasureBoxNotConfig")]
	ErrTreasureBoxNotConfig = 700140,
	[OriginalName("ErrTreasureBoxHadReward")]
	ErrTreasureBoxHadReward = 700141,
	[OriginalName("ErrTreasureBoxNotInteraction")]
	ErrTreasureBoxNotInteraction = 700142,
	[OriginalName("ErrTreasureBoxNotDropId")]
	ErrTreasureBoxNotDropId = 700143,
	[OriginalName("ErrTreasureBoxDropErr")]
	ErrTreasureBoxDropErr = 700144,
	[OriginalName("ErrTreasureBoxNotExist")]
	ErrTreasureBoxNotExist = 700145,
	[OriginalName("ErrTreasureBoxInvalidTag")]
	ErrTreasureBoxInvalidTag = 700146,
	[OriginalName("ErrTreasureBoxHadTag")]
	ErrTreasureBoxHadTag = 700147,
	[OriginalName("ErrTreasureBoxNotTag")]
	ErrTreasureBoxNotTag = 700148,
	[OriginalName("ErrSneakGameNotOpen")]
	ErrSneakGameNotOpen = 700149,
	[OriginalName("ErrSneakFinishRepeat")]
	ErrSneakFinishRepeat = 700150,
	[OriginalName("ErrClientControlDamage")]
	ErrClientControlDamage = 700151,
	[OriginalName("ErrSceneDataSaveFail")]
	ErrSceneDataSaveFail = 700152,
	[OriginalName("NotInFbInstance")]
	NotInFbInstance = 700153,
	[OriginalName("GMErrCanNotCreateWorldInst")]
	GmerrCanNotCreateWorldInst = 700154,
	[OriginalName("GMErrPlayerAlreadyInFbInst")]
	GmerrPlayerAlreadyInFbInst = 700155,
	[OriginalName("GMErrTagetInstanceIsNotMulti")]
	GmerrTagetInstanceIsNotMulti = 700156,
	[OriginalName("GMErrPlayerNotFound")]
	GmerrPlayerNotFound = 700157,
	[OriginalName("ErrEntityFlowTooMuch")]
	ErrEntityFlowTooMuch = 700158,
	[OriginalName("GmErrIsWalkable")]
	GmErrIsWalkable = 700159,
	[OriginalName("GmErrIsNotWalkable")]
	GmErrIsNotWalkable = 700160,
	[OriginalName("GmErrNoNavmesh")]
	GmErrNoNavmesh = 700161,
	[OriginalName("ErrBigWorldInstIdNotExist")]
	ErrBigWorldInstIdNotExist = 700162,
	[OriginalName("ErrInstIdNotBigWorld")]
	ErrInstIdNotBigWorld = 700163,
	[OriginalName("ErrInInstanceNotSwitchBigWorld")]
	ErrInInstanceNotSwitchBigWorld = 700164,
	[OriginalName("ErrAlreadyInThisBigWorld")]
	ErrAlreadyInThisBigWorld = 700165,
	[OriginalName("ErrNoPermissionGetTreasureBox")]
	ErrNoPermissionGetTreasureBox = 700166,
	[OriginalName("ErrCreateBigWorldRepeat")]
	ErrCreateBigWorldRepeat = 700167,
	[OriginalName("DebugErrInstIdNotExist")]
	DebugErrInstIdNotExist = 700168,
	[OriginalName("ErrSceneAiStopped")]
	ErrSceneAiStopped = 700169,
	[OriginalName("ErrGlobalEntityConfigNotExist")]
	ErrGlobalEntityConfigNotExist = 700170,
	[OriginalName("ErrSceneFixedConfigNotExist")]
	ErrSceneFixedConfigNotExist = 700171,
	[OriginalName("ErrSceneFixedEntityNotFound")]
	ErrSceneFixedEntityNotFound = 700172,
	[OriginalName("ErrSceneGlobalEntityNotFount")]
	ErrSceneGlobalEntityNotFount = 700173,
	[OriginalName("ErrEntityNotHaveVarComponent")]
	ErrEntityNotHaveVarComponent = 700174,
	[OriginalName("ErrEntityVarNameNotExist")]
	ErrEntityVarNameNotExist = 700175,
	[OriginalName("ErrEntityVarTypeError")]
	ErrEntityVarTypeError = 700176,
	[OriginalName("ErrEntityConfigNotOffer")]
	ErrEntityConfigNotOffer = 700177,
	[OriginalName("ErrConfigTypeNotGloabl")]
	ErrConfigTypeNotGloabl = 700178,
	[OriginalName("ErrConfigTypeNotSceneFixed")]
	ErrConfigTypeNotSceneFixed = 700179,
	[OriginalName("ErrConfigTypeNotCharacter")]
	ErrConfigTypeNotCharacter = 700180,
	[OriginalName("ErrEntityPosNotOffer")]
	ErrEntityPosNotOffer = 700181,
	[OriginalName("ErrSceneCellPosNotFount")]
	ErrSceneCellPosNotFount = 700182,
	[OriginalName("ErrEntityCongigNotInSleep")]
	ErrEntityCongigNotInSleep = 700183,
	[OriginalName("ErrSummonCfgNotFound")]
	ErrSummonCfgNotFound = 700184,
	[OriginalName("ErrSummonAddEntityFail")]
	ErrSummonAddEntityFail = 700185,
	[OriginalName("ErrSummonMaxCount")]
	ErrSummonMaxCount = 700186,
	[OriginalName("ErrSummonMaxGenerations")]
	ErrSummonMaxGenerations = 700187,
	[OriginalName("ErrSummonEntityIdAlreadyExist")]
	ErrSummonEntityIdAlreadyExist = 700188,
	[OriginalName("ErrSummonerEntityType")]
	ErrSummonerEntityType = 700189,
	[OriginalName("ErrEntityStatusIsNotDead")]
	ErrEntityStatusIsNotDead = 700190,
	[OriginalName("ErrEntityNotHaveAttributeComp")]
	ErrEntityNotHaveAttributeComp = 700191,
	[OriginalName("ErrEntityDbData")]
	ErrEntityDbData = 700192,
	[OriginalName("ErrSceneFixedEntityCreated")]
	ErrSceneFixedEntityCreated = 700193,
	[OriginalName("ErrInvalidAwakeEntityContext")]
	ErrInvalidAwakeEntityContext = 700194,
	[OriginalName("ErrTriggerComponentNotExist")]
	ErrTriggerComponentNotExist = 700195,
	[OriginalName("ErrTriggerComponentMaxCount")]
	ErrTriggerComponentMaxCount = 700196,
	[OriginalName("ErrNotSelfRole")]
	ErrNotSelfRole = 700197,
	[OriginalName("ErrNoControlRights")]
	ErrNoControlRights = 700198,
	[OriginalName("ErrEntityHaveNotEntityOwner")]
	ErrEntityHaveNotEntityOwner = 700199,
	[OriginalName("ErrEntityOwnerNotMatch")]
	ErrEntityOwnerNotMatch = 700200,
	[OriginalName("ErrCreateSceneFixedEntitiesEmpty")]
	ErrCreateSceneFixedEntitiesEmpty = 700201,
	[OriginalName("ErrInteractComponentNotExist")]
	ErrInteractComponentNotExist = 700202,
	[OriginalName("ErrInteractOptionIndexInvalid")]
	ErrInteractOptionIndexInvalid = 700203,
	[OriginalName("ErrOnlineInteractNoPermission")]
	ErrOnlineInteractNoPermission = 700204,
	[OriginalName("ErrOnlineInteractNotOpen")]
	ErrOnlineInteractNotOpen = 700205,
	[OriginalName("ErrAwakeEntityNoPermission")]
	ErrAwakeEntityNoPermission = 700206,
	[OriginalName("ErrCannotUseSkillStatus")]
	ErrCannotUseSkillStatus = 700207,
	[OriginalName("ErrInteractOptionGuidInvalid")]
	ErrInteractOptionGuidInvalid = 700208,
	[OriginalName("ErrAddInteractOptionFail")]
	ErrAddInteractOptionFail = 700209,
	[OriginalName("ErrRemoveInteractOptionFail")]
	ErrRemoveInteractOptionFail = 700210,
	[OriginalName("ErrInteractOptionOwnerNotFound")]
	ErrInteractOptionOwnerNotFound = 700211,
	[OriginalName("ErrSummonPlayerId")]
	ErrSummonPlayerId = 700212,
	[OriginalName("ErrSummonTemplateCfgNotFound")]
	ErrSummonTemplateCfgNotFound = 700213,
	[OriginalName("ErrAttributeComponent")]
	ErrAttributeComponent = 700214,
	[OriginalName("ErrAnimFsmComponent")]
	ErrAnimFsmComponent = 700215,
	[OriginalName("ErrStateComponent")]
	ErrStateComponent = 700216,
	[OriginalName("ErrBattleComponent")]
	ErrBattleComponent = 700217,
	[OriginalName("ErrPartComponent")]
	ErrPartComponent = 700218,
	[OriginalName("ErrAiControlComponent")]
	ErrAiControlComponent = 700219,
	[OriginalName("ErrSummonsComponent")]
	ErrSummonsComponent = 700220,
	[OriginalName("ErrAiBlackboardComponent")]
	ErrAiBlackboardComponent = 700221,
	[OriginalName("ErrSetVarInvalidContext")]
	ErrSetVarInvalidContext = 700222,
	[OriginalName("ErrSetVarInvalidVarRefPb")]
	ErrSetVarInvalidVarRefPb = 700223,
	[OriginalName("ErrSetVarGetRightVarDefineFail")]
	ErrSetVarGetRightVarDefineFail = 700224,
	[OriginalName("ErrSetVarSetLeftVarDefineFail")]
	ErrSetVarSetLeftVarDefineFail = 700225,
	[OriginalName("ErrCalcVarInvalidContext")]
	ErrCalcVarInvalidContext = 700226,
	[OriginalName("ErrCalcVarInvalidVarRef")]
	ErrCalcVarInvalidVarRef = 700227,
	[OriginalName("ErrCalcVarGetVarDefineFail")]
	ErrCalcVarGetVarDefineFail = 700228,
	[OriginalName("ErrCalcVarInvalidVarType")]
	ErrCalcVarInvalidVarType = 700229,
	[OriginalName("ErrCalcVarInvalidOp")]
	ErrCalcVarInvalidOp = 700230,
	[OriginalName("ErrCalcVarSetResultFail")]
	ErrCalcVarSetResultFail = 700231,
	[OriginalName("ErrActionEntityNoExist")]
	ErrActionEntityNoExist = 700232,
	[OriginalName("ErrActionNoInteractConfig")]
	ErrActionNoInteractConfig = 700233,
	[OriginalName("ErrActionIdNoExist")]
	ErrActionIdNoExist = 700234,
	[OriginalName("ErrActionBtObjNoExist")]
	ErrActionBtObjNoExist = 700235,
	[OriginalName("ErrActionNodeNoExist")]
	ErrActionNodeNoExist = 700236,
	[OriginalName("ErrActionNoChildQuest")]
	ErrActionNoChildQuest = 700237,
	[OriginalName("ErrActionParams")]
	ErrActionParams = 700238,
	[OriginalName("ErrActionNotEntityContext")]
	ErrActionNotEntityContext = 700239,
	[OriginalName("ErrActionExecutorNotFind")]
	ErrActionExecutorNotFind = 700240,
	[OriginalName("ErrActionSessionNotFind")]
	ErrActionSessionNotFind = 700241,
	[OriginalName("ErrActionCreateSessionIdFail")]
	ErrActionCreateSessionIdFail = 700242,
	[OriginalName("ErrActionPathConvertFail")]
	ErrActionPathConvertFail = 700243,
	[OriginalName("ErrActionConfigNotFind")]
	ErrActionConfigNotFind = 700244,
	[OriginalName("ErrActionHaveNotHandler")]
	ErrActionHaveNotHandler = 700245,
	[OriginalName("ErrActionInternalError")]
	ErrActionInternalError = 700246,
	[OriginalName("ErrActionInvalidIndex")]
	ErrActionInvalidIndex = 700247,
	[OriginalName("ErrActionIsNotServer")]
	ErrActionIsNotServer = 700248,
	[OriginalName("ErrActionRemainActionNotFinish")]
	ErrActionRemainActionNotFinish = 700249,
	[OriginalName("ErrActionExecutorIsNotBlackbard")]
	ErrActionExecutorIsNotBlackbard = 700250,
	[OriginalName("ErrContinuityActionNotFinish")]
	ErrContinuityActionNotFinish = 700251,
	[OriginalName("ErrActionIsNotContinuity")]
	ErrActionIsNotContinuity = 700252,
	[OriginalName("ErrResetLocationEntityNotExist")]
	ErrResetLocationEntityNotExist = 700253,
	[OriginalName("ErrEntityPosAbnormalNotExists")]
	ErrEntityPosAbnormalNotExists = 700254,
	[OriginalName("ErrGmRemoveEntityNotExists")]
	ErrGmRemoveEntityNotExists = 700255,
	[OriginalName("ErrDrownEntityNotExists")]
	ErrDrownEntityNotExists = 700256,
	[OriginalName("ErrTargetGearNotExists")]
	ErrTargetGearNotExists = 700257,
	[OriginalName("ErrOutofBattleEntityNotExists")]
	ErrOutofBattleEntityNotExists = 700258,
	[OriginalName("ErrOrderAddBuffEntityNotExists")]
	ErrOrderAddBuffEntityNotExists = 700259,
	[OriginalName("ErrOrderRemoveBuffEntityNotExists")]
	ErrOrderRemoveBuffEntityNotExists = 700260,
	[OriginalName("ErrActivateBuffEntityNotExists")]
	ErrActivateBuffEntityNotExists = 700261,
	[OriginalName("ErrToughCalcExtraRatioChangeEntityNotExists")]
	ErrToughCalcExtraRatioChangeEntityNotExists = 700262,
	[OriginalName("ErrAdsorbEntityNotExist")]
	ErrAdsorbEntityNotExist = 700263,
	[OriginalName("ErrAdsorbCondNotMeet")]
	ErrAdsorbCondNotMeet = 700264,
	[OriginalName("ErrTimelineTrackMultiGameForbid")]
	ErrTimelineTrackMultiGameForbid = 700265,
	[OriginalName("ErrTimelineTraceEntityNotExists")]
	ErrTimelineTraceEntityNotExists = 700266,
	[OriginalName("ErrTimelineTraceComponentNotExists")]
	ErrTimelineTraceComponentNotExists = 700267,
	[OriginalName("ErrTimelineTraceGroupIndex")]
	ErrTimelineTraceGroupIndex = 700268,
	[OriginalName("ErrTimelineTraceFinish")]
	ErrTimelineTraceFinish = 700269,
	[OriginalName("ErrTimelineTraceCondition")]
	ErrTimelineTraceCondition = 700270,
	[OriginalName("ErrTimelineTraceTargetEmpty")]
	ErrTimelineTraceTargetEmpty = 700271,
	[OriginalName("ErrTimelineTraceControl")]
	ErrTimelineTraceControl = 700272,
	[OriginalName("ErrTimelineTraceFinishCondition")]
	ErrTimelineTraceFinishCondition = 700273,
	[OriginalName("ErrTimelineTraceNotInControl")]
	ErrTimelineTraceNotInControl = 700274,
	[OriginalName("ErrForbidEnterInstance")]
	ErrForbidEnterInstance = 700275,
	[OriginalName("ErrForbitEnterBigWorld")]
	ErrForbitEnterBigWorld = 700276,
	[OriginalName("ErrPrefabIncIdExist")]
	ErrPrefabIncIdExist = 700277,
	[OriginalName("ErrPrefabIdExist")]
	ErrPrefabIdExist = 700278,
	[OriginalName("ErrPrefabNumberIsZero")]
	ErrPrefabNumberIsZero = 700279,
	[OriginalName("ErrPrefabEntityIsExist")]
	ErrPrefabEntityIsExist = 700280,
	[OriginalName("ErrPrefabTreasureBox")]
	ErrPrefabTreasureBox = 700281,
	[OriginalName("ErrPrefabActionCreate")]
	ErrPrefabActionCreate = 700282,
	[OriginalName("ErrPrefabVarNoExist")]
	ErrPrefabVarNoExist = 700283,
	[OriginalName("ErrClientOnlyEntityCantCreate")]
	ErrClientOnlyEntityCantCreate = 700284,
	[OriginalName("ErrTimelineTraceActionRun")]
	ErrTimelineTraceActionRun = 700285,
	[OriginalName("ErrGmActivateTeleportSceneNotExist")]
	ErrGmActivateTeleportSceneNotExist = 700286,
	[OriginalName("ErrGmCreateInstSceneHasExist")]
	ErrGmCreateInstSceneHasExist = 700287,
	[OriginalName("ErrVfxNpcNotExist")]
	ErrVfxNpcNotExist = 700288,
	[OriginalName("ErrVfxNpcIsNotVfxNpc")]
	ErrVfxNpcIsNotVfxNpc = 700289,
	[OriginalName("ErrBlackboardLimit")]
	ErrBlackboardLimit = 700290,
	[OriginalName("ErrBlackboardArrayLimit")]
	ErrBlackboardArrayLimit = 700291,
	[OriginalName("ErrBlackboardStringLimit")]
	ErrBlackboardStringLimit = 700292,
	[OriginalName("ErrReconnectGWGetGatePlayerFailed")]
	ErrReconnectGwgetGatePlayerFailed = 800000,
	[OriginalName("ErrGWReconnectGWInvalidPlayerState")]
	ErrGwreconnectGwinvalidPlayerState = 800001,
	[OriginalName("ErrGWReconnectGWVerifyTokenFailed")]
	ErrGwreconnectGwverifyTokenFailed = 800002,
	[OriginalName("ErrGWReconnectGWBackOnlineAsyncFailed")]
	ErrGwreconnectGwbackOnlineAsyncFailed = 800003,
	[OriginalName("ErrGWReconnectGWBackOnlineAsyncException")]
	ErrGwreconnectGwbackOnlineAsyncException = 800004,
	[OriginalName("ErrReconnectGwclientLatestSeqNoNotHit")]
	ErrReconnectGwclientLatestSeqNoNotHit = 800005,
	[OriginalName("ErrGWReconnectConfirmGetPlayerFailed")]
	ErrGwreconnectConfirmGetPlayerFailed = 800006,
	[OriginalName("ErrAttrChangeHandleInvalidClientAction")]
	ErrAttrChangeHandleInvalidClientAction = 800007,
	[OriginalName("ErrThrowDamageReqGetStateComponentFailed")]
	ErrThrowDamageReqGetStateComponentFailed = 800008,
	[OriginalName("ErrThrowDamageReqEntityIsAlreadyDead")]
	ErrThrowDamageReqEntityIsAlreadyDead = 800009,
	[OriginalName("ErrAnimalDieRequestForceSetDieError")]
	ErrAnimalDieRequestForceSetDieError = 800010,
	[OriginalName("ErrCollectEntityForceSetEntityDieError")]
	ErrCollectEntityForceSetEntityDieError = 800011,
	[OriginalName("ErrMonsterBoomForceSetDieError")]
	ErrMonsterBoomForceSetDieError = 800012,
	[OriginalName("ErrAttrChangeReqReplaceAttrListFailed")]
	ErrAttrChangeReqReplaceAttrListFailed = 800013,
	[OriginalName("ErrReconnectInvalidOperation")]
	ErrReconnectInvalidOperation = 800014,
	[OriginalName("ErrReconnectGwNodeTainted")]
	ErrReconnectGwNodeTainted = 800015,
	[OriginalName("ErrFavorRoleNotFound")]
	ErrFavorRoleNotFound = 900000,
	[OriginalName("ErrFavorConfNotFound")]
	ErrFavorConfNotFound = 900001,
	[OriginalName("ErrFavorQuestNotFound")]
	ErrFavorQuestNotFound = 900002,
	[OriginalName("ErrFavorLevelRewardLimit")]
	ErrFavorLevelRewardLimit = 900003,
	[OriginalName("ErrFavorQuestAcceptLimit")]
	ErrFavorQuestAcceptLimit = 900004,
	[OriginalName("ErrFavorItemLocked")]
	ErrFavorItemLocked = 900005,
	[OriginalName("ErrFavorItemHasUnLocked")]
	ErrFavorItemHasUnLocked = 900006,
	[OriginalName("ErrElevatorEntityNotExit")]
	ErrElevatorEntityNotExit = 900007,
	[OriginalName("ErrElevatorConfigNotExit")]
	ErrElevatorConfigNotExit = 900008,
	[OriginalName("ErrElevatorLocked")]
	ErrElevatorLocked = 900009,
	[OriginalName("ErrElevatorIsNotReverse")]
	ErrElevatorIsNotReverse = 900010,
	[OriginalName("ErrElevatorIsNotForward")]
	ErrElevatorIsNotForward = 900011,
	[OriginalName("ErrElevatorIsNotStart")]
	ErrElevatorIsNotStart = 900012,
	[OriginalName("ErrElevatorIsNotEnd")]
	ErrElevatorIsNotEnd = 900013,
	[OriginalName("ErrElevatorFloorError")]
	ErrElevatorFloorError = 900014,
	[OriginalName("ErrHostRefuse")]
	ErrHostRefuse = 900015,
	[OriginalName("ErrHostOffline")]
	ErrHostOffline = 900016,
	[OriginalName("ErrHostHasOnline")]
	ErrHostHasOnline = 900017,
	[OriginalName("ErrHostPlayerMax")]
	ErrHostPlayerMax = 900018,
	[OriginalName("ErrHostRefuseStrangers")]
	ErrHostRefuseStrangers = 900019,
	[OriginalName("ErrHostForbidJoin")]
	ErrHostForbidJoin = 900020,
	[OriginalName("ErrHostTemporarilyForbidJoin")]
	ErrHostTemporarilyForbidJoin = 900021,
	[OriginalName("ErrSlaveInBlockList")]
	ErrSlaveInBlockList = 900022,
	[OriginalName("ErrExceedJoinLevelDiff")]
	ErrExceedJoinLevelDiff = 900023,
	[OriginalName("ErrHostNotOpenOnlineFunc")]
	ErrHostNotOpenOnlineFunc = 900024,
	[OriginalName("ErrHostInOtherPlayer")]
	ErrHostInOtherPlayer = 900025,
	[OriginalName("ErrHostInForbidOnlineQuest")]
	ErrHostInForbidOnlineQuest = 900026,
	[OriginalName("ErrSlaveHasOnline")]
	ErrSlaveHasOnline = 900027,
	[OriginalName("ErrSlaveInForbidOnlineQuest")]
	ErrSlaveInForbidOnlineQuest = 900028,
	[OriginalName("ErrSlaveNotOpenOnlineFunc")]
	ErrSlaveNotOpenOnlineFunc = 900029,
	[OriginalName("ErrSlaveApplyRepeated")]
	ErrSlaveApplyRepeated = 900030,
	[OriginalName("ErrSlaveTryApplySelf")]
	ErrSlaveTryApplySelf = 900031,
	[OriginalName("ErrLobbyTryQuerySelf")]
	ErrLobbyTryQuerySelf = 900032,
	[OriginalName("ErrSlaveRequestExpired")]
	ErrSlaveRequestExpired = 900033,
	[OriginalName("ErrEnterringOtherScene")]
	ErrEnterringOtherScene = 900034,
	[OriginalName("ErrWaitingOtherJoin")]
	ErrWaitingOtherJoin = 900035,
	[OriginalName("ErrWaitListFull")]
	ErrWaitListFull = 900036,
	[OriginalName("ErrAlreayInWaitEnterList")]
	ErrAlreayInWaitEnterList = 900037,
	[OriginalName("ErrHostNotInBigWorld")]
	ErrHostNotInBigWorld = 900038,
	[OriginalName("ErrPlayerNotInBigWorld")]
	ErrPlayerNotInBigWorld = 900039,
	[OriginalName("ErrPlayerNotInWaitList")]
	ErrPlayerNotInWaitList = 900040,
	[OriginalName("ErrForbidOperaInMatching")]
	ErrForbidOperaInMatching = 900041,
	[OriginalName("ErrLobbyNotFoundPlayer")]
	ErrLobbyNotFoundPlayer = 900042,
	[OriginalName("ErrRoleTrailCannotOnline")]
	ErrRoleTrailCannotOnline = 900043,
	[OriginalName("ErrHostRoleTrail")]
	ErrHostRoleTrail = 900044,
	[OriginalName("ErrInMatchingCanNotJoinOther")]
	ErrInMatchingCanNotJoinOther = 900045,
	[OriginalName("ErrInMatchCanNotBeApply")]
	ErrInMatchCanNotBeApply = 900046,
	[OriginalName("ErrInMatchCanNotAcceptApply")]
	ErrInMatchCanNotAcceptApply = 900047,
	[OriginalName("ErrSlaveInFlow")]
	ErrSlaveInFlow = 900048,
	[OriginalName("ErrHostInFlow")]
	ErrHostInFlow = 900049,
	[OriginalName("ErrAchievementNotClinet")]
	ErrAchievementNotClinet = 900050,
	[OriginalName("ErrTriggerConditionNotMet")]
	ErrTriggerConditionNotMet = 900051,
	[OriginalName("ErrNpcTraceNotConf")]
	ErrNpcTraceNotConf = 900052,
	[OriginalName("ErrBuffProducerConfNotFound")]
	ErrBuffProducerConfNotFound = 900053,
	[OriginalName("ErrBuffProducerHasDone")]
	ErrBuffProducerHasDone = 900054,
	[OriginalName("ErrBuffConsumerConfNotFound")]
	ErrBuffConsumerConfNotFound = 900055,
	[OriginalName("ErrBuffConsumerBuffNotFound")]
	ErrBuffConsumerBuffNotFound = 900056,
	[OriginalName("ErrBuffConsumerEntityNotFound")]
	ErrBuffConsumerEntityNotFound = 900057,
	[OriginalName("ErrItemPosInvaild")]
	ErrItemPosInvaild = 900058,
	[OriginalName("ErrItemIdInvaild")]
	ErrItemIdInvaild = 900059,
	[OriginalName("ErrRouletteFuncIdInvaild")]
	ErrRouletteFuncIdInvaild = 900060,
	[OriginalName("ErrStateIsRunning")]
	ErrStateIsRunning = 900061,
	[OriginalName("ErrSceneEntityNotFind")]
	ErrSceneEntityNotFind = 900062,
	[OriginalName("ErrActionPlayersIsEmpty")]
	ErrActionPlayersIsEmpty = 900063,
	[OriginalName("ErrFireBulletNoLauncher")]
	ErrFireBulletNoLauncher = 900064,
	[OriginalName("ErrFireBulletNoTarget")]
	ErrFireBulletNoTarget = 900065,
	[OriginalName("ErrTurntableConfigNotFound")]
	ErrTurntableConfigNotFound = 900066,
	[OriginalName("ErrTurntableActivityNotOpen")]
	ErrTurntableActivityNotOpen = 900067,
	[OriginalName("ErrTurntableActivityIsFinish")]
	ErrTurntableActivityIsFinish = 900068,
	[OriginalName("ErrTurntableActivityQuestNotFinish")]
	ErrTurntableActivityQuestNotFinish = 900069,
	[OriginalName("ErrTurntableActivityRoundConfigNotFound")]
	ErrTurntableActivityRoundConfigNotFound = 900070,
	[OriginalName("ErrEnrichmentAreaIsEmpty")]
	ErrEnrichmentAreaIsEmpty = 900071,
	[OriginalName("ErrEnrichmentAreaNotFind")]
	ErrEnrichmentAreaNotFind = 900072,
	[OriginalName("ErrEnrichmentAreaInCD")]
	ErrEnrichmentAreaInCd = 900073,
	[OriginalName("ErrEnrichmentAreaInFog")]
	ErrEnrichmentAreaInFog = 900074,
	[OriginalName("ErrEntityWalkingPoint")]
	ErrEntityWalkingPoint = 900075,
	[OriginalName("ErrServerConfigReload")]
	ErrServerConfigReload = 900076,
	[OriginalName("ErrAreaCheckFailed")]
	ErrAreaCheckFailed = 900077,
	[OriginalName("ErrHostSceneBlockSplitFail")]
	ErrHostSceneBlockSplitFail = 900078,
	[OriginalName("ErrSlaveSceneBlockSplitFail")]
	ErrSlaveSceneBlockSplitFail = 900079,
	[OriginalName("ErrHookLockBatchCollectMaxCount")]
	ErrHookLockBatchCollectMaxCount = 900080,
	[OriginalName("ErrHookLockBatchCollectFail")]
	ErrHookLockBatchCollectFail = 900081,
	[OriginalName("ErrEntityPackIdErr")]
	ErrEntityPackIdErr = 900082,
	[OriginalName("ErrEntityInQuickHackSkill")]
	ErrEntityInQuickHackSkill = 900083,
	[OriginalName("ErrEntityQuickHackSkillNoAction")]
	ErrEntityQuickHackSkillNoAction = 900084,
	[OriginalName("ErrVehicleInPhantomFormation")]
	ErrVehicleInPhantomFormation = 900085,
	[OriginalName("ErrGiantSystemNotOpen")]
	ErrGiantSystemNotOpen = 900086,
	[OriginalName("ErrGiantEcoIsLock")]
	ErrGiantEcoIsLock = 900087,
	[OriginalName("ErrGiantItemInvaild")]
	ErrGiantItemInvaild = 900088,
	[OriginalName("ErrGiantItemNotEnough")]
	ErrGiantItemNotEnough = 900089,
	[OriginalName("ErrGiantItemNotMatch")]
	ErrGiantItemNotMatch = 900090,
	[OriginalName("ErrGiantMaxLevel")]
	ErrGiantMaxLevel = 900091,
	[OriginalName("ErrGiantMaxLevelDropLimit")]
	ErrGiantMaxLevelDropLimit = 900092,
	[OriginalName("ErrGiantNotMaxLevel")]
	ErrGiantNotMaxLevel = 900093,
	[OriginalName("ErrGiantActivityReward")]
	ErrGiantActivityReward = 900094,
	[OriginalName("ErrGiantActivityNodeNotActive")]
	ErrGiantActivityNodeNotActive = 900095,
	[OriginalName("ErrLoopTeleportVolumeConfig")]
	ErrLoopTeleportVolumeConfig = 900096,
	[OriginalName("ErrLoopTeleportVolumeCondition")]
	ErrLoopTeleportVolumeCondition = 900097,
	[OriginalName("ErrSeasonCfgNotFound")]
	ErrSeasonCfgNotFound = 900098,
	[OriginalName("ErrSeasonNotInArea")]
	ErrSeasonNotInArea = 900099,
	[OriginalName("ErrSeasonIsLocked")]
	ErrSeasonIsLocked = 900100,
	[OriginalName("ErrSeasonAreaLocked")]
	ErrSeasonAreaLocked = 900101,
	[OriginalName("ErrNoAuthorizationItemConfig")]
	ErrNoAuthorizationItemConfig = 900105,
	[OriginalName("ErrCollectiblesDetectionMaxCount")]
	ErrCollectiblesDetectionMaxCount = 900102,
	[OriginalName("ErrBuffItemConfig")]
	ErrBuffItemConfig = 1000000,
	[OriginalName("ErrBuffItemNotShare")]
	ErrBuffItemNotShare = 1000001,
	[OriginalName("ErrBuffItemShareRoleId")]
	ErrBuffItemShareRoleId = 1000002,
	[OriginalName("ErrBuffItemRoleIdNotExist")]
	ErrBuffItemRoleIdNotExist = 1000003,
	[OriginalName("ErrBuffItemNotEnough")]
	ErrBuffItemNotEnough = 1000004,
	[OriginalName("ErrBuffItemMultiUse")]
	ErrBuffItemMultiUse = 1000005,
	[OriginalName("ErrBuffItemCdLimit")]
	ErrBuffItemCdLimit = 1000006,
	[OriginalName("ErrBuffItemNumZero")]
	ErrBuffItemNumZero = 1000007,
	[OriginalName("ErrBuffItemNotPlayer")]
	ErrBuffItemNotPlayer = 1000008,
	[OriginalName("ErrSceneItemNotExit")]
	ErrSceneItemNotExit = 1000009,
	[OriginalName("ErrSceneItemType")]
	ErrSceneItemType = 1000010,
	[OriginalName("ErrSceneItemOperate")]
	ErrSceneItemOperate = 1000011,
	[OriginalName("ErrSceneItemState")]
	ErrSceneItemState = 1000012,
	[OriginalName("ErrStateEntityNoExit")]
	ErrStateEntityNoExit = 1000013,
	[OriginalName("ErrStateEntityNotTagComp")]
	ErrStateEntityNotTagComp = 1000014,
	[OriginalName("ErrStateEntityTypeNotExit")]
	ErrStateEntityTypeNotExit = 1000015,
	[OriginalName("ErrStateEntityStateNotExit")]
	ErrStateEntityStateNotExit = 1000016,
	[OriginalName("ErrStateEntityNotConfig")]
	ErrStateEntityNotConfig = 1000017,
	[OriginalName("ErrStateEntityStateType")]
	ErrStateEntityStateType = 1000018,
	[OriginalName("ErrStateEntityStateNoChange")]
	ErrStateEntityStateNoChange = 1000019,
	[OriginalName("ErrStateEntitySilent")]
	ErrStateEntitySilent = 1000020,
	[OriginalName("ErrStateEntityComplete")]
	ErrStateEntityComplete = 1000021,
	[OriginalName("ErrStateEntityLock")]
	ErrStateEntityLock = 1000022,
	[OriginalName("ErrStateEntityNotBorn")]
	ErrStateEntityNotBorn = 1000023,
	[OriginalName("ErrStateNameNoExit")]
	ErrStateNameNoExit = 1000024,
	[OriginalName("ErrStateInBorn")]
	ErrStateInBorn = 1000025,
	[OriginalName("ErrStateCondition")]
	ErrStateCondition = 1000026,
	[OriginalName("ErrStateNotOwner")]
	ErrStateNotOwner = 1000027,
	[OriginalName("ErrChangeSelfStateObjNotEntity")]
	ErrChangeSelfStateObjNotEntity = 1000028,
	[OriginalName("ErrFoundationNotExists")]
	ErrFoundationNotExists = 1000029,
	[OriginalName("ErrTeleControlNotExists")]
	ErrTeleControlNotExists = 1000030,
	[OriginalName("ErrFoundationNotComponent")]
	ErrFoundationNotComponent = 1000031,
	[OriginalName("ErrFoundationActived")]
	ErrFoundationActived = 1000032,
	[OriginalName("ErrFoundationUnActived")]
	ErrFoundationUnActived = 1000033,
	[OriginalName("ErrFoundationNotMatch")]
	ErrFoundationNotMatch = 1000034,
	[OriginalName("ErrFoundationNotInRange")]
	ErrFoundationNotInRange = 1000035,
	[OriginalName("ErrFoundationNotStateId")]
	ErrFoundationNotStateId = 1000036,
	[OriginalName("ErrGravityGearNotExists")]
	ErrGravityGearNotExists = 1000037,
	[OriginalName("ErrGravityGearNotConfig")]
	ErrGravityGearNotConfig = 1000038,
	[OriginalName("ErrGravityGearForbidReset")]
	ErrGravityGearForbidReset = 1000039,
	[OriginalName("ErrFollowTrackEntityNoExist")]
	ErrFollowTrackEntityNoExist = 1000040,
	[OriginalName("ErrFollowTrackNotComp")]
	ErrFollowTrackNotComp = 1000041,
	[OriginalName("ErrFollowTrackNotFoundationId")]
	ErrFollowTrackNotFoundationId = 1000042,
	[OriginalName("ErrFollowTrackNotFoundation")]
	ErrFollowTrackNotFoundation = 1000043,
	[OriginalName("ErrFollowTrackActiveed")]
	ErrFollowTrackActiveed = 1000044,
	[OriginalName("ErrThrowPlayerNotExit")]
	ErrThrowPlayerNotExit = 1000045,
	[OriginalName("ErrAnimalEntityNotExist")]
	ErrAnimalEntityNotExist = 1000046,
	[OriginalName("ErrNotAnimalEntity")]
	ErrNotAnimalEntity = 1000047,
	[OriginalName("ErrSneakBtObjNotExist")]
	ErrSneakBtObjNotExist = 1000048,
	[OriginalName("ErrSneakNodeIdNotExist")]
	ErrSneakNodeIdNotExist = 1000049,
	[OriginalName("ErrSneakNotFailedNode")]
	ErrSneakNotFailedNode = 1000050,
	[OriginalName("ErrSneakNotTime")]
	ErrSneakNotTime = 1000051,
	[OriginalName("ErrSneakTime")]
	ErrSneakTime = 1000052,
	[OriginalName("ErrInSneak")]
	ErrInSneak = 1000053,
	[OriginalName("ErrNotInSneak")]
	ErrNotInSneak = 1000054,
	[OriginalName("ErrBeControlledEntityNotExist")]
	ErrBeControlledEntityNotExist = 1000055,
	[OriginalName("ErrNotBeControlledEntity")]
	ErrNotBeControlledEntity = 1000056,
	[OriginalName("ErrNotBeControlledPlayer")]
	ErrNotBeControlledPlayer = 1000057,
	[OriginalName("ErrNotBeControlledNotPlayer")]
	ErrNotBeControlledNotPlayer = 1000058,
	[OriginalName("ErrBeControlledShowEntityNotExist")]
	ErrBeControlledShowEntityNotExist = 1000059,
	[OriginalName("ErrNotBeControlledShowEntity")]
	ErrNotBeControlledShowEntity = 1000060,
	[OriginalName("ErrNotBeControlledShowPlayer")]
	ErrNotBeControlledShowPlayer = 1000061,
	[OriginalName("ErrBeControlledShowNoChange")]
	ErrBeControlledShowNoChange = 1000062,
	[OriginalName("ErrGravityGearCondition")]
	ErrGravityGearCondition = 1000063,
	[OriginalName("ErrChairEntityNoExist")]
	ErrChairEntityNoExist = 1000064,
	[OriginalName("ErrChairSitDownErr")]
	ErrChairSitDownErr = 1000065,
	[OriginalName("ErrChairEntity")]
	ErrChairEntity = 1000066,
	[OriginalName("ErrPlayerAlreadySit")]
	ErrPlayerAlreadySit = 1000067,
	[OriginalName("ErrChairNotStateConfig")]
	ErrChairNotStateConfig = 1000068,
	[OriginalName("ErrSneakBtObjIncId")]
	ErrSneakBtObjIncId = 1000069,
	[OriginalName("ErrTimelineMove")]
	ErrTimelineMove = 1000070,
	[OriginalName("ErrBeControlledConfig")]
	ErrBeControlledConfig = 1000071,
	[OriginalName("ErrBeControlledThrow")]
	ErrBeControlledThrow = 1000072,
	[OriginalName("ErrBeControlledTimeNull")]
	ErrBeControlledTimeNull = 1000073,
	[OriginalName("ErrTriggerEnterActionEffective")]
	ErrTriggerEnterActionEffective = 1000074,
	[OriginalName("ErrTriggerLeaveActionEffective")]
	ErrTriggerLeaveActionEffective = 1000075,
	[OriginalName("ErrTriggerLastActionStateError")]
	ErrTriggerLastActionStateError = 1000076,
	[OriginalName("GuideGroupInfoIsNull")]
	GuideGroupInfoIsNull = 1100000,
	[OriginalName("GuideStateError")]
	GuideStateError = 1100001,
	[OriginalName("GuideConfigNotFind")]
	GuideConfigNotFind = 1100002,
	[OriginalName("GuideNoEnough")]
	GuideNoEnough = 1100003,
	[OriginalName("GuideIsFinish")]
	GuideIsFinish = 1100004,
	[OriginalName("GuidePerIsNotFinish")]
	GuidePerIsNotFinish = 1100005,
	[OriginalName("GuideNoCondition")]
	GuideNoCondition = 1100006,
	[OriginalName("GuideNoCurGroup")]
	GuideNoCurGroup = 1100007,
	[OriginalName("GuideIsServerMonitor")]
	GuideIsServerMonitor = 1100008,
	[OriginalName("GuideNoPending")]
	GuideNoPending = 1100009,
	[OriginalName("GuideStepRepeat")]
	GuideStepRepeat = 1100010,
	[OriginalName("GuideGroupNoClient")]
	GuideGroupNoClient = 1100011,
	[OriginalName("GuideGroupDoing")]
	GuideGroupDoing = 1100012,
	[OriginalName("GuideGroupIsNotRepeat")]
	GuideGroupIsNotRepeat = 1100013,
	[OriginalName("GuideTutorialConfigNotFind")]
	GuideTutorialConfigNotFind = 1100014,
	[OriginalName("GuideTutorialIsUnlock")]
	GuideTutorialIsUnlock = 1100015,
	[OriginalName("GuideTutorialNotUnlock")]
	GuideTutorialNotUnlock = 1100016,
	[OriginalName("GuideTutorialIsReceive")]
	GuideTutorialIsReceive = 1100017,
	[OriginalName("GuideTutorialAwardConfigNotFind")]
	GuideTutorialAwardConfigNotFind = 1100018,
	[OriginalName("GuideTutorialAwardError")]
	GuideTutorialAwardError = 1100019,
	[OriginalName("GuideGroupIdNoMatch")]
	GuideGroupIdNoMatch = 1100020,
	[OriginalName("ErrRequestTypeNotExist")]
	ErrRequestTypeNotExist = 1100021,
	[OriginalName("ErrIllustratedEntryLock")]
	ErrIllustratedEntryLock = 1100022,
	[OriginalName("ErrIllustratedEntryBanUnlock")]
	ErrIllustratedEntryBanUnlock = 1100023,
	[OriginalName("ErrRequestTypeMax")]
	ErrRequestTypeMax = 1100024,
	[OriginalName("AchievementEntryNotExist")]
	AchievementEntryNotExist = 1100025,
	[OriginalName("AchievementEntryNotFinish")]
	AchievementEntryNotFinish = 1100026,
	[OriginalName("AchievementEntryIsReceive")]
	AchievementEntryIsReceive = 1100027,
	[OriginalName("AchievementEntryNoConfig")]
	AchievementEntryNoConfig = 1100028,
	[OriginalName("AchievementEntryNotOpen")]
	AchievementEntryNotOpen = 1100029,
	[OriginalName("AchievementGroupEntryNotExist")]
	AchievementGroupEntryNotExist = 1100030,
	[OriginalName("AchievementGroupEntryNotFinish")]
	AchievementGroupEntryNotFinish = 1100031,
	[OriginalName("AchievementGroupEntryIsReceive")]
	AchievementGroupEntryIsReceive = 1100032,
	[OriginalName("AchievementGroupEntryNoConfig")]
	AchievementGroupEntryNoConfig = 1100033,
	[OriginalName("AchievementGroupEntryNotOpen")]
	AchievementGroupEntryNotOpen = 1100034,
	[OriginalName("SilentAreaNotConfig")]
	SilentAreaNotConfig = 1100035,
	[OriginalName("SilentAreaNotUnlock")]
	SilentAreaNotUnlock = 1100036,
	[OriginalName("SilentAreaNotFinish")]
	SilentAreaNotFinish = 1100037,
	[OriginalName("SilentAreaReceive")]
	SilentAreaReceive = 1100038,
	[OriginalName("AchievementEntryIsFinish")]
	AchievementEntryIsFinish = 1100039,
	[OriginalName("AchievementEntryNeedCondition")]
	AchievementEntryNeedCondition = 1100040,
	[OriginalName("AchievementSceneNotFind")]
	AchievementSceneNotFind = 1100041,
	[OriginalName("BirthdayIsSetting")]
	BirthdayIsSetting = 1100042,
	[OriginalName("BirthdayInValid")]
	BirthdayInValid = 1100043,
	[OriginalName("RoleShowListMaxCount")]
	RoleShowListMaxCount = 1100044,
	[OriginalName("RoleShowListHasRepeatId")]
	RoleShowListHasRepeatId = 1100045,
	[OriginalName("RoleShowListHasInValidId")]
	RoleShowListHasInValidId = 1100046,
	[OriginalName("CardShowListMaxCount")]
	CardShowListMaxCount = 1100047,
	[OriginalName("CardShowListHasRepeatId")]
	CardShowListHasRepeatId = 1100048,
	[OriginalName("CardShowListHasInValidId")]
	CardShowListHasInValidId = 1100049,
	[OriginalName("CardRepeatSet")]
	CardRepeatSet = 1100050,
	[OriginalName("CardIsInValidId")]
	CardIsInValidId = 1100051,
	[OriginalName("CardIsRead")]
	CardIsRead = 1100052,
	[OriginalName("RoleShowListEmpty")]
	RoleShowListEmpty = 1100053,
	[OriginalName("SettingNotFind")]
	SettingNotFind = 1100054,
	[OriginalName("RogueRoadConfigNotFind")]
	RogueRoadConfigNotFind = 1100055,
	[OriginalName("RollRogueRoomError")]
	RollRogueRoomError = 1100056,
	[OriginalName("RollRogueBuffError")]
	RollRogueBuffError = 1100057,
	[OriginalName("GetRogueRoomIdsError")]
	GetRogueRoomIdsError = 1100058,
	[OriginalName("GetRoguePortalEntityNotFind")]
	GetRoguePortalEntityNotFind = 1100059,
	[OriginalName("GetRoguePortalLocationNotFind")]
	GetRoguePortalLocationNotFind = 1100060,
	[OriginalName("HttpTimeout")]
	HttpTimeout = 1100061,
	[OriginalName("HttpResultUndefine")]
	HttpResultUndefine = 1100062,
	[OriginalName("ConvGateTimeout")]
	ConvGateTimeout = 1100063,
	[OriginalName("ProtoKeyTimeout")]
	ProtoKeyTimeout = 1100064,
	[OriginalName("LoginReqTimeout")]
	LoginReqTimeout = 1100065,
	[OriginalName("EnterGameTimeout")]
	EnterGameTimeout = 1100066,
	[OriginalName("ReReconvReqTimeout")]
	ReReconvReqTimeout = 1100067,
	[OriginalName("RecvSeqNoNotHit")]
	RecvSeqNoNotHit = 1100068,
	[OriginalName("AchievementFuncNotOpen")]
	AchievementFuncNotOpen = 1100069,
	[OriginalName("RoguelikeInstComponentNotFind")]
	RoguelikeInstComponentNotFind = 1100070,
	[OriginalName("RogueCurRoomDataIsNull")]
	RogueCurRoomDataIsNull = 1100071,
	[OriginalName("LevelPlayComponentNotFind")]
	LevelPlayComponentNotFind = 1100072,
	[OriginalName("OpenLevelPlayFail")]
	OpenLevelPlayFail = 1100073,
	[OriginalName("CloseLevelPlayFail")]
	CloseLevelPlayFail = 1100074,
	[OriginalName("RogueRoomConfigNotFind")]
	RogueRoomConfigNotFind = 1100075,
	[OriginalName("RogueRoomTypeNotRight")]
	RogueRoomTypeNotRight = 1100076,
	[OriginalName("RogueRoomTypeNotConfig")]
	RogueRoomTypeNotConfig = 1100077,
	[OriginalName("RogueRoomSubLevelNotFind")]
	RogueRoomSubLevelNotFind = 1100078,
	[OriginalName("SelectNextRoomIsValid")]
	SelectNextRoomIsValid = 1100079,
	[OriginalName("RogueGainPackageFail")]
	RogueGainPackageFail = 1100080,
	[OriginalName("RogueGainListIsNull")]
	RogueGainListIsNull = 1100081,
	[OriginalName("RogueGainIdValid")]
	RogueGainIdValid = 1100082,
	[OriginalName("QulityListCountNotRight")]
	QulityListCountNotRight = 1100083,
	[OriginalName("RandomResultCountNotRight")]
	RandomResultCountNotRight = 1100084,
	[OriginalName("GuaranteeRogueBuffInValid")]
	GuaranteeRogueBuffInValid = 1100085,
	[OriginalName("RoleBuffPoolNotFind")]
	RoleBuffPoolNotFind = 1100086,
	[OriginalName("NotValidBuff")]
	NotValidBuff = 1100087,
	[OriginalName("NotValidPhantom")]
	NotValidPhantom = 1100088,
	[OriginalName("RandomPhantomFail")]
	RandomPhantomFail = 1100089,
	[OriginalName("NotValidRole")]
	NotValidRole = 1100090,
	[OriginalName("RandomRoleFail")]
	RandomRoleFail = 1100091,
	[OriginalName("RogueRoadNotFind")]
	RogueRoadNotFind = 1100092,
	[OriginalName("ResultCountNotMatch")]
	ResultCountNotMatch = 1100093,
	[OriginalName("InValidRoomCountNotMatch")]
	InValidRoomCountNotMatch = 1100094,
	[OriginalName("GuaranteeRogueRoomInValid")]
	GuaranteeRogueRoomInValid = 1100095,
	[OriginalName("InstIdNotMatchLevelPlayId")]
	InstIdNotMatchLevelPlayId = 1100096,
	[OriginalName("GetRoomBornPositionFail")]
	GetRoomBornPositionFail = 1100097,
	[OriginalName("RoguePortalDataNotClean")]
	RoguePortalDataNotClean = 1100098,
	[OriginalName("RoguePortalRoomDataNotFind")]
	RoguePortalRoomDataNotFind = 1100099,
	[OriginalName("RogueSelectRoomFail")]
	RogueSelectRoomFail = 1100100,
	[OriginalName("RogueProgressDataIsEmpty")]
	RogueProgressDataIsEmpty = 1100101,
	[OriginalName("RogueGainTypeIsValid")]
	RogueGainTypeIsValid = 1100102,
	[OriginalName("RougeNotOpen")]
	RougeNotOpen = 1100103,
	[OriginalName("RougeInstIdIsValid")]
	RougeInstIdIsValid = 1100104,
	[OriginalName("RogueRoleListCountNotRight")]
	RogueRoleListCountNotRight = 1100105,
	[OriginalName("RogueMainRoleConfigNotFind")]
	RogueMainRoleConfigNotFind = 1100106,
	[OriginalName("RogueGainDataDictError")]
	RogueGainDataDictError = 1100107,
	[OriginalName("RogueDiscountedBuffConfigNotFind")]
	RogueDiscountedBuffConfigNotFind = 1100108,
	[OriginalName("RogueDiscountedRoomTypeConfigNotFind")]
	RogueDiscountedRoomTypeConfigNotFind = 1100109,
	[OriginalName("RogueDiscountedShopConfigNotFind")]
	RogueDiscountedShopConfigNotFind = 1100110,
	[OriginalName("RogueDiscountedCalculateFail")]
	RogueDiscountedCalculateFail = 1100111,
	[OriginalName("RogueMoneyNotEnough")]
	RogueMoneyNotEnough = 1100112,
	[OriginalName("RougeShopRefreshTimeEmpyt")]
	RougeShopRefreshTimeEmpyt = 1100113,
	[OriginalName("RougeCurRoomNotFinish")]
	RougeCurRoomNotFinish = 1100114,
	[OriginalName("PlayerDataRepairErrorDebug")]
	PlayerDataRepairErrorDebug = 1100115,
	[OriginalName("PlayerDataRepairError")]
	PlayerDataRepairError = 1100116,
	[OriginalName("CreateCharacterReqTimeout")]
	CreateCharacterReqTimeout = 1100117,
	[OriginalName("SignActivityNotOpen")]
	SignActivityNotOpen = 1100118,
	[OriginalName("SignActivityNoConfig")]
	SignActivityNoConfig = 1100119,
	[OriginalName("SignActivityIndexValid")]
	SignActivityIndexValid = 1100120,
	[OriginalName("SignActivityNoData")]
	SignActivityNoData = 1100121,
	[OriginalName("SignActivityStateNotRight")]
	SignActivityStateNotRight = 1100122,
	[OriginalName("RogueSeasonDataNull")]
	RogueSeasonDataNull = 1100123,
	[OriginalName("RogueSeasonConfigNotFind")]
	RogueSeasonConfigNotFind = 1100124,
	[OriginalName("RogueTokenConfigNotFind")]
	RogueTokenConfigNotFind = 1100125,
	[OriginalName("RogueTokenStatusVaild")]
	RogueTokenStatusVaild = 1100126,
	[OriginalName("RogueSeasonRewardConfigNotFind")]
	RogueSeasonRewardConfigNotFind = 1100127,
	[OriginalName("RogueSeasonRewardIsReceive")]
	RogueSeasonRewardIsReceive = 1100128,
	[OriginalName("RougeSeasonPointNotEnough")]
	RougeSeasonPointNotEnough = 1100129,
	[OriginalName("RougeRoomDataError")]
	RougeRoomDataError = 1100130,
	[OriginalName("RogueGainDataError")]
	RogueGainDataError = 1100131,
	[OriginalName("RogueRoleIdsError")]
	RogueRoleIdsError = 1100132,
	[OriginalName("RogueRogueRoomRouteError")]
	RogueRogueRoomRouteError = 1100133,
	[OriginalName("RogueGetCurRoomLevelPlayError")]
	RogueGetCurRoomLevelPlayError = 1100134,
	[OriginalName("RogueTalentTreeConfigNotFind")]
	RogueTalentTreeConfigNotFind = 1100135,
	[OriginalName("RogueTalentTreeConditionNotMet")]
	RogueTalentTreeConditionNotMet = 1100136,
	[OriginalName("RogueTalentTreePerNodeLock")]
	RogueTalentTreePerNodeLock = 1100137,
	[OriginalName("RogueTalentTreeNodeMaxLevel")]
	RogueTalentTreeNodeMaxLevel = 1100138,
	[OriginalName("RogueTalentTreeConsumeNoEnough")]
	RogueTalentTreeConsumeNoEnough = 1100139,
	[OriginalName("RogueRoadRandomRoleBuffError")]
	RogueRoadRandomRoleBuffError = 1100140,
	[OriginalName("ActivityFuncNotOpen")]
	ActivityFuncNotOpen = 1100141,
	[OriginalName("RogueGuideInstNotSupport")]
	RogueGuideInstNotSupport = 1100142,
	[OriginalName("ErrPayReceiptCannotRefundClose")]
	ErrPayReceiptCannotRefundClose = 1100143,
	[OriginalName("ErrPayReceiptRefundCloseFail")]
	ErrPayReceiptRefundCloseFail = 1100144,
	[OriginalName("PayRefundOverdueBan")]
	PayRefundOverdueBan = 1100145,
	[OriginalName("UnknowChannelId")]
	UnknowChannelId = 1100146,
	[OriginalName("LoginServerNotFind")]
	LoginServerNotFind = 1100147,
	[OriginalName("OldGameNodeLogoutFail")]
	OldGameNodeLogoutFail = 1100148,
	[OriginalName("LoginHandleSwitchError")]
	LoginHandleSwitchError = 1100149,
	[OriginalName("NoAvailableLoginService")]
	NoAvailableLoginService = 1100150,
	[OriginalName("ServerIsClosing")]
	ServerIsClosing = 1100151,
	[OriginalName("AddPlayerRecordFail")]
	AddPlayerRecordFail = 1100152,
	[OriginalName("FindGatewayFail")]
	FindGatewayFail = 1100153,
	[OriginalName("CommonFightRolesInfoError")]
	CommonFightRolesInfoError = 1100154,
	[OriginalName("CurRoleEntityNotFind")]
	CurRoleEntityNotFind = 1100155,
	[OriginalName("ScenePlayerInfoNotFind")]
	ScenePlayerInfoNotFind = 1100156,
	[OriginalName("IncrAdviceVoteError")]
	IncrAdviceVoteError = 1100157,
	[OriginalName("InsertAdviceError")]
	InsertAdviceError = 1100158,
	[OriginalName("UpdateAdviceError")]
	UpdateAdviceError = 1100159,
	[OriginalName("DeleteAdviceError")]
	DeleteAdviceError = 1100160,
	[OriginalName("EntityNoInWater")]
	EntityNoInWater = 1100161,
	[OriginalName("AttributeComponentNotFind")]
	AttributeComponentNotFind = 1100162,
	[OriginalName("TryAddItemDataFail")]
	TryAddItemDataFail = 1100163,
	[OriginalName("ItemConfigTypeNotRight")]
	ItemConfigTypeNotRight = 1100164,
	[OriginalName("ItemLogicNotFind")]
	ItemLogicNotFind = 1100165,
	[OriginalName("RemoveItemLogicNotFind")]
	RemoveItemLogicNotFind = 1100166,
	[OriginalName("AddItemLogicNotFind")]
	AddItemLogicNotFind = 1100167,
	[OriginalName("AddItemFail")]
	AddItemFail = 1100168,
	[OriginalName("UpdatePlayerARemarkFail")]
	UpdatePlayerAremarkFail = 1100169,
	[OriginalName("DeleteFriendApplyFail")]
	DeleteFriendApplyFail = 1100170,
	[OriginalName("DeleteFriendshipFail")]
	DeleteFriendshipFail = 1100171,
	[OriginalName("WorldTeamIsNull")]
	WorldTeamIsNull = 1100172,
	[OriginalName("TeamCountNotRight")]
	TeamCountNotRight = 1100173,
	[OriginalName("AddCalabashExpFail")]
	AddCalabashExpFail = 1100174,
	[OriginalName("SendRequestToSdkFail")]
	SendRequestToSdkFail = 1100175,
	[OriginalName("DirtyWordErrorCode")]
	DirtyWordErrorCode = 1100176,
	[OriginalName("HarvestActivityNotOpen")]
	HarvestActivityNotOpen = 1100177,
	[OriginalName("HarvestActivityPointReceived")]
	HarvestActivityPointReceived = 1100178,
	[OriginalName("HarvestActivityPointNotConfig")]
	HarvestActivityPointNotConfig = 1100179,
	[OriginalName("HarvestActivityPointNotEnough")]
	HarvestActivityPointNotEnough = 1100180,
	[OriginalName("HarvestActivityLevelNoData")]
	HarvestActivityLevelNoData = 1100181,
	[OriginalName("HarvestActivityLevelReceived")]
	HarvestActivityLevelReceived = 1100182,
	[OriginalName("HarvestActivityLevelNotConfig")]
	HarvestActivityLevelNotConfig = 1100183,
	[OriginalName("HarvestActivityLevelNotEnough")]
	HarvestActivityLevelNotEnough = 1100184,
	[OriginalName("HarvestActivityLevelDiffNotConfig")]
	HarvestActivityLevelDiffNotConfig = 1100185,
	[OriginalName("RoguelikeEventConfigNotFind")]
	RoguelikeEventConfigNotFind = 1100186,
	[OriginalName("RoguelikeEventIndexError")]
	RoguelikeEventIndexError = 1100187,
	[OriginalName("RoguelikeInstConfigNotFind")]
	RoguelikeInstConfigNotFind = 1100188,
	[OriginalName("RoguelikeMainRoleError")]
	RoguelikeMainRoleError = 1100189,
	[OriginalName("RoguelikeEventIsEmpty")]
	RoguelikeEventIsEmpty = 1100190,
	[OriginalName("RoguelikeEventRandomError")]
	RoguelikeEventRandomError = 1100191,
	[OriginalName("RoguelikeEventRandomEmpty")]
	RoguelikeEventRandomEmpty = 1100192,
	[OriginalName("PhantomCollectActivityNotOpen")]
	PhantomCollectActivityNotOpen = 1100193,
	[OriginalName("PhantomCollectActivitynNotConfig")]
	PhantomCollectActivitynNotConfig = 1100194,
	[OriginalName("PhantomCollectActivitynNoData")]
	PhantomCollectActivitynNoData = 1100195,
	[OriginalName("PhantomCollectActivityReceived")]
	PhantomCollectActivityReceived = 1100196,
	[OriginalName("HarvestInstIdInValid")]
	HarvestInstIdInValid = 1100197,
	[OriginalName("HarvestVarNotExist")]
	HarvestVarNotExist = 1100198,
	[OriginalName("HarvestResultCacheNotExist")]
	HarvestResultCacheNotExist = 1100199,
	[OriginalName("HarvestInstNotOpen")]
	HarvestInstNotOpen = 1100200,
	[OriginalName("HarvestActivityLimitDataNotFind")]
	HarvestActivityLimitDataNotFind = 1100201,
	[OriginalName("HarvestDiffConfigNotFind")]
	HarvestDiffConfigNotFind = 1100202,
	[OriginalName("HarvestActivityDiffConfigNotFind")]
	HarvestActivityDiffConfigNotFind = 1100203,
	[OriginalName("ErrIllustratedConfigNotFind")]
	ErrIllustratedConfigNotFind = 1100204,
	[OriginalName("CharacterAlreadyCreated")]
	CharacterAlreadyCreated = 1100205,
	[OriginalName("SdkHelperInternalError")]
	SdkHelperInternalError = 1100206,
	[OriginalName("GameServiceControllerInternalError")]
	GameServiceControllerInternalError = 1100207,
	[OriginalName("DoGetCacheInfoInternalError")]
	DoGetCacheInfoInternalError = 1100208,
	[OriginalName("DoGetCacheInfosInternalError")]
	DoGetCacheInfosInternalError = 1100209,
	[OriginalName("DeleteFriendLoadedInternalError")]
	DeleteFriendLoadedInternalError = 1100210,
	[OriginalName("UpdateFriendRemarkInternalError")]
	UpdateFriendRemarkInternalError = 1100211,
	[OriginalName("CheckApplyRequestInternalError")]
	CheckApplyRequestInternalError = 1100212,
	[OriginalName("OnReLoginInternalError")]
	OnReLoginInternalError = 1100213,
	[OriginalName("CreateCharacterRequestInternalError")]
	CreateCharacterRequestInternalError = 1100214,
	[OriginalName("LoginRequestInternalError")]
	LoginRequestInternalError = 1100215,
	[OriginalName("LoginRequestInternalError2")]
	LoginRequestInternalError2 = 1100216,
	[OriginalName("EnterGameRequestInternalError")]
	EnterGameRequestInternalError = 1100217,
	[OriginalName("ReconnectRequestInternalError")]
	ReconnectRequestInternalError = 1100218,
	[OriginalName("ReconnectRequestInternalError2")]
	ReconnectRequestInternalError2 = 1100219,
	[OriginalName("SwitchNodeInternalError")]
	SwitchNodeInternalError = 1100220,
	[OriginalName("InnerLoginInternalError")]
	InnerLoginInternalError = 1100221,
	[OriginalName("AccessTokenInternalError")]
	AccessTokenInternalError = 1100222,
	[OriginalName("CreateCharacterInternalError")]
	CreateCharacterInternalError = 1100223,
	[OriginalName("RogueSeasonNotValid")]
	RogueSeasonNotValid = 1100224,
	[OriginalName("RogueCurRoleNotFind")]
	RogueCurRoleNotFind = 1100225,
	[OriginalName("RogueSeasonNotMatch")]
	RogueSeasonNotMatch = 1100226,
	[OriginalName("RogueGainLogicNotFind")]
	RogueGainLogicNotFind = 1100227,
	[OriginalName("RogueBuffConfigNotFind")]
	RogueBuffConfigNotFind = 1100228,
	[OriginalName("RoguePhantomNotConfig")]
	RoguePhantomNotConfig = 1100229,
	[OriginalName("RogueRoleNotConfig")]
	RogueRoleNotConfig = 1100230,
	[OriginalName("RoguePopularSlotConfigNotFind")]
	RoguePopularSlotConfigNotFind = 1100231,
	[OriginalName("RoguePopularCountIsMax")]
	RoguePopularCountIsMax = 1100232,
	[OriginalName("RoguePopularConfigNotFind")]
	RoguePopularConfigNotFind = 1100233,
	[OriginalName("RogueRoleNotOpen")]
	RogueRoleNotOpen = 1100234,
	[OriginalName("RogueGuideInstError")]
	RogueGuideInstError = 1100235,
	[OriginalName("RogueMainRoleChange")]
	RogueMainRoleChange = 1100236,
	[OriginalName("RogueShopConfigNull")]
	RogueShopConfigNull = 1100237,
	[OriginalName("RogueGainIsSelect")]
	RogueGainIsSelect = 1100238,
	[OriginalName("RogueGainNoRefresh")]
	RogueGainNoRefresh = 1100239,
	[OriginalName("RogueRefreshCostNotFind")]
	RogueRefreshCostNotFind = 1100240,
	[OriginalName("RogueNotMaxLayer")]
	RogueNotMaxLayer = 1100241,
	[OriginalName("RogueRoomSubLevelNotFind2")]
	RogueRoomSubLevelNotFind2 = 1100242,
	[OriginalName("RoguePopularSlotArgConfigNotFind")]
	RoguePopularSlotArgConfigNotFind = 1100243,
	[OriginalName("RogueInstSeasonNotMatch")]
	RogueInstSeasonNotMatch = 1100244,
	[OriginalName("RogueSeasonTalentTreeNotFind")]
	RogueSeasonTalentTreeNotFind = 1100245,
	[OriginalName("RogueGainOptionsNotFind")]
	RogueGainOptionsNotFind = 1100246,
	[OriginalName("RogueGainIsSell")]
	RogueGainIsSell = 1100247,
	[OriginalName("RogueMiracleCreationConfNotFind")]
	RogueMiracleCreationConfNotFind = 1100248,
	[OriginalName("RogueGainPackageError")]
	RogueGainPackageError = 1100249,
	[OriginalName("RogueTrialRoleIdsCountNotRight")]
	RogueTrialRoleIdsCountNotRight = 1100250,
	[OriginalName("RogueVarNotExist")]
	RogueVarNotExist = 1100251,
	[OriginalName("RougeWhiteCatConfigNotFind")]
	RougeWhiteCatConfigNotFind = 1100252,
	[OriginalName("RougeWhiteCatNotOpen")]
	RougeWhiteCatNotOpen = 1100253,
	[OriginalName("RougeWhiteCatLimitedTime")]
	RougeWhiteCatLimitedTime = 1100254,
	[OriginalName("RougeWhiteCatRewardLock")]
	RougeWhiteCatRewardLock = 1100255,
	[OriginalName("RougeWhiteCatRewardIsReceive")]
	RougeWhiteCatRewardIsReceive = 1100256,
	[OriginalName("RougeWhiteCatRewardIndexErr")]
	RougeWhiteCatRewardIndexErr = 1100257,
	[OriginalName("RougeWhiteCatInstIndexErr")]
	RougeWhiteCatInstIndexErr = 1100258,
	[OriginalName("RougeWhiteCatInstLock")]
	RougeWhiteCatInstLock = 1100259,
	[OriginalName("RougeWhiteCatBossRewardIndexErr")]
	RougeWhiteCatBossRewardIndexErr = 1100260,
	[OriginalName("RougeWhiteCatBossRewardLock")]
	RougeWhiteCatBossRewardLock = 1100261,
	[OriginalName("RougeWhiteCatBossRewardIsReceive")]
	RougeWhiteCatBossRewardIsReceive = 1100262,
	[OriginalName("RougeWhiteCatLevelPlayIndexErr")]
	RougeWhiteCatLevelPlayIndexErr = 1100263,
	[OriginalName("RougeWhiteCatLevelPlayLock")]
	RougeWhiteCatLevelPlayLock = 1100264,
	[OriginalName("RougeWhiteCatLevelPlayIsReceive")]
	RougeWhiteCatLevelPlayIsReceive = 1100265,
	[OriginalName("ResourceVersionTooLow")]
	ResourceVersionTooLow = 1100266,
	[OriginalName("RogueLimitTimeRewardConfigNotFind")]
	RogueLimitTimeRewardConfigNotFind = 1100267,
	[OriginalName("RogueWhiteCatLimitedTimeOut")]
	RogueWhiteCatLimitedTimeOut = 1100268,
	[OriginalName("RougeWhiteCatLimitedRewardLock")]
	RougeWhiteCatLimitedRewardLock = 1100269,
	[OriginalName("RougeWhiteCatLimitedRewardIsReceive")]
	RougeWhiteCatLimitedRewardIsReceive = 1100270,
	[OriginalName("RougeWhiteCatBlackFlowerNoCount")]
	RougeWhiteCatBlackFlowerNoCount = 1100271,
	[OriginalName("RogueInstCountNotRight")]
	RogueInstCountNotRight = 1100272,
	[OriginalName("RogueInstFightFormationNotConfig")]
	RogueInstFightFormationNotConfig = 1100273,
	[OriginalName("RogueTrialRoleNotValid")]
	RogueTrialRoleNotValid = 1100274,
	[OriginalName("RogueRoleNotValid")]
	RogueRoleNotValid = 1100275,
	[OriginalName("ErrorBlackFlowerEntityNotRight")]
	ErrorBlackFlowerEntityNotRight = 1100276,
	[OriginalName("ErrorBlackFlowerStatus")]
	ErrorBlackFlowerStatus = 1100277,
	[OriginalName("ErrorBlackFlowerCanNotReward")]
	ErrorBlackFlowerCanNotReward = 1100278,
	[OriginalName("ErrorBlackFlowerRewardFail")]
	ErrorBlackFlowerRewardFail = 1100279,
	[OriginalName("ErrorPhantomUnlockError")]
	ErrorPhantomUnlockError = 1100280,
	[OriginalName("ErrorPhantomSwitchError")]
	ErrorPhantomSwitchError = 1100281,
	[OriginalName("ActivityConfigNotFind")]
	ActivityConfigNotFind = 1100282,
	[OriginalName("ActivityNotOpen")]
	ActivityNotOpen = 1100283,
	[OriginalName("DirectTrainActivityConfigNotFind")]
	DirectTrainActivityConfigNotFind = 1100284,
	[OriginalName("ActivityTypeNotFind")]
	ActivityTypeNotFind = 1100285,
	[OriginalName("SetGlobalVarFail")]
	SetGlobalVarFail = 1100286,
	[OriginalName("ErrMultigame")]
	ErrMultigame = 1100287,
	[OriginalName("RogueWeeklyCycleNoFind")]
	RogueWeeklyCycleNoFind = 1100288,
	[OriginalName("RogueWeeklyCycleIdNotMatch")]
	RogueWeeklyCycleIdNotMatch = 1100289,
	[OriginalName("RogueWeeklyCycleInstIdNotMatch")]
	RogueWeeklyCycleInstIdNotMatch = 1100290,
	[OriginalName("RogueWeeklyCycleSexNotMatch")]
	RogueWeeklyCycleSexNotMatch = 1100291,
	[OriginalName("RogueWeeklyCycleActivityIdNotMatch")]
	RogueWeeklyCycleActivityIdNotMatch = 1100292,
	[OriginalName("RogueWeeklyCycleAwardNotFind")]
	RogueWeeklyCycleAwardNotFind = 1100293,
	[OriginalName("RogueWeeklyCycleAwardStateNotMatch")]
	RogueWeeklyCycleAwardStateNotMatch = 1100294,
	[OriginalName("RogueWeeklyInstResultFail")]
	RogueWeeklyInstResultFail = 1100295,
	[OriginalName("RogueWeeklyGoldNoEnough")]
	RogueWeeklyGoldNoEnough = 1100296,
	[OriginalName("HasRogueProgressCanNotChangeSex")]
	HasRogueProgressCanNotChangeSex = 1100297,
	[OriginalName("RogueWeeklyWorldLevelNotMatch")]
	RogueWeeklyWorldLevelNotMatch = 1100298,
	[OriginalName("ResourceVersionIsTooLowWithTips")]
	ResourceVersionIsTooLowWithTips = 1100299,
	[OriginalName("RogueResInstIdNotMatch")]
	RogueResInstIdNotMatch = 1100300,
	[OriginalName("RogueResInstGridConfigNotFind")]
	RogueResInstGridConfigNotFind = 1100301,
	[OriginalName("RogueResInBossInst")]
	RogueResInBossInst = 1100302,
	[OriginalName("RogueResCurGridIsNull")]
	RogueResCurGridIsNull = 1100303,
	[OriginalName("RogueResPathCountFail")]
	RogueResPathCountFail = 1100304,
	[OriginalName("RogueResPathRepeat")]
	RogueResPathRepeat = 1100305,
	[OriginalName("RogueResPathGridNoNear")]
	RogueResPathGridNoNear = 1100306,
	[OriginalName("RogueResPathGridNoValid")]
	RogueResPathGridNoValid = 1100307,
	[OriginalName("RogueResPathGridNoVision")]
	RogueResPathGridNoVision = 1100308,
	[OriginalName("RogueResPathGridBlock")]
	RogueResPathGridBlock = 1100309,
	[OriginalName("RogueResPlayerBanMove")]
	RogueResPlayerBanMove = 1100310,
	[OriginalName("RogueResHasOp")]
	RogueResHasOp = 1100311,
	[OriginalName("RogueResTrialRoleNotFind")]
	RogueResTrialRoleNotFind = 1100312,
	[OriginalName("RogueResTrialRoleNoValid")]
	RogueResTrialRoleNoValid = 1100313,
	[OriginalName("RogueResThemeConfNotFind")]
	RogueResThemeConfNotFind = 1100314,
	[OriginalName("RogueResCrossInstDataIsNull")]
	RogueResCrossInstDataIsNull = 1100315,
	[OriginalName("RogueResOpEmpty")]
	RogueResOpEmpty = 1100316,
	[OriginalName("RogueResOpNotMatch")]
	RogueResOpNotMatch = 1100317,
	[OriginalName("RogueResCollectionConfNotFind")]
	RogueResCollectionConfNotFind = 1100318,
	[OriginalName("RogueResCollectionStateErr")]
	RogueResCollectionStateErr = 1100319,
	[OriginalName("RogueResEndingAwardConfNotFind")]
	RogueResEndingAwardConfNotFind = 1100320,
	[OriginalName("RogueResEndingAwardIsReceived")]
	RogueResEndingAwardIsReceived = 1100321,
	[OriginalName("RogueResEndingAwardNotFinish")]
	RogueResEndingAwardNotFinish = 1100322,
	[OriginalName("RogueResTalentConfNotFind")]
	RogueResTalentConfNotFind = 1100323,
	[OriginalName("RogueResTaskConfNotFind")]
	RogueResTaskConfNotFind = 1100324,
	[OriginalName("RogueResTaskDatanotFind")]
	RogueResTaskDatanotFind = 1100325,
	[OriginalName("RogueResTaskAwardIsReceived")]
	RogueResTaskAwardIsReceived = 1100326,
	[OriginalName("RogueResTaskAwardNotFinish")]
	RogueResTaskAwardNotFinish = 1100327,
	[OriginalName("RogueResEffectConfNoFind")]
	RogueResEffectConfNoFind = 1100328,
	[OriginalName("RogueResOptionNoRestCount")]
	RogueResOptionNoRestCount = 1100329,
	[OriginalName("RogueResOptionCantMulti")]
	RogueResOptionCantMulti = 1100330,
	[OriginalName("RogueResOptionRepeat")]
	RogueResOptionRepeat = 1100331,
	[OriginalName("RogueResOptionCantGiveUp")]
	RogueResOptionCantGiveUp = 1100332,
	[OriginalName("RogueResOptionCantRefresh")]
	RogueResOptionCantRefresh = 1100333,
	[OriginalName("RogueResOptionIndexNoValid")]
	RogueResOptionIndexNoValid = 1100334,
	[OriginalName("RogueResOptionTypeError")]
	RogueResOptionTypeError = 1100335,
	[OriginalName("RogueResOptionIsSelect")]
	RogueResOptionIsSelect = 1100336,
	[OriginalName("RogueResCollectionIndexMax")]
	RogueResCollectionIndexMax = 1100337,
	[OriginalName("RogueResCollectionDropConfigNoFind")]
	RogueResCollectionDropConfigNoFind = 1100338,
	[OriginalName("RogueResNoBaseGainLogic")]
	RogueResNoBaseGainLogic = 1100339,
	[OriginalName("RogueResGridAwardNoConf")]
	RogueResGridAwardNoConf = 1100340,
	[OriginalName("RogueResBornPositionNoConf")]
	RogueResBornPositionNoConf = 1100341,
	[OriginalName("RogueResEffectExecFail")]
	RogueResEffectExecFail = 1100342,
	[OriginalName("RogueResOptionFinish")]
	RogueResOptionFinish = 1100343,
	[OriginalName("RogueResOpTypeErr")]
	RogueResOpTypeErr = 1100344,
	[OriginalName("RogueResGridEventNoConf")]
	RogueResGridEventNoConf = 1100345,
	[OriginalName("RogueResGridEventStepNoConf")]
	RogueResGridEventStepNoConf = 1100346,
	[OriginalName("RogueResStepOptionNoValid")]
	RogueResStepOptionNoValid = 1100347,
	[OriginalName("RogueResGridEventNoData")]
	RogueResGridEventNoData = 1100348,
	[OriginalName("RogueResSelectIndexNoValid")]
	RogueResSelectIndexNoValid = 1100349,
	[OriginalName("RogueResGotoNextRoomNoData")]
	RogueResGotoNextRoomNoData = 1100350,
	[OriginalName("RogueResSelectOpNoData")]
	RogueResSelectOpNoData = 1100351,
	[OriginalName("RogueResBranchTaskNoConf")]
	RogueResBranchTaskNoConf = 1100352,
	[OriginalName("RogueResBranchTaskNoData")]
	RogueResBranchTaskNoData = 1100353,
	[OriginalName("RogueResBranchTaskIsReceive")]
	RogueResBranchTaskIsReceive = 1100354,
	[OriginalName("RogueResBranchTaskNoFinish")]
	RogueResBranchTaskNoFinish = 1100355,
	[OriginalName("RogueResTokenShopPriceErr")]
	RogueResTokenShopPriceErr = 1100356,
	[OriginalName("RogueResTaskTypeErr")]
	RogueResTaskTypeErr = 1100357,
	[OriginalName("RogueRandomNoPoolName")]
	RogueRandomNoPoolName = 1100358,
	[OriginalName("RogueRandomNoHit")]
	RogueRandomNoHit = 1100359,
	[OriginalName("RogueRandomNoValidResult")]
	RogueRandomNoValidResult = 1100360,
	[OriginalName("RogueResFormationIdNoValid")]
	RogueResFormationIdNoValid = 1100361,
	[OriginalName("RogueResFormationRoleCountErr")]
	RogueResFormationRoleCountErr = 1100362,
	[OriginalName("RogueResRandomNoShopGoods")]
	RogueResRandomNoShopGoods = 1100363,
	[OriginalName("RogueResRandomShopGoodsNoEnough")]
	RogueResRandomShopGoodsNoEnough = 1100364,
	[OriginalName("RogueResFormationRoleNoValid")]
	RogueResFormationRoleNoValid = 1100365,
	[OriginalName("RogueResFormationNoData")]
	RogueResFormationNoData = 1100366,
	[OriginalName("RogueResGainRoleNoFind")]
	RogueResGainRoleNoFind = 1100367,
	[OriginalName("RogueResGainRoleLvNoConf")]
	RogueResGainRoleLvNoConf = 1100368,
	[OriginalName("RogueResGainRoleLvNoLv")]
	RogueResGainRoleLvNoLv = 1100369,
	[OriginalName("RogueResGainRoleNoBuffPool")]
	RogueResGainRoleNoBuffPool = 1100370,
	[OriginalName("RogueResGainRoleNoMaxlv")]
	RogueResGainRoleNoMaxlv = 1100371,
	[OriginalName("RogueResGainRoleRollEffectNoValid")]
	RogueResGainRoleRollEffectNoValid = 1100372,
	[OriginalName("RogueResGainRoleRollRetNoMatch")]
	RogueResGainRoleRollRetNoMatch = 1100373,
	[OriginalName("RogueResGainRoleShopNoConf")]
	RogueResGainRoleShopNoConf = 1100374,
	[OriginalName("RogueResGainRoleRollEmpty")]
	RogueResGainRoleRollEmpty = 1100375,
	[OriginalName("RogueResGainRoleBondNoValid")]
	RogueResGainRoleBondNoValid = 1100376,
	[OriginalName("RogueResRoleBuffGuaranteeFail")]
	RogueResRoleBuffGuaranteeFail = 1100377,
	[OriginalName("RogueResRoleBuffNoMore")]
	RogueResRoleBuffNoMore = 1100378,
	[OriginalName("RogueResRoleBuffRandomFail")]
	RogueResRoleBuffRandomFail = 1100379,
	[OriginalName("RogueRoleShopRollFail")]
	RogueRoleShopRollFail = 1100380,
	[OriginalName("RogueResGridRangeTrigger")]
	RogueResGridRangeTrigger = 1100381,
	[OriginalName("RogueResCurGridTrigger")]
	RogueResCurGridTrigger = 1100382,
	[OriginalName("RogueResEventTypeErr")]
	RogueResEventTypeErr = 1100383,
	[OriginalName("RogueResEventOpNoData")]
	RogueResEventOpNoData = 1100384,
	[OriginalName("RogueResGridNoConf")]
	RogueResGridNoConf = 1100385,
	[OriginalName("RogueResEffectExceFail")]
	RogueResEffectExceFail = 1100386,
	[OriginalName("RogueResNoInBattle")]
	RogueResNoInBattle = 1100387,
	[OriginalName("RogueResStepCondLock")]
	RogueResStepCondLock = 1100388,
	[OriginalName("RogueResGridEventOpNotFind")]
	RogueResGridEventOpNotFind = 1100389,
	[OriginalName("RogueNoLastInstData")]
	RogueNoLastInstData = 1100390,
	[OriginalName("RogueNoRollBuffBondLinkOp")]
	RogueNoRollBuffBondLinkOp = 1100391,
	[OriginalName("RogueTokenCantRepeat")]
	RogueTokenCantRepeat = 1100392,
	[OriginalName("RogueFailCountMax")]
	RogueFailCountMax = 1100393,
	[OriginalName("RogueResRoleMaxLv")]
	RogueResRoleMaxLv = 1100394,
	[OriginalName("RogueResPerInstNoPass")]
	RogueResPerInstNoPass = 1100395,
	[OriginalName("RogueResCreateInstCacheErr")]
	RogueResCreateInstCacheErr = 1100396,
	[OriginalName("LordGymRepeatChallenge")]
	LordGymRepeatChallenge = 1100397,
	[OriginalName("NewbieCarnivalNoLicense")]
	NewbieCarnivalNoLicense = 1100398,
	[OriginalName("NewbieCarnivalParamNoConf")]
	NewbieCarnivalParamNoConf = 1100399,
	[OriginalName("NewbieCarnivalNoRoleId")]
	NewbieCarnivalNoRoleId = 1100400,
	[OriginalName("NewbieCarnivalNoData")]
	NewbieCarnivalNoData = 1100401,
	[OriginalName("NewbieCarnivalTaskNoConf")]
	NewbieCarnivalTaskNoConf = 1100402,
	[OriginalName("NewbieCarnivalTaskTaken")]
	NewbieCarnivalTaskTaken = 1100403,
	[OriginalName("NewbieCarnivalTaskRunning")]
	NewbieCarnivalTaskRunning = 1100404,
	[OriginalName("ErrShopFixeNotExist")]
	ErrShopFixeNotExist = 1100405,
	[OriginalName("ErrShopBankNoExist")]
	ErrShopBankNoExist = 1100406,
	[OriginalName("ErrShopBankNoMatch")]
	ErrShopBankNoMatch = 1100407,
	[OriginalName("ErrPayShopBuyCountOverFlow")]
	ErrPayShopBuyCountOverFlow = 1100408,
	[OriginalName("ErrShopBuyCountOverFlow")]
	ErrShopBuyCountOverFlow = 1100409,
	[OriginalName("EnergyOverFlow")]
	EnergyOverFlow = 1100410,
	[OriginalName("EnergyNotEnough")]
	EnergyNotEnough = 1100411,
	[OriginalName("StoreEnergyNotEnough")]
	StoreEnergyNotEnough = 1100412,
	[OriginalName("ErrPayShopBuyLimitCondition")]
	ErrPayShopBuyLimitCondition = 1100413,
	[OriginalName("ErrPayShopEchoItemOver2")]
	ErrPayShopEchoItemOver2 = 1100414,
	[OriginalName("ErrPayShopEchoItemOver3")]
	ErrPayShopEchoItemOver3 = 1100415,
	[OriginalName("ErrPayShopEchoItemOver4")]
	ErrPayShopEchoItemOver4 = 1100416,
	[OriginalName("CreateReceiptCoreParamError")]
	CreateReceiptCoreParamError = 1100417,
	[OriginalName("ReceiptsDealCloseCoreParamError")]
	ReceiptsDealCloseCoreParamError = 1100418,
	[OriginalName("ReceiptsRefundCloseCoreParamError")]
	ReceiptsRefundCloseCoreParamError = 1100419,
	[OriginalName("CreateReceiptCoreException")]
	CreateReceiptCoreException = 1100420,
	[OriginalName("ReceiptsDealCloseCoreException")]
	ReceiptsDealCloseCoreException = 1100421,
	[OriginalName("ReceiptsRefundCloseCoreFail")]
	ReceiptsRefundCloseCoreFail = 1100422,
	[OriginalName("ReceiptsRefundCloseCoreException")]
	ReceiptsRefundCloseCoreException = 1100423,
	[OriginalName("ErrPayConfigClientCantBuy")]
	ErrPayConfigClientCantBuy = 1100424,
	[OriginalName("RecyclePersonalGiftNoData")]
	RecyclePersonalGiftNoData = 1100425,
	[OriginalName("ErrPersonalGiftBuyLimit")]
	ErrPersonalGiftBuyLimit = 1100426,
	[OriginalName("CreateReceiptNoConf")]
	CreateReceiptNoConf = 1100427,
	[OriginalName("CreateReceiptFail")]
	CreateReceiptFail = 1100428,
	[OriginalName("ReceiptDealCloseNoData")]
	ReceiptDealCloseNoData = 1100429,
	[OriginalName("ReceiptDealClosePlayerIdUnMatch")]
	ReceiptDealClosePlayerIdUnMatch = 1100430,
	[OriginalName("ReceiptCannotDealClose")]
	ReceiptCannotDealClose = 1100431,
	[OriginalName("ReceiptDealCloseFail")]
	ReceiptDealCloseFail = 1100432,
	[OriginalName("ReceiptRefundCloseNoData")]
	ReceiptRefundCloseNoData = 1100433,
	[OriginalName("ReceiptRefundClosePlayerIdUnMatch")]
	ReceiptRefundClosePlayerIdUnMatch = 1100434,
	[OriginalName("ReceiptCannotRefundClose")]
	ReceiptCannotRefundClose = 1100435,
	[OriginalName("ReceiptRefundCloseFail")]
	ReceiptRefundCloseFail = 1100436,
	[OriginalName("ReceiptRefundNoData")]
	ReceiptRefundNoData = 1100437,
	[OriginalName("CreateReceiptParamError")]
	CreateReceiptParamError = 1100438,
	[OriginalName("CreateReceiptException")]
	CreateReceiptException = 1100439,
	[OriginalName("ReceiptsDealCloseParamError")]
	ReceiptsDealCloseParamError = 1100440,
	[OriginalName("ReceiptsDealCloseException")]
	ReceiptsDealCloseException = 1100441,
	[OriginalName("ReceiptRefundCloseParamError")]
	ReceiptRefundCloseParamError = 1100442,
	[OriginalName("ReceiptRefundCloseException")]
	ReceiptRefundCloseException = 1100443,
	[OriginalName("ReceiptRefundParamError")]
	ReceiptRefundParamError = 1100444,
	[OriginalName("UpdateRogueWeeklyArtifactsFail")]
	UpdateRogueWeeklyArtifactsFail = 1100445,
	[OriginalName("RogueWeeklyArtifactsEmpty")]
	RogueWeeklyArtifactsEmpty = 1100446,
	[OriginalName("RogueWeeklyArtifactsIndexErr")]
	RogueWeeklyArtifactsIndexErr = 1100447,
	[OriginalName("RogueResSkipBattleLvNoEnough")]
	RogueResSkipBattleLvNoEnough = 1100448,
	[OriginalName("RogueResCanNotSkipBattle")]
	RogueResCanNotSkipBattle = 1100449,
	[OriginalName("RogueResRandomGridNoConf")]
	RogueResRandomGridNoConf = 1100450,
	[OriginalName("StrangerHostCount")]
	StrangerHostCount = 1100451,
	[OriginalName("SurvivorsNotInitOp")]
	SurvivorsNotInitOp = 1100452,
	[OriginalName("SurvivorsNotSelectOp")]
	SurvivorsNotSelectOp = 1100453,
	[OriginalName("SurvivorsNoRoleAndWeapon")]
	SurvivorsNoRoleAndWeapon = 1100454,
	[OriginalName("SurvivorsRandomEmpty")]
	SurvivorsRandomEmpty = 1100455,
	[OriginalName("SurvivorsOptionEmpty")]
	SurvivorsOptionEmpty = 1100456,
	[OriginalName("SurvivorsSelectEmpty")]
	SurvivorsSelectEmpty = 1100457,
	[OriginalName("SurvivorsRandomGuaranteedEmpty")]
	SurvivorsRandomGuaranteedEmpty = 1100458,
	[OriginalName("SurvivorsLevelNoConf")]
	SurvivorsLevelNoConf = 1100459,
	[OriginalName("SurvivorsWeaponPoolEmpty")]
	SurvivorsWeaponPoolEmpty = 1100460,
	[OriginalName("SurvivorsWeaponEmpty")]
	SurvivorsWeaponEmpty = 1100461,
	[OriginalName("SurvivorsGoldNoEnough")]
	SurvivorsGoldNoEnough = 1100462,
	[OriginalName("SurvivorsWeaponMax")]
	SurvivorsWeaponMax = 1100463,
	[OriginalName("SurvivorsNoSupportGiveUp")]
	SurvivorsNoSupportGiveUp = 1100464,
	[OriginalName("SurvivorsNoRestSelectCount")]
	SurvivorsNoRestSelectCount = 1100465,
	[OriginalName("SurvivorsNoSupportMultiSelect")]
	SurvivorsNoSupportMultiSelect = 1100466,
	[OriginalName("SurvivorsRepeatSelect")]
	SurvivorsRepeatSelect = 1100467,
	[OriginalName("SurvivorsComponentNoFind")]
	SurvivorsComponentNoFind = 1100468,
	[OriginalName("SurvivorsOpNotFind")]
	SurvivorsOpNotFind = 1100469,
	[OriginalName("SurvivorsSelectErr")]
	SurvivorsSelectErr = 1100470,
	[OriginalName("SurvivorsNoVar")]
	SurvivorsNoVar = 1100471,
	[OriginalName("SurvivorsInstIdErr")]
	SurvivorsInstIdErr = 1100472,
	[OriginalName("SurvivorsInstLock")]
	SurvivorsInstLock = 1100473,
	[OriginalName("SurvivorsInstNotTime")]
	SurvivorsInstNotTime = 1100474,
	[OriginalName("SurvivorsInstNoEndlessMode")]
	SurvivorsInstNoEndlessMode = 1100475,
	[OriginalName("SurvivorsNeedContinue")]
	SurvivorsNeedContinue = 1100476,
	[OriginalName("SurvivorsLevelCantUseRole")]
	SurvivorsLevelCantUseRole = 1100477,
	[OriginalName("SurvivorsLevelCantUseWeapon")]
	SurvivorsLevelCantUseWeapon = 1100478,
	[OriginalName("SurvivorsRoleNoMatch")]
	SurvivorsRoleNoMatch = 1100479,
	[OriginalName("SurvivorsStepErr1")]
	SurvivorsStepErr1 = 1100480,
	[OriginalName("SurvivorsStepErr2")]
	SurvivorsStepErr2 = 1100481,
	[OriginalName("SurvivorsStepErr3")]
	SurvivorsStepErr3 = 1100482,
	[OriginalName("SurvivorsCantBuy")]
	SurvivorsCantBuy = 1100483,
	[OriginalName("SurvivorsRoleLvNoConf")]
	SurvivorsRoleLvNoConf = 1100484,
	[OriginalName("SurvivorsWeaponLvNoConf")]
	SurvivorsWeaponLvNoConf = 1100485,
	[OriginalName("SurvivorsRoleNoFind")]
	SurvivorsRoleNoFind = 1100486,
	[OriginalName("SurvivorsWaponNoFind")]
	SurvivorsWaponNoFind = 1100487,
	[OriginalName("SurvivorsItemNoFind")]
	SurvivorsItemNoFind = 1100488,
	[OriginalName("SurvivorsRoleLvMax")]
	SurvivorsRoleLvMax = 1100489,
	[OriginalName("SurvivorsWeaponLvMax")]
	SurvivorsWeaponLvMax = 1100490,
	[OriginalName("SurvivorsRefreshOpFail")]
	SurvivorsRefreshOpFail = 1100491,
	[OriginalName("SurvivorsWeightEmpty")]
	SurvivorsWeightEmpty = 1100492,
	[OriginalName("SurvivorsActivityNoData")]
	SurvivorsActivityNoData = 1100493,
	[OriginalName("SurvivorsRefreshCostFail")]
	SurvivorsRefreshCostFail = 1100494,
	[OriginalName("SurvivorsNoLastInstData")]
	SurvivorsNoLastInstData = 1100495,
	[OriginalName("SurvivorsActivityNoConf")]
	SurvivorsActivityNoConf = 1100496,
	[OriginalName("SurvivorsTalentNoConf")]
	SurvivorsTalentNoConf = 1100497,
	[OriginalName("SurvivorsTaskCountMax")]
	SurvivorsTaskCountMax = 1100498,
	[OriginalName("SurvivorsTaskNoConf")]
	SurvivorsTaskNoConf = 1100499,
	[OriginalName("SurvivorsTaskCantReward")]
	SurvivorsTaskCantReward = 1100500,
	[OriginalName("SurvivorsTaskRepeat")]
	SurvivorsTaskRepeat = 1100501,
	[OriginalName("SurvivorsTaskEmpty")]
	SurvivorsTaskEmpty = 1100502,
	[OriginalName("SurvivorsAllLock")]
	SurvivorsAllLock = 1100503,
	[OriginalName("RogueResNoGlobalConf")]
	RogueResNoGlobalConf = 1100504,
	[OriginalName("SurvivorsNeedPassNormalMode")]
	SurvivorsNeedPassNormalMode = 1100506,
	[OriginalName("SurvivorsOptionIsSelect")]
	SurvivorsOptionIsSelect = 1100507,
	[OriginalName("SurvivorsTalentTreeConditionNotMet")]
	SurvivorsTalentTreeConditionNotMet = 1100508,
	[OriginalName("SurvivorsTalentTreePerNodeLock")]
	SurvivorsTalentTreePerNodeLock = 1100509,
	[OriginalName("SurvivorsTalentTreeNodeMaxLevel")]
	SurvivorsTalentTreeNodeMaxLevel = 1100510,
	[OriginalName("SurvivorsTalentTreeConsumeNoEnough")]
	SurvivorsTalentTreeConsumeNoEnough = 1100511,
	[OriginalName("ShortMessageNoConf")]
	ShortMessageNoConf = 1100512,
	[OriginalName("ShortMessageOptionNoConf")]
	ShortMessageOptionNoConf = 1100513,
	[OriginalName("ShortMessageNoData")]
	ShortMessageNoData = 1100514,
	[OriginalName("ShortMessageNoData2")]
	ShortMessageNoData2 = 1100515,
	[OriginalName("ShortMessageIsRead")]
	ShortMessageIsRead = 1100516,
	[OriginalName("ShortMessageNoMatch")]
	ShortMessageNoMatch = 1100517,
	[OriginalName("ShortMessageNoReply")]
	ShortMessageNoReply = 1100518,
	[OriginalName("ShortMessageIsReply")]
	ShortMessageIsReply = 1100519,
	[OriginalName("ShortMessageNoReward")]
	ShortMessageNoReward = 1100520,
	[OriginalName("ShortMessageIsReward")]
	ShortMessageIsReward = 1100521,
	[OriginalName("ShortMessageNoFinish")]
	ShortMessageNoFinish = 1100522,
	[OriginalName("ErrorPhantomCollectMax")]
	ErrorPhantomCollectMax = 1100523,
	[OriginalName("ErrorPhantomCollectRepeated")]
	ErrorPhantomCollectRepeated = 1100524,
	[OriginalName("ErrorPhantomCollectLock")]
	ErrorPhantomCollectLock = 1100525,
	[OriginalName("ErrorNoSceneComp")]
	ErrorNoSceneComp = 1100526,
	[OriginalName("ErrorNewTowerIsInChallenge")]
	ErrorNewTowerIsInChallenge = 1100527,
	[OriginalName("ErrorNewTowerIsNoChallenge")]
	ErrorNewTowerIsNoChallenge = 1100528,
	[OriginalName("ErrorNewTowerLevelIdNotMatch")]
	ErrorNewTowerLevelIdNotMatch = 1100529,
	[OriginalName("ErrorNewTowerLevelNoConf")]
	ErrorNewTowerLevelNoConf = 1100530,
	[OriginalName("ErrorNewTowerCycleNoConf")]
	ErrorNewTowerCycleNoConf = 1100531,
	[OriginalName("ErrorNewTowerLevelNoData")]
	ErrorNewTowerLevelNoData = 1100532,
	[OriginalName("ErrorNewTowerNoTeamCache")]
	ErrorNewTowerNoTeamCache = 1100533,
	[OriginalName("ErrorNewTowerNoIndexTeamCache")]
	ErrorNewTowerNoIndexTeamCache = 1100534,
	[OriginalName("ErrorNewTowerScoreRewardMax")]
	ErrorNewTowerScoreRewardMax = 1100535,
	[OriginalName("ErrorNewTowerScoreNoConf")]
	ErrorNewTowerScoreNoConf = 1100536,
	[OriginalName("ErrorNewTowerScoreRepeat")]
	ErrorNewTowerScoreRepeat = 1100537,
	[OriginalName("ErrorNewTowerScoreEmpty")]
	ErrorNewTowerScoreEmpty = 1100538,
	[OriginalName("ErrorNewTowerCycleNoInTime")]
	ErrorNewTowerCycleNoInTime = 1100539,
	[OriginalName("ErrorNewTowerCurCycleNoConf")]
	ErrorNewTowerCurCycleNoConf = 1100540,
	[OriginalName("ErrorNewTowerCycleNoLevel")]
	ErrorNewTowerCycleNoLevel = 1100541,
	[OriginalName("ErrorNewTowerTeamIndexErr")]
	ErrorNewTowerTeamIndexErr = 1100542,
	[OriginalName("ErrorNewTowerTeamMax")]
	ErrorNewTowerTeamMax = 1100543,
	[OriginalName("ErrorNewTowerBuffMax")]
	ErrorNewTowerBuffMax = 1100544,
	[OriginalName("ErrorNewTowerBuffRepeat")]
	ErrorNewTowerBuffRepeat = 1100545,
	[OriginalName("ErrorNewTowerRoleRepeat")]
	ErrorNewTowerRoleRepeat = 1100546,
	[OriginalName("ErrorNewTowerRoleEmpty")]
	ErrorNewTowerRoleEmpty = 1100547,
	[OriginalName("ErrorNewTowerRoleNoMatch")]
	ErrorNewTowerRoleNoMatch = 1100548,
	[OriginalName("ErrorNewTowerRoleMax")]
	ErrorNewTowerRoleMax = 1100549,
	[OriginalName("ErrorNewTowerBuffNoMatch")]
	ErrorNewTowerBuffNoMatch = 1100550,
	[OriginalName("ErrorNewTowerRoleNoEnergy")]
	ErrorNewTowerRoleNoEnergy = 1100551,
	[OriginalName("ErrorNewTowerWaveNoInfo")]
	ErrorNewTowerWaveNoInfo = 1100552,
	[OriginalName("ErrorNewTowerWaveFinish")]
	ErrorNewTowerWaveFinish = 1100553,
	[OriginalName("ErrorShortMessageNoOpen")]
	ErrorShortMessageNoOpen = 1100554,
	[OriginalName("ErrorShortMessageOptionMax")]
	ErrorShortMessageOptionMax = 1100555,
	[OriginalName("ErrorShortMessageBubbleNoData")]
	ErrorShortMessageBubbleNoData = 1100556,
	[OriginalName("ErrorShortMessageBubbleNoConf")]
	ErrorShortMessageBubbleNoConf = 1100557,
	[OriginalName("ErrorShortMessageChatBgNoData")]
	ErrorShortMessageChatBgNoData = 1100558,
	[OriginalName("ErrorShortMessageChatBgNoConf")]
	ErrorShortMessageChatBgNoConf = 1100559,
	[OriginalName("ErrorNewTowerInstStateErr")]
	ErrorNewTowerInstStateErr = 1100560,
	[OriginalName("ErrorNewTowerRoleWeaponPhantom")]
	ErrorNewTowerRoleWeaponPhantom = 1100561,
	[OriginalName("ErrorNewTowerNoTeamData")]
	ErrorNewTowerNoTeamData = 1100562,
	[OriginalName("ErrorNewTowerNoCacheSet")]
	ErrorNewTowerNoCacheSet = 1100563,
	[OriginalName("ErrorNewTowerRoleWeaponNoMatch")]
	ErrorNewTowerRoleWeaponNoMatch = 1100564,
	[OriginalName("ErrorNewTowerRolePhantomNoMatch")]
	ErrorNewTowerRolePhantomNoMatch = 1100565,
	[OriginalName("ShortMessageOptionNoConf2")]
	ShortMessageOptionNoConf2 = 1100566,
	[OriginalName("ShortMessageOptionNoConf3")]
	ShortMessageOptionNoConf3 = 1100567,
	[OriginalName("ErrorNewTowerEntityNoFind")]
	ErrorNewTowerEntityNoFind = 1100568,
	[OriginalName("ErrorNewTowerSeasonAwardNoConf")]
	ErrorNewTowerSeasonAwardNoConf = 1100569,
	[OriginalName("ErrorNewTowerSeasonNoConf")]
	ErrorNewTowerSeasonNoConf = 1100570,
	[OriginalName("ErrorNewTowerSeasonNotOpen")]
	ErrorNewTowerSeasonNotOpen = 1100571,
	[OriginalName("ErrorNewTowerSeasonAwardRepeat")]
	ErrorNewTowerSeasonAwardRepeat = 1100572,
	[OriginalName("ErrorNewTowerSeasonAwardEmpty")]
	ErrorNewTowerSeasonAwardEmpty = 1100573,
	[OriginalName("NewTowerNoLastCycleIdReview")]
	NewTowerNoLastCycleIdReview = 1100574,
	[OriginalName("NewTowerNoActivityData")]
	NewTowerNoActivityData = 1100575,
	[OriginalName("NewTowerNoHistoryData")]
	NewTowerNoHistoryData = 1100576,
	[OriginalName("ErrorNewTowerSeasonAwardTimeout")]
	ErrorNewTowerSeasonAwardTimeout = 1100577,
	[OriginalName("RogueInstConfNoFind")]
	RogueInstConfNoFind = 1100578,
	[OriginalName("RoguePhantomLock")]
	RoguePhantomLock = 1100579,
	[OriginalName("RogueRoleLock")]
	RogueRoleLock = 1100580,
	[OriginalName("RogueHotEntryLock")]
	RogueHotEntryLock = 1100581,
	[OriginalName("KurotatoNoActivityData")]
	KurotatoNoActivityData = 1100582,
	[OriginalName("KurotatoNoActivityConf")]
	KurotatoNoActivityConf = 1100583,
	[OriginalName("KurotatoTaskLenghMax")]
	KurotatoTaskLenghMax = 1100584,
	[OriginalName("KurotatoTaskNoConf")]
	KurotatoTaskNoConf = 1100585,
	[OriginalName("KurotatoTaskNoFinish")]
	KurotatoTaskNoFinish = 1100586,
	[OriginalName("KurotatoTaskIsAward")]
	KurotatoTaskIsAward = 1100587,
	[OriginalName("KurotatoTaskRepeat")]
	KurotatoTaskRepeat = 1100588,
	[OriginalName("KurotatoTaskZero")]
	KurotatoTaskZero = 1100589,
	[OriginalName("KurotatoCanNotSaveRole")]
	KurotatoCanNotSaveRole = 1100590,
	[OriginalName("KurotatoIsSaveRole")]
	KurotatoIsSaveRole = 1100591,
	[OriginalName("KurotatoIsInInst")]
	KurotatoIsInInst = 1100592,
	[OriginalName("KurotatoNoLevelData")]
	KurotatoNoLevelData = 1100593,
	[OriginalName("KurotatoNoRoleData")]
	KurotatoNoRoleData = 1100594,
	[OriginalName("KurotatoNoRecord")]
	KurotatoNoRecord = 1100595,
	[OriginalName("KurotatoHasRecord")]
	KurotatoHasRecord = 1100596,
	[OriginalName("KurotatoRoleNoRecord")]
	KurotatoRoleNoRecord = 1100597,
	[OriginalName("KurotatoRecordLevelNotMatch")]
	KurotatoRecordLevelNotMatch = 1100598,
	[OriginalName("KurotatoRoleNotMatch")]
	KurotatoRoleNotMatch = 1100599,
	[OriginalName("HasRoguelikeProgressCanNotChangeSex")]
	HasRoguelikeProgressCanNotChangeSex = 1100600,
	[OriginalName("WeeklyFrameNoData")]
	WeeklyFrameNoData = 1100601,
	[OriginalName("WeeklyFrameScoreAwardMax")]
	WeeklyFrameScoreAwardMax = 1100602,
	[OriginalName("WeeklyFrameNotInTime")]
	WeeklyFrameNotInTime = 1100603,
	[OriginalName("WeeklyFrameNoConf")]
	WeeklyFrameNoConf = 1100604,
	[OriginalName("WeeklyFrameScoreAwardNoConf")]
	WeeklyFrameScoreAwardNoConf = 1100605,
	[OriginalName("WeeklyFrameScoreAwardGroupNotMatch")]
	WeeklyFrameScoreAwardGroupNotMatch = 1100606,
	[OriginalName("WeeklyFrameScoreAwardNotFinish")]
	WeeklyFrameScoreAwardNotFinish = 1100607,
	[OriginalName("WeeklyFrameScoreAwardTaken")]
	WeeklyFrameScoreAwardTaken = 1100608,
	[OriginalName("WeeklyFrameScoreAwardRepeat")]
	WeeklyFrameScoreAwardRepeat = 1100609,
	[OriginalName("WeeklyFrameScoreAwardZero")]
	WeeklyFrameScoreAwardZero = 1100610,
	[OriginalName("KurotatoItemLock")]
	KurotatoItemLock = 1100611,
	[OriginalName("KurotatoWeaponLock")]
	KurotatoWeaponLock = 1100612,
	[OriginalName("KurotatoLevelNotOpen")]
	KurotatoLevelNotOpen = 1100613,
	[OriginalName("HasTempRogueArchive")]
	HasTempRogueArchive = 1100614,
	[OriginalName("NoTempRogueArchive")]
	NoTempRogueArchive = 1100615,
	[OriginalName("RogueArchiveSlotErr")]
	RogueArchiveSlotErr = 1100616,
	[OriginalName("NoRogueTowerTrial")]
	NoRogueTowerTrial = 1100617,
	[OriginalName("RogueTowerTrialInstNoConf")]
	RogueTowerTrialInstNoConf = 1100618,
	[OriginalName("RogueTowerTrialNoConf")]
	RogueTowerTrialNoConf = 1100619,
	[OriginalName("RogueTowerTrialInstNoData")]
	RogueTowerTrialInstNoData = 1100620,
	[OriginalName("RogueTowerTrialInstInChallenge")]
	RogueTowerTrialInstInChallenge = 1100621,
	[OriginalName("RogueTowerTrialInstBossErr")]
	RogueTowerTrialInstBossErr = 1100622,
	[OriginalName("NoRogueArchive")]
	NoRogueArchive = 1100623,
	[OriginalName("RogueArchiveInvalid")]
	RogueArchiveInvalid = 1100624,
	[OriginalName("KurotatoStepErr1")]
	KurotatoStepErr1 = 1100625,
	[OriginalName("KurotatoStepErr2")]
	KurotatoStepErr2 = 1100626,
	[OriginalName("ErrorNewTowerAwardCantGet")]
	ErrorNewTowerAwardCantGet = 1100627,
	[OriginalName("KurotatoShopProductIsBought")]
	KurotatoShopProductIsBought = 1100628,
	[OriginalName("KurotatoShopProductAllLock")]
	KurotatoShopProductAllLock = 1100629,
	[OriginalName("ErrorShortMessageChatThemeNoData")]
	ErrorShortMessageChatThemeNoData = 1100630,
	[OriginalName("ErrorShortMessageChatThemeNoConf")]
	ErrorShortMessageChatThemeNoConf = 1100631,
	[OriginalName("ErrorShortMessageChatCharmNoData")]
	ErrorShortMessageChatCharmNoData = 1100632,
	[OriginalName("ErrorShortMessageChatCharmNoConf")]
	ErrorShortMessageChatCharmNoConf = 1100633,
	[OriginalName("RogueResLimitedRoles")]
	RogueResLimitedRoles = 1100505,
	[OriginalName("RoleTowerNoActivityData")]
	RoleTowerNoActivityData = 1100634,
	[OriginalName("RoleTowerNoActivityConf")]
	RoleTowerNoActivityConf = 1100635,
	[OriginalName("RoleTowerTaskLengthMax")]
	RoleTowerTaskLengthMax = 1100636,
	[OriginalName("RoleTowerTaskNoConf")]
	RoleTowerTaskNoConf = 1100637,
	[OriginalName("RoleTowerTaskNoFinish")]
	RoleTowerTaskNoFinish = 1100638,
	[OriginalName("RoleTowerTaskIsAward")]
	RoleTowerTaskIsAward = 1100639,
	[OriginalName("RoleTowerTaskRepeat")]
	RoleTowerTaskRepeat = 1100640,
	[OriginalName("RoleTowerTaskZero")]
	RoleTowerTaskZero = 1100641,
	[OriginalName("RoleTowerNotInLimitTime")]
	RoleTowerNotInLimitTime = 1100642,
	[OriginalName("RoleTowerContextEmpty")]
	RoleTowerContextEmpty = 1100643,
	[OriginalName("RoleTowerMultiModeNotSupported")]
	RoleTowerMultiModeNotSupported = 1100644,
	[OriginalName("RoleTowerLevelConfigNotExist")]
	RoleTowerLevelConfigNotExist = 1100645,
	[OriginalName("RoleTowerLevelNotOpen")]
	RoleTowerLevelNotOpen = 1100646,
	[OriginalName("RoleTowerNoLevelData")]
	RoleTowerNoLevelData = 1100647,
	[OriginalName("RoleTowerNoRecord")]
	RoleTowerNoRecord = 1100648,
	[OriginalName("RoleTowerRecordLevelNotMatch")]
	RoleTowerRecordLevelNotMatch = 1100649,
	[OriginalName("RoleTowerRoleCountInvalid")]
	RoleTowerRoleCountInvalid = 1100650,
	[OriginalName("RoleTowerRoleNotMatch")]
	RoleTowerRoleNotMatch = 1100651,
	[OriginalName("RoleTowerRoleRepeat")]
	RoleTowerRoleRepeat = 1100652,
	[OriginalName("RoleTowerRoleEnergyNotEnough")]
	RoleTowerRoleEnergyNotEnough = 1100653,
	[OriginalName("RoleTowerStageConfigNotExist")]
	RoleTowerStageConfigNotExist = 1100654,
	[OriginalName("RoleTowerTokenConfigNotExist")]
	RoleTowerTokenConfigNotExist = 1100655,
	[OriginalName("RoleTowerTokenActivityNotMatch")]
	RoleTowerTokenActivityNotMatch = 1100656,
	[OriginalName("ErrorNewTowerSpecialBuffNoMatch")]
	ErrorNewTowerSpecialBuffNoMatch = 1100657,
	[OriginalName("ErrorNewTowerSpecialBuffMax")]
	ErrorNewTowerSpecialBuffMax = 1100658,
	[OriginalName("ErrorNewTowerSpecialBuffNoTimes")]
	ErrorNewTowerSpecialBuffNoTimes = 1100659,
	[OriginalName("ErrorNewTowerBuffTypeConflict")]
	ErrorNewTowerBuffTypeConflict = 1100660,
	[OriginalName("ErrorNewTowerBurnRoleCountErr")]
	ErrorNewTowerBurnRoleCountErr = 1100661,
	[OriginalName("ErrorNewTowerBurnRoleNotEmpty")]
	ErrorNewTowerBurnRoleNotEmpty = 1100662,
	[OriginalName("ErrorNewTowerBurnRoleNoMatch")]
	ErrorNewTowerBurnRoleNoMatch = 1100663,
	[OriginalName("ErrorNewTowerBurnRoleNotFull")]
	ErrorNewTowerBurnRoleNotFull = 1100664,
	[OriginalName("ErrorNewTowerBurnRoleInTeam")]
	ErrorNewTowerBurnRoleInTeam = 1100665,
	[OriginalName("RoleTowerConsumeItemNotInProgress")]
	RoleTowerConsumeItemNotInProgress = 1100666,
	[OriginalName("RoleTowerConsumeItemNotUsable")]
	RoleTowerConsumeItemNotUsable = 1100667,
	[OriginalName("RoleTowerConsumeItemNotEnough")]
	RoleTowerConsumeItemNotEnough = 1100668,
	[OriginalName("RoleTowerRankRequestInCd")]
	RoleTowerRankRequestInCd = 1100669,
	[OriginalName("RoleTowerPrepareStepTypeMismatch")]
	RoleTowerPrepareStepTypeMismatch = 1100670,
	[OriginalName("RoleTowerPrepareStepAlreadyFinished")]
	RoleTowerPrepareStepAlreadyFinished = 1100671,
	[OriginalName("RoleTowerSettleStepTypeMismatch")]
	RoleTowerSettleStepTypeMismatch = 1100672,
	[OriginalName("RoleTowerTeamUpgradeStepTypeMismatch")]
	RoleTowerTeamUpgradeStepTypeMismatch = 1100673,
	[OriginalName("RoleTowerLoadSubLevelStepTypeMismatch")]
	RoleTowerLoadSubLevelStepTypeMismatch = 1100674,
	[OriginalName("RoleTowerUnsupportedStepRequest")]
	RoleTowerUnsupportedStepRequest = 1100675,
	[OriginalName("RoleTowerRequestRepeated")]
	RoleTowerRequestRepeated = 1100676,
	[OriginalName("RoleTowerRankEntranceClosed")]
	RoleTowerRankEntranceClosed = 1100687,
	[OriginalName("ErrChatNotFriendNorOnline")]
	ErrChatNotFriendNorOnline = 1200000,
	[OriginalName("ErrChatContentFilterFailed")]
	ErrChatContentFilterFailed = 1200001,
	[OriginalName("ErrChatLockState")]
	ErrChatLockState = 1200002,
	[OriginalName("ErrChatEmojiNotValid")]
	ErrChatEmojiNotValid = 1200003,
	[OriginalName("ErrChatSendTooFast")]
	ErrChatSendTooFast = 1200004,
	[OriginalName("ErrChatMuteNotValidId")]
	ErrChatMuteNotValidId = 1200005,
	[OriginalName("ErrBanChatDefault")]
	ErrBanChatDefault = 1200006,
	[OriginalName("ErrRoleQuestFuncNotOpen")]
	ErrRoleQuestFuncNotOpen = 1200007,
	[OriginalName("ErrRoleQuestMaxCount")]
	ErrRoleQuestMaxCount = 1200008,
	[OriginalName("ErrRoleQuestUnlockPointNotEnough")]
	ErrRoleQuestUnlockPointNotEnough = 1200009,
	[OriginalName("ErrDailyQuestNotFoundArea")]
	ErrDailyQuestNotFoundArea = 1200010,
	[OriginalName("ErrDailyQuestNotFoundInfluence")]
	ErrDailyQuestNotFoundInfluence = 1200011,
	[OriginalName("ErrDailyQuestRewardAlreadyGet")]
	ErrDailyQuestRewardAlreadyGet = 1200012,
	[OriginalName("ErrDailyQuestDataError")]
	ErrDailyQuestDataError = 1200013,
	[OriginalName("ErrDailyQuestCantGetReward")]
	ErrDailyQuestCantGetReward = 1200014,
	[OriginalName("ErrEntityBuffProducerStateError")]
	ErrEntityBuffProducerStateError = 1200015,
	[OriginalName("ErrEntityBuffProducerNotFound")]
	ErrEntityBuffProducerNotFound = 1200016,
	[OriginalName("ErrVoiceRemainChangeRoleNotInFormation")]
	ErrVoiceRemainChangeRoleNotInFormation = 1200017,
	[OriginalName("ErrVoiceRemainChangeRoleNotAlive")]
	ErrVoiceRemainChangeRoleNotAlive = 1200018,
	[OriginalName("ErrApplyEffectFail")]
	ErrApplyEffectFail = 1300000,
	[OriginalName("ErrOutofBattleTargetNotMonster")]
	ErrOutofBattleTargetNotMonster = 1300001,
	[OriginalName("ErrMonsterBoomEntityNotExists")]
	ErrMonsterBoomEntityNotExists = 1300002,
	[OriginalName("ErrMonsterBoomNotMonster")]
	ErrMonsterBoomNotMonster = 1300003,
	[OriginalName("ErrMonsterBoomIsDead")]
	ErrMonsterBoomIsDead = 1300004,
	[OriginalName("ErrAnimationStateSpecialFuncException")]
	ErrAnimationStateSpecialFuncException = 1300005,
	[OriginalName("ErrPayConfigNotFound")]
	ErrPayConfigNotFound = 1400000,
	[OriginalName("ErrPayCreateReceiptFail")]
	ErrPayCreateReceiptFail = 1400001,
	[OriginalName("ErrPayReceiptNotFound")]
	ErrPayReceiptNotFound = 1400002,
	[OriginalName("ErrPayReceiptPlayerIdUnMatch")]
	ErrPayReceiptPlayerIdUnMatch = 1400003,
	[OriginalName("ErrPayReceiptCannotDealClose")]
	ErrPayReceiptCannotDealClose = 1400004,
	[OriginalName("ErrPayReceiptDealCloseFail")]
	ErrPayReceiptDealCloseFail = 1400005,
	[OriginalName("ErrPayNotEnable")]
	ErrPayNotEnable = 1400006,
	[OriginalName("ErrPayDataChanged")]
	ErrPayDataChanged = 1400007,
	[OriginalName("ErrPayUpdateReceiptFail")]
	ErrPayUpdateReceiptFail = 1400008,
	[OriginalName("ErrGachaConfigNotFound")]
	ErrGachaConfigNotFound = 1400009,
	[OriginalName("ErrGachaRuleGroupConfigNotFound")]
	ErrGachaRuleGroupConfigNotFound = 1400010,
	[OriginalName("ErrGachaRulesNotFound")]
	ErrGachaRulesNotFound = 1400011,
	[OriginalName("ErrGachaTypeKnowns")]
	ErrGachaTypeKnowns = 1400012,
	[OriginalName("ErrGachaDailyTimesLimit")]
	ErrGachaDailyTimesLimit = 1400013,
	[OriginalName("ErrGachaTotalTimesLimit")]
	ErrGachaTotalTimesLimit = 1400014,
	[OriginalName("ErrGachaDailyTotalTimesLimit")]
	ErrGachaDailyTotalTimesLimit = 1400015,
	[OriginalName("ErrGachaIsNotOpen")]
	ErrGachaIsNotOpen = 1400016,
	[OriginalName("ErrGachaIsNotInOpenTime")]
	ErrGachaIsNotInOpenTime = 1400017,
	[OriginalName("ErrGachaFuncIsNotOpen")]
	ErrGachaFuncIsNotOpen = 1400018,
	[OriginalName("ErrItemExchageConfigNotFound")]
	ErrItemExchageConfigNotFound = 1400019,
	[OriginalName("ErrItemExchageDailyTimesLimit")]
	ErrItemExchageDailyTimesLimit = 1400020,
	[OriginalName("ErrItemExchangeTotalTimesLimit")]
	ErrItemExchangeTotalTimesLimit = 1400021,
	[OriginalName("ErrGachaLimitNotFound")]
	ErrGachaLimitNotFound = 1400022,
	[OriginalName("ErrGachaLimitsEmpty")]
	ErrGachaLimitsEmpty = 1400023,
	[OriginalName("ErrTextServerTimeout")]
	ErrTextServerTimeout = 1400024,
	[OriginalName("ErrTextServerResFail")]
	ErrTextServerResFail = 1400025,
	[OriginalName("ErrTextServerResEmpty")]
	ErrTextServerResEmpty = 1400026,
	[OriginalName("ErrTextServerResException")]
	ErrTextServerResException = 1400027,
	[OriginalName("ErrItemExchageParamError")]
	ErrItemExchageParamError = 1400028,
	[OriginalName("ErrBattlePassFuncIsNotOpen")]
	ErrBattlePassFuncIsNotOpen = 1400029,
	[OriginalName("ErrPayShopFuncIsNotOpen")]
	ErrPayShopFuncIsNotOpen = 1400030,
	[OriginalName("ErrGachaPoolConfigNotFound")]
	ErrGachaPoolConfigNotFound = 1400031,
	[OriginalName("ErrGachaPoolIsNotOpen")]
	ErrGachaPoolIsNotOpen = 1400032,
	[OriginalName("ErrGachaPoolIsNotInOpenTime")]
	ErrGachaPoolIsNotInOpenTime = 1400033,
	[OriginalName("ErrGachaPoolLimitNotFound")]
	ErrGachaPoolLimitNotFound = 1400034,
	[OriginalName("ErrGachaPoolNotBelongToGacha")]
	ErrGachaPoolNotBelongToGacha = 1400035,
	[OriginalName("ErrGachaUsePoolIdNotSet")]
	ErrGachaUsePoolIdNotSet = 1400036,
	[OriginalName("ErrGachaTimesNonsupport")]
	ErrGachaTimesNonsupport = 1400037,
	[OriginalName("ErrGachaFrontRuleGroupNotFinish")]
	ErrGachaFrontRuleGroupNotFinish = 1400038,
	[OriginalName("ErrGachaRuleGroupFinish")]
	ErrGachaRuleGroupFinish = 1400039,
	[OriginalName("ErrPayGiftBuyLimit")]
	ErrPayGiftBuyLimit = 1400040,
	[OriginalName("ErrPayGiftTypeUnknown")]
	ErrPayGiftTypeUnknown = 1400041,
	[OriginalName("ErrPayGiftNotInSellTime")]
	ErrPayGiftNotInSellTime = 1400042,
	[OriginalName("ErrBattlePassBuyLevelLimit")]
	ErrBattlePassBuyLevelLimit = 1400043,
	[OriginalName("ErrBattlePassBuyLevelError")]
	ErrBattlePassBuyLevelError = 1400044,
	[OriginalName("ErrJsFileNotFound")]
	ErrJsFileNotFound = 1400045,
	[OriginalName("ErrPayReceiptIsRefunded")]
	ErrPayReceiptIsRefunded = 1400046,
	[OriginalName("ErrPayReceiptIsNotPay")]
	ErrPayReceiptIsNotPay = 1400047,
	[OriginalName("ErrPayReceiptRefundFail")]
	ErrPayReceiptRefundFail = 1400048,
	[OriginalName("ErrPayGiftLocked")]
	ErrPayGiftLocked = 1400049,
	[OriginalName("ErrPayGiftBuyConditionLimit")]
	ErrPayGiftBuyConditionLimit = 1400050,
	[OriginalName("ErrMapMarkConfigIdNotExist")]
	ErrMapMarkConfigIdNotExist = 1400051,
	[OriginalName("ErrTreasureSlotMarkNotExist")]
	ErrTreasureSlotMarkNotExist = 1400052,
	[OriginalName("ErrTreasureBoxMarkNotExist")]
	ErrTreasureBoxMarkNotExist = 1400053,
	[OriginalName("ErrTreasureSlotMarkExist")]
	ErrTreasureSlotMarkExist = 1400054,
	[OriginalName("ErrMapMarkTypeNotCustom")]
	ErrMapMarkTypeNotCustom = 1400055,
	[OriginalName("ErrPayShopIsNotOpen")]
	ErrPayShopIsNotOpen = 1400056,
	[OriginalName("ErrConsumptiveActivityNotOpen")]
	ErrConsumptiveActivityNotOpen = 1400057,
	[OriginalName("ErrConsumptiveTaskNotFound")]
	ErrConsumptiveTaskNotFound = 1400058,
	[OriginalName("ErrConsumptiveTaskNotFinish")]
	ErrConsumptiveTaskNotFinish = 1400059,
	[OriginalName("ErrConsumptiveTaskRewarded")]
	ErrConsumptiveTaskRewarded = 1400060,
	[OriginalName("ErrConsumptiveActivityNotFound")]
	ErrConsumptiveActivityNotFound = 1400061,
	[OriginalName("ErrPayGiftPersonalNoPermission")]
	ErrPayGiftPersonalNoPermission = 1400062,
	[OriginalName("ErrPayGiftPersonalPermissionExpired")]
	ErrPayGiftPersonalPermissionExpired = 1400063,
	[OriginalName("ErrPayGiftNotPersonal")]
	ErrPayGiftNotPersonal = 1400064,
	[OriginalName("ErrPayGiftPersonalPermissionExist")]
	ErrPayGiftPersonalPermissionExist = 1400065,
	[OriginalName("ErrCouponId")]
	ErrCouponId = 1400066,
	[OriginalName("ErrCouponConfigNotFound")]
	ErrCouponConfigNotFound = 1400067,
	[OriginalName("ErrCouponNotEnough")]
	ErrCouponNotEnough = 1400068,
	[OriginalName("ErrCouponTargetItemNotFound")]
	ErrCouponTargetItemNotFound = 1400069,
	[OriginalName("ErrCouponTargetItemCount")]
	ErrCouponTargetItemCount = 1400070,
	[OriginalName("ErrGachaTypeNotPersonal")]
	ErrGachaTypeNotPersonal = 1400071,
	[OriginalName("ErrGachaPersonalPermissionExist")]
	ErrGachaPersonalPermissionExist = 1400072,
	[OriginalName("ErrGachaPersonalNoPermission")]
	ErrGachaPersonalNoPermission = 1400073,
	[OriginalName("ErrGachaPersonalPermissionExpired")]
	ErrGachaPersonalPermissionExpired = 1400074,
	[OriginalName("ErrPayGiftVersionConfigNotFound")]
	ErrPayGiftVersionConfigNotFound = 1400075,
	[OriginalName("ErrPayGiftSelfDefineVersionError")]
	ErrPayGiftSelfDefineVersionError = 1400076,
	[OriginalName("ErrInfoDisplayId")]
	ErrInfoDisplayId = 1500000,
	[OriginalName("ErrItemAlreadyInCd")]
	ErrItemAlreadyInCd = 1500001,
	[OriginalName("ErrCantFinAdventureConfig")]
	ErrCantFinAdventureConfig = 1500002,
	[OriginalName("ErrAdventureRewardReceived")]
	ErrAdventureRewardReceived = 1500003,
	[OriginalName("ErrAdventureTaskCache")]
	ErrAdventureTaskCache = 1500004,
	[OriginalName("ErrAdventureState")]
	ErrAdventureState = 1500005,
	[OriginalName("ErrAdventureRewardOrder")]
	ErrAdventureRewardOrder = 1500006,
	[OriginalName("ErrAdventureChapterState")]
	ErrAdventureChapterState = 1500007,
	[OriginalName("ErrCantDetectRepeat")]
	ErrCantDetectRepeat = 1500008,
	[OriginalName("ErrNotInCurrentFollowList")]
	ErrNotInCurrentFollowList = 1500009,
	[OriginalName("ErrCantDetectOtherDetectionType")]
	ErrCantDetectOtherDetectionType = 1500010,
	[OriginalName("ErrNotSelectCurrentDetectionId")]
	ErrNotSelectCurrentDetectionId = 1500011,
	[OriginalName("ErrDetectionConfigNotFound")]
	ErrDetectionConfigNotFound = 1500012,
	[OriginalName("ErrDetectionListCantBeEmpty")]
	ErrDetectionListCantBeEmpty = 1500013,
	[OriginalName("ErrCantFindAnyDetectionTarget")]
	ErrCantFindAnyDetectionTarget = 1500014,
	[OriginalName("ErrCantFindTurntableComponentEntity")]
	ErrCantFindTurntableComponentEntity = 1500015,
	[OriginalName("ErrHaveNoTurntableControlComponent")]
	ErrHaveNoTurntableControlComponent = 1500016,
	[OriginalName("ErrCantFindLevitationMagnetComponentEntity")]
	ErrCantFindLevitationMagnetComponentEntity = 1500017,
	[OriginalName("ErrHaveNoLevitaionMagnetComponent")]
	ErrHaveNoLevitaionMagnetComponent = 1500018,
	[OriginalName("ErrCantFindBoardEntity")]
	ErrCantFindBoardEntity = 1500019,
	[OriginalName("ErrCantFindPlacementEntity")]
	ErrCantFindPlacementEntity = 1500020,
	[OriginalName("ErrHaveNoPlacementComponent")]
	ErrHaveNoPlacementComponent = 1500021,
	[OriginalName("ErrCantFindBoardEntityComponent")]
	ErrCantFindBoardEntityComponent = 1500022,
	[OriginalName("ErrBoardHaveNoAnyPlacement")]
	ErrBoardHaveNoAnyPlacement = 1500023,
	[OriginalName("ErrBoardNotActiveAllGrid")]
	ErrBoardNotActiveAllGrid = 1500024,
	[OriginalName("ErrNeedBeControlledBefore")]
	ErrNeedBeControlledBefore = 1500025,
	[OriginalName("ErrPlaceFailOfAlreadyOnBoard")]
	ErrPlaceFailOfAlreadyOnBoard = 1500026,
	[OriginalName("ErrInvalidBoardPosition")]
	ErrInvalidBoardPosition = 1500027,
	[OriginalName("ErrNeedRemoveControlRelation")]
	ErrNeedRemoveControlRelation = 1500028,
	[OriginalName("ErrNotOccupyOnBoard")]
	ErrNotOccupyOnBoard = 1500029,
	[OriginalName("ErrHaveNoFillRule")]
	ErrHaveNoFillRule = 1500030,
	[OriginalName("ErrGridPosAlreadyOccupied")]
	ErrGridPosAlreadyOccupied = 1500031,
	[OriginalName("ErrHaveNoJigsawFoundationConfig")]
	ErrHaveNoJigsawFoundationConfig = 1500032,
	[OriginalName("ErrInvalidGridPos")]
	ErrInvalidGridPos = 1500033,
	[OriginalName("ErrGridPosAlreadyActive")]
	ErrGridPosAlreadyActive = 1500034,
	[OriginalName("ErrCantPlaceItemOnBoard")]
	ErrCantPlaceItemOnBoard = 1500035,
	[OriginalName("ErrNeedJigsawFoundationComponentWhenBeControlled")]
	ErrNeedJigsawFoundationComponentWhenBeControlled = 1500036,
	[OriginalName("ErrHaveNoBoardComponentConfig")]
	ErrHaveNoBoardComponentConfig = 1500037,
	[OriginalName("ErrNeedJigsawItemComponentWhenBeControlled")]
	ErrNeedJigsawItemComponentWhenBeControlled = 1500038,
	[OriginalName("ErrCantFindOriginBoardEntity")]
	ErrCantFindOriginBoardEntity = 1500039,
	[OriginalName("ErrDistanceNotInRangeBetweenEntity")]
	ErrDistanceNotInRangeBetweenEntity = 1500040,
	[OriginalName("ErrJigsawFoundationIsAlreadySilent")]
	ErrJigsawFoundationIsAlreadySilent = 1500041,
	[OriginalName("ErrCrystalEntityNotFound")]
	ErrCrystalEntityNotFound = 1500042,
	[OriginalName("ErrGachaBoardEntityNotFound")]
	ErrGachaBoardEntityNotFound = 1500043,
	[OriginalName("ErrNotCrystalEntity")]
	ErrNotCrystalEntity = 1500044,
	[OriginalName("ErrNotGachaFoundationEntity")]
	ErrNotGachaFoundationEntity = 1500045,
	[OriginalName("ErrGachaHoleIsFull")]
	ErrGachaHoleIsFull = 1500046,
	[OriginalName("ErrJigsawItemSilent")]
	ErrJigsawItemSilent = 1500047,
	[OriginalName("ErrThrowDamageConfigNotExists")]
	ErrThrowDamageConfigNotExists = 1500048,
	[OriginalName("ErrThrowDamageComponetNotExists")]
	ErrThrowDamageComponetNotExists = 1500049,
	[OriginalName("ErrEggNotMatchEggFoundation")]
	ErrEggNotMatchEggFoundation = 1500050,
	[OriginalName("ProgressBarEntityNotFound")]
	ProgressBarEntityNotFound = 1500051,
	[OriginalName("NotProgressBarEntity")]
	NotProgressBarEntity = 1500052,
	[OriginalName("ProgressBarIsSilent")]
	ProgressBarIsSilent = 1500053,
	[OriginalName("ScenePlayerInfoNotFound")]
	ScenePlayerInfoNotFound = 1500054,
	[OriginalName("PlayerNotInAnyScene")]
	PlayerNotInAnyScene = 1500055,
	[OriginalName("TeleportNotInValidDistance")]
	TeleportNotInValidDistance = 1500056,
	[OriginalName("AddMapMarkInfoLackOfTeleportParam")]
	AddMapMarkInfoLackOfTeleportParam = 1500057,
	[OriginalName("TemporaryTeleportNotExists")]
	TemporaryTeleportNotExists = 1500058,
	[OriginalName("ErrNotHostPlayer")]
	ErrNotHostPlayer = 1500059,
	[OriginalName("ErrMarkIdNotExists")]
	ErrMarkIdNotExists = 1500060,
	[OriginalName("ErrCantUpdateTemporaryTeleportMarkInfo")]
	ErrCantUpdateTemporaryTeleportMarkInfo = 1500061,
	[OriginalName("NotHostCantAddTemporaty")]
	NotHostCantAddTemporaty = 1500062,
	[OriginalName("TemporaryTeleportPosIsNotWalkable")]
	TemporaryTeleportPosIsNotWalkable = 1500063,
	[OriginalName("BadTemporaryTeleportConfig")]
	BadTemporaryTeleportConfig = 1500064,
	[OriginalName("HaveNoTemporaryTeleportComponent")]
	HaveNoTemporaryTeleportComponent = 1500065,
	[OriginalName("ErrCantDetectAtInvalidPoint")]
	ErrCantDetectAtInvalidPoint = 1500066,
	[OriginalName("ErrNotDetectionTreasureBoxBefore")]
	ErrNotDetectionTreasureBoxBefore = 1500067,
	[OriginalName("ErrJigsawFoundationIsCompleteCantModifyGridState")]
	ErrJigsawFoundationIsCompleteCantModifyGridState = 1500068,
	[OriginalName("GridIsActiveCantSwitchState")]
	GridIsActiveCantSwitchState = 1500069,
	[OriginalName("GridIsOccupiedCantSwitchState")]
	GridIsOccupiedCantSwitchState = 1500070,
	[OriginalName("ErrHaveNoBaseInfoComponent")]
	ErrHaveNoBaseInfoComponent = 1500071,
	[OriginalName("ErrHaveNoParentEntity")]
	ErrHaveNoParentEntity = 1500072,
	[OriginalName("NotRelationEntity")]
	NotRelationEntity = 1500073,
	[OriginalName("ErrLevelPlayNotRunning")]
	ErrLevelPlayNotRunning = 1500074,
	[OriginalName("ErrStateCantChangeWhenLifeCycleDestroy")]
	ErrStateCantChangeWhenLifeCycleDestroy = 1500075,
	[OriginalName("ErrRangeEntityIdNotFoundWhenForbidTempTeleport")]
	ErrRangeEntityIdNotFoundWhenForbidTempTeleport = 1500076,
	[OriginalName("TemporaryTeleportIsForbidden")]
	TemporaryTeleportIsForbidden = 1500077,
	[OriginalName("ErrGravityGearIsComplete")]
	ErrGravityGearIsComplete = 1500078,
	[OriginalName("ErrInvalidRoleWhenUpdatePassiveSkill")]
	ErrInvalidRoleWhenUpdatePassiveSkill = 1500079,
	[OriginalName("ErrInvalidRolePassiveSkillId")]
	ErrInvalidRolePassiveSkillId = 1500080,
	[OriginalName("ErrPassiveSkillNotAddBuff")]
	ErrPassiveSkillNotAddBuff = 1500081,
	[OriginalName("ErrPassiveSkillCantSpecifyBuff")]
	ErrPassiveSkillCantSpecifyBuff = 1500082,
	[OriginalName("ErrPassiveSkillAddBuffFail")]
	ErrPassiveSkillAddBuffFail = 1500083,
	[OriginalName("ErrPassiveSkillAddBulletFail")]
	ErrPassiveSkillAddBulletFail = 1500084,
	[OriginalName("ErrBuffCreatePassiveSkillFail")]
	ErrBuffCreatePassiveSkillFail = 1500085,
	[OriginalName("ErrInvalidPreContext")]
	ErrInvalidPreContext = 1500086,
	[OriginalName("ErrBadPassiveSkillId")]
	ErrBadPassiveSkillId = 1500087,
	[OriginalName("ErrPassiveSkillComponentNotFound")]
	ErrPassiveSkillComponentNotFound = 1500088,
	[OriginalName("ErrRepeatePassiveSkill")]
	ErrRepeatePassiveSkill = 1500089,
	[OriginalName("ErrBadPassiveSkillTriggerType")]
	ErrBadPassiveSkillTriggerType = 1500090,
	[OriginalName("ErrAddPassiveSkillFailOfEntityNotFound")]
	ErrAddPassiveSkillFailOfEntityNotFound = 1500091,
	[OriginalName("ErrEntityNotClientControlWhenAddPassiveSkill")]
	ErrEntityNotClientControlWhenAddPassiveSkill = 1500092,
	[OriginalName("ErrEntityNotClientControlWhenRemovePassiveSkill")]
	ErrEntityNotClientControlWhenRemovePassiveSkill = 1500093,
	[OriginalName("ErrPassiveSkillNotFoundWhenRemovePassiveSkill")]
	ErrPassiveSkillNotFoundWhenRemovePassiveSkill = 1500094,
	[OriginalName("ErrRepeatedBattleContext")]
	ErrRepeatedBattleContext = 1500095,
	[OriginalName("ErrPassiveSkillAddSkillFail")]
	ErrPassiveSkillAddSkillFail = 1500096,
	[OriginalName("ErrCombatSendPackAbnormal")]
	ErrCombatSendPackAbnormal = 1500097,
	[OriginalName("ErrContextCheckFail")]
	ErrContextCheckFail = 1500098,
	[OriginalName("ErrFsmComponentNotFound")]
	ErrFsmComponentNotFound = 1500099,
	[OriginalName("ErrFsmCreateContextFail")]
	ErrFsmCreateContextFail = 1500100,
	[OriginalName("ErrFsmStateBehaviorPreMessageCantBeZero")]
	ErrFsmStateBehaviorPreMessageCantBeZero = 1500101,
	[OriginalName("ErrFsmBehaviorCheckBattleContextFail")]
	ErrFsmBehaviorCheckBattleContextFail = 1500102,
	[OriginalName("ErrFsmPlayMontageLackPreMessage")]
	ErrFsmPlayMontageLackPreMessage = 1500103,
	[OriginalName("ErrFsmPlayMontageCheckContextFail")]
	ErrFsmPlayMontageCheckContextFail = 1500104,
	[OriginalName("ErrFsmPlayMontageConfigCheckFail")]
	ErrFsmPlayMontageConfigCheckFail = 1500105,
	[OriginalName("ErrSkillFlowNotExist")]
	ErrSkillFlowNotExist = 1500106,
	[OriginalName("ErrGetReportDataOverLimit")]
	ErrGetReportDataOverLimit = 1500107,
	[OriginalName("ErrGetReportDataTooFast")]
	ErrGetReportDataTooFast = 1500108,
	[OriginalName("ErrNotInAnyScene")]
	ErrNotInAnyScene = 1500109,
	[OriginalName("ErrAceLogDataNotFound")]
	ErrAceLogDataNotFound = 1500110,
	[OriginalName("ErrAceLogDataRepeatReport")]
	ErrAceLogDataRepeatReport = 1500111,
	[OriginalName("ErrAceInvalidLogId")]
	ErrAceInvalidLogId = 1500112,
	[OriginalName("ErrAceSceneGlobalObjNotFound")]
	ErrAceSceneGlobalObjNotFound = 1500113,
	[OriginalName("ErrAceBadParam")]
	ErrAceBadParam = 1500114,
	[OriginalName("ErrS2CConfirmIdNotExists")]
	ErrS2CconfirmIdNotExists = 1500115,
	[OriginalName("ErrPassiveSkillConfigNotFound")]
	ErrPassiveSkillConfigNotFound = 1500116,
	[OriginalName("ErrNotBehaviorController")]
	ErrNotBehaviorController = 1500117,
	[OriginalName("ErrPlayMontageFail")]
	ErrPlayMontageFail = 1500118,
	[OriginalName("ErrFightDataInConsistent")]
	ErrFightDataInConsistent = 1500119,
	[OriginalName("ErrNotInAoiSight")]
	ErrNotInAoiSight = 1500120,
	[OriginalName("ErrPassiveSkillNotOwner")]
	ErrPassiveSkillNotOwner = 1500121,
	[OriginalName("ErrReportStartFirstly")]
	ErrReportStartFirstly = 1500122,
	[OriginalName("ErrBattleEntityNotFound")]
	ErrBattleEntityNotFound = 1500123,
	[OriginalName("ErrBattleCampNotDefined")]
	ErrBattleCampNotDefined = 1500124,
	[OriginalName("ErrOtherInternalError")]
	ErrOtherInternalError = 1500125,
	[OriginalName("ErrHaventBattleComponent")]
	ErrHaventBattleComponent = 1500126,
	[OriginalName("ErrLackCombinePartInfoParam")]
	ErrLackCombinePartInfoParam = 1500127,
	[OriginalName("ErrCombinerEntityNotExists")]
	ErrCombinerEntityNotExists = 1500128,
	[OriginalName("ErrTargetEntityNotExists")]
	ErrTargetEntityNotExists = 1500129,
	[OriginalName("ErrTargetPartNotExists")]
	ErrTargetPartNotExists = 1500130,
	[OriginalName("ErrCombineComponentNotExists")]
	ErrCombineComponentNotExists = 1500131,
	[OriginalName("ErrAlreadyCombineToOtherEntity")]
	ErrAlreadyCombineToOtherEntity = 1500132,
	[OriginalName("ErrLackCombinerOffsetPos")]
	ErrLackCombinerOffsetPos = 1500133,
	[OriginalName("ErrLackCombinerOffsetRotate")]
	ErrLackCombinerOffsetRotate = 1500134,
	[OriginalName("ErrCombineEntityNotFound")]
	ErrCombineEntityNotFound = 1500135,
	[OriginalName("ErrDissolveCheckBattleContextFail")]
	ErrDissolveCheckBattleContextFail = 1500136,
	[OriginalName("ErrRepeatedRole")]
	ErrRepeatedRole = 1500137,
	[OriginalName("ErrNotStateMachineBehavior")]
	ErrNotStateMachineBehavior = 1500138,
	[OriginalName("ErrDiscardMsgWhenChangeSceneMultiMode")]
	ErrDiscardMsgWhenChangeSceneMultiMode = 1500140,
	[OriginalName("ErrMayOccurDbAbnormal")]
	ErrMayOccurDbAbnormal = 1500139,
	[OriginalName("ErrEntityLivingStatusNotifyCheckFsmPlayMontageOfFsmGroupConfigNotExists")]
	ErrEntityLivingStatusNotifyCheckFsmPlayMontageOfFsmGroupConfigNotExists = 1500141,
	[OriginalName("ErrEntityLivingStatusNotifyCheckFsmPlayMontageOfConfigNotExists")]
	ErrEntityLivingStatusNotifyCheckFsmPlayMontageOfConfigNotExists = 1500142,
	[OriginalName("ErrEntityLivingStatusNotifyCheckFsmPlayMontageFail")]
	ErrEntityLivingStatusNotifyCheckFsmPlayMontageFail = 1500143,
	[OriginalName("ErrFsmActionCheckFsmPlayMontageFail")]
	ErrFsmActionCheckFsmPlayMontageFail = 1500144,
	[OriginalName("ErrFsmActionCheckSkillFail")]
	ErrFsmActionCheckSkillFail = 1500145,
	[OriginalName("ErrFsmActionCheckBufflFail")]
	ErrFsmActionCheckBufflFail = 1500146,
	[OriginalName("ErrFsmPlayMontageCheckAnParamError")]
	ErrFsmPlayMontageCheckAnParamError = 1500147,
	[OriginalName("ErrFsmPlayMontageCheckAnMontageConfigNotFound")]
	ErrFsmPlayMontageCheckAnMontageConfigNotFound = 1500148,
	[OriginalName("ErrFsmPlayMontageCheckAnMontageFail")]
	ErrFsmPlayMontageCheckAnMontageFail = 1500149,
	[OriginalName("ErrMontageConfigNotFound")]
	ErrMontageConfigNotFound = 1500150,
	[OriginalName("ErrANConfigNotFound")]
	ErrAnconfigNotFound = 1500151,
	[OriginalName("ErrBulletConfigNotFound")]
	ErrBulletConfigNotFound = 1500152,
	[OriginalName("ErrFsmVersion")]
	ErrFsmVersion = 1500153,
	[OriginalName("ErrUpdateFightRoleRepeated")]
	ErrUpdateFightRoleRepeated = 1500154,
	[OriginalName("TrialRoleEntityOverLimit")]
	TrialRoleEntityOverLimit = 1500155,
	[OriginalName("ErrHaveNoRoleInfos")]
	ErrHaveNoRoleInfos = 1500156,
	[OriginalName("ErrTeamHaveNoAnyRoles")]
	ErrTeamHaveNoAnyRoles = 1500157,
	[OriginalName("ErrSkillMontageNotNormalMontage")]
	ErrSkillMontageNotNormalMontage = 1500158,
	[OriginalName("ErrMontageContextConfigNotFound")]
	ErrMontageContextConfigNotFound = 1500159,
	[OriginalName("ErrMontageContextCheckAnFail")]
	ErrMontageContextCheckAnFail = 1500160,
	[OriginalName("ErrLivingStatusContextCheckPlayMontageContextFail")]
	ErrLivingStatusContextCheckPlayMontageContextFail = 1500161,
	[OriginalName("ErrContextHaveNoFsmGroupConfig")]
	ErrContextHaveNoFsmGroupConfig = 1500162,
	[OriginalName("ErrLivingStatusContextFsmGroupConfigNotFound")]
	ErrLivingStatusContextFsmGroupConfigNotFound = 1500163,
	[OriginalName("ErrFsmActionCheckPlayEntityMontageFail")]
	ErrFsmActionCheckPlayEntityMontageFail = 1500164,
	[OriginalName("ErrMontageContext1CheckPlayEntityMontageFail")]
	ErrMontageContext1CheckPlayEntityMontageFail = 1500165,
	[OriginalName("ErrSkillGAHaveNoModifyCommonEnemyPro")]
	ErrSkillGahaveNoModifyCommonEnemyPro = 1500166,
	[OriginalName("ErrNotSummonEntity")]
	ErrNotSummonEntity = 1500167,
	[OriginalName("ErrSkillGAHaveNoTagId")]
	ErrSkillGahaveNoTagId = 1500168,
	[OriginalName("ErrShareBlackboardNotExists")]
	ErrShareBlackboardNotExists = 1500169,
	[OriginalName("ErrNotShareBlackboardMember")]
	ErrNotShareBlackboardMember = 1500170,
	[OriginalName("ErrShareBlackboardKvNumOverLimit")]
	ErrShareBlackboardKvNumOverLimit = 1500171,
	[OriginalName("ErrShareBlackboardRemoveKvNumOverLimit")]
	ErrShareBlackboardRemoveKvNumOverLimit = 1500172,
	[OriginalName("ErrShareBlackboardKvNumStillOverLimit")]
	ErrShareBlackboardKvNumStillOverLimit = 1500173,
	[OriginalName("ErrCantInMultiScene")]
	ErrCantInMultiScene = 1500174,
	[OriginalName("InvalidScene")]
	InvalidScene = 1500175,
	[OriginalName("ErrCombatSkillGAHandleGetEntityFailed")]
	ErrCombatSkillGahandleGetEntityFailed = 1600000,
	[OriginalName("ErrCombatMaterialHandleGetEntityFailed")]
	ErrCombatMaterialHandleGetEntityFailed = 1600001,
	[OriginalName("ErrCombatParticleHandleGetEntityFailed")]
	ErrCombatParticleHandleGetEntityFailed = 1600002,
	[OriginalName("ErrCombatPartLifeChangeEntityNotExisted")]
	ErrCombatPartLifeChangeEntityNotExisted = 1600003,
	[OriginalName("ErrCombatCreateBulletTargetNotExisted")]
	ErrCombatCreateBulletTargetNotExisted = 1600004,
	[OriginalName("ErrCombatDeleteBulletTargetNotExisted")]
	ErrCombatDeleteBulletTargetNotExisted = 1600005,
	[OriginalName("ErrCombatDeleteBulletGetEntityFailed")]
	ErrCombatDeleteBulletGetEntityFailed = 1600006,
	[OriginalName("ErrCombatBulletTargetNoExist")]
	ErrCombatBulletTargetNoExist = 1600007,
	[OriginalName("ErrPartEntityNotExisted")]
	ErrPartEntityNotExisted = 1600008,
	[OriginalName("ErrNoAiControlRights")]
	ErrNoAiControlRights = 1600009,
	[OriginalName("ErrAiHateComponent")]
	ErrAiHateComponent = 1600010,
	[OriginalName("ErrSummonerPlayerControl")]
	ErrSummonerPlayerControl = 1600011,
	[OriginalName("ErrConfDamageNotFound")]
	ErrConfDamageNotFound = 1600012,
	[OriginalName("ErrProcessDamageFailed")]
	ErrProcessDamageFailed = 1600013,
	[OriginalName("ErrInjuryFreeLandingTag")]
	ErrInjuryFreeLandingTag = 1600014,
	[OriginalName("ErrNotFindActiveGameplayEffect")]
	ErrNotFindActiveGameplayEffect = 1600015,
	[OriginalName("NotClientControlBuff")]
	NotClientControlBuff = 1600016,
	[OriginalName("ErrBuffNoEffectConf")]
	ErrBuffNoEffectConf = 1600017,
	[OriginalName("ErrBuffCannotCreateBullet")]
	ErrBuffCannotCreateBullet = 1600018,
	[OriginalName("ErrBuffCannotCreateBuff")]
	ErrBuffCannotCreateBuff = 1600019,
	[OriginalName("ErrNoBuffConf")]
	ErrNoBuffConf = 1600020,
	[OriginalName("ErrStoppedAi")]
	ErrStoppedAi = 1600021,
	[OriginalName("ErrEntityIsNotAlive")]
	ErrEntityIsNotAlive = 1600022,
	[OriginalName("ErrSummonCannotSwitchAiControl")]
	ErrSummonCannotSwitchAiControl = 1600023,
	[OriginalName("ErrAiControlNotChange")]
	ErrAiControlNotChange = 1600024,
	[OriginalName("ErrPlayerCannotControlEntity")]
	ErrPlayerCannotControlEntity = 1600025,
	[OriginalName("ErrNotFoundBuffEffect")]
	ErrNotFoundBuffEffect = 1600026,
	[OriginalName("ErrBuffEffectAuthority")]
	ErrBuffEffectAuthority = 1600027,
	[OriginalName("ErrConcomitantDestroy")]
	ErrConcomitantDestroy = 1600028,
	[OriginalName("ErrPlayerFollowersComponent")]
	ErrPlayerFollowersComponent = 1600029,
	[OriginalName("ErrBuffComponentNotExist")]
	ErrBuffComponentNotExist = 1600030,
	[OriginalName("ErrOrderApplyBuffFailed")]
	ErrOrderApplyBuffFailed = 1600031,
	[OriginalName("ErrPlayerBuff")]
	ErrPlayerBuff = 1600032,
	[OriginalName("ErrFindPathNoEndPos")]
	ErrFindPathNoEndPos = 1600033,
	[OriginalName("ErrNotGetCurRole")]
	ErrNotGetCurRole = 1600034,
	[OriginalName("ErrFindPathFailed")]
	ErrFindPathFailed = 1600035,
	[OriginalName("ErrEntityFsmMachineNotExist")]
	ErrEntityFsmMachineNotExist = 1700000,
	[OriginalName("ErrEntityFsmStateIncorrect")]
	ErrEntityFsmStateIncorrect = 1700001,
	[OriginalName("ErrIsNotAiControler")]
	ErrIsNotAiControler = 1700002,
	[OriginalName("ErrIEntityFsmCantTransit")]
	ErrIentityFsmCantTransit = 1700003,
	[OriginalName("ErrIEntityFsmTransitCondition")]
	ErrIentityFsmTransitCondition = 1700004,
	[OriginalName("ErrIEntityFsmTransitToState")]
	ErrIentityFsmTransitToState = 1700005,
	[OriginalName("ErrIEntityFsmConfirmNotExist")]
	ErrIentityFsmConfirmNotExist = 1700006,
	[OriginalName("ErrIEntityFsmConfirmNotWait")]
	ErrIentityFsmConfirmNotWait = 1700007,
	[OriginalName("ErrITest")]
	ErrItest = 1700008,
	[OriginalName("ErrITest1")]
	ErrItest1 = 1700009,
	[OriginalName("ErrITest2")]
	ErrItest2 = 1700010,
	[OriginalName("ErrIEntityFsmCondCantPass")]
	ErrIentityFsmCondCantPass = 1700011,
	[OriginalName("ErrIEntityFsmActionParamType")]
	ErrIentityFsmActionParamType = 1700012,
	[OriginalName("ErrIEntityFsmActionParam")]
	ErrIentityFsmActionParam = 1700013,
	[OriginalName("ErrIEntityFsmActionExecuted")]
	ErrIentityFsmActionExecuted = 1700014,
	[OriginalName("ErrIEntityFsmActionNotMatchState")]
	ErrIentityFsmActionNotMatchState = 1700015,
	[OriginalName("ErrSkillNotExecuting")]
	ErrSkillNotExecuting = 1700016,
	[OriginalName("ErrExecuteSkillNotMatch")]
	ErrExecuteSkillNotMatch = 1700017,
	[OriginalName("ErrBlueprintPinNotSupport")]
	ErrBlueprintPinNotSupport = 1700018,
	[OriginalName("ErrBlueprintPinNotMontage")]
	ErrBlueprintPinNotMontage = 1700019,
	[OriginalName("ErrBlueprintPinMontageIndex")]
	ErrBlueprintPinMontageIndex = 1700020,
	[OriginalName("ErrConfSkillNotExist")]
	ErrConfSkillNotExist = 1700021,
	[OriginalName("ErrSkillGANotExist")]
	ErrSkillGanotExist = 1700022,
	[OriginalName("ErrSkillGAHaveNoBuff")]
	ErrSkillGahaveNoBuff = 1700023,
	[OriginalName("ErrSkillGAHaveNoBuffId")]
	ErrSkillGahaveNoBuffId = 1700024,
	[OriginalName("ErrSkillGAHaveNoBullet")]
	ErrSkillGahaveNoBullet = 1700025,
	[OriginalName("ErrSkillGAHaveNoBulletId")]
	ErrSkillGahaveNoBulletId = 1700026,
	[OriginalName("ErrMontageNotMatchSkill")]
	ErrMontageNotMatchSkill = 1700027,
	[OriginalName("ErrMontageIndexError")]
	ErrMontageIndexError = 1700028,
	[OriginalName("ErrVisiionSkillNotEquip")]
	ErrVisiionSkillNotEquip = 1700029,
	[OriginalName("ErrSkillCD")]
	ErrSkillCd = 1700030,
	[OriginalName("ErrHaveNoBattleContext")]
	ErrHaveNoBattleContext = 1700031,
	[OriginalName("ErrContextFsmActionOnce")]
	ErrContextFsmActionOnce = 1700032,
	[OriginalName("ErrPlayMontageButNoSkill")]
	ErrPlayMontageButNoSkill = 1700033,
	[OriginalName("ErrMontageNotExist")]
	ErrMontageNotExist = 1700034,
	[OriginalName("ErrMontageNotContainBuff")]
	ErrMontageNotContainBuff = 1700035,
	[OriginalName("ErrMontageNotContainBullet")]
	ErrMontageNotContainBullet = 1700036,
	[OriginalName("ErrMontageCantBring")]
	ErrMontageCantBring = 1700037,
	[OriginalName("ErrSkillInfoParamError")]
	ErrSkillInfoParamError = 1700038,
	[OriginalName("ErrNoWorldTeam")]
	ErrNoWorldTeam = 1800000,
	[OriginalName("ErrWorldTeamNoMember")]
	ErrWorldTeamNoMember = 1800001,
	[OriginalName("ErrNoHostIs")]
	ErrNoHostIs = 1800002,
	[OriginalName("ErrNoInstId")]
	ErrNoInstId = 1800003,
	[OriginalName("ErrNoTeamInfo")]
	ErrNoTeamInfo = 1800004,
	[OriginalName("ErrHostNoTeamInfo")]
	ErrHostNoTeamInfo = 1800005,
	[OriginalName("ErrHasInMatchTeam")]
	ErrHasInMatchTeam = 1800006,
	[OriginalName("ErrNotInMatchTeam")]
	ErrNotInMatchTeam = 1800007,
	[OriginalName("ErrHostIsParam")]
	ErrHostIsParam = 1800008,
	[OriginalName("ErrMatchModeIParam")]
	ErrMatchModeIparam = 1800009,
	[OriginalName("ErrMatchTeamFull")]
	ErrMatchTeamFull = 1800010,
	[OriginalName("ErrLocalTeamCanNotOpt")]
	ErrLocalTeamCanNotOpt = 1800011,
	[OriginalName("ErrHostInLocalTeam")]
	ErrHostInLocalTeam = 1800012,
	[OriginalName("ErrNoMatchNodeId")]
	ErrNoMatchNodeId = 1800013,
	[OriginalName("ErrPlayerSceneIsNull")]
	ErrPlayerSceneIsNull = 1800014,
	[OriginalName("ErrPlayerSceneRolesNull")]
	ErrPlayerSceneRolesNull = 1800015,
	[OriginalName("ErrInvalidMatchState")]
	ErrInvalidMatchState = 1800016,
	[OriginalName("ErrRepeatedMatchState")]
	ErrRepeatedMatchState = 1800017,
	[OriginalName("ErrApplyrPlayerInMatchNotEnterMatchTeam")]
	ErrApplyrPlayerInMatchNotEnterMatchTeam = 1800018,
	[OriginalName("ErrOtherVersionLowNoOperate")]
	ErrOtherVersionLowNoOperate = 1800019,
	[OriginalName("ErrPlayerVersionLowNeedUpdate")]
	ErrPlayerVersionLowNeedUpdate = 1800020,
	[OriginalName("ErrMultiGameModeNoWorldLevelDown")]
	ErrMultiGameModeNoWorldLevelDown = 1800021,
	[OriginalName("ErrMultiGameModeNoWorldLevelRegain")]
	ErrMultiGameModeNoWorldLevelRegain = 1800022,
	[OriginalName("ErrOtherHasOnline")]
	ErrOtherHasOnline = 1800023,
	[OriginalName("SwitchRoleNotInCurrentFormation")]
	SwitchRoleNotInCurrentFormation = 1800024,
	[OriginalName("ErrNoChangeRoles")]
	ErrNoChangeRoles = 1800025,
	[OriginalName("ErrExploreSkillPullGiantMultiGame")]
	ErrExploreSkillPullGiantMultiGame = 1800026,
	[OriginalName("ErrExploreSkillPullGiantNotExist")]
	ErrExploreSkillPullGiantNotExist = 1800027,
	[OriginalName("ErrHttpRpcParam")]
	ErrHttpRpcParam = 1800028,
	[OriginalName("ErrPlayerNotInGameNode")]
	ErrPlayerNotInGameNode = 1800029,
	[OriginalName("ErrApplyJoinPlayerCurRoleIsDead")]
	ErrApplyJoinPlayerCurRoleIsDead = 1800030,
	[OriginalName("ErrPlayerCurRoleIsDeadNoJoin")]
	ErrPlayerCurRoleIsDeadNoJoin = 1800031,
	[OriginalName("ErrPlayerCurRoleIsDead")]
	ErrPlayerCurRoleIsDead = 1800032,
	[OriginalName("ErrSwitchMultiverse")]
	ErrSwitchMultiverse = 1800033,
	[OriginalName("ErrSwitchNode")]
	ErrSwitchNode = 1800034,
	[OriginalName("ErrMatchConfirmPlayerDead")]
	ErrMatchConfirmPlayerDead = 1800035,
	[OriginalName("ErrCheckPublicResourceVersionLower")]
	ErrCheckPublicResourceVersionLower = 1800036,
	[OriginalName("ErrCheckPublicResourceVersionHigher")]
	ErrCheckPublicResourceVersionHigher = 1800037,
	[OriginalName("ErrCheckPublicResourceClientVersionErr")]
	ErrCheckPublicResourceClientVersionErr = 1800038,
	[OriginalName("ErrCheckPublicResourceServerVersionErr")]
	ErrCheckPublicResourceServerVersionErr = 1800039,
	[OriginalName("ErrCheckPublicResourceClientVersionParamErr")]
	ErrCheckPublicResourceClientVersionParamErr = 1800040,
	[OriginalName("ErrCheckClientVersionNeedUpdate")]
	ErrCheckClientVersionNeedUpdate = 1800041,
	[OriginalName("ErrBranchNameNotMatch")]
	ErrBranchNameNotMatch = 1800042,
	[OriginalName("ErrMatchRpcAlready")]
	ErrMatchRpcAlready = 1800043,
	[OriginalName("ErrOtherPlayerEnterHost")]
	ErrOtherPlayerEnterHost = 1800044,
	[OriginalName("ErrPlayerEnterHost")]
	ErrPlayerEnterHost = 1800045,
	[OriginalName("ErrLevelPlayChangeSprotModeInMutile")]
	ErrLevelPlayChangeSprotModeInMutile = 1800046,
	[OriginalName("ErrMatchingNotInvite")]
	ErrMatchingNotInvite = 1800047,
	[OriginalName("ErrEnableFunctionFB")]
	ErrEnableFunctionFb = 1800048,
	[OriginalName("ErrMatchSelectTrialRole")]
	ErrMatchSelectTrialRole = 1800049,
	[OriginalName("ErrNoFindLastBigScene")]
	ErrNoFindLastBigScene = 1800050,
	[OriginalName("ErrExploreSkillCustomMultiGame")]
	ErrExploreSkillCustomMultiGame = 1800051,
	[OriginalName("ErrExploreSkillCustomNotExist")]
	ErrExploreSkillCustomNotExist = 1800052,
	[OriginalName("ErrMatchInviteMemberDead")]
	ErrMatchInviteMemberDead = 1800053,
	[OriginalName("ErrMatchAcceptInviteMemberDead")]
	ErrMatchAcceptInviteMemberDead = 1800054,
	[OriginalName("ErrNoFishBoat")]
	ErrNoFishBoat = 1800055,
	[OriginalName("ErrTemplateNotExists")]
	ErrTemplateNotExists = 1800056,
	[OriginalName("ErrDisableSubLevels")]
	ErrDisableSubLevels = 1800058,
	[OriginalName("ErrSubLevelsClientNoPermission")]
	ErrSubLevelsClientNoPermission = 1800059,
	[OriginalName("ErrExploreSkillCustomNoActions")]
	ErrExploreSkillCustomNoActions = 1800057,
	[OriginalName("ErrMatchClientVersion")]
	ErrMatchClientVersion = 1800060,
	[OriginalName("ErrCurNodeIsTainted")]
	ErrCurNodeIsTainted = 1800061,
	[OriginalName("ErrTeamMateNodeIsTainted")]
	ErrTeamMateNodeIsTainted = 1800062,
	[OriginalName("ErrMapFuctionNotOpen")]
	ErrMapFuctionNotOpen = 1800063,
	[OriginalName("ErrNotSceneOwner")]
	ErrNotSceneOwner = 1800064,
	[OriginalName("ErrLevelPlayUiListIsNull")]
	ErrLevelPlayUiListIsNull = 1800065,
	[OriginalName("ErrOpenLevelPlayNotClientUi")]
	ErrOpenLevelPlayNotClientUi = 1800066,
	[OriginalName("ErrOpenLevelPlayFailed")]
	ErrOpenLevelPlayFailed = 1800067,
	[OriginalName("ErrBlackSwordChallengeId")]
	ErrBlackSwordChallengeId = 1800068,
	[OriginalName("ErrCalabashLevelRequest")]
	ErrCalabashLevelRequest = 1900000,
	[OriginalName("ErrCalabashLevelRewardDone")]
	ErrCalabashLevelRewardDone = 1900001,
	[OriginalName("ErrCalabashLevelConfig")]
	ErrCalabashLevelConfig = 1900002,
	[OriginalName("ErrSkillTreeActiveConsume")]
	ErrSkillTreeActiveConsume = 1900003,
	[OriginalName("ErrLoadFriendData")]
	ErrLoadFriendData = 1900004,
	[OriginalName("ErrNoLoadPrivateChatData")]
	ErrNoLoadPrivateChatData = 1900005,
	[OriginalName("ErrNotInWolrd")]
	ErrNotInWolrd = 1900006,
	[OriginalName("ErrNotInGround")]
	ErrNotInGround = 1900007,
	[OriginalName("ErrInFighting")]
	ErrInFighting = 1900008,
	[OriginalName("ErrNotHaveCountryAccess")]
	ErrNotHaveCountryAccess = 1900009,
	[OriginalName("ErrSkillIsEffect")]
	ErrSkillIsEffect = 1900010,
	[OriginalName("ErrNoSoundBox")]
	ErrNoSoundBox = 1900011,
	[OriginalName("ErrConsumeNotEnough")]
	ErrConsumeNotEnough = 1900012,
	[OriginalName("ErrExploreSkillCountLimit")]
	ErrExploreSkillCountLimit = 1900013,
	[OriginalName("ErrLegalAreaNoTreasureBox")]
	ErrLegalAreaNoTreasureBox = 1900014,
	[OriginalName("ErrTreasureBoxAllActive")]
	ErrTreasureBoxAllActive = 1900015,
	[OriginalName("ExploreProgressNoCountry")]
	ExploreProgressNoCountry = 1900016,
	[OriginalName("ExploreProgressNoScoreCfg")]
	ExploreProgressNoScoreCfg = 1900017,
	[OriginalName("ExploreProgressLackProgress")]
	ExploreProgressLackProgress = 1900018,
	[OriginalName("ExploreProgressRewardDone")]
	ExploreProgressRewardDone = 1900019,
	[OriginalName("ExploreProgressNoArea")]
	ExploreProgressNoArea = 1900020,
	[OriginalName("ExploreToolNotConfirm")]
	ExploreToolNotConfirm = 1900021,
	[OriginalName("ExploreToolNotOpen")]
	ExploreToolNotOpen = 1900022,
	[OriginalName("ErrTreasureBoxPlaceFail")]
	ErrTreasureBoxPlaceFail = 1900023,
	[OriginalName("ErrTreasureBoxData")]
	ErrTreasureBoxData = 1900024,
	[OriginalName("ErrPayShopBuyCondition")]
	ErrPayShopBuyCondition = 1900025,
	[OriginalName("ErrGatherActivityData")]
	ErrGatherActivityData = 1900026,
	[OriginalName("ErrGatherTaskNoFinish")]
	ErrGatherTaskNoFinish = 1900027,
	[OriginalName("ErrHadGatherReward")]
	ErrHadGatherReward = 1900028,
	[OriginalName("ErrHadGetSharedReward")]
	ErrHadGetSharedReward = 1900029,
	[OriginalName("ErrSharedPlat")]
	ErrSharedPlat = 1900030,
	[OriginalName("ErrTowerTargetComplete")]
	ErrTowerTargetComplete = 1900031,
	[OriginalName("ErrTowerGuideRewardHad")]
	ErrTowerGuideRewardHad = 1900032,
	[OriginalName("ErrTowerGuideNoOpen")]
	ErrTowerGuideNoOpen = 1900033,
	[OriginalName("ErrTowerGuideConfig")]
	ErrTowerGuideConfig = 1900034,
	[OriginalName("ErrNewBieCourseConfig")]
	ErrNewBieCourseConfig = 1900035,
	[OriginalName("ErrNewBieCourseRewardHad")]
	ErrNewBieCourseRewardHad = 1900036,
	[OriginalName("ErrNewBieCourseLevel")]
	ErrNewBieCourseLevel = 1900037,
	[OriginalName("ErrDetectionTargetSilence")]
	ErrDetectionTargetSilence = 1900038,
	[OriginalName("ErrRoleTrialNotInit")]
	ErrRoleTrialNotInit = 1900039,
	[OriginalName("ErrRoleTrialNoFinish")]
	ErrRoleTrialNoFinish = 1900040,
	[OriginalName("ErrRoleTrialReward")]
	ErrRoleTrialReward = 1900041,
	[OriginalName("ErrRoleTrialRewardDone")]
	ErrRoleTrialRewardDone = 1900042,
	[OriginalName("ErrAdventureTaskReward")]
	ErrAdventureTaskReward = 1900043,
	[OriginalName("ErrChapterReward")]
	ErrChapterReward = 1900044,
	[OriginalName("ErrSilentFirstPassStatus")]
	ErrSilentFirstPassStatus = 1900045,
	[OriginalName("ErrSilentFirstPassReward")]
	ErrSilentFirstPassReward = 1900046,
	[OriginalName("ErrPayShopEchoRole")]
	ErrPayShopEchoRole = 1900047,
	[OriginalName("ErrPayShopEchoItemOver")]
	ErrPayShopEchoItemOver = 1900048,
	[OriginalName("ErrDailyAdventureActivityInit")]
	ErrDailyAdventureActivityInit = 1900049,
	[OriginalName("ErrDailyAdventureActivityPtEnough")]
	ErrDailyAdventureActivityPtEnough = 1900050,
	[OriginalName("ErrDailyAdventureActivityRewardDone")]
	ErrDailyAdventureActivityRewardDone = 1900051,
	[OriginalName("ErrDailyAdventureActivityRewardTake")]
	ErrDailyAdventureActivityRewardTake = 1900052,
	[OriginalName("ErrDailyAdventureActivityTaskDone")]
	ErrDailyAdventureActivityTaskDone = 1900053,
	[OriginalName("ErrRoleTrialTimeOut")]
	ErrRoleTrialTimeOut = 1900054,
	[OriginalName("ErrFriendRemarkNull")]
	ErrFriendRemarkNull = 1900055,
	[OriginalName("ErrTrackMoonRoleUnLock")]
	ErrTrackMoonRoleUnLock = 1900056,
	[OriginalName("ErrTrackMoonTrigger")]
	ErrTrackMoonTrigger = 1900057,
	[OriginalName("ErrTrackMoonBuildingUnLock")]
	ErrTrackMoonBuildingUnLock = 1900058,
	[OriginalName("ErrTrackMoonBuildingCurve")]
	ErrTrackMoonBuildingCurve = 1900059,
	[OriginalName("ErrTrackMoonBuildingLock")]
	ErrTrackMoonBuildingLock = 1900060,
	[OriginalName("ErrMoonEntrustCfg")]
	ErrMoonEntrustCfg = 1900061,
	[OriginalName("ErrMoonRoleCfg")]
	ErrMoonRoleCfg = 1900062,
	[OriginalName("ErrMoonRoleTrailCurve")]
	ErrMoonRoleTrailCurve = 1900063,
	[OriginalName("ErrMoonBuildingCfg")]
	ErrMoonBuildingCfg = 1900064,
	[OriginalName("ErrMoonItemConsume")]
	ErrMoonItemConsume = 1900065,
	[OriginalName("ErrDirtyWordDeserialize")]
	ErrDirtyWordDeserialize = 1900066,
	[OriginalName("ErrMoonTargetNoFinish")]
	ErrMoonTargetNoFinish = 1900067,
	[OriginalName("ErrMoonActivityReward")]
	ErrMoonActivityReward = 1900068,
	[OriginalName("ErrMoonActivityOpen")]
	ErrMoonActivityOpen = 1900069,
	[OriginalName("ErrCircumDoReward")]
	ErrCircumDoReward = 1900070,
	[OriginalName("ErrRetrunRewardCfg")]
	ErrRetrunRewardCfg = 1900071,
	[OriginalName("ErrRetrunRewardLevel")]
	ErrRetrunRewardLevel = 1900072,
	[OriginalName("ErrRetrunHaddone")]
	ErrRetrunHaddone = 1900073,
	[OriginalName("ErrSignRewardCfg")]
	ErrSignRewardCfg = 1900074,
	[OriginalName("ErrCircumSignHadRwd")]
	ErrCircumSignHadRwd = 1900075,
	[OriginalName("ErrCircumNoSign")]
	ErrCircumNoSign = 1900076,
	[OriginalName("ErrScoreRewardCfg")]
	ErrScoreRewardCfg = 1900077,
	[OriginalName("ErrCircumScoreHadRwd")]
	ErrCircumScoreHadRwd = 1900078,
	[OriginalName("ErrCircumScoreLack")]
	ErrCircumScoreLack = 1900079,
	[OriginalName("ErrCircumTaskNoFinish")]
	ErrCircumTaskNoFinish = 1900080,
	[OriginalName("LoginServiceInvalidToken")]
	LoginServiceInvalidToken = 1900081,
	[OriginalName("LoginFusing")]
	LoginFusing = 1900082,
	[OriginalName("LoginRateLimiterRejected")]
	LoginRateLimiterRejected = 1900083,
	[OriginalName("LoginTimeoutRejected")]
	LoginTimeoutRejected = 1900084,
	[OriginalName("AccountInputErr")]
	AccountInputErr = 1900085,
	[OriginalName("DevInvalidLoginType")]
	DevInvalidLoginType = 1900086,
	[OriginalName("GARInvalidLoginType")]
	GarinvalidLoginType = 1900087,
	[OriginalName("GARDevInvalidLoginType")]
	GardevInvalidLoginType = 1900088,
	[OriginalName("SdkserverTimeOut")]
	SdkserverTimeOut = 1900089,
	[OriginalName("ReconnectInvalidOperation")]
	ReconnectInvalidOperation = 1900090,
	[OriginalName("PbMessageAppVersionNotMatch")]
	PbMessageAppVersionNotMatch = 1900091,
	[OriginalName("ErrPluginReconnectIpWhiteList")]
	ErrPluginReconnectIpWhiteList = 1900092,
	[OriginalName("NotInUserIdWhiteListWithChannel")]
	NotInUserIdWhiteListWithChannel = 1900093,
	[OriginalName("ErrPluginReconnectChannelWhiteList")]
	ErrPluginReconnectChannelWhiteList = 1900094,
	[OriginalName("PluginPlayerLoggingIn")]
	PluginPlayerLoggingIn = 1900095,
	[OriginalName("LoginFusing2")]
	LoginFusing2 = 1900096,
	[OriginalName("SoundBoxExploreFull")]
	SoundBoxExploreFull = 1900097,
	[OriginalName("ErrMoonEntrustNoData")]
	ErrMoonEntrustNoData = 1900098,
	[OriginalName("ErrMoonMoneyNotEnough")]
	ErrMoonMoneyNotEnough = 1900099,
	[OriginalName("ErrCircumFluenceTimeIn")]
	ErrCircumFluenceTimeIn = 1900100,
	[OriginalName("DragonPoolRewardWayErr")]
	DragonPoolRewardWayErr = 1900101,
	[OriginalName("DragonPoolNoHandIn")]
	DragonPoolNoHandIn = 1900102,
	[OriginalName("WeaponSkinNoEquiped")]
	WeaponSkinNoEquiped = 1900103,
	[OriginalName("WeaponSkinDataErr")]
	WeaponSkinDataErr = 1900104,
	[OriginalName("WeaponSkinUnLockErr")]
	WeaponSkinUnLockErr = 1900105,
	[OriginalName("WeaponSkinEquipDone")]
	WeaponSkinEquipDone = 1900106,
	[OriginalName("WeaponSkinTypeErr")]
	WeaponSkinTypeErr = 1900107,
	[OriginalName("FriendOfflineMsgErr")]
	FriendOfflineMsgErr = 1900108,
	[OriginalName("FindSpringSignConfigErr")]
	FindSpringSignConfigErr = 1900109,
	[OriginalName("SpringSignDataErr")]
	SpringSignDataErr = 1900110,
	[OriginalName("SpringSignRewardDone")]
	SpringSignRewardDone = 1900111,
	[OriginalName("SpringSignRewardGetErr")]
	SpringSignRewardGetErr = 1900112,
	[OriginalName("SpringSignNoOpen")]
	SpringSignNoOpen = 1900113,
	[OriginalName("SpringSignNoTask")]
	SpringSignNoTask = 1900114,
	[OriginalName("SpringSignInviteNum")]
	SpringSignInviteNum = 1900115,
	[OriginalName("SpringSignRolePool")]
	SpringSignRolePool = 1900116,
	[OriginalName("SpringSignDrawPoolNull")]
	SpringSignDrawPoolNull = 1900117,
	[OriginalName("FarmGoldActivityNotOpen")]
	FarmGoldActivityNotOpen = 1900118,
	[OriginalName("FarmGoldActivityPointReceived")]
	FarmGoldActivityPointReceived = 1900119,
	[OriginalName("FarmGoldActivityPointNotConfig")]
	FarmGoldActivityPointNotConfig = 1900120,
	[OriginalName("FarmGoldActivityPointNotEnough")]
	FarmGoldActivityPointNotEnough = 1900121,
	[OriginalName("FarmGoldActivityLevelNoData")]
	FarmGoldActivityLevelNoData = 1900122,
	[OriginalName("FarmGoldActivityLevelReceived")]
	FarmGoldActivityLevelReceived = 1900123,
	[OriginalName("FarmGoldActivityLevelNotConfig")]
	FarmGoldActivityLevelNotConfig = 1900124,
	[OriginalName("FarmGoldActivityLevelDiffNotConfig")]
	FarmGoldActivityLevelDiffNotConfig = 1900125,
	[OriginalName("FarmGoldInstIdInValid")]
	FarmGoldInstIdInValid = 1900126,
	[OriginalName("FarmGoldVarNotExist")]
	FarmGoldVarNotExist = 1900127,
	[OriginalName("FarmGoldResultCacheNotExist")]
	FarmGoldResultCacheNotExist = 1900128,
	[OriginalName("FarmGoldInstNotOpen")]
	FarmGoldInstNotOpen = 1900129,
	[OriginalName("FarmGoldActivityLimitDataNotFind")]
	FarmGoldActivityLimitDataNotFind = 1900130,
	[OriginalName("MapTravelDataErr")]
	MapTravelDataErr = 1900131,
	[OriginalName("MapTravelConfigErr")]
	MapTravelConfigErr = 1900132,
	[OriginalName("MapTravelCannotReward")]
	MapTravelCannotReward = 1900133,
	[OriginalName("MapTravelRewardGet")]
	MapTravelRewardGet = 1900134,
	[OriginalName("MapTravelMaxLevel")]
	MapTravelMaxLevel = 1900135,
	[OriginalName("MapTravelLackExp")]
	MapTravelLackExp = 1900136,
	[OriginalName("FarmGoldLevelNotOpen")]
	FarmGoldLevelNotOpen = 1900137,
	[OriginalName("MapTravelAreaLock")]
	MapTravelAreaLock = 1900138,
	[OriginalName("MapTravelAreaConfigErr")]
	MapTravelAreaConfigErr = 1900139,
	[OriginalName("SlashAndTowerCacheErr")]
	SlashAndTowerCacheErr = 1900142,
	[OriginalName("SlashAndTowerConfigErr")]
	SlashAndTowerConfigErr = 1900143,
	[OriginalName("SlashAndTowerDataErr")]
	SlashAndTowerDataErr = 1900144,
	[OriginalName("SlashAndTowerReceivedLevelAward")]
	SlashAndTowerReceivedLevelAward = 1900145,
	[OriginalName("SlashAndTowerNotReward")]
	SlashAndTowerNotReward = 1900146,
	[OriginalName("SlashAndTowerRoleNum")]
	SlashAndTowerRoleNum = 1900147,
	[OriginalName("SlashAndTowerBuffNum")]
	SlashAndTowerBuffNum = 1900148,
	[OriginalName("SlashAndTowerBuffConfig")]
	SlashAndTowerBuffConfig = 1900149,
	[OriginalName("SlashAndTowerBuffAccess")]
	SlashAndTowerBuffAccess = 1900150,
	[OriginalName("SlashAndTowerRoleSame")]
	SlashAndTowerRoleSame = 1900151,
	[OriginalName("SlashAndTowerSeasonErr")]
	SlashAndTowerSeasonErr = 1900152,
	[OriginalName("SlashAndTowerBuffLack")]
	SlashAndTowerBuffLack = 1900153,
	[OriginalName("MapTravelLevelUpCfgErr")]
	MapTravelLevelUpCfgErr = 1900140,
	[OriginalName("MapTravelLevelCfgErr")]
	MapTravelLevelCfgErr = 1900141,
	[OriginalName("TeamParkOurTaskCfgErr")]
	TeamParkOurTaskCfgErr = 1900154,
	[OriginalName("TeamParkOurDataErr")]
	TeamParkOurDataErr = 1900155,
	[OriginalName("TeamParkOurCfgNoMatch")]
	TeamParkOurCfgNoMatch = 1900156,
	[OriginalName("TeamParkOurTaskDoing")]
	TeamParkOurTaskDoing = 1900157,
	[OriginalName("TeamParkOurTaskTaken")]
	TeamParkOurTaskTaken = 1900158,
	[OriginalName("TeamParkOurLevelLock")]
	TeamParkOurLevelLock = 1900159,
	[OriginalName("TeamParkOurFindNoLevel")]
	TeamParkOurFindNoLevel = 1900160,
	[OriginalName("SlashAndTowerRewardErr")]
	SlashAndTowerRewardErr = 1900161,
	[OriginalName("SlashAndTowerBuffSeasonErr")]
	SlashAndTowerBuffSeasonErr = 1900162,
	[OriginalName("SlashAndTowerNotOpen")]
	SlashAndTowerNotOpen = 1900163,
	[OriginalName("SlashAndTowerSeasonToCfgErr")]
	SlashAndTowerSeasonToCfgErr = 1900164,
	[OriginalName("SlashAndTowerSeasonNoUpdate")]
	SlashAndTowerSeasonNoUpdate = 1900165,
	[OriginalName("SlashAndTowerFirstNoPass")]
	SlashAndTowerFirstNoPass = 1900166,
	[OriginalName("SlashAndTowerLevelErr")]
	SlashAndTowerLevelErr = 1900167,
	[OriginalName("TeamParkMemberErr")]
	TeamParkMemberErr = 1900168,
	[OriginalName("AvignonNotOpen")]
	AvignonNotOpen = 1900172,
	[OriginalName("AvignonNotConfig")]
	AvignonNotConfig = 1900173,
	[OriginalName("AvignonTaskNotFinish")]
	AvignonTaskNotFinish = 1900174,
	[OriginalName("AvignonTaskNotData")]
	AvignonTaskNotData = 1900175,
	[OriginalName("AvignonHadReward")]
	AvignonHadReward = 1900176,
	[OriginalName("SlashAndTowerTeamErr")]
	SlashAndTowerTeamErr = 1900169,
	[OriginalName("SlashAndTowerBuffErr")]
	SlashAndTowerBuffErr = 1900170,
	[OriginalName("SeasonTowerNoMatch")]
	SeasonTowerNoMatch = 1900171,
	[OriginalName("TeamParkOurMemberErr")]
	TeamParkOurMemberErr = 1900177,
	[OriginalName("BattlePassRewardDone")]
	BattlePassRewardDone = 1900178,
	[OriginalName("SlashAndTowerAwardCfgErr")]
	SlashAndTowerAwardCfgErr = 1900179,
	[OriginalName("NoFlySkinItem")]
	NoFlySkinItem = 1900180,
	[OriginalName("FlySkinHadWear")]
	FlySkinHadWear = 1900181,
	[OriginalName("NoOldFlySkinItem")]
	NoOldFlySkinItem = 1900182,
	[OriginalName("OldFlySkinNoWear")]
	OldFlySkinNoWear = 1900183,
	[OriginalName("RoleWearNoFlySkin")]
	RoleWearNoFlySkin = 1900184,
	[OriginalName("FlySkinParaGliderNoOpen")]
	FlySkinParaGliderNoOpen = 1900185,
	[OriginalName("FlySkinSoaringWingNoOpen")]
	FlySkinSoaringWingNoOpen = 1900186,
	[OriginalName("NoRoleWearFlySkinSucc")]
	NoRoleWearFlySkinSucc = 1900187,
	[OriginalName("FlySkinItemNoConfig")]
	FlySkinItemNoConfig = 1900188,
	[OriginalName("SlashAndTowerLevelSettle")]
	SlashAndTowerLevelSettle = 1900189,
	[OriginalName("FlySkinTypeErr")]
	FlySkinTypeErr = 1900190,
	[OriginalName("FlySkinTrialRole")]
	FlySkinTrialRole = 1900191,
	[OriginalName("RegreeNotOpen")]
	RegreeNotOpen = 1900192,
	[OriginalName("RegressNoConfig")]
	RegressNoConfig = 1900193,
	[OriginalName("RegressWrongId")]
	RegressWrongId = 1900194,
	[OriginalName("NoRegressRoundData")]
	NoRegressRoundData = 1900195,
	[OriginalName("NotInRegress")]
	NotInRegress = 1900196,
	[OriginalName("AskRewardNoFinish")]
	AskRewardNoFinish = 1900197,
	[OriginalName("BirthdayNotArrived")]
	BirthdayNotArrived = 1900198,
	[OriginalName("BirthdayRoleInvalid")]
	BirthdayRoleInvalid = 1900199,
	[OriginalName("BirthdayNoCfg")]
	BirthdayNoCfg = 1900200,
	[OriginalName("HadBirthDayReward")]
	HadBirthDayReward = 1900201,
	[OriginalName("BirthdayNoReset")]
	BirthdayNoReset = 1900202,
	[OriginalName("BirthDayRewardTimeInvalid")]
	BirthDayRewardTimeInvalid = 1900203,
	[OriginalName("BirthdayMustNowYear")]
	BirthdayMustNowYear = 1900204,
	[OriginalName("BirthDayNotOpen")]
	BirthDayNotOpen = 1900205,
	[OriginalName("BirthDayRewardNotFinish")]
	BirthDayRewardNotFinish = 1900206,
	[OriginalName("BirthdayRoleDone")]
	BirthdayRoleDone = 1900207,
	[OriginalName("MoraleNoRewardGet")]
	MoraleNoRewardGet = 1900208,
	[OriginalName("FloroNoRanchData")]
	FloroNoRanchData = 1900209,
	[OriginalName("FloroNoRanchTech")]
	FloroNoRanchTech = 1900210,
	[OriginalName("FloroTechUnLock")]
	FloroTechUnLock = 1900211,
	[OriginalName("FloroPreNodeLock")]
	FloroPreNodeLock = 1900212,
	[OriginalName("FloroTechPoint")]
	FloroTechPoint = 1900213,
	[OriginalName("FloroNoFindActivityTask")]
	FloroNoFindActivityTask = 1900214,
	[OriginalName("FloroNoFindTaskCfg")]
	FloroNoFindTaskCfg = 1900215,
	[OriginalName("FloroTaskIsRunning")]
	FloroTaskIsRunning = 1900216,
	[OriginalName("FloroTaskInValidTime")]
	FloroTaskInValidTime = 1900217,
	[OriginalName("FloroRewardDone")]
	FloroRewardDone = 1900218,
	[OriginalName("FloroMilestoneNoFind")]
	FloroMilestoneNoFind = 1900219,
	[OriginalName("FloroDropNoFind")]
	FloroDropNoFind = 1900220,
	[OriginalName("FloroNoReward")]
	FloroNoReward = 1900221,
	[OriginalName("FloroActivityParamErr")]
	FloroActivityParamErr = 1900222,
	[OriginalName("ConditionTimeOut")]
	ConditionTimeOut = 1900223,
	[OriginalName("ConditionModuleErr")]
	ConditionModuleErr = 1900224,
	[OriginalName("ConditionGroupIdErr")]
	ConditionGroupIdErr = 1900225,
	[OriginalName("ConditionRegisterFail")]
	ConditionRegisterFail = 1900226,
	[OriginalName("FloroRanchSetAgain")]
	FloroRanchSetAgain = 1900227,
	[OriginalName("MoonPhaseNoOpen")]
	MoonPhaseNoOpen = 1900228,
	[OriginalName("MoonPhaseNoCount")]
	MoonPhaseNoCount = 1900229,
	[OriginalName("ErrRandomDone")]
	ErrRandomDone = 1900230,
	[OriginalName("PhaseMoonRandomErr")]
	PhaseMoonRandomErr = 1900231,
	[OriginalName("PhaseMoonCfgErr")]
	PhaseMoonCfgErr = 1900232,
	[OriginalName("MoonLabelErr")]
	MoonLabelErr = 1900233,
	[OriginalName("MoonPhaseRewardErr")]
	MoonPhaseRewardErr = 1900234,
	[OriginalName("MoonPhaseRewardDone")]
	MoonPhaseRewardDone = 1900235,
	[OriginalName("PhaseMoonItemErr")]
	PhaseMoonItemErr = 1900236,
	[OriginalName("MoonPhaseBuffFail")]
	MoonPhaseBuffFail = 1900237,
	[OriginalName("CoopRoleMaxLevelErr")]
	CoopRoleMaxLevelErr = 1900238,
	[OriginalName("CoopRoleNoUnLock")]
	CoopRoleNoUnLock = 1900239,
	[OriginalName("CoopRoleSpRewradErr")]
	CoopRoleSpRewradErr = 1900240,
	[OriginalName("CoopRoleRewardErr")]
	CoopRoleRewardErr = 1900241,
	[OriginalName("NoRewardCanGain")]
	NoRewardCanGain = 1900242,
	[OriginalName("CoopRoleDataErr")]
	CoopRoleDataErr = 1900243,
	[OriginalName("CoopIdErr")]
	CoopIdErr = 1900244,
	[OriginalName("MotorcycleMotorIpErr")]
	MotorcycleMotorIpErr = 1900245,
	[OriginalName("MotorcycleRewardEmpty")]
	MotorcycleRewardEmpty = 1900246,
	[OriginalName("RoadBookNotData")]
	RoadBookNotData = 1900247,
	[OriginalName("RoadBookNotInOpen")]
	RoadBookNotInOpen = 1900248,
	[OriginalName("RoadBookTaskCannotReward")]
	RoadBookTaskCannotReward = 1900249,
	[OriginalName("RoadBookRewardHad")]
	RoadBookRewardHad = 1900250,
	[OriginalName("RoadBookOverMaxLevel")]
	RoadBookOverMaxLevel = 1900251,
	[OriginalName("RoadBookCfgErr")]
	RoadBookCfgErr = 1900252,
	[OriginalName("RoadBookTaskLock")]
	RoadBookTaskLock = 1900253,
	[OriginalName("RoadBookChallengeScoreErr")]
	RoadBookChallengeScoreErr = 1900254,
	[OriginalName("RoadBookDuplicateReward")]
	RoadBookDuplicateReward = 1900255,
	[OriginalName("RoadBookNoRewardGet")]
	RoadBookNoRewardGet = 1900256,
	[OriginalName("GuessJokerLevelErr")]
	GuessJokerLevelErr = 1900257,
	[OriginalName("GuessJokerNotInScene")]
	GuessJokerNotInScene = 1900258,
	[OriginalName("GuessJokerNotGameObj")]
	GuessJokerNotGameObj = 1900259,
	[OriginalName("GuessJokerPlayCardErr")]
	GuessJokerPlayCardErr = 1900260,
	[OriginalName("GuessJokerActionPhaseErr")]
	GuessJokerActionPhaseErr = 1900261,
	[OriginalName("GuessJokerDeckErr")]
	GuessJokerDeckErr = 1900262,
	[OriginalName("GuessJokerNoHandCard")]
	GuessJokerNoHandCard = 1900263,
	[OriginalName("GuessJokerBanCard")]
	GuessJokerBanCard = 1900264,
	[OriginalName("GuessJokerOnlyPair")]
	GuessJokerOnlyPair = 1900265,
	[OriginalName("GuessJokerPairAll")]
	GuessJokerPairAll = 1900266,
	[OriginalName("GuessJokerCardRefuse")]
	GuessJokerCardRefuse = 1900267,
	[OriginalName("GuessJokerDrawCardErr")]
	GuessJokerDrawCardErr = 1900268,
	[OriginalName("JokerSkillTriggerFail")]
	JokerSkillTriggerFail = 1900269,
	[OriginalName("JokerSkillNoConfig")]
	JokerSkillNoConfig = 1900270,
	[OriginalName("JokerSkillOwnerErr")]
	JokerSkillOwnerErr = 1900271,
	[OriginalName("GuessJokerPlayCardOver")]
	GuessJokerPlayCardOver = 1900272,
	[OriginalName("GuessJokerPlayCardAgain")]
	GuessJokerPlayCardAgain = 1900273,
	[OriginalName("JokerGuessLevelLock")]
	JokerGuessLevelLock = 1900274,
	[OriginalName("JokerGuessPreLevelLock")]
	JokerGuessPreLevelLock = 1900275,
	[OriginalName("GuessJokerInitErr")]
	GuessJokerInitErr = 1900276,
	[OriginalName("NoDrinkRequireListConfig")]
	NoDrinkRequireListConfig = 1900277,
	[OriginalName("DrinkBaseCountError")]
	DrinkBaseCountError = 1900278,
	[OriginalName("DrinkBaseNoConfig")]
	DrinkBaseNoConfig = 1900279,
	[OriginalName("DrinkBatchingCountErr")]
	DrinkBatchingCountErr = 1900280,
	[OriginalName("DrinkBatchingConfigErr")]
	DrinkBatchingConfigErr = 1900281,
	[OriginalName("DrinkOrnaNoConfig")]
	DrinkOrnaNoConfig = 1900282,
	[OriginalName("DrinkRoleLikeNoConfig")]
	DrinkRoleLikeNoConfig = 1900283,
	[OriginalName("DrinkLikePointErr")]
	DrinkLikePointErr = 1900284,
	[OriginalName("GuessJokerScriptPlayErr")]
	GuessJokerScriptPlayErr = 1900285,
	[OriginalName("GuessJokerScriptDrawErr")]
	GuessJokerScriptDrawErr = 1900286,
	[OriginalName("GuessJokerNoPlayerWait")]
	GuessJokerNoPlayerWait = 1900287,
	[OriginalName("GuessJokerSkillUseOver")]
	GuessJokerSkillUseOver = 1900288,
	[OriginalName("DrinkBatchingRepeate")]
	DrinkBatchingRepeate = 1900289,
	[OriginalName("SpringFestivalNoReward")]
	SpringFestivalNoReward = 1900290,
	[OriginalName("SpringFestivalDropNoFind")]
	SpringFestivalDropNoFind = 1900291,
	[OriginalName("SpringFestivalTaskRunning")]
	SpringFestivalTaskRunning = 1900292,
	[OriginalName("SpringFestivalHadReward")]
	SpringFestivalHadReward = 1900293,
	[OriginalName("SpringFestivalActivityIdErr")]
	SpringFestivalActivityIdErr = 1900294,
	[OriginalName("SpringFestivalTaskFindErr")]
	SpringFestivalTaskFindErr = 1900295,
	[OriginalName("SpringFestivalNoActivityCfg")]
	SpringFestivalNoActivityCfg = 1900296,
	[OriginalName("SpringFestivalParamCountErr")]
	SpringFestivalParamCountErr = 1900297,
	[OriginalName("SpringFestivalParamAgainErr")]
	SpringFestivalParamAgainErr = 1900298,
	[OriginalName("PayShopGoodsIdRepeatErr")]
	PayShopGoodsIdRepeatErr = 1900299,
	[OriginalName("PayShopBindActivityErr")]
	PayShopBindActivityErr = 1900300,
	[OriginalName("PayShopActivityFromErr")]
	PayShopActivityFromErr = 1900301,
	[OriginalName("PayShopFromErr")]
	PayShopFromErr = 1900302,
	[OriginalName("ErrPayShopGoodsTypeCountOverFlow")]
	ErrPayShopGoodsTypeCountOverFlow = 1900303,
	[OriginalName("ErrPayShopTotalCountOverFlow")]
	ErrPayShopTotalCountOverFlow = 1900304,
	[OriginalName("ErrRegressDevelopTask")]
	ErrRegressDevelopTask = 1900305,
	[OriginalName("ErrRegressVersion")]
	ErrRegressVersion = 1900306,
	[OriginalName("DrinksLevelLock")]
	DrinksLevelLock = 1900307,
	[OriginalName("DrinksRoleInviteErr")]
	DrinksRoleInviteErr = 1900308,
	[OriginalName("DrinksNoRoleData")]
	DrinksNoRoleData = 1900309,
	[OriginalName("GuessJokerTraceOver")]
	GuessJokerTraceOver = 1900310,
	[OriginalName("GuessJokerDataErr")]
	GuessJokerDataErr = 1900311,
	[OriginalName("GuessJokerTaskRunning")]
	GuessJokerTaskRunning = 1900312,
	[OriginalName("GuessJokerTaskDone")]
	GuessJokerTaskDone = 1900313,
	[OriginalName("DrinksRewardTaskRunning")]
	DrinksRewardTaskRunning = 1900314,
	[OriginalName("DrinksRewardTaskDone")]
	DrinksRewardTaskDone = 1900315,
	[OriginalName("CoopReqLenthOver")]
	CoopReqLenthOver = 1900316,
	[OriginalName("CoopRewardIdErr")]
	CoopRewardIdErr = 1900317,
	[OriginalName("CoopRewardConfigNotFind")]
	CoopRewardConfigNotFind = 1900318,
	[OriginalName("CoopRewardDiff")]
	CoopRewardDiff = 1900319,
	[OriginalName("CoopActivityDataErr")]
	CoopActivityDataErr = 1900320,
	[OriginalName("CoopRewardDone")]
	CoopRewardDone = 1900321,
	[OriginalName("CoopRewardNoFinish")]
	CoopRewardNoFinish = 1900322,
	[OriginalName("CoopItemDropErr")]
	CoopItemDropErr = 1900323,
	[OriginalName("CoopItemDropErr2")]
	CoopItemDropErr2 = 1900324,
	[OriginalName("PinballParamLimitOver")]
	PinballParamLimitOver = 1900325,
	[OriginalName("PinballTaskConfigLoss")]
	PinballTaskConfigLoss = 1900326,
	[OriginalName("PinballActivityErr")]
	PinballActivityErr = 1900327,
	[OriginalName("PinballActivityHadReward")]
	PinballActivityHadReward = 1900328,
	[OriginalName("PinballActivityTaskRunning")]
	PinballActivityTaskRunning = 1900329,
	[OriginalName("PinballActivityTaskDropNoFind")]
	PinballActivityTaskDropNoFind = 1900330,
	[OriginalName("PinballActivityTaskParamAgainErr")]
	PinballActivityTaskParamAgainErr = 1900331,
	[OriginalName("PinballActivityTaskNoReward")]
	PinballActivityTaskNoReward = 1900332,
	[OriginalName("PinballRoleAddLevelErr")]
	PinballRoleAddLevelErr = 1900333,
	[OriginalName("PinballRoleConfigLoss")]
	PinballRoleConfigLoss = 1900334,
	[OriginalName("PinballRoleDataLoss")]
	PinballRoleDataLoss = 1900335,
	[OriginalName("PinballRoleDataMaxLvLoss")]
	PinballRoleDataMaxLvLoss = 1900336,
	[OriginalName("PinballRoleMaxLvErr")]
	PinballRoleMaxLvErr = 1900337,
	[OriginalName("PinballActivityConfigLoss")]
	PinballActivityConfigLoss = 1900338,
	[OriginalName("PinballRoleExpItemLack")]
	PinballRoleExpItemLack = 1900339,
	[OriginalName("PinballWeaponIsTrail")]
	PinballWeaponIsTrail = 1900340,
	[OriginalName("PinballWeaponNoExist")]
	PinballWeaponNoExist = 1900341,
	[OriginalName("PinballWeaponConfigNoExist")]
	PinballWeaponConfigNoExist = 1900342,
	[OriginalName("PinballRoleNoExist")]
	PinballRoleNoExist = 1900343,
	[OriginalName("PinballRoleConfigNoExist")]
	PinballRoleConfigNoExist = 1900344,
	[OriginalName("PinballWeaponRoleMismatch")]
	PinballWeaponRoleMismatch = 1900345,
	[OriginalName("PinballPersonWeaponChangeErr")]
	PinballPersonWeaponChangeErr = 1900346,
	[OriginalName("PinballWearRepeat")]
	PinballWearRepeat = 1900347,
	[OriginalName("PinballWeaponOverLimit")]
	PinballWeaponOverLimit = 1900348,
	[OriginalName("PinballWeaponRepeat")]
	PinballWeaponRepeat = 1900349,
	[OriginalName("PinballWeaponLock")]
	PinballWeaponLock = 1900350,
	[OriginalName("PinballWeaponIsEquip")]
	PinballWeaponIsEquip = 1900351,
	[OriginalName("PinballWeaponNoDel")]
	PinballWeaponNoDel = 1900352,
	[OriginalName("ActivityRewardParamOver")]
	ActivityRewardParamOver = 1900353,
	[OriginalName("ActivityNotSame")]
	ActivityNotSame = 1900354,
	[OriginalName("ActivityRewardDropErr")]
	ActivityRewardDropErr = 1900355,
	[OriginalName("ActivityNoRewardCanGet")]
	ActivityNoRewardCanGet = 1900356,
	[OriginalName("ActivityTaskTimeErr")]
	ActivityTaskTimeErr = 1900357,
	[OriginalName("ActivityTaskRewardRepeat")]
	ActivityTaskRewardRepeat = 1900358,
	[OriginalName("ActivityDataNotFind")]
	ActivityDataNotFind = 1900359,
	[OriginalName("PinballWeaponInitErr")]
	PinballWeaponInitErr = 1900360,
	[OriginalName("PinballNoFriend")]
	PinballNoFriend = 1900361,
	[OriginalName("PinballTowerRankCd")]
	PinballTowerRankCd = 1900362,
	[OriginalName("PinballRankDataEmpty")]
	PinballRankDataEmpty = 1900363,
	[OriginalName("PinballLevelLock")]
	PinballLevelLock = 1900364,
	[OriginalName("PinballDailyInstErr")]
	PinballDailyInstErr = 1900365,
	[OriginalName("PinballRoleNotOpen")]
	PinballRoleNotOpen = 1900366,
	[OriginalName("PinballDailyNotOpen")]
	PinballDailyNotOpen = 1900367,
	[OriginalName("PinballWeaponPersonMismatch")]
	PinballWeaponPersonMismatch = 1900368,
	[OriginalName("NoRoleVoiceDataSet")]
	NoRoleVoiceDataSet = 1900369,
	[OriginalName("RoleVoiceSettingParamOver")]
	RoleVoiceSettingParamOver = 1900370,
	[OriginalName("RoleVoiceParamRepeat")]
	RoleVoiceParamRepeat = 1900371,
	[OriginalName("PlayerUsingSkill")]
	PlayerUsingSkill = 1900372,
	[OriginalName("PlayerClimbing")]
	PlayerClimbing = 1900373,
	[OriginalName("PlayerInWater")]
	PlayerInWater = 1900374,
	[OriginalName("PlayerInAir")]
	PlayerInAir = 1900375,
	[OriginalName("OnlineMotorLevelLock")]
	OnlineMotorLevelLock = 1900376,
	[OriginalName("OnlineMotorMemberErr")]
	OnlineMotorMemberErr = 1900377,
	[OriginalName("OnlineMotorMemberActivityClose")]
	OnlineMotorMemberActivityClose = 1900378,
	[OriginalName("RealmBetweenOverMaxLevel")]
	RealmBetweenOverMaxLevel = 1900379,
	[OriginalName("ActivityTaskLock")]
	ActivityTaskLock = 1900380,
	[OriginalName("ErrRecallItemBagItemTypeNotSupport")]
	ErrRecallItemBagItemTypeNotSupport = 1900381,
	[OriginalName("ErrRecallItemBagFull")]
	ErrRecallItemBagFull = 1900382,
	[OriginalName("ActivityPlayingCanNotDissolve")]
	ActivityPlayingCanNotDissolve = 1900383,
	[OriginalName("ErrRecallActionNotSupport")]
	ErrRecallActionNotSupport = 1900384,
	[OriginalName("ErrAdventureSilentCtxNull")]
	ErrAdventureSilentCtxNull = 1900385,
	[OriginalName("ErrAdventureSilentId")]
	ErrAdventureSilentId = 1900386,
	[OriginalName("RoverRogueTalentAlreadyUnlock")]
	RoverRogueTalentAlreadyUnlock = 1900387,
	[OriginalName("RoverRoguePreTalentNotUnlock")]
	RoverRoguePreTalentNotUnlock = 1900388,
	[OriginalName("RoverRogueTalentConditionNotFinish")]
	RoverRogueTalentConditionNotFinish = 1900389,
	[OriginalName("ErrMailFavoriteCannotDelete")]
	ErrMailFavoriteCannotDelete = 1900390,
	[OriginalName("ErrMailFavoriteNeedRead")]
	ErrMailFavoriteNeedRead = 1900391,
	[OriginalName("ErrMailFavoriteNeedTake")]
	ErrMailFavoriteNeedTake = 1900392,
	[OriginalName("ErrMailFavoriteFull")]
	ErrMailFavoriteFull = 1900393,
	[OriginalName("ErrPhantomItemUse")]
	ErrPhantomItemUse = 1900394,
	[OriginalName("ErrRoleTrailItemUse")]
	ErrRoleTrailItemUse = 1900395,
	[OriginalName("ErrInFlowItemUse")]
	ErrInFlowItemUse = 1900396,
	[OriginalName("ErrInVehicleItemUse")]
	ErrInVehicleItemUse = 1900397,
	[OriginalName("ErrZitherNoMainRoleInFormation")]
	ErrZitherNoMainRoleInFormation = 1900398,
	[OriginalName("ErrTrialFollowShooterItemUse")]
	ErrTrialFollowShooterItemUse = 1900399,
	[OriginalName("ErrMainRoleVoiceRoleId")]
	ErrMainRoleVoiceRoleId = 1900400,
	[OriginalName("ErrTrackMoonNotInRecall")]
	ErrTrackMoonNotInRecall = 1900401,
	[OriginalName("MatchThreeRoleLock")]
	MatchThreeRoleLock = 1900402,
	[OriginalName("ErrMatchThreeScoreInvalid")]
	ErrMatchThreeScoreInvalid = 1900403,
	[OriginalName("ErrMatchThreeHourGlassInvalid")]
	ErrMatchThreeHourGlassInvalid = 1900404,
	[OriginalName("ErrMatchThreeBottleInvalid")]
	ErrMatchThreeBottleInvalid = 1900405,
	[OriginalName("ErrMatchThreeRecordTypeMismatch")]
	ErrMatchThreeRecordTypeMismatch = 1900406,
	[OriginalName("CameraModeNotOpen")]
	CameraModeNotOpen = 1900407,
	[OriginalName("ErrItemUseBanned")]
	ErrItemUseBanned = 1900408,
	[OriginalName("ErrItemUseMainRoleDead")]
	ErrItemUseMainRoleDead = 1900409,
	[OriginalName("ErrWaitingOtherJoinBanUse")]
	ErrWaitingOtherJoinBanUse = 1900410,
	[OriginalName("ErrPhantomSelfPortrait")]
	ErrPhantomSelfPortrait = 1900411,
	[OriginalName("ErrRoleTrailSelfPortrait")]
	ErrRoleTrailSelfPortrait = 1900412,
	[OriginalName("ErrPlayerStateSelfPortrait")]
	ErrPlayerStateSelfPortrait = 1900413,
	[OriginalName("ErrMainRoleDeadSelfPortrait")]
	ErrMainRoleDeadSelfPortrait = 1900414,
	[OriginalName("ErrInFlowSelfPortrait")]
	ErrInFlowSelfPortrait = 1900415,
	[OriginalName("ErrInVehicleSelfPortrait")]
	ErrInVehicleSelfPortrait = 1900416,
	[OriginalName("ErrMainRoleActiveSelfPortrait")]
	ErrMainRoleActiveSelfPortrait = 1900417,
	[OriginalName("ErrZitherItemUse")]
	ErrZitherItemUse = 1900418,
	[OriginalName("InTeleportItemUse")]
	InTeleportItemUse = 1900419,
	[OriginalName("IsMatchingItemUse")]
	IsMatchingItemUse = 1900420,
	[OriginalName("InTeleportSelfPortrait")]
	InTeleportSelfPortrait = 1900421,
	[OriginalName("IsMatchingSelfPortrait")]
	IsMatchingSelfPortrait = 1900422,
	[OriginalName("MechaLocked")]
	MechaLocked = 1900423,
	[OriginalName("MechaModelCfgNotFound")]
	MechaModelCfgNotFound = 1900424,
	[OriginalName("MechaModelNotOwned")]
	MechaModelNotOwned = 1900425,
	[OriginalName("MechaPartCfgNotFound")]
	MechaPartCfgNotFound = 1900426,
	[OriginalName("MechaPartNotOwned")]
	MechaPartNotOwned = 1900427,
	[OriginalName("MechaPartLimitModel")]
	MechaPartLimitModel = 1900428,
	[OriginalName("MechaPartConflict")]
	MechaPartConflict = 1900429,
	[OriginalName("MechaPartNotSupportChroma")]
	MechaPartNotSupportChroma = 1900430,
	[OriginalName("MechaDyeColorCfgNotFound")]
	MechaDyeColorCfgNotFound = 1900431,
	[OriginalName("MechaDyeColorNotOwned")]
	MechaDyeColorNotOwned = 1900432,
	[OriginalName("MechaDyeColorLimitModel")]
	MechaDyeColorLimitModel = 1900433,
	[OriginalName("MechaDyeColorLimitPart")]
	MechaDyeColorLimitPart = 1900434,
	[OriginalName("MechaDyeColorConflict")]
	MechaDyeColorConflict = 1900435,
	[OriginalName("MechaChromaCfgNotFound")]
	MechaChromaCfgNotFound = 1900436,
	[OriginalName("MechaChromaNotOwned")]
	MechaChromaNotOwned = 1900437,
	[OriginalName("MechaChromaLimitModel")]
	MechaChromaLimitModel = 1900438,
	[OriginalName("MechaChromaLimitPart")]
	MechaChromaLimitPart = 1900439,
	[OriginalName("MechaPaintConflict")]
	MechaPaintConflict = 1900440,
	[OriginalName("MechaPresetCfgNotFound")]
	MechaPresetCfgNotFound = 1900441,
	[OriginalName("MechaPresetNotFound")]
	MechaPresetNotFound = 1900442,
	[OriginalName("MechaPresetMax")]
	MechaPresetMax = 1900443,
	[OriginalName("MechaPresetNameInvalid")]
	MechaPresetNameInvalid = 1900444,
	[OriginalName("MechaPresetItemNotOwned")]
	MechaPresetItemNotOwned = 1900445,
	[OriginalName("MechaChromaConflict")]
	MechaChromaConflict = 1900446,
	[OriginalName("MechaLevelCfgNotFound")]
	MechaLevelCfgNotFound = 1900447,
	[OriginalName("MechaLevelMax")]
	MechaLevelMax = 1900448,
	[OriginalName("MechaLevelNotEnough")]
	MechaLevelNotEnough = 1900449,
	[OriginalName("MechaSkillCfgNotFound")]
	MechaSkillCfgNotFound = 1900450,
	[OriginalName("MechaSkillNotUpgradable")]
	MechaSkillNotUpgradable = 1900451,
	[OriginalName("MechaSkillLevelMax")]
	MechaSkillLevelMax = 1900452,
	[OriginalName("MechaSkillLevelCfgNotFound")]
	MechaSkillLevelCfgNotFound = 1900453,
	[OriginalName("ArchipelagoOverMaxLevel")]
	ArchipelagoOverMaxLevel = 1900454,
	[OriginalName("ArchipelagoActivityMismatch")]
	ArchipelagoActivityMismatch = 1900455,
	[OriginalName("MechaFuncNotOpen")]
	MechaFuncNotOpen = 1900456,
	[OriginalName("MechaLevelConfigNotFound")]
	MechaLevelConfigNotFound = 1900457,
	[OriginalName("MechaSkillConfigNotFound")]
	MechaSkillConfigNotFound = 1900458,
	[OriginalName("MechaSkillNotFound")]
	MechaSkillNotFound = 1900459,
	[OriginalName("ErrRecallItemUseFail")]
	ErrRecallItemUseFail = 1900460,
	[OriginalName("ErrRecallItemUseTypeNotSupport")]
	ErrRecallItemUseTypeNotSupport = 1900461,
	[OriginalName("ErrRecallItemTypeNotSupport")]
	ErrRecallItemTypeNotSupport = 1900462,
	[OriginalName("ErrRecallItemCountInvalid")]
	ErrRecallItemCountInvalid = 1900463,
	[OriginalName("ErrRecallItemCanNotUse")]
	ErrRecallItemCanNotUse = 1900464,
	[OriginalName("MechaChromaDisabledByPart")]
	MechaChromaDisabledByPart = 1900465,
	[OriginalName("MechaDyeColorDisabledByPart")]
	MechaDyeColorDisabledByPart = 1900466,
	[OriginalName("ErrWaitingOtherJoinSelfPortrait")]
	ErrWaitingOtherJoinSelfPortrait = 1900467,
	[OriginalName("MechaPartNotSupportDyeColor")]
	MechaPartNotSupportDyeColor = 1900468,
	[OriginalName("MechaModelBanDiyPartType")]
	MechaModelBanDiyPartType = 1900469,
	[OriginalName("MechaStuntCfgNotFound")]
	MechaStuntCfgNotFound = 1900470,
	[OriginalName("MechaStuntNotOwned")]
	MechaStuntNotOwned = 1900471,
	[OriginalName("PresetNameIsEmpty")]
	PresetNameIsEmpty = 1900477,
	[OriginalName("MechaSkillNotMatch")]
	MechaSkillNotMatch = 1900478,
	[OriginalName("MechaDiyItemRemovedLogout")]
	MechaDiyItemRemovedLogout = 1900480,
	[OriginalName("MechaLevelSame")]
	MechaLevelSame = 1900489,
	[OriginalName("ErrDoCommonRewardConfigError")]
	ErrDoCommonRewardConfigError = 2000000,
	[OriginalName("InstPlayNotSettle")]
	InstPlayNotSettle = 2000001,
	[OriginalName("InstPlayNotFinishExecute")]
	InstPlayNotFinishExecute = 2000002,
	[OriginalName("ErrResetItemEntityNotContain")]
	ErrResetItemEntityNotContain = 2000003,
	[OriginalName("InstPlayExchangeRewardNotExist")]
	InstPlayExchangeRewardNotExist = 2000004,
	[OriginalName("MapConfigNull")]
	MapConfigNull = 2000005,
	[OriginalName("MapConfigError")]
	MapConfigError = 2000006,
	[OriginalName("InstPlayComponentNotExist")]
	InstPlayComponentNotExist = 2000007,
	[OriginalName("InstTeleportResetPlayerDead")]
	InstTeleportResetPlayerDead = 2000008,
	[OriginalName("DrownEndTeleportInBigWorld")]
	DrownEndTeleportInBigWorld = 2000009,
	[OriginalName("ErrFightTrialRoleRoldIdsError")]
	ErrFightTrialRoleRoldIdsError = 2000010,
	[OriginalName("ErrFightTrialRoleFromationError")]
	ErrFightTrialRoleFromationError = 2000011,
	[OriginalName("ErrInstSaveFail")]
	ErrInstSaveFail = 2000012,
	[OriginalName("ErrActiveFoundationControlPlayerError")]
	ErrActiveFoundationControlPlayerError = 2000013,
	[OriginalName("ErrActiveFoundationOccupation")]
	ErrActiveFoundationOccupation = 2000014,
	[OriginalName("ErrSingleInstanceCanNotOnline")]
	ErrSingleInstanceCanNotOnline = 2000015,
	[OriginalName("ErrInstanceRechallengeLimit")]
	ErrInstanceRechallengeLimit = 2000016,
	[OriginalName("ErrTargetSame")]
	ErrTargetSame = 2000017,
	[OriginalName("ErrAttachTargetType")]
	ErrAttachTargetType = 2000018,
	[OriginalName("ErrAttachInfoNull")]
	ErrAttachInfoNull = 2000019,
	[OriginalName("ErrLevelPlayChallengeFail")]
	ErrLevelPlayChallengeFail = 2000020,
	[OriginalName("ErrGMTip")]
	ErrGmtip = 2000021,
	[OriginalName("ErrPosSenderEntityNoExist")]
	ErrPosSenderEntityNoExist = 2000022,
	[OriginalName("ErrPosSenderComponentNoExist")]
	ErrPosSenderComponentNoExist = 2000023,
	[OriginalName("ErrPosSenderParamError")]
	ErrPosSenderParamError = 2000024,
	[OriginalName("ErrPosSenderRemoveSenderNotSame")]
	ErrPosSenderRemoveSenderNotSame = 2000025,
	[OriginalName("ErrConnectorEntityNoExist")]
	ErrConnectorEntityNoExist = 2000026,
	[OriginalName("ErrConnectorCompNoExist")]
	ErrConnectorCompNoExist = 2000027,
	[OriginalName("ErrConnectorPreIdError")]
	ErrConnectorPreIdError = 2000028,
	[OriginalName("ErrConnectorCompleteState")]
	ErrConnectorCompleteState = 2000029,
	[OriginalName("ErrConnectorActiveStateError")]
	ErrConnectorActiveStateError = 2000030,
	[OriginalName("ErrConnectorMatchErro")]
	ErrConnectorMatchErro = 2000031,
	[OriginalName("ErrActiveControlOccupation")]
	ErrActiveControlOccupation = 2000032,
	[OriginalName("ErrPortalCreatorActive")]
	ErrPortalCreatorActive = 2000033,
	[OriginalName("ErrComponentNull")]
	ErrComponentNull = 2000034,
	[OriginalName("ErrPortalCreatorConfigError")]
	ErrPortalCreatorConfigError = 2000035,
	[OriginalName("ErrPortalCreatorCreateFail")]
	ErrPortalCreatorCreateFail = 2000036,
	[OriginalName("ErrTrialRoleEnterInst")]
	ErrTrialRoleEnterInst = 2000037,
	[OriginalName("ErrNpcInVehicle")]
	ErrNpcInVehicle = 2000038,
	[OriginalName("ErrSceneItemBBNotChange")]
	ErrSceneItemBbnotChange = 2000039,
	[OriginalName("ErrInitMatchNotSuccess")]
	ErrInitMatchNotSuccess = 2000040,
	[OriginalName("ErrFightFormationSameRoleError")]
	ErrFightFormationSameRoleError = 2000041,
	[OriginalName("ErrFightMainRoleConflict")]
	ErrFightMainRoleConflict = 2000042,
	[OriginalName("ErrVehicleItemConfigError")]
	ErrVehicleItemConfigError = 2000043,
	[OriginalName("ErrVehicleCreateError")]
	ErrVehicleCreateError = 2000044,
	[OriginalName("ErrVehicleEntityTypeError")]
	ErrVehicleEntityTypeError = 2000045,
	[OriginalName("ErrInstanceActivityExpire")]
	ErrInstanceActivityExpire = 2000046,
	[OriginalName("ErrSlashAndTowerLevelUnlock")]
	ErrSlashAndTowerLevelUnlock = 2000047,
	[OriginalName("ErrInstLevelUnlock")]
	ErrInstLevelUnlock = 2000048,
	[OriginalName("ErrEnterInstConfigError")]
	ErrEnterInstConfigError = 2000049,
	[OriginalName("ErrMoveWithSplineConfigError")]
	ErrMoveWithSplineConfigError = 2000050,
	[OriginalName("ErrMoveWithSplineIdError")]
	ErrMoveWithSplineIdError = 2000051,
	[OriginalName("ErrMoveWithSplineStop")]
	ErrMoveWithSplineStop = 2000052,
	[OriginalName("ErrMoveWithSplineEntityConfigError")]
	ErrMoveWithSplineEntityConfigError = 2000053,
	[OriginalName("ErrMoveWithSplineControlPlayerError")]
	ErrMoveWithSplineControlPlayerError = 2000054,
	[OriginalName("ErrLeaveSceneStarted")]
	ErrLeaveSceneStarted = 2000055,
	[OriginalName("ErrInstTeleportInstLimit")]
	ErrInstTeleportInstLimit = 2000056,
	[OriginalName("ErrGetOnVehicleNotInAoiSight")]
	ErrGetOnVehicleNotInAoiSight = 2000057,
	[OriginalName("ErrHoldHandCharacterNotCurrent")]
	ErrHoldHandCharacterNotCurrent = 2000058,
	[OriginalName("ErrEnterInstPreInstNotComplete")]
	ErrEnterInstPreInstNotComplete = 2000059,
	[OriginalName("ErrSetSystemVarError")]
	ErrSetSystemVarError = 2000060,
	[OriginalName("ErrSetVarPermission")]
	ErrSetVarPermission = 2000061,
	[OriginalName("ErrSetVarCtxError")]
	ErrSetVarCtxError = 2000062,
	[OriginalName("ErrSetVarGameCtxSceneError")]
	ErrSetVarGameCtxSceneError = 2000063,
	[OriginalName("ErrSetVarNotPublic")]
	ErrSetVarNotPublic = 2000064,
	[OriginalName("ErrSetVarComponent")]
	ErrSetVarComponent = 2000065,
	[OriginalName("ErrSetVarTargetNull")]
	ErrSetVarTargetNull = 2000066,
	[OriginalName("ErrVehicleNotMotor")]
	ErrVehicleNotMotor = 2000067,
	[OriginalName("ErrVehicleFormationError")]
	ErrVehicleFormationError = 2000068,
	[OriginalName("ErrShareRideConflict")]
	ErrShareRideConflict = 2000069,
	[OriginalName("ErrShareRideNotExist")]
	ErrShareRideNotExist = 2000070,
	[OriginalName("ErrNotInShareRide")]
	ErrNotInShareRide = 2000071,
	[OriginalName("ErrNotInVehicle")]
	ErrNotInVehicle = 2000072,
	[OriginalName("ErrSceneRoadGraphNotExist")]
	ErrSceneRoadGraphNotExist = 2000073,
	[OriginalName("ErrVehicleFlowRewardMax")]
	ErrVehicleFlowRewardMax = 2000074,
	[OriginalName("ErrGetOnVehicleFailInFlow")]
	ErrGetOnVehicleFailInFlow = 2000075,
	[OriginalName("ErrGetOnPlayerVechielGravityDifferent")]
	ErrGetOnPlayerVechielGravityDifferent = 2000076,
	[OriginalName("ErrChangeFightState")]
	ErrChangeFightState = 2100000,
	[OriginalName("ErrAddFragileFail")]
	ErrAddFragileFail = 2100001,
	[OriginalName("ErrStoreEnergyClose")]
	ErrStoreEnergyClose = 2100002,
	[OriginalName("ErrAttrOverMax")]
	ErrAttrOverMax = 2100003,
	[OriginalName("ErrBattleVersion")]
	ErrBattleVersion = 2100004,
	[OriginalName("ErrGmkillEntityNotValid")]
	ErrGmkillEntityNotValid = 2200000,
	[OriginalName("ErrSplineConfigNotExist")]
	ErrSplineConfigNotExist = 2200001,
	[OriginalName("BossRushActivityNotOpen")]
	BossRushActivityNotOpen = 2200002,
	[OriginalName("BossRushActivityScoreRewardNotExist")]
	BossRushActivityScoreRewardNotExist = 2200003,
	[OriginalName("BossRushActivityLevelRewardNotExist")]
	BossRushActivityLevelRewardNotExist = 2200004,
	[OriginalName("BossRushActivityScoreNotEnough")]
	BossRushActivityScoreNotEnough = 2200005,
	[OriginalName("BossRushActivityLevelNotPass")]
	BossRushActivityLevelNotPass = 2200006,
	[OriginalName("BossRushActivityRewardClaimed")]
	BossRushActivityRewardClaimed = 2200007,
	[OriginalName("BossRushActivityBuffSelectionNotValid")]
	BossRushActivityBuffSelectionNotValid = 2200008,
	[OriginalName("BossRushActivityConfigNotExist")]
	BossRushActivityConfigNotExist = 2200009,
	[OriginalName("BossRushActivityCharacterSelectionNotValid")]
	BossRushActivityCharacterSelectionNotValid = 2200010,
	[OriginalName("BossRushActivityComponentNotExist")]
	BossRushActivityComponentNotExist = 2200011,
	[OriginalName("BossRushActivityCharacterSelectionEmpty")]
	BossRushActivityCharacterSelectionEmpty = 2200012,
	[OriginalName("BossRushActivityBuffSelectionEmpty")]
	BossRushActivityBuffSelectionEmpty = 2200013,
	[OriginalName("BossRushActivityLevelNotOpen")]
	BossRushActivityLevelNotOpen = 2200014,
	[OriginalName("InRangeEntityDuplicate")]
	InRangeEntityDuplicate = 2200015,
	[OriginalName("InRangeEntityNotExist")]
	InRangeEntityNotExist = 2200016,
	[OriginalName("NpcPerformComponentNotExist")]
	NpcPerformComponentNotExist = 2200017,
	[OriginalName("NpcPerformStateNotInit")]
	NpcPerformStateNotInit = 2200018,
	[OriginalName("NpcPerformActionTargetEntityNotExist")]
	NpcPerformActionTargetEntityNotExist = 2200019,
	[OriginalName("ActionQueueTypeNotExist")]
	ActionQueueTypeNotExist = 2200020,
	[OriginalName("ActionQueueCtxTypeNotExist")]
	ActionQueueCtxTypeNotExist = 2200021,
	[OriginalName("ExecuteQueueOwnerHasAction")]
	ExecuteQueueOwnerHasAction = 2200022,
	[OriginalName("ActionQueueExceedMaxCount")]
	ActionQueueExceedMaxCount = 2200023,
	[OriginalName("ActionQueueStartActionGroupFail")]
	ActionQueueStartActionGroupFail = 2200024,
	[OriginalName("ActionQueueComponentNotExist")]
	ActionQueueComponentNotExist = 2200025,
	[OriginalName("ActionQueueNotInit")]
	ActionQueueNotInit = 2200026,
	[OriginalName("ChangeBatchEntitiesStateError")]
	ChangeBatchEntitiesStateError = 2200027,
	[OriginalName("EnableNearbyTrackingTargetEntityNotExist")]
	EnableNearbyTrackingTargetEntityNotExist = 2200028,
	[OriginalName("EnableNearbyTrackingSelfNotEntity")]
	EnableNearbyTrackingSelfNotEntity = 2200029,
	[OriginalName("EnableNearbyTrackingSelfComponentNotExist")]
	EnableNearbyTrackingSelfComponentNotExist = 2200030,
	[OriginalName("SetTeleControlEntityNotExist")]
	SetTeleControlEntityNotExist = 2200031,
	[OriginalName("SetTeleControlTypeNotExist")]
	SetTeleControlTypeNotExist = 2200032,
	[OriginalName("SetTeleControlComponentNotExist")]
	SetTeleControlComponentNotExist = 2200033,
	[OriginalName("SetTeleControlCoordEntityNotExist")]
	SetTeleControlCoordEntityNotExist = 2200034,
	[OriginalName("SceneItemAttributeIdNotInType")]
	SceneItemAttributeIdNotInType = 2200035,
	[OriginalName("SceneItemAttributeIdNotExist")]
	SceneItemAttributeIdNotExist = 2200036,
	[OriginalName("ModifySceneItemAttributeEntityNotExist")]
	ModifySceneItemAttributeEntityNotExist = 2200037,
	[OriginalName("AddSceneItemAttributeTagDuplicate")]
	AddSceneItemAttributeTagDuplicate = 2200038,
	[OriginalName("RemoveSceneItemAttributeTagNotExist")]
	RemoveSceneItemAttributeTagNotExist = 2200039,
	[OriginalName("AttributeEntityLock")]
	AttributeEntityLock = 2200040,
	[OriginalName("AttributeEntitySilent")]
	AttributeEntitySilent = 2200041,
	[OriginalName("ModifySceneItemAttributeTagNotExist")]
	ModifySceneItemAttributeTagNotExist = 2200042,
	[OriginalName("ErrEnterInstCtx")]
	ErrEnterInstCtx = 2200043,
	[OriginalName("ErrEnterInstBlackboardValueNotExist")]
	ErrEnterInstBlackboardValueNotExist = 2200044,
	[OriginalName("TriggerLocked")]
	TriggerLocked = 2200045,
	[OriginalName("TriggerIgnore")]
	TriggerIgnore = 2200046,
	[OriginalName("TriggerEntityNull")]
	TriggerEntityNull = 2200047,
	[OriginalName("TriggerEntityNotMatch")]
	TriggerEntityNotMatch = 2200048,
	[OriginalName("TriggerMatchCountNotMet")]
	TriggerMatchCountNotMet = 2200049,
	[OriginalName("TriggerActionEmpty")]
	TriggerActionEmpty = 2200050,
	[OriginalName("ExceedMaxTriggerCount")]
	ExceedMaxTriggerCount = 2200051,
	[OriginalName("TriggerAlreadyLeaveWhenEnterCondFail")]
	TriggerAlreadyLeaveWhenEnterCondFail = 2200052,
	[OriginalName("TriggerLeaveConfigEmpty")]
	TriggerLeaveConfigEmpty = 2200053,
	[OriginalName("TriggerConditionNotMet")]
	TriggerConditionNotMet = 2200054,
	[OriginalName("TriggerRangeRationalityFail")]
	TriggerRangeRationalityFail = 2200055,
	[OriginalName("TrampleEntityNotMatch")]
	TrampleEntityNotMatch = 2200056,
	[OriginalName("TrampleConditionNotMet")]
	TrampleConditionNotMet = 2200057,
	[OriginalName("TrampleMatchCountNotMet")]
	TrampleMatchCountNotMet = 2200058,
	[OriginalName("HasDestroySelfActionInQueue")]
	HasDestroySelfActionInQueue = 2200059,
	[OriginalName("EntityWillDestroy")]
	EntityWillDestroy = 2200060,
	[OriginalName("AddInRangePlayerDuplicate")]
	AddInRangePlayerDuplicate = 2200061,
	[OriginalName("AddInRangeEntityDuplicate")]
	AddInRangeEntityDuplicate = 2200062,
	[OriginalName("RemoveInRangePlayerNotExist")]
	RemoveInRangePlayerNotExist = 2200063,
	[OriginalName("RemoveInRangeEntityNotExist")]
	RemoveInRangeEntityNotExist = 2200064,
	[OriginalName("GravityDirectionNoChange")]
	GravityDirectionNoChange = 2200072,
	[OriginalName("HookExitWayNotExist")]
	HookExitWayNotExist = 2200065,
	[OriginalName("HookLockPointLocked")]
	HookLockPointLocked = 2200066,
	[OriginalName("HookLockAddPlayerDuplicate")]
	HookLockAddPlayerDuplicate = 2200067,
	[OriginalName("HookLockRemovePlayerNotExist")]
	HookLockRemovePlayerNotExist = 2200068,
	[OriginalName("KiteHookLockPointOnlyOnePlayer")]
	KiteHookLockPointOnlyOnePlayer = 2200069,
	[OriginalName("EffectAreaAddBuffFail")]
	EffectAreaAddBuffFail = 2200073,
	[OriginalName("ErrGravityInteractNoPermission")]
	ErrGravityInteractNoPermission = 2200074,
	[OriginalName("PlayerNotInAnyGravityRegion")]
	PlayerNotInAnyGravityRegion = 2200075,
	[OriginalName("ErrSceneEntityAlreadyExist")]
	ErrSceneEntityAlreadyExist = 2200070,
	[OriginalName("PlayerLeaveGravityRegionInAbnormalGravity")]
	PlayerLeaveGravityRegionInAbnormalGravity = 2200076,
	[OriginalName("HookLockPointConditionNotMet")]
	HookLockPointConditionNotMet = 2200071,
	[OriginalName("PlayerInAbnormalGravity")]
	PlayerInAbnormalGravity = 2200077,
	[OriginalName("GravityFlipIndexNoChange")]
	GravityFlipIndexNoChange = 2200078,
	[OriginalName("GravityFlipIndexNotExist")]
	GravityFlipIndexNotExist = 2200079,
	[OriginalName("GravityFlipTypeNoChange")]
	GravityFlipTypeNoChange = 2200080,
	[OriginalName("GravityFlipTypeNotExist")]
	GravityFlipTypeNotExist = 2200081,
	[OriginalName("GravityFlipNotUpdateToTargetDirection")]
	GravityFlipNotUpdateToTargetDirection = 2200082,
	[OriginalName("ReliablePosNotInGravityRegion")]
	ReliablePosNotInGravityRegion = 2200083,
	[OriginalName("TargetPosNotInGravityRegion")]
	TargetPosNotInGravityRegion = 2200084,
	[OriginalName("PlayerCurGravityDirectionNotInOptions")]
	PlayerCurGravityDirectionNotInOptions = 2200085,
	[OriginalName("WaterfallClimbingParticipatorCountErr")]
	WaterfallClimbingParticipatorCountErr = 2200086,
	[OriginalName("WaterfallClimbingParticipatorNoVehicle")]
	WaterfallClimbingParticipatorNoVehicle = 2200087,
	[OriginalName("WaterfallClimbingVehicleNoPassenger")]
	WaterfallClimbingVehicleNoPassenger = 2200088,
	[OriginalName("WaterfallClimbingPlayerNotInPassenger")]
	WaterfallClimbingPlayerNotInPassenger = 2200089,
	[OriginalName("ErrVehicleEntityNotExist")]
	ErrVehicleEntityNotExist = 2200090,
	[OriginalName("GravityFlipLocked")]
	GravityFlipLocked = 2200091,
	[OriginalName("ClientActionSkipped")]
	ClientActionSkipped = 2200092,
	[OriginalName("AbnormalGravityCannotAddTemporary")]
	AbnormalGravityCannotAddTemporary = 2200093,
	[OriginalName("ErrReliablePosEntityNotExist")]
	ErrReliablePosEntityNotExist = 2200094,
	[OriginalName("UpdateReliablePosGravityDirNotMatch")]
	UpdateReliablePosGravityDirNotMatch = 2200095,
	[OriginalName("UpdateReliablePosNotWalkable")]
	UpdateReliablePosNotWalkable = 2200096,
	[OriginalName("UpdateReliablePosSelfNotEntity")]
	UpdateReliablePosSelfNotEntity = 2200097,
	[OriginalName("GravityDirectionHasNaN")]
	GravityDirectionHasNaN = 2200098,
	[OriginalName("ErrHostInAbnormalGravity")]
	ErrHostInAbnormalGravity = 2200099,
	[OriginalName("MultiModeCannotTeleport")]
	MultiModeCannotTeleport = 2200100,
	[OriginalName("NotTrapDefenseInst")]
	NotTrapDefenseInst = 2200101,
	[OriginalName("GridCellCreateFuncNotFound")]
	GridCellCreateFuncNotFound = 2200102,
	[OriginalName("GridSystemNotExist")]
	GridSystemNotExist = 2200103,
	[OriginalName("ErrGridCellType")]
	ErrGridCellType = 2200104,
	[OriginalName("GridCellDirectionNotSpecified")]
	GridCellDirectionNotSpecified = 2200105,
	[OriginalName("NotGridObjectEntity")]
	NotGridObjectEntity = 2200106,
	[OriginalName("GridNotExist")]
	GridNotExist = 2200107,
	[OriginalName("GridCellNotExist")]
	GridCellNotExist = 2200108,
	[OriginalName("GridCellAlreadyOccupied")]
	GridCellAlreadyOccupied = 2200109,
	[OriginalName("GridCellDisabled")]
	GridCellDisabled = 2200110,
	[OriginalName("GridCellPositionNotValid")]
	GridCellPositionNotValid = 2200111,
	[OriginalName("SimpleCombatEntityNotMonster")]
	SimpleCombatEntityNotMonster = 2200112,
	[OriginalName("GridObjectEntityNotFound")]
	GridObjectEntityNotFound = 2200113,
	[OriginalName("NotLowMemoryPlatform")]
	NotLowMemoryPlatform = 2200114,
	[OriginalName("ErrLowMemorySwitchingScene")]
	ErrLowMemorySwitchingScene = 2200115,
	[OriginalName("SimpleCombatEntityBuffNotExist")]
	SimpleCombatEntityBuffNotExist = 2200116,
	[OriginalName("SimpleCombatEntityBuffDuplicate")]
	SimpleCombatEntityBuffDuplicate = 2200117,
	[OriginalName("TrapDefenseRandomBdFail")]
	TrapDefenseRandomBdFail = 2200118,
	[OriginalName("TrapDefenseBdConfigNotExist")]
	TrapDefenseBdConfigNotExist = 2200119,
	[OriginalName("TrapDefenseBdGroupConfigOfBdNotExist")]
	TrapDefenseBdGroupConfigOfBdNotExist = 2200120,
	[OriginalName("TrapDefenseRandomQualityFail")]
	TrapDefenseRandomQualityFail = 2200121,
	[OriginalName("TrapDefenseRandomBdGroupFail")]
	TrapDefenseRandomBdGroupFail = 2200122,
	[OriginalName("TrapDefenseBdGroupPoolEmpty")]
	TrapDefenseBdGroupPoolEmpty = 2200123,
	[OriginalName("TrapDefenseNoAvailableBd")]
	TrapDefenseNoAvailableBd = 2200124,
	[OriginalName("TrapDefenseNoAvailableQuality")]
	TrapDefenseNoAvailableQuality = 2200125,
	[OriginalName("TrapDefenseDrawActionConfigNotExist")]
	TrapDefenseDrawActionConfigNotExist = 2200126,
	[OriginalName("TrapDefenseInstConfigNotExist")]
	TrapDefenseInstConfigNotExist = 2200127,
	[OriginalName("TrapDefenseWaveConfigNotExist")]
	TrapDefenseWaveConfigNotExist = 2200128,
	[OriginalName("TrapDefenseSpawnMonsterWaveConfigNotExist")]
	TrapDefenseSpawnMonsterWaveConfigNotExist = 2200129,
	[OriginalName("TrapDefenseMonsterConfigNotExist")]
	TrapDefenseMonsterConfigNotExist = 2200130,
	[OriginalName("TrapDefenseMonsterDataDuplicate")]
	TrapDefenseMonsterDataDuplicate = 2200131,
	[OriginalName("TrapDefenseTrapConfigNotExist")]
	TrapDefenseTrapConfigNotExist = 2200132,
	[OriginalName("TrapDefenseTrapEntityNotFound")]
	TrapDefenseTrapEntityNotFound = 2200133,
	[OriginalName("TrapDefenseNotPreviewStep")]
	TrapDefenseNotPreviewStep = 2200134,
	[OriginalName("TrapDefenseBdGroupConfigNotExist")]
	TrapDefenseBdGroupConfigNotExist = 2200135,
	[OriginalName("TrapDefenseBdPoolEmpty")]
	TrapDefenseBdPoolEmpty = 2200136,
	[OriginalName("TrapDefenseQualityPoolEmpty")]
	TrapDefenseQualityPoolEmpty = 2200137,
	[OriginalName("ErrTrapDefenseRequestParam")]
	ErrTrapDefenseRequestParam = 2200138,
	[OriginalName("ErrTrapDefenseRequestParamDuplicate")]
	ErrTrapDefenseRequestParamDuplicate = 2200139,
	[OriginalName("ErrTrapDefenseRewardConfig")]
	ErrTrapDefenseRewardConfig = 2200140,
	[OriginalName("ErrTrapDefenseRewardTime")]
	ErrTrapDefenseRewardTime = 2200141,
	[OriginalName("ErrTrapDefenseRewardReceived")]
	ErrTrapDefenseRewardReceived = 2200142,
	[OriginalName("ErrTrapDefenseRewardNotComplete")]
	ErrTrapDefenseRewardNotComplete = 2200143,
	[OriginalName("ErrTrapDefenseSceneErr")]
	ErrTrapDefenseSceneErr = 2200144,
	[OriginalName("ErrTrapDefenseContextEmpty")]
	ErrTrapDefenseContextEmpty = 2200145,
	[OriginalName("ErrTrapDefenseChallengeConfig")]
	ErrTrapDefenseChallengeConfig = 2200146,
	[OriginalName("ErrTrapDefenseChallengeNotOpen")]
	ErrTrapDefenseChallengeNotOpen = 2200147,
	[OriginalName("ErrTrapDefenseBuildingLock")]
	ErrTrapDefenseBuildingLock = 2200148,
	[OriginalName("ErrTrapDefenseAuxiliaryLock")]
	ErrTrapDefenseAuxiliaryLock = 2200149,
	[OriginalName("ErrTrapDefenseSlotCount")]
	ErrTrapDefenseSlotCount = 2200150,
	[OriginalName("ErrTrapDefenseSlotBuildingDuplicate")]
	ErrTrapDefenseSlotBuildingDuplicate = 2200151,
	[OriginalName("ErrTrapDefenseSlotDuplicate")]
	ErrTrapDefenseSlotDuplicate = 2200152,
	[OriginalName("ErrTrapDefenseBuildingConfig")]
	ErrTrapDefenseBuildingConfig = 2200153,
	[OriginalName("ErrTrapDefenseAuxiliaryConfig")]
	ErrTrapDefenseAuxiliaryConfig = 2200154,
	[OriginalName("ErrTrapDefenseSlotAuxiliaryDuplicate")]
	ErrTrapDefenseSlotAuxiliaryDuplicate = 2200155,
	[OriginalName("ErrTrapDefenseForceBuilding")]
	ErrTrapDefenseForceBuilding = 2200156,
	[OriginalName("ErrTrapDefenseForceAuxiliary")]
	ErrTrapDefenseForceAuxiliary = 2200157,
	[OriginalName("ErrTrapDefenseBuildingLevelConfig")]
	ErrTrapDefenseBuildingLevelConfig = 2200158,
	[OriginalName("ErrTrapDefenseBuildingMaxLevel")]
	ErrTrapDefenseBuildingMaxLevel = 2200159,
	[OriginalName("ErrTrapDefenseActivityConfig")]
	ErrTrapDefenseActivityConfig = 2200160,
	[OriginalName("ErrTrapDefenseAuxiliaryLevelConfig")]
	ErrTrapDefenseAuxiliaryLevelConfig = 2200161,
	[OriginalName("ErrTrapDefenseAuxiliaryMaxLevel")]
	ErrTrapDefenseAuxiliaryMaxLevel = 2200162,
	[OriginalName("ErrTrapDefenseAuxiliaryBranch")]
	ErrTrapDefenseAuxiliaryBranch = 2200163,
	[OriginalName("ErrTrapDefenseBuildingBranch")]
	ErrTrapDefenseBuildingBranch = 2200164,
	[OriginalName("ErrTrapDefenseAuxiliaryReset")]
	ErrTrapDefenseAuxiliaryReset = 2200165,
	[OriginalName("ErrTrapDefenseBuildingReset")]
	ErrTrapDefenseBuildingReset = 2200166,
	[OriginalName("ErrTrapDefenseTechConfig")]
	ErrTrapDefenseTechConfig = 2200167,
	[OriginalName("ErrTrapDefenseTechUnlock")]
	ErrTrapDefenseTechUnlock = 2200168,
	[OriginalName("ErrTrapDefenseTechPreNodeConfig")]
	ErrTrapDefenseTechPreNodeConfig = 2200169,
	[OriginalName("ErrTrapDefenseTechPreNodeLock")]
	ErrTrapDefenseTechPreNodeLock = 2200170,
	[OriginalName("ErrTrapDefenseTechCostNotEnough")]
	ErrTrapDefenseTechCostNotEnough = 2200171,
	[OriginalName("TrapDefenseItemConfigNotExist")]
	TrapDefenseItemConfigNotExist = 2200172,
	[OriginalName("TrapDefenseItemExceedCarryLimit")]
	TrapDefenseItemExceedCarryLimit = 2200173,
	[OriginalName("TrapDefenseItemNotEnough")]
	TrapDefenseItemNotEnough = 2200174,
	[OriginalName("TrapDefenseBuyShopBdGroupNotExist")]
	TrapDefenseBuyShopBdGroupNotExist = 2200175,
	[OriginalName("TrapDefenseBuyShopItemNotExist")]
	TrapDefenseBuyShopItemNotExist = 2200176,
	[OriginalName("TrapDefenseGoldNotEnough")]
	TrapDefenseGoldNotEnough = 2200177,
	[OriginalName("TrapDefensePayGoldFail")]
	TrapDefensePayGoldFail = 2200178,
	[OriginalName("TrapDefenseBuyShopItemNotEnough")]
	TrapDefenseBuyShopItemNotEnough = 2200179,
	[OriginalName("TrapDefenseShopDataNotExist")]
	TrapDefenseShopDataNotExist = 2200180,
	[OriginalName("TrapDefenseShopConfigNotExist")]
	TrapDefenseShopConfigNotExist = 2200181,
	[OriginalName("TrapDefenseShopRefreshCountNotEnough")]
	TrapDefenseShopRefreshCountNotEnough = 2200182,
	[OriginalName("TrapDefenseGoldenCoinConfigNotExist")]
	TrapDefenseGoldenCoinConfigNotExist = 2200183,
	[OriginalName("TrapDefenseNotGoldenCoinEntity")]
	TrapDefenseNotGoldenCoinEntity = 2200184,
	[OriginalName("TrapDefenseNotMonsterEntity")]
	TrapDefenseNotMonsterEntity = 2200185,
	[OriginalName("TrapDefenseNotBuildingEntity")]
	TrapDefenseNotBuildingEntity = 2200186,
	[OriginalName("TrapDefenseVarCannotUnderZero")]
	TrapDefenseVarCannotUnderZero = 2200187,
	[OriginalName("TrapDefenseVarTypeNotExist")]
	TrapDefenseVarTypeNotExist = 2200188,
	[OriginalName("TrapDefenseBuyShopBdGroupSold")]
	TrapDefenseBuyShopBdGroupSold = 2200189,
	[OriginalName("TrapDefenseTrapAmountExceedLimit")]
	TrapDefenseTrapAmountExceedLimit = 2200190,
	[OriginalName("TrapDefenseNotRewardStep")]
	TrapDefenseNotRewardStep = 2200191,
	[OriginalName("TrapDefenseBdDrawDataNotExist")]
	TrapDefenseBdDrawDataNotExist = 2200192,
	[OriginalName("TrapDefenseBdDrawRefreshCountNotEnough")]
	TrapDefenseBdDrawRefreshCountNotEnough = 2200193,
	[OriginalName("TrapDefenseSpecialCellConfigNotExist")]
	TrapDefenseSpecialCellConfigNotExist = 2200194,
	[OriginalName("TrapDefenseSpecialCellCertainLevelConfigNotExist")]
	TrapDefenseSpecialCellCertainLevelConfigNotExist = 2200195,
	[OriginalName("ErrActionTargetEntityNotExist")]
	ErrActionTargetEntityNotExist = 2200196,
	[OriginalName("TrapDefenseCleanerNotEnough")]
	TrapDefenseCleanerNotEnough = 2200197,
	[OriginalName("TrapDefenseItemConfigError")]
	TrapDefenseItemConfigError = 2200198,
	[OriginalName("TrapDefenseSpecialCellTypeNotSame")]
	TrapDefenseSpecialCellTypeNotSame = 2200199,
	[OriginalName("TrapDefenseCellNotSpecialCell")]
	TrapDefenseCellNotSpecialCell = 2200200,
	[OriginalName("TrapDefenseExceedMaxTrapCount")]
	TrapDefenseExceedMaxTrapCount = 2200201,
	[OriginalName("GridSystemCannotGetWorldGridPos")]
	GridSystemCannotGetWorldGridPos = 2200202,
	[OriginalName("TrapDefenseTrapCannotSelfDestruct")]
	TrapDefenseTrapCannotSelfDestruct = 2200203,
	[OriginalName("TrapDefenseBdDrawResultEmpty")]
	TrapDefenseBdDrawResultEmpty = 2200204,
	[OriginalName("TrapDefenseBdGroupMaxLevel")]
	TrapDefenseBdGroupMaxLevel = 2200205,
	[OriginalName("TrapDefenseCannotDeductHealth")]
	TrapDefenseCannotDeductHealth = 2200206,
	[OriginalName("SimpleCombatBuffConfigNotExist")]
	SimpleCombatBuffConfigNotExist = 2200207,
	[OriginalName("SimpleCombatSubTypeNotExist")]
	SimpleCombatSubTypeNotExist = 2200208,
	[OriginalName("TrapDefenseBdGroupDisabled")]
	TrapDefenseBdGroupDisabled = 2200209,
	[OriginalName("TrapDefenseMonsterDisabled")]
	TrapDefenseMonsterDisabled = 2200210,
	[OriginalName("TrapDefenseGainExceedLimit")]
	TrapDefenseGainExceedLimit = 2200211,
	[OriginalName("OnlyOneRollBlockCanBeActivated")]
	OnlyOneRollBlockCanBeActivated = 2200212,
	[OriginalName("RollBlockGroupConfigNotExist")]
	RollBlockGroupConfigNotExist = 2200213,
	[OriginalName("RollBlockDifficultyConfigNotExist")]
	RollBlockDifficultyConfigNotExist = 2200214,
	[OriginalName("RollBlockNextDifficultyConfigNotExist")]
	RollBlockNextDifficultyConfigNotExist = 2200215,
	[OriginalName("RollBlockGamePlayIdNotExist")]
	RollBlockGamePlayIdNotExist = 2200216,
	[OriginalName("RollBlockGamePlayNotExist")]
	RollBlockGamePlayNotExist = 2200217,
	[OriginalName("RollBlockMovementEntityNotExist")]
	RollBlockMovementEntityNotExist = 2200218,
	[OriginalName("RollBlockMovementEntityNotBlock")]
	RollBlockMovementEntityNotBlock = 2200219,
	[OriginalName("RollBlockMainControlPlayerNotExist")]
	RollBlockMainControlPlayerNotExist = 2200220,
	[OriginalName("RollBlockEntityNotMoving")]
	RollBlockEntityNotMoving = 2200221,
	[OriginalName("RollBlockNoGridAfterRoll")]
	RollBlockNoGridAfterRoll = 2200222,
	[OriginalName("RollBlockTemplateConfigNotExist")]
	RollBlockTemplateConfigNotExist = 2200223,
	[OriginalName("RollBlockNotMainControlPlayer")]
	RollBlockNotMainControlPlayer = 2200224,
	[OriginalName("RollBlockEntityNotExist")]
	RollBlockEntityNotExist = 2200225,
	[OriginalName("RollBlockBlockWillChangeState")]
	RollBlockBlockWillChangeState = 2200226,
	[OriginalName("RollBlockBlockStateNoChange")]
	RollBlockBlockStateNoChange = 2200227,
	[OriginalName("RollBlockMainControlBlockNotExist")]
	RollBlockMainControlBlockNotExist = 2200228,
	[OriginalName("RollBlockDifficultyDataNotExist")]
	RollBlockDifficultyDataNotExist = 2200229,
	[OriginalName("RollBlockPositionNoFloor")]
	RollBlockPositionNoFloor = 2200230,
	[OriginalName("RollBlockPositionItemCannotPass")]
	RollBlockPositionItemCannotPass = 2200231,
	[OriginalName("RollBlockPositionBlockCannotPass")]
	RollBlockPositionBlockCannotPass = 2200232,
	[OriginalName("RollBlockInputCannotMove")]
	RollBlockInputCannotMove = 2200233,
	[OriginalName("RollBlockPositionFloorCannotPass")]
	RollBlockPositionFloorCannotPass = 2200234,
	[OriginalName("RollBlockHintAlreadyActive")]
	RollBlockHintAlreadyActive = 2200235,
	[OriginalName("RollBlockHintBlockNotExist")]
	RollBlockHintBlockNotExist = 2200236,
	[OriginalName("RollBlockHintEmpty")]
	RollBlockHintEmpty = 2200237,
	[OriginalName("RollBlockAlreadyRewarded")]
	RollBlockAlreadyRewarded = 2200238,
	[OriginalName("RollBlockDifficultyNotPassed")]
	RollBlockDifficultyNotPassed = 2200239,
	[OriginalName("RollBlockHintStepNotExecuting")]
	RollBlockHintStepNotExecuting = 2200240,
	[OriginalName("RollBlockCurDifficultyConfigNotExist")]
	RollBlockCurDifficultyConfigNotExist = 2200241,
	[OriginalName("RollBlockHintStepExecuting")]
	RollBlockHintStepExecuting = 2200242,
	[OriginalName("RollBlockChildQuestGamePlayActived")]
	RollBlockChildQuestGamePlayActived = 2200243,
	[OriginalName("RollBlockOnlyOneControllableBlock")]
	RollBlockOnlyOneControllableBlock = 2200244,
	[OriginalName("RollBlockGamePlayStateNoChange")]
	RollBlockGamePlayStateNoChange = 2200245,
	[OriginalName("RollBlockGamePlayCannotReady")]
	RollBlockGamePlayCannotReady = 2200246,
	[OriginalName("RollBlockGamePlayNotReady")]
	RollBlockGamePlayNotReady = 2200247,
	[OriginalName("RollBlockSendResetTooFrequently")]
	RollBlockSendResetTooFrequently = 2200248,
	[OriginalName("EasterEggIdNotExist")]
	EasterEggIdNotExist = 2200249,
	[OriginalName("TargetSceneNotBigWorldInst")]
	TargetSceneNotBigWorldInst = 2200250,
	[OriginalName("EnterBigWorldInstCtxNotImplemented")]
	EnterBigWorldInstCtxNotImplemented = 2200251,
	[OriginalName("EasterEggOwnerTypeNotImplemented")]
	EasterEggOwnerTypeNotImplemented = 2200252,
	[OriginalName("RollBlockCannotReset")]
	RollBlockCannotReset = 2200253,
	[OriginalName("CurSceneNotBigWorld")]
	CurSceneNotBigWorld = 2200254,
	[OriginalName("KurotatoCharacterConfigNotExist")]
	KurotatoCharacterConfigNotExist = 2200255,
	[OriginalName("KurotatoLevelInfoNotExist")]
	KurotatoLevelInfoNotExist = 2200256,
	[OriginalName("KurotatoUpgradeRewardStepNotActive")]
	KurotatoUpgradeRewardStepNotActive = 2200257,
	[OriginalName("KurotatoUpgradeRewardItemNotFound")]
	KurotatoUpgradeRewardItemNotFound = 2200258,
	[OriginalName("KurotatoUpgradeRewardDataNotExist")]
	KurotatoUpgradeRewardDataNotExist = 2200259,
	[OriginalName("KurotatoActivityConfigNotExist")]
	KurotatoActivityConfigNotExist = 2200260,
	[OriginalName("KurotatoWeaponConfigNotExist")]
	KurotatoWeaponConfigNotExist = 2200261,
	[OriginalName("KurotatoWeaponNotExist")]
	KurotatoWeaponNotExist = 2200262,
	[OriginalName("KurotatoItemConfigNotExist")]
	KurotatoItemConfigNotExist = 2200263,
	[OriginalName("KurotatoItemNotExist")]
	KurotatoItemNotExist = 2200264,
	[OriginalName("KurotatoChestRewardStepNotActive")]
	KurotatoChestRewardStepNotActive = 2200265,
	[OriginalName("KurotatoChestRewardItemNotExist")]
	KurotatoChestRewardItemNotExist = 2200266,
	[OriginalName("KurotatoEffectConfigNotExist")]
	KurotatoEffectConfigNotExist = 2200267,
	[OriginalName("KurotatoEffectNotExist")]
	KurotatoEffectNotExist = 2200268,
	[OriginalName("KurotatoDrawConfigNotExist")]
	KurotatoDrawConfigNotExist = 2200269,
	[OriginalName("KurotatoPropertyConfigNotExist")]
	KurotatoPropertyConfigNotExist = 2200270,
	[OriginalName("KurotatoPropertyNotInSimpleCombatDefine")]
	KurotatoPropertyNotInSimpleCombatDefine = 2200271,
	[OriginalName("KurotatoShopStepNotActive")]
	KurotatoShopStepNotActive = 2200272,
	[OriginalName("KurotatoShopProductNotFound")]
	KurotatoShopProductNotFound = 2200273,
	[OriginalName("KurotatoShopGoldNotEnough")]
	KurotatoShopGoldNotEnough = 2200274,
	[OriginalName("KurotatoVarNameNotExist")]
	KurotatoVarNameNotExist = 2200275,
	[OriginalName("KurotatoVarNotExist")]
	KurotatoVarNotExist = 2200276,
	[OriginalName("KurotatoRoleLevelConfigNotExist")]
	KurotatoRoleLevelConfigNotExist = 2200277,
	[OriginalName("KurotatoCharacterEntityNotExist")]
	KurotatoCharacterEntityNotExist = 2200278,
	[OriginalName("KurotatoGoldNotEnough")]
	KurotatoGoldNotEnough = 2200279,
	[OriginalName("KurotatoMonsterConfigNotExist")]
	KurotatoMonsterConfigNotExist = 2200280,
	[OriginalName("KurotatoMultiModeNotSupported")]
	KurotatoMultiModeNotSupported = 2200281,
	[OriginalName("KurotatoLevelConfigNotExist")]
	KurotatoLevelConfigNotExist = 2200282,
	[OriginalName("KurotatoDropInfoNotExist")]
	KurotatoDropInfoNotExist = 2200283,
	[OriginalName("KurotatoDropConfigNotExist")]
	KurotatoDropConfigNotExist = 2200284,
	[OriginalName("KurotatoWaveConfigNotExist")]
	KurotatoWaveConfigNotExist = 2200285,
	[OriginalName("KurotatoWeaponCountReachLimit")]
	KurotatoWeaponCountReachLimit = 2200286,
	[OriginalName("KurotatoWeaponRefineNotEnoughSameQuality")]
	KurotatoWeaponRefineNotEnoughSameQuality = 2200287,
	[OriginalName("KurotatoItemStackFull")]
	KurotatoItemStackFull = 2200288,
	[OriginalName("KurotatoCharacterUpgradeConfigNotExist")]
	KurotatoCharacterUpgradeConfigNotExist = 2200289,
	[OriginalName("KurotatoUpgradeRewardDrawIdNotExist")]
	KurotatoUpgradeRewardDrawIdNotExist = 2200290,
	[OriginalName("KurotatoDrawResultEmpty")]
	KurotatoDrawResultEmpty = 2200291,
	[OriginalName("KurotatoLuckPropertyNotExist")]
	KurotatoLuckPropertyNotExist = 2200292,
	[OriginalName("KurotatoGoldGainPropertyNotExist")]
	KurotatoGoldGainPropertyNotExist = 2200293,
	[OriginalName("KurotatoCharacterAlreadyExist")]
	KurotatoCharacterAlreadyExist = 2200294,
	[OriginalName("KurotatoCombatStepNotActive")]
	KurotatoCombatStepNotActive = 2200295,
	[OriginalName("KurotatoNotInSpecialWave")]
	KurotatoNotInSpecialWave = 2200296,
	[OriginalName("KurotatoWeaponCountReachMin")]
	KurotatoWeaponCountReachMin = 2200297,
	[OriginalName("KurotatoNotSupportedProductType")]
	KurotatoNotSupportedProductType = 2200298,
	[OriginalName("KurotatoStructureConfigNotExist")]
	KurotatoStructureConfigNotExist = 2200299,
	[OriginalName("KurotatoStructureCannotCreate")]
	KurotatoStructureCannotCreate = 2200300,
	[OriginalName("NotQaAccountWithHIddenServer")]
	NotQaAccountWithHiddenServer = 2300000,
	[OriginalName("DisabledFuncInHIddenServer")]
	DisabledFuncInHiddenServer = 2300001,
	[OriginalName("ErrActionExecutorFinishConditionNotSport")]
	ErrActionExecutorFinishConditionNotSport = 2400000,
	[OriginalName("ErrAlreadyInSwitchNode")]
	ErrAlreadyInSwitchNode = 2400001,
	[OriginalName("ErrCornActivityId")]
	ErrCornActivityId = 2500000,
	[OriginalName("ErrCornActivityNoOpen")]
	ErrCornActivityNoOpen = 2500001,
	[OriginalName("ErrCornNoActivityData")]
	ErrCornNoActivityData = 2500002,
	[OriginalName("NoPlayIdCorniceReward")]
	NoPlayIdCorniceReward = 2500003,
	[OriginalName("ActivityNoOpenCorniceReward")]
	ActivityNoOpenCorniceReward = 2500004,
	[OriginalName("ScoreLimitCorniceReward")]
	ScoreLimitCorniceReward = 2500005,
	[OriginalName("RewardedCorniceReward")]
	RewardedCorniceReward = 2500006,
	[OriginalName("NoUnlockCorniceReward")]
	NoUnlockCorniceReward = 2500007,
	[OriginalName("NoScoreCorniceReward")]
	NoScoreCorniceReward = 2500008,
	[OriginalName("TrackMoonPhaseNoConfig")]
	TrackMoonPhaseNoConfig = 2500009,
	[OriginalName("TrackMoonPhaseActivityNoOpen")]
	TrackMoonPhaseActivityNoOpen = 2500010,
	[OriginalName("TrackMoonPhaseNoPolulary")]
	TrackMoonPhaseNoPolulary = 2500011,
	[OriginalName("TrackMoonPhaseNoData")]
	TrackMoonPhaseNoData = 2500012,
	[OriginalName("TrackMoonPhaseRewarded")]
	TrackMoonPhaseRewarded = 2500013,
	[OriginalName("TrackMoonPhaseDataNoConfig")]
	TrackMoonPhaseDataNoConfig = 2500014,
	[OriginalName("TrackMoonPhaseDataNoOpen")]
	TrackMoonPhaseDataNoOpen = 2500015,
	[OriginalName("TrackMoonPhaseDataNoData")]
	TrackMoonPhaseDataNoData = 2500016,
	[OriginalName("BCTRewardNoTConfig")]
	BctrewardNoTconfig = 2500017,
	[OriginalName("BCTRewardNoOpenActivity")]
	BctrewardNoOpenActivity = 2500018,
	[OriginalName("BCTRewardNoData")]
	BctrewardNoData = 2500019,
	[OriginalName("BCTRewardNoUnlock")]
	BctrewardNoUnlock = 2500020,
	[OriginalName("BCTRewardNoComplete")]
	BctrewardNoComplete = 2500021,
	[OriginalName("BCARewardNoRConfig")]
	BcarewardNoRconfig = 2500022,
	[OriginalName("BCARewardNoOpenActivity")]
	BcarewardNoOpenActivity = 2500023,
	[OriginalName("BCARewardNoData")]
	BcarewardNoData = 2500024,
	[OriginalName("BCARewardNoActive")]
	BcarewardNoActive = 2500025,
	[OriginalName("BCARewarded")]
	Bcarewarded = 2500026,
	[OriginalName("BCARewardNoActiveReward")]
	BcarewardNoActiveReward = 2500027,
	[OriginalName("CornTranNoPlayConfig")]
	CornTranNoPlayConfig = 2500028,
	[OriginalName("CornTranNoOpenPlay")]
	CornTranNoOpenPlay = 2500029,
	[OriginalName("CornTranNoOpenActivity")]
	CornTranNoOpenActivity = 2500030,
	[OriginalName("CornTranNoEntityConfig")]
	CornTranNoEntityConfig = 2500031,
	[OriginalName("BCARewardRepeatRewardId")]
	BcarewardRepeatRewardId = 2500032,
	[OriginalName("BCARewardDifferActivityId")]
	BcarewardDifferActivityId = 2500033,
	[OriginalName("BCTRewardNoActivity")]
	BctrewardNoActivity = 2500034,
	[OriginalName("BCTRewardIllegalRewardNum")]
	BctrewardIllegalRewardNum = 2500035,
	[OriginalName("BCTRewardNoUnlockStage")]
	BctrewardNoUnlockStage = 2500036,
	[OriginalName("PreheatSignNodeNoConfig")]
	PreheatSignNodeNoConfig = 2500037,
	[OriginalName("PreheatSignNodeNoData")]
	PreheatSignNodeNoData = 2500038,
	[OriginalName("PreheatSignActivityOnOpen")]
	PreheatSignActivityOnOpen = 2500039,
	[OriginalName("PreheatSignNodeNoUnlock")]
	PreheatSignNodeNoUnlock = 2500040,
	[OriginalName("PreheatSignNodeNoRewardStatus")]
	PreheatSignNodeNoRewardStatus = 2500041,
	[OriginalName("PreheatSignNodeNoAnswer")]
	PreheatSignNodeNoAnswer = 2500042,
	[OriginalName("ScratchCardNoRoundConfig")]
	ScratchCardNoRoundConfig = 2500043,
	[OriginalName("ScratchCardNoActivityConfig")]
	ScratchCardNoActivityConfig = 2500044,
	[OriginalName("ScratchCardNoDbData")]
	ScratchCardNoDbData = 2500045,
	[OriginalName("ScratchCardIllegalIndex")]
	ScratchCardIllegalIndex = 2500046,
	[OriginalName("ScratchCardIndexRewarded")]
	ScratchCardIndexRewarded = 2500047,
	[OriginalName("ScratchCardNoTime")]
	ScratchCardNoTime = 2500048,
	[OriginalName("ScratchCardNoRandomReward")]
	ScratchCardNoRandomReward = 2500049,
	[OriginalName("ScratchCardRoundNoUnlock")]
	ScratchCardRoundNoUnlock = 2500050,
	[OriginalName("BossRushPlayerNoSceneData")]
	BossRushPlayerNoSceneData = 2500051,
	[OriginalName("BossRushPlayerCanNoChooseBuff")]
	BossRushPlayerCanNoChooseBuff = 2500052,
	[OriginalName("BossRushPlayerIllegalIndex")]
	BossRushPlayerIllegalIndex = 2500053,
	[OriginalName("BossRushHadSameBuffId")]
	BossRushHadSameBuffId = 2500054,
	[OriginalName("BossRushBuffCountLimit")]
	BossRushBuffCountLimit = 2500055,
	[OriginalName("BossRushBuffIllegal")]
	BossRushBuffIllegal = 2500056,
	[OriginalName("BossRushBuffNoConfig")]
	BossRushBuffNoConfig = 2500057,
	[OriginalName("ScratchCardActivityNoOpen")]
	ScratchCardActivityNoOpen = 2500058,
	[OriginalName("MowToweNoLevelConfig")]
	MowToweNoLevelConfig = 2500059,
	[OriginalName("MowTowerActivityNoOpen")]
	MowTowerActivityNoOpen = 2500060,
	[OriginalName("MowToweNoCacheData")]
	MowToweNoCacheData = 2500061,
	[OriginalName("MowTowerNoPassFirstInst")]
	MowTowerNoPassFirstInst = 2500062,
	[OriginalName("MowTowerLevelsIdError")]
	MowTowerLevelsIdError = 2500063,
	[OriginalName("MowTowerRoleIdError")]
	MowTowerRoleIdError = 2500064,
	[OriginalName("MowTowerBuffIdError")]
	MowTowerBuffIdError = 2500065,
	[OriginalName("MowTowerNoComponent")]
	MowTowerNoComponent = 2500066,
	[OriginalName("MowTowerHadSameRole")]
	MowTowerHadSameRole = 2500067,
	[OriginalName("MowTowerBuffCountError")]
	MowTowerBuffCountError = 2500068,
	[OriginalName("MowTowerNoFirstInst")]
	MowTowerNoFirstInst = 2500069,
	[OriginalName("MowTowerNoActivityData")]
	MowTowerNoActivityData = 2500070,
	[OriginalName("MowTowerScoreLimit")]
	MowTowerScoreLimit = 2500071,
	[OriginalName("MowTowerScoreRewarded")]
	MowTowerScoreRewarded = 2500072,
	[OriginalName("MowTowerScoreRewardConfig")]
	MowTowerScoreRewardConfig = 2500073,
	[OriginalName("MowTowerNoInScene")]
	MowTowerNoInScene = 2500074,
	[OriginalName("MowTowerNoRewardConfig")]
	MowTowerNoRewardConfig = 2500075,
	[OriginalName("MaterialReplaceNoTargetConfig")]
	MaterialReplaceNoTargetConfig = 2500076,
	[OriginalName("MaterialReplaceNoConsumeConfig")]
	MaterialReplaceNoConsumeConfig = 2500077,
	[OriginalName("MaterialReplaceNoSameGroup")]
	MaterialReplaceNoSameGroup = 2500078,
	[OriginalName("MaterialReplaceErrConsumeNum")]
	MaterialReplaceErrConsumeNum = 2500079,
	[OriginalName("ErrRoleSkinTrialNotInit")]
	ErrRoleSkinTrialNotInit = 2500080,
	[OriginalName("ErrRoleSkinTrialNoFinish")]
	ErrRoleSkinTrialNoFinish = 2500081,
	[OriginalName("ErrRoleSkinTrialReward")]
	ErrRoleSkinTrialReward = 2500082,
	[OriginalName("ErrRoleSkinTrialRewardDone")]
	ErrRoleSkinTrialRewardDone = 2500083,
	[OriginalName("ErrRoleSkinTrialTimeOut")]
	ErrRoleSkinTrialTimeOut = 2500084,
	[OriginalName("PhantomEquipGroupNoEquipPhantom")]
	PhantomEquipGroupNoEquipPhantom = 2500085,
	[OriginalName("PhantomEquipGroupCountLimit")]
	PhantomEquipGroupCountLimit = 2500086,
	[OriginalName("PhantomEquipGroupHadInTop")]
	PhantomEquipGroupHadInTop = 2500087,
	[OriginalName("PhantomEquipGroupNameEmpty")]
	PhantomEquipGroupNameEmpty = 2500088,
	[OriginalName("PhantomEquipGroupNameCountLimiy")]
	PhantomEquipGroupNameCountLimiy = 2500089,
	[OriginalName("PhantomRecommendFuncNoOpen")]
	PhantomRecommendFuncNoOpen = 2500090,
	[OriginalName("BossRushTaskNoFinish")]
	BossRushTaskNoFinish = 2500091,
	[OriginalName("PhantomGroupUseSame")]
	PhantomGroupUseSame = 2500092,
	[OriginalName("PhantomGroupFunNoOpen")]
	PhantomGroupFunNoOpen = 2500093,
	[OriginalName("NoFishingActivityConfig")]
	NoFishingActivityConfig = 2500094,
	[OriginalName("NoInFishingActivityTime")]
	NoInFishingActivityTime = 2500095,
	[OriginalName("FishingActivityCanNoReward")]
	FishingActivityCanNoReward = 2500096,
	[OriginalName("NoFishingActivityMileConfig")]
	NoFishingActivityMileConfig = 2500097,
	[OriginalName("FishingActivitySameMileId")]
	FishingActivitySameMileId = 2500098,
	[OriginalName("FishingActivityRewarded")]
	FishingActivityRewarded = 2500099,
	[OriginalName("PlayerTitleFuncNoOpen")]
	PlayerTitleFuncNoOpen = 2500100,
	[OriginalName("PlayerTitleHadUndress")]
	PlayerTitleHadUndress = 2500101,
	[OriginalName("PlayerTitleHadDress")]
	PlayerTitleHadDress = 2500102,
	[OriginalName("PlayerTitleNoUnlock")]
	PlayerTitleNoUnlock = 2500103,
	[OriginalName("BabelTowerActivityNoOpen")]
	BabelTowerActivityNoOpen = 2500104,
	[OriginalName("BabelTowerLevelNoOpen")]
	BabelTowerLevelNoOpen = 2500105,
	[OriginalName("BabelTowerDeEffectNoFind")]
	BabelTowerDeEffectNoFind = 2500106,
	[OriginalName("BabelTowerDeEffectCanNoChoose")]
	BabelTowerDeEffectCanNoChoose = 2500107,
	[OriginalName("BabelTowerDeEffectMutex")]
	BabelTowerDeEffectMutex = 2500108,
	[OriginalName("BabelTowerNoDailyTask")]
	BabelTowerNoDailyTask = 2500109,
	[OriginalName("BabelTowerTaskNoComplete")]
	BabelTowerTaskNoComplete = 2500110,
	[OriginalName("BabelTowerTaskRewarded")]
	BabelTowerTaskRewarded = 2500111,
	[OriginalName("BabelTowerRoleLimit")]
	BabelTowerRoleLimit = 2500112,
	[OriginalName("BabelTowerNoBuffConfig")]
	BabelTowerNoBuffConfig = 2500113,
	[OriginalName("BabelTowerBuffCanNoChoose")]
	BabelTowerBuffCanNoChoose = 2500114,
	[OriginalName("BabelTowerBuffNumIllegal")]
	BabelTowerBuffNumIllegal = 2500115,
	[OriginalName("BabelTowerBuffChooseCountLimit")]
	BabelTowerBuffChooseCountLimit = 2500116,
	[OriginalName("NoBabelTowerInsComponent")]
	NoBabelTowerInsComponent = 2500117,
	[OriginalName("BabelTowerNoSelectBuff")]
	BabelTowerNoSelectBuff = 2500118,
	[OriginalName("PhantomPolishFuncNoOpen")]
	PhantomPolishFuncNoOpen = 2500119,
	[OriginalName("PhantomPolishHadLevelUp")]
	PhantomPolishHadLevelUp = 2500120,
	[OriginalName("PhantomPolishQualityLimit")]
	PhantomPolishQualityLimit = 2500121,
	[OriginalName("PhantomPolishSamePro")]
	PhantomPolishSamePro = 2500122,
	[OriginalName("ExploreActivityNoOpen")]
	ExploreActivityNoOpen = 2500123,
	[OriginalName("ExploreActivityTaskNoFinish")]
	ExploreActivityTaskNoFinish = 2500124,
	[OriginalName("ExploreActivityTaskRewarded")]
	ExploreActivityTaskRewarded = 2500125,
	[OriginalName("BabelTowerDeTermNoUnlock")]
	BabelTowerDeTermNoUnlock = 2500126,
	[OriginalName("BabelTowerBuffNoUnlock")]
	BabelTowerBuffNoUnlock = 2500127,
	[OriginalName("BabelTowerIsNoDifficult")]
	BabelTowerIsNoDifficult = 2500128,
	[OriginalName("PlayerTitleNoConfig")]
	PlayerTitleNoConfig = 2500129,
	[OriginalName("PlayerFixIndexIllegal")]
	PlayerFixIndexIllegal = 2500130,
	[OriginalName("PlayerFixHadFlag")]
	PlayerFixHadFlag = 2500131,
	[OriginalName("PlayerFixFrontNoFlag")]
	PlayerFixFrontNoFlag = 2500132,
	[OriginalName("BabelTowerNoSelectRoles")]
	BabelTowerNoSelectRoles = 2500133,
	[OriginalName("PhBaErrSelectNum")]
	PhBaErrSelectNum = 2500134,
	[OriginalName("PhBaErrSelectTarget")]
	PhBaErrSelectTarget = 2500135,
	[OriginalName("PhBaNoFighterLogic")]
	PhBaNoFighterLogic = 2500136,
	[OriginalName("PhBaNoChallengeConf")]
	PhBaNoChallengeConf = 2500137,
	[OriginalName("PhBaSlotIllegal")]
	PhBaSlotIllegal = 2500138,
	[OriginalName("PhBaNoEvolveNum")]
	PhBaNoEvolveNum = 2500139,
	[OriginalName("PhBaNoFighter")]
	PhBaNoFighter = 2500140,
	[OriginalName("PhBaNoHandCard")]
	PhBaNoHandCard = 2500141,
	[OriginalName("PhBaNoCardConf")]
	PhBaNoCardConf = 2500142,
	[OriginalName("PhBaNoCardEvolveCountInValid")]
	PhBaNoCardEvolveCountInValid = 2500143,
	[OriginalName("PhBaErrCostNoMatch")]
	PhBaErrCostNoMatch = 2500144,
	[OriginalName("PhBaNoCardRoleConf")]
	PhBaNoCardRoleConf = 2500145,
	[OriginalName("PhBaNoContainSkill")]
	PhBaNoContainSkill = 2500146,
	[OriginalName("PhBaNoSkillConf")]
	PhBaNoSkillConf = 2500147,
	[OriginalName("PhBaNoCardCanNoUse")]
	PhBaNoCardCanNoUse = 2500148,
	[OriginalName("PhBaIsWaitClient")]
	PhBaIsWaitClient = 2500149,
	[OriginalName("PhBaNoDeployRound")]
	PhBaNoDeployRound = 2500150,
	[OriginalName("PhBaNoClientParam")]
	PhBaNoClientParam = 2500151,
	[OriginalName("PhBaNoClientParamMatch")]
	PhBaNoClientParamMatch = 2500152,
	[OriginalName("PhBaErrSelectCardNum")]
	PhBaErrSelectCardNum = 2500153,
	[OriginalName("PhBaErrSelectReplace")]
	PhBaErrSelectReplace = 2500154,
	[OriginalName("PhBaErrPreStep")]
	PhBaErrPreStep = 2500155,
	[OriginalName("PhBaCanNoSelect")]
	PhBaCanNoSelect = 2500156,
	[OriginalName("PhBaConditionLimit")]
	PhBaConditionLimit = 2500157,
	[OriginalName("PhBaNoOwnerFighter")]
	PhBaNoOwnerFighter = 2500158,
	[OriginalName("PhBaNoTriggerFighter")]
	PhBaNoTriggerFighter = 2500159,
	[OriginalName("PhBaSelectParamNull")]
	PhBaSelectParamNull = 2500160,
	[OriginalName("PhBaNoBuffData")]
	PhBaNoBuffData = 2500161,
	[OriginalName("PhBaNoBuffConf")]
	PhBaNoBuffConf = 2500162,
	[OriginalName("PhBaErrCardGroupIndex")]
	PhBaErrCardGroupIndex = 2500163,
	[OriginalName("PhBaCardRoleUnlock")]
	PhBaCardRoleUnlock = 2500164,
	[OriginalName("PhBaNoCardGroupConf")]
	PhBaNoCardGroupConf = 2500165,
	[OriginalName("PhBaSloFull")]
	PhBaSloFull = 2500166,
	[OriginalName("PhBaHandCardEmpty")]
	PhBaHandCardEmpty = 2500167,
	[OriginalName("PbSelectCardNotFound")]
	PbSelectCardNotFound = 2500168,
	[OriginalName("PbSelectCardCount")]
	PbSelectCardCount = 2500169,
	[OriginalName("PbNoNpcFighter")]
	PbNoNpcFighter = 2500170,
	[OriginalName("PbNoPlayerFighter")]
	PbNoPlayerFighter = 2500171,
	[OriginalName("PbBTEventDataIllegal")]
	PbBteventDataIllegal = 2500172,
	[OriginalName("PbNoCardFighter")]
	PbNoCardFighter = 2500173,
	[OriginalName("PbNoHandCardVarData")]
	PbNoHandCardVarData = 2500174,
	[OriginalName("PbNoPosVarData")]
	PbNoPosVarData = 2500175,
	[OriginalName("PbNoHandCard")]
	PbNoHandCard = 2500176,
	[OriginalName("PbNoCardFighterVarData")]
	PbNoCardFighterVarData = 2500177,
	[OriginalName("PbNoNpcConfig")]
	PbNoNpcConfig = 2500178,
	[OriginalName("PbNoCostPoint")]
	PbNoCostPoint = 2500179,
	[OriginalName("PbNoActiveSkill")]
	PbNoActiveSkill = 2500180,
	[OriginalName("PbErrSelectTargets")]
	PbErrSelectTargets = 2500181,
	[OriginalName("PbErrHadFighter")]
	PbErrHadFighter = 2500182,
	[OriginalName("PbErrCardUnmovable")]
	PbErrCardUnmovable = 2500183,
	[OriginalName("PbNoCanSelectTarget")]
	PbNoCanSelectTarget = 2500184,
	[OriginalName("PbCanNotOpOtherUnit")]
	PbCanNotOpOtherUnit = 2500185,
	[OriginalName("PbCanNoBeEvolve")]
	PbCanNoBeEvolve = 2500186,
	[OriginalName("PbKeyCostCanNotOp")]
	PbKeyCostCanNotOp = 2500187,
	[OriginalName("PbNoReChallenge")]
	PbNoReChallenge = 2500188,
	[OriginalName("PbFuncNoOpen")]
	PbFuncNoOpen = 2500189,
	[OriginalName("PbNoRequestReChallenge")]
	PbNoRequestReChallenge = 2500190,
	[OriginalName("PbNoSameSlotIndex")]
	PbNoSameSlotIndex = 2500191,
	[OriginalName("PhBaHaCardEmpty")]
	PhBaHaCardEmpty = 2500192,
	[OriginalName("PhBaPassedChallenge")]
	PhBaPassedChallenge = 2500193,
	[OriginalName("FunPlayNoConfig")]
	FunPlayNoConfig = 2500194,
	[OriginalName("FunPlayNoFinish")]
	FunPlayNoFinish = 2500195,
	[OriginalName("FunPlayHadRewarded")]
	FunPlayHadRewarded = 2500196,
	[OriginalName("PbCardSkillCountLimit")]
	PbCardSkillCountLimit = 2500197,
	[OriginalName("BabelRoleIsSelected")]
	BabelRoleIsSelected = 2500248,
	[OriginalName("BabelNoTalentConfig")]
	BabelNoTalentConfig = 2500249,
	[OriginalName("BabelInnerCanNoOpe")]
	BabelInnerCanNoOpe = 2500250,
	[OriginalName("BabelTalentIsLearned")]
	BabelTalentIsLearned = 2500251,
	[OriginalName("BabelTalentNoFinish")]
	BabelTalentNoFinish = 2500252,
	[OriginalName("BabelNoActivityConfig")]
	BabelNoActivityConfig = 2500253,
	[OriginalName("BabelRankListInCd")]
	BabelRankListInCd = 2500254,
	[OriginalName("FunPlayDayNoOpen")]
	FunPlayDayNoOpen = 2500255,
	[OriginalName("CheckShopConditionFail")]
	CheckShopConditionFail = 2500262,
	[OriginalName("HonamiStoryBagUpdateRepeat")]
	HonamiStoryBagUpdateRepeat = 2500263,
	[OriginalName("HonamiStoryBagNoConfig")]
	HonamiStoryBagNoConfig = 2500264,
	[OriginalName("HonamiStoryNormalAddItemErr")]
	HonamiStoryNormalAddItemErr = 2500265,
	[OriginalName("HonamiStoryNoBagDb")]
	HonamiStoryNoBagDb = 2500266,
	[OriginalName("HonamiStoryUpdateItemSizeIllegal")]
	HonamiStoryUpdateItemSizeIllegal = 2500267,
	[OriginalName("HonamiStoryItemUpdateRepeat")]
	HonamiStoryItemUpdateRepeat = 2500268,
	[OriginalName("HonamiStoryBagHadItem")]
	HonamiStoryBagHadItem = 2500269,
	[OriginalName("HonamiStoryBagPosIllegal")]
	HonamiStoryBagPosIllegal = 2500270,
	[OriginalName("HonamiStoryItemUpdateTypeErr")]
	HonamiStoryItemUpdateTypeErr = 2500271,
	[OriginalName("HonamiStoryBagNoHadItem")]
	HonamiStoryBagNoHadItem = 2500272,
	[OriginalName("HonamiStoryDropItemNoEntityId")]
	HonamiStoryDropItemNoEntityId = 2500273,
	[OriginalName("HonamiStoryDropItemNoEntity")]
	HonamiStoryDropItemNoEntity = 2500274,
	[OriginalName("HonamiStoryNoDropEntity")]
	HonamiStoryNoDropEntity = 2500275,
	[OriginalName("HonamiStoryDropNoItemDb")]
	HonamiStoryDropNoItemDb = 2500276,
	[OriginalName("HonamiStoryItemNoBalance")]
	HonamiStoryItemNoBalance = 2500277,
	[OriginalName("HonamiStoryNoUpdateItem")]
	HonamiStoryNoUpdateItem = 2500278,
	[OriginalName("HonamiStoryCheckMarkNoItemConfig")]
	HonamiStoryCheckMarkNoItemConfig = 2500279,
	[OriginalName("HonamiStoryCheckMarkOverSize")]
	HonamiStoryCheckMarkOverSize = 2500280,
	[OriginalName("HonamiStoryCheckWideOverSize")]
	HonamiStoryCheckWideOverSize = 2500281,
	[OriginalName("HonamiStoryCheckMarkRepeat")]
	HonamiStoryCheckMarkRepeat = 2500282,
	[OriginalName("HonamiStoryActivityNoSame")]
	HonamiStoryActivityNoSame = 2500283,
	[OriginalName("HonamiStoryNoEquipRackData")]
	HonamiStoryNoEquipRackData = 2500284,
	[OriginalName("HonamiStoryNoEquipType")]
	HonamiStoryNoEquipType = 2500285,
	[OriginalName("HonamiStoryNoEquipConfig")]
	HonamiStoryNoEquipConfig = 2500286,
	[OriginalName("HonamiStoryNoEquipTypeNoMatch")]
	HonamiStoryNoEquipTypeNoMatch = 2500287,
	[OriginalName("HonamiStoryActivityIdErr")]
	HonamiStoryActivityIdErr = 2500288,
	[OriginalName("HonamiStoryInnerCanNoModifyRole")]
	HonamiStoryInnerCanNoModifyRole = 2500289,
	[OriginalName("HonamiStoryRoleNoValid")]
	HonamiStoryRoleNoValid = 2500290,
	[OriginalName("HonamiStoryNoChallengeConfig")]
	HonamiStoryNoChallengeConfig = 2500291,
	[OriginalName("NoHonamiStoryInstType")]
	NoHonamiStoryInstType = 2500292,
	[OriginalName("HonamiStoryNoItemConfig")]
	HonamiStoryNoItemConfig = 2500293,
	[OriginalName("HonamiStoryPickDistanceErr")]
	HonamiStoryPickDistanceErr = 2500294,
	[OriginalName("HonamiStoryNoDressWeapon")]
	HonamiStoryNoDressWeapon = 2500295,
	[OriginalName("HonamiStoryNoWeaponConfig")]
	HonamiStoryNoWeaponConfig = 2500296,
	[OriginalName("HonamiStoryWeaponPluginPosErr")]
	HonamiStoryWeaponPluginPosErr = 2500297,
	[OriginalName("HonamiStoryWeaponPluginTypeNoMatch")]
	HonamiStoryWeaponPluginTypeNoMatch = 2500298,
	[OriginalName("HonamiStoryWareHouseOverSize")]
	HonamiStoryWareHouseOverSize = 2500299,
	[OriginalName("HonamiStoryNoOpenSafeBag")]
	HonamiStoryNoOpenSafeBag = 2500300,
	[OriginalName("HonamiStoryNoOpenSafeBagItem")]
	HonamiStoryNoOpenSafeBagItem = 2500301,
	[OriginalName("HonamiStoryBagTypeNoMatch")]
	HonamiStoryBagTypeNoMatch = 2500302,
	[OriginalName("HonamiStoryWeaponPluginNoUnDress")]
	HonamiStoryWeaponPluginNoUnDress = 2500303,
	[OriginalName("HonamiStoryChangeItemPosSame")]
	HonamiStoryChangeItemPosSame = 2500304,
	[OriginalName("HonamiStoryEquipPosError")]
	HonamiStoryEquipPosError = 2500305,
	[OriginalName("HonamiStoryEquipPosRepeat")]
	HonamiStoryEquipPosRepeat = 2500306,
	[OriginalName("HonamiStoryOriPosErr")]
	HonamiStoryOriPosErr = 2500307,
	[OriginalName("HonamiStoryInstCanNoOpe")]
	HonamiStoryInstCanNoOpe = 2500308,
	[OriginalName("HonamiStoryIsRewarded")]
	HonamiStoryIsRewarded = 2500309,
	[OriginalName("HonamiStoryNoFinish")]
	HonamiStoryNoFinish = 2500310,
	[OriginalName("HonamiStoryNoConfig")]
	HonamiStoryNoConfig = 2500311,
	[OriginalName("HonamiStoryHadActivateTalent")]
	HonamiStoryHadActivateTalent = 2500312,
	[OriginalName("HonamiStoryIsUnlocked")]
	HonamiStoryIsUnlocked = 2500313,
	[OriginalName("HonamiStoryItemCanNoSell")]
	HonamiStoryItemCanNoSell = 2500314,
	[OriginalName("HonamiStoryRewardRepeat")]
	HonamiStoryRewardRepeat = 2500315,
	[OriginalName("HonamiStoryInstHadFinish")]
	HonamiStoryInstHadFinish = 2500316,
	[OriginalName("HonamiStoryLifeSupportFullLevel")]
	HonamiStoryLifeSupportFullLevel = 2500317,
	[OriginalName("HonamiStoryDangerLevelIllegal")]
	HonamiStoryDangerLevelIllegal = 2500318,
	[OriginalName("HonamiStoryWeaponHadDress")]
	HonamiStoryWeaponHadDress = 2500319,
	[OriginalName("HonamiStoryItemIsLock")]
	HonamiStoryItemIsLock = 2500320,
	[OriginalName("HonamiStoryFunNoOpen")]
	HonamiStoryFunNoOpen = 2500321,
	[OriginalName("HonamiStoryHadSafeLeave")]
	HonamiStoryHadSafeLeave = 2500322,
	[OriginalName("HonamiStoryInTop")]
	HonamiStoryInTop = 2500323,
	[OriginalName("HonamiStoryAreaNoUnlock")]
	HonamiStoryAreaNoUnlock = 2500324,
	[OriginalName("HonamiStoryPreSlotUnlock")]
	HonamiStoryPreSlotUnlock = 2500325,
	[OriginalName("TotalTopUpNoActivityConfig")]
	TotalTopUpNoActivityConfig = 2500326,
	[OriginalName("TotalTopUpNoFinish")]
	TotalTopUpNoFinish = 2500327,
	[OriginalName("TotalTopUpRewarded")]
	TotalTopUpRewarded = 2500328,
	[OriginalName("TotalTopUpRoleFullChain")]
	TotalTopUpRoleFullChain = 2500329,
	[OriginalName("WeekCardUseRepeat")]
	WeekCardUseRepeat = 2500330,
	[OriginalName("WeekCardNoConfig")]
	WeekCardNoConfig = 2500331,
	[OriginalName("WeekCardNoActive")]
	WeekCardNoActive = 2500332,
	[OriginalName("WeekCardCanNoReward")]
	WeekCardCanNoReward = 2500333,
	[OriginalName("WeekCardRewarded")]
	WeekCardRewarded = 2500334,
	[OriginalName("WeekCardNoEffect")]
	WeekCardNoEffect = 2500335,
	[OriginalName("FlagChallengeTaskNoFinish")]
	FlagChallengeTaskNoFinish = 2500336,
	[OriginalName("FlagChallengeNoConfig")]
	FlagChallengeNoConfig = 2500337,
	[OriginalName("FlagChallengeTaskRewarded")]
	FlagChallengeTaskRewarded = 2500338,
	[OriginalName("FlagChallengeRewardRepeat")]
	FlagChallengeRewardRepeat = 2500339,
	[OriginalName("FlagChallengeNoUnlock")]
	FlagChallengeNoUnlock = 2500340,
	[OriginalName("FeiXuePreheatNoFinish")]
	FeiXuePreheatNoFinish = 2500341,
	[OriginalName("FeiXuePreheatNoConfig")]
	FeiXuePreheatNoConfig = 2500342,
	[OriginalName("FeiXuePreheatRewarded")]
	FeiXuePreheatRewarded = 2500343,
	[OriginalName("FeiXuePreheatRewardRepeat")]
	FeiXuePreheatRewardRepeat = 2500344,
	[OriginalName("ErrOrnamentConfig")]
	ErrOrnamentConfig = 2500345,
	[OriginalName("ErrOrnamentLocked")]
	ErrOrnamentLocked = 2500346,
	[OriginalName("ErrOrnamentDressed")]
	ErrOrnamentDressed = 2500347,
	[OriginalName("ErrOrnamentCanNoDress")]
	ErrOrnamentCanNoDress = 2500348,
	[OriginalName("ErrOrnamentNoDress")]
	ErrOrnamentNoDress = 2500349,
	[OriginalName("BossPilingTaskNoFinish")]
	BossPilingTaskNoFinish = 2500350,
	[OriginalName("BossPilingNoConfig")]
	BossPilingNoConfig = 2500351,
	[OriginalName("BossPilingTaskRewarded")]
	BossPilingTaskRewarded = 2500352,
	[OriginalName("BossPilingRewardRepeat")]
	BossPilingRewardRepeat = 2500353,
	[OriginalName("BossPilingNoUnlock")]
	BossPilingNoUnlock = 2500354,
	[OriginalName("FlagChallengePassed")]
	FlagChallengePassed = 2500355,
	[OriginalName("BossPilingFirstNoFinish")]
	BossPilingFirstNoFinish = 2500356,
	[OriginalName("BossPilingRoleErr")]
	BossPilingRoleErr = 2500357,
	[OriginalName("GachaAccumulateNoConfig")]
	GachaAccumulateNoConfig = 2500358,
	[OriginalName("GachaAccumulateNoInTime")]
	GachaAccumulateNoInTime = 2500359,
	[OriginalName("GachaAccumulateRewarded")]
	GachaAccumulateRewarded = 2500360,
	[OriginalName("GachaAccumulateNoFinish")]
	GachaAccumulateNoFinish = 2500361,
	[OriginalName("GachaAccumulateErrSelectParam")]
	GachaAccumulateErrSelectParam = 2500362,
	[OriginalName("RequestParamRepeat")]
	RequestParamRepeat = 2500363,
	[OriginalName("BossPilingActivityNoOpen")]
	BossPilingActivityNoOpen = 2500364,
	[OriginalName("BossPilingErrMultiGame")]
	BossPilingErrMultiGame = 2500365,
	[OriginalName("SheriffNoConfig")]
	SheriffNoConfig = 2500366,
	[OriginalName("SheriffActivityNoOpen")]
	SheriffActivityNoOpen = 2500367,
	[OriginalName("SheriffFuncNotOpen")]
	SheriffFuncNotOpen = 2500368,
	[OriginalName("SheriffClueNotUnlock")]
	SheriffClueNotUnlock = 2500369,
	[OriginalName("SheriffEndingAlreadyFinish")]
	SheriffEndingAlreadyFinish = 2500370,
	[OriginalName("ErrGiftResonantChainOptionalLimit")]
	ErrGiftResonantChainOptionalLimit = 2500371,
	[OriginalName("DangoBrawlNoConfig")]
	DangoBrawlNoConfig = 2500372,
	[OriginalName("DangoBrawlErrMultiGame")]
	DangoBrawlErrMultiGame = 2500373,
	[OriginalName("DangoBrawlRoleErr")]
	DangoBrawlRoleErr = 2500374,
	[OriginalName("DangoBrawlNoComponent")]
	DangoBrawlNoComponent = 2500375,
	[OriginalName("DangoBrawlSceneStateErr")]
	DangoBrawlSceneStateErr = 2500376,
	[OriginalName("DangoBrawlCoinNotEnough")]
	DangoBrawlCoinNotEnough = 2500377,
	[OriginalName("DangoBrawlShopSlotErr")]
	DangoBrawlShopSlotErr = 2500378,
	[OriginalName("DangoBrawlBagOpTypeErr")]
	DangoBrawlBagOpTypeErr = 2500379,
	[OriginalName("DangoBrawlBagItemNotFound")]
	DangoBrawlBagItemNotFound = 2500380,
	[OriginalName("DangoBrawlBagSlotErr")]
	DangoBrawlBagSlotErr = 2500381,
	[OriginalName("DangoBrawlBagSlotOccupied")]
	DangoBrawlBagSlotOccupied = 2500382,
	[OriginalName("DangoBrawlBagOpDuplicateUid")]
	DangoBrawlBagOpDuplicateUid = 2500383,
	[OriginalName("DangoBrawlComposeNoRecipe")]
	DangoBrawlComposeNoRecipe = 2500384,
	[OriginalName("DangoBrawlSpeItemLimit")]
	DangoBrawlSpeItemLimit = 2500385,
	[OriginalName("DangoBrawlCostOverLimit")]
	DangoBrawlCostOverLimit = 2500386,
	[OriginalName("DangoBrawlBenchFull")]
	DangoBrawlBenchFull = 2500387,
	[OriginalName("CreateCharacterNoContext")]
	CreateCharacterNoContext = 2500388,
	[OriginalName("CreateCharacterStateErr")]
	CreateCharacterStateErr = 2500389,
	[OriginalName("CreateCharacterFlagErr")]
	CreateCharacterFlagErr = 2500390,
	[OriginalName("ErrAlertAreaId")]
	ErrAlertAreaId = 2600000,
	[OriginalName("ErrAlertAreaEnable")]
	ErrAlertAreaEnable = 2600001,
	[OriginalName("ErrAlertAreaDisable")]
	ErrAlertAreaDisable = 2600002,
	[OriginalName("ErrAlertUiEnable")]
	ErrAlertUiEnable = 2600003,
	[OriginalName("ErrAlertUiDisable")]
	ErrAlertUiDisable = 2600004,
	[OriginalName("ErrAlertUiVisible")]
	ErrAlertUiVisible = 2600005,
	[OriginalName("ErrAlertUiInvisible")]
	ErrAlertUiInvisible = 2600006,
	[OriginalName("ErrAlertValueError")]
	ErrAlertValueError = 2600007,
	[OriginalName("ErrAlertSetAlertValueType")]
	ErrAlertSetAlertValueType = 2600008,
	[OriginalName("LevelPlayReportConfigNotExist")]
	LevelPlayReportConfigNotExist = 2600009,
	[OriginalName("LevelPlayReportTypeError")]
	LevelPlayReportTypeError = 2600010,
	[OriginalName("LevelPlayReportVarsEmpty")]
	LevelPlayReportVarsEmpty = 2600011,
	[OriginalName("LevelPlayReportPlayVarsError")]
	LevelPlayReportPlayVarsError = 2600012,
	[OriginalName("CameraAlertHasAlert")]
	CameraAlertHasAlert = 2600013,
	[OriginalName("CameraAlertHasNotAlert")]
	CameraAlertHasNotAlert = 2600014,
	[OriginalName("CameraAlertTagIdNotExist")]
	CameraAlertTagIdNotExist = 2600015,
	[OriginalName("LevelPlayConfigNotExist")]
	LevelPlayConfigNotExist = 2600016,
	[OriginalName("LevelPlayRepeateInstId")]
	LevelPlayRepeateInstId = 2600017,
	[OriginalName("LevelPlayNotBelongInst")]
	LevelPlayNotBelongInst = 2600018,
	[OriginalName("LevelPlayIdsNotExist")]
	LevelPlayIdsNotExist = 2600019,
	[OriginalName("LevelPlayInstCountError")]
	LevelPlayInstCountError = 2600020,
	[OriginalName("LevelPlayCountError")]
	LevelPlayCountError = 2600021,
	[OriginalName("TimerHasPause")]
	TimerHasPause = 2600022,
	[OriginalName("TimerHasNotPause")]
	TimerHasNotPause = 2600023,
	[OriginalName("TimerHasFinish")]
	TimerHasFinish = 2600024,
	[OriginalName("CanNotContinueInst")]
	CanNotContinueInst = 2600025,
	[OriginalName("ChapterNotExist")]
	ChapterNotExist = 2600026,
	[OriginalName("ChapterResultHasFinish")]
	ChapterResultHasFinish = 2600027,
	[OriginalName("ChapterResultNotFinish")]
	ChapterResultNotFinish = 2600028,
	[OriginalName("ChapterResultRewardCanNotTake")]
	ChapterResultRewardCanNotTake = 2600029,
	[OriginalName("ChoiceHasUnlock")]
	ChoiceHasUnlock = 2600030,
	[OriginalName("ChoiceNotUnlock")]
	ChoiceNotUnlock = 2600031,
	[OriginalName("ChapterResultNotExist")]
	ChapterResultNotExist = 2600032,
	[OriginalName("ChapterResultRewardHasTake")]
	ChapterResultRewardHasTake = 2600033,
	[OriginalName("ChoiceNotExist")]
	ChoiceNotExist = 2600034,
	[OriginalName("InspirationNotEnough")]
	InspirationNotEnough = 2600035,
	[OriginalName("ActivityRewardCanNotTake")]
	ActivityRewardCanNotTake = 2600036,
	[OriginalName("ActivityResultNotExist")]
	ActivityResultNotExist = 2600037,
	[OriginalName("ScheduleRewardNotExist")]
	ScheduleRewardNotExist = 2600038,
	[OriginalName("ScheduleRewardHasTake")]
	ScheduleRewardHasTake = 2600039,
	[OriginalName("ScheduleRewardCanNotTake")]
	ScheduleRewardCanNotTake = 2600040,
	[OriginalName("ActivityRewardHasTake")]
	ActivityRewardHasTake = 2600041,
	[OriginalName("QuestWaitConfirmResource")]
	QuestWaitConfirmResource = 2600042,
	[OriginalName("HasGuest")]
	HasGuest = 2600043,
	[OriginalName("QuestConfigNotExist")]
	QuestConfigNotExist = 2600044,
	[OriginalName("QuestDataNotExist")]
	QuestDataNotExist = 2600045,
	[OriginalName("ErrorQuestState")]
	ErrorQuestState = 2600046,
	[OriginalName("QuestCanNotSetFocus")]
	QuestCanNotSetFocus = 2600047,
	[OriginalName("ErrorQuestNotFocus")]
	ErrorQuestNotFocus = 2600048,
	[OriginalName("QuestIncDicNotExist")]
	QuestIncDicNotExist = 2600049,
	[OriginalName("QuestFocusWaitAccept")]
	QuestFocusWaitAccept = 2600050,
	[OriginalName("ErrQuestResourceState")]
	ErrQuestResourceState = 2600051,
	[OriginalName("NoNeedDownloadQuestResource")]
	NoNeedDownloadQuestResource = 2600052,
	[OriginalName("HasFinishQuestResource")]
	HasFinishQuestResource = 2600053,
	[OriginalName("ErrInteracTreeSuspend")]
	ErrInteracTreeSuspend = 2600054,
	[OriginalName("InQuestFocusMode")]
	InQuestFocusMode = 2600055,
	[OriginalName("MultiModeCannotSetQuestFocus")]
	MultiModeCannotSetQuestFocus = 2600056,
	[OriginalName("MultiModeCannotCancelQuestFocus")]
	MultiModeCannotCancelQuestFocus = 2600057,
	[OriginalName("InstanceCannotSetQuestFocus")]
	InstanceCannotSetQuestFocus = 2600058,
	[OriginalName("InstanceCannotCancelQuestFocus")]
	InstanceCannotCancelQuestFocus = 2600059,
	[OriginalName("QuestFocusModeCannotAcceptQuest")]
	QuestFocusModeCannotAcceptQuest = 2600060,
	[OriginalName("ErrorNotFocusWaitQuest")]
	ErrorNotFocusWaitQuest = 2600061,
	[OriginalName("ErrorBanInteractEntity")]
	ErrorBanInteractEntity = 2600062,
	[OriginalName("DisabledFocusMode")]
	DisabledFocusMode = 2600063,
	[OriginalName("ErrorNotVaildGlobalSetting")]
	ErrorNotVaildGlobalSetting = 2600064,
	[OriginalName("ErrorSameGlobalSetting")]
	ErrorSameGlobalSetting = 2600065,
	[OriginalName("ErrorNotVaildBtObjSetting")]
	ErrorNotVaildBtObjSetting = 2600066,
	[OriginalName("ErrorSameBtObjSetting")]
	ErrorSameBtObjSetting = 2600067,
	[OriginalName("CopyUserLoginInvalidToken")]
	CopyUserLoginInvalidToken = 2600068,
	[OriginalName("LoginInvalidToken")]
	LoginInvalidToken = 2600069,
	[OriginalName("AccessInvalidToken")]
	AccessInvalidToken = 2600070,
	[OriginalName("ErrNotAtomicProcessChildQuest")]
	ErrNotAtomicProcessChildQuest = 2600071,
	[OriginalName("ErrNotAtomicProcessStoveCoreFall")]
	ErrNotAtomicProcessStoveCoreFall = 2600072,
	[OriginalName("ErrSplineEntityIdNotExist")]
	ErrSplineEntityIdNotExist = 2600073,
	[OriginalName("ErrSplineEntityNotExist")]
	ErrSplineEntityNotExist = 2600074,
	[OriginalName("MotorFightInstNotLevelConfig")]
	MotorFightInstNotLevelConfig = 2600075,
	[OriginalName("MotorFightSubLevelNotFind")]
	MotorFightSubLevelNotFind = 2600076,
	[OriginalName("MotorFightNextSubLevelNotExist")]
	MotorFightNextSubLevelNotExist = 2600077,
	[OriginalName("MotorFightErrorSubLevel")]
	MotorFightErrorSubLevel = 2600078,
	[OriginalName("MotorFightHasEnterSubLevel")]
	MotorFightHasEnterSubLevel = 2600079,
	[OriginalName("MotorFightCurSubLevelNotKillFinish")]
	MotorFightCurSubLevelNotKillFinish = 2600080,
	[OriginalName("MotorFightHasNotEnterSubLevel")]
	MotorFightHasNotEnterSubLevel = 2600081,
	[OriginalName("MotorFightCusSubLevelHasNotKillFinish")]
	MotorFightCusSubLevelHasNotKillFinish = 2600082,
	[OriginalName("MotorFightCurWaveNotFound")]
	MotorFightCurWaveNotFound = 2600083,
	[OriginalName("MotorFightErrorKillParams")]
	MotorFightErrorKillParams = 2600084,
	[OriginalName("MotorFighttExceedRefreshMonster")]
	MotorFighttExceedRefreshMonster = 2600085,
	[OriginalName("MotorFighttExceedRefreshBoss")]
	MotorFighttExceedRefreshBoss = 2600086,
	[OriginalName("MotorFightNotKillBoss")]
	MotorFightNotKillBoss = 2600087,
	[OriginalName("MotorFightBossDropCollectionHasSelect")]
	MotorFightBossDropCollectionHasSelect = 2600088,
	[OriginalName("MotorFightSelectPosCollectionNotExist")]
	MotorFightSelectPosCollectionNotExist = 2600089,
	[OriginalName("MotorFightCollectionConfigNotExist")]
	MotorFightCollectionConfigNotExist = 2600090,
	[OriginalName("MotorFightWaveGroupNotExist")]
	MotorFightWaveGroupNotExist = 2600091,
	[OriginalName("MotorFightBossMustKilled")]
	MotorFightBossMustKilled = 2600092,
	[OriginalName("MotorFightBossNotExist")]
	MotorFightBossNotExist = 2600093,
	[OriginalName("MotorFightSelectBuffGateNotExist")]
	MotorFightSelectBuffGateNotExist = 2600094,
	[OriginalName("MotorFightCurSubLevelCollectionNoSelectFinish")]
	MotorFightCurSubLevelCollectionNoSelectFinish = 2600095,
	[OriginalName("MotorFightSubLevelConfigNotFind")]
	MotorFightSubLevelConfigNotFind = 2600096,
	[OriginalName("MotorFightSubLevelIndexError")]
	MotorFightSubLevelIndexError = 2600097,
	[OriginalName("MotorFightBossHasKilled")]
	MotorFightBossHasKilled = 2600098,
	[OriginalName("MotorFightBossHasNotRefreshTimes")]
	MotorFightBossHasNotRefreshTimes = 2600099,
	[OriginalName("MotorFightBossDropCollectionError")]
	MotorFightBossDropCollectionError = 2600100,
	[OriginalName("MotorFightHasNotKillBossInfo")]
	MotorFightHasNotKillBossInfo = 2600101,
	[OriginalName("MotorFightIsLastBoss")]
	MotorFightIsLastBoss = 2600102,
	[OriginalName("MotorFightBuffGateHasSelect")]
	MotorFightBuffGateHasSelect = 2600103,
	[OriginalName("MotorFightSubLevelStateError")]
	MotorFightSubLevelStateError = 2600104,
	[OriginalName("MotorFightSubLevelNotFound")]
	MotorFightSubLevelNotFound = 2600105,
	[OriginalName("MotorFightHasGameOver")]
	MotorFightHasGameOver = 2600106,
	[OriginalName("MotorFightCurWaveNotExist")]
	MotorFightCurWaveNotExist = 2600107,
	[OriginalName("MotorFightCurWaveNotKillFinish")]
	MotorFightCurWaveNotKillFinish = 2600108,
	[OriginalName("SpecificInstDbDataLoading")]
	SpecificInstDbDataLoading = 2600109,
	[OriginalName("SpecificInstDbDataLoadError")]
	SpecificInstDbDataLoadError = 2600110,
	[OriginalName("RecallConfigNotExist")]
	RecallConfigNotExist = 2600111,
	[OriginalName("QuestNotFinish")]
	QuestNotFinish = 2600112,
	[OriginalName("HasInRecallScene")]
	HasInRecallScene = 2600113,
	[OriginalName("EntityConfigNotFound")]
	EntityConfigNotFound = 2600114,
	[OriginalName("InstConfigNotFound")]
	InstConfigNotFound = 2600115,
	[OriginalName("FastReturnPosTypeNotSupport")]
	FastReturnPosTypeNotSupport = 2600116,
	[OriginalName("FastReturnPosConfigError")]
	FastReturnPosConfigError = 2600117,
	[OriginalName("TrackCustomBoardIsNull")]
	TrackCustomBoardIsNull = 2600118,
	[OriginalName("BtNodeConfigNotExist")]
	BtNodeConfigNotExist = 2600119,
	[OriginalName("BtNodeObjNotExist")]
	BtNodeObjNotExist = 2600120,
	[OriginalName("LevelPlayNotExist")]
	LevelPlayNotExist = 2600121,
	[OriginalName("LevelPlayDbDataNotExist")]
	LevelPlayDbDataNotExist = 2600122,
	[OriginalName("NotInRecallInst")]
	NotInRecallInst = 2600123,
	[OriginalName("SpecificRecallInfoNotExist")]
	SpecificRecallInfoNotExist = 2600124,
	[OriginalName("ElementalTypeNotMatch")]
	ElementalTypeNotMatch = 2600125,
	[OriginalName("ElementalMatchTypeIsEmpty")]
	ElementalMatchTypeIsEmpty = 2600126,
	[OriginalName("ErrComponentConfigNotExist")]
	ErrComponentConfigNotExist = 2600127,
	[OriginalName("ErrHasHandCasketCore")]
	ErrHasHandCasketCore = 2600128,
	[OriginalName("ErrNotHandCasketCore")]
	ErrNotHandCasketCore = 2600129,
	[OriginalName("ErrFoundationHasCore")]
	ErrFoundationHasCore = 2600130,
	[OriginalName("ErrFoundationHasNotCore")]
	ErrFoundationHasNotCore = 2600131,
	[OriginalName("ErrFoundationInteractCondNotMatch")]
	ErrFoundationInteractCondNotMatch = 2600132,
	[OriginalName("ErrElementalTypeNotMatch")]
	ErrElementalTypeNotMatch = 2600133,
	[OriginalName("ErrElementalHolderNotEnable")]
	ErrElementalHolderNotEnable = 2600134,
	[OriginalName("ElementalBoxNotInFoundation")]
	ElementalBoxNotInFoundation = 2600135,
	[OriginalName("ErrElementalBoxConfigNotExist")]
	ErrElementalBoxConfigNotExist = 2600136,
	[OriginalName("ErrMultigameQuestRecall")]
	ErrMultigameQuestRecall = 2600137,
	[OriginalName("ErrActionGetItemHasNotFreeSize")]
	ErrActionGetItemHasNotFreeSize = 2600138,
	[OriginalName("ErrInForceClosedArea")]
	ErrInForceClosedArea = 2600139,
	[OriginalName("DetailRecallInfoNotExist")]
	DetailRecallInfoNotExist = 2600140,
	[OriginalName("RecallDungeonIdNotExist")]
	RecallDungeonIdNotExist = 2600141,
	[OriginalName("HasExistFastJumpNode")]
	HasExistFastJumpNode = 2600142,
	[OriginalName("ErrTreeNotRunningStatus")]
	ErrTreeNotRunningStatus = 2600143,
	[OriginalName("ErrBtTypeNotSupport")]
	ErrBtTypeNotSupport = 2600144,
	[OriginalName("RecallBigWorldSceneNotExist")]
	RecallBigWorldSceneNotExist = 2600145,
	[OriginalName("IsNotRecallBigWorldInst")]
	IsNotRecallBigWorldInst = 2600146,
	[OriginalName("RecallInstConfigNotExist")]
	RecallInstConfigNotExist = 2600147,
	[OriginalName("ErrSavePlayerData")]
	ErrSavePlayerData = 2600148,
	[OriginalName("ErrorCodeIdCreateRuleChange2")]
	IdCreateRuleChange2 = 2700001,
	[OriginalName("RacingBetsActivityIdErr")]
	RacingBetsActivityIdErr = 2700002,
	[OriginalName("RacingBetsActivityDataErr")]
	RacingBetsActivityDataErr = 2700003,
	[OriginalName("RacingBetsRewardConfErr")]
	RacingBetsRewardConfErr = 2700004,
	[OriginalName("RacingBetsTaskIdNotExist")]
	RacingBetsTaskIdNotExist = 2700005,
	[OriginalName("RacingBetsTaskRewarded")]
	RacingBetsTaskRewarded = 2700006,
	[OriginalName("RacingBetsTaskUndone")]
	RacingBetsTaskUndone = 2700007,
	[OriginalName("RacingBetsTaskRewardFail")]
	RacingBetsTaskRewardFail = 2700008,
	[OriginalName("RacingBetsSeasonConfErr")]
	RacingBetsSeasonConfErr = 2700009,
	[OriginalName("RacingBetsLegMatchIdNotExist")]
	RacingBetsLegMatchIdNotExist = 2700010,
	[OriginalName("RacingBetsOddsTimesErr")]
	RacingBetsOddsTimesErr = 2700011,
	[OriginalName("RacingBetsOddsVersionErr")]
	RacingBetsOddsVersionErr = 2700012,
	[OriginalName("RacingBetsOddsVersionCodeErr")]
	RacingBetsOddsVersionCodeErr = 2700013,
	[OriginalName("RacingBetsOddsConfErr")]
	RacingBetsOddsConfErr = 2700014,
	[OriginalName("RacingBetsOddsDangoErr")]
	RacingBetsOddsDangoErr = 2700015,
	[OriginalName("RacingBetsOddsDangoConfErr")]
	RacingBetsOddsDangoConfErr = 2700016,
	[OriginalName("RacingBetsOddsTimeErr")]
	RacingBetsOddsTimeErr = 2700017,
	[OriginalName("RacingBetsOddsRetry")]
	RacingBetsOddsRetry = 2700018,
	[OriginalName("RacingBetsCostFundsErr")]
	RacingBetsCostFundsErr = 2700019,
	[OriginalName("RacingBetsGearTimesLimit")]
	RacingBetsGearTimesLimit = 2700020,
	[OriginalName("RacingBetsGearInfoErr")]
	RacingBetsGearInfoErr = 2700021,
	[OriginalName("RacingBetsGearRefundParamErr")]
	RacingBetsGearRefundParamErr = 2700022,
	[OriginalName("RacingBetsGearRefundFail")]
	RacingBetsGearRefundFail = 2700023,
	[OriginalName("RacingBetsGearNotRefund")]
	RacingBetsGearNotRefund = 2700024,
	[OriginalName("RacingBetsActivityConfErr")]
	RacingBetsActivityConfErr = 2700025,
	[OriginalName("RacingBetsOddsFundsLack")]
	RacingBetsOddsFundsLack = 2700026,
	[OriginalName("RacingBetsOddsLack")]
	RacingBetsOddsLack = 2700027,
	[OriginalName("RacingBetsGroupNotExist")]
	RacingBetsGroupNotExist = 2700028,
	[OriginalName("RacingBetsGroupConfNotExist")]
	RacingBetsGroupConfNotExist = 2700029,
	[OriginalName("RacingBetsGroupConfError")]
	RacingBetsGroupConfError = 2700030,
	[OriginalName("RacingBetsNotInInst")]
	RacingBetsNotInInst = 2700031,
	[OriginalName("RacingBetsFundsNotEnough")]
	RacingBetsFundsNotEnough = 2700032,
	[OriginalName("RacingBetsFundsCalcErr")]
	RacingBetsFundsCalcErr = 2700033,
	[OriginalName("RacingBetsLegMatchNotOpen")]
	RacingBetsLegMatchNotOpen = 2700034,
	[OriginalName("RacingBetsDangoActionTypeErr")]
	RacingBetsDangoActionTypeErr = 2700035,
	[OriginalName("RacingBetsDangoMatchParamErr")]
	RacingBetsDangoMatchParamErr = 2700036,
	[OriginalName("RacingBetsInstSubTypeErr")]
	RacingBetsInstSubTypeErr = 2700037,
	[OriginalName("RacingBetsEntityErr")]
	RacingBetsEntityErr = 2700038,
	[OriginalName("RacingBetsLegMatchIdErr")]
	RacingBetsLegMatchIdErr = 2700039,
	[OriginalName("RacingBetsBulletScreenTableNotExist")]
	RacingBetsBulletScreenTableNotExist = 2700040,
	[OriginalName("RacingBetsBulletScreenIdErr")]
	RacingBetsBulletScreenIdErr = 2700041,
	[OriginalName("RacingBetsBulletActionIndexNotExist")]
	RacingBetsBulletActionIndexNotExist = 2700042,
	[OriginalName("RacingBetsBulletScreenLegMatchNotExist")]
	RacingBetsBulletScreenLegMatchNotExist = 2700043,
	[OriginalName("RacingBetsBulletNotFundOpenRankCurTime")]
	RacingBetsBulletNotFundOpenRankCurTime = 2700044,
	[OriginalName("RacingBetsBulletGetRankErr")]
	RacingBetsBulletGetRankErr = 2700045,
	[OriginalName("RacingBetsBulletCD")]
	RacingBetsBulletCd = 2700046,
	[OriginalName("ActivityLinkageActivityIdConfErr")]
	ActivityLinkageActivityIdConfErr = 2700047,
	[OriginalName("ActivityLinkageConfErr")]
	ActivityLinkageConfErr = 2700048,
	[OriginalName("ActivityLinkageRewardErr")]
	ActivityLinkageRewardErr = 2700049,
	[OriginalName("ActivityLinkageDataErr")]
	ActivityLinkageDataErr = 2700050,
	[OriginalName("ActivityLinkageConfIndexErr")]
	ActivityLinkageConfIndexErr = 2700051,
	[OriginalName("ActivityLinkageRewardStatusErr")]
	ActivityLinkageRewardStatusErr = 2700052,
	[OriginalName("ActivityLinkagePageTimeErr")]
	ActivityLinkagePageTimeErr = 2700053,
	[OriginalName("RacingBetsdynamicOddsConfErr")]
	RacingBetsdynamicOddsConfErr = 2700054,
	[OriginalName("RacingBetsdynamicOddsProportionErr")]
	RacingBetsdynamicOddsProportionErr = 2700055,
	[OriginalName("RacingBetsDangoDataNotExist")]
	RacingBetsDangoDataNotExist = 2700056,
	[OriginalName("RacingBetsMatchDataErr")]
	RacingBetsMatchDataErr = 2700057,
	[OriginalName("RacingBetsMatchRoundTimeErr")]
	RacingBetsMatchRoundTimeErr = 2700058,
	[OriginalName("RacingBetsNotGear")]
	RacingBetsNotGear = 2700059,
	[OriginalName("RacingBetsLegSettle")]
	RacingBetsLegSettle = 2700060,
	[OriginalName("RacingBetsRankNotOpen")]
	RacingBetsRankNotOpen = 2700061,
	[OriginalName("RacingBetsActionIndexErr")]
	RacingBetsActionIndexErr = 2700062,
	[OriginalName("RacingBetsMatchRoundNotFund")]
	RacingBetsMatchRoundNotFund = 2700063,
	[OriginalName("RacingBetsDangoConfNotExist")]
	RacingBetsDangoConfNotExist = 2700064,
	[OriginalName("RacingBetsDangoTemplateConfNotExist")]
	RacingBetsDangoTemplateConfNotExist = 2700065,
	[OriginalName("RacingBetsDangoEntityCreateFail")]
	RacingBetsDangoEntityCreateFail = 2700066,
	[OriginalName("RacingBetsLegMatchConfNotExist")]
	RacingBetsLegMatchConfNotExist = 2700067,
	[OriginalName("PhantomBattleCardUnlocked")]
	PhantomBattleCardUnlocked = 2700068,
	[OriginalName("PhantomBattleActDataNotExist")]
	PhantomBattleActDataNotExist = 2700069,
	[OriginalName("RacingBetsLegNextOddsErr")]
	RacingBetsLegNextOddsErr = 2700070,
	[OriginalName("RacingBetsRankNotExist")]
	RacingBetsRankNotExist = 2700071,
	[OriginalName("RacingBetsPlayerNotExistInRank")]
	RacingBetsPlayerNotExistInRank = 2700072,
	[OriginalName("PhantomBattleCardTableNotExist")]
	PhantomBattleCardTableNotExist = 2700073,
	[OriginalName("PhantomBattleCardNumLimit")]
	PhantomBattleCardNumLimit = 2700074,
	[OriginalName("PhantomBattleActTableNotExist")]
	PhantomBattleActTableNotExist = 2700075,
	[OriginalName("PhantomBattleCardGroupLimit")]
	PhantomBattleCardGroupLimit = 2700076,
	[OriginalName("PhantomBattleGroupLimit")]
	PhantomBattleGroupLimit = 2700077,
	[OriginalName("PhantomBattleMainCostLimit")]
	PhantomBattleMainCostLimit = 2700078,
	[OriginalName("PhantomBattleCardLocked")]
	PhantomBattleCardLocked = 2700079,
	[OriginalName("PhantomBattleGroupNameLimit")]
	PhantomBattleGroupNameLimit = 2700080,
	[OriginalName("PhantomBattleGroupNotExist")]
	PhantomBattleGroupNotExist = 2700081,
	[OriginalName("PhantomBattleRomoveReason")]
	PhantomBattleRomoveReason = 2700082,
	[OriginalName("RacingBetsBulletIdErr")]
	RacingBetsBulletIdErr = 2700083,
	[OriginalName("RacingBetsPlayerDataNotExist")]
	RacingBetsPlayerDataNotExist = 2700084,
	[OriginalName("RacingBetsTaskDataNotExist")]
	RacingBetsTaskDataNotExist = 2700085,
	[OriginalName("PhantomBattleGroupElementLimit")]
	PhantomBattleGroupElementLimit = 2700086,
	[OriginalName("PhantomBattleOutLookUped")]
	PhantomBattleOutLookUped = 2700087,
	[OriginalName("PhantomBattleTaskConfNotExist")]
	PhantomBattleTaskConfNotExist = 2700088,
	[OriginalName("PhantomBattleConditionDataErr")]
	PhantomBattleConditionDataErr = 2700089,
	[OriginalName("PhantomBattleConditionConfNotExist")]
	PhantomBattleConditionConfNotExist = 2700090,
	[OriginalName("PhantomBattleConditionGroupConfNotExist")]
	PhantomBattleConditionGroupConfNotExist = 2700091,
	[OriginalName("PhantomBattleTaskStutas")]
	PhantomBattleTaskStutas = 2700092,
	[OriginalName("PhantomBattleTaskReward")]
	PhantomBattleTaskReward = 2700093,
	[OriginalName("PhantomBattleTaskNotFinish")]
	PhantomBattleTaskNotFinish = 2700094,
	[OriginalName("PhantomBattleTaskProgressErr")]
	PhantomBattleTaskProgressErr = 2700095,
	[OriginalName("PhantomBattleBadgeUnlocked")]
	PhantomBattleBadgeUnlocked = 2700096,
	[OriginalName("PhantomBattleLevelConfNotExist")]
	PhantomBattleLevelConfNotExist = 2700097,
	[OriginalName("PhantomBattBadgeRewardConfNotExist")]
	PhantomBattBadgeRewardConfNotExist = 2700098,
	[OriginalName("PhantomBattCardRewardConfNotExist")]
	PhantomBattCardRewardConfNotExist = 2700099,
	[OriginalName("PhantomBattBadgeUnlockNotEnough")]
	PhantomBattBadgeUnlockNotEnough = 2700100,
	[OriginalName("PhantomBattBadgeConfErr")]
	PhantomBattBadgeConfErr = 2700101,
	[OriginalName("PhantomBattBadgeRewardErr")]
	PhantomBattBadgeRewardErr = 2700102,
	[OriginalName("PhantomBattleLevelRewardConfNotExist")]
	PhantomBattleLevelRewardConfNotExist = 2700103,
	[OriginalName("PhantomBattCardUnlockNotEnough")]
	PhantomBattCardUnlockNotEnough = 2700104,
	[OriginalName("PhantomBattCardRewardConfErr")]
	PhantomBattCardRewardConfErr = 2700105,
	[OriginalName("PhantomBattLvNotEnough")]
	PhantomBattLvNotEnough = 2700106,
	[OriginalName("PhantomBattLvRewardConfErr")]
	PhantomBattLvRewardConfErr = 2700107,
	[OriginalName("PhantomBattCardRewardErr")]
	PhantomBattCardRewardErr = 2700108,
	[OriginalName("PhantomBattLvRewardErr")]
	PhantomBattLvRewardErr = 2700109,
	[OriginalName("PhantomBattLvRewardConfNotExist")]
	PhantomBattLvRewardConfNotExist = 2700110,
	[OriginalName("PhantomBattRoleLock")]
	PhantomBattRoleLock = 2700111,
	[OriginalName("PhantomBattRoleReward")]
	PhantomBattRoleReward = 2700112,
	[OriginalName("PhantomBattRoleRewardErr")]
	PhantomBattRoleRewardErr = 2700113,
	[OriginalName("PhantomBattPassRewardErr")]
	PhantomBattPassRewardErr = 2700114,
	[OriginalName("PhantomBattFirstPassRewardErr")]
	PhantomBattFirstPassRewardErr = 2700115,
	[OriginalName("PhantomBattleChallengeConfNotFind")]
	PhantomBattleChallengeConfNotFind = 2700116,
	[OriginalName("PhantomBattleChallengeOpenLimit")]
	PhantomBattleChallengeOpenLimit = 2700117,
	[OriginalName("PhantomBattleParamLimit")]
	PhantomBattleParamLimit = 2700118,
	[OriginalName("PhantomBattleParamRepeat")]
	PhantomBattleParamRepeat = 2700119,
	[OriginalName("PhantomBattleFuncOpenChallengeRepeat")]
	PhantomBattleFuncOpenChallengeRepeat = 2700120,
	[OriginalName("PhantomBattleFuncOpenCardGroup")]
	PhantomBattleFuncOpenCardGroup = 2700121,
	[OriginalName("PhantomBattleFuncOpenCard")]
	PhantomBattleFuncOpenCard = 2700122,
	[OriginalName("PhantomBattleFuncOpenCardOutlookUp")]
	PhantomBattleFuncOpenCardOutlookUp = 2700123,
	[OriginalName("PhantomBattleCardNotAllowBuy")]
	PhantomBattleCardNotAllowBuy = 2700124,
	[OriginalName("FloroRanchHasUnSettleIns")]
	FloroRanchHasUnSettleIns = 2700125,
	[OriginalName("FloroRanchSubInsConfNotExist")]
	FloroRanchSubInsConfNotExist = 2700126,
	[OriginalName("FloroRanchRacesLimit")]
	FloroRanchRacesLimit = 2700127,
	[OriginalName("FloroRanchBaseTerrainLimit")]
	FloroRanchBaseTerrainLimit = 2700128,
	[OriginalName("FloroRanchBaseCardLimit")]
	FloroRanchBaseCardLimit = 2700129,
	[OriginalName("FloroRanchRaceRepeat")]
	FloroRanchRaceRepeat = 2700130,
	[OriginalName("FloroRanchGamePlayNotExist")]
	FloroRanchGamePlayNotExist = 2700131,
	[OriginalName("FloroRanchGamePlayGachaNotExist")]
	FloroRanchGamePlayGachaNotExist = 2700132,
	[OriginalName("FloroRanchCardNotExistInGacha")]
	FloroRanchCardNotExistInGacha = 2700133,
	[OriginalName("FloroRanchPhantomCreateFail")]
	FloroRanchPhantomCreateFail = 2700134,
	[OriginalName("FloroRanchTributeCoinLimit")]
	FloroRanchTributeCoinLimit = 2700135,
	[OriginalName("FloroRanchRaceNotEnough")]
	FloroRanchRaceNotEnough = 2700136,
	[OriginalName("FloroRanchStageNotSettle")]
	FloroRanchStageNotSettle = 2700137,
	[OriginalName("FloroRanchActivitysNotFind")]
	FloroRanchActivitysNotFind = 2700138,
	[OriginalName("FloroRanchGamePlayShopNotExist")]
	FloroRanchGamePlayShopNotExist = 2700139,
	[OriginalName("FloroRanchGamePlayShopItemNotExist")]
	FloroRanchGamePlayShopItemNotExist = 2700140,
	[OriginalName("FloroRanchDiamondNotEnough")]
	FloroRanchDiamondNotEnough = 2700141,
	[OriginalName("FloroRanchCardTableNotExist")]
	FloroRanchCardTableNotExist = 2700142,
	[OriginalName("FloroRanchToyTableNotExist")]
	FloroRanchToyTableNotExist = 2700143,
	[OriginalName("FloroRanchTerrainTableNotExist")]
	FloroRanchTerrainTableNotExist = 2700144,
	[OriginalName("FloroRanchToyNumLimit")]
	FloroRanchToyNumLimit = 2700145,
	[OriginalName("FloroRanchNotEnoughToyIndex")]
	FloroRanchNotEnoughToyIndex = 2700146,
	[OriginalName("FloroRanchToyCreateFail")]
	FloroRanchToyCreateFail = 2700147,
	[OriginalName("FloroRanchCardGroupTableNotExist")]
	FloroRanchCardGroupTableNotExist = 2700148,
	[OriginalName("FloroRanchCardGroupNotExist")]
	FloroRanchCardGroupNotExist = 2700149,
	[OriginalName("FloroRanchBuffTableNotExist")]
	FloroRanchBuffTableNotExist = 2700150,
	[OriginalName("FloroRanchRemoveUnitNotExist")]
	FloroRanchRemoveUnitNotExist = 2700151,
	[OriginalName("PhantomBattleCardMaxLimit")]
	PhantomBattleCardMaxLimit = 2700152,
	[OriginalName("FloroRanchRefreshTableNotExist")]
	FloroRanchRefreshTableNotExist = 2700153,
	[OriginalName("FloroRanchPlayTaskNotExist")]
	FloroRanchPlayTaskNotExist = 2700154,
	[OriginalName("FloroRanchSkillTableNotExist")]
	FloroRanchSkillTableNotExist = 2700155,
	[OriginalName("FloroRanchSkillUseTimesLimit")]
	FloroRanchSkillUseTimesLimit = 2700156,
	[OriginalName("FloroRanchSkillLogicNotExist")]
	FloroRanchSkillLogicNotExist = 2700157,
	[OriginalName("FloroRanchSkillLogicErr")]
	FloroRanchSkillLogicErr = 2700158,
	[OriginalName("FloroRanchSkillLogicFail")]
	FloroRanchSkillLogicFail = 2700159,
	[OriginalName("PhantomBattleNameLimitConfErr")]
	PhantomBattleNameLimitConfErr = 2700160,
	[OriginalName("FloroRanchNotEnableUnlimitedMode")]
	FloroRanchNotEnableUnlimitedMode = 2700161,
	[OriginalName("PhantomBattleLimitTime")]
	PhantomBattleLimitTime = 2700162,
	[OriginalName("FloroRanchToyWeightConfErr")]
	FloroRanchToyWeightConfErr = 2700163,
	[OriginalName("FloroRanchAnimalNumLimit")]
	FloroRanchAnimalNumLimit = 2700164,
	[OriginalName("FloroRanchRaceTableNotFind")]
	FloroRanchRaceTableNotFind = 2700165,
	[OriginalName("FloroRanchRaceLock")]
	FloroRanchRaceLock = 2700166,
	[OriginalName("FloroRanchSkillLock")]
	FloroRanchSkillLock = 2700167,
	[OriginalName("FloroRanchSubInsLock")]
	FloroRanchSubInsLock = 2700168,
	[OriginalName("RoleSelfBgmUnableOperate")]
	RoleSelfBgmUnableOperate = 2700169,
	[OriginalName("RoleSelfBgmFlyTableNotExist")]
	RoleSelfBgmFlyTableNotExist = 2700170,
	[OriginalName("RoleSelfBgmUnableOp")]
	RoleSelfBgmUnableOp = 2700171,
	[OriginalName("FloroRanchInsLock")]
	FloroRanchInsLock = 2700172,
	[OriginalName("FloroRanchInsConfNotFind")]
	FloroRanchInsConfNotFind = 2700173,
	[OriginalName("FloroRanchInsIdNotFind")]
	FloroRanchInsIdNotFind = 2700174,
	[OriginalName("FloroRanchInsRaceNotInReq")]
	FloroRanchInsRaceNotInReq = 2700175,
	[OriginalName("FloroRanchUnEnableTribute")]
	FloroRanchUnEnableTribute = 2700176,
	[OriginalName("FloroRanchIsMulti")]
	FloroRanchIsMulti = 2700177,
	[OriginalName("ButtonLockParamLimit")]
	ButtonLockParamLimit = 2700178,
	[OriginalName("ButtonLockParamRepeat")]
	ButtonLockParamRepeat = 2700179,
	[OriginalName("PhantomBattlePlayerCardGroupBuildErr")]
	PhantomBattlePlayerCardGroupBuildErr = 2700180,
	[OriginalName("PhantomBattleNpcCardGroupBuildErr")]
	PhantomBattleNpcCardGroupBuildErr = 2700181,
	[OriginalName("PhantomBattleNpcRecordLoadFail")]
	PhantomBattleNpcRecordLoadFail = 2700182,
	[OriginalName("PhantomBattleCardTypeErr")]
	PhantomBattleCardTypeErr = 2700183,
	[OriginalName("PhantomBattleActTypeErr")]
	PhantomBattleActTypeErr = 2700184,
	[OriginalName("PhantomNoDurableSkill")]
	PhantomNoDurableSkill = 2700185,
	[OriginalName("PhantomBattleAreaCardNumLimit")]
	PhantomBattleAreaCardNumLimit = 2700186,
	[OriginalName("PhantomBattleItemCardNumLimit")]
	PhantomBattleItemCardNumLimit = 2700187,
	[OriginalName("PhantomBattleCallTaskNumErr")]
	PhantomBattleCallTaskNumErr = 2700188,
	[OriginalName("PhantomBattleNotCanSoltIndex")]
	PhantomBattleNotCanSoltIndex = 2700189,
	[OriginalName("PhantomBattleSoltMaxLimit")]
	PhantomBattleSoltMaxLimit = 2700190,
	[OriginalName("PhantomBattleTaskIdErr")]
	PhantomBattleTaskIdErr = 2700191,
	[OriginalName("PhantomBattleActIdErr")]
	PhantomBattleActIdErr = 2700192,
	[OriginalName("PhantomBattleConditionParamErr")]
	PhantomBattleConditionParamErr = 2700193,
	[OriginalName("PhantomBattleAreaCardConfigErr")]
	PhantomBattleAreaCardConfigErr = 2700194,
	[OriginalName("PhantomBattleAreaLock")]
	PhantomBattleAreaLock = 2700195,
	[OriginalName("PhantomBattleGuideActTableNotExist")]
	PhantomBattleGuideActTableNotExist = 2700196,
	[OriginalName("NewPlayerSupportTaskConfNotExist")]
	NewPlayerSupportTaskConfNotExist = 2700197,
	[OriginalName("NewPlayerSupportTaskRewardIndex")]
	NewPlayerSupportTaskRewardIndex = 2700198,
	[OriginalName("NewPlayerSupportTaskParamLimit")]
	NewPlayerSupportTaskParamLimit = 2700199,
	[OriginalName("NewPlayerSupportTaskParamRepeat")]
	NewPlayerSupportTaskParamRepeat = 2700200,
	[OriginalName("NewPlayerSupportTaskReward")]
	NewPlayerSupportTaskReward = 2700201,
	[OriginalName("NewPlayerSupportTaskNotFinish")]
	NewPlayerSupportTaskNotFinish = 2700202,
	[OriginalName("NewPlayerSupportDataNotEixst")]
	NewPlayerSupportDataNotEixst = 2700203,
	[OriginalName("NewPlayerSupportNotFindTrialRole")]
	NewPlayerSupportNotFindTrialRole = 2700204,
	[OriginalName("NewPlayerSupportRoleLock")]
	NewPlayerSupportRoleLock = 2700205,
	[OriginalName("NewPlayerSupportWorldLvErr")]
	NewPlayerSupportWorldLvErr = 2700206,
	[OriginalName("NewPlayerSupportRolePageErr")]
	NewPlayerSupportRolePageErr = 2700207,
	[OriginalName("NewTrialRoleActivityRoleCheckErr")]
	NewTrialRoleActivityRoleCheckErr = 2700208,
	[OriginalName("NewTrialRoleActivityInsNotFind")]
	NewTrialRoleActivityInsNotFind = 2700209,
	[OriginalName("NewTrialRoleActivityInsUnableUse")]
	NewTrialRoleActivityInsUnableUse = 2700210,
	[OriginalName("NewTrialRoleActivityLogicNotFind")]
	NewTrialRoleActivityLogicNotFind = 2700211,
	[OriginalName("NewTrialRoleActivityDelegateNotFind")]
	NewTrialRoleActivityDelegateNotFind = 2700212,
	[OriginalName("RegressNotFindTrialRole")]
	RegressNotFindTrialRole = 2700213,
	[OriginalName("RegressNotFindActivityTrialRole")]
	RegressNotFindActivityTrialRole = 2700214,
	[OriginalName("RegressDisposableReward")]
	RegressDisposableReward = 2700215,
	[OriginalName("RegressDisposableRewardConfigNotFind")]
	RegressDisposableRewardConfigNotFind = 2700216,
	[OriginalName("RegressPayBonusLimit")]
	RegressPayBonusLimit = 2700217,
	[OriginalName("GachaRoleDevelopInsNotOpen")]
	GachaRoleDevelopInsNotOpen = 2700218,
	[OriginalName("PhantomBattleNoComponent")]
	PhantomBattleNoComponent = 2700219,
	[OriginalName("PhantomBattleUnableSkip")]
	PhantomBattleUnableSkip = 2700220,
	[OriginalName("RegressMaxBonusItemNum")]
	RegressMaxBonusItemNum = 2700221,
	[OriginalName("RegressBonusRewardNoConfig")]
	RegressBonusRewardNoConfig = 2700222,
	[OriginalName("RegressBonusBuyLvLimit")]
	RegressBonusBuyLvLimit = 2700223,
	[OriginalName("PhantomBattleCallCardLimt")]
	PhantomBattleCallCardLimt = 2700224,
	[OriginalName("PhantomBattleCallItemLimt")]
	PhantomBattleCallItemLimt = 2700225,
	[OriginalName("GachaRoleDevelopInsLimit")]
	GachaRoleDevelopInsLimit = 2700226,
	[OriginalName("GachaRolesilentAreaIdNotFind")]
	GachaRolesilentAreaIdNotFind = 2700227,
	[OriginalName("GachaRolesilentAreaUnlock")]
	GachaRolesilentAreaUnlock = 2700228,
	[OriginalName("NewTrialRoleActivityNotFindTrialRoleConf")]
	NewTrialRoleActivityNotFindTrialRoleConf = 2700229,
	[OriginalName("PhantomBattleSkipErr")]
	PhantomBattleSkipErr = 2700230,
	[OriginalName("NewTrialRoleGachaRoleDevelopNotFind")]
	NewTrialRoleGachaRoleDevelopNotFind = 2700231,
	[OriginalName("RegressTrialRoleLock")]
	RegressTrialRoleLock = 2700232,
	[OriginalName("NewPlayerSupportTrialRoleLock")]
	NewPlayerSupportTrialRoleLock = 2700233,
	[OriginalName("PhantomBattleCopyCardLimit")]
	PhantomBattleCopyCardLimit = 2700234,
	[OriginalName("RegressTrialNoCanRewardTask")]
	RegressTrialNoCanRewardTask = 2700235,
	[OriginalName("NewPlayerSupportNoCanRewardTask")]
	NewPlayerSupportNoCanRewardTask = 2700236,
	[OriginalName("FarmGoldPointReqLimit")]
	FarmGoldPointReqLimit = 2700237,
	[OriginalName("FarmGoldPointReqErr")]
	FarmGoldPointReqErr = 2700238,
	[OriginalName("FarmGoldPointReqRe")]
	FarmGoldPointReqRe = 2700239,
	[OriginalName("FarmGoldLevelReqLimit")]
	FarmGoldLevelReqLimit = 2700240,
	[OriginalName("FarmGoldLevelReqErr")]
	FarmGoldLevelReqErr = 2700241,
	[OriginalName("FarmGoldLevelReqRe")]
	FarmGoldLevelReqRe = 2700242,
	[OriginalName("FarmGoldPointRewardDropErr")]
	FarmGoldPointRewardDropErr = 2700243,
	[OriginalName("FarmGoldLevelRewardDropErr")]
	FarmGoldLevelRewardDropErr = 2700244,
	[OriginalName("NewTrialRoleInCurTeam")]
	NewTrialRoleInCurTeam = 2700245,
	[OriginalName("RegressEndTimeErr")]
	RegressEndTimeErr = 2700246,
	[OriginalName("NewTrialRoleMatchingUnableTrial")]
	NewTrialRoleMatchingUnableTrial = 2700247,
	[OriginalName("PhBaFindCd")]
	PhBaFindCd = 2700248,
	[OriginalName("PhBaTargetPlanNotExist")]
	PhBaTargetPlanNotExist = 2700249,
	[OriginalName("PhBaPlanUploadErr")]
	PhBaPlanUploadErr = 2700250,
	[OriginalName("PhBaPlanErr")]
	PhBaPlanErr = 2700251,
	[OriginalName("PhBaSaveCd")]
	PhBaSaveCd = 2700252,
	[OriginalName("PhBaAttrNotInCost")]
	PhBaAttrNotInCost = 2700253,
	[OriginalName("PhBaCostMainPropNotExist")]
	PhBaCostMainPropNotExist = 2700254,
	[OriginalName("PhBaFetterGroupLimit")]
	PhBaFetterGroupLimit = 2700255,
	[OriginalName("PhBaAttrTypeLimit")]
	PhBaAttrTypeLimit = 2700256,
	[OriginalName("PhBaCostTypeNumLimit")]
	PhBaCostTypeNumLimit = 2700257,
	[OriginalName("PhBaCodeLimit")]
	PhBaCodeLimit = 2700258,
	[OriginalName("PhBaCodeIllegal")]
	PhBaCodeIllegal = 2700259,
	[OriginalName("PhBaCurUsePlanNotExist")]
	PhBaCurUsePlanNotExist = 2700260,
	[OriginalName("PhBaTargetSuitNotExist")]
	PhBaTargetSuitNotExist = 2700261,
	[OriginalName("PhBaPlanFuncNotOpen")]
	PhBaPlanFuncNotOpen = 2700262,
	[OriginalName("InsUnableMultiEnter")]
	InsUnableMultiEnter = 2700263,
	[OriginalName("PhBaPlanSuitCountErr")]
	PhBaPlanSuitCountErr = 2700264,
	[OriginalName("PhBaPlanTargetSuitNotExist")]
	PhBaPlanTargetSuitNotExist = 2700265,
	[OriginalName("NewTrialRoleNumLimit")]
	NewTrialRoleNumLimit = 2700266,
	[OriginalName("PhBaPlanCostTypeRepeat")]
	PhBaPlanCostTypeRepeat = 2700267,
	[OriginalName("PhBaPlanSuitIdRepeat")]
	PhBaPlanSuitIdRepeat = 2700268,
	[OriginalName("RacingBetsNotFindOrderListDango")]
	RacingBetsNotFindOrderListDango = 2700269,
	[OriginalName("PhBaPlanBatchOperEnumErr")]
	PhBaPlanBatchOperEnumErr = 2700270,
	[OriginalName("PhBaPlanRemotePlanNotExist")]
	PhBaPlanRemotePlanNotExist = 2700271,
	[OriginalName("H5ViewActivityNotFindDb")]
	H5ViewActivityNotFindDb = 2700272,
	[OriginalName("ForoRanchWeekInsNotFind")]
	ForoRanchWeekInsNotFind = 2700273,
	[OriginalName("PhBaPlanCodeCreateErr")]
	PhBaPlanCodeCreateErr = 2700274,
	[OriginalName("RacingBetsOddsDangoIllegal")]
	RacingBetsOddsDangoIllegal = 2700275,
	[OriginalName("ForoRanchNotCurEvent")]
	ForoRanchNotCurEvent = 2700276,
	[OriginalName("ForoRanchEventIncIdErr")]
	ForoRanchEventIncIdErr = 2700277,
	[OriginalName("ForoRanchEventChoiceErr")]
	ForoRanchEventChoiceErr = 2700278,
	[OriginalName("ForoRanchEventSubChoicesConfNotExist")]
	ForoRanchEventSubChoicesConfNotExist = 2700279,
	[OriginalName("ForoRanchEventChoicesConfNotExist")]
	ForoRanchEventChoicesConfNotExist = 2700280,
	[OriginalName("ForoRanchSubInsIdNoActivityId")]
	ForoRanchSubInsIdNoActivityId = 2700281,
	[OriginalName("ForoRanchGetSubWeekInsErr")]
	ForoRanchGetSubWeekInsErr = 2700282,
	[OriginalName("ForoRanchSubInsNotOpen")]
	ForoRanchSubInsNotOpen = 2700283,
	[OriginalName("ForoRanchVoidToyNotEnough")]
	ForoRanchVoidToyNotEnough = 2700284,
	[OriginalName("ForoRanchToyNotEnough")]
	ForoRanchToyNotEnough = 2700285,
	[OriginalName("RoverRogueInsNotExist")]
	RoverRogueInsNotExist = 2700286,
	[OriginalName("RoverRogueCompCreateFail")]
	RoverRogueCompCreateFail = 2700287,
	[OriginalName("RoverRogueNotFindRoomConf")]
	RoverRogueNotFindRoomConf = 2700288,
	[OriginalName("RoverRogueNotFindBornEntityId")]
	RoverRogueNotFindBornEntityId = 2700289,
	[OriginalName("RoverRogueLootLock")]
	RoverRogueLootLock = 2700290,
	[OriginalName("RoverRogueComponentNotFind")]
	RoverRogueComponentNotFind = 2700291,
	[OriginalName("RoverRogueGetNextRoomFail")]
	RoverRogueGetNextRoomFail = 2700292,
	[OriginalName("RoverRogueExitNumLess")]
	RoverRogueExitNumLess = 2700293,
	[OriginalName("RoverRogueExitEntityConfNotFind")]
	RoverRogueExitEntityConfNotFind = 2700294,
	[OriginalName("RoverRogueCreateExitEntityFail")]
	RoverRogueCreateExitEntityFail = 2700295,
	[OriginalName("RoverRogueNotFindRoomTypeConf")]
	RoverRogueNotFindRoomTypeConf = 2700296,
	[OriginalName("RoverRoguePortalEntityNotFind")]
	RoverRoguePortalEntityNotFind = 2700297,
	[OriginalName("RoverRogueNotFindEntityLogic")]
	RoverRogueNotFindEntityLogic = 2700298,
	[OriginalName("RoverRogueInsCtxNotExist")]
	RoverRogueInsCtxNotExist = 2700299,
	[OriginalName("RoverRogueRoleConfNotExist")]
	RoverRogueRoleConfNotExist = 2700300,
	[OriginalName("RoverRogueGainDataTypeErr")]
	RoverRogueGainDataTypeErr = 2700301,
	[OriginalName("RoverRogueGainActiveErr")]
	RoverRogueGainActiveErr = 2700302,
	[OriginalName("RoverRogueRewardDbNotExist")]
	RoverRogueRewardDbNotExist = 2700303,
	[OriginalName("RoverRogueGainSelectNotExist")]
	RoverRogueGainSelectNotExist = 2700304,
	[OriginalName("RoverRogueGainTagChangeErr")]
	RoverRogueGainTagChangeErr = 2700305,
	[OriginalName("RoverRogueGainLogicNotFind")]
	RoverRogueGainLogicNotFind = 2700306,
	[OriginalName("RoverRogueGainLogicErr")]
	RoverRogueGainLogicErr = 2700307,
	[OriginalName("ForoRanchWeeklyCanNotMilestone")]
	ForoRanchWeeklyCanNotMilestone = 2700308,
	[OriginalName("RoverRogueRewardDbToken")]
	RoverRogueRewardDbToken = 2700309,
	[OriginalName("RoverRogueRoleTypeConfNotExist")]
	RoverRogueRoleTypeConfNotExist = 2700310,
	[OriginalName("RoverRogueRoomRewardNotInit")]
	RoverRogueRoomRewardNotInit = 2700311,
	[OriginalName("RoverRogueRoomTaskNotExist")]
	RoverRogueRoomTaskNotExist = 2700312,
	[OriginalName("RoverRogueRoomBlessGroupTaskNotExist")]
	RoverRogueRoomBlessGroupTaskNotExist = 2700313,
	[OriginalName("RoverRogueRoomTaskTypeErr")]
	RoverRogueRoomTaskTypeErr = 2700314,
	[OriginalName("RoverRogueRoomTaskParamErr")]
	RoverRogueRoomTaskParamErr = 2700315,
	[OriginalName("RoverRogueRoomTaskIsToken")]
	RoverRogueRoomTaskIsToken = 2700316,
	[OriginalName("RoverRogueNotCompletedInsErr")]
	RoverRogueNotCompletedInsErr = 2700317,
	[OriginalName("RoverRogueNotFindRoomRewardConf")]
	RoverRogueNotFindRoomRewardConf = 2700318,
	[OriginalName("RoverRogueRoomNotFinish")]
	RoverRogueRoomNotFinish = 2700319,
	[OriginalName("RoverRogueRoomRewardNotActivate")]
	RoverRogueRoomRewardNotActivate = 2700320,
	[OriginalName("RoverRogueRoomRewardCache")]
	RoverRogueRoomRewardCache = 2700321,
	[OriginalName("RoverRogueRoleListErr")]
	RoverRogueRoleListErr = 2700322,
	[OriginalName("RoverRogueRoleTypeErr")]
	RoverRogueRoleTypeErr = 2700323,
	[OriginalName("RoverRogueNotFindActConf")]
	RoverRogueNotFindActConf = 2700324,
	[OriginalName("RoverRogueLootNumLimit")]
	RoverRogueLootNumLimit = 2700325,
	[OriginalName("RoverRogueNotFindBlessRoleConf")]
	RoverRogueNotFindBlessRoleConf = 2700326,
	[OriginalName("RoverRogueNotFindBollToPortal")]
	RoverRogueNotFindBollToPortal = 2700327,
	[OriginalName("RoverRogueNotFindBollNotExist")]
	RoverRogueNotFindBollNotExist = 2700328,
	[OriginalName("RoverRogueNotFindRoomRoadConf")]
	RoverRogueNotFindRoomRoadConf = 2700329,
	[OriginalName("RoverRogueNotFindChaosConf")]
	RoverRogueNotFindChaosConf = 2700330,
	[OriginalName("RoverRogueChaosExitNotEnough")]
	RoverRogueChaosExitNotEnough = 2700331,
	[OriginalName("RoverRoguePosNotFind")]
	RoverRoguePosNotFind = 2700332,
	[OriginalName("RoverRogueChangeSameLoot")]
	RoverRogueChangeSameLoot = 2700333,
	[OriginalName("DiceGameCoreBadgeNotOwned")]
	DiceGameCoreBadgeNotOwned = 2700334,
	[OriginalName("DiceGameCoreBadgeMaxLevel")]
	DiceGameCoreBadgeMaxLevel = 2700335,
	[OriginalName("DiceGameCoreBadgeRankNotEnough")]
	DiceGameCoreBadgeRankNotEnough = 2700336,
	[OriginalName("DiceGameBpActivityNotOpen")]
	DiceGameBpActivityNotOpen = 2700337,
	[OriginalName("DiceGameBpRewardParamInvalid")]
	DiceGameBpRewardParamInvalid = 2700338,
	[OriginalName("DiceGameBpRewardRepeat")]
	DiceGameBpRewardRepeat = 2700339,
	[OriginalName("DiceGameBpLevelNotReach")]
	DiceGameBpLevelNotReach = 2700340,
	[OriginalName("DiceGameBpRewardHasTake")]
	DiceGameBpRewardHasTake = 2700341,
	[OriginalName("DiceGameBpNoReward")]
	DiceGameBpNoReward = 2700342,
	[OriginalName("DiceGameLoadoutParamInvalid")]
	DiceGameLoadoutParamInvalid = 2700343,
	[OriginalName("DiceGameLoadoutIndexInvalid")]
	DiceGameLoadoutIndexInvalid = 2700344,
	[OriginalName("DiceGameLoadoutFull")]
	DiceGameLoadoutFull = 2700345,
	[OriginalName("DiceGameLoadoutDiceCountInvalid")]
	DiceGameLoadoutDiceCountInvalid = 2700346,
	[OriginalName("DiceGameLoadoutDiceNotOwned")]
	DiceGameLoadoutDiceNotOwned = 2700347,
	[OriginalName("DiceGameLoadoutRedDiceOverLimit")]
	DiceGameLoadoutRedDiceOverLimit = 2700348,
	[OriginalName("DiceGameLoadoutBadgeOverSlot")]
	DiceGameLoadoutBadgeOverSlot = 2700349,
	[OriginalName("DiceGameLoadoutBadgeNotOwned")]
	DiceGameLoadoutBadgeNotOwned = 2700350,
	[OriginalName("DiceGameRankRewardParamInvalid")]
	DiceGameRankRewardParamInvalid = 2700351,
	[OriginalName("DiceGameRankLevelNotReach")]
	DiceGameRankLevelNotReach = 2700352,
	[OriginalName("DiceGameRankRewardHasTake")]
	DiceGameRankRewardHasTake = 2700353,
	[OriginalName("DiceGameRankNoReward")]
	DiceGameRankNoReward = 2700354,
	[OriginalName("DiceGameMatchIdMismatch")]
	DiceGameMatchIdMismatch = 2700355,
	[OriginalName("DiceGameMatchAlreadyOver")]
	DiceGameMatchAlreadyOver = 2700356,
	[OriginalName("DiceGameMatchNotSelfTurn")]
	DiceGameMatchNotSelfTurn = 2700357,
	[OriginalName("DiceGameMatchAlreadyRolled")]
	DiceGameMatchAlreadyRolled = 2700358,
	[OriginalName("DiceGameMatchNoTableDice")]
	DiceGameMatchNoTableDice = 2700359,
	[OriginalName("DiceGameMatchGrabDiceInvalid")]
	DiceGameMatchGrabDiceInvalid = 2700360,
	[OriginalName("DiceGameMatchGrabNotScoring")]
	DiceGameMatchGrabNotScoring = 2700361,
	[OriginalName("DiceGameMatchPlayerUnitMissing")]
	DiceGameMatchPlayerUnitMissing = 2700362,
	[OriginalName("DiceGameUnitIncIdRepeat")]
	DiceGameUnitIncIdRepeat = 2700363,
	[OriginalName("DiceGamePlanNameLenghtErr")]
	DiceGamePlanNameLenghtErr = 2700364,
	[OriginalName("DiceGameMatchInOtherInsErr")]
	DiceGameMatchInOtherInsErr = 2700365,
	[OriginalName("DiceGameBetAmountInvalid")]
	DiceGameBetAmountInvalid = 2700366,
	[OriginalName("DiceGameDailyWinMaxCountLimit")]
	DiceGameDailyWinMaxCountLimit = 2700367,
	[OriginalName("DiceGameChallengeTypeLimit")]
	DiceGameChallengeTypeLimit = 2700368,
	[OriginalName("DiceGameActivityTableNotFind")]
	DiceGameActivityTableNotFind = 2700369,
	[OriginalName("GateUdpPortNotExist")]
	GateUdpPortNotExist = 2800000,
	[OriginalName("GateKcpGetConvFail")]
	GateKcpGetConvFail = 2800001,
	[OriginalName("ErrScreenActionExecutorNotFind")]
	ErrScreenActionExecutorNotFind = 2900000,
	[OriginalName("ErrScreenActionInfoNotFind")]
	ErrScreenActionInfoNotFind = 2900001,
	[OriginalName("ErrScreenActionTypeNotMatch")]
	ErrScreenActionTypeNotMatch = 2900002,
	[OriginalName("ErrScreenActionNotFadeInScreen")]
	ErrScreenActionNotFadeInScreen = 2900003,
	[OriginalName("ErrScreenActionNotFadeOutScreen")]
	ErrScreenActionNotFadeOutScreen = 2900004,
	[OriginalName("ErrSceneItemSequenceFrameRegister")]
	ErrSceneItemSequenceFrameRegister = 2900005,
	[OriginalName("ErrSceneItemSequenceFrameComponentConfig")]
	ErrSceneItemSequenceFrameComponentConfig = 2900006,
	[OriginalName("ErrSceneItemSequenceFrameComponent")]
	ErrSceneItemSequenceFrameComponent = 2900007,
	[OriginalName("ErrSceneItemSequenceFrame")]
	ErrSceneItemSequenceFrame = 2900008,
	[OriginalName("ErrSceneItemSequenceFrameMatchEventCbType")]
	ErrSceneItemSequenceFrameMatchEventCbType = 2900009,
	[OriginalName("ErrSceneItemSequenceFrameNeedServerAction")]
	ErrSceneItemSequenceFrameNeedServerAction = 2900010,
	[OriginalName("ErrSceneItemSequenceFrameUnAnsEvent")]
	ErrSceneItemSequenceFrameUnAnsEvent = 2900011,
	[OriginalName("ErrSceneBlockSplitNotBlock")]
	ErrSceneBlockSplitNotBlock = 2900027,
	[OriginalName("ErrSunSpiritCollectOverNum")]
	ErrSunSpiritCollectOverNum = 2900012,
	[OriginalName("ErrSunSpiritInteractAction")]
	ErrSunSpiritInteractAction = 2900013,
	[OriginalName("ErrSunSpiritGetComponentConfig")]
	ErrSunSpiritGetComponentConfig = 2900014,
	[OriginalName("ErrSunSpiritEntityRemove")]
	ErrSunSpiritEntityRemove = 2900015,
	[OriginalName("ErrSunSpiritRepeateAdd")]
	ErrSunSpiritRepeateAdd = 2900016,
	[OriginalName("ErrSunSpiritNumUnEnough")]
	ErrSunSpiritNumUnEnough = 2900017,
	[OriginalName("ErrSunSpiritEnableEntityHistoryUse")]
	ErrSunSpiritEnableEntityHistoryUse = 2900018,
	[OriginalName("ErrSunSpiritGetPlayerTempOccupySunSpiritInfo")]
	ErrSunSpiritGetPlayerTempOccupySunSpiritInfo = 2900019,
	[OriginalName("ErrSunSpiritActionExecutorNotFind")]
	ErrSunSpiritActionExecutorNotFind = 2900020,
	[OriginalName("ErrSunSpiritActionInfoNotFind")]
	ErrSunSpiritActionInfoNotFind = 2900021,
	[OriginalName("ErrSunSpiritActionIndexNotMatch")]
	ErrSunSpiritActionIndexNotMatch = 2900022,
	[OriginalName("ErrSunSpiritActionTypeNotMatch")]
	ErrSunSpiritActionTypeNotMatch = 2900023,
	[OriginalName("ErrSunSpiritActionParamOperationType")]
	ErrSunSpiritActionParamOperationType = 2900024,
	[OriginalName("ErrSunSpiritAreaConfig")]
	ErrSunSpiritAreaConfig = 2900025,
	[OriginalName("ErrSunSpiritNotHostPlayer")]
	ErrSunSpiritNotHostPlayer = 2900026,
	[OriginalName("ErrResourcePackageSdkCheck")]
	ErrResourcePackageSdkCheck = 2900028,
	[OriginalName("ErrResourcePackageFuncClose")]
	ErrResourcePackageFuncClose = 2900029,
	[OriginalName("ErrResourcePackageRedisWrite")]
	ErrResourcePackageRedisWrite = 2900030,
	[OriginalName("ErrResourcePackageInvalidToken")]
	ErrResourcePackageInvalidToken = 2900031,
	[OriginalName("ErrResourcePackageRateLimiterCircuit")]
	ErrResourcePackageRateLimiterCircuit = 2900032,
	[OriginalName("ErrResourcePackageRateLimiterRejected")]
	ErrResourcePackageRateLimiterRejected = 2900033,
	[OriginalName("ErrResourcePackageException")]
	ErrResourcePackageException = 2900034,
	[OriginalName("ErrResourcePackageTimeoutRejected")]
	ErrResourcePackageTimeoutRejected = 2900035,
	[OriginalName("ErrAvoidBlockGetInstComponent")]
	ErrAvoidBlockGetInstComponent = 2900036,
	[OriginalName("ErrLoadCalabashDefault")]
	ErrLoadCalabashDefault = 3000000,
	[OriginalName("CalabashSkinUnLockErr")]
	CalabashSkinUnLockErr = 3000001,
	[OriginalName("RepeqtedRequest")]
	RepeqtedRequest = 3000002,
	[OriginalName("ErrSynthesisBatchItemNotSupport")]
	ErrSynthesisBatchItemNotSupport = 3000003,
	[OriginalName("ErrSynthesisBatchItemDeadLoop")]
	ErrSynthesisBatchItemDeadLoop = 3000004,
	[OriginalName("ErrSynthesisBatchItemCntNotMatch")]
	ErrSynthesisBatchItemCntNotMatch = 3000005,
	[OriginalName("ErrSynthesisBatchItemReapeat")]
	ErrSynthesisBatchItemReapeat = 3000006,
	[OriginalName("ErrBatchSynthesisCoinOverflow")]
	ErrBatchSynthesisCoinOverflow = 3000007,
	[OriginalName("ErrPhantomSkinNotExist")]
	ErrPhantomSkinNotExist = 3000008,
	[OriginalName("ErrPhantomSkinNotUnlock")]
	ErrPhantomSkinNotUnlock = 3000009,
	[OriginalName("ErrPhantomInteractionNotUnlock")]
	ErrPhantomInteractionNotUnlock = 3000010,
	[OriginalName("ErrIllustratedNotUnlock")]
	ErrIllustratedNotUnlock = 3000011,
	[OriginalName("ErrPhantomInteractionEquipCountNotMatch")]
	ErrPhantomInteractionEquipCountNotMatch = 3000012,
	[OriginalName("ErrPhantomInteractionConfigNotFind")]
	ErrPhantomInteractionConfigNotFind = 3000013,
	[OriginalName("ErrPhantomSkinRepeatOperation")]
	ErrPhantomSkinRepeatOperation = 3000044,
	[OriginalName("ErrPhantomInteractionNotShowable")]
	ErrPhantomInteractionNotShowable = 3000045,
	[OriginalName("ErrArtemisNodeNoConfig")]
	ErrArtemisNodeNoConfig = 3000014,
	[OriginalName("ErrArtemisActivityNotOpen")]
	ErrArtemisActivityNotOpen = 3000015,
	[OriginalName("ErrArtemisNodeNoData")]
	ErrArtemisNodeNoData = 3000016,
	[OriginalName("ErrArtemisNodeNoUnlock")]
	ErrArtemisNodeNoUnlock = 3000017,
	[OriginalName("ErrArtemisNodeNotRewardStatus")]
	ErrArtemisNodeNotRewardStatus = 3000018,
	[OriginalName("ErrArtemisNodeAlreadyFixed")]
	ErrArtemisNodeAlreadyFixed = 3000019,
	[OriginalName("ErrArtemisNodeAlreadyFinished")]
	ErrArtemisNodeAlreadyFinished = 3000020,
	[OriginalName("ErrArtemisState")]
	ErrArtemisState = 3000021,
	[OriginalName("ErrArtemisInvalidUpdate")]
	ErrArtemisInvalidUpdate = 3000022,
	[OriginalName("ErrIndexOutOfRange")]
	ErrIndexOutOfRange = 3000023,
	[OriginalName("ErrArtemisActivityNotExist")]
	ErrArtemisActivityNotExist = 3000024,
	[OriginalName("MotorParkourLevelNoOpen")]
	MotorParkourLevelNoOpen = 3000025,
	[OriginalName("MotorParkourNoConfig")]
	MotorParkourNoConfig = 3000026,
	[OriginalName("MotorParkourInstComponentNotExist")]
	MotorParkourInstComponentNotExist = 3000027,
	[OriginalName("MotorParkourGetTimeRecordFailed")]
	MotorParkourGetTimeRecordFailed = 3000028,
	[OriginalName("ErrMotorParkourLevelRewardIndexLengthError")]
	ErrMotorParkourLevelRewardIndexLengthError = 3000029,
	[OriginalName("ErrMotorParkourActivityDataNotExist")]
	ErrMotorParkourActivityDataNotExist = 3000030,
	[OriginalName("ErrMotorParkourLevelRewardIndexInvalid")]
	ErrMotorParkourLevelRewardIndexInvalid = 3000031,
	[OriginalName("ErrMotorParkourRecordCfgNotExist")]
	ErrMotorParkourRecordCfgNotExist = 3000032,
	[OriginalName("ErrMotorParkourGetRewardStatusFail")]
	ErrMotorParkourGetRewardStatusFail = 3000033,
	[OriginalName("ErrMotorParkourRewardNotAvailable")]
	ErrMotorParkourRewardNotAvailable = 3000034,
	[OriginalName("ErrMotorParkourLevelRewardIndexDuplicate")]
	ErrMotorParkourLevelRewardIndexDuplicate = 3000035,
	[OriginalName("ErrMotorParkourRewardCfgNotExist")]
	ErrMotorParkourRewardCfgNotExist = 3000043,
	[OriginalName("ErrMotorParkourLevelInfoFailed")]
	ErrMotorParkourLevelInfoFailed = 3000046,
	[OriginalName("ErrMotorParkourPreLevelNotComplete")]
	ErrMotorParkourPreLevelNotComplete = 3000073,
	[OriginalName("ErrAreaTerminalPinFull")]
	ErrAreaTerminalPinFull = 3000036,
	[OriginalName("ErrAreaTerminalPinExist")]
	ErrAreaTerminalPinExist = 3000037,
	[OriginalName("ErrAreaTerminalPinNotExist")]
	ErrAreaTerminalPinNotExist = 3000038,
	[OriginalName("ErrAreaTerminalParamError")]
	ErrAreaTerminalParamError = 3000039,
	[OriginalName("ErrActivityLock")]
	ErrActivityLock = 3000040,
	[OriginalName("ErrFuncLock")]
	ErrFuncLock = 3000041,
	[OriginalName("ErrNoAreaTerminalCfg")]
	ErrNoAreaTerminalCfg = 3000042,
	[OriginalName("ErrSpringFestivalActivityConfigNotFound")]
	ErrSpringFestivalActivityConfigNotFound = 3000068,
	[OriginalName("ErrSpringFestivalActivityDataNotFound")]
	ErrSpringFestivalActivityDataNotFound = 3000069,
	[OriginalName("ErrSpringFestivalComponentNotFound")]
	ErrSpringFestivalComponentNotFound = 3000070,
	[OriginalName("ErrSpringFestivalRuntimeInfoNotFound")]
	ErrSpringFestivalRuntimeInfoNotFound = 3000071,
	[OriginalName("ErrMultiModeCanNotRequest")]
	ErrMultiModeCanNotRequest = 3000083,
	[OriginalName("ErrSpringFestivalActivityNotOpen")]
	ErrSpringFestivalActivityNotOpen = 3000084,
	[OriginalName("ErrSpringFestivalFuncNotExist")]
	ErrSpringFestivalFuncNotExist = 3000100,
	[OriginalName("ErrSpringFestivalFuncLock")]
	ErrSpringFestivalFuncLock = 3000101,
	[OriginalName("ErrSpringFestivalActivityIdNotMatch")]
	ErrSpringFestivalActivityIdNotMatch = 3000103,
	[OriginalName("ErrFurnitureDiyActivityConfigNotFound")]
	ErrFurnitureDiyActivityConfigNotFound = 3000047,
	[OriginalName("ErrFurnitureAreaIdNotExistInActivity")]
	ErrFurnitureAreaIdNotExistInActivity = 3000048,
	[OriginalName("ErrFurnitureAreaConfigNotFound")]
	ErrFurnitureAreaConfigNotFound = 3000049,
	[OriginalName("ErrFurnitureDiyActivityDataNotFound")]
	ErrFurnitureDiyActivityDataNotFound = 3000050,
	[OriginalName("ErrFurnitureSlotConfigNotExist")]
	ErrFurnitureSlotConfigNotExist = 3000051,
	[OriginalName("ErrFurnitureConfigNotExist")]
	ErrFurnitureConfigNotExist = 3000052,
	[OriginalName("ErrFurnitureNotAvailable")]
	ErrFurnitureNotAvailable = 3000053,
	[OriginalName("ErrFurnitureAreaDataNotFound")]
	ErrFurnitureAreaDataNotFound = 3000054,
	[OriginalName("ErrSpecificFurnitureCount")]
	ErrSpecificFurnitureCount = 3000055,
	[OriginalName("ErrFurnitureSlotNotSupportChildTag")]
	ErrFurnitureSlotNotSupportChildTag = 3000056,
	[OriginalName("ErrFurnitureSlotNotSupportFurniture")]
	ErrFurnitureSlotNotSupportFurniture = 3000057,
	[OriginalName("ErrFurnitureDiyComponentNotFound")]
	ErrFurnitureDiyComponentNotFound = 3000058,
	[OriginalName("ErrNotFurnitureSlotConfig")]
	ErrNotFurnitureSlotConfig = 3000059,
	[OriginalName("ErrFurnitureSlotConfigSlotCountError")]
	ErrFurnitureSlotConfigSlotCountError = 3000060,
	[OriginalName("ErrFurnitureSlotSubFurnitureCount")]
	ErrFurnitureSlotSubFurnitureCount = 3000061,
	[OriginalName("ErrFurnitureEntityConfigNotFound")]
	ErrFurnitureEntityConfigNotFound = 3000062,
	[OriginalName("ErrEntityCreateFailed")]
	ErrEntityCreateFailed = 3000063,
	[OriginalName("ErrFurnitureUnloadSubFurnitureNotEmpty")]
	ErrFurnitureUnloadSubFurnitureNotEmpty = 3000064,
	[OriginalName("ErrEntitiesNull")]
	ErrEntitiesNull = 3000065,
	[OriginalName("ErrConvertShortIdToFurnitureIdFailed")]
	ErrConvertShortIdToFurnitureIdFailed = 3000066,
	[OriginalName("ErrFurnitureSlotDuplicateInRequest")]
	ErrFurnitureSlotDuplicateInRequest = 3000067,
	[OriginalName("ErrFurnitureSlotNotBelongToArea")]
	ErrFurnitureSlotNotBelongToArea = 3000106,
	[OriginalName("ErrSpringFestivalFurnitureHadUnlock")]
	ErrSpringFestivalFurnitureHadUnlock = 3000117,
	[OriginalName("ErrExploreDegreeTypeNotFound")]
	ErrExploreDegreeTypeNotFound = 3000072,
	[OriginalName("ErrActivityBrochureCfgNotFound")]
	ErrActivityBrochureCfgNotFound = 3000074,
	[OriginalName("ErrBrochureRewardRequestEmptyBookItems")]
	ErrBrochureRewardRequestEmptyBookItems = 3000075,
	[OriginalName("ErrBrochureCfgNotFound")]
	ErrBrochureCfgNotFound = 3000076,
	[OriginalName("ErrBrochureNotBelongToActivity")]
	ErrBrochureNotBelongToActivity = 3000077,
	[OriginalName("ErrBrochureNotUnlock")]
	ErrBrochureNotUnlock = 3000078,
	[OriginalName("ErrBrochureRewardRequestDuplicateBookItem")]
	ErrBrochureRewardRequestDuplicateBookItem = 3000079,
	[OriginalName("ErrBookItemCfgNotFound")]
	ErrBookItemCfgNotFound = 3000080,
	[OriginalName("ErrBookItemNotFinish")]
	ErrBookItemNotFinish = 3000081,
	[OriginalName("ErrBookItemAlreadyRewarded")]
	ErrBookItemAlreadyRewarded = 3000082,
	[OriginalName("ErrBrochureRewardTimeInvalid")]
	ErrBrochureRewardTimeInvalid = 3000091,
	[OriginalName("ErrBookItemNotBelongToBrochure")]
	ErrBookItemNotBelongToBrochure = 3000104,
	[OriginalName("ErrExhibitionComponentCfgNotExist")]
	ErrExhibitionComponentCfgNotExist = 3000085,
	[OriginalName("ErrItemTypeNotMatchExhibitType")]
	ErrItemTypeNotMatchExhibitType = 3000086,
	[OriginalName("ErrExhibitConfigTypeInvalid")]
	ErrExhibitConfigTypeInvalid = 3000087,
	[OriginalName("ErrExhibitionComponentNotExist")]
	ErrExhibitionComponentNotExist = 3000088,
	[OriginalName("ErrExhibitionPhantomNotExist")]
	ErrExhibitionPhantomNotExist = 3000089,
	[OriginalName("ErrRepeatedEntity")]
	ErrRepeatedEntity = 3000092,
	[OriginalName("ErrPhonographMusicNotExist")]
	ErrPhonographMusicNotExist = 3000093,
	[OriginalName("ErrMusicNotUnlocked")]
	ErrMusicNotUnlocked = 3000102,
	[OriginalName("ErrInstanceConfigNotFound")]
	ErrInstanceConfigNotFound = 3000090,
	[OriginalName("ErrInvalidEnterContextCase")]
	ErrInvalidEnterContextCase = 3000094,
	[OriginalName("ErrTetrisLevelInfoDuplicate")]
	ErrTetrisLevelInfoDuplicate = 3000095,
	[OriginalName("ErrTetrisActivityDataNotFound")]
	ErrTetrisActivityDataNotFound = 3000096,
	[OriginalName("ErrTetrisLevelConfigNotExist")]
	ErrTetrisLevelConfigNotExist = 3000097,
	[OriginalName("ErrTetrisLevelRewardDuplicate")]
	ErrTetrisLevelRewardDuplicate = 3000098,
	[OriginalName("ErrTetrisLevelStateInvalid")]
	ErrTetrisLevelStateInvalid = 3000099,
	[OriginalName("ErrActivityNotMatchTetrisLevel")]
	ErrActivityNotMatchTetrisLevel = 3000118,
	[OriginalName("ErrTetrisTargetScoreIdNotExist")]
	ErrTetrisTargetScoreIdNotExist = 3000119,
	[OriginalName("ErrTetrisLevelHasRewarded")]
	ErrTetrisLevelHasRewarded = 3000120,
	[OriginalName("ErrTetrisLevelNotFinished")]
	ErrTetrisLevelNotFinished = 3000121,
	[OriginalName("ErrTetrisLevelDifficultyIndexInvalid")]
	ErrTetrisLevelDifficultyIndexInvalid = 3000126,
	[OriginalName("ErrTetrisTargetScoreCountNotMatch")]
	ErrTetrisTargetScoreCountNotMatch = 3000127,
	[OriginalName("ErrTetrisScoreInvalid")]
	ErrTetrisScoreInvalid = 3000128,
	[OriginalName("ErrGetVarDefine")]
	ErrGetVarDefine = 3000129,
	[OriginalName("ErrDataPersistenceTetrisBoardGame")]
	ErrDataPersistenceTetrisBoardGame = 3000130,
	[OriginalName("ErrTetrisTargetScoreNotEnough")]
	ErrTetrisTargetScoreNotEnough = 3000131,
	[OriginalName("ErrTetrisConfigInvalid")]
	ErrTetrisConfigInvalid = 3000132,
	[OriginalName("ErrTetrisPreLevelNotFinished")]
	ErrTetrisPreLevelNotFinished = 3000137,
	[OriginalName("wlf_test")]
	WlfTest = 3000105,
	[OriginalName("DropCatchNoConfig")]
	DropCatchNoConfig = 3000107,
	[OriginalName("DropCatchLevelNotOpen")]
	DropCatchLevelNotOpen = 3000108,
	[OriginalName("ErrDropCatchLevelRewardIndexLengthError")]
	ErrDropCatchLevelRewardIndexLengthError = 3000109,
	[OriginalName("ErrDropCatchActivityDataNotExist")]
	ErrDropCatchActivityDataNotExist = 3000110,
	[OriginalName("ErrDropCatchLevelRewardIndexDuplicate")]
	ErrDropCatchLevelRewardIndexDuplicate = 3000111,
	[OriginalName("ErrDropCatchLevelRewardIndexInvalid")]
	ErrDropCatchLevelRewardIndexInvalid = 3000112,
	[OriginalName("ErrDropCatchRewardCfgNotExist")]
	ErrDropCatchRewardCfgNotExist = 3000113,
	[OriginalName("ErrDropCatchRewardNotAvailable")]
	ErrDropCatchRewardNotAvailable = 3000114,
	[OriginalName("ErrDropCatchLevelInfoFailed")]
	ErrDropCatchLevelInfoFailed = 3000115,
	[OriginalName("ErrDropCatchLevelScoreInvalid")]
	ErrDropCatchLevelScoreInvalid = 3000116,
	[OriginalName("ErrDropCatchEntityComponentNotExist")]
	ErrDropCatchEntityComponentNotExist = 3000122,
	[OriginalName("ErrDropCatchComponentNotExist")]
	ErrDropCatchComponentNotExist = 3000123,
	[OriginalName("ErrDropCatchRewardCfgNotActivity")]
	ErrDropCatchRewardCfgNotActivity = 3000124,
	[OriginalName("ErrDropCatchDataNotExist")]
	ErrDropCatchDataNotExist = 3000125,
	[OriginalName("ErrGetSelfXboxOnlineId")]
	ErrGetSelfXboxOnlineId = 3000133,
	[OriginalName("ErrXboxPlayerInfoRequestLimit")]
	ErrXboxPlayerInfoRequestLimit = 3000134,
	[OriginalName("ErrGetXboxUserPlayerErr")]
	ErrGetXboxUserPlayerErr = 3000135,
	[OriginalName("ErrXboxAccountBlocked")]
	ErrXboxAccountBlocked = 3000136,
	[OriginalName("InfrV2LevelCfgNotFound")]
	InfrV2LevelCfgNotFound = 3000138,
	[OriginalName("InfrV2ShopPhaseCfgNotFound")]
	InfrV2ShopPhaseCfgNotFound = 3000139,
	[OriginalName("InfrV2ShopGoodsCfgNotFound")]
	InfrV2ShopGoodsCfgNotFound = 3000140,
	[OriginalName("InfrV2FireAddExpNegative")]
	InfrV2FireAddExpNegative = 3000141,
	[OriginalName("InfrV2FireAlreadyMaxLevel")]
	InfrV2FireAlreadyMaxLevel = 3000142,
	[OriginalName("InfrV2FireConditionNotMet")]
	InfrV2FireConditionNotMet = 3000143,
	[OriginalName("InfrV2FireExpNotEnough")]
	InfrV2FireExpNotEnough = 3000144,
	[OriginalName("InfrV2TreeNotInProgress")]
	InfrV2TreeNotInProgress = 3000145,
	[OriginalName("InfrV2FireLevelNotInProgress")]
	InfrV2FireLevelNotInProgress = 3000146,
	[OriginalName("InfrV2TreeConditionNotMet")]
	InfrV2TreeConditionNotMet = 3000147,
	[OriginalName("InfrV2NotOpen")]
	InfrV2NotOpen = 3000148,
	[OriginalName("InfrV2TreeBuildCfgNotFound")]
	InfrV2TreeBuildCfgNotFound = 3000149,
	[OriginalName("InfrV2TreeCannotTrace")]
	InfrV2TreeCannotTrace = 3000150,
	[OriginalName("InfrV2TreeSwitchTraceInMulti")]
	InfrV2TreeSwitchTraceInMulti = 3000151,
	[OriginalName("InfrV2TaskFindErr")]
	InfrV2TaskFindErr = 3000152,
	[OriginalName("InfrV2HadReward")]
	InfrV2HadReward = 3000153,
	[OriginalName("InfrV2TaskRunning")]
	InfrV2TaskRunning = 3000154,
	[OriginalName("InfrV2DropNoFind")]
	InfrV2DropNoFind = 3000155,
	[OriginalName("InfrV2ParamAgainErr")]
	InfrV2ParamAgainErr = 3000156,
	[OriginalName("InfrV2NoReward")]
	InfrV2NoReward = 3000157,
	[OriginalName("InfrV2ParamCountErr")]
	InfrV2ParamCountErr = 3000158,
	[OriginalName("SlashAndTowerParamErr")]
	SlashAndTowerParamErr = 3000159,
	[OriginalName("RogueWeeklyParamErr")]
	RogueWeeklyParamErr = 3000160,
	[OriginalName("ErrMatchRoleChangeSkillBranchCountNotEqualRoleCount")]
	ErrMatchRoleChangeSkillBranchCountNotEqualRoleCount = 3000161,
	[OriginalName("ErrActivityPreQuestNotFinished")]
	ErrActivityPreQuestNotFinished = 3000162,
	[OriginalName("ErrInstNotEdgeRunnerLordGym")]
	ErrInstNotEdgeRunnerLordGym = 3000163,
	[OriginalName("ErrEdgeRunnerLordGymConfigNotExist")]
	ErrEdgeRunnerLordGymConfigNotExist = 3000164,
	[OriginalName("ErrEdgeRunnerDbDataNotExist")]
	ErrEdgeRunnerDbDataNotExist = 3000165,
	[OriginalName("ErrEdgeRunnerPreLordGymNotPassed")]
	ErrEdgeRunnerPreLordGymNotPassed = 3000166,
	[OriginalName("EdgeRunnerParamCountErr")]
	EdgeRunnerParamCountErr = 3000167,
	[OriginalName("EdgeRunnerDropNoFind")]
	EdgeRunnerDropNoFind = 3000168,
	[OriginalName("EdgeRunnerNoReward")]
	EdgeRunnerNoReward = 3000169,
	[OriginalName("EdgeRunnerTaskFindErr")]
	EdgeRunnerTaskFindErr = 3000170,
	[OriginalName("EdgeRunnerActivityIdErr")]
	EdgeRunnerActivityIdErr = 3000171,
	[OriginalName("EdgeRunnerHadReward")]
	EdgeRunnerHadReward = 3000172,
	[OriginalName("EdgeRunnerTaskRunning")]
	EdgeRunnerTaskRunning = 3000173,
	[OriginalName("EdgeRunnerParamAgainErr")]
	EdgeRunnerParamAgainErr = 3000174,
	[OriginalName("ErrEdgeRunnerActivityConfigNotFound")]
	ErrEdgeRunnerActivityConfigNotFound = 3000175,
	[OriginalName("ErrEdgeRunnerActivityFuncUnlockConfigNotFound")]
	ErrEdgeRunnerActivityFuncUnlockConfigNotFound = 3000176,
	[OriginalName("ErrEdgeRunnerActivityFuncAlreadyUnlock")]
	ErrEdgeRunnerActivityFuncAlreadyUnlock = 3000177,
	[OriginalName("ErrEdgeRunnerActivityFuncUnlockConditionNotReached")]
	ErrEdgeRunnerActivityFuncUnlockConditionNotReached = 3000178,
	[OriginalName("ErrEdgeRunnerActivityFuncUnlockFailed")]
	ErrEdgeRunnerActivityFuncUnlockFailed = 3000179,
	[OriginalName("ErrEdgeRunnerLordGymLevelVarNotExist")]
	ErrEdgeRunnerLordGymLevelVarNotExist = 3000187,
	[OriginalName("EdgeRunnerLordGymRepeatChallenge")]
	EdgeRunnerLordGymRepeatChallenge = 3000188,
	[OriginalName("ErrEdgeRunnerLordGymBtTreeNotFound")]
	ErrEdgeRunnerLordGymBtTreeNotFound = 3000189,
	[OriginalName("ErrEdgeRunnerLordGymNotInPlay")]
	ErrEdgeRunnerLordGymNotInPlay = 3000190,
	[OriginalName("ErrGolemCrackLevelConfigNotExist")]
	ErrGolemCrackLevelConfigNotExist = 3000180,
	[OriginalName("ErrActivityNotMatchGolemCrackLevel")]
	ErrActivityNotMatchGolemCrackLevel = 3000181,
	[OriginalName("ErrGolemCrackActivityDataNotFound")]
	ErrGolemCrackActivityDataNotFound = 3000182,
	[OriginalName("ErrGolemCrackPreLevelNotFinished")]
	ErrGolemCrackPreLevelNotFinished = 3000183,
	[OriginalName("ErrGolemCrackLevelRewardDuplicate")]
	ErrGolemCrackLevelRewardDuplicate = 3000184,
	[OriginalName("ErrGolemCrackPreLevelLocked")]
	ErrGolemCrackPreLevelLocked = 3000186,
	[OriginalName("ErrPhantomRecommendConfigNotFound")]
	ErrPhantomRecommendConfigNotFound = 3000185,
	[OriginalName("ErrXboxGiftNotEnable")]
	ErrXboxGiftNotEnable = 3000191,
	[OriginalName("ErrXboxGiftDbError")]
	ErrXboxGiftDbError = 3000192,
	[OriginalName("ErrXboxGiftAlreadyClaimed")]
	ErrXboxGiftAlreadyClaimed = 3000193,
	[OriginalName("ErrXboxGiftNotXboxUser")]
	ErrXboxGiftNotXboxUser = 3000194,
	[OriginalName("ErrXboxGiftRequestErr")]
	ErrXboxGiftRequestErr = 3000195,
	[OriginalName("ErrXboxGiftRequestDataErr")]
	ErrXboxGiftRequestDataErr = 3000196,
	[OriginalName("ErrXboxGiftNotFound")]
	ErrXboxGiftNotFound = 3000197,
	[OriginalName("ErrXboxGiftException")]
	ErrXboxGiftException = 3000198,
	[OriginalName("ErrXboxGiftHttpError")]
	ErrXboxGiftHttpError = 3000199,
	[OriginalName("ErrXboxGiftXstsTokenInvalid")]
	ErrXboxGiftXstsTokenInvalid = 3000201,
	[OriginalName("ErrXboxGiftXstsTokenMismatch")]
	ErrXboxGiftXstsTokenMismatch = 3000202,
	[OriginalName("DangoBrawlActivityNotExist")]
	DangoBrawlActivityNotExist = 3000200,
	[OriginalName("DangoBrawlParamCountErr")]
	DangoBrawlParamCountErr = 3000218,
	[OriginalName("DangoBrawlTaskFindErr")]
	DangoBrawlTaskFindErr = 3000219,
	[OriginalName("DangoBrawlActivityIdErr")]
	DangoBrawlActivityIdErr = 3000220,
	[OriginalName("DangoBrawlHadReward")]
	DangoBrawlHadReward = 3000221,
	[OriginalName("DangoBrawlTaskRunning")]
	DangoBrawlTaskRunning = 3000222,
	[OriginalName("DangoBrawlDropNoFind")]
	DangoBrawlDropNoFind = 3000223,
	[OriginalName("DangoBrawlParamAgainErr")]
	DangoBrawlParamAgainErr = 3000224,
	[OriginalName("DangoBrawlNoReward")]
	DangoBrawlNoReward = 3000225,
	[OriginalName("DangoBrawlPreChallengeNotPass")]
	DangoBrawlPreChallengeNotPass = 3000226,
	[OriginalName("DangoBrawlWinError")]
	DangoBrawlWinError = 3000227,
	[OriginalName("QingXiaoParamCountErr")]
	QingXiaoParamCountErr = 3000203,
	[OriginalName("QingXiaoTaskFindErr")]
	QingXiaoTaskFindErr = 3000204,
	[OriginalName("QingXiaoActivityIdErr")]
	QingXiaoActivityIdErr = 3000205,
	[OriginalName("QingXiaoHadReward")]
	QingXiaoHadReward = 3000206,
	[OriginalName("QingXiaoTaskRunning")]
	QingXiaoTaskRunning = 3000207,
	[OriginalName("QingXiaoDropNoFind")]
	QingXiaoDropNoFind = 3000208,
	[OriginalName("QingXiaoParamAgainErr")]
	QingXiaoParamAgainErr = 3000209,
	[OriginalName("QingXiaoNoReward")]
	QingXiaoNoReward = 3000210,
	[OriginalName("ErrVersionSignInNotOpen")]
	ErrVersionSignInNotOpen = 3000211,
	[OriginalName("ErrVersionSignInNoData")]
	ErrVersionSignInNoData = 3000212,
	[OriginalName("ErrVersionSignInRewardNotExist")]
	ErrVersionSignInRewardNotExist = 3000213,
	[OriginalName("ErrVersionSignInRewardAlreadyTaken")]
	ErrVersionSignInRewardAlreadyTaken = 3000214,
	[OriginalName("ErrVersionSignInDaysNotEnough")]
	ErrVersionSignInDaysNotEnough = 3000215,
	[OriginalName("ErrVersionSignInParamError")]
	ErrVersionSignInParamError = 3000216,
	[OriginalName("ErrTimePointRewardActivityConditionNotFinish")]
	ErrTimePointRewardActivityConditionNotFinish = 3000217,
	[OriginalName("MaterialReplaceTargetMismatch")]
	MaterialReplaceTargetMismatch = 3000228,
	[OriginalName("MaterialReplaceNoExchangeParamConfig")]
	MaterialReplaceNoExchangeParamConfig = 3000229,
	[OriginalName("ErrMotorParkourNotFound")]
	ErrMotorParkourNotFound = 3000230,
	[OriginalName("ErrTetrisLevelDropIdNotExist")]
	ErrTetrisLevelDropIdNotExist = 3000231,
	[OriginalName("ErrMainLineProgressFuncNotOpen")]
	ErrMainLineProgressFuncNotOpen = 3000287,
	[OriginalName("PhotoFightLevelNotFound")]
	PhotoFightLevelNotFound = 3100000,
	[OriginalName("PhotoFightActivityNotOpen")]
	PhotoFightActivityNotOpen = 3100001,
	[OriginalName("PhotoFightSceneComponentInfoLost")]
	PhotoFightSceneComponentInfoLost = 3100002,
	[OriginalName("PhotoFightGroupNotFound")]
	PhotoFightGroupNotFound = 3100003,
	[OriginalName("PhotoFightLevelNotOpen")]
	PhotoFightLevelNotOpen = 3100004,
	[OriginalName("PhotoFightPreInstNotCleared")]
	PhotoFightPreInstNotCleared = 3100005,
	[OriginalName("PhotoFightSceneComponentLost")]
	PhotoFightSceneComponentLost = 3100006,
	[OriginalName("PhotoFightTargetStatusHigher")]
	PhotoFightTargetStatusHigher = 3100007,
	[OriginalName("PhotoFightNoTargetRole")]
	PhotoFightNoTargetRole = 3100008,
	[OriginalName("PhotoFightRoleInvalid")]
	PhotoFightRoleInvalid = 3100009,
	[OriginalName("PhotoFightRewardCfgNotFound")]
	PhotoFightRewardCfgNotFound = 3100010,
	[OriginalName("PhotoFightRewardInvalidInput")]
	PhotoFightRewardInvalidInput = 3100011,
	[OriginalName("PhotoFightAlreadyRewarded")]
	PhotoFightAlreadyRewarded = 3100012,
	[OriginalName("PhotoFightCannotRewarded")]
	PhotoFightCannotRewarded = 3100081,
	[OriginalName("PhotoFightInvalidInstType")]
	PhotoFightInvalidInstType = 3100306,
	[OriginalName("WuWuKujiQuestNotFound")]
	WuWuKujiQuestNotFound = 3100013,
	[OriginalName("WuWuKujiQuestNotOpenDay")]
	WuWuKujiQuestNotOpenDay = 3100014,
	[OriginalName("WuWuKujiQuestAllFinished")]
	WuWuKujiQuestAllFinished = 3100015,
	[OriginalName("WuWuKujiActivityNotOpen")]
	WuWuKujiActivityNotOpen = 3100016,
	[OriginalName("WuWuKujiPreGuideNotFinished")]
	WuWuKujiPreGuideNotFinished = 3100017,
	[OriginalName("WuWuKujiPreQuestNotFinished")]
	WuWuKujiPreQuestNotFinished = 3100018,
	[OriginalName("WuWuKujiActivityConfigNotFound")]
	WuWuKujiActivityConfigNotFound = 3100019,
	[OriginalName("WuWuKujiTrickTypeInvalid")]
	WuWuKujiTrickTypeInvalid = 3100020,
	[OriginalName("WuWuKujiNoAvailableTrick")]
	WuWuKujiNoAvailableTrick = 3100021,
	[OriginalName("WuWuKujiAwardGroupCfgNotFound")]
	WuWuKujiAwardGroupCfgNotFound = 3100022,
	[OriginalName("WuWuKujiNoAvailableGroup")]
	WuWuKujiNoAvailableGroup = 3100023,
	[OriginalName("WuWuKujiGroupRewardTimesExceededMax")]
	WuWuKujiGroupRewardTimesExceededMax = 3100024,
	[OriginalName("WuWuKujiGroupRemainTimesError")]
	WuWuKujiGroupRemainTimesError = 3100025,
	[OriginalName("WeatherCtlInvalidInMulti")]
	WeatherCtlInvalidInMulti = 3100026,
	[OriginalName("WeatherCtlMapDataNotFound")]
	WeatherCtlMapDataNotFound = 3100027,
	[OriginalName("WeatherCtlSwitchCfgNotFound")]
	WeatherCtlSwitchCfgNotFound = 3100028,
	[OriginalName("WeatherCtlSwitchLocked")]
	WeatherCtlSwitchLocked = 3100029,
	[OriginalName("WeatherCtlAreaWeatherLocked")]
	WeatherCtlAreaWeatherLocked = 3100030,
	[OriginalName("WeatherCtlAreaDateLocked")]
	WeatherCtlAreaDateLocked = 3100031,
	[OriginalName("WeatherCtlAddHourNoNegative")]
	WeatherCtlAddHourNoNegative = 3100032,
	[OriginalName("WeatherCtlInMulti")]
	WeatherCtlInMulti = 3100052,
	[OriginalName("WeatherCtlInBattle")]
	WeatherCtlInBattle = 3100053,
	[OriginalName("WeatherCtlInQuest")]
	WeatherCtlInQuest = 3100054,
	[OriginalName("WeatherCtlNotInBigWorld")]
	WeatherCtlNotInBigWorld = 3100082,
	[OriginalName("WeatherCtlNotOpen")]
	WeatherCtlNotOpen = 3100162,
	[OriginalName("InfrArchiveTaskCfgNotFound")]
	InfrArchiveTaskCfgNotFound = 3100033,
	[OriginalName("InfrLevelCfgNotFound")]
	InfrLevelCfgNotFound = 3100034,
	[OriginalName("InfrShopPhaseCfgNotFound")]
	InfrShopPhaseCfgNotFound = 3100035,
	[OriginalName("InfrShopGoodsCfgNotFound")]
	InfrShopGoodsCfgNotFound = 3100036,
	[OriginalName("InfrFireAddExpNegative")]
	InfrFireAddExpNegative = 3100037,
	[OriginalName("InfrFireAlreadyMaxLevel")]
	InfrFireAlreadyMaxLevel = 3100038,
	[OriginalName("InfrFireConditionNotMet")]
	InfrFireConditionNotMet = 3100039,
	[OriginalName("InfrRoadBuildCfgNotFound")]
	InfrRoadBuildCfgNotFound = 3100040,
	[OriginalName("InfrRoadCannotTrace")]
	InfrRoadCannotTrace = 3100041,
	[OriginalName("InfrFireShopGoodsNotFound")]
	InfrFireShopGoodsNotFound = 3100042,
	[OriginalName("InfrFireShopPhaseNotUnlocked")]
	InfrFireShopPhaseNotUnlocked = 3100043,
	[OriginalName("InfrFireShopBuyLimitExceeded")]
	InfrFireShopBuyLimitExceeded = 3100044,
	[OriginalName("InfrFireShopBuyTimesInvalid")]
	InfrFireShopBuyTimesInvalid = 3100045,
	[OriginalName("InfrArchiveTaskInvalidInput")]
	InfrArchiveTaskInvalidInput = 3100046,
	[OriginalName("InfrArchiveTaskCannotRewarded")]
	InfrArchiveTaskCannotRewarded = 3100047,
	[OriginalName("InfrFireExpNotEnough")]
	InfrFireExpNotEnough = 3100048,
	[OriginalName("InfrRoadNotInProgress")]
	InfrRoadNotInProgress = 3100049,
	[OriginalName("InfrFireLevelNotInProgress")]
	InfrFireLevelNotInProgress = 3100050,
	[OriginalName("InfrRoadConditionNotMet")]
	InfrRoadConditionNotMet = 3100051,
	[OriginalName("InfrNotOpen")]
	InfrNotOpen = 3100073,
	[OriginalName("InfrPhoneTaskInvalidInput")]
	InfrPhoneTaskInvalidInput = 3100083,
	[OriginalName("InfrPhoneTaskCannotRewarded")]
	InfrPhoneTaskCannotRewarded = 3100084,
	[OriginalName("InfrPhoneTaskCfgNotFound")]
	InfrPhoneTaskCfgNotFound = 3100085,
	[OriginalName("InfrRoadSwitchTraceInMulti")]
	InfrRoadSwitchTraceInMulti = 3100173,
	[OriginalName("InfrThemeActivityTaskNotFound")]
	InfrThemeActivityTaskNotFound = 3100074,
	[OriginalName("InfrThemeActivityTaskRewarded")]
	InfrThemeActivityTaskRewarded = 3100075,
	[OriginalName("InfrThemeActivityTaskNotComplete")]
	InfrThemeActivityTaskNotComplete = 3100076,
	[OriginalName("InfrThemeActivityInputInvalid")]
	InfrThemeActivityInputInvalid = 3100077,
	[OriginalName("InfrThemeActivityIdMisMatch")]
	InfrThemeActivityIdMisMatch = 3100094,
	[OriginalName("InfrThemeActivityTaskCannotRewarded")]
	InfrThemeActivityTaskCannotRewarded = 3100078,
	[OriginalName("MotorTechPreNodeLock")]
	MotorTechPreNodeLock = 3100055,
	[OriginalName("MotorTechPreNotUpgraded")]
	MotorTechPreNotUpgraded = 3100056,
	[OriginalName("MotorTechLevelLower")]
	MotorTechLevelLower = 3100057,
	[OriginalName("MotorTechNotUnlocked")]
	MotorTechNotUnlocked = 3100058,
	[OriginalName("MotorTechLevelMax")]
	MotorTechLevelMax = 3100059,
	[OriginalName("MotorTechCfgNotFound")]
	MotorTechCfgNotFound = 3100060,
	[OriginalName("MotorLvlConfigNotFound")]
	MotorLvlConfigNotFound = 3100061,
	[OriginalName("MotorFuncNotOpen")]
	MotorFuncNotOpen = 3100062,
	[OriginalName("MotorTaskCannotRewarded")]
	MotorTaskCannotRewarded = 3100063,
	[OriginalName("MotorTaskInvalidParam")]
	MotorTaskInvalidParam = 3100064,
	[OriginalName("MotorTaskCfgNotFound")]
	MotorTaskCfgNotFound = 3100065,
	[OriginalName("MotorTechTreeCfgNotFound")]
	MotorTechTreeCfgNotFound = 3100066,
	[OriginalName("MotorTechTreeLocked")]
	MotorTechTreeLocked = 3100067,
	[OriginalName("MotorPlayerUsingSkill")]
	MotorPlayerUsingSkill = 3100068,
	[OriginalName("MotorPlayerClimbing")]
	MotorPlayerClimbing = 3100069,
	[OriginalName("MotorPlayerInWater")]
	MotorPlayerInWater = 3100070,
	[OriginalName("MotorPlayerInAir")]
	MotorPlayerInAir = 3100071,
	[OriginalName("MotorPlayerOnMotor")]
	MotorPlayerOnMotor = 3100072,
	[OriginalName("MotorTaskNotInOneTree")]
	MotorTaskNotInOneTree = 3100079,
	[OriginalName("MotorExpInvalid")]
	MotorExpInvalid = 3100080,
	[OriginalName("MotorOutlookLocked")]
	MotorOutlookLocked = 3100086,
	[OriginalName("MotorFrameCfgNotFound")]
	MotorFrameCfgNotFound = 3100087,
	[OriginalName("MotorStickerCfgNotFound")]
	MotorStickerCfgNotFound = 3100088,
	[OriginalName("MotorOutlookBanInRegion")]
	MotorOutlookBanInRegion = 3100089,
	[OriginalName("MotorOutlookConflict")]
	MotorOutlookConflict = 3100090,
	[OriginalName("MotorStickerPartCountError")]
	MotorStickerPartCountError = 3100091,
	[OriginalName("MotorStickerPartIdError")]
	MotorStickerPartIdError = 3100092,
	[OriginalName("MotorOutlookNotOwned")]
	MotorOutlookNotOwned = 3100093,
	[OriginalName("MotorOutlookNotShow")]
	MotorOutlookNotShow = 3100320,
	[OriginalName("MotorLevelRewardAllClaimed")]
	MotorLevelRewardAllClaimed = 3100159,
	[OriginalName("PlayerNotInMotorArea")]
	PlayerNotInMotorArea = 3100160,
	[OriginalName("MotorDecorationsCfgNotFound")]
	MotorDecorationsCfgNotFound = 3100164,
	[OriginalName("MotorDecorationsPartCountError")]
	MotorDecorationsPartCountError = 3100165,
	[OriginalName("MotorDecorationsPartIdError")]
	MotorDecorationsPartIdError = 3100166,
	[OriginalName("MotorTechTreeInCd")]
	MotorTechTreeInCd = 3100175,
	[OriginalName("ArrowSwordLevelCfgNotFound")]
	ArrowSwordLevelCfgNotFound = 3100095,
	[OriginalName("ArrowSwordTalentCfgNotFound")]
	ArrowSwordTalentCfgNotFound = 3100096,
	[OriginalName("ArrowSwordTaskCfgNotFound")]
	ArrowSwordTaskCfgNotFound = 3100097,
	[OriginalName("ArrowSwordItemCfgNotFound")]
	ArrowSwordItemCfgNotFound = 3100098,
	[OriginalName("ArrowSwordRoleCfgNotFound")]
	ArrowSwordRoleCfgNotFound = 3100099,
	[OriginalName("ArrowSwordPreNotCleared")]
	ArrowSwordPreNotCleared = 3100100,
	[OriginalName("ArrowSwordActivityTypeNotMatch")]
	ArrowSwordActivityTypeNotMatch = 3100101,
	[OriginalName("ArrowSwordTaskStatusHigher")]
	ArrowSwordTaskStatusHigher = 3100102,
	[OriginalName("ArrowSwordInvalidInput")]
	ArrowSwordInvalidInput = 3100103,
	[OriginalName("ArrowSwordDataOwnerErr")]
	ArrowSwordDataOwnerErr = 3100104,
	[OriginalName("ArrowSwordActivityIdMisMatch")]
	ArrowSwordActivityIdMisMatch = 3100105,
	[OriginalName("ArrowSwordTalentLocked")]
	ArrowSwordTalentLocked = 3100106,
	[OriginalName("ArrowSwordTalentAlreadyInUse")]
	ArrowSwordTalentAlreadyInUse = 3100107,
	[OriginalName("ArrowSwordTalentPreNodeNotInUse")]
	ArrowSwordTalentPreNodeNotInUse = 3100108,
	[OriginalName("ArrowSwordActivityCfgNotFound")]
	ArrowSwordActivityCfgNotFound = 3100109,
	[OriginalName("ArrowSwordTalentNotInUse")]
	ArrowSwordTalentNotInUse = 3100110,
	[OriginalName("ArrowSwordActivityNotOpen")]
	ArrowSwordActivityNotOpen = 3100111,
	[OriginalName("ArrowSwordActivityEnd")]
	ArrowSwordActivityEnd = 3100112,
	[OriginalName("ArrowSwordComponentNoFind")]
	ArrowSwordComponentNoFind = 3100113,
	[OriginalName("ArrowSwordSaveDataLost")]
	ArrowSwordSaveDataLost = 3100114,
	[OriginalName("ArrowSwordRoleNotUnlock")]
	ArrowSwordRoleNotUnlock = 3100115,
	[OriginalName("ArrowSwordRankListCd")]
	ArrowSwordRankListCd = 3100116,
	[OriginalName("ArrowSwordComponentInstLost")]
	ArrowSwordComponentInstLost = 3100117,
	[OriginalName("ArrowSwordInstNotInProgress")]
	ArrowSwordInstNotInProgress = 3100118,
	[OriginalName("ArrowSwordInstNotInitialized")]
	ArrowSwordInstNotInitialized = 3100119,
	[OriginalName("ArrowSwordHaveUnfinishedInst")]
	ArrowSwordHaveUnfinishedInst = 3100120,
	[OriginalName("MotorFightLevelCfgNotFound")]
	MotorFightLevelCfgNotFound = 3100121,
	[OriginalName("MotorFightTalentCfgNotFound")]
	MotorFightTalentCfgNotFound = 3100122,
	[OriginalName("MotorFightTaskCfgNotFound")]
	MotorFightTaskCfgNotFound = 3100123,
	[OriginalName("MotorFightItemCfgNotFound")]
	MotorFightItemCfgNotFound = 3100124,
	[OriginalName("MotorFightRoleCfgNotFound")]
	MotorFightRoleCfgNotFound = 3100125,
	[OriginalName("MotorFightPreNotCleared")]
	MotorFightPreNotCleared = 3100126,
	[OriginalName("MotorFightActivityTypeNotMatch")]
	MotorFightActivityTypeNotMatch = 3100127,
	[OriginalName("MotorFightTaskStatusHigher")]
	MotorFightTaskStatusHigher = 3100128,
	[OriginalName("MotorFightInvalidInput")]
	MotorFightInvalidInput = 3100129,
	[OriginalName("MotorFightDataOwnerErr")]
	MotorFightDataOwnerErr = 3100130,
	[OriginalName("MotorFightActivityIdMisMatch")]
	MotorFightActivityIdMisMatch = 3100131,
	[OriginalName("MotorFightTalentLocked")]
	MotorFightTalentLocked = 3100132,
	[OriginalName("MotorFightTalentAlreadyInUse")]
	MotorFightTalentAlreadyInUse = 3100133,
	[OriginalName("MotorFightTalentPreNodeNotInUse")]
	MotorFightTalentPreNodeNotInUse = 3100134,
	[OriginalName("MotorFightActivityCfgNotFound")]
	MotorFightActivityCfgNotFound = 3100135,
	[OriginalName("MotorFightTalentNotInUse")]
	MotorFightTalentNotInUse = 3100136,
	[OriginalName("MotorFightActivityNotOpen")]
	MotorFightActivityNotOpen = 3100137,
	[OriginalName("MotorFightActivityEnd")]
	MotorFightActivityEnd = 3100138,
	[OriginalName("MotorFightComponentNoFind")]
	MotorFightComponentNoFind = 3100139,
	[OriginalName("MotorFightSaveDataLost")]
	MotorFightSaveDataLost = 3100140,
	[OriginalName("MotorFightRoleNotUnlock")]
	MotorFightRoleNotUnlock = 3100141,
	[OriginalName("MotorFightRankListCd")]
	MotorFightRankListCd = 3100142,
	[OriginalName("MotorFightComponentInstLost")]
	MotorFightComponentInstLost = 3100143,
	[OriginalName("MotorFightInstNotInProgress")]
	MotorFightInstNotInProgress = 3100144,
	[OriginalName("MotorFightInstNotInitialized")]
	MotorFightInstNotInitialized = 3100145,
	[OriginalName("MotorFightHaveUnfinishedInst")]
	MotorFightHaveUnfinishedInst = 3100146,
	[OriginalName("MotorFightAlreadySettle")]
	MotorFightAlreadySettle = 3100147,
	[OriginalName("MotorFightNoInfiniteLevel")]
	MotorFightNoInfiniteLevel = 3100161,
	[OriginalName("MotorFightNoRoundData")]
	MotorFightNoRoundData = 3100163,
	[OriginalName("MotorFightLevelNotOpen")]
	MotorFightLevelNotOpen = 3100170,
	[OriginalName("MotorFightFirstClearRewardFail")]
	MotorFightFirstClearRewardFail = 3100171,
	[OriginalName("MotorFightSettleResultNull")]
	MotorFightSettleResultNull = 3100172,
	[OriginalName("EncircleChallengeCfgNotFound")]
	EncircleChallengeCfgNotFound = 3100148,
	[OriginalName("EncircleChallengeNotOpen")]
	EncircleChallengeNotOpen = 3100149,
	[OriginalName("EncirclePreChallengeNotPass")]
	EncirclePreChallengeNotPass = 3100150,
	[OriginalName("EncircleChallengeStepErr")]
	EncircleChallengeStepErr = 3100151,
	[OriginalName("EncircleActivityTypeNotMatch")]
	EncircleActivityTypeNotMatch = 3100174,
	[OriginalName("EncircleChallengeNotStart")]
	EncircleChallengeNotStart = 3100177,
	[OriginalName("EncircleMultiGame")]
	EncircleMultiGame = 3100179,
	[OriginalName("EncircleActivityNotOpen")]
	EncircleActivityNotOpen = 3100206,
	[OriginalName("FetterGroupNotExist")]
	FetterGroupNotExist = 3100152,
	[OriginalName("DirectRefiningQualityErr")]
	DirectRefiningQualityErr = 3100153,
	[OriginalName("FetterGroupConfigErr")]
	FetterGroupConfigErr = 3100154,
	[OriginalName("FetterGroupDirectRefineLocked")]
	FetterGroupDirectRefineLocked = 3100155,
	[OriginalName("PhantomDirectRefiningFetterNotFound")]
	PhantomDirectRefiningFetterNotFound = 3100156,
	[OriginalName("PhantomDirectRefiningWeekTimesLimit")]
	PhantomDirectRefiningWeekTimesLimit = 3100157,
	[OriginalName("PhantomMonsterConfNotFound")]
	PhantomMonsterConfNotFound = 3100158,
	[OriginalName("GivebackScoreCannotReward")]
	GivebackScoreCannotReward = 3100167,
	[OriginalName("GivebackScoreCfgNotFound")]
	GivebackScoreCfgNotFound = 3100168,
	[OriginalName("GivebackNotOpen")]
	GivebackNotOpen = 3100169,
	[OriginalName("GivebackInvalidInput")]
	GivebackInvalidInput = 3100176,
	[OriginalName("GivebackParseDataError")]
	GivebackParseDataError = 3100178,
	[OriginalName("RhythmNotInLimitTime")]
	RhythmNotInLimitTime = 3100180,
	[OriginalName("RhythmTaskCfgNotFound")]
	RhythmTaskCfgNotFound = 3100181,
	[OriginalName("RhythmActivityCfgNotFound")]
	RhythmActivityCfgNotFound = 3100182,
	[OriginalName("RhythmPlanetCfgNotFound")]
	RhythmPlanetCfgNotFound = 3100183,
	[OriginalName("RhythmLevelCfgNotFound")]
	RhythmLevelCfgNotFound = 3100184,
	[OriginalName("RhythmSubLevelCfgNotFound")]
	RhythmSubLevelCfgNotFound = 3100185,
	[OriginalName("RhythmRoleCfgNotFound")]
	RhythmRoleCfgNotFound = 3100190,
	[OriginalName("RhythmInputInvalid")]
	RhythmInputInvalid = 3100186,
	[OriginalName("RhythmActivityDataNotExist")]
	RhythmActivityDataNotExist = 3100187,
	[OriginalName("RhythmTaskCannotReward")]
	RhythmTaskCannotReward = 3100188,
	[OriginalName("RhythmInMulti")]
	RhythmInMulti = 3100189,
	[OriginalName("RhythmSubLevelNotOpen")]
	RhythmSubLevelNotOpen = 3100191,
	[OriginalName("RhythmPreSubLevelNotCompleted")]
	RhythmPreSubLevelNotCompleted = 3100192,
	[OriginalName("RhythmLevelNotOpen")]
	RhythmLevelNotOpen = 3100193,
	[OriginalName("RhythmPlanetNotOpen")]
	RhythmPlanetNotOpen = 3100194,
	[OriginalName("RhythmRoleLock")]
	RhythmRoleLock = 3100195,
	[OriginalName("RhythmActivityIdMisMatch")]
	RhythmActivityIdMisMatch = 3100196,
	[OriginalName("RhythmInvalidPayload")]
	RhythmInvalidPayload = 3100197,
	[OriginalName("RhythmActivityTypeNotMatch")]
	RhythmActivityTypeNotMatch = 3100198,
	[OriginalName("RhythmNoPartnerRoleId")]
	RhythmNoPartnerRoleId = 3100199,
	[OriginalName("RhythmGetRankInCd")]
	RhythmGetRankInCd = 3100200,
	[OriginalName("RhythmInstNotMatch")]
	RhythmInstNotMatch = 3100201,
	[OriginalName("RhythmActivityEnd")]
	RhythmActivityEnd = 3100202,
	[OriginalName("RhythmPartnerNotSet")]
	RhythmPartnerNotSet = 3100203,
	[OriginalName("RhythmStartInfoLost")]
	RhythmStartInfoLost = 3100204,
	[OriginalName("RhythmSubLevelNotMatch")]
	RhythmSubLevelNotMatch = 3100205,
	[OriginalName("PinballLevelCfgNotFound")]
	PinballLevelCfgNotFound = 3100207,
	[OriginalName("PinballActivityNotOpen")]
	PinballActivityNotOpen = 3100208,
	[OriginalName("PinballTrialLevelNotUseRole")]
	PinballTrialLevelNotUseRole = 3100209,
	[OriginalName("PinballRoleCountInvalid")]
	PinballRoleCountInvalid = 3100210,
	[OriginalName("PinballRoleNotOwn")]
	PinballRoleNotOwn = 3100211,
	[OriginalName("PinballSceneNotExists")]
	PinballSceneNotExists = 3100212,
	[OriginalName("PinballComponentNotExists")]
	PinballComponentNotExists = 3100213,
	[OriginalName("PinballEnterCtxInvalid")]
	PinballEnterCtxInvalid = 3100214,
	[OriginalName("PinballCompStateInvalid")]
	PinballCompStateInvalid = 3100215,
	[OriginalName("PinballGameAlreadySettled")]
	PinballGameAlreadySettled = 3100216,
	[OriginalName("PinballBonusScoreNotFull")]
	PinballBonusScoreNotFull = 3100217,
	[OriginalName("PinballLevelTypeInvalid")]
	PinballLevelTypeInvalid = 3100218,
	[OriginalName("PinballAlreadySettled")]
	PinballAlreadySettled = 3100219,
	[OriginalName("PinballNoReviveTimesLeft")]
	PinballNoReviveTimesLeft = 3100220,
	[OriginalName("PinballCompStateChangeReasonInvalid")]
	PinballCompStateChangeReasonInvalid = 3100221,
	[OriginalName("PinballSettlePayloadInvalid")]
	PinballSettlePayloadInvalid = 3100222,
	[OriginalName("PinballRoleCfgNotFound")]
	PinballRoleCfgNotFound = 3100223,
	[OriginalName("PinballTemplateEntityConfigNotFound")]
	PinballTemplateEntityConfigNotFound = 3100224,
	[OriginalName("PinballLevelNotBonus")]
	PinballLevelNotBonus = 3100225,
	[OriginalName("PinballLevelTargetCondTypeNotSupport")]
	PinballLevelTargetCondTypeNotSupport = 3100226,
	[OriginalName("PinballEffectCfgNotFound")]
	PinballEffectCfgNotFound = 3100227,
	[OriginalName("PinballEffectHandlerNotFound")]
	PinballEffectHandlerNotFound = 3100228,
	[OriginalName("PinballTrialLevelEnterWithRoles")]
	PinballTrialLevelEnterWithRoles = 3100229,
	[OriginalName("PinballBtObjNotExists")]
	PinballBtObjNotExists = 3100230,
	[OriginalName("PinballLevelEnterWithNoRole")]
	PinballLevelEnterWithNoRole = 3100231,
	[OriginalName("PinballRoleLevelCfgNotFound")]
	PinballRoleLevelCfgNotFound = 3100238,
	[OriginalName("PinballDailyConfigInvalid")]
	PinballDailyConfigInvalid = 3100239,
	[OriginalName("MotorOutlookPresetNameInvalid")]
	MotorOutlookPresetNameInvalid = 3100232,
	[OriginalName("MotorOutlookPresetNotOwn")]
	MotorOutlookPresetNotOwn = 3100233,
	[OriginalName("MotorOutlookPresetMax")]
	MotorOutlookPresetMax = 3100234,
	[OriginalName("MotorOutlookPresetNotExist")]
	MotorOutlookPresetNotExist = 3100235,
	[OriginalName("MotorOutlookPresetInputInvalid")]
	MotorOutlookPresetInputInvalid = 3100236,
	[OriginalName("MotorOutlookPresetIdInvalid")]
	MotorOutlookPresetIdInvalid = 3100237,
	[OriginalName("MotorSkinCfgNotFound")]
	MotorSkinCfgNotFound = 3100243,
	[OriginalName("MotorSkinNotEditable")]
	MotorSkinNotEditable = 3100244,
	[OriginalName("MotorSceneCfgNotFound")]
	MotorSceneCfgNotFound = 3100289,
	[OriginalName("CdkGiftCdkBatchAlreadyGot")]
	CdkGiftCdkBatchAlreadyGot = 3100240,
	[OriginalName("CdkGiftCdkPayGiftAlreadyBought")]
	CdkGiftCdkPayGiftAlreadyBought = 3100241,
	[OriginalName("CdkGiftCdkPayGiftTypeErr")]
	CdkGiftCdkPayGiftTypeErr = 3100242,
	[OriginalName("CdkGiftCdkPayGiftOldVersion")]
	CdkGiftCdkPayGiftOldVersion = 3100287,
	[OriginalName("NewBieMainlineActivityNotOpen")]
	NewBieMainlineActivityNotOpen = 3100245,
	[OriginalName("NewBieMainlineActivityEnd")]
	NewBieMainlineActivityEnd = 3100246,
	[OriginalName("NewBieMainlineInvalidInput")]
	NewBieMainlineInvalidInput = 3100247,
	[OriginalName("NewBieMainlineRewardActivityMismatch")]
	NewBieMainlineRewardActivityMismatch = 3100248,
	[OriginalName("NewBieMainlineTabTaskCfgNotFound")]
	NewBieMainlineTabTaskCfgNotFound = 3100249,
	[OriginalName("NewBieMainlineTabRewardCfgNotFound")]
	NewBieMainlineTabRewardCfgNotFound = 3100250,
	[OriginalName("NewBieMainlineRewardAlreadyTaken")]
	NewBieMainlineRewardAlreadyTaken = 3100251,
	[OriginalName("NewBieMainlineScoreNotEnough")]
	NewBieMainlineScoreNotEnough = 3100252,
	[OriginalName("NewBieMainlineRewardDropFail")]
	NewBieMainlineRewardDropFail = 3100253,
	[OriginalName("NewBieAdventureActivityNotOpen")]
	NewBieAdventureActivityNotOpen = 3100254,
	[OriginalName("NewBieAdventureActivityCfgNotFound")]
	NewBieAdventureActivityCfgNotFound = 3100255,
	[OriginalName("NewBieAdventureActivityEnd")]
	NewBieAdventureActivityEnd = 3100256,
	[OriginalName("NewBieAdventureInvalidInput")]
	NewBieAdventureInvalidInput = 3100257,
	[OriginalName("NewBieAdventureChapterV2CfgNotFound")]
	NewBieAdventureChapterV2CfgNotFound = 3100258,
	[OriginalName("NewBieAdventureTaskV2CfgNotFound")]
	NewBieAdventureTaskV2CfgNotFound = 3100259,
	[OriginalName("NewBieAdventureV2RewardAlreadyTaken")]
	NewBieAdventureV2RewardAlreadyTaken = 3100260,
	[OriginalName("NewBieAdventureV2RewardDropFail")]
	NewBieAdventureV2RewardDropFail = 3100261,
	[OriginalName("NewBieAdventureV2ChapterLocked")]
	NewBieAdventureV2ChapterLocked = 3100262,
	[OriginalName("NewBieAdventureV2ChapterRewardNotReady")]
	NewBieAdventureV2ChapterRewardNotReady = 3100263,
	[OriginalName("NewBieAdventureV2NoTaskConfig")]
	NewBieAdventureV2NoTaskConfig = 3100264,
	[OriginalName("NewBieAdventureV2RoleNotSet")]
	NewBieAdventureV2RoleNotSet = 3100265,
	[OriginalName("NewBieAdventureV2RoleInvalid")]
	NewBieAdventureV2RoleInvalid = 3100266,
	[OriginalName("NewBieAdventureV2TasksCrossChapter")]
	NewBieAdventureV2TasksCrossChapter = 3100267,
	[OriginalName("NewBieAdventureV2TaskNotComplete")]
	NewBieAdventureV2TaskNotComplete = 3100268,
	[OriginalName("GeneralDailyResetCronNotFound")]
	GeneralDailyResetCronNotFound = 3100269,
	[OriginalName("ActivitySignConfigNotFound")]
	ActivitySignConfigNotFound = 3100270,
	[OriginalName("SignActivityFreeDropNoConfig")]
	SignActivityFreeDropNoConfig = 3100271,
	[OriginalName("SignActivityFreeDropAlreadyTaken")]
	SignActivityFreeDropAlreadyTaken = 3100272,
	[OriginalName("NewBieV2NoLicense")]
	NewBieV2NoLicense = 3100273,
	[OriginalName("NewBieV1NoLicense")]
	NewBieV1NoLicense = 3100274,
	[OriginalName("WeekCardPersonalNoPermission")]
	WeekCardPersonalNoPermission = 3100275,
	[OriginalName("WeekCardPersonalPermissionExpired")]
	WeekCardPersonalPermissionExpired = 3100276,
	[OriginalName("WeekCardNotPersonal")]
	WeekCardNotPersonal = 3100277,
	[OriginalName("WeekCardInputErr")]
	WeekCardInputErr = 3100286,
	[OriginalName("WeekCardRecycleNoPermission")]
	WeekCardRecycleNoPermission = 3100278,
	[OriginalName("NewPlayerSupportSameParent")]
	NewPlayerSupportSameParent = 3100323,
	[OriginalName("NewBieCourseV2ActivityNotOpen")]
	NewBieCourseV2ActivityNotOpen = 3100279,
	[OriginalName("NewBieCourseV2ActivityCfgNotFound")]
	NewBieCourseV2ActivityCfgNotFound = 3100280,
	[OriginalName("NewBieCourseV2ActivityEnd")]
	NewBieCourseV2ActivityEnd = 3100281,
	[OriginalName("NewBieCourseV2InvalidInput")]
	NewBieCourseV2InvalidInput = 3100282,
	[OriginalName("NewBieCourseV2CfgNotFound")]
	NewBieCourseV2CfgNotFound = 3100283,
	[OriginalName("NewBieCourseV2LevelNotEnough")]
	NewBieCourseV2LevelNotEnough = 3100284,
	[OriginalName("NewBieCourseV2RewardAlreadyTaken")]
	NewBieCourseV2RewardAlreadyTaken = 3100285,
	[OriginalName("SolarSchoolInputInvalid")]
	SolarSchoolInputInvalid = 3100324,
	[OriginalName("SolarSchoolTaskCfgNotFound")]
	SolarSchoolTaskCfgNotFound = 3100325,
	[OriginalName("SolarSchoolTaskCannotReward")]
	SolarSchoolTaskCannotReward = 3100326,
	[OriginalName("SolarSchoolActivityDataNotExist")]
	SolarSchoolActivityDataNotExist = 3100327,
	[OriginalName("SolarSchoolNotInLimitTime")]
	SolarSchoolNotInLimitTime = 3100328,
	[OriginalName("SolarSchoolActivityTypeNotMatch")]
	SolarSchoolActivityTypeNotMatch = 3100329,
	[OriginalName("SolarSchoolActivityEnd")]
	SolarSchoolActivityEnd = 3100330,
	[OriginalName("SolarSchoolActivityCfgNotFound")]
	SolarSchoolActivityCfgNotFound = 3100331,
	[OriginalName("SolarSchoolGalleryCfgNotFound")]
	SolarSchoolGalleryCfgNotFound = 3100332,
	[OriginalName("SolarSchoolGalleryLock")]
	SolarSchoolGalleryLock = 3100333,
	[OriginalName("SolarSchoolGalleryCannotReward")]
	SolarSchoolGalleryCannotReward = 3100334,
	[OriginalName("SolarSchoolSaveInvalid")]
	SolarSchoolSaveInvalid = 3100335,
	[OriginalName("SolarSchoolSaveReasonInvalid")]
	SolarSchoolSaveReasonInvalid = 3100336,
	[OriginalName("SolarSchoolSaveSlotInvalid")]
	SolarSchoolSaveSlotInvalid = 3100337,
	[OriginalName("SolarSchoolSaveSlotNotFound")]
	SolarSchoolSaveSlotNotFound = 3100338,
	[OriginalName("SolarSchoolSaveDataCorrupted")]
	SolarSchoolSaveDataCorrupted = 3100339,
	[OriginalName("SolarSchoolInProgressNotInitialized")]
	SolarSchoolInProgressNotInitialized = 3100340,
	[OriginalName("SolarSchoolBatchSyncCountInvalid")]
	SolarSchoolBatchSyncCountInvalid = 3100341,
	[OriginalName("SolarSchoolSyncTypeInvalid")]
	SolarSchoolSyncTypeInvalid = 3100342,
	[OriginalName("SolarSchoolSyncPayloadMismatch")]
	SolarSchoolSyncPayloadMismatch = 3100343,
	[OriginalName("SolarSchoolGameCfgNotFound")]
	SolarSchoolGameCfgNotFound = 3100344,
	[OriginalName("SolarSchoolDuplicateInput")]
	SolarSchoolDuplicateInput = 3100345,
	[OriginalName("SolarSchoolNotUnlocked")]
	SolarSchoolNotUnlocked = 3100346,
	[OriginalName("SolarSchoolAlreadyUnlocked")]
	SolarSchoolAlreadyUnlocked = 3100347,
	[OriginalName("SolarSchoolAlreadyCompleted")]
	SolarSchoolAlreadyCompleted = 3100348,
	[OriginalName("SolarSchoolNpcFavorLevelNotIncreased")]
	SolarSchoolNpcFavorLevelNotIncreased = 3100349,
	[OriginalName("SolarSchoolValueOutOfRange")]
	SolarSchoolValueOutOfRange = 3100350,
	[OriginalName("SolarSchoolItemInsufficient")]
	SolarSchoolItemInsufficient = 3100351,
	[OriginalName("SolarSchoolItemStackLimitExceeded")]
	SolarSchoolItemStackLimitExceeded = 3100352,
	[OriginalName("SolarSchoolShopGoodsInvalid")]
	SolarSchoolShopGoodsInvalid = 3100353,
	[OriginalName("SolarSchoolShopBuyLimitExceeded")]
	SolarSchoolShopBuyLimitExceeded = 3100354,
	[OriginalName("SolarSchoolEndingCfgNotFound")]
	SolarSchoolEndingCfgNotFound = 3100355,
	[OriginalName("SolarSchoolActivityIdNotMatch")]
	SolarSchoolActivityIdNotMatch = 3100356,
	[OriginalName("SolarSchoolLimitAccNotEnough")]
	SolarSchoolLimitAccNotEnough = 3100358,
	[OriginalName("SolarSchoolLimitAccAlreadyRewarded")]
	SolarSchoolLimitAccAlreadyRewarded = 3100359,
	[OriginalName("SolarSchoolQuestNotSavable")]
	SolarSchoolQuestNotSavable = 3100371,
	[OriginalName("SolarSchoolRewardedBitInvalid")]
	SolarSchoolRewardedBitInvalid = 3100372,
	[OriginalName("SolarSchoolSaveVersionInvalid")]
	SolarSchoolSaveVersionInvalid = 3100378,
	[OriginalName("SolarSchoolShopRecordInvalid")]
	SolarSchoolShopRecordInvalid = 3100379,
	[OriginalName("SolarSchoolSummaryInvalid")]
	SolarSchoolSummaryInvalid = 3100380,
	[OriginalName("SolarSchoolInfluenceLevelInvalid")]
	SolarSchoolInfluenceLevelInvalid = 3100386,
	[OriginalName("SolarSchoolGiftCountInvalid")]
	SolarSchoolGiftCountInvalid = 3100387,
	[OriginalName("SolarSchoolInMultiGame")]
	SolarSchoolInMultiGame = 3100416,
	[OriginalName("SolarSchoolAttrCfgNotFound")]
	SolarSchoolAttrCfgNotFound = 3100419,
	[OriginalName("SolarSchoolRoleCfgNotFound")]
	SolarSchoolRoleCfgNotFound = 3100420,
	[OriginalName("SolarSchoolInfluenceCfgNotFound")]
	SolarSchoolInfluenceCfgNotFound = 3100421,
	[OriginalName("SolarSchoolBehaviorCfgNotFound")]
	SolarSchoolBehaviorCfgNotFound = 3100422,
	[OriginalName("SolarSchoolExamCfgNotFound")]
	SolarSchoolExamCfgNotFound = 3100423,
	[OriginalName("SolarSchoolItemCfgNotFound")]
	SolarSchoolItemCfgNotFound = 3100424,
	[OriginalName("SolarSchoolShopCfgNotFound")]
	SolarSchoolShopCfgNotFound = 3100425,
	[OriginalName("SolarSchoolShopGoodsCfgNotFound")]
	SolarSchoolShopGoodsCfgNotFound = 3100426,
	[OriginalName("SolarSchoolQuestCfgNotFound")]
	SolarSchoolQuestCfgNotFound = 3100427,
	[OriginalName("SolarSchoolQuestRewardCfgNotFound")]
	SolarSchoolQuestRewardCfgNotFound = 3100428,
	[OriginalName("SolarSchoolQuestNodeCfgNotFound")]
	SolarSchoolQuestNodeCfgNotFound = 3100429,
	[OriginalName("SolarSchoolTraceIdNotMatch")]
	SolarSchoolTraceIdNotMatch = 3100463,
	[OriginalName("SolarSchoolGameDayBackward")]
	SolarSchoolGameDayBackward = 3100464,
	[OriginalName("SolarSchoolGameDayExceedMax")]
	SolarSchoolGameDayExceedMax = 3100465,
	[OriginalName("SolarSchoolGameDaySkipInvalid")]
	SolarSchoolGameDaySkipInvalid = 3100466,
	[OriginalName("SolarSchoolSyncCountExceeded")]
	SolarSchoolSyncCountExceeded = 3100467,
	[OriginalName("SolarSchoolAttrGainExceeded")]
	SolarSchoolAttrGainExceeded = 3100468,
	[OriginalName("SolarSchoolItemDailyMaxExceeded")]
	SolarSchoolItemDailyMaxExceeded = 3100469,
	[OriginalName("SolarSchoolSpecialItemCannotCost")]
	SolarSchoolSpecialItemCannotCost = 3100470,
	[OriginalName("SolarSchoolSaveCycleCountNotMatch")]
	SolarSchoolSaveCycleCountNotMatch = 3100471,
	[OriginalName("SolarSchoolSaveGameDayNotMatch")]
	SolarSchoolSaveGameDayNotMatch = 3100472,
	[OriginalName("SolarSchoolSaveAttrNotMatch")]
	SolarSchoolSaveAttrNotMatch = 3100473,
	[OriginalName("SolarSchoolSaveItemNotMatch")]
	SolarSchoolSaveItemNotMatch = 3100474,
	[OriginalName("SolarSchoolSaveGotItemBitNotMatch")]
	SolarSchoolSaveGotItemBitNotMatch = 3100475,
	[OriginalName("SolarSchoolNewCycleAttrInvalid")]
	SolarSchoolNewCycleAttrInvalid = 3100476,
	[OriginalName("SolarSchoolNewCycleItemInvalid")]
	SolarSchoolNewCycleItemInvalid = 3100477,
	[OriginalName("SolarSchoolPreviewAttrNotMatch")]
	SolarSchoolPreviewAttrNotMatch = 3100478,
	[OriginalName("SolarSchoolAttrAddCostInvalid")]
	SolarSchoolAttrAddCostInvalid = 3100479,
	[OriginalName("SolarSchoolAttrDuplicate")]
	SolarSchoolAttrDuplicate = 3100480,
	[OriginalName("SolarSchoolAttrFinalCfgNotFound")]
	SolarSchoolAttrFinalCfgNotFound = 3100481,
	[OriginalName("SolarSchoolAttrFinalOutOfRange")]
	SolarSchoolAttrFinalOutOfRange = 3100482,
	[OriginalName("SolarSchoolMoneyAddExceeded")]
	SolarSchoolMoneyAddExceeded = 3100483,
	[OriginalName("SolarSchoolClientResVersionTooLow")]
	SolarSchoolClientResVersionTooLow = 3100484,
	[OriginalName("SolarSchoolParamCfgNotFound")]
	SolarSchoolParamCfgNotFound = 3100485,
	[OriginalName("ErrNotGetFightInfoDtType")]
	ErrNotGetFightInfoDtType = 3200000,
	[OriginalName("ErrFightInfoDtType")]
	ErrFightInfoDtType = 3200001,
	[OriginalName("ErrSetFightInfoDtType")]
	ErrSetFightInfoDtType = 3200002,
	[OriginalName("ErrChangeDtTypeParamError")]
	ErrChangeDtTypeParamError = 3200003,
	[OriginalName("ErrCurSceneNotMatch")]
	ErrCurSceneNotMatch = 3300000,
	[OriginalName("ErrTargetNotForDeadEye")]
	ErrTargetNotForDeadEye = 3300001,
	[OriginalName("ErrDeadEyeCount")]
	ErrDeadEyeCount = 3300002,
	[OriginalName("ErrNoMoveEvent")]
	ErrNoMoveEvent = 3300003,
	[OriginalName("ErrEntityTypeNotSupport")]
	ErrEntityTypeNotSupport = 3300004,
	[OriginalName("ErrExploreSkillNoActions")]
	ErrExploreSkillNoActions = 3300005,
	[OriginalName("ErrExploreSkillActionMultiGame")]
	ErrExploreSkillActionMultiGame = 3300006,
	[OriginalName("ErrExploreSkillActionNotExist")]
	ErrExploreSkillActionNotExist = 3300007,
	[OriginalName("ErrMonsterNotGameplayTagComp")]
	ErrMonsterNotGameplayTagComp = 3300008,
	[OriginalName("ErrDecalEffectNotFound")]
	ErrDecalEffectNotFound = 3300009,
	[OriginalName("ErrEntityNotInCurMap")]
	ErrEntityNotInCurMap = 3300010,
	[OriginalName("ErrEntityNotInCurScene")]
	ErrEntityNotInCurScene = 3300011,
	[OriginalName("ErrEntityNotForNpcTimeSchedule")]
	ErrEntityNotForNpcTimeSchedule = 3300012,
	[OriginalName("ErrEntityNotInAnySchedule")]
	ErrEntityNotInAnySchedule = 3300013,
	[OriginalName("ErrSplineConfigNotFound")]
	ErrSplineConfigNotFound = 3300014,
	[OriginalName("ErrSplineIdxOutofBound")]
	ErrSplineIdxOutofBound = 3300015,
	[OriginalName("ErrPositionConfig")]
	ErrPositionConfig = 3300016,
	[OriginalName("ErrSplineNotForTimeSchedule")]
	ErrSplineNotForTimeSchedule = 3300017,
	[OriginalName("ErrHostPlayerNotSame")]
	ErrHostPlayerNotSame = 3300018,
	[OriginalName("ErrInteractType")]
	ErrInteractType = 3300019,
	[OriginalName("ErrEntityAlreadyDie")]
	ErrEntityAlreadyDie = 3300020,
	[OriginalName("ErrEntityAlreadyDestroyed")]
	ErrEntityAlreadyDestroyed = 3300021,
	[OriginalName("ErrRequestLimitExceeded")]
	ErrRequestLimitExceeded = 3300022,
	[OriginalName("ErrOptionOutofBound")]
	ErrOptionOutofBound = 3300023,
	[OriginalName("ErrHoldHandInvalidActionType")]
	ErrHoldHandInvalidActionType = 3300024,
	[OriginalName("ErrMultiPreconditionChainError")]
	ErrMultiPreconditionChainError = 3300025,
	[OriginalName("ErrFollowShooterConfigNotFound")]
	ErrFollowShooterConfigNotFound = 3300026,
	[OriginalName("ErrFollowShooterAbilityParamInvalid")]
	ErrFollowShooterAbilityParamInvalid = 3300027,
	[OriginalName("ErrFollowShooterAbilityTypeNotMatch")]
	ErrFollowShooterAbilityTypeNotMatch = 3300028,
	[OriginalName("ErrExploreSkillInteractGroupPendingLeave")]
	ErrExploreSkillInteractGroupPendingLeave = 3300041,
	[OriginalName("ErrExploreSkillInteractGroupNoPendingEnter")]
	ErrExploreSkillInteractGroupNoPendingEnter = 3300042,
	[OriginalName("ErrActionGroupNotFinished")]
	ErrActionGroupNotFinished = 3300043,
	[OriginalName("ErrFollowShooterInteractPointDuplicateLeave")]
	ErrFollowShooterInteractPointDuplicateLeave = 3300061,
	[OriginalName("ErrFollowShooterInteractPointActionRunning")]
	ErrFollowShooterInteractPointActionRunning = 3300062,
	[OriginalName("ErrFollowShooterInteractPointAlreadyEntered")]
	ErrFollowShooterInteractPointAlreadyEntered = 3300063,
	[OriginalName("ErrFollowShooterInteractPointLeaveWithoutEnter")]
	ErrFollowShooterInteractPointLeaveWithoutEnter = 3300064,
	[OriginalName("ErrBlackScreenIllegalSource")]
	ErrBlackScreenIllegalSource = 3400000,
	[OriginalName("ErrBeamReceiveEntityNotConfig")]
	ErrBeamReceiveEntityNotConfig = 3400001,
	[OriginalName("ErrBeamReceiveCondition")]
	ErrBeamReceiveCondition = 3400002,
	[OriginalName("ErrBeamReceiveEntityNotConfig2")]
	ErrBeamReceiveEntityNotConfig2 = 3400003,
	[OriginalName("ErrFlowerPollutionNotConfig")]
	ErrFlowerPollutionNotConfig = 3400004,
	[OriginalName("ErrorFlowerPollutionState")]
	ErrorFlowerPollutionState = 3400005,
	[OriginalName("ErrDollGarbTimeOut")]
	ErrDollGarbTimeOut = 3400006,
	[OriginalName("ErrGrabMachineEntityNotConfig")]
	ErrGrabMachineEntityNotConfig = 3400007,
	[OriginalName("ErrGrabItemNotInConfig")]
	ErrGrabItemNotInConfig = 3400008,
	[OriginalName("ErrItemHasBeenClipped")]
	ErrItemHasBeenClipped = 3400009,
	[OriginalName("ErrDollGrabNoCsvConfig")]
	ErrDollGrabNoCsvConfig = 3400010,
	[OriginalName("ErrPlayerNotStartedPlaying")]
	ErrPlayerNotStartedPlaying = 3400011,
	[OriginalName("ErrGrabShowcaseEntityNotConfig")]
	ErrGrabShowcaseEntityNotConfig = 3400012,
	[OriginalName("ErrPlayerBagNotDoll")]
	ErrPlayerBagNotDoll = 3400013,
	[OriginalName("ErrDollIsDelivered")]
	ErrDollIsDelivered = 3400014,
	[OriginalName("ErrPlayerAlreadyPlaying")]
	ErrPlayerAlreadyPlaying = 3400015,
	[OriginalName("ErrGrabItemTypeMismatch")]
	ErrGrabItemTypeMismatch = 3400016,
	[OriginalName("ErrDollGrabAlreadyPaused")]
	ErrDollGrabAlreadyPaused = 3400017,
	[OriginalName("ErrDollGrabNotPaused")]
	ErrDollGrabNotPaused = 3400018,
	[OriginalName("ErrDollMachineDropReward")]
	ErrDollMachineDropReward = 3400019,
	[OriginalName("ErrDartLevelConfigNotFound")]
	ErrDartLevelConfigNotFound = 3400020,
	[OriginalName("ErrDartLevelGroupConfigNotFound")]
	ErrDartLevelGroupConfigNotFound = 3400021,
	[OriginalName("ErrDartLevelPreLevelNotFinish")]
	ErrDartLevelPreLevelNotFinish = 3400022,
	[OriginalName("ErrDartLevelRewardFail")]
	ErrDartLevelRewardFail = 3400023,
	[OriginalName("ErrDartLevelAlreadyFinish")]
	ErrDartLevelAlreadyFinish = 3400024,
	[OriginalName("ErrDartItemConfigNotFound")]
	ErrDartItemConfigNotFound = 3400025,
	[OriginalName("ErrMechaAlreadyExist")]
	ErrMechaAlreadyExist = 3500000,
	[OriginalName("ErrMechaConfig")]
	ErrMechaConfig = 3500001,
	[OriginalName("ErrMechaFuncNotOpen")]
	ErrMechaFuncNotOpen = 3500002,
	[OriginalName("ErrMechaCanNotBeDriver")]
	ErrMechaCanNotBeDriver = 3500003,
	[OriginalName("ErrMechaInvalidDriverId")]
	ErrMechaInvalidDriverId = 3500004,
	[OriginalName("ErrMechaInvalidDriverEntity")]
	ErrMechaInvalidDriverEntity = 3500005,
	[OriginalName("ErrInvalidMecha")]
	ErrInvalidMecha = 3500006,
	[OriginalName("ErrDuplicateMecha")]
	ErrDuplicateMecha = 3500007,
	[OriginalName("ErrMechaArea")]
	ErrMechaArea = 3500008,
	[OriginalName("ErrLimitResourceCheck")]
	ErrLimitResourceCheck = 3500009,
	[OriginalName("ErrLimitResourceNotEnough")]
	ErrLimitResourceNotEnough = 3500010,
	[OriginalName("ErrLimitResourceTaken")]
	ErrLimitResourceTaken = 3500011,
	[OriginalName("ErrHardBattleAlreadyInState")]
	ErrHardBattleAlreadyInState = 3500012,
	[OriginalName("ErrLimitResourceNotMatch")]
	ErrLimitResourceNotMatch = 3500013,
	[OriginalName("ErrLimitResourceAlreadyActivated")]
	ErrLimitResourceAlreadyActivated = 3500014,
	[OriginalName("MechaSyncActivityNotOpen")]
	MechaSyncActivityNotOpen = 3600000,
	[OriginalName("MechaSyncLevelNotOpen")]
	MechaSyncLevelNotOpen = 3600001,
	[OriginalName("MechaSyncPreLevelNotPassed")]
	MechaSyncPreLevelNotPassed = 3600002,
	[OriginalName("MechaSyncActivityIdMismatch")]
	MechaSyncActivityIdMismatch = 3600003,
	[OriginalName("MechaSyncTaskConfigNotFound")]
	MechaSyncTaskConfigNotFound = 3600004,
	[OriginalName("MechaSyncRewardInvalidInput")]
	MechaSyncRewardInvalidInput = 3600005,
	[OriginalName("MechaSyncTaskNotFinished")]
	MechaSyncTaskNotFinished = 3600006,
	[OriginalName("MechaSyncTaskAlreadyRewarded")]
	MechaSyncTaskAlreadyRewarded = 3600007,
	[OriginalName("MechaSyncRewardTaskDuplicated")]
	MechaSyncRewardTaskDuplicated = 3600008,
	[OriginalName("ErrGeoGuessLevelNotExist")]
	ErrGeoGuessLevelNotExist = 3700000,
	[OriginalName("ErrGeoGuessLevelNotOpen")]
	ErrGeoGuessLevelNotOpen = 3700001,
	[OriginalName("ErrGeoGuessLevelPreConditionNotMet")]
	ErrGeoGuessLevelPreConditionNotMet = 3700002,
	[OriginalName("ErrGeoGuessLevelAlreadyFullScore")]
	ErrGeoGuessLevelAlreadyFullScore = 3700003,
	[OriginalName("ErrGeoGuessCoordinateInvalid")]
	ErrGeoGuessCoordinateInvalid = 3700004,
	[OriginalName("ErrGeoGuessHintStageInvalid")]
	ErrGeoGuessHintStageInvalid = 3700005,
	[OriginalName("ErrGeoGuessHintNotUnlocked")]
	ErrGeoGuessHintNotUnlocked = 3700006,
	[OriginalName("ErrGeoGuessHintAlreadyUsed")]
	ErrGeoGuessHintAlreadyUsed = 3700007,
	[OriginalName("ErrGeoGuessPhotoNotCompleted")]
	ErrGeoGuessPhotoNotCompleted = 3700008,
	[OriginalName("ErrGeoGuessRewarded")]
	ErrGeoGuessRewarded = 3700009,
	[OriginalName("ErrGeoGuessRewardFailed")]
	ErrGeoGuessRewardFailed = 3700010,
	[OriginalName("ErrGeoGuessNoRewardToTake")]
	ErrGeoGuessNoRewardToTake = 3700011,
	[OriginalName("ErrGeoGuessConfigInvalid")]
	ErrGeoGuessConfigInvalid = 3700012,
	[OriginalName("ErrGeographLevelNotExist")]
	ErrGeographLevelNotExist = 3700013,
	[OriginalName("ErrGeographLevelNotOpen")]
	ErrGeographLevelNotOpen = 3700014,
	[OriginalName("ErrGeographLevelPreConditionNotMet")]
	ErrGeographLevelPreConditionNotMet = 3700015,
	[OriginalName("ErrGeographLevelAlreadyFullScore")]
	ErrGeographLevelAlreadyFullScore = 3700016,
	[OriginalName("ErrGeographCoordinateInvalid")]
	ErrGeographCoordinateInvalid = 3700017,
	[OriginalName("ErrGeographHintStageInvalid")]
	ErrGeographHintStageInvalid = 3700018,
	[OriginalName("ErrGeographHintNotUnlocked")]
	ErrGeographHintNotUnlocked = 3700019,
	[OriginalName("ErrGeographHintAlreadyUsed")]
	ErrGeographHintAlreadyUsed = 3700020,
	[OriginalName("ErrGeographPhotoNotCompleted")]
	ErrGeographPhotoNotCompleted = 3700021,
	[OriginalName("ErrGeographRewarded")]
	ErrGeographRewarded = 3700022,
	[OriginalName("ErrGeographRewardFailed")]
	ErrGeographRewardFailed = 3700023,
	[OriginalName("ErrGeographNoRewardToTake")]
	ErrGeographNoRewardToTake = 3700024,
	[OriginalName("ErrGeographConfigInvalid")]
	ErrGeographConfigInvalid = 3700025,
	[OriginalName("ErrMainlineRewardActivityInvalid")]
	ErrMainlineRewardActivityInvalid = 3700026,
	[OriginalName("ErrMainlineRewardDataNotFound")]
	ErrMainlineRewardDataNotFound = 3700027,
	[OriginalName("ErrMainlineRewardParamCount")]
	ErrMainlineRewardParamCount = 3700028,
	[OriginalName("ErrMainlineRewardParamRepeated")]
	ErrMainlineRewardParamRepeated = 3700029,
	[OriginalName("ErrMainlineRewardNotInActivity")]
	ErrMainlineRewardNotInActivity = 3700030,
	[OriginalName("ErrMainlineRewardAlreadyTaken")]
	ErrMainlineRewardAlreadyTaken = 3700031,
	[OriginalName("ErrMainlineRewardNotFinished")]
	ErrMainlineRewardNotFinished = 3700032,
	[OriginalName("ErrMainlineRewardDropFailed")]
	ErrMainlineRewardDropFailed = 3700033,
	[OriginalName("ErrGeographRoundOperationInvalid")]
	ErrGeographRoundOperationInvalid = 3700034,
	[OriginalName("ErrGeographRoundOperationIdInvalid")]
	ErrGeographRoundOperationIdInvalid = 3700035,
	[OriginalName("ErrGeographRoundNotFullScore")]
	ErrGeographRoundNotFullScore = 3700036,
	[OriginalName("ErrGeographRoundNotExist")]
	ErrGeographRoundNotExist = 3700037,
	[OriginalName("ErrGeographRoundTraceMismatch")]
	ErrGeographRoundTraceMismatch = 3700038,
	[OriginalName("ErrGeographRoundGuessLimit")]
	ErrGeographRoundGuessLimit = 3700039
}
