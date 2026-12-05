using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISitDown : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISitDown? FbInstance;

	protected new ISitDown_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool? OnlyAllowForwardStandUp
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OnlyAllowForwardStandUp;
			}
			return PocoInterface?.OnlyAllowForwardStandUp;
		}
		set
		{
			GetOrCreatePoco().OnlyAllowForwardStandUp = value;
		}
	}

	private ISitDown_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISitDown 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISitDown_SetValue());
	}

	public static ISitDown Create(Aki.TDConfigMgr.Action.Fb.ISitDown? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISitDown
		{
			FbInstance = instance
		};
	}

	public static ISitDown CreateFromSetValue(ISitDown_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISitDown
		{
			PocoInterface = value
		};
	}

	public new ISitDown_SetValue ToSetValue()
	{
		return new ISitDown_SetValue
		{
			Type = Type,
			OnlyAllowForwardStandUp = OnlyAllowForwardStandUp
		};
	}
}
