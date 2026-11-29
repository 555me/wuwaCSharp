using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientDisableModulePlayerOperation : ClientSetPlayerOperationRestriction
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientDisableModulePlayerOperation? FbInstance;

	protected new IClientDisableModulePlayerOperation_SetValue? PocoInterface;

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

	private IClientDisableModulePlayerOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientDisableModulePlayerOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientDisableModulePlayerOperation_SetValue());
	}

	public static IClientDisableModulePlayerOperation Create(Aki.TDConfigMgr.Action.Fb.IClientDisableModulePlayerOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientDisableModulePlayerOperation
		{
			FbInstance = instance
		};
	}

	public static IClientDisableModulePlayerOperation CreateFromSetValue(IClientDisableModulePlayerOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientDisableModulePlayerOperation
		{
			PocoInterface = value
		};
	}

	public new IClientDisableModulePlayerOperation_SetValue ToSetValue()
	{
		return new IClientDisableModulePlayerOperation_SetValue
		{
			Type = Type,
			MoveOption = MoveOption,
			SkillOption = SkillOption,
			CameraOption = CameraOption,
			UiOption = UiOption,
			SceneInteractionOption = SceneInteractionOption
		};
	}
}
