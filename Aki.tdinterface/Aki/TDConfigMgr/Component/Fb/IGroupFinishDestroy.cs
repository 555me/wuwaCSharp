using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGroupFinishDestroy : IGroupFinishConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGroupFinishDestroy Instance;

	private IEntityState? _SwitchSpecifiedStatusCache;

	private bool _SwitchSpecifiedStatusInited;

	public override EGroupFinishConfig Type => (EGroupFinishConfig)Instance.Type;

	public virtual IEntityState? SwitchSpecifiedStatus
	{
		get
		{
			if (_SwitchSpecifiedStatusInited)
			{
				return _SwitchSpecifiedStatusCache;
			}
			_SwitchSpecifiedStatusInited = true;
			_SwitchSpecifiedStatusCache = IEntityState.Create(Instance.SwitchSpecifiedStatus);
			return _SwitchSpecifiedStatusCache;
		}
	}

	public static IGroupFinishDestroy Create(Aki.UniverseEditor.Interface.Fbs.Component.IGroupFinishDestroy? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGroupFinishDestroy
		{
			Instance = instance.Value
		};
	}
}
