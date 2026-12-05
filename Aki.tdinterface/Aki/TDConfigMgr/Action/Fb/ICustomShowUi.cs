using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICustomShowUi
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICustomShowUi Instance;

	private ICustomScreenTextSetting? _TextSettingCache;

	private bool _TextSettingInited;

	public virtual ICustomScreenTextSetting? TextSetting
	{
		get
		{
			if (_TextSettingInited)
			{
				return _TextSettingCache;
			}
			_TextSettingInited = true;
			_TextSettingCache = ICustomScreenTextSetting.Create(Instance.TextSetting);
			return _TextSettingCache;
		}
	}

	public virtual bool? IsHideCircle
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsHideCircle;
		}
	}

	public static ICustomShowUi Create(Aki.UniverseEditor.Interface.Fbs.Action.ICustomShowUi? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomShowUi
		{
			Instance = instance.Value
		};
	}
}
