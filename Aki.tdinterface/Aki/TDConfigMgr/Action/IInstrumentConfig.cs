using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInstrumentConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IInstrumentConfig? FbInstance;

	protected IInstrumentConfig_SetValue? PocoInterface;

	private IInstrumentKeyConfigs _KeyConfigsCache;

	private bool _KeyConfigsInited;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual EInstrumentType InstrumentType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InstrumentType;
			}
			if (PocoInterface == null)
			{
				return EInstrumentType.ChineseZither;
			}
			return PocoInterface.InstrumentType;
		}
		set
		{
			GetOrCreatePoco().InstrumentType = value;
		}
	}

	public virtual IInstrumentKeyConfigs KeyConfigs
	{
		get
		{
			if (_KeyConfigsInited)
			{
				return _KeyConfigsCache;
			}
			_KeyConfigsInited = true;
			if (FbInstance != null)
			{
				_KeyConfigsCache = IInstrumentKeyConfigs.Create(FbInstance.KeyConfigs);
			}
			else
			{
				_KeyConfigsCache = PocoInterface?.KeyConfigs;
			}
			return _KeyConfigsCache;
		}
		set
		{
			GetOrCreatePoco().KeyConfigs = value;
			_KeyConfigsInited = false;
		}
	}

	private IInstrumentConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInstrumentConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInstrumentConfig_SetValue());
	}

	public static IInstrumentConfig Create(Aki.TDConfigMgr.Action.Fb.IInstrumentConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInstrumentConfig
		{
			FbInstance = instance
		};
	}

	public static IInstrumentConfig CreateFromSetValue(IInstrumentConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInstrumentConfig
		{
			PocoInterface = value
		};
	}

	public IInstrumentConfig_SetValue ToSetValue()
	{
		return new IInstrumentConfig_SetValue
		{
			Id = Id,
			InstrumentType = InstrumentType,
			KeyConfigs = KeyConfigs
		};
	}
}
