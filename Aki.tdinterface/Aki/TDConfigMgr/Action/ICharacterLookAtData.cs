using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICharacterLookAtData
{
	protected Aki.TDConfigMgr.Action.Fb.ICharacterLookAtData? FbInstance;

	protected ICharacterLookAtData_SetValue? PocoInterface;

	public virtual ECharacterLookAt Type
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

	private ICharacterLookAtData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICharacterLookAtData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICharacterLookAtData_SetValue());
	}

	public static ICharacterLookAtData Create(Aki.TDConfigMgr.Action.Fb.ICharacterLookAtData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICharacterLookAtData
		{
			FbInstance = instance
		};
	}

	public static ICharacterLookAtData CreateFromSetValue(ICharacterLookAtData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICharacterLookAtData
		{
			PocoInterface = value
		};
	}

	public ICharacterLookAtData_SetValue ToSetValue()
	{
		return new ICharacterLookAtData_SetValue
		{
			Type = Type
		};
	}
}
