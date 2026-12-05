using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRangeComponentT
{
	public bool Disabled { get; set; }

	public List<ISetRangeActorCollisionResponseToChannelsT> SetRangeActorCollisionResponseToChannels { get; set; }

	public TTriggerShapeUnion Shape { get; set; }

	public int ExtraRange { get; set; }

	public byte NullMask { get; set; }

	public IRangeComponentT()
	{
		Disabled = false;
		SetRangeActorCollisionResponseToChannels = null;
		Shape = null;
		ExtraRange = 0;
		NullMask = 0;
	}
}
