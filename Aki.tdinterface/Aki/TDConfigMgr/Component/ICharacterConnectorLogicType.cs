using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICharacterConnectorLogicType
{
	protected Aki.TDConfigMgr.Component.Fb.ICharacterConnectorLogicType? FbInstance;

	protected ICharacterConnectorLogicType_SetValue? PocoInterface;

	private IConnectorEffectConfig _EffectConfigCache;

	private bool _EffectConfigInited;

	public virtual ECharacterConnectorLogicType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECharacterConnectorLogicType.Range;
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

	private ICharacterConnectorLogicType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICharacterConnectorLogicType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICharacterConnectorLogicType_SetValue());
	}

	public static ICharacterConnectorLogicType Create(Aki.TDConfigMgr.Component.Fb.ICharacterConnectorLogicType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICharacterConnectorLogicType
		{
			FbInstance = instance
		};
	}

	public static ICharacterConnectorLogicType CreateFromSetValue(ICharacterConnectorLogicType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICharacterConnectorLogicType
		{
			PocoInterface = value
		};
	}

	public ICharacterConnectorLogicType_SetValue ToSetValue()
	{
		return new ICharacterConnectorLogicType_SetValue
		{
			Type = Type,
			EffectConfig = EffectConfig
		};
	}
}
