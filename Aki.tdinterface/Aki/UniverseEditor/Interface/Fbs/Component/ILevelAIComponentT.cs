using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelAIComponentT
{
	public bool Disabled { get; set; }

	public List<ILevelAIStateT> States { get; set; }

	public string BtTreeAsset { get; set; }

	public ICommonBtOverrideT CommonBtOverride { get; set; }

	public byte NullMask { get; set; }

	public ILevelAIComponentT()
	{
		Disabled = false;
		States = null;
		BtTreeAsset = null;
		CommonBtOverride = null;
		NullMask = 0;
	}
}
