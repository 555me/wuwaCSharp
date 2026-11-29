using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IImmediateAddBuff : IAddBuffMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IImmediateAddBuff? FbInstance;

	protected new IImmediateAddBuff_SetValue? PocoInterface;

	public override EBuffProducerMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBuffProducerMode.Immediate;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IImmediateAddBuff_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IImmediateAddBuff 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IImmediateAddBuff_SetValue());
	}

	public static IImmediateAddBuff Create(Aki.TDConfigMgr.Component.Fb.IImmediateAddBuff? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IImmediateAddBuff
		{
			FbInstance = instance
		};
	}

	public static IImmediateAddBuff CreateFromSetValue(IImmediateAddBuff_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IImmediateAddBuff
		{
			PocoInterface = value
		};
	}

	public new IImmediateAddBuff_SetValue ToSetValue()
	{
		return new IImmediateAddBuff_SetValue
		{
			Type = Type
		};
	}
}
