using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConnectorRangeT
{
	public EConnectorLogicType Type { get; set; }

	public IConnectorEffectConfigT EffectConfig { get; set; }

	public string ActiveState { get; set; }

	public int EnterRange { get; set; }

	public int LeaveRange { get; set; }

	public List<IDynamicEntityMatchT> MatchConditions { get; set; }

	public List<IDynamicEntityMatchT> KeepConditions { get; set; }

	public string ConnectedState { get; set; }

	public string DisconnectedState { get; set; }

	public byte NullMask { get; set; }

	public IConnectorRangeT()
	{
		Type = EConnectorLogicType.Range;
		EffectConfig = null;
		ActiveState = null;
		EnterRange = 0;
		LeaveRange = 0;
		MatchConditions = null;
		KeepConditions = null;
		ConnectedState = null;
		DisconnectedState = null;
		NullMask = 0;
	}
}
