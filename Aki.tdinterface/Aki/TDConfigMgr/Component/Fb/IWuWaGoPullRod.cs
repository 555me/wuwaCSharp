using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoPullRod : IWuWaGoEntityBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoPullRod Instance;

	private List<IWuWaGoInteractStateAction> _InteractConfigCache;

	private bool _InteractConfigInited;

	public override EWuWaGoEntityType Type => (EWuWaGoEntityType)Instance.Type;

	public virtual List<IWuWaGoInteractStateAction> InteractConfig
	{
		get
		{
			if (_InteractConfigInited)
			{
				return _InteractConfigCache;
			}
			_InteractConfigInited = true;
			int interactConfigLength = Instance.InteractConfigLength;
			_InteractConfigCache = new List<IWuWaGoInteractStateAction>(interactConfigLength);
			for (int i = 0; i < interactConfigLength; i++)
			{
				_InteractConfigCache.Add(IWuWaGoInteractStateAction.Create(Instance.InteractConfig(i)));
			}
			return _InteractConfigCache;
		}
	}

	public static IWuWaGoPullRod Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoPullRod? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoPullRod
		{
			Instance = instance.Value
		};
	}
}
