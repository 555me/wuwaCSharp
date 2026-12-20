using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AdjustRadioSystem : ActionParams
{
	private IAdjustRadioSystem Instance;

	private Aki.TDConfigMgr.Action.IRadioSystemAdjust _TypeCache;

	private bool _TypeInited;

	public virtual Aki.TDConfigMgr.Action.IRadioSystemAdjust Type
	{
		get
		{
			if (_TypeInited)
			{
				return _TypeCache;
			}
			_TypeInited = true;
			_TypeCache = ActionReadHelper.ReadAdjustRadioSystem_Type(Instance);
			return _TypeCache;
		}
	}

	public static AdjustRadioSystem Create(IAdjustRadioSystem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AdjustRadioSystem
		{
			Instance = instance.Value
		};
	}
}
