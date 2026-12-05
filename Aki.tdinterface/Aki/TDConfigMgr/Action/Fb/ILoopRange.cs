using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILoopRange
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILoopRange Instance;

	public virtual string LeftMark => Instance.LeftMark;

	public virtual string RightMark => Instance.RightMark;

	public static ILoopRange Create(Aki.UniverseEditor.Interface.Fbs.Action.ILoopRange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILoopRange
		{
			Instance = instance.Value
		};
	}
}
