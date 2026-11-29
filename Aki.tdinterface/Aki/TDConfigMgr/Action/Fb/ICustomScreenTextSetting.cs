using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICustomScreenTextSetting
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICustomScreenTextSetting Instance;

	public virtual bool? IsShowTextInfo
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsShowTextInfo;
		}
	}

	public virtual string? TidTextContent => Instance.TidTextContent;

	public virtual string? EdTidTextContent => null;

	public static ICustomScreenTextSetting Create(Aki.UniverseEditor.Interface.Fbs.Action.ICustomScreenTextSetting? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomScreenTextSetting
		{
			Instance = instance.Value
		};
	}
}
