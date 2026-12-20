using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICurrentTeam : ITeamType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICurrentTeam? FbInstance;

	protected new ICurrentTeam_SetValue? PocoInterface;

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

	private ICurrentTeam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ICurrentTeam_SetValue());
	}

	public static ICurrentTeam Create(Aki.TDConfigMgr.Action.Fb.ICurrentTeam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICurrentTeam
		{
			FbInstance = instance
		};
	}

	public static ICurrentTeam CreateFromSetValue(ICurrentTeam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICurrentTeam
		{
			PocoInterface = value
		};
	}

	public new ICurrentTeam_SetValue ToSetValue()
	{
		return new ICurrentTeam_SetValue
		{
			Type = Type
		};
	}
}
