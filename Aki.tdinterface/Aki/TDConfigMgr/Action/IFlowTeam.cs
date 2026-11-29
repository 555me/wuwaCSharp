using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowTeam : ITeamType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFlowTeam? FbInstance;

	protected new IFlowTeam_SetValue? PocoInterface;

	public override ETeamType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeamType.Current;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFlowTeam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowTeam 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowTeam_SetValue());
	}

	public static IFlowTeam Create(Aki.TDConfigMgr.Action.Fb.IFlowTeam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowTeam
		{
			FbInstance = instance
		};
	}

	public static IFlowTeam CreateFromSetValue(IFlowTeam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowTeam
		{
			PocoInterface = value
		};
	}

	public new IFlowTeam_SetValue ToSetValue()
	{
		return new IFlowTeam_SetValue
		{
			Type = Type
		};
	}
}
