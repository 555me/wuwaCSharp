using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SlideRailEnd : ActionParams
{
	private ISlideRailEnd Instance;

	private Aki.TDConfigMgr.Action.ISlideRailEndType _EndTargetCache;

	private bool _EndTargetInited;

	public virtual Aki.TDConfigMgr.Action.ISlideRailEndType EndTarget
	{
		get
		{
			if (_EndTargetInited)
			{
				return _EndTargetCache;
			}
			_EndTargetInited = true;
			_EndTargetCache = ActionReadHelper.ReadSlideRailEnd_EndTarget(Instance);
			return _EndTargetCache;
		}
	}

	public static SlideRailEnd Create(ISlideRailEnd? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SlideRailEnd
		{
			Instance = instance.Value
		};
	}
}
