using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientDisableModulePlayerOperation : ClientSetPlayerOperationRestriction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientDisableModulePlayerOperation Instance;

	private Aki.TDConfigMgr.Action.IMoveOperationType _MoveOptionCache;

	private bool _MoveOptionInited;

	private Aki.TDConfigMgr.Action.ISkillOperationType _SkillOptionCache;

	private bool _SkillOptionInited;

	private Aki.TDConfigMgr.Action.ICameraOperationType _CameraOptionCache;

	private bool _CameraOptionInited;

	private Aki.TDConfigMgr.Action.IUiOperationType _UiOptionCache;

	private bool _UiOptionInited;

	private Aki.TDConfigMgr.Action.ISceneInteractionOperationType _SceneInteractionOptionCache;

	private bool _SceneInteractionOptionInited;

	public override EPlayerOperationType Type => (EPlayerOperationType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.IMoveOperationType MoveOption
	{
		get
		{
			if (_MoveOptionInited)
			{
				return _MoveOptionCache;
			}
			_MoveOptionInited = true;
			_MoveOptionCache = ActionReadHelper.ReadIClientDisableModulePlayerOperation_MoveOption(Instance);
			return _MoveOptionCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ISkillOperationType SkillOption
	{
		get
		{
			if (_SkillOptionInited)
			{
				return _SkillOptionCache;
			}
			_SkillOptionInited = true;
			_SkillOptionCache = ActionReadHelper.ReadIClientDisableModulePlayerOperation_SkillOption(Instance);
			return _SkillOptionCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ICameraOperationType CameraOption
	{
		get
		{
			if (_CameraOptionInited)
			{
				return _CameraOptionCache;
			}
			_CameraOptionInited = true;
			_CameraOptionCache = ActionReadHelper.ReadIClientDisableModulePlayerOperation_CameraOption(Instance);
			return _CameraOptionCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IUiOperationType UiOption
	{
		get
		{
			if (_UiOptionInited)
			{
				return _UiOptionCache;
			}
			_UiOptionInited = true;
			_UiOptionCache = ActionReadHelper.ReadIClientDisableModulePlayerOperation_UiOption(Instance);
			return _UiOptionCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ISceneInteractionOperationType SceneInteractionOption
	{
		get
		{
			if (_SceneInteractionOptionInited)
			{
				return _SceneInteractionOptionCache;
			}
			_SceneInteractionOptionInited = true;
			_SceneInteractionOptionCache = ActionReadHelper.ReadIClientDisableModulePlayerOperation_SceneInteractionOption(Instance);
			return _SceneInteractionOptionCache;
		}
	}

	public static IClientDisableModulePlayerOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientDisableModulePlayerOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientDisableModulePlayerOperation
		{
			Instance = instance.Value
		};
	}
}
