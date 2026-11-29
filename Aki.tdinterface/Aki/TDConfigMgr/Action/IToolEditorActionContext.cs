using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IToolEditorActionContext : IActionContextType
{
	protected new Aki.TDConfigMgr.Action.Fb.IToolEditorActionContext? FbInstance;

	protected new IToolEditorActionContext_SetValue? PocoInterface;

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

	private IToolEditorActionContext_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IToolEditorActionContext 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IToolEditorActionContext_SetValue());
	}

	public static IToolEditorActionContext Create(Aki.TDConfigMgr.Action.Fb.IToolEditorActionContext? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IToolEditorActionContext
		{
			FbInstance = instance
		};
	}

	public static IToolEditorActionContext CreateFromSetValue(IToolEditorActionContext_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IToolEditorActionContext
		{
			PocoInterface = value
		};
	}

	public new IToolEditorActionContext_SetValue ToSetValue()
	{
		return new IToolEditorActionContext_SetValue
		{
			Type = Type
		};
	}
}
