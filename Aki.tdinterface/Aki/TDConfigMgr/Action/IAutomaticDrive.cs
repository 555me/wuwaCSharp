using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAutomaticDrive
{
	protected Aki.TDConfigMgr.Action.Fb.IAutomaticDrive? FbInstance;

	protected IAutomaticDrive_SetValue? PocoInterface;

	public virtual float StandbyTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StandbyTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.StandbyTime;
		}
		set
		{
			GetOrCreatePoco().StandbyTime = value;
		}
	}

	private IAutomaticDrive_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAutomaticDrive 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAutomaticDrive_SetValue());
	}

	public static IAutomaticDrive Create(Aki.TDConfigMgr.Action.Fb.IAutomaticDrive? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAutomaticDrive
		{
			FbInstance = instance
		};
	}

	public static IAutomaticDrive CreateFromSetValue(IAutomaticDrive_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAutomaticDrive
		{
			PocoInterface = value
		};
	}

	public IAutomaticDrive_SetValue ToSetValue()
	{
		return new IAutomaticDrive_SetValue
		{
			StandbyTime = StandbyTime
		};
	}
}
