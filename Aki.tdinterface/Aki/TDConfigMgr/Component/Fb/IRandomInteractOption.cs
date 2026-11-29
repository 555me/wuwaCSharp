using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRandomInteractOption
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRandomInteractOption Instance;

	private IInteractOption? _OptionCache;

	private bool _OptionInited;

	public virtual int Weight => Instance.Weight;

	public virtual IInteractOption Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = IInteractOption.Create(Instance.Option);
			return _OptionCache;
		}
	}

	public static IRandomInteractOption Create(Aki.UniverseEditor.Interface.Fbs.Component.IRandomInteractOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRandomInteractOption
		{
			Instance = instance.Value
		};
	}
}
