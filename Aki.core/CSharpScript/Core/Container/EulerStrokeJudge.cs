using System.Collections.Generic;

namespace CSharpScript.Core.Container;

public class EulerStrokeJudge : IEulerStrokeJudge
{
	public required EEulerStrokeKind Kind { get; set; }

	public required bool CanDrawInOneStroke { get; set; }

	public required bool Connected { get; set; }

	public required List<int> OddNodeIds { get; set; }

	public int? SuggestedStartId { get; set; }
}
