using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EndFlowTemplate : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EndFlowTemplate? FbInstance;

	protected EndFlowTemplate_SetValue? PocoInterface;

	public virtual bool IsResetPosition
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsResetPosition;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsResetPosition;
		}
		set
		{
			GetOrCreatePoco().IsResetPosition = value;
		}
	}

	private EndFlowTemplate_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EndFlowTemplate 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EndFlowTemplate_SetValue());
	}

	public static EndFlowTemplate Create(Aki.TDConfigMgr.Action.Fb.EndFlowTemplate? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EndFlowTemplate
		{
			FbInstance = instance
		};
	}

	public static EndFlowTemplate CreateFromSetValue(EndFlowTemplate_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EndFlowTemplate
		{
			PocoInterface = value
		};
	}

	public EndFlowTemplate_SetValue ToSetValue()
	{
		return new EndFlowTemplate_SetValue
		{
			IsResetPosition = IsResetPosition
		};
	}
}
