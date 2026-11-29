using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnableTakePhotoClip : ActionParams
{
	private IEnableTakePhotoClip Instance;

	public virtual bool Enable => Instance.Enable;

	public static EnableTakePhotoClip Create(IEnableTakePhotoClip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnableTakePhotoClip
		{
			Instance = instance.Value
		};
	}
}
