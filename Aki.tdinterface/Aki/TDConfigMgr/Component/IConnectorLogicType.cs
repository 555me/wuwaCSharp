using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IConnectorLogicType
{
	protected Aki.TDConfigMgr.Component.Fb.IConnectorLogicType? FbInstance;

	protected IConnectorLogicType_SetValue? PocoInterface;

	private IConnectorEffectConfig _EffectConfigCache;

	private bool _EffectConfigInited;

	public virtual EConnectorLogicType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EConnectorLogicType.Range;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IConnectorEffectConfig EffectConfig
	{
		get
		{
			if (_EffectConfigInited)
			{
				return _EffectConfigCache;
			}
			_EffectConfigInited = true;
			if (FbInstance != null)
			{
				_EffectConfigCache = IConnectorEffectConfig.Create(FbInstance.EffectConfig);
			}
			else
			{
				_EffectConfigCache = PocoInterface?.EffectConfig;
			}
			return _EffectConfigCache;
		}
		set
		{
			GetOrCreatePoco().EffectConfig = value;
			_EffectConfigInited = false;
		}
	}

	private IConnectorLogicType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IConnectorLogicType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IConnectorLogicType_SetValue());
	}

	public static IConnectorLogicType Create(Aki.TDConfigMgr.Component.Fb.IConnectorLogicType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IConnectorLogicType
		{
			FbInstance = instance
		};
	}

	public static IConnectorLogicType CreateFromSetValue(IConnectorLogicType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IConnectorLogicType
		{
			PocoInterface = value
		};
	}

	public IConnectorLogicType_SetValue ToSetValue()
	{
		return new IConnectorLogicType_SetValue
		{
			Type = Type,
			EffectConfig = EffectConfig
		};
	}
}
