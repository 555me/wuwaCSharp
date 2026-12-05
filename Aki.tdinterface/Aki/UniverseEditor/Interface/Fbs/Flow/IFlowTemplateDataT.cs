using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public class IFlowTemplateDataT
{
	public int TemplateId { get; set; }

	public string Name { get; set; }

	public List<IPosAT> ActorDataArray { get; set; }

	public List<ICameraParamT> CameraParamMap { get; set; }

	public IFlowTemplateDataT()
	{
		TemplateId = 0;
		Name = null;
		ActorDataArray = null;
		CameraParamMap = null;
	}
}
