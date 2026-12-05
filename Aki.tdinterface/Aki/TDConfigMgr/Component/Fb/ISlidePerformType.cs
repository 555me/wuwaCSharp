using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISlidePerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISlidePerformType Instance;

	public virtual ESlidePerformType Type => (ESlidePerformType)Instance.Type;

	public static ISlidePerformType Create(Aki.UniverseEditor.Interface.Fbs.Component.ISlidePerformType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISlidePerformType
		{
			Instance = instance.Value
		};
	}
}
