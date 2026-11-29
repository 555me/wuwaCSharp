using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractEntityPartPrefabBind : IInteractEntityPartBindBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractEntityPartPrefabBind Instance;

	private List<IInteractEntityPartPrefabOptionPoint> _OptionPointsCache;

	private bool _OptionPointsInited;

	public override EInteractEntityPartBindType Type => (EInteractEntityPartBindType)Instance.Type;

	public virtual List<IInteractEntityPartPrefabOptionPoint> OptionPoints
	{
		get
		{
			if (_OptionPointsInited)
			{
				return _OptionPointsCache;
			}
			_OptionPointsInited = true;
			int optionPointsLength = Instance.OptionPointsLength;
			_OptionPointsCache = new List<IInteractEntityPartPrefabOptionPoint>(optionPointsLength);
			for (int i = 0; i < optionPointsLength; i++)
			{
				_OptionPointsCache.Add(IInteractEntityPartPrefabOptionPoint.Create(Instance.OptionPoints(i)));
			}
			return _OptionPointsCache;
		}
	}

	public static IInteractEntityPartPrefabBind Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractEntityPartPrefabBind? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractEntityPartPrefabBind
		{
			Instance = instance.Value
		};
	}
}
