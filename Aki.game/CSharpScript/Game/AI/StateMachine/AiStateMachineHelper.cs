using System.Text;

namespace CSharpScript.Game.AI.StateMachine;

public static class AiStateMachineHelper
{
	public static void AppendDepthSpace(StringBuilder outBuilder, int depth)
	{
		for (int i = 0; i < depth; i++)
		{
			outBuilder.Append("    ");
		}
	}
}
