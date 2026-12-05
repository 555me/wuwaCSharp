using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetupMoraleSystem : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetupMoraleSystem? FbInstance;

	protected SetupMoraleSystem_SetValue? PocoInterface;

	public virtual int MoralePlayId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoralePlayId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MoralePlayId;
		}
		set
		{
			GetOrCreatePoco().MoralePlayId = value;
		}
	}

	public virtual bool IsOn
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsOn;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsOn;
		}
		set
		{
			GetOrCreatePoco().IsOn = value;
		}
	}

	private SetupMoraleSystem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetupMoraleSystem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetupMoraleSystem_SetValue());
	}

	public static SetupMoraleSystem Create(Aki.TDConfigMgr.Action.Fb.SetupMoraleSystem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetupMoraleSystem
		{
			FbInstance = instance
		};
	}

	public static SetupMoraleSystem CreateFromSetValue(SetupMoraleSystem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetupMoraleSystem
		{
			PocoInterface = value
		};
	}

	public SetupMoraleSystem_SetValue ToSetValue()
	{
		return new SetupMoraleSystem_SetValue
		{
			MoralePlayId = MoralePlayId,
			IsOn = IsOn
		};
	}
}
