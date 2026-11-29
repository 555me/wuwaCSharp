using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICutCameraTimeParams
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICutCameraTimeParams Instance;

	public virtual float CutStayTime => Instance.CutStayTime;

	public static ICutCameraTimeParams Create(Aki.UniverseEditor.Interface.Fbs.Action.ICutCameraTimeParams? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICutCameraTimeParams
		{
			Instance = instance.Value
		};
	}
}
