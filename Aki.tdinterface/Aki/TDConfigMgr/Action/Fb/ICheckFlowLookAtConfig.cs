using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICheckFlowLookAtConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICheckFlowLookAtConfig Instance;

	private PlayFlow? _FlowCache;

	private bool _FlowInited;

	private Aki.TDConfigMgr.Action.ICheckFlowLookAtTarget _TargetCache;

	private bool _TargetInited;

	private IEntityLookAtPerform? _EntityLookAtPerformCache;

	private bool _EntityLookAtPerformInited;

	public virtual PlayFlow Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			_FlowCache = PlayFlow.Create(Instance.Flow);
			return _FlowCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ICheckFlowLookAtTarget Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadICheckFlowLookAtConfig_Target(Instance);
			return _TargetCache;
		}
	}

	public virtual IEntityLookAtPerform? EntityLookAtPerform
	{
		get
		{
			if (_EntityLookAtPerformInited)
			{
				return _EntityLookAtPerformCache;
			}
			_EntityLookAtPerformInited = true;
			_EntityLookAtPerformCache = IEntityLookAtPerform.Create(Instance.EntityLookAtPerform);
			return _EntityLookAtPerformCache;
		}
	}

	public static ICheckFlowLookAtConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ICheckFlowLookAtConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckFlowLookAtConfig
		{
			Instance = instance.Value
		};
	}
}
