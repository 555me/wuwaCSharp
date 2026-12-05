using System.Collections.Generic;

public interface IQuestTreeNodeUnlockCondition
{
	bool IsFinished { get; }

	string Text { get; }

	int HelpId { get; }

	List<object> TextParam { get; }

	bool HasGoto { get; }

	void Goto();
}
