using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IQuestVarContext : IVarContext
{
	protected new Aki.TDConfigMgr.Action.Fb.IQuestVarContext? FbInstance;

	protected new IQuestVarContext_SetValue? PocoInterface;

	public override EVarContext Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (EVarContext)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private IQuestVarContext_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestVarContext 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestVarContext_SetValue());
	}

	public static IQuestVarContext Create(Aki.TDConfigMgr.Action.Fb.IQuestVarContext? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestVarContext
		{
			FbInstance = instance
		};
	}

	public static IQuestVarContext CreateFromSetValue(IQuestVarContext_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestVarContext
		{
			PocoInterface = value
		};
	}

	public new IQuestVarContext_SetValue ToSetValue()
	{
		return new IQuestVarContext_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
