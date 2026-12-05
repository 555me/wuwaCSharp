using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeScheduleComponentT
{
	public bool Disabled { get; set; }

	public List<ITimeScheduleConfigT> TimeScheduleConfigs { get; set; }

	public byte NullMask { get; set; }

	public ITimeScheduleComponentT()
	{
		Disabled = false;
		TimeScheduleConfigs = null;
		NullMask = 0;
	}
}
