namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConnectorLogicTypeT
{
	public EConnectorLogicType Type { get; set; }

	public IConnectorEffectConfigT EffectConfig { get; set; }

	public IConnectorLogicTypeT()
	{
		Type = EConnectorLogicType.Range;
		EffectConfig = null;
	}
}
