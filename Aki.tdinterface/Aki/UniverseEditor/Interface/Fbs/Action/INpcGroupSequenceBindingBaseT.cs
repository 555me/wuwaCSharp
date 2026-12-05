namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcGroupSequenceBindingBaseT
{
	public ENpcGroupSequenceBindingType Type { get; set; }

	public INpcGroupSequenceBindingBaseT()
	{
		Type = ENpcGroupSequenceBindingType.StaticEntity;
	}
}
