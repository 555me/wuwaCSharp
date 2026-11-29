using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelOptionGroupFullScreen : IVisualNovelOptionGroupConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelOptionGroupFullScreen Instance;

	public override EVisualNovelOptionGroupType Type => (EVisualNovelOptionGroupType)Instance.Type;

	public static IVisualNovelOptionGroupFullScreen Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelOptionGroupFullScreen? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelOptionGroupFullScreen
		{
			Instance = instance.Value
		};
	}
}
