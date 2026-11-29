using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IStateProgramSpecialProcessChangeTeamOptimization : IStateProgramSpecialProcessBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IStateProgramSpecialProcessChangeTeamOptimization? FbInstance;

	protected new IStateProgramSpecialProcessChangeTeamOptimization_SetValue? PocoInterface;

	public override ELogicProgramSpecialProcess Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELogicProgramSpecialProcess.ChangeTeamOptimization;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool? IsOpenBlackScreen
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsOpenBlackScreen;
			}
			return PocoInterface?.IsOpenBlackScreen;
		}
		set
		{
			GetOrCreatePoco().IsOpenBlackScreen = value;
		}
	}

	private IStateProgramSpecialProcessChangeTeamOptimization_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStateProgramSpecialProcessChangeTeamOptimization 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStateProgramSpecialProcessChangeTeamOptimization_SetValue());
	}

	public static IStateProgramSpecialProcessChangeTeamOptimization Create(Aki.TDConfigMgr.Action.Fb.IStateProgramSpecialProcessChangeTeamOptimization? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStateProgramSpecialProcessChangeTeamOptimization
		{
			FbInstance = instance
		};
	}

	public static IStateProgramSpecialProcessChangeTeamOptimization CreateFromSetValue(IStateProgramSpecialProcessChangeTeamOptimization_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStateProgramSpecialProcessChangeTeamOptimization
		{
			PocoInterface = value
		};
	}

	public new IStateProgramSpecialProcessChangeTeamOptimization_SetValue ToSetValue()
	{
		return new IStateProgramSpecialProcessChangeTeamOptimization_SetValue
		{
			Type = Type,
			IsOpenBlackScreen = IsOpenBlackScreen
		};
	}
}
