using System;
using System.Collections.Generic;

public class PhantomManagerEditPopInfo : IPhantomManagerEditPopInfo
{
	public int FetterId { get; set; }

	public int Count { get; set; }

	public List<IPhantomManagerConfigNewSettingInfo> DataList { get; set; } = new List<IPhantomManagerConfigNewSettingInfo>();

	public Action? CloseCb { get; set; }
}
