using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class CurveControlComponent : IComponentBase
{
	private ICurveControlComponent Instance;

	private IChargeSlashControl? _CurveControlConfigCache;

	private bool _CurveControlConfigInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual IChargeSlashControl? CurveControlConfig
	{
		get
		{
			if (_CurveControlConfigInited)
			{
				return _CurveControlConfigCache;
			}
			_CurveControlConfigInited = true;
			_CurveControlConfigCache = IChargeSlashControl.Create(Instance.CurveControlConfig);
			return _CurveControlConfigCache;
		}
	}

	public static CurveControlComponent Create(ICurveControlComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CurveControlComponent
		{
			Instance = instance.Value
		};
	}
}
