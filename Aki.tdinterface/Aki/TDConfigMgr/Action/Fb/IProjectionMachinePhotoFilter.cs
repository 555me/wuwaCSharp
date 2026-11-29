using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IProjectionMachinePhotoFilter
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IProjectionMachinePhotoFilter Instance;

	public virtual float DefaultParam1 => Instance.DefaultParam1;

	public virtual float DefaultParam2 => Instance.DefaultParam2;

	public virtual float TargetParam1 => Instance.TargetParam1;

	public virtual float TargetParam2 => Instance.TargetParam2;

	public static IProjectionMachinePhotoFilter Create(Aki.UniverseEditor.Interface.Fbs.Action.IProjectionMachinePhotoFilter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IProjectionMachinePhotoFilter
		{
			Instance = instance.Value
		};
	}
}
