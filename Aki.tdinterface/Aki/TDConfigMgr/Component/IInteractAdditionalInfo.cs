using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractAdditionalInfo
{
	protected Aki.TDConfigMgr.Component.Fb.IInteractAdditionalInfo? FbInstance;

	protected IInteractAdditionalInfo_SetValue? PocoInterface;

	public virtual EInteractAdditionalInfoType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractAdditionalInfoType.FishingPoint;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInteractAdditionalInfo_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractAdditionalInfo 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractAdditionalInfo_SetValue());
	}

	public static IInteractAdditionalInfo Create(Aki.TDConfigMgr.Component.Fb.IInteractAdditionalInfo? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractAdditionalInfo
		{
			FbInstance = instance
		};
	}

	public static IInteractAdditionalInfo CreateFromSetValue(IInteractAdditionalInfo_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractAdditionalInfo
		{
			PocoInterface = value
		};
	}

	public IInteractAdditionalInfo_SetValue ToSetValue()
	{
		return new IInteractAdditionalInfo_SetValue
		{
			Type = Type
		};
	}
}
