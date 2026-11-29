using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractEntityPartModelBind : IInteractEntityPartBindBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractEntityPartModelBind Instance;

	private List<IInteractEntityPartModelOptionPoint> _OptionPointsCache;

	private bool _OptionPointsInited;

	public override EInteractEntityPartBindType Type => (EInteractEntityPartBindType)Instance.Type;

	public virtual List<IInteractEntityPartModelOptionPoint> OptionPoints
	{
		get
		{
			if (_OptionPointsInited)
			{
				return _OptionPointsCache;
			}
			_OptionPointsInited = true;
			int optionPointsLength = Instance.OptionPointsLength;
			_OptionPointsCache = new List<IInteractEntityPartModelOptionPoint>(optionPointsLength);
			for (int i = 0; i < optionPointsLength; i++)
			{
				_OptionPointsCache.Add(IInteractEntityPartModelOptionPoint.Create(Instance.OptionPoints(i)));
			}
			return _OptionPointsCache;
		}
	}

	public static IInteractEntityPartModelBind Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractEntityPartModelBind? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractEntityPartModelBind
		{
			Instance = instance.Value
		};
	}
}
