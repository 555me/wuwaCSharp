namespace CSharpScript.Game.Module.BattleUi;

public class VisibleStateUtil : IStaticVariableResetter
{
	public static int SetVisible(int visibleState, bool bVisible, int type = 0)
	{
		if (bVisible)
		{
			return visibleState & ~(1 << type);
		}
		return visibleState | (1 << type);
	}

	public static bool GetVisible(int visibleState)
	{
		return visibleState == 0;
	}

	public static bool GetVisibleByType(int visibleState, int type)
	{
		return (visibleState & (1 << type)) == 0;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
	}
}
