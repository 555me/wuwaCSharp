using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class BuffProducerComponent : IComponentBase
{
	private IBuffProducerComponent Instance;

	private Aki.TDConfigMgr.Component.IAddBuffMode _AddBuffModeCache;

	private bool _AddBuffModeInited;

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

	public virtual Aki.TDConfigMgr.Component.IAddBuffMode AddBuffMode
	{
		get
		{
			if (_AddBuffModeInited)
			{
				return _AddBuffModeCache;
			}
			_AddBuffModeInited = true;
			_AddBuffModeCache = ComponentReadHelper.ReadBuffProducerComponent_AddBuffMode(Instance);
			return _AddBuffModeCache;
		}
	}

	public virtual long BuffId => Instance.BuffId;

	public static BuffProducerComponent Create(IBuffProducerComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new BuffProducerComponent
		{
			Instance = instance.Value
		};
	}
}
