using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class SpecialSkillXiaKongSummoned
{
	public EntityHandle? EntityHandle;

	public CharacterAnimationComponent? AnimComp;

	public void Init(EntityHandle entityHandle)
	{
		if (entityHandle.Valid && entityHandle.Entity != null)
		{
			EntityHandle = entityHandle;
			AnimComp = ((Entity)entityHandle.Entity).GetComponent<CharacterAnimationComponent>();
			EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
		}
	}

	public void Destroy()
	{
		if (EntityHandle?.Entity != null)
		{
			EventSystem.Instance.RemoveWithTarget((object)EntityHandle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		}
		EntityHandle = null;
		AnimComp = null;
	}

	private void OnRemoveEntity(ERemoveEntityType eRemoveEntityType, EntityHandle entityHandle)
	{
		Destroy();
	}
}
