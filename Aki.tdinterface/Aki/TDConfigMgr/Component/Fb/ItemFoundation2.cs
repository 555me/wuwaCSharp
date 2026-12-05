using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ItemFoundation2 : IComponentBase
{
	private IItemFoundation2 Instance;

	private Aki.TDConfigMgr.Component.IItemFoundationType _ConfigCache;

	private bool _ConfigInited;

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

	public virtual Aki.TDConfigMgr.Component.IItemFoundationType Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ComponentReadHelper.ReadItemFoundation2_Config(Instance);
			return _ConfigCache;
		}
	}

	public static ItemFoundation2 Create(IItemFoundation2? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ItemFoundation2
		{
			Instance = instance.Value
		};
	}
}
