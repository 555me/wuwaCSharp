using System.Collections.Generic;

namespace CSharpScript.Game.Flow;

public interface IFlowListInfo
{
	int FlowGenId { get; set; }

	Dictionary<int, ITextConfig> Texts { get; set; }

	IFlowInfo[] Flows { get; set; }
}
