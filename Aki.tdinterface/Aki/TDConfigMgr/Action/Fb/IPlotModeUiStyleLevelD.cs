using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlotModeUiStyleLevelD : IPlotModeUiStyleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlotModeUiStyleLevelD Instance;

	private Aki.TDConfigMgr.Action.IUiStyleBaseOfLevelD _UiStyleCache;

	private bool _UiStyleInited;

	public override EPlotModeUiStyleType Type => (EPlotModeUiStyleType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.IUiStyleBaseOfLevelD UiStyle
	{
		get
		{
			if (_UiStyleInited)
			{
				return _UiStyleCache;
			}
			_UiStyleInited = true;
			_UiStyleCache = ActionReadHelper.ReadIPlotModeUiStyleLevelD_UiStyle(Instance);
			return _UiStyleCache;
		}
	}

	public static IPlotModeUiStyleLevelD Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlotModeUiStyleLevelD? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlotModeUiStyleLevelD
		{
			Instance = instance.Value
		};
	}
}
