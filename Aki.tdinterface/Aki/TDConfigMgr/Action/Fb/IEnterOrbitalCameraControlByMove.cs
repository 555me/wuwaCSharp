using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnterOrbitalCameraControlByMove : IEnterOrbitalCameraType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnterOrbitalCameraControlByMove Instance;

	public override EEnterOrbitalCameraType Type => (EEnterOrbitalCameraType)Instance.Type;

	public virtual string LevelSequence => Instance.LevelSequence;

	public virtual float BlendInTime => Instance.BlendInTime;

	public virtual float BlendOutTime => Instance.BlendOutTime;

	public virtual int BegEntity => Instance.BegEntity;

	public virtual int EndEntity => Instance.EndEntity;

	public static IEnterOrbitalCameraControlByMove Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnterOrbitalCameraControlByMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnterOrbitalCameraControlByMove
		{
			Instance = instance.Value
		};
	}
}
