using System;
using CSharpScript.Game.Module.EffectSave;
using UnrealEngine;

public class BulletLogicEffectSave : BulletLogicController<LogicDataEffectSave, object>
{
	public BulletLogicEffectSave(LogicDataEffectSave logicController, Entity bullet)
		: base(logicController, bullet)
	{
	}

	public override void BulletLogicAction(object? param = null)
	{
		if (ObjectUtils.SoftObjectReferenceValid<UEffectModelBase>(LogicController.Effect))
		{
			EffectSaveController.Instance.MarkEffectSave(((FSoftObjectPtr)LogicController.Effect).ToAssetPathName(), (IVector)(object)Bullet.GetBulletInfo().GetActorLocation(), (IRotator)(object)Bullet.GetBulletInfo().GetActorRotation());
		}
		else
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)21, "配置路径错了", new ReadOnlySpan<(string, object)>(("子弹ID", (object)Bullet.GetBulletInfo().BulletRowName)));
		}
	}
}
