using System;
using System.Collections.Generic;

public class BabelTowerDeTermSelectItemInfo : IBabelTowerDeTermSelectItemInfo
{
	public bool IsNecessary { get; set; }

	public List<int> AllDeTerm { get; set; }

	public List<int> DailyDeTerm { get; set; }

	public Action<int> OnChangeSelectDeTerm { get; set; }
}
