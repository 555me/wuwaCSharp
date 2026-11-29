using System;
using System.Collections.Generic;

public interface IPhantomManagerEditPopInfo
{
	int FetterId { get; set; }

	int Count { get; set; }

	List<IPhantomManagerConfigNewSettingInfo> DataList { get; set; }

	Action? CloseCb { get; set; }
}
