using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IDisableModulePlayerOperationConverter))]
public class IDisableModulePlayerOperation : SetPlayerOperationRestriction
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisableModulePlayerOperation? FbInstance;

	protected new IDisableModulePlayerOperation_SetValue? PocoInterface;

	public override EPlayerOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlayerOperationType.EnableAll;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IMoveOperationType? MoveOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveOption;
			}
			return PocoInterface?.MoveOption;
		}
		set
		{
			GetOrCreatePoco().MoveOption = value;
		}
	}

	public virtual ISkillOperationType? SkillOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkillOption;
			}
			return PocoInterface?.SkillOption;
		}
		set
		{
			GetOrCreatePoco().SkillOption = value;
		}
	}

	public virtual ICameraOperationType? CameraOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CameraOption;
			}
			return PocoInterface?.CameraOption;
		}
		set
		{
			GetOrCreatePoco().CameraOption = value;
		}
	}

	public virtual IUiOperationType? UiOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiOption;
			}
			return PocoInterface?.UiOption;
		}
		set
		{
			GetOrCreatePoco().UiOption = value;
		}
	}

	public virtual ISceneInteractionOperationType? SceneInteractionOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SceneInteractionOption;
			}
			return PocoInterface?.SceneInteractionOption;
		}
		set
		{
			GetOrCreatePoco().SceneInteractionOption = value;
		}
	}

	public virtual IPlayerAiControlBase? PlayerAiOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayerAiOption;
			}
			return PocoInterface?.PlayerAiOption;
		}
		set
		{
			GetOrCreatePoco().PlayerAiOption = value;
		}
	}

	private IDisableModulePlayerOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableModulePlayerOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableModulePlayerOperation_SetValue());
	}

	public static IDisableModulePlayerOperation Create(Aki.TDConfigMgr.Action.Fb.IDisableModulePlayerOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableModulePlayerOperation
		{
			FbInstance = instance
		};
	}

	public static IDisableModulePlayerOperation CreateFromSetValue(IDisableModulePlayerOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableModulePlayerOperation
		{
			PocoInterface = value
		};
	}

	public new IDisableModulePlayerOperation_SetValue ToSetValue()
	{
		return new IDisableModulePlayerOperation_SetValue
		{
			Type = Type,
			MoveOption = MoveOption,
			SkillOption = SkillOption,
			CameraOption = CameraOption,
			UiOption = UiOption,
			SceneInteractionOption = SceneInteractionOption,
			PlayerAiOption = PlayerAiOption
		};
	}
}
