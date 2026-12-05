using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOverrideAbpAnimSchemeConfigT
{
	public int EntityId { get; set; }

	public EAbpAnimScheme AnimScheme { get; set; }

	public IOverrideAbpAnimSchemeConfigT()
	{
		EntityId = 0;
		AnimScheme = EAbpAnimScheme.Default;
	}
}
