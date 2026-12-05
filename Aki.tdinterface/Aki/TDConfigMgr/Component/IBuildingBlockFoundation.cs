using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBuildingBlockFoundation : IItemFoundationType
{
	protected new Aki.TDConfigMgr.Component.Fb.IBuildingBlockFoundation? FbInstance;

	protected new IBuildingBlockFoundation_SetValue? PocoInterface;

	public override EItemFoundation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EItemFoundation.CategoryMatching;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBuildingBlockFoundation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBuildingBlockFoundation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBuildingBlockFoundation_SetValue());
	}

	public static IBuildingBlockFoundation Create(Aki.TDConfigMgr.Component.Fb.IBuildingBlockFoundation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBuildingBlockFoundation
		{
			FbInstance = instance
		};
	}

	public static IBuildingBlockFoundation CreateFromSetValue(IBuildingBlockFoundation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBuildingBlockFoundation
		{
			PocoInterface = value
		};
	}

	public new IBuildingBlockFoundation_SetValue ToSetValue()
	{
		return new IBuildingBlockFoundation_SetValue
		{
			Type = Type
		};
	}
}
