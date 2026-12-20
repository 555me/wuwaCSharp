using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeTrialCharacterTeamUi : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeTrialCharacterTeamUi? FbInstance;

	protected ChangeTrialCharacterTeamUi_SetValue? PocoInterface;

	public virtual ITrialCharacterTeamUiOperationBase Operation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Operation;
			}
			return PocoInterface?.Operation;
		}
		set
		{
			GetOrCreatePoco().Operation = value;
		}
	}

	private ChangeTrialCharacterTeamUi_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ChangeTrialCharacterTeamUi_SetValue());
	}

	public static ChangeTrialCharacterTeamUi Create(Aki.TDConfigMgr.Action.Fb.ChangeTrialCharacterTeamUi? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeTrialCharacterTeamUi
		{
			FbInstance = instance
		};
	}

	public static ChangeTrialCharacterTeamUi CreateFromSetValue(ChangeTrialCharacterTeamUi_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeTrialCharacterTeamUi
		{
			PocoInterface = value
		};
	}

	public ChangeTrialCharacterTeamUi_SetValue ToSetValue()
	{
		return new ChangeTrialCharacterTeamUi_SetValue
		{
			Operation = Operation
		};
	}
}
