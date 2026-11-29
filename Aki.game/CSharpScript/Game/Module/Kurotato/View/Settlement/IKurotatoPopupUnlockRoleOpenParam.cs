using System.Collections.Generic;

namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

public interface IKurotatoPopupUnlockRoleOpenParam
{
	List<int> RoleIds { get; set; }

	int Index { get; set; }
}
