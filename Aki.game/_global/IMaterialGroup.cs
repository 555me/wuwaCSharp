using System.Collections.Generic;

public interface IMaterialGroup
{
	int Type { get; set; }

	List<IItemMaterial> Materials { get; set; }
}
