using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionHintText
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionHintText Instance;

	public virtual ETalkOptionHintTextStyle Style => (ETalkOptionHintTextStyle)Instance.Style;

	public virtual string TextKey => Instance.TextKey;

	public static ITalkOptionHintText Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionHintText? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionHintText
		{
			Instance = instance.Value
		};
	}
}
