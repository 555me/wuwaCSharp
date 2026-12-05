namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConnectorEffectConfigT
{
	public string EffectPath { get; set; }

	public string StartPoint { get; set; }

	public string EndPoint { get; set; }

	public IConnectorEffectConfigT()
	{
		EffectPath = null;
		StartPoint = null;
		EndPoint = null;
	}
}
