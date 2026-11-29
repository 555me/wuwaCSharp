using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SplineComponent : IComponentBase
{
	private ISplineComponent Instance;

	private Aki.TDConfigMgr.Component.ISplineType _OptionCache;

	private bool _OptionInited;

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

	public virtual Aki.TDConfigMgr.Component.ISplineType Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = ComponentReadHelper.ReadSplineComponent_Option(Instance);
			return _OptionCache;
		}
	}

	public static SplineComponent Create(ISplineComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SplineComponent
		{
			Instance = instance.Value
		};
	}
}
