using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowTemplateMode
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowTemplateMode Instance;

	public virtual int Id => Instance.Id;

	public virtual int CameraId => Instance.CameraId;

	public static IFlowTemplateMode Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowTemplateMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowTemplateMode
		{
			Instance = instance.Value
		};
	}
}
