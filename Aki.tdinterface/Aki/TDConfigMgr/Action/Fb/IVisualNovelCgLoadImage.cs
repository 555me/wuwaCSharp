using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelCgLoadImage : IVisualNovelCgBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelCgLoadImage Instance;

	public override EVisualNovelCgType Type => (EVisualNovelCgType)Instance.Type;

	public virtual int ImageId => Instance.ImageId;

	public static IVisualNovelCgLoadImage Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelCgLoadImage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelCgLoadImage
		{
			Instance = instance.Value
		};
	}
}
