using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGroupFinishSilence : IGroupFinishConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGroupFinishSilence Instance;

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

	public static IGroupFinishSilence Create(Aki.UniverseEditor.Interface.Fbs.Component.IGroupFinishSilence? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGroupFinishSilence
		{
			Instance = instance.Value
		};
	}
}
