public class FightAssetManager
{
	public readonly OneOf<EntityAssetElement, PbEntityAssetElement> EntityAssetElement;

	public SkillAssetManager SkillAssetManager;

	public BulletAssetManager BulletAssetManager;

	public FightAssetManager(OneOf<EntityAssetElement, PbEntityAssetElement> entityAssetElement)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		EntityAssetElement = entityAssetElement;
		SkillAssetManager = new SkillAssetManager(this);
		BulletAssetManager = new BulletAssetManager(this);
	}

	public void Clear()
	{
		SkillAssetManager.Clear();
		BulletAssetManager.Clear();
	}
}
