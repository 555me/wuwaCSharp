using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ExecRiskHarvestEffect : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ExecRiskHarvestEffect? FbInstance;

	protected ExecRiskHarvestEffect_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private ExecRiskHarvestEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ExecRiskHarvestEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ExecRiskHarvestEffect_SetValue());
	}

	public static ExecRiskHarvestEffect Create(Aki.TDConfigMgr.Action.Fb.ExecRiskHarvestEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ExecRiskHarvestEffect
		{
			FbInstance = instance
		};
	}

	public static ExecRiskHarvestEffect CreateFromSetValue(ExecRiskHarvestEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ExecRiskHarvestEffect
		{
			PocoInterface = value
		};
	}

	public ExecRiskHarvestEffect_SetValue ToSetValue()
	{
		return new ExecRiskHarvestEffect_SetValue
		{
			Id = Id
		};
	}
}
