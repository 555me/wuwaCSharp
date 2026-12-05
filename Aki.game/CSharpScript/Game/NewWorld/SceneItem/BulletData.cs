using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class BulletData
{
	public int? BulletEntityId;

	public ISceneBulletGroup? BulletGroup;

	public Transform? BulletTransform;

	public BulletData(ISceneBulletGroup bullet, Transform trans)
	{
		BulletGroup = bullet;
		BulletTransform = trans;
	}
}
