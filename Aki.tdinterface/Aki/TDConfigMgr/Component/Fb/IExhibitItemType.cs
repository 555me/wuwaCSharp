using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExhibitItemType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExhibitItemType Instance;

	public virtual EExhibitItemType Type => (EExhibitItemType)Instance.Type;

	public static IExhibitItemType Create(Aki.UniverseEditor.Interface.Fbs.Component.IExhibitItemType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExhibitItemType
		{
			Instance = instance.Value
		};
	}
}
