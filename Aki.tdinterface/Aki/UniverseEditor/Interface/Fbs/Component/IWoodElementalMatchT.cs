using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWoodElementalMatchT
{
	public EElementalType Type { get; set; }

	public IWoodElementalMatchT()
	{
		Type = EElementalType.Fire;
	}
}
