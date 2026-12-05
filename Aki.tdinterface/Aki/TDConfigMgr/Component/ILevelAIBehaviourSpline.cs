using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILevelAIBehaviourSpline : ILevelAIBehaviourBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ILevelAIBehaviourSpline? FbInstance;

	protected new ILevelAIBehaviourSpline_SetValue? PocoInterface;

	public override ELevelAIBehaviourType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELevelAIBehaviourType.Spline;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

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

	private ILevelAIBehaviourSpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILevelAIBehaviourSpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILevelAIBehaviourSpline_SetValue());
	}

	public static ILevelAIBehaviourSpline Create(Aki.TDConfigMgr.Component.Fb.ILevelAIBehaviourSpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILevelAIBehaviourSpline
		{
			FbInstance = instance
		};
	}

	public static ILevelAIBehaviourSpline CreateFromSetValue(ILevelAIBehaviourSpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILevelAIBehaviourSpline
		{
			PocoInterface = value
		};
	}

	public new ILevelAIBehaviourSpline_SetValue ToSetValue()
	{
		return new ILevelAIBehaviourSpline_SetValue
		{
			Type = Type,
			SplineEntityId = SplineEntityId
		};
	}
}
