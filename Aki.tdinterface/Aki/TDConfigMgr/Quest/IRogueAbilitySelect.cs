using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRogueAbilitySelect : IShowUi
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRogueAbilitySelect? FbInstance;

	protected new IRogueAbilitySelect_SetValue? PocoInterface;

	public override EShowUiType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EShowUiType.All;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ERogueAbilityType AbilityType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AbilityType;
			}
			if (PocoInterface == null)
			{
				return (ERogueAbilityType)0;
			}
			return PocoInterface.AbilityType;
		}
		set
		{
			GetOrCreatePoco().AbilityType = value;
		}
	}

	public virtual int BindId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BindId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BindId;
		}
		set
		{
			GetOrCreatePoco().BindId = value;
		}
	}

	private IRogueAbilitySelect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRogueAbilitySelect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRogueAbilitySelect_SetValue());
	}

	public static IRogueAbilitySelect Create(Aki.TDConfigMgr.Quest.Fb.IRogueAbilitySelect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRogueAbilitySelect
		{
			FbInstance = instance
		};
	}

	public static IRogueAbilitySelect CreateFromSetValue(IRogueAbilitySelect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRogueAbilitySelect
		{
			PocoInterface = value
		};
	}

	public new IRogueAbilitySelect_SetValue ToSetValue()
	{
		return new IRogueAbilitySelect_SetValue
		{
			Type = Type,
			AbilityType = AbilityType,
			BindId = BindId
		};
	}
}
