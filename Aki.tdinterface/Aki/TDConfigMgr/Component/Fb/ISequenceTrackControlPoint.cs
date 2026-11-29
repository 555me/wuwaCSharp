using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISequenceTrackControlPoint
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISequenceTrackControlPoint Instance;

	public virtual string Mark => Instance.Mark;

	public static ISequenceTrackControlPoint Create(Aki.UniverseEditor.Interface.Fbs.Component.ISequenceTrackControlPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISequenceTrackControlPoint
		{
			Instance = instance.Value
		};
	}
}
