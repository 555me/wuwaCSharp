using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetGlobalTimeScale : ITimeScaleType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetGlobalTimeScale Instance;

	private Aki.TDConfigMgr.Action.ISetGlobalTimeScaleType _ConfigCache;

	private bool _ConfigInited;

	public override ETimeScaleType Type => (ETimeScaleType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.ISetGlobalTimeScaleType Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadISetGlobalTimeScale_Config(Instance);
			return _ConfigCache;
		}
	}

	public static ISetGlobalTimeScale Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetGlobalTimeScale? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetGlobalTimeScale
		{
			Instance = instance.Value
		};
	}
}
