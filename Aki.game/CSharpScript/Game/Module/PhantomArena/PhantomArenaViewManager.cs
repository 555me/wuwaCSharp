using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Prepare;
using CSharpScript.Game.Module.PhantomArena.Prepare.ChallengeDetail;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;
using CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;
using CSharpScript.Game.Module.PhantomArena.Prepare.RoleSelect;

namespace CSharpScript.Game.Module.PhantomArena;

public static class PhantomArenaViewManager
{
	[StaticVariableRuleIgnore]
	public static IReadOnlyDictionary<EPhantomArenaChildViewName, (Func<PhantomArenaChildViewBase>, string)> phantomArenaChildViewCreateInfo = new Dictionary<EPhantomArenaChildViewName, (Func<PhantomArenaChildViewBase>, string)>
	{
		{
			EPhantomArenaChildViewName.PhantomArenaRoleSelectTabView,
			(() => new PhantomArenaRoleSelectTabView(), "UiItem_OutsideSelectRole")
		},
		{
			EPhantomArenaChildViewName.PhantomArenaChallengeDetailTabView,
			(() => new PhantomArenaChallengeDetailTabView(), "UiItem_OutsideBattleDetail")
		},
		{
			EPhantomArenaChildViewName.PhantomArenaChallengeDetailTabViewNew,
			(() => new PhantomArenaChallengeDetailTabViewNew(), "UiItem_OutsideBattleDetailNew")
		},
		{
			EPhantomArenaChildViewName.PhantomArenaDeckOverviewTabView,
			(() => new PhantomArenaDeckOverviewTabView(), "UiItem_DeckManagement")
		},
		{
			EPhantomArenaChildViewName.PhantomArenaDeckBuilderTabView,
			(() => new PhantomArenaDeckBuilderTabView(), "UiItem_CardManagement")
		},
		{
			EPhantomArenaChildViewName.PhantomArenaNewDeckBuilderTabView,
			(() => new PhantomArenaNewDeckBuilderTabView(), "UiItem_CardManagementNew")
		},
		{
			EPhantomArenaChildViewName.PhantomArenaEntranceRepeatTabView,
			(() => new PhantomArenaEntranceRepeatTabView(), "UiItem_SoundRemnantArenaRepeat")
		},
		{
			EPhantomArenaChildViewName.PhantomArenaEntranceGymTabView,
			(() => new PhantomArenaEntranceGymTabView(), "UiItem_SoundRemnantArenaLevel")
		}
	};

	[StaticVariableRuleIgnore]
	public static Dictionary<EPhantomArenaChildViewName, bool> roleStateInPhantomArenaMainViewTabView = new Dictionary<EPhantomArenaChildViewName, bool>
	{
		{
			EPhantomArenaChildViewName.PhantomArenaRoleSelectTabView,
			true
		},
		{
			EPhantomArenaChildViewName.PhantomArenaChallengeDetailTabView,
			true
		},
		{
			EPhantomArenaChildViewName.PhantomArenaDeckOverviewTabView,
			false
		},
		{
			EPhantomArenaChildViewName.PhantomArenaDeckBuilderTabView,
			false
		}
	};
}
