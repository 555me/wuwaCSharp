using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IQuestActionContext : IActionContextType
{
	protected new Aki.TDConfigMgr.Action.Fb.IQuestActionContext? FbInstance;

	protected new IQuestActionContext_SetValue? PocoInterface;

	public new virtual string Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool? IsChildQuestOfDungeon
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsChildQuestOfDungeon;
			}
			return PocoInterface?.IsChildQuestOfDungeon;
		}
		set
		{
			GetOrCreatePoco().IsChildQuestOfDungeon = value;
		}
	}

	private IQuestActionContext_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestActionContext 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestActionContext_SetValue());
	}

	public static IQuestActionContext Create(Aki.TDConfigMgr.Action.Fb.IQuestActionContext? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestActionContext
		{
			FbInstance = instance
		};
	}

	public static IQuestActionContext CreateFromSetValue(IQuestActionContext_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestActionContext
		{
			PocoInterface = value
		};
	}

	public new IQuestActionContext_SetValue ToSetValue()
	{
		return new IQuestActionContext_SetValue
		{
			Type = Type,
			IsChildQuestOfDungeon = IsChildQuestOfDungeon
		};
	}
}
