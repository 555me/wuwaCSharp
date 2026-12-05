using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFixedFill : IFillType
{
	protected new Aki.TDConfigMgr.Component.Fb.IFixedFill? FbInstance;

	protected new IFixedFill_SetValue? PocoInterface;

	private IPieceIndex _CentreCache;

	private bool _CentreInited;

	private IJigsawConfig _ConfigCache;

	private bool _ConfigInited;

	public override EFillType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFillType.Fixed;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int? ModelId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ModelId;
			}
			return PocoInterface?.ModelId;
		}
		set
		{
			GetOrCreatePoco().ModelId = value;
		}
	}

	public virtual IPieceIndex Centre
	{
		get
		{
			if (_CentreInited)
			{
				return _CentreCache;
			}
			_CentreInited = true;
			if (FbInstance != null)
			{
				_CentreCache = IPieceIndex.Create(FbInstance.Centre);
			}
			else
			{
				_CentreCache = PocoInterface?.Centre;
			}
			return _CentreCache;
		}
		set
		{
			GetOrCreatePoco().Centre = value;
			_CentreInited = false;
		}
	}

	public virtual IJigsawConfig Config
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
				_ConfigCache = IJigsawConfig.Create(FbInstance.Config);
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

	private IFixedFill_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFixedFill 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFixedFill_SetValue());
	}

	public static IFixedFill Create(Aki.TDConfigMgr.Component.Fb.IFixedFill? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFixedFill
		{
			FbInstance = instance
		};
	}

	public static IFixedFill CreateFromSetValue(IFixedFill_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFixedFill
		{
			PocoInterface = value
		};
	}

	public new IFixedFill_SetValue ToSetValue()
	{
		return new IFixedFill_SetValue
		{
			Type = Type,
			ModelId = ModelId,
			Centre = Centre,
			Config = Config
		};
	}
}
