using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHeadStyleVoiceOnly : IHeadStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHeadStyleVoiceOnly Instance;

	public override EHeadStyle Type => (EHeadStyle)Instance.Type;

	public virtual int WhoId => Instance.WhoId;

	public static IHeadStyleVoiceOnly Create(Aki.UniverseEditor.Interface.Fbs.Action.IHeadStyleVoiceOnly? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHeadStyleVoiceOnly
		{
			Instance = instance.Value
		};
	}
}
