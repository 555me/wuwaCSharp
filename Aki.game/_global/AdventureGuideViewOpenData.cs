using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Ui;

public class AdventureGuideViewOpenData
{
	public EUiTabViewName? OpenTabViewName;

	public int? OpenParam;

	public ERoleTeachingTab RoleTeachingTab;

	public int[] NewSoundDetectTracingIdList = new int[0];

	public bool SkipAdventureManualRequest;

	public int? JumpToGridId;
}
