using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IJigsawFoundationT
{
	public bool Disabled { get; set; }

	public int ModelId { get; set; }

	public IVectorInfoT PlaceOffset { get; set; }

	public List<IJigsawPieceMatchT> InitMatchList { get; set; }

	public TJigsawCompleteConditionUnion CompleteCondition { get; set; }

	public IJigsawCompletedConfigT CompletedConfig { get; set; }

	public IJigsawConfigT JigsawConfig { get; set; }

	public List<IJigsawItemMatchedConfigT> MatchedConfig { get; set; }

	public byte NullMask { get; set; }

	public IJigsawFoundationT()
	{
		Disabled = false;
		ModelId = 0;
		PlaceOffset = null;
		InitMatchList = null;
		CompleteCondition = null;
		CompletedConfig = null;
		JigsawConfig = null;
		MatchedConfig = null;
		NullMask = 0;
	}
}
