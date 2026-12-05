using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICharacterLookAtPlayerData : ICharacterLookAtData
{
	protected new Aki.TDConfigMgr.Action.Fb.ICharacterLookAtPlayerData? FbInstance;

	protected new ICharacterLookAtPlayerData_SetValue? PocoInterface;

	public override ECharacterLookAt Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECharacterLookAt.Empty;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICharacterLookAtPlayerData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICharacterLookAtPlayerData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICharacterLookAtPlayerData_SetValue());
	}

	public static ICharacterLookAtPlayerData Create(Aki.TDConfigMgr.Action.Fb.ICharacterLookAtPlayerData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICharacterLookAtPlayerData
		{
			FbInstance = instance
		};
	}

	public static ICharacterLookAtPlayerData CreateFromSetValue(ICharacterLookAtPlayerData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICharacterLookAtPlayerData
		{
			PocoInterface = value
		};
	}

	public new ICharacterLookAtPlayerData_SetValue ToSetValue()
	{
		return new ICharacterLookAtPlayerData_SetValue
		{
			Type = Type
		};
	}
}
