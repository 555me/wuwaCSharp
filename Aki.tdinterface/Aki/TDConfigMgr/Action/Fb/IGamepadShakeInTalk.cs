using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGamepadShakeInTalk
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGamepadShakeInTalk Instance;

	private IGamepadShakeOptions? _OptionsCache;

	private bool _OptionsInited;

	public virtual float DelayTime => Instance.DelayTime;

	public virtual IGamepadShakeOptions Options
	{
		get
		{
			if (_OptionsInited)
			{
				return _OptionsCache;
			}
			_OptionsInited = true;
			_OptionsCache = IGamepadShakeOptions.Create(Instance.Options);
			return _OptionsCache;
		}
	}

	public static IGamepadShakeInTalk Create(Aki.UniverseEditor.Interface.Fbs.Action.IGamepadShakeInTalk? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGamepadShakeInTalk
		{
			Instance = instance.Value
		};
	}
}
