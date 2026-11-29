using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILifePointColorBoard
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILifePointColorBoard Instance;

	private List<IColorPiece> _ConfigCache;

	private bool _ConfigInited;

	private List<EPieceColorType> _ColorsCache;

	private bool _ColorsInited;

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

	public virtual List<EPieceColorType> Colors
	{
		get
		{
			if (_ColorsInited)
			{
				return _ColorsCache;
			}
			_ColorsInited = true;
			int colorsLength = Instance.ColorsLength;
			_ColorsCache = new List<EPieceColorType>(colorsLength);
			for (int i = 0; i < colorsLength; i++)
			{
				_ColorsCache.Add((EPieceColorType)Instance.Colors(i));
			}
			return _ColorsCache;
		}
	}

	public virtual EPieceColorType TargetColor => (EPieceColorType)Instance.TargetColor;

	public static ILifePointColorBoard Create(Aki.UniverseEditor.Interface.Fbs.Action.ILifePointColorBoard? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILifePointColorBoard
		{
			Instance = instance.Value
		};
	}
}
