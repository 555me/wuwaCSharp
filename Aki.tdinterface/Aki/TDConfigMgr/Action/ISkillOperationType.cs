using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(ISkillOperationTypeConverter))]
public class ISkillOperationType
{
	protected Aki.TDConfigMgr.Action.Fb.ISkillOperationType? FbInstance;

	protected ISkillOperationType_SetValue? PocoInterface;

	public virtual ESkillOperationType Type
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

	private ISkillOperationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISkillOperationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISkillOperationType_SetValue());
	}

	public static ISkillOperationType Create(Aki.TDConfigMgr.Action.Fb.ISkillOperationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISkillOperationType
		{
			FbInstance = instance
		};
	}

	public static ISkillOperationType CreateFromSetValue(ISkillOperationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISkillOperationType
		{
			PocoInterface = value
		};
	}

	public ISkillOperationType_SetValue ToSetValue()
	{
		return new ISkillOperationType_SetValue
		{
			Type = Type
		};
	}
}
