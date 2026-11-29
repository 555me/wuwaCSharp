using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRenderBeforeYourEyesSceneReveal : IRenderSpecifiedRangeType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRenderBeforeYourEyesSceneReveal Instance;

	private ITargetEntityType _CenterTargetCache;

	private bool _CenterTargetInited;

	private List<IRenderStateRadiusConfig> _StateRadiusConfigsCache;

	private bool _StateRadiusConfigsInited;

	public override ERenderSpecifiedRangeType Type => (ERenderSpecifiedRangeType)Instance.Type;

	public virtual ITargetEntityType CenterTarget
	{
		get
		{
			if (_CenterTargetInited)
			{
				return _CenterTargetCache;
			}
			_CenterTargetInited = true;
			_CenterTargetCache = ComponentReadHelper.ReadIRenderBeforeYourEyesSceneReveal_CenterTarget(Instance);
			return _CenterTargetCache;
		}
	}

	public virtual List<IRenderStateRadiusConfig> StateRadiusConfigs
	{
		get
		{
			if (_StateRadiusConfigsInited)
			{
				return _StateRadiusConfigsCache;
			}
			_StateRadiusConfigsInited = true;
			int stateRadiusConfigsLength = Instance.StateRadiusConfigsLength;
			_StateRadiusConfigsCache = new List<IRenderStateRadiusConfig>(stateRadiusConfigsLength);
			for (int i = 0; i < stateRadiusConfigsLength; i++)
			{
				_StateRadiusConfigsCache.Add(IRenderStateRadiusConfig.Create(Instance.StateRadiusConfigs(i)));
			}
			return _StateRadiusConfigsCache;
		}
	}

	public static IRenderBeforeYourEyesSceneReveal Create(Aki.UniverseEditor.Interface.Fbs.Component.IRenderBeforeYourEyesSceneReveal? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRenderBeforeYourEyesSceneReveal
		{
			Instance = instance.Value
		};
	}
}
