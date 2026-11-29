using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISceneItemAiPatrolBySpline : ISceneItemAiPatrolType
{
	protected new Aki.TDConfigMgr.Component.Fb.ISceneItemAiPatrolBySpline? FbInstance;

	protected new ISceneItemAiPatrolBySpline_SetValue? PocoInterface;

	public override ESceneItemAiPatrolType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneItemAiPatrolType.ByGameTime;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Spline
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Spline;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Spline;
		}
		set
		{
			GetOrCreatePoco().Spline = value;
		}
	}

	private ISceneItemAiPatrolBySpline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneItemAiPatrolBySpline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneItemAiPatrolBySpline_SetValue());
	}

	public static ISceneItemAiPatrolBySpline Create(Aki.TDConfigMgr.Component.Fb.ISceneItemAiPatrolBySpline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneItemAiPatrolBySpline
		{
			FbInstance = instance
		};
	}

	public static ISceneItemAiPatrolBySpline CreateFromSetValue(ISceneItemAiPatrolBySpline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneItemAiPatrolBySpline
		{
			PocoInterface = value
		};
	}

	public new ISceneItemAiPatrolBySpline_SetValue ToSetValue()
	{
		return new ISceneItemAiPatrolBySpline_SetValue
		{
			Type = Type,
			Spline = Spline
		};
	}
}
