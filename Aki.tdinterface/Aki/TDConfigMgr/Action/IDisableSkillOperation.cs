using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IDisableSkillOperationConverter))]
public class IDisableSkillOperation : ISkillOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisableSkillOperation? FbInstance;

	protected new IDisableSkillOperation_SetValue? PocoInterface;

	public override ESkillOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESkillOperationType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual EDisplayModeInSkillOp? DisplayMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisplayMode;
			}
			return PocoInterface?.DisplayMode;
		}
		set
		{
			GetOrCreatePoco().DisplayMode = value;
		}
	}

	public virtual bool? DisableSkillWheel
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableSkillWheel;
			}
			return PocoInterface?.DisableSkillWheel;
		}
		set
		{
			GetOrCreatePoco().DisableSkillWheel = value;
		}
	}

	private IDisableSkillOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableSkillOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableSkillOperation_SetValue());
	}

	public static IDisableSkillOperation Create(Aki.TDConfigMgr.Action.Fb.IDisableSkillOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableSkillOperation
		{
			FbInstance = instance
		};
	}

	public static IDisableSkillOperation CreateFromSetValue(IDisableSkillOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableSkillOperation
		{
			PocoInterface = value
		};
	}

	public new IDisableSkillOperation_SetValue ToSetValue()
	{
		return new IDisableSkillOperation_SetValue
		{
			Type = Type,
			DisplayMode = DisplayMode,
			DisableSkillWheel = DisableSkillWheel
		};
	}
}
