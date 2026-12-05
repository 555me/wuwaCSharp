namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFoxReversePushT
{
	public ELeisureInteract Type { get; set; }

	public int SplineEntityId { get; set; }

	public int SeqEntityId { get; set; }

	public string SliderTag { get; set; }

	public float Radius { get; set; }

	public IFoxReversePushT()
	{
		Type = ELeisureInteract.CustomSkill;
		SplineEntityId = 0;
		SeqEntityId = 0;
		SliderTag = null;
		Radius = 0f;
	}
}
