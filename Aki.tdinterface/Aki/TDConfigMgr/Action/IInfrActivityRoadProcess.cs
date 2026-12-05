using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInfrActivityRoadProcess : IInfrActivityBuildStageOption
{
	protected new Aki.TDConfigMgr.Action.Fb.IInfrActivityRoadProcess? FbInstance;

	protected new IInfrActivityRoadProcess_SetValue? PocoInterface;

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

	private IInfrActivityRoadProcess_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInfrActivityRoadProcess 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInfrActivityRoadProcess_SetValue());
	}

	public static IInfrActivityRoadProcess Create(Aki.TDConfigMgr.Action.Fb.IInfrActivityRoadProcess? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInfrActivityRoadProcess
		{
			FbInstance = instance
		};
	}

	public static IInfrActivityRoadProcess CreateFromSetValue(IInfrActivityRoadProcess_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInfrActivityRoadProcess
		{
			PocoInterface = value
		};
	}

	public new IInfrActivityRoadProcess_SetValue ToSetValue()
	{
		return new IInfrActivityRoadProcess_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
