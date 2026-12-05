namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcGenerateTypeBaseT
{
	public EPasserbyNpcGenerateType Type { get; set; }

	public IPasserbyNpcGenerateTypeBaseT()
	{
		Type = EPasserbyNpcGenerateType.RandomStand;
	}
}
