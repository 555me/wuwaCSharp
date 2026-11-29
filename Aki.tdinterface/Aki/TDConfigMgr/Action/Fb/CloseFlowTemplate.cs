using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class CloseFlowTemplate : ActionParams
{
	private ICloseFlowTemplate Instance;

	private IEndState? _EndStateCache;

	private bool _EndStateInited;

	public virtual bool IsResetPosition => Instance.IsResetPosition;

	public virtual IEndState? EndState
	{
		get
		{
			if (_EndStateInited)
			{
				return _EndStateCache;
			}
			_EndStateInited = true;
			_EndStateCache = IEndState.Create(Instance.EndState);
			return _EndStateCache;
		}
	}

	public virtual bool? ExitFilmAspectRatio
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ExitFilmAspectRatio;
		}
	}

	public static CloseFlowTemplate Create(ICloseFlowTemplate? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CloseFlowTemplate
		{
			Instance = instance.Value
		};
	}
}
