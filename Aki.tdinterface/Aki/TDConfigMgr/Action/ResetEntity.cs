using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ResetEntity : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ResetEntity? FbInstance;

	protected ResetEntity_SetValue? PocoInterface;

	public virtual IResetEntityConfig ResetEntityConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ResetEntityConfig;
			}
			return PocoInterface?.ResetEntityConfig;
		}
		set
		{
			GetOrCreatePoco().ResetEntityConfig = value;
		}
	}

	private ResetEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ResetEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ResetEntity_SetValue());
	}

	public static ResetEntity Create(Aki.TDConfigMgr.Action.Fb.ResetEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ResetEntity
		{
			FbInstance = instance
		};
	}

	public static ResetEntity CreateFromSetValue(ResetEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ResetEntity
		{
			PocoInterface = value
		};
	}

	public ResetEntity_SetValue ToSetValue()
	{
		return new ResetEntity_SetValue
		{
			ResetEntityConfig = ResetEntityConfig
		};
	}
}
