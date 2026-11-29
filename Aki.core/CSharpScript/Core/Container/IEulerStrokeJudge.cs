using System.Collections.Generic;

namespace CSharpScript.Core.Container;

public interface IEulerStrokeJudge
{
	EEulerStrokeKind Kind { get; set; }

	bool CanDrawInOneStroke { get; set; }

	bool Connected { get; set; }

	List<int> OddNodeIds { get; set; }

	int? SuggestedStartId { get; set; }
}
