namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowDefineNpcGroupPerformT
{
	public TFlowDefineNpcGroupPerformTypeUnion PerformType { get; set; }

	public IFlowDefineNpcGroupPerformT()
	{
		PerformType = null;
	}
}
