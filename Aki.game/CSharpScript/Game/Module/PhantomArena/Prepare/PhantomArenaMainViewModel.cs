using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

namespace CSharpScript.Game.Module.PhantomArena.Prepare;

public class PhantomArenaMainViewModel : IPhantomArenaDeckOverviewTabViewModel, IPhantomArenaTabViewModelBase, IPhantomArenaDeckBuilderTabViewModel, IPhantomArenaRoleSelectTabViewModel, IPhantomArenaChallengeDetailTabViewModel, IPhantomArenaMainViewModel
{
	private int ChallengeId;

	public int ActivityId;

	private PhantomBattleChallengeInfo? ChallengeInfo;

	private DeckInfo? CurEditDeck;

	private Action? OverrideCloseFunc;

	private Func<PhantomArenaMainViewSwitchItem?>? GetSwitchItemFunc;

	private DeckRecordInfo? CurEditDeckRecordInfo;

	public Dictionary<int, int> QuicklyBuildDeckUseTimes { get; set; } = new Dictionary<int, int>();

	public int LastQuicklyBuildId { get; set; }

	public int SelectedCardRoleId { get; set; }

	public int TextureCardRoleId { get; set; }

	public bool RoleTextureActive { get; set; }

	public DeckInfo? RecommendDeck { get; set; }

	public List<DeckInfo> EditableDeckList { get; set; } = new List<DeckInfo>();

	public int UsedDeckIndex { get; set; }

	public int SelectedDeckIndex { get; set; }

	public bool CanShowRewardInRoleSelectTabView { get; set; }

	public bool CanShowSelectBtnInRoleSelectTabView { get; set; }

	public bool CanShowSelectBtnInDeckOverviewTabView { get; set; }

	public int NpcId { get; set; }

	public int NpcDeckConfigId { get; set; }

	public List<int> CardRoleList { get; set; } = new List<int>();

	public bool RoleSelectedConfirmFlag { get; set; }

	public bool DeckSelectedConfirmFlag { get; set; }

	public Action<int, bool> ChangeRoleTexture { get; set; }

	public Action<bool> ShowRoleTexture { get; set; }

	public Action<bool> HideRoleTexture { get; set; }

	public Action PlayRoleTextureShowAnim { get; set; }

	public Action RefreshRoleTexture { get; set; }

	public Action<string> SetViewTitle { get; set; }

	public Action<string> SetViewIcon { get; set; }

	public Action<int> SetViewHelpId { get; set; }

	public Action<bool> SetViewHelpBtnActive { get; set; }

	public void Init(int challengeId)
	{
		PhantomArenaModel instance = PhantomArenaModel.Instance;
		ChallengeId = challengeId;
		if (challengeId > 0)
		{
			ChallengeInfo = instance.GetChallengeData(challengeId);
			CanShowSelectBtnInRoleSelectTabView = true;
			CanShowRewardInRoleSelectTabView = false;
			CanShowSelectBtnInDeckOverviewTabView = true;
		}
		else
		{
			CanShowSelectBtnInRoleSelectTabView = false;
			CanShowRewardInRoleSelectTabView = true;
			CanShowSelectBtnInDeckOverviewTabView = false;
		}
		int lastUsedCardRoleId = instance.GetLastUsedCardRoleId(ActivityId);
		CardRoleList = instance.GetCardRoleList(ActivityId);
		SelectedCardRoleId = lastUsedCardRoleId;
		TextureCardRoleId = lastUsedCardRoleId;
		int lastUsedCardDeckServerId = instance.GetLastUsedCardDeckServerId(ActivityId);
		UsedDeckIndex = ((lastUsedCardDeckServerId >= 0) ? lastUsedCardDeckServerId : (-1));
		SelectedDeckIndex = UsedDeckIndex;
		UpdateEditableDeckList();
	}

	public void SetOverrideCloseFunc(Action func)
	{
		OverrideCloseFunc = func;
	}

	public void ResetOverrideCloseFunc()
	{
		OverrideCloseFunc = null;
	}

	public Action? GetOverrideCloseFunc()
	{
		return OverrideCloseFunc;
	}

	public void SetGetSwitchItemFunc(Func<PhantomArenaMainViewSwitchItem?> getSwitchItemFunc)
	{
		GetSwitchItemFunc = getSwitchItemFunc;
	}

	public PhantomArenaMainViewSwitchItem? GetSwitchItem()
	{
		return GetSwitchItemFunc?.Invoke();
	}

	public int GetChallengeId()
	{
		return ChallengeId;
	}

