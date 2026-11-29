using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBeginFlowTemplateT
{
	public bool _Folded { get; set; }

	public List<IFlowActorUnitT> Actors { get; set; }

	public List<int> MontageIds { get; set; }

	public bool UseFreeCamera { get; set; }

	public bool IsSwitchMainRole { get; set; }

	public bool IsUseSeqFace { get; set; }

	public byte NullMask { get; set; }

	public IBeginFlowTemplateT()
	{
		_Folded = false;
		Actors = null;
		MontageIds = null;
		UseFreeCamera = false;
		IsSwitchMainRole = false;
		IsUseSeqFace = false;
		NullMask = 0;
	}
}
