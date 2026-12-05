using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleDev;

public interface IMaterialGroup
{
	int Type { get; set; }

	List<IItemMaterial> Materials { get; set; }
}
