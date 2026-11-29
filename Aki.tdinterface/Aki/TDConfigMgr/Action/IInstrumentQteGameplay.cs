using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInstrumentQteGameplay : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IInstrumentQteGameplay? FbInstance;

	protected new IInstrumentQteGameplay_SetValue? PocoInterface;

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

	private IInstrumentQteGameplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInstrumentQteGameplay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInstrumentQteGameplay_SetValue());
	}

	public static IInstrumentQteGameplay Create(Aki.TDConfigMgr.Action.Fb.IInstrumentQteGameplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInstrumentQteGameplay
		{
			FbInstance = instance
		};
	}

	public static IInstrumentQteGameplay CreateFromSetValue(IInstrumentQteGameplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInstrumentQteGameplay
		{
			PocoInterface = value
		};
	}

	public new IInstrumentQteGameplay_SetValue ToSetValue()
	{
		return new IInstrumentQteGameplay_SetValue
		{
			Type = Type,
			InstrumentType = InstrumentType,
			Id = Id
		};
	}
}
