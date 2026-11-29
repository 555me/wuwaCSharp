using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonitorComponentT
{
	public bool Disabled { get; set; }

	public IConeTriggerShapeT Range { get; set; }

	public string AttachPoint { get; set; }

	public List<string> AvailableStates { get; set; }

	public string StateAfterTriggered { get; set; }

	public string StateAfterLeaved { get; set; }

	public byte NullMask { get; set; }

	public IMonitorComponentT()
	{
		Disabled = false;
		Range = null;
		AttachPoint = null;
		AvailableStates = null;
		StateAfterTriggered = null;
		StateAfterLeaved = null;
		NullMask = 0;
	}
}
