using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMeshAnimalModel : IAnimalModelConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IMeshAnimalModel? FbInstance;

	protected new IMeshAnimalModel_SetValue? PocoInterface;

	public override EAnimalModelType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAnimalModelType.Mesh;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string Mesh
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mesh;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Mesh;
		}
		set
		{
			GetOrCreatePoco().Mesh = value;
		}
	}

	private IMeshAnimalModel_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMeshAnimalModel 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMeshAnimalModel_SetValue());
	}

	public static IMeshAnimalModel Create(Aki.TDConfigMgr.Component.Fb.IMeshAnimalModel? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMeshAnimalModel
		{
			FbInstance = instance
		};
	}

	public static IMeshAnimalModel CreateFromSetValue(IMeshAnimalModel_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMeshAnimalModel
		{
			PocoInterface = value
		};
	}

	public new IMeshAnimalModel_SetValue ToSetValue()
	{
		return new IMeshAnimalModel_SetValue
		{
			Type = Type,
			Mesh = Mesh
		};
	}
}
