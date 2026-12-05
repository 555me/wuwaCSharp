namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbAdjustPosPreferenceT
{
	public ESystemVarName Type { get; set; }

	public IBvbAdjustPosPreferenceT()
	{
		Type = ESystemVarName.CommonHotFixVar;
	}
}
