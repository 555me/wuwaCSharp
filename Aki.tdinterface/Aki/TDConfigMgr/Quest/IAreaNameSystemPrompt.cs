using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IAreaNameSystemPrompt : ISystemPromptType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IAreaNameSystemPrompt? FbInstance;

	protected new IAreaNameSystemPrompt_SetValue? PocoInterface;

	public override ESystemPromptType Type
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

	private IAreaNameSystemPrompt_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAreaNameSystemPrompt 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAreaNameSystemPrompt_SetValue());
	}

	public static IAreaNameSystemPrompt Create(Aki.TDConfigMgr.Quest.Fb.IAreaNameSystemPrompt? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAreaNameSystemPrompt
		{
			FbInstance = instance
		};
	}

	public static IAreaNameSystemPrompt CreateFromSetValue(IAreaNameSystemPrompt_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAreaNameSystemPrompt
		{
			PocoInterface = value
		};
	}

	public new IAreaNameSystemPrompt_SetValue ToSetValue()
	{
		return new IAreaNameSystemPrompt_SetValue
		{
			Type = Type
		};
	}
}
