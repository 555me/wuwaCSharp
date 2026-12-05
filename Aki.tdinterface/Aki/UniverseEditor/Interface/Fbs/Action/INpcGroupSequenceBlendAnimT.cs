namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcGroupSequenceBlendAnimT
{
	public int Target { get; set; }

	public INpcGroupSequenceMontageBlendAnimTypeT BlendType { get; set; }

	public INpcGroupSequenceBlendAnimT()
	{
		Target = 0;
		BlendType = null;
	}
}
