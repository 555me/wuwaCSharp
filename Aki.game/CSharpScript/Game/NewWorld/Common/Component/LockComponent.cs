using System;
using Aki.Protocol;

namespace CSharpScript.Game.NewWorld.Common.Component;

public class LockComponent : EntityComponent
{
	private LevelTagComponent? LevelTagComponent;

	private CreatureDataComponent? CreatureDataComponent;

	private int CurLockTagId;

	public override bool NeedStartInternal => true;

	protected override bool OnStart()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected I4, but got Unknown
		LevelTagComponent = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		CreatureDataComponent = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		Nullable entityEnterComponentState = CreatureDataComponent.GetEntityEnterComponentState();
		if (entityEnterComponentState.HasValue)
		{
			switch (entityEnterComponentState)
			{
			case (EntranceState)0L:
				CurLockTagId = GameplayTagDefine.EGameplayTagId["物体.物体阶段.不可解锁"];
				break;
			case (EntranceState)1L:
				CurLockTagId = GameplayTagDefine.EGameplayTagId["物体.物体阶段.可解锁"];
				break;
			case (EntranceState)2L:
				CurLockTagId = GameplayTagDefine.EGameplayTagId["物体.物体阶段.已解锁"];
				break;
			default:
				CurLockTagId = GameplayTagDefine.EGameplayTagId["物体.物体阶段.不可解锁"];
				break;
			}
		}
		if (CurLockTagId == 0)
		{
			CurLockTagId = GameplayTagDefine.EGameplayTagId["物体.物体阶段.不可解锁"];
		}
		LevelTagComponent.AddTag(CurLockTagId);
		return true;
	}

	public void ChangeLockTag(int tagId)
	{
		int curLockTagId = CurLockTagId;
		CurLockTagId = tagId;
		LevelTagComponent.ChangeLocalLevelTag(CurLockTagId, curLockTagId);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		LockComponent lockComponent = (LockComponent)(object)componentTemplate;
		if (lockComponent.LevelTagComponent == null)
		{
			LevelTagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LevelTagComponent), "LevelTagComponent"))
		{
			return false;
		}
		if (lockComponent.CreatureDataComponent == null)
		{
			CreatureDataComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComponent), "CreatureDataComponent"))
		{
			return false;
		}
		CurLockTagId = lockComponent.CurLockTagId;
		return true;
	}
}
