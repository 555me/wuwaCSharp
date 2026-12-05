using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IActiveRenjuPiece : IJigsawCompleteCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IActiveRenjuPiece? FbInstance;

	protected new IActiveRenjuPiece_SetValue? PocoInterface;

	private List<IRenjuConfig> _RenjuConfigCache;

	private bool _RenjuConfigInited;

	private List<IJigsawItemMatchedConfig>? _ExitMatchedConfigCache;

	private bool _ExitMatchedConfigInited;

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

	public virtual List<IRenjuConfig> RenjuConfig
	{
		get
		{
			if (_RenjuConfigInited)
			{
				return _RenjuConfigCache;
			}
			_RenjuConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IRenjuConfig> renjuConfig = FbInstance.RenjuConfig;
				if (renjuConfig != null)
				{
					_RenjuConfigCache = new List<IRenjuConfig>(renjuConfig.Count);
					for (int i = 0; i < renjuConfig.Count; i++)
					{
						_RenjuConfigCache.Add(IRenjuConfig.Create(renjuConfig[i]));
					}
				}
			}
			else
			{
				_RenjuConfigCache = PocoInterface?.RenjuConfig;
			}
			return _RenjuConfigCache;
		}
		set
		{
			GetOrCreatePoco().RenjuConfig = value;
			_RenjuConfigInited = false;
		}
	}

	public virtual List<IJigsawItemMatchedConfig>? ExitMatchedConfig
	{
		get
		{
			if (_ExitMatchedConfigInited)
			{
				return _ExitMatchedConfigCache;
			}
			_ExitMatchedConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IJigsawItemMatchedConfig> exitMatchedConfig = FbInstance.ExitMatchedConfig;
				if (exitMatchedConfig != null)
				{
					_ExitMatchedConfigCache = new List<IJigsawItemMatchedConfig>(exitMatchedConfig.Count);
					for (int i = 0; i < exitMatchedConfig.Count; i++)
					{
						_ExitMatchedConfigCache.Add(IJigsawItemMatchedConfig.Create(exitMatchedConfig[i]));
					}
				}
			}
			else
			{
				_ExitMatchedConfigCache = PocoInterface?.ExitMatchedConfig;
			}
			return _ExitMatchedConfigCache;
		}
		set
		{
			GetOrCreatePoco().ExitMatchedConfig = value;
			_ExitMatchedConfigInited = false;
		}
	}

	private IActiveRenjuPiece_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActiveRenjuPiece 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActiveRenjuPiece_SetValue());
	}

	public static IActiveRenjuPiece Create(Aki.TDConfigMgr.Component.Fb.IActiveRenjuPiece? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActiveRenjuPiece
		{
			FbInstance = instance
		};
	}

	public static IActiveRenjuPiece CreateFromSetValue(IActiveRenjuPiece_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActiveRenjuPiece
		{
			PocoInterface = value
		};
	}

	public new IActiveRenjuPiece_SetValue ToSetValue()
	{
		return new IActiveRenjuPiece_SetValue
		{
			Type = Type,
			RenjuConfig = RenjuConfig,
			ExitMatchedConfig = ExitMatchedConfig
		};
	}
}
