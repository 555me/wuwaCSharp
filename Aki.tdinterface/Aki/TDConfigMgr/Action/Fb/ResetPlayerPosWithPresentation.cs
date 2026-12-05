using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ResetPlayerPosWithPresentation : ActionParams
{
	private IResetPlayerPosWithPresentation Instance;

	private IResetPresentationFailure? _PresentationCache;

	private bool _PresentationInited;

	private Aki.TDConfigMgr.Action.IResetPosType _ResetPosConfigCache;

	private bool _ResetPosConfigInited;

	public virtual IResetPresentationFailure Presentation
	{
		get
		{
			if (_PresentationInited)
			{
				return _PresentationCache;
			}
			_PresentationInited = true;
			_PresentationCache = IResetPresentationFailure.Create(Instance.Presentation);
			return _PresentationCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IResetPosType ResetPosConfig
	{
		get
		{
			if (_ResetPosConfigInited)
			{
				return _ResetPosConfigCache;
			}
			_ResetPosConfigInited = true;
			_ResetPosConfigCache = ActionReadHelper.ReadResetPlayerPosWithPresentation_ResetPosConfig(Instance);
			return _ResetPosConfigCache;
		}
	}

	public virtual bool? NeedWaitResetPos
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.NeedWaitResetPos;
		}
	}

	public static ResetPlayerPosWithPresentation Create(IResetPlayerPosWithPresentation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ResetPlayerPosWithPresentation
		{
			Instance = instance.Value
		};
	}
}
