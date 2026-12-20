using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISceneTextGuideUi : ISceneTextTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISceneTextGuideUi Instance;

	private ISceneTextGuideUiScaleConfig? _ScaleConfigCache;

	private bool _ScaleConfigInited;

	private ISceneTextGuideUiContent? _ContentCache;

	private bool _ContentInited;

	public override ESceneTextType Type => (ESceneTextType)Instance.Type;

	public virtual ISceneTextGuideUiScaleConfig ScaleConfig
	{
		get
		{
			if (_ScaleConfigInited)
			{
				return _ScaleConfigCache;
			}
			_ScaleConfigInited = true;
			_ScaleConfigCache = ISceneTextGuideUiScaleConfig.Create(Instance.ScaleConfig);
			return _ScaleConfigCache;
		}
	}

	public virtual ISceneTextGuideUiContent Content
	{
		get
		{
			if (_ContentInited)
			{
				return _ContentCache;
			}
			_ContentInited = true;
			_ContentCache = ISceneTextGuideUiContent.Create(Instance.Content);
			return _ContentCache;
		}
	}

	public virtual int? EdGuideId => null;

	public static ISceneTextGuideUi Create(Aki.UniverseEditor.Interface.Fbs.Component.ISceneTextGuideUi? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneTextGuideUi
		{
			Instance = instance.Value
		};
	}
}
