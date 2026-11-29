using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IConnectorEffectConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IConnectorEffectConfig? FbInstance;

	protected IConnectorEffectConfig_SetValue? PocoInterface;

	public virtual string EffectPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EffectPath;
		}
		set
		{
			GetOrCreatePoco().EffectPath = value;
		}
	}

	public virtual string? StartPoint
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartPoint;
			}
			return PocoInterface?.StartPoint;
		}
		set
		{
			GetOrCreatePoco().StartPoint = value;
		}
	}

	public virtual string? EndPoint
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndPoint;
			}
			return PocoInterface?.EndPoint;
		}
		set
		{
			GetOrCreatePoco().EndPoint = value;
		}
	}

	private IConnectorEffectConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IConnectorEffectConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IConnectorEffectConfig_SetValue());
	}

	public static IConnectorEffectConfig Create(Aki.TDConfigMgr.Component.Fb.IConnectorEffectConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IConnectorEffectConfig
		{
			FbInstance = instance
		};
	}

	public static IConnectorEffectConfig CreateFromSetValue(IConnectorEffectConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IConnectorEffectConfig
		{
			PocoInterface = value
		};
	}

	public IConnectorEffectConfig_SetValue ToSetValue()
	{
		return new IConnectorEffectConfig_SetValue
		{
			EffectPath = EffectPath,
			StartPoint = StartPoint,
			EndPoint = EndPoint
		};
	}
}
