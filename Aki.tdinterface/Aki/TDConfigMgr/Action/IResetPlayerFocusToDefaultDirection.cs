using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IResetPlayerFocusToDefaultDirection : IResetPlayerFocusType
{
	protected new Aki.TDConfigMgr.Action.Fb.IResetPlayerFocusToDefaultDirection? FbInstance;

	protected new IResetPlayerFocusToDefaultDirection_SetValue? PocoInterface;

	public override EResetPlayerFocusType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EResetPlayerFocusType.ResetToDefaultDirection;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IResetPlayerFocusToDefaultDirection_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IResetPlayerFocusToDefaultDirection 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IResetPlayerFocusToDefaultDirection_SetValue());
	}

	public static IResetPlayerFocusToDefaultDirection Create(Aki.TDConfigMgr.Action.Fb.IResetPlayerFocusToDefaultDirection? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IResetPlayerFocusToDefaultDirection
		{
			FbInstance = instance
		};
	}

	public static IResetPlayerFocusToDefaultDirection CreateFromSetValue(IResetPlayerFocusToDefaultDirection_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IResetPlayerFocusToDefaultDirection
		{
			PocoInterface = value
		};
	}

	public new IResetPlayerFocusToDefaultDirection_SetValue ToSetValue()
	{
		return new IResetPlayerFocusToDefaultDirection_SetValue
		{
			Type = Type
		};
	}
}
