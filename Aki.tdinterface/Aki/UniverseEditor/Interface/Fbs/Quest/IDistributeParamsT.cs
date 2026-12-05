using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDistributeParamsT
{
	public int InformationViewCheck { get; set; }

	public IItemConfigT UseItem { get; set; }

	public byte NullMask { get; set; }

	public IDistributeParamsT()
	{
		InformationViewCheck = 0;
		UseItem = null;
		NullMask = 0;
	}
}
