using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPhotoTargetComponentT
{
	public bool Disabled { get; set; }

	public List<IVectorInfoT> RequiredPoints { get; set; }

	public TPhotoTargetCaptureUiUnion TargetCapturePromptUi { get; set; }

	public List<int> RayCastIgnoreEntities { get; set; }

	public byte NullMask { get; set; }

	public IPhotoTargetComponentT()
	{
		Disabled = false;
		RequiredPoints = null;
		TargetCapturePromptUi = null;
		RayCastIgnoreEntities = null;
		NullMask = 0;
	}
}
