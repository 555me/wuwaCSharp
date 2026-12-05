using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicEntityRewardTypeT
{
	public EDynamicEntityRewardType Type { get; set; }

	public IDynamicEntityRewardTypeT()
	{
		Type = EDynamicEntityRewardType.Traffic;
	}
}
