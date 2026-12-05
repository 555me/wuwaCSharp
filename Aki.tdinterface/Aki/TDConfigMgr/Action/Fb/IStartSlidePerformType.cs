using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IStartSlidePerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IStartSlidePerformType Instance;

	public virtual ESlidePerformType Type => (ESlidePerformType)Instance.Type;

	public static IStartSlidePerformType Create(Aki.UniverseEditor.Interface.Fbs.Action.IStartSlidePerformType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStartSlidePerformType
		{
			Instance = instance.Value
		};
	}
}
