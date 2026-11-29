using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrackEffectAutoChange : ITrackEffectType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrackEffectAutoChange Instance;

	public override ETrackEffectType Type => (ETrackEffectType)Instance.Type;

	public virtual int EnterRange => Instance.EnterRange;

	public virtual int LeaveRange => Instance.LeaveRange;

	public static ITrackEffectAutoChange Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrackEffectAutoChange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrackEffectAutoChange
		{
			Instance = instance.Value
		};
	}
}
