using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMeshNpcModel : INpcModelConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IMeshNpcModel? FbInstance;

	protected new IMeshNpcModel_SetValue? PocoInterface;

	public override ENpcModelType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcModelType.Mesh;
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

	private IMeshNpcModel_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMeshNpcModel 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMeshNpcModel_SetValue());
	}

	public static IMeshNpcModel Create(Aki.TDConfigMgr.Component.Fb.IMeshNpcModel? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMeshNpcModel
		{
			FbInstance = instance
		};
	}

	public static IMeshNpcModel CreateFromSetValue(IMeshNpcModel_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMeshNpcModel
		{
			PocoInterface = value
		};
	}

	public new IMeshNpcModel_SetValue ToSetValue()
	{
		return new IMeshNpcModel_SetValue
		{
			Type = Type,
			Mesh = Mesh
		};
	}
}
