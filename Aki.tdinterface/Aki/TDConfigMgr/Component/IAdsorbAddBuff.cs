using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAdsorbAddBuff : IAddBuffMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IAdsorbAddBuff? FbInstance;

	protected new IAdsorbAddBuff_SetValue? PocoInterface;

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

	public virtual int Speed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Speed;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Speed;
		}
		set
		{
			GetOrCreatePoco().Speed = value;
		}
	}

	private IAdsorbAddBuff_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAdsorbAddBuff 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAdsorbAddBuff_SetValue());
	}

	public static IAdsorbAddBuff Create(Aki.TDConfigMgr.Component.Fb.IAdsorbAddBuff? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAdsorbAddBuff
		{
			FbInstance = instance
		};
	}

	public static IAdsorbAddBuff CreateFromSetValue(IAdsorbAddBuff_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAdsorbAddBuff
		{
			PocoInterface = value
		};
	}

	public new IAdsorbAddBuff_SetValue ToSetValue()
	{
		return new IAdsorbAddBuff_SetValue
		{
			Type = Type,
			Speed = Speed
		};
	}
}
