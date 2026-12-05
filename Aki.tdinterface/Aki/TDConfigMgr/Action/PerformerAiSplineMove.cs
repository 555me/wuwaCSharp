using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PerformerAiSplineMove : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PerformerAiSplineMove? FbInstance;

	protected PerformerAiSplineMove_SetValue? PocoInterface;

	public virtual int? SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			return PocoInterface?.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	private PerformerAiSplineMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PerformerAiSplineMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PerformerAiSplineMove_SetValue());
	}

	public static PerformerAiSplineMove Create(Aki.TDConfigMgr.Action.Fb.PerformerAiSplineMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PerformerAiSplineMove
		{
			FbInstance = instance
		};
	}

	public static PerformerAiSplineMove CreateFromSetValue(PerformerAiSplineMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PerformerAiSplineMove
		{
			PocoInterface = value
		};
	}

	public PerformerAiSplineMove_SetValue ToSetValue()
	{
		return new PerformerAiSplineMove_SetValue
		{
			SplineEntityId = SplineEntityId
		};
	}
}
