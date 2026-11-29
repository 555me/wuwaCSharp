using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILifePointColorBoard
{
	protected Aki.TDConfigMgr.Action.Fb.ILifePointColorBoard? FbInstance;

	protected ILifePointColorBoard_SetValue? PocoInterface;

	private List<IColorPiece> _ConfigCache;

	private bool _ConfigInited;

	public virtual List<IColorPiece> Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IColorPiece> config = FbInstance.Config;
				if (config != null)
				{
					_ConfigCache = new List<IColorPiece>(config.Count);
					for (int i = 0; i < config.Count; i++)
					{
						_ConfigCache.Add(IColorPiece.Create(config[i]));
					}
				}
			}
			else
			{
				_ConfigCache = PocoInterface?.Config;
			}
			return _ConfigCache;
		}
		set
		{
			GetOrCreatePoco().Config = value;
			_ConfigInited = false;
		}
	}

	public virtual List<EPieceColorType> Colors
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Colors;
			}
			return PocoInterface?.Colors;
		}
		set
		{
			GetOrCreatePoco().Colors = value;
		}
	}

	public virtual EPieceColorType TargetColor
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetColor;
			}
			if (PocoInterface == null)
			{
				return EPieceColorType.White;
			}
			return PocoInterface.TargetColor;
		}
		set
		{
			GetOrCreatePoco().TargetColor = value;
		}
	}

	private ILifePointColorBoard_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILifePointColorBoard 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILifePointColorBoard_SetValue());
	}

	public static ILifePointColorBoard Create(Aki.TDConfigMgr.Action.Fb.ILifePointColorBoard? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILifePointColorBoard
		{
			FbInstance = instance
		};
	}

	public static ILifePointColorBoard CreateFromSetValue(ILifePointColorBoard_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILifePointColorBoard
		{
			PocoInterface = value
		};
	}

	public ILifePointColorBoard_SetValue ToSetValue()
	{
		return new ILifePointColorBoard_SetValue
		{
			Config = Config,
			Colors = Colors,
			TargetColor = TargetColor
		};
	}
}
