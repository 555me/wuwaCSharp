using System;
using System.Collections.Generic;

public interface IBabelTowerDeTermSelectItemInfo
{
	bool IsNecessary { get; set; }

	List<int> AllDeTerm { get; set; }

	List<int> DailyDeTerm { get; set; }

	Action<int> OnChangeSelectDeTerm { get; set; }
}
