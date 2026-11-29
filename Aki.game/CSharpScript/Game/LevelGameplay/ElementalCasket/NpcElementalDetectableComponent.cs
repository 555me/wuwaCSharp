namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class NpcElementalDetectableComponent : BaseElementalDetectableComponent
{
	public override bool NeedClearInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;
}
