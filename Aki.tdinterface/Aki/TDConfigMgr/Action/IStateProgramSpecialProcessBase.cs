using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IStateProgramSpecialProcessBase
{
	protected Aki.TDConfigMgr.Action.Fb.IStateProgramSpecialProcessBase? FbInstance;

	protected IStateProgramSpecialProcessBase_SetValue? PocoInterface;

	public virtual ELogicProgramSpecialProcess Type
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

	private IStateProgramSpecialProcessBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStateProgramSpecialProcessBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStateProgramSpecialProcessBase_SetValue());
	}

	public static IStateProgramSpecialProcessBase Create(Aki.TDConfigMgr.Action.Fb.IStateProgramSpecialProcessBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStateProgramSpecialProcessBase
		{
			FbInstance = instance
		};
	}

	public static IStateProgramSpecialProcessBase CreateFromSetValue(IStateProgramSpecialProcessBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStateProgramSpecialProcessBase
		{
			PocoInterface = value
		};
	}

	public IStateProgramSpecialProcessBase_SetValue ToSetValue()
	{
		return new IStateProgramSpecialProcessBase_SetValue
		{
			Type = Type
		};
	}
}
