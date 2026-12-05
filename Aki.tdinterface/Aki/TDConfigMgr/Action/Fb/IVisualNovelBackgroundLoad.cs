using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelBackgroundLoad : IVisualNovelBackgroundBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelBackgroundLoad Instance;

	public override EVisualNovelBackgroundType Type => (EVisualNovelBackgroundType)Instance.Type;

	public virtual int BackgroundId => Instance.BackgroundId;

	public static IVisualNovelBackgroundLoad Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelBackgroundLoad? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelBackgroundLoad
		{
			Instance = instance.Value
		};
	}
}
