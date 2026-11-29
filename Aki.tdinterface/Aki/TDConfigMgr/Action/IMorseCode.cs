using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMorseCode : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IMorseCode? FbInstance;

	protected new IMorseCode_SetValue? PocoInterface;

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

	public virtual string MorseCodeId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MorseCodeId;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MorseCodeId;
		}
		set
		{
			GetOrCreatePoco().MorseCodeId = value;
		}
	}

	private IMorseCode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMorseCode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMorseCode_SetValue());
	}

	public static IMorseCode Create(Aki.TDConfigMgr.Action.Fb.IMorseCode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMorseCode
		{
			FbInstance = instance
		};
	}

	public static IMorseCode CreateFromSetValue(IMorseCode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMorseCode
		{
			PocoInterface = value
		};
	}

	public new IMorseCode_SetValue ToSetValue()
	{
		return new IMorseCode_SetValue
		{
			Type = Type,
			MorseCodeId = MorseCodeId
		};
	}
}
