namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsGramophonePlayingMusicT
{
	public ECondition Type { get; set; }

	public int TargetGramophone { get; set; }

	public IGramophoneCheckConditionT CheckCondition { get; set; }

	public ICheckIsGramophonePlayingMusicT()
	{
		Type = ECondition.CompareVar;
		TargetGramophone = 0;
		CheckCondition = null;
	}
}
