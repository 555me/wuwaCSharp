using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelBackgroundClean : IVisualNovelBackgroundBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelBackgroundClean Instance;

	public override EVisualNovelBackgroundType Type => (EVisualNovelBackgroundType)Instance.Type;

	public static IVisualNovelBackgroundClean Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelBackgroundClean? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelBackgroundClean
		{
			Instance = instance.Value
		};
	}
}
