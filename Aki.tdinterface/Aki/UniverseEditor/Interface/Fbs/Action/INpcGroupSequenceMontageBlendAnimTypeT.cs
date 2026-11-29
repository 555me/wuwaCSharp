namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcGroupSequenceMontageBlendAnimTypeT
{
	public ENpcGroupSequenceBlendAnimType Type { get; set; }

	public int MontageId { get; set; }

	public INpcGroupSequenceMontageBlendAnimTypeT()
	{
		Type = ENpcGroupSequenceBlendAnimType.AnimSequence;
		MontageId = 0;
	}
}
