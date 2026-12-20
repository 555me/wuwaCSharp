using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeamType
{
	protected Aki.TDConfigMgr.Action.Fb.ITeamType? FbInstance;

	protected ITeamType_SetValue? PocoInterface;

	public virtual ETeamType Type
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

	private ITeamType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITeamType_SetValue());
	}

	public static ITeamType Create(Aki.TDConfigMgr.Action.Fb.ITeamType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeamType
		{
			FbInstance = instance
		};
	}

	public static ITeamType CreateFromSetValue(ITeamType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeamType
		{
			PocoInterface = value
		};
	}

	public ITeamType_SetValue ToSetValue()
	{
		return new ITeamType_SetValue
		{
			Type = Type
		};
	}
}
