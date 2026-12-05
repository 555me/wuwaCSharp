using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableSectionalCameraOperation : ICameraOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableSectionalCameraOperation Instance;

	public override ECameraOperationType Type => (ECameraOperationType)Instance.Type;

	public virtual bool? EnableRotate
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EnableRotate;
		}
	}

	public virtual bool? EnableZoom
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.EnableZoom;
		}
	}

	public static IEnableSectionalCameraOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableSectionalCameraOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableSectionalCameraOperation
		{
			Instance = instance.Value
		};
	}
}
