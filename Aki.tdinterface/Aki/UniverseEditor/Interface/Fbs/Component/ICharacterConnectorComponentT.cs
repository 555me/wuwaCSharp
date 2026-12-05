namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICharacterConnectorComponentT
{
	public bool Disabled { get; set; }

	public ICharacterConnectorRangeT LogicType { get; set; }

	public byte NullMask { get; set; }

	public ICharacterConnectorComponentT()
	{
		Disabled = false;
		LogicType = null;
		NullMask = 0;
	}
}
