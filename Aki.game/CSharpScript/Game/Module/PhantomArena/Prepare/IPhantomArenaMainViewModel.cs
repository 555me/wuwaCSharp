using System;

namespace CSharpScript.Game.Module.PhantomArena.Prepare;

public interface IPhantomArenaMainViewModel : IPhantomArenaTabViewModelBase
{
	int SelectedCardRoleId { get; set; }

	int TextureCardRoleId { get; set; }

	Action<int, bool> ChangeRoleTexture { get; set; }

	Action<bool> ShowRoleTexture { get; set; }

	Action<bool> HideRoleTexture { get; set; }

	Action PlayRoleTextureShowAnim { get; set; }

	Action RefreshRoleTexture { get; set; }

	Action<string> SetViewTitle { get; set; }

	Action<string> SetViewIcon { get; set; }

	Action<int> SetViewHelpId { get; set; }

	Action<bool> SetViewHelpBtnActive { get; set; }

	void Init(int challengeId);

	void SetGetSwitchItemFunc(Func<PhantomArenaMainViewSwitchItem> getSwitchItemFunc);
}
