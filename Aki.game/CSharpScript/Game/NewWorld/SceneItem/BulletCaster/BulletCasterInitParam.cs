using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.SceneItem.BulletCaster;

public class BulletCasterInitParam(Entity ownerEntity, IBatchBulletCaster casterConfig, Transform casterRelTransform, long bulletContextId, string warningEffect)
{
	public Entity OwnerEntity = ownerEntity;

	public IBatchBulletCaster CasterConfig = casterConfig;

	public Transform CasterRelTransform = casterRelTransform;

	public long BulletContextId = bulletContextId;

	public string WarningEffect = warningEffect;
}
