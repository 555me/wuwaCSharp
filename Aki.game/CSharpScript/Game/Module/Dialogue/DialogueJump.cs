using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Dialogue;

public readonly struct DialogueJump
{
	public bool EndsDialogue { get; }

	public int TargetId { get; }

	private DialogueJump(bool endsDialogue, int targetId)
	{
		EndsDialogue = endsDialogue;
		TargetId = targetId;
	}

	public static DialogueJump? From(IEnumerable<ActionInfo>? actions)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		if (actions == null)
		{
			return null;
		}
		int? num = null;
		foreach (ActionInfo action in actions)
		{
			if (action == null || action.Disabled == true)
			{
				continue;
			}
			if ((int)action.Name == 33)
			{
				return new DialogueJump(endsDialogue: true, 0);
			}
			if (!num.HasValue && (int)action.Name == 39)
			{
				ActionParams val = action.Params;
				JumpTalk val2 = (JumpTalk)(object)((val is JumpTalk) ? val : null);
				if (val2 != null)
				{
					num = val2.TalkId;
				}
			}
		}
		if (!num.HasValue)
		{
			return null;
		}
		return new DialogueJump(endsDialogue: false, num.Value);
	}
}
