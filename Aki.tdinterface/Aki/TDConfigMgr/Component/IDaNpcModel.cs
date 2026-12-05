using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDaNpcModel : INpcModelConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IDaNpcModel? FbInstance;

	protected new IDaNpcModel_SetValue? PocoInterface;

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

	public virtual string Da
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Da;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Da;
		}
		set
		{
			GetOrCreatePoco().Da = value;
		}
	}

	private IDaNpcModel_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDaNpcModel 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDaNpcModel_SetValue());
	}

	public static IDaNpcModel Create(Aki.TDConfigMgr.Component.Fb.IDaNpcModel? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDaNpcModel
		{
			FbInstance = instance
		};
	}

	public static IDaNpcModel CreateFromSetValue(IDaNpcModel_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDaNpcModel
		{
			PocoInterface = value
		};
	}

	public new IDaNpcModel_SetValue ToSetValue()
	{
		return new IDaNpcModel_SetValue
		{
			Type = Type,
			Da = Da
		};
	}
}
