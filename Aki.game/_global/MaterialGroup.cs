using System.Collections.Generic;

public class MaterialGroup : IMaterialGroup
{
	public int Type { get; set; }

	public List<IItemMaterial> Materials { get; set; }
}
