using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelCgBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelCgBase Instance;

	public virtual EVisualNovelCgType Type => (EVisualNovelCgType)Instance.Type;

	public static IVisualNovelCgBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelCgBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelCgBase
		{
			Instance = instance.Value
		};
	}
}
