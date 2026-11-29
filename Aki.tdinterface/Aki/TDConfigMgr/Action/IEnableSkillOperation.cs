using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IEnableSkillOperationConverter))]
public class IEnableSkillOperation : ISkillOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnableSkillOperation? FbInstance;

	protected new IEnableSkillOperation_SetValue? PocoInterface;

	public override ESkillOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESkillOperationType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEnableSkillOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableSkillOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableSkillOperation_SetValue());
	}

	public static IEnableSkillOperation Create(Aki.TDConfigMgr.Action.Fb.IEnableSkillOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableSkillOperation
		{
			FbInstance = instance
		};
	}

	public static IEnableSkillOperation CreateFromSetValue(IEnableSkillOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableSkillOperation
		{
			PocoInterface = value
		};
	}

	public new IEnableSkillOperation_SetValue ToSetValue()
	{
		return new IEnableSkillOperation_SetValue
		{
			Type = Type
		};
	}
}
