using System.Collections.Generic;

public class SkillButtonDebugInfo
{
	public int EntityHandleId;

	public List<string> Button;

	public SkillButtonDebugInfo(int entityHandleId, List<string> button)
	{
		EntityHandleId = entityHandleId;
		Button = button;
	}
}
