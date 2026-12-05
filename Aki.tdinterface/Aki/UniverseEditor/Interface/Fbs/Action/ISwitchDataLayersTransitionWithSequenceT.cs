namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwitchDataLayersTransitionWithSequenceT
{
	public ESwitchDataLayersTransitionType Type { get; set; }

	public string SequencePath { get; set; }

	public string SeqMarkBeforeModifyMat { get; set; }

	public ISwitchDataLayersTransitionWithSequenceT()
	{
		Type = ESwitchDataLayersTransitionType.Sequence;
		SequencePath = null;
		SeqMarkBeforeModifyMat = null;
	}
}
