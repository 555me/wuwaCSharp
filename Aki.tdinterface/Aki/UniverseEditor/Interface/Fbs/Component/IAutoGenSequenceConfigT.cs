using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAutoGenSequenceConfigT
{
	public string SequencePath { get; set; }

	public IPlayLevelSequenceT SequenceConfig { get; set; }

	public int Count { get; set; }

	public IAutoGenSequenceConfigT()
	{
		SequencePath = null;
		SequenceConfig = null;
		Count = 0;
	}
}
