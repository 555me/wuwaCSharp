using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelChoiceData
{
	public string QuestionTextKey { get; }

	public IReadOnlyList<VisualNovelChoiceOption> Options { get; }

	public EVisualNovelOptionGroupType OptionGroupType
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public VisualNovelChoiceData(string questionTextKey, IReadOnlyList<VisualNovelChoiceOption> options, EVisualNovelOptionGroupType optionGroupType)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		QuestionTextKey = questionTextKey;
		Options = options;
		OptionGroupType = optionGroupType;
	}
}
