namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILookAtTargetBaseT
{
	public ELookAtTargetType Type { get; set; }

	public ILookAtTargetBaseT()
	{
		Type = ELookAtTargetType.Entity;
	}
}
