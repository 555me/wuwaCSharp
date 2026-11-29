using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISlopeSlidePerformStart : IStartSlidePerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISlopeSlidePerformStart Instance;

	public override ESlidePerformType Type => (ESlidePerformType)Instance.Type;

	public virtual string SlopeSlidePerformDaPath => Instance.SlopeSlidePerformDaPath;

	public static ISlopeSlidePerformStart Create(Aki.UniverseEditor.Interface.Fbs.Action.ISlopeSlidePerformStart? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISlopeSlidePerformStart
		{
			Instance = instance.Value
		};
	}
}
