namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICharacterConnectorLogicTypeT
{
	public ECharacterConnectorLogicType Type { get; set; }

	public IConnectorEffectConfigT EffectConfig { get; set; }

	public ICharacterConnectorLogicTypeT()
	{
		Type = ECharacterConnectorLogicType.Range;
		EffectConfig = null;
	}
}
