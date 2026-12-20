using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITrialCharacterTeamUiOperationBase
{
	protected Aki.TDConfigMgr.Action.Fb.ITrialCharacterTeamUiOperationBase? FbInstance;

	protected ITrialCharacterTeamUiOperationBase_SetValue? PocoInterface;

	public virtual ETrialCharacterTeamUiOperation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETrialCharacterTeamUiOperation.Switch;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITrialCharacterTeamUiOperationBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITrialCharacterTeamUiOperationBase_SetValue());
	}

	public static ITrialCharacterTeamUiOperationBase Create(Aki.TDConfigMgr.Action.Fb.ITrialCharacterTeamUiOperationBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrialCharacterTeamUiOperationBase
		{
			FbInstance = instance
		};
	}

	public static ITrialCharacterTeamUiOperationBase CreateFromSetValue(ITrialCharacterTeamUiOperationBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrialCharacterTeamUiOperationBase
		{
			PocoInterface = value
		};
	}

	public ITrialCharacterTeamUiOperationBase_SetValue ToSetValue()
	{
		return new ITrialCharacterTeamUiOperationBase_SetValue
		{
			Type = Type
		};
	}
}
