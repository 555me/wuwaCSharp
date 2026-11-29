using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICollisionChannelConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICollisionChannelConfig Instance;

	private IOverrideCollisionChannel? _OverrideCollisionChannelCache;

	private bool _OverrideCollisionChannelInited;

	public virtual IOverrideCollisionChannel? OverrideCollisionChannel
	{
		get
		{
			if (_OverrideCollisionChannelInited)
			{
				return _OverrideCollisionChannelCache;
			}
			_OverrideCollisionChannelInited = true;
			_OverrideCollisionChannelCache = IOverrideCollisionChannel.Create(Instance.OverrideCollisionChannel);
			return _OverrideCollisionChannelCache;
		}
	}

	public static ICollisionChannelConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ICollisionChannelConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICollisionChannelConfig
		{
			Instance = instance.Value
		};
	}
}
