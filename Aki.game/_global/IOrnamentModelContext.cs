using System.Collections.Generic;

public interface IOrnamentModelContext
{
	int ModelId { get; set; }

	bool HideInUi { get; set; }

	List<long> OrnamentUiBuff { get; set; }

	List<string> EquipTags { get; set; }
}
