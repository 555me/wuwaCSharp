using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISuperCatapult : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISuperCatapult Instance;

	private ICatapultParam? _ParamCache;

	private bool _ParamInited;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual ICatapultParam Param
	{
		get
		{
			if (_ParamInited)
			{
				return _ParamCache;
			}
			_ParamInited = true;
			_ParamCache = ICatapultParam.Create(Instance.Param);
			return _ParamCache;
		}
	}

	public static ISuperCatapult Create(Aki.UniverseEditor.Interface.Fbs.Action.ISuperCatapult? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISuperCatapult
		{
			Instance = instance.Value
		};
	}
}
