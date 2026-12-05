using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelDate
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelDate Instance;

	public virtual int Month => Instance.Month;

	public virtual int Day => Instance.Day;

	public static IVisualNovelDate Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelDate? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelDate
		{
			Instance = instance.Value
		};
	}
}
