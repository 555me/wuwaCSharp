using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRandomInteract
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRandomInteract Instance;

	private List<IRandomInteractOption> _OptionsCache;

	private bool _OptionsInited;

	public virtual int RandomCount => Instance.RandomCount;

	public virtual List<IRandomInteractOption> Options
	{
		get
		{
			if (_OptionsInited)
			{
				return _OptionsCache;
			}
			_OptionsInited = true;
			int optionsLength = Instance.OptionsLength;
			_OptionsCache = new List<IRandomInteractOption>(optionsLength);
			for (int i = 0; i < optionsLength; i++)
			{
				_OptionsCache.Add(IRandomInteractOption.Create(Instance.Options(i)));
			}
			return _OptionsCache;
		}
	}

	public static IRandomInteract Create(Aki.UniverseEditor.Interface.Fbs.Component.IRandomInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRandomInteract
		{
			Instance = instance.Value
		};
	}
}
