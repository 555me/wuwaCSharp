using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IPhotographCondition
{
	protected Aki.TDConfigMgr.Quest.Fb.IPhotographCondition? FbInstance;

	protected IPhotographCondition_SetValue? PocoInterface;

	public virtual string TidTip
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidTip;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidTip;
		}
		set
		{
			GetOrCreatePoco().TidTip = value;
		}
	}

	public virtual IPhotographTarget Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	public virtual List<IPhotographSubTarget>? SubTargets
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SubTargets;
			}
			return PocoInterface?.SubTargets;
		}
		set
		{
			GetOrCreatePoco().SubTargets = value;
		}
	}

	public virtual string? EdTidTip
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidTip;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidTip = value;
		}
	}

	private IPhotographCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhotographCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhotographCondition_SetValue());
	}

	public static IPhotographCondition Create(Aki.TDConfigMgr.Quest.Fb.IPhotographCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhotographCondition
		{
			FbInstance = instance
		};
	}

	public static IPhotographCondition CreateFromSetValue(IPhotographCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhotographCondition
		{
			PocoInterface = value
		};
	}

	public IPhotographCondition_SetValue ToSetValue()
	{
		return new IPhotographCondition_SetValue
		{
			TidTip = TidTip,
			Target = Target,
			SubTargets = SubTargets,
			EdTidTip = EdTidTip
		};
	}
}
