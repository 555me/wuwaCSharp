using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetCameraAnim : ActionParams
{
	private ISetCameraAnim Instance;

	public virtual string CameraAnimDataAsset => Instance.CameraAnimDataAsset;

	public virtual float Speed => Instance.Speed;

	public virtual bool? UseNoise
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.UseNoise;
		}
	}

	public static SetCameraAnim Create(ISetCameraAnim? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetCameraAnim
		{
			Instance = instance.Value
		};
	}
}
