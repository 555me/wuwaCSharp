using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkItemStyleSceneUiSubtitle : ITalkItemStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemStyleSceneUiSubtitle Instance;

	private Aki.TDConfigMgr.Action.ISceneUiSubtitleStyleBase _StyleCache;

	private bool _StyleInited;

	public override ETalkItemStyle Type => (ETalkItemStyle)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.ISceneUiSubtitleStyleBase Style
	{
		get
		{
			if (_StyleInited)
			{
				return _StyleCache;
			}
			_StyleInited = true;
			_StyleCache = ActionReadHelper.ReadITalkItemStyleSceneUiSubtitle_Style(Instance);
			return _StyleCache;
		}
	}

	public static ITalkItemStyleSceneUiSubtitle Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemStyleSceneUiSubtitle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkItemStyleSceneUiSubtitle
		{
			Instance = instance.Value
		};
	}
}
