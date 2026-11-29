using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFishingPointAdditionalInfo : IInteractAdditionalInfo
{
	protected new Aki.TDConfigMgr.Component.Fb.IFishingPointAdditionalInfo? FbInstance;

	protected new IFishingPointAdditionalInfo_SetValue? PocoInterface;

	public override EInteractAdditionalInfoType Type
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

	private IFishingPointAdditionalInfo_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFishingPointAdditionalInfo 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFishingPointAdditionalInfo_SetValue());
	}

	public static IFishingPointAdditionalInfo Create(Aki.TDConfigMgr.Component.Fb.IFishingPointAdditionalInfo? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFishingPointAdditionalInfo
		{
			FbInstance = instance
		};
	}

	public static IFishingPointAdditionalInfo CreateFromSetValue(IFishingPointAdditionalInfo_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFishingPointAdditionalInfo
		{
			PocoInterface = value
		};
	}

	public new IFishingPointAdditionalInfo_SetValue ToSetValue()
	{
		return new IFishingPointAdditionalInfo_SetValue
		{
			Type = Type
		};
	}
}
