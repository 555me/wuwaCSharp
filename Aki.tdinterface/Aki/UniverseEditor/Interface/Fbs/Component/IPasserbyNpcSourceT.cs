namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcSourceT
{
	public EPasserbyNpcSource Type { get; set; }

	public IPasserbyNpcSourceT()
	{
		Type = EPasserbyNpcSource.Template;
	}
}
