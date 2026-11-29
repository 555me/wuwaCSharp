using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcSpecialMarkBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcSpecialMarkBase Instance;

	public virtual ESpecialNpcMarkType Type => (ESpecialNpcMarkType)Instance.Type;

	public static INpcSpecialMarkBase Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcSpecialMarkBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcSpecialMarkBase
		{
			Instance = instance.Value
		};
	}
}
