using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISignalDevice2 : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISignalDevice2 Instance;

	private List<IColorPiece> _ConfigCache;

	private bool _ConfigInited;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual List<IColorPiece> Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			int configLength = Instance.ConfigLength;
			_ConfigCache = new List<IColorPiece>(configLength);
			for (int i = 0; i < configLength; i++)
			{
				_ConfigCache.Add(IColorPiece.Create(Instance.Config(i)));
			}
			return _ConfigCache;
		}
	}

	public static ISignalDevice2 Create(Aki.UniverseEditor.Interface.Fbs.Action.ISignalDevice2? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISignalDevice2
		{
			Instance = instance.Value
		};
	}
}
