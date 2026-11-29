using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInteractOptionConfirmBox
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInteractOptionConfirmBox Instance;

	private Aki.TDConfigMgr.Action.IInteractionConfirmBoxType _TypeCache;

	private bool _TypeInited;

	public virtual Aki.TDConfigMgr.Action.IInteractionConfirmBoxType Type
	{
		get
		{
			if (_TypeInited)
			{
				return _TypeCache;
			}
			_TypeInited = true;
			_TypeCache = ActionReadHelper.ReadIInteractOptionConfirmBox_Type(Instance);
			return _TypeCache;
		}
	}

	public static IInteractOptionConfirmBox Create(Aki.UniverseEditor.Interface.Fbs.Action.IInteractOptionConfirmBox? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractOptionConfirmBox
		{
			Instance = instance.Value
		};
	}
}
