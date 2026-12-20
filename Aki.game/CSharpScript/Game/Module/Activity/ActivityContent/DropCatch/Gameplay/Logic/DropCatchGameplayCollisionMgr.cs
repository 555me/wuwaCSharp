using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class DropCatchGameplayCollisionMgr(IGameplayLogicContext context) : DropCatchGameplayBaseMgr(context)
{
	private readonly List<int> TmpCollisionList = new List<int>();

	private readonly HashSet<int> CheckCollisionDropItemInstanceIds = new HashSet<int>();

	public override void Init()
	{
		TmpCollisionList.Clear();
		CheckCollisionDropItemInstanceIds.Clear();
	}

	public override void OnTick(float deltaTime)
	{
		UpdateCollisions();
	}

	private void UpdateCollisions()
	{
		IRoleInstance role = Context.GetGameplayRoleMgr().GetRole();
		if (role == null)
		{
			Log.Instance.Error((ELogModule)327, (ELogAuthor)88, "Role is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IDropCatchBounds bowlBounds = role.GetBowlBounds();
		IDropCatchBounds roleBounds = role.GetRoleBounds();
		TmpCollisionList.Clear();
		foreach (int checkCollisionDropItemInstanceId in CheckCollisionDropItemInstanceIds)
		{
			IDropItemInstance dropItem = Context.GetGameplayDropItemMgr().GetDropItem(checkCollisionDropItemInstanceId);
			if (dropItem != null)
			{
				IDropCatchBounds itemBounds = dropItem.GetItemBounds();
				if (CheckCollision(bowlBounds, itemBounds))
				{
					TmpCollisionList.Add(checkCollisionDropItemInstanceId);
				}
				else if (CheckCollision(roleBounds, itemBounds))
				{
					TmpCollisionList.Add(checkCollisionDropItemInstanceId);
				}
			}
		}
		foreach (int tmpCollision in TmpCollisionList)
		{
			Context.GetGameplayDropItemMgr().GetDropItem(tmpCollision)?.OnCollision(role);
		}
	}

	private bool CheckCollision(IDropCatchBounds collisionA, IDropCatchBounds collisionB)
	{
		if (collisionA.Left <= collisionB.Right && collisionA.Right >= collisionB.Left && collisionA.Bottom <= collisionB.Top)
		{
			return collisionA.Top >= collisionB.Bottom;
		}
		return false;
	}

	public void AddCheckCollisionDropItemInstanceId(int instanceId)
	{
		CheckCollisionDropItemInstanceIds.Add(instanceId);
	}

	public void RemoveCheckCollisionDropItemInstanceId(int instanceId)
	{
		CheckCollisionDropItemInstanceIds.Remove(instanceId);
	}
}
