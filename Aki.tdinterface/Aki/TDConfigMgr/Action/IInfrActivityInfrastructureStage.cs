using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInfrActivityInfrastructureStage : IInfrActivityBuildStageOption
{
	protected new Aki.TDConfigMgr.Action.Fb.IInfrActivityInfrastructureStage? FbInstance;

	protected new IInfrActivityInfrastructureStage_SetValue? PocoInterface;

	public override EInfrActivityBuildStageType Type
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

	public virtual int Stage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Stage;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Stage;
		}
		set
		{
			GetOrCreatePoco().Stage = value;
		}
	}

	private IInfrActivityInfrastructureStage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInfrActivityInfrastructureStage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInfrActivityInfrastructureStage_SetValue());
	}

	public static IInfrActivityInfrastructureStage Create(Aki.TDConfigMgr.Action.Fb.IInfrActivityInfrastructureStage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInfrActivityInfrastructureStage
		{
			FbInstance = instance
		};
	}

	public static IInfrActivityInfrastructureStage CreateFromSetValue(IInfrActivityInfrastructureStage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInfrActivityInfrastructureStage
		{
			PocoInterface = value
		};
	}

	public new IInfrActivityInfrastructureStage_SetValue ToSetValue()
	{
		return new IInfrActivityInfrastructureStage_SetValue
		{
			Type = Type,
			Stage = Stage
		};
	}
}
