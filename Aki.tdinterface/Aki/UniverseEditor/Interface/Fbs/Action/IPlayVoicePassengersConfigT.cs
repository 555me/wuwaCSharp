using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayVoicePassengersConfigT
{
	public List<int> Passengers { get; set; }

	public bool MatchNone { get; set; }

	public byte NullMask { get; set; }

	public IPlayVoicePassengersConfigT()
	{
		Passengers = null;
		MatchNone = false;
		NullMask = 0;
	}
}
