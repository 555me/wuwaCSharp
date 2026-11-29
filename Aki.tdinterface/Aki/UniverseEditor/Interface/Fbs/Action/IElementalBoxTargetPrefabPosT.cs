namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IElementalBoxTargetPrefabPosT
{
	public EElementalBoxTargetPosType Type { get; set; }

	public string TargetKey { get; set; }

	public IElementalBoxTargetPrefabPosT()
	{
		Type = EElementalBoxTargetPosType.PrefabElementalBoxTargetPos;
		TargetKey = null;
	}
}
