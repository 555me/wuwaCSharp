using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelOptionGroupNormal : IVisualNovelOptionGroupConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelOptionGroupNormal Instance;

	public override EVisualNovelOptionGroupType Type => (EVisualNovelOptionGroupType)Instance.Type;

	public static IVisualNovelOptionGroupNormal Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelOptionGroupNormal? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelOptionGroupNormal
		{
			Instance = instance.Value
		};
	}
}
