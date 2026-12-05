using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInfrActivityBuildStageOption
{
	protected Aki.TDConfigMgr.Action.Fb.IInfrActivityBuildStageOption? FbInstance;

	protected IInfrActivityBuildStageOption_SetValue? PocoInterface;

	public virtual EInfrActivityBuildStageType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInfrActivityBuildStageType.Infrastructure;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInfrActivityBuildStageOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInfrActivityBuildStageOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInfrActivityBuildStageOption_SetValue());
	}

	public static IInfrActivityBuildStageOption Create(Aki.TDConfigMgr.Action.Fb.IInfrActivityBuildStageOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInfrActivityBuildStageOption
		{
			FbInstance = instance
		};
	}

	public static IInfrActivityBuildStageOption CreateFromSetValue(IInfrActivityBuildStageOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInfrActivityBuildStageOption
		{
			PocoInterface = value
		};
	}

	public IInfrActivityBuildStageOption_SetValue ToSetValue()
	{
		return new IInfrActivityBuildStageOption_SetValue
		{
			Type = Type
		};
	}
}
