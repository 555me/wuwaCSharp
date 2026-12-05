using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMarkMainStateTextTarget
{
	protected Aki.TDConfigMgr.Component.Fb.IMarkMainStateTextTarget? FbInstance;

	protected IMarkMainStateTextTarget_SetValue? PocoInterface;

	public virtual string? TidTargetName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidTargetName;
			}
			return PocoInterface?.TidTargetName;
		}
		set
		{
			GetOrCreatePoco().TidTargetName = value;
		}
	}

	public virtual string? EdTidTargetName
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidTargetName;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidTargetName = value;
		}
	}

	private IMarkMainStateTextTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMarkMainStateTextTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMarkMainStateTextTarget_SetValue());
	}

	public static IMarkMainStateTextTarget Create(Aki.TDConfigMgr.Component.Fb.IMarkMainStateTextTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMarkMainStateTextTarget
		{
			FbInstance = instance
		};
	}

	public static IMarkMainStateTextTarget CreateFromSetValue(IMarkMainStateTextTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMarkMainStateTextTarget
		{
			PocoInterface = value
		};
	}

	public IMarkMainStateTextTarget_SetValue ToSetValue()
	{
		return new IMarkMainStateTextTarget_SetValue
		{
			TidTargetName = TidTargetName,
			EdTidTargetName = EdTidTargetName
		};
	}
}
