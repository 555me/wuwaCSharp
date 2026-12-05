using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICharacterLookAtEmptyData : ICharacterLookAtData
{
	protected new Aki.TDConfigMgr.Action.Fb.ICharacterLookAtEmptyData? FbInstance;

	protected new ICharacterLookAtEmptyData_SetValue? PocoInterface;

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

	private ICharacterLookAtEmptyData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICharacterLookAtEmptyData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICharacterLookAtEmptyData_SetValue());
	}

	public static ICharacterLookAtEmptyData Create(Aki.TDConfigMgr.Action.Fb.ICharacterLookAtEmptyData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICharacterLookAtEmptyData
		{
			FbInstance = instance
		};
	}

	public static ICharacterLookAtEmptyData CreateFromSetValue(ICharacterLookAtEmptyData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICharacterLookAtEmptyData
		{
			PocoInterface = value
		};
	}

	public new ICharacterLookAtEmptyData_SetValue ToSetValue()
	{
		return new ICharacterLookAtEmptyData_SetValue
		{
			Type = Type
		};
	}
}
