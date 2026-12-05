using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISlideConfig : ISportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISlideConfig Instance;

	public override ESportStateType Type => (ESportStateType)Instance.Type;

	public virtual int SlideId => Instance.SlideId;

	public static ISlideConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISlideConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISlideConfig
		{
			Instance = instance.Value
		};
	}
}
