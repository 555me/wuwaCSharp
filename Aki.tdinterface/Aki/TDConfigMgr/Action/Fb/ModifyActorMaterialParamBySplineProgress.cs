using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ModifyActorMaterialParamBySplineProgress : ActionParams
{
	private IModifyActorMaterialParamBySplineProgress Instance;

	private Aki.TDConfigMgr.Action.IModifyActorMaterialParamBySplineProgressConfig _ConfigCache;

	private bool _ConfigInited;

	public virtual Aki.TDConfigMgr.Action.IModifyActorMaterialParamBySplineProgressConfig Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadModifyActorMaterialParamBySplineProgress_Config(Instance);
			return _ConfigCache;
		}
	}

	public static ModifyActorMaterialParamBySplineProgress Create(IModifyActorMaterialParamBySplineProgress? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ModifyActorMaterialParamBySplineProgress
		{
			Instance = instance.Value
		};
	}
}
