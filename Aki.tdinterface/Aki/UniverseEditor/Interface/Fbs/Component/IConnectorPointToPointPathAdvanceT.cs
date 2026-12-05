namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConnectorPointToPointPathAdvanceT
{
	public EConnectorLogicType Type { get; set; }

	public IConnectorEffectConfigT EffectConfig { get; set; }

	public IConnectorPathAdvanceInitiatorT Initiator { get; set; }

	public IConnectorPathAdvanceReceiverT Receiver { get; set; }

	public IConnectorPointToPointPathAdvanceT()
	{
		Type = EConnectorLogicType.Range;
		EffectConfig = null;
		Initiator = null;
		Receiver = null;
	}
}
