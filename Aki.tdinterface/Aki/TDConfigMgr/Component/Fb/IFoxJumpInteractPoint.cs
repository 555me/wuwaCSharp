using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFoxJumpInteractPoint : IExploreSkillInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFoxJumpInteractPoint Instance;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	private Aki.TDConfigMgr.Component.IFoxJumpInteractPointRelationType _PositionConfigCache;

	private bool _PositionConfigInited;

	public override EExploreSkillInteractType Type => (EExploreSkillInteractType)Instance.Type;

	public virtual int LockConfigId => Instance.LockConfigId;

	public virtual List<ActionInfo> Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			int actionsLength = Instance.ActionsLength;
			_ActionsCache = new List<ActionInfo>(actionsLength);
			for (int i = 0; i < actionsLength; i++)
			{
				_ActionsCache.Add(ActionInfo.Create(Instance.Actions(i)));
			}
			return _ActionsCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IFoxJumpInteractPointRelationType PositionConfig
	{
		get
		{
			if (_PositionConfigInited)
			{
				return _PositionConfigCache;
			}
			_PositionConfigInited = true;
			_PositionConfigCache = ComponentReadHelper.ReadIFoxJumpInteractPoint_PositionConfig(Instance);
			return _PositionConfigCache;
		}
	}

	public static IFoxJumpInteractPoint Create(Aki.UniverseEditor.Interface.Fbs.Component.IFoxJumpInteractPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFoxJumpInteractPoint
		{
			Instance = instance.Value
		};
	}
}