	public PhantomBattleChallengeInfo? GetChallengeInfo()
	{
		return ChallengeInfo;
	}

	public DeckInfo? GetUsedDeck()
	{
		if (UsedDeckIndex < 0)
		{
			return null;
		}
		return PhantomArenaModel.Instance.GetDeckByDeckId(UsedDeckIndex, ActivityId);
	}

	public void UpdateEditableDeckList()
	{
		EditableDeckList = PhantomArenaModel.Instance.CreateEditableDeckListFromProtocolData(ActivityId);
		int count = EditableDeckList.Count;
		int maxDeckCount = PhantomArenaModel.Instance.GetPhantomArenaActivityData(ActivityId).GetMaxDeckCount();
		if (EditableDeckList.Count < maxDeckCount)
		{
			EditableDeckList.Add(CreateEmptyTempDeck());
		}
		SelectedDeckIndex = MathUtils.Instance.Clamp(SelectedDeckIndex, 0, EditableDeckList.Count - 1);
		if (UsedDeckIndex >= count)
		{
			UsedDeckIndex = -1;
		}
	}

	public DeckInfo? GetCurEditDeck()
	{
		return CurEditDeck;
	}

	public List<DeckInfo> GetEditableDeckList()
	{
		return EditableDeckList;
	}

	public DeckInfo CreateEmptyTempDeck()
	{
		return PhantomArenaModel.Instance.CreateEmptyTempDeckInfo(ActivityId);
	}

	public DeckInfo CreateTempDeckFromDeck(DeckInfo srcDeck)
	{
		return srcDeck.DeepCopy();
	}

	public void StartEditDeck(DeckInfo deck)
	{
		CurEditDeck = deck;
		CurEditDeckRecordInfo = CurEditDeck?.Record();
	}

	public void EndEditDeck()
	{
		CurEditDeck = null;
		CurEditDeckRecordInfo = null;
		QuicklyBuildDeckUseTimes.Clear();
		LastQuicklyBuildId = 0;
	}

	public void RecordDeck(DeckInfo deck)
	{
		CurEditDeckRecordInfo = CurEditDeck?.Record();
	}

	public bool CheckCurEditDeckHasChange()
	{
		if (CurEditDeckRecordInfo == null || CurEditDeck == null)
		{
			return false;
		}
		return CurEditDeck.CheckDeckDifferent(CurEditDeckRecordInfo);
	}

	public void RecordQuicklyBuildClick(int quicklyBuildId)
	{
		if (QuicklyBuildDeckUseTimes.TryGetValue(quicklyBuildId, out var value))
		{
			QuicklyBuildDeckUseTimes[quicklyBuildId] = value + 1;
		}
		else
		{
			QuicklyBuildDeckUseTimes[quicklyBuildId] = 1;
		}
		LastQuicklyBuildId = quicklyBuildId;
	}

	public void ReportDeckDelete(DeckInfo deckInfo)
	{
		PhantomArenaReportDeckUpdateContext context = new PhantomArenaReportDeckUpdateContext
		{
			ActivityId = ActivityId,
			DeckInfo = deckInfo,
			Operation = EPhantomArenaReportDeckOperation.Delete,
			QuicklyBuildDeckUseTimes = QuicklyBuildDeckUseTimes,
			LastQuicklyBuildId = LastQuicklyBuildId
		};
		PhantomArenaController.Instance.ReportDeckUpdate(context);
	}

	public void ReportDeckCreate(DeckInfo deckInfo)
	{
		PhantomArenaReportDeckUpdateContext context = new PhantomArenaReportDeckUpdateContext
		{
			ActivityId = ActivityId,
			DeckInfo = deckInfo,
			Operation = EPhantomArenaReportDeckOperation.Create,
			QuicklyBuildDeckUseTimes = QuicklyBuildDeckUseTimes,
			LastQuicklyBuildId = LastQuicklyBuildId
		};
		PhantomArenaController.Instance.ReportDeckUpdate(context);
	}

	public void ReportDeckCover(DeckInfo deckInfo)
	{
		PhantomArenaReportDeckUpdateContext context = new PhantomArenaReportDeckUpdateContext
		{
			ActivityId = ActivityId,
			DeckInfo = deckInfo,
			Operation = EPhantomArenaReportDeckOperation.Cover,
			QuicklyBuildDeckUseTimes = QuicklyBuildDeckUseTimes,
			LastQuicklyBuildId = LastQuicklyBuildId
		};
		PhantomArenaController.Instance.ReportDeckUpdate(context);
	}
}
