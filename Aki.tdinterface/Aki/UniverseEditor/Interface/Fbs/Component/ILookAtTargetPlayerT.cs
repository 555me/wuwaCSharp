namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILookAtTargetPlayerT
{
	public ELookAtTargetType Type { get; set; }

	public ILookAtTargetPlayerT()
	{
		Type = ELookAtTargetType.Entity;
	}
}
