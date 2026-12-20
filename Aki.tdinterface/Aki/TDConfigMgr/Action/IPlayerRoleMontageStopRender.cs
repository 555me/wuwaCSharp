using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayerRoleMontageStopRender : IRenderPlayerRoleMontageControl
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayerRoleMontageStopRender? FbInstance;

	protected new IPlayerRoleMontageStopRender_SetValue? PocoInterface;

	public override ERenderPlayerRoleMontageControlType Type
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

	private IPlayerRoleMontageStopRender_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerRoleMontageStopRender_SetValue());
	}

	public static IPlayerRoleMontageStopRender Create(Aki.TDConfigMgr.Action.Fb.IPlayerRoleMontageStopRender? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerRoleMontageStopRender
		{
			FbInstance = instance
		};
	}

	public static IPlayerRoleMontageStopRender CreateFromSetValue(IPlayerRoleMontageStopRender_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerRoleMontageStopRender
		{
			PocoInterface = value
		};
	}

	public new IPlayerRoleMontageStopRender_SetValue ToSetValue()
	{
		return new IPlayerRoleMontageStopRender_SetValue
		{
			Type = Type
		};
	}
}
