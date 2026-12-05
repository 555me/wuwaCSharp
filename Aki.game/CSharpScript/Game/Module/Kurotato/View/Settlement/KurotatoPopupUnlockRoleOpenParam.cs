using System.Collections.Generic;

namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

public class KurotatoPopupUnlockRoleOpenParam : IKurotatoPopupUnlockRoleOpenParam
{
	public List<int> RoleIds { get; set; } = new List<int>();

	public int Index { get; set; }
}
