using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IDisablePlayerAiControlConverter))]
public class IDisablePlayerAiControl : IPlayerAiControlBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisablePlayerAiControl? FbInstance;

	protected new IDisablePlayerAiControl_SetValue? PocoInterface;

	public override EPlayerAiControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlayerAiControlType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDisablePlayerAiControl_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisablePlayerAiControl 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisablePlayerAiControl_SetValue());
	}

	public static IDisablePlayerAiControl Create(Aki.TDConfigMgr.Action.Fb.IDisablePlayerAiControl? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisablePlayerAiControl
		{
			FbInstance = instance
		};
	}

	public static IDisablePlayerAiControl CreateFromSetValue(IDisablePlayerAiControl_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisablePlayerAiControl
		{
			PocoInterface = value
		};
	}

	public new IDisablePlayerAiControl_SetValue ToSetValue()
	{
		return new IDisablePlayerAiControl_SetValue
		{
			Type = Type
		};
	}
}
