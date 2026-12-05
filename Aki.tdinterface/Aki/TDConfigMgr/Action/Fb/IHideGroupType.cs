using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHideGroupType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHideGroupType Instance;

	public virtual EHideType Type => (EHideType)Instance.Type;

	public static IHideGroupType Create(Aki.UniverseEditor.Interface.Fbs.Action.IHideGroupType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHideGroupType
		{
			Instance = instance.Value
		};
	}
}
