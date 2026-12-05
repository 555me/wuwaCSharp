using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISceneItemAiPatrolByGameTime : ISceneItemAiPatrolType
{
	protected new Aki.TDConfigMgr.Component.Fb.ISceneItemAiPatrolByGameTime? FbInstance;

	protected new ISceneItemAiPatrolByGameTime_SetValue? PocoInterface;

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

	private ISceneItemAiPatrolByGameTime_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneItemAiPatrolByGameTime 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneItemAiPatrolByGameTime_SetValue());
	}

	public static ISceneItemAiPatrolByGameTime Create(Aki.TDConfigMgr.Component.Fb.ISceneItemAiPatrolByGameTime? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneItemAiPatrolByGameTime
		{
			FbInstance = instance
		};
	}

	public static ISceneItemAiPatrolByGameTime CreateFromSetValue(ISceneItemAiPatrolByGameTime_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneItemAiPatrolByGameTime
		{
			PocoInterface = value
		};
	}

	public new ISceneItemAiPatrolByGameTime_SetValue ToSetValue()
	{
		return new ISceneItemAiPatrolByGameTime_SetValue
		{
			Type = Type,
			Spline = Spline
		};
	}
}
