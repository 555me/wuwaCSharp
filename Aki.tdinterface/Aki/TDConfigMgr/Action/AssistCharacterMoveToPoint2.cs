using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AssistCharacterMoveToPoint2 : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AssistCharacterMoveToPoint2? FbInstance;

	protected AssistCharacterMoveToPoint2_SetValue? PocoInterface;

	public virtual IAssistCharacterMoveToPointOption Option
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Option;
			}
			return PocoInterface?.Option;
		}
		set
		{
			GetOrCreatePoco().Option = value;
		}
	}

	private AssistCharacterMoveToPoint2_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AssistCharacterMoveToPoint2 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AssistCharacterMoveToPoint2_SetValue());
	}

	public static AssistCharacterMoveToPoint2 Create(Aki.TDConfigMgr.Action.Fb.AssistCharacterMoveToPoint2? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AssistCharacterMoveToPoint2
		{
			FbInstance = instance
		};
	}

	public static AssistCharacterMoveToPoint2 CreateFromSetValue(AssistCharacterMoveToPoint2_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AssistCharacterMoveToPoint2
		{
			PocoInterface = value
		};
	}

	public AssistCharacterMoveToPoint2_SetValue ToSetValue()
	{
		return new AssistCharacterMoveToPoint2_SetValue
		{
			Option = Option
		};
	}
}
