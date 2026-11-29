using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFireElementalMatchT
{
	public EElementalType Type { get; set; }

	public IFireElementalMatchT()
	{
		Type = EElementalType.Fire;
	}
}
