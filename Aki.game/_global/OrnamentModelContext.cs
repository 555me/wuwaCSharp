using System.Collections.Generic;

public class OrnamentModelContext : IOrnamentModelContext
{
	public int ModelId { get; set; }

	public bool HideInUi { get; set; }

	public List<long> OrnamentUiBuff { get; set; }

	public List<string> EquipTags { get; set; }
}
