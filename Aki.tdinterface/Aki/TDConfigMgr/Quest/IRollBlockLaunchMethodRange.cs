using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRollBlockLaunchMethodRange : IRollBlockStartupMethodBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRollBlockLaunchMethodRange? FbInstance;

	protected new IRollBlockLaunchMethodRange_SetValue? PocoInterface;

	public override ERollBlockLaunchMethod Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERollBlockLaunchMethod.Interact;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TargetId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetId;
		}
		set
		{
			GetOrCreatePoco().TargetId = value;
		}
	}

	private IRollBlockLaunchMethodRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRollBlockLaunchMethodRange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRollBlockLaunchMethodRange_SetValue());
	}

	public static IRollBlockLaunchMethodRange Create(Aki.TDConfigMgr.Quest.Fb.IRollBlockLaunchMethodRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRollBlockLaunchMethodRange
		{
			FbInstance = instance
		};
	}

	public static IRollBlockLaunchMethodRange CreateFromSetValue(IRollBlockLaunchMethodRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRollBlockLaunchMethodRange
		{
			PocoInterface = value
		};
	}

	public new IRollBlockLaunchMethodRange_SetValue ToSetValue()
	{
		return new IRollBlockLaunchMethodRange_SetValue
		{
			Type = Type,
			TargetId = TargetId
		};
	}
}
