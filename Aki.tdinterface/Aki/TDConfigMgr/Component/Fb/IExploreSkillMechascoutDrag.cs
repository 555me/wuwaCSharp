using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExploreSkillMechascoutDrag : IExploreSkillInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillMechascoutDrag Instance;

	private Aki.TDConfigMgr.Component.IMechascoutDragTypeBase _DragTypeCache;

	private bool _DragTypeInited;

	private List<int> _TriggerPointListCache;

	private bool _TriggerPointListInited;

	private List<ActionInfo>? _FinishedActionsCache;

	private bool _FinishedActionsInited;

	public override EExploreSkillInteractType Type => (EExploreSkillInteractType)Instance.Type;

	public virtual Aki.TDConfigMgr.Component.IMechascoutDragTypeBase DragType
	{
		get
		{
			if (_DragTypeInited)
			{
				return _DragTypeCache;
			}
			_DragTypeInited = true;
			_DragTypeCache = ComponentReadHelper.ReadIExploreSkillMechascoutDrag_DragType(Instance);
			return _DragTypeCache;
		}
	}

	public virtual List<int> TriggerPointList
	{
		get
		{
			if (_TriggerPointListInited)
			{
				return _TriggerPointListCache;
			}
			_TriggerPointListInited = true;
			int triggerPointListLength = Instance.TriggerPointListLength;
			_TriggerPointListCache = new List<int>(triggerPointListLength);
			for (int i = 0; i < triggerPointListLength; i++)
			{
				_TriggerPointListCache.Add(Instance.TriggerPointList(i));
			}
			return _TriggerPointListCache;
		}
	}

	public virtual List<ActionInfo>? FinishedActions
	{
		get
		{
			if (_FinishedActionsInited)
			{
				return _FinishedActionsCache;
			}
			_FinishedActionsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int finishedActionsLength = Instance.FinishedActionsLength;
			_FinishedActionsCache = new List<ActionInfo>(finishedActionsLength);
			for (int i = 0; i < finishedActionsLength; i++)
			{
				_FinishedActionsCache.Add(ActionInfo.Create(Instance.FinishedActions(i)));
			}
			return _FinishedActionsCache;
		}
	}

	public static IExploreSkillMechascoutDrag Create(Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillMechascoutDrag? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExploreSkillMechascoutDrag
		{
			Instance = instance.Value
		};
	}
}
