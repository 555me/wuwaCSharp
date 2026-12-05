using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPlayerAttributeT
{
	public ETargetType Type { get; set; }

	public EPlayerCheckType Option { get; set; }

	public List<TPlayerAttributeUnion> AttributeTypes { get; set; }

	public IPlayerAttributeT()
	{
		Type = ETargetType.Player;
		Option = EPlayerCheckType.AnyRole;
		AttributeTypes = null;
	}
}
