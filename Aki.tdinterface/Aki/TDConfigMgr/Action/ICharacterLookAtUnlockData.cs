using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICharacterLookAtUnlockData : ICharacterLookAtData
{
	protected new Aki.TDConfigMgr.Action.Fb.ICharacterLookAtUnlockData? FbInstance;

	protected new ICharacterLookAtUnlockData_SetValue? PocoInterface;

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

	private ICharacterLookAtUnlockData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICharacterLookAtUnlockData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICharacterLookAtUnlockData_SetValue());
	}

	public static ICharacterLookAtUnlockData Create(Aki.TDConfigMgr.Action.Fb.ICharacterLookAtUnlockData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICharacterLookAtUnlockData
		{
			FbInstance = instance
		};
	}

	public static ICharacterLookAtUnlockData CreateFromSetValue(ICharacterLookAtUnlockData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICharacterLookAtUnlockData
		{
			PocoInterface = value
		};
	}

	public new ICharacterLookAtUnlockData_SetValue ToSetValue()
	{
		return new ICharacterLookAtUnlockData_SetValue
		{
			Type = Type
		};
	}
}
