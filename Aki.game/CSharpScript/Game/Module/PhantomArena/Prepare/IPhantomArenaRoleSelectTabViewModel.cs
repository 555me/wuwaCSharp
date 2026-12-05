using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Prepare;

public interface IPhantomArenaRoleSelectTabViewModel : IPhantomArenaTabViewModelBase
{
	int SelectedCardRoleId { get; set; }

	int TextureCardRoleId { get; set; }

	bool RoleTextureActive { get; set; }

	List<int> CardRoleList { get; set; }

	bool CanShowRewardInRoleSelectTabView { get; set; }

	bool CanShowSelectBtnInRoleSelectTabView { get; set; }

	bool RoleSelectedConfirmFlag { get; set; }

	Action<int, bool> ChangeRoleTexture { get; set; }

	Action<bool> ShowRoleTexture { get; set; }

	Action PlayRoleTextureShowAnim { get; set; }

	Action RefreshRoleTexture { get; set; }

	Action<string> SetViewTitle { get; set; }

	Action<string> SetViewIcon { get; set; }

	Action<int> SetViewHelpId { get; set; }

	Action<bool> SetViewHelpBtnActive { get; set; }
}
