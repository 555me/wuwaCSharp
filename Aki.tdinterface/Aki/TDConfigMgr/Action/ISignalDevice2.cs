using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISignalDevice2 : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.ISignalDevice2? FbInstance;

	protected new ISignalDevice2_SetValue? PocoInterface;

	private List<IColorPiece> _ConfigCache;

	private bool _ConfigInited;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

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

	private ISignalDevice2_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISignalDevice2 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISignalDevice2_SetValue());
	}

	public static ISignalDevice2 Create(Aki.TDConfigMgr.Action.Fb.ISignalDevice2? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISignalDevice2
		{
			FbInstance = instance
		};
	}

	public static ISignalDevice2 CreateFromSetValue(ISignalDevice2_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISignalDevice2
		{
			PocoInterface = value
		};
	}

	public new ISignalDevice2_SetValue ToSetValue()
	{
		return new ISignalDevice2_SetValue
		{
			Type = Type,
			Config = Config
		};
	}
}
