using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPictureCaptionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPictureCaptionConfig Instance;

	private IUiAnimConfig? _UiAnimConfigCache;

	private bool _UiAnimConfigInited;

	public virtual string PictureCaption => Instance.PictureCaption;

	public virtual string? UiPrefabId => Instance.UiPrefabId;

	public virtual float Duration => Instance.Duration;

	public virtual IUiAnimConfig? UiAnimConfig
	{
		get
		{
			if (_UiAnimConfigInited)
			{
				return _UiAnimConfigCache;
			}
			_UiAnimConfigInited = true;
			_UiAnimConfigCache = IUiAnimConfig.Create(Instance.UiAnimConfig);
			return _UiAnimConfigCache;
		}
	}

	public static IPictureCaptionConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPictureCaptionConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPictureCaptionConfig
		{
			Instance = instance.Value
		};
	}
}
