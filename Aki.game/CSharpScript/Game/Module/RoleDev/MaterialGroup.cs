using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleDev;

public class MaterialGroup : IMaterialGroup
{
	public int Type { get; set; }

	public List<IItemMaterial> Materials { get; set; }
}
