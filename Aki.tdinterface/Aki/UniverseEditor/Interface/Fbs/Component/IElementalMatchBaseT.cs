using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IElementalMatchBaseT
{
	public EElementalType Type { get; set; }

	public IElementalMatchBaseT()
	{
		Type = EElementalType.Fire;
	}
}
