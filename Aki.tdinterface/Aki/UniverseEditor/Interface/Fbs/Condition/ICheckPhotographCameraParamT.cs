using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPhotographCameraParamT
{
	public ECondition Type { get; set; }

	public ECommonMatchType CheckType { get; set; }

	public List<TPhotographCameraCheckTypeUnion> CameraParam { get; set; }

	public ICheckPhotographCameraParamT()
	{
		Type = ECondition.CompareVar;
		CheckType = ECommonMatchType.MatchAll;
		CameraParam = null;
	}
}
