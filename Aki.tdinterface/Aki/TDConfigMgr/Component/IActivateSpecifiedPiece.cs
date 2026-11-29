using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IActivateSpecifiedPiece : IJigsawCompleteCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IActivateSpecifiedPiece? FbInstance;

	protected new IActivateSpecifiedPiece_SetValue? PocoInterface;

	private List<IActivateSpecifiedPieceConfig> _ConfigCache;

	private bool _ConfigInited;

	public override EJigsawCompleteCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EJigsawCompleteCondition.ActivateAllCorrectPiece;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IActivateSpecifiedPieceConfig> Config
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
				List<Aki.TDConfigMgr.Component.Fb.IActivateSpecifiedPieceConfig> config = FbInstance.Config;
				if (config != null)
				{
					_ConfigCache = new List<IActivateSpecifiedPieceConfig>(config.Count);
					for (int i = 0; i < config.Count; i++)
					{
						_ConfigCache.Add(IActivateSpecifiedPieceConfig.Create(config[i]));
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

	private IActivateSpecifiedPiece_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActivateSpecifiedPiece 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActivateSpecifiedPiece_SetValue());
	}

	public static IActivateSpecifiedPiece Create(Aki.TDConfigMgr.Component.Fb.IActivateSpecifiedPiece? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActivateSpecifiedPiece
		{
			FbInstance = instance
		};
	}

	public static IActivateSpecifiedPiece CreateFromSetValue(IActivateSpecifiedPiece_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActivateSpecifiedPiece
		{
			PocoInterface = value
		};
	}

	public new IActivateSpecifiedPiece_SetValue ToSetValue()
	{
		return new IActivateSpecifiedPiece_SetValue
		{
			Type = Type,
			Config = Config
		};
	}
}
