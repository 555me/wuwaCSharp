using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICharacterConnectorRangeT
{
	public ECharacterConnectorLogicType Type { get; set; }

	public IConnectorEffectConfigT EffectConfig { get; set; }

	public int EnterRange { get; set; }

	public int LeaveRange { get; set; }

	public List<int> TagConditions { get; set; }

	public List<IDynamicEntityMatchT> MatchConditions { get; set; }

	public List<IDynamicEntityMatchT> KeepConditions { get; set; }

	public byte NullMask { get; set; }

	public ICharacterConnectorRangeT()
	{
		Type = ECharacterConnectorLogicType.Range;
		EffectConfig = null;
		EnterRange = 0;
		LeaveRange = 0;
		TagConditions = null;
		MatchConditions = null;
		KeepConditions = null;
		NullMask = 0;
	}
}
