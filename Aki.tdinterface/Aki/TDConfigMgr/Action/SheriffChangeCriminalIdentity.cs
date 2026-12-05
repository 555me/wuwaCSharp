using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SheriffChangeCriminalIdentity : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SheriffChangeCriminalIdentity? FbInstance;

	protected SheriffChangeCriminalIdentity_SetValue? PocoInterface;

	public virtual int CriminalId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CriminalId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CriminalId;
		}
		set
		{
			GetOrCreatePoco().CriminalId = value;
		}
	}

	public virtual int IdentityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IdentityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.IdentityId;
		}
		set
		{
			GetOrCreatePoco().IdentityId = value;
		}
	}

	private SheriffChangeCriminalIdentity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SheriffChangeCriminalIdentity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SheriffChangeCriminalIdentity_SetValue());
	}

	public static SheriffChangeCriminalIdentity Create(Aki.TDConfigMgr.Action.Fb.SheriffChangeCriminalIdentity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SheriffChangeCriminalIdentity
		{
			FbInstance = instance
		};
	}

	public static SheriffChangeCriminalIdentity CreateFromSetValue(SheriffChangeCriminalIdentity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SheriffChangeCriminalIdentity
		{
			PocoInterface = value
		};
	}

	public SheriffChangeCriminalIdentity_SetValue ToSetValue()
	{
		return new SheriffChangeCriminalIdentity_SetValue
		{
			CriminalId = CriminalId,
			IdentityId = IdentityId
		};
	}
}
