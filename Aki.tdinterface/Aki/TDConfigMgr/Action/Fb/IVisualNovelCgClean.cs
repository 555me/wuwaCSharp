using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelCgClean : IVisualNovelCgBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelCgClean Instance;

	public override EVisualNovelCgType Type => (EVisualNovelCgType)Instance.Type;

	public static IVisualNovelCgClean Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelCgClean? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelCgClean
		{
			Instance = instance.Value
		};
	}
}
