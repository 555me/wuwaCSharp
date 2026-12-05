using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICombineDaNpcModel : INpcModelConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.ICombineDaNpcModel? FbInstance;

	protected new ICombineDaNpcModel_SetValue? PocoInterface;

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

	public virtual List<string>? InitialHiddenAttachTypes
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitialHiddenAttachTypes;
			}
			return PocoInterface?.InitialHiddenAttachTypes;
		}
		set
		{
			GetOrCreatePoco().InitialHiddenAttachTypes = value;
		}
	}

	private ICombineDaNpcModel_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICombineDaNpcModel 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICombineDaNpcModel_SetValue());
	}

	public static ICombineDaNpcModel Create(Aki.TDConfigMgr.Component.Fb.ICombineDaNpcModel? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICombineDaNpcModel
		{
			FbInstance = instance
		};
	}

	public static ICombineDaNpcModel CreateFromSetValue(ICombineDaNpcModel_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICombineDaNpcModel
		{
			PocoInterface = value
		};
	}

	public new ICombineDaNpcModel_SetValue ToSetValue()
	{
		return new ICombineDaNpcModel_SetValue
		{
			Type = Type,
			Da = Da,
			InitialHiddenAttachTypes = InitialHiddenAttachTypes
		};
	}
}
