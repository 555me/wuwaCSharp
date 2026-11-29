using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISystemPromptType
{
	protected Aki.TDConfigMgr.Quest.Fb.ISystemPromptType? FbInstance;

	protected ISystemPromptType_SetValue? PocoInterface;

	public virtual ESystemPromptType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESystemPromptType.AreaName;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISystemPromptType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISystemPromptType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISystemPromptType_SetValue());
	}

	public static ISystemPromptType Create(Aki.TDConfigMgr.Quest.Fb.ISystemPromptType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISystemPromptType
		{
			FbInstance = instance
		};
	}

	public static ISystemPromptType CreateFromSetValue(ISystemPromptType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISystemPromptType
		{
			PocoInterface = value
		};
	}

	public ISystemPromptType_SetValue ToSetValue()
	{
		return new ISystemPromptType_SetValue
		{
			Type = Type
		};
	}
}
