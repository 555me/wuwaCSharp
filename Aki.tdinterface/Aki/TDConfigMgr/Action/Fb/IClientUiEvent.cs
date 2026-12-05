using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientUiEvent : IClientEventTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientUiEvent Instance;

	private Aki.TDConfigMgr.Action.IClientEventUi _UiCache;

	private bool _UiInited;

	public override EClientEventTarget Type => (EClientEventTarget)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.IClientEventUi Ui
	{
		get
		{
			if (_UiInited)
			{
				return _UiCache;
			}
			_UiInited = true;
			_UiCache = ActionReadHelper.ReadIClientUiEvent_Ui(Instance);
			return _UiCache;
		}
	}

	public static IClientUiEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientUiEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientUiEvent
		{
			Instance = instance.Value
		};
	}
}
