public class BulletActionInfoSummonBullet(EBulletAction type) : BulletActionInfoBase(type)
{
	public EBulletChildrenType? ChildrenType;

	public Entity? Victim;

	public bool IsStayInCharacter;

	public Vector? ParentImpactPoint;

	public Vector? ParentLastPosition;

	public bool CreateOnAuthority = true;

	public override void Clear()
	{
		ChildrenType = null;
		Victim = null;
		IsStayInCharacter = false;
		ParentImpactPoint = null;
		ParentLastPosition = null;
	}
}
