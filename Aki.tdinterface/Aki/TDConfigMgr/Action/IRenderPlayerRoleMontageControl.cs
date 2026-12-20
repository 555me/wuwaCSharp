using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRenderPlayerRoleMontageControl
{
	protected Aki.TDConfigMgr.Action.Fb.IRenderPlayerRoleMontageControl? FbInstance;

	protected IRenderPlayerRoleMontageControl_SetValue? PocoInterface;

	public virtual ERenderPlayerRoleMontageControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERenderPlayerRoleMontageControlType.Play;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRenderPlayerRoleMontageControl_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IRenderPlayerRoleMontageControl_SetValue());
	}

	public static IRenderPlayerRoleMontageControl Create(Aki.TDConfigMgr.Action.Fb.IRenderPlayerRoleMontageControl? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRenderPlayerRoleMontageControl
		{
			FbInstance = instance
		};
	}

	public static IRenderPlayerRoleMontageControl CreateFromSetValue(IRenderPlayerRoleMontageControl_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRenderPlayerRoleMontageControl
		{
			PocoInterface = value
		};
	}

	public IRenderPlayerRoleMontageControl_SetValue ToSetValue()
	{
		return new IRenderPlayerRoleMontageControl_SetValue
		{
			Type = Type
		};
	}
}
