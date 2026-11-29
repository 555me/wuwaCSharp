using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ModifyActorMaterialParamBySplineProgress : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ModifyActorMaterialParamBySplineProgress? FbInstance;

	protected ModifyActorMaterialParamBySplineProgress_SetValue? PocoInterface;

	public virtual IModifyActorMaterialParamBySplineProgressConfig Config
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Config;
			}
			return PocoInterface?.Config;
		}
		set
		{
			GetOrCreatePoco().Config = value;
		}
	}

	private ModifyActorMaterialParamBySplineProgress_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ModifyActorMaterialParamBySplineProgress 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ModifyActorMaterialParamBySplineProgress_SetValue());
	}

	public static ModifyActorMaterialParamBySplineProgress Create(Aki.TDConfigMgr.Action.Fb.ModifyActorMaterialParamBySplineProgress? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ModifyActorMaterialParamBySplineProgress
		{
			FbInstance = instance
		};
	}

	public static ModifyActorMaterialParamBySplineProgress CreateFromSetValue(ModifyActorMaterialParamBySplineProgress_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ModifyActorMaterialParamBySplineProgress
		{
			PocoInterface = value
		};
	}

	public ModifyActorMaterialParamBySplineProgress_SetValue ToSetValue()
	{
		return new ModifyActorMaterialParamBySplineProgress_SetValue
		{
			Config = Config
		};
	}
}
