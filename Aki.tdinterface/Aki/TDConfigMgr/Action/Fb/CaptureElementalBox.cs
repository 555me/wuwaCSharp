using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class CaptureElementalBox : ActionParams
{
	private ICaptureElementalBox Instance;

	private Aki.TDConfigMgr.Action.IControlElementalBoxTypeBase _CtrlConfigCache;

	private bool _CtrlConfigInited;

	private Aki.TDConfigMgr.Action.IElementalBoxTargetPosTypeBase _TargetPosConfigCache;

	private bool _TargetPosConfigInited;

	public virtual Aki.TDConfigMgr.Action.IControlElementalBoxTypeBase CtrlConfig
	{
		get
		{
			if (_CtrlConfigInited)
			{
				return _CtrlConfigCache;
			}
			_CtrlConfigInited = true;
			_CtrlConfigCache = ActionReadHelper.ReadCaptureElementalBox_CtrlConfig(Instance);
			return _CtrlConfigCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IElementalBoxTargetPosTypeBase TargetPosConfig
	{
		get
		{
			if (_TargetPosConfigInited)
			{
				return _TargetPosConfigCache;
			}
			_TargetPosConfigInited = true;
			_TargetPosConfigCache = ActionReadHelper.ReadCaptureElementalBox_TargetPosConfig(Instance);
			return _TargetPosConfigCache;
		}
	}

	public virtual float MoveSpeed => Instance.MoveSpeed;

	public static CaptureElementalBox Create(ICaptureElementalBox? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CaptureElementalBox
		{
			Instance = instance.Value
		};
	}
}
