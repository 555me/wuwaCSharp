using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerEnterClientTriggerDirT
{
	public ECondition Type { get; set; }

	public ECheckEnterClientTriggerTargetType TargetType { get; set; }

	public List<TCheckEnterTriggerDirTypeUnion> DirConfigs { get; set; }

	public byte NullMask { get; set; }

	public ICheckPlayerEnterClientTriggerDirT()
	{
		Type = ECondition.CompareVar;
		TargetType = ECheckEnterClientTriggerTargetType.Player;
		DirConfigs = null;
		NullMask = 0;
	}
}
