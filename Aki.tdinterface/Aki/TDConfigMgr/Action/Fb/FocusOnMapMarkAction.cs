using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FocusOnMapMarkAction : ActionParams
{
	private IFocusOnMapMarkAction Instance;

	private Aki.TDConfigMgr.Action.IFocusOnMapMark _MapMarkTypeCache;

	private bool _MapMarkTypeInited;

	public virtual Aki.TDConfigMgr.Action.IFocusOnMapMark MapMarkType
	{
		get
		{
			if (_MapMarkTypeInited)
			{
				return _MapMarkTypeCache;
			}
			_MapMarkTypeInited = true;
			_MapMarkTypeCache = ActionReadHelper.ReadFocusOnMapMarkAction_MapMarkType(Instance);
			return _MapMarkTypeCache;
		}
	}

	public static FocusOnMapMarkAction Create(IFocusOnMapMarkAction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FocusOnMapMarkAction
		{
			Instance = instance.Value
		};
	}
}
