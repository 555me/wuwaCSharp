using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IProceduralMaterialType
{
	protected Aki.TDConfigMgr.Component.Fb.IProceduralMaterialType? FbInstance;

	protected IProceduralMaterialType_SetValue? PocoInterface;

	public virtual EProceduralMaterialType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EProceduralMaterialType.CustomPrimitiveData;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IProceduralMaterialType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IProceduralMaterialType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IProceduralMaterialType_SetValue());
	}

	public static IProceduralMaterialType Create(Aki.TDConfigMgr.Component.Fb.IProceduralMaterialType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IProceduralMaterialType
		{
			FbInstance = instance
		};
	}

	public static IProceduralMaterialType CreateFromSetValue(IProceduralMaterialType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IProceduralMaterialType
		{
			PocoInterface = value
		};
	}

	public IProceduralMaterialType_SetValue ToSetValue()
	{
		return new IProceduralMaterialType_SetValue
		{
			Type = Type
		};
	}
}
