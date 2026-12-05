using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcSwingGetUp : INpcLeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.INpcSwingGetUp? FbInstance;

	protected new INpcSwingGetUp_SetValue? PocoInterface;

	public override ENpcLeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcLeisureInteract.SitDown;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override bool? KeepState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepState;
			}
			return PocoInterface?.KeepState;
		}
		set
		{
			GetOrCreatePoco().KeepState = value;
		}
	}

	public virtual int TargetNpcId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetNpcId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetNpcId;
		}
		set
		{
			GetOrCreatePoco().TargetNpcId = value;
		}
	}

	private INpcSwingGetUp_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcSwingGetUp 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcSwingGetUp_SetValue());
	}

	public static INpcSwingGetUp Create(Aki.TDConfigMgr.Action.Fb.INpcSwingGetUp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcSwingGetUp
		{
			FbInstance = instance
		};
	}

	public static INpcSwingGetUp CreateFromSetValue(INpcSwingGetUp_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcSwingGetUp
		{
			PocoInterface = value
		};
	}

	public new INpcSwingGetUp_SetValue ToSetValue()
	{
		return new INpcSwingGetUp_SetValue
		{
			Type = Type,
			KeepState = KeepState,
			TargetNpcId = TargetNpcId
		};
	}
}
