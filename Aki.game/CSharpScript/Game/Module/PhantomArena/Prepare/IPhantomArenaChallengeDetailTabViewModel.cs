using System;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

namespace CSharpScript.Game.Module.PhantomArena.Prepare;

public interface IPhantomArenaChallengeDetailTabViewModel : IPhantomArenaTabViewModelBase
{
	int NpcId { get; set; }

	int NpcDeckConfigId { get; set; }

	int SelectedCardRoleId { get; set; }

	int TextureCardRoleId { get; set; }

	bool RoleTextureActive { get; set; }

	bool RoleSelectedConfirmFlag { get; set; }

	bool DeckSelectedConfirmFlag { get; set; }

	int UsedDeckIndex { get; set; }

	int SelectedDeckIndex { get; set; }

	DeckInfo? RecommendDeck { get; set; }

	Action<int, bool> ChangeRoleTexture { get; set; }

	Action<bool> ShowRoleTexture { get; set; }

	Action<bool> HideRoleTexture { get; set; }

	Action RefreshRoleTexture { get; set; }

	Action<string> SetViewTitle { get; set; }

	Action<string> SetViewIcon { get; set; }

	Action<int> SetViewHelpId { get; set; }

	Action<bool> SetViewHelpBtnActive { get; set; }

	DeckInfo? GetUsedDeck();

	int GetChallengeId();
}
