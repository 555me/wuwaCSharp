using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IEnablePlayerAiControlConverter))]
public class IEnablePlayerAiControl : IPlayerAiControlBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnablePlayerAiControl? FbInstance;

	protected new IEnablePlayerAiControl_SetValue? PocoInterface;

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

	public virtual int BehaviorTree
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BehaviorTree;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BehaviorTree;
		}
		set
		{
			GetOrCreatePoco().BehaviorTree = value;
		}
	}

	private IEnablePlayerAiControl_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnablePlayerAiControl 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnablePlayerAiControl_SetValue());
	}

	public static IEnablePlayerAiControl Create(Aki.TDConfigMgr.Action.Fb.IEnablePlayerAiControl? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnablePlayerAiControl
		{
			FbInstance = instance
		};
	}

	public static IEnablePlayerAiControl CreateFromSetValue(IEnablePlayerAiControl_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnablePlayerAiControl
		{
			PocoInterface = value
		};
	}

	public new IEnablePlayerAiControl_SetValue ToSetValue()
	{
		return new IEnablePlayerAiControl_SetValue
		{
			Type = Type,
			BehaviorTree = BehaviorTree
		};
	}
}
