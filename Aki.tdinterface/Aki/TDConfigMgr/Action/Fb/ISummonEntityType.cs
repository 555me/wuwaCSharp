using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISummonEntityType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISummonEntityType Instance;

	public virtual ESummonEntityType Type => (ESummonEntityType)Instance.Type;

	public static ISummonEntityType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISummonEntityType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISummonEntityType
		{
			Instance = instance.Value
		};
	}
}
