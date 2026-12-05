using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IPhotoTargetCaptureUiCustomPointsT
{
	public EPhotoTargetCaptureUiType Type { get; set; }

	public List<IVectorInfoT> Points { get; set; }

	public IPhotoTargetCaptureUiCustomPointsT()
	{
		Type = EPhotoTargetCaptureUiType.RequiredPointsCenter;
		Points = null;
	}
}
