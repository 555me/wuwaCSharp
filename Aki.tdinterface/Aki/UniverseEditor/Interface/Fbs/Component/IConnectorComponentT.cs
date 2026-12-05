namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConnectorComponentT
{
	public bool Disabled { get; set; }

	public TConnectorLogicUnion LogicType { get; set; }

	public byte NullMask { get; set; }

	public IConnectorComponentT()
	{
		Disabled = false;
		LogicType = null;
		NullMask = 0;
	}
}
