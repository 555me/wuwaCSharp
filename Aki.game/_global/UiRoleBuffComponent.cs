using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class UiRoleBuffComponent : UiModelBuffComponent
{
	private UiRoleDataComponent? RoleDataComponent;

	protected override void OnInit()
	{
		base.OnInit();
		RoleDataComponent = Owner.CheckGetComponent<UiRoleDataComponent>();
	}

	protected override void OnStart()
	{
		base.OnStart();
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnRoleMeshLoadComplete);
		EventSystem.Instance.AddWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnBeforeUiModelLoadStart);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnRoleMeshLoadComplete);
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnBeforeUiModelLoadStart);
		base.OnEnd();
	}

	private void OnBeforeUiModelLoadStart()
	{
		RemoveAllBuffId();
	}

	private void OnRoleMeshLoadComplete()
	{
		int roleDataId = RoleDataComponent.RoleDataId;
		List<long> equippedBuffsByRoleId = BuffItemModel.Instance.GetEquippedBuffsByRoleId(roleDataId);
		if (equippedBuffsByRoleId == null || equippedBuffsByRoleId.Count == 0)
		{
			return;
		}
		foreach (long item in equippedBuffsByRoleId)
		{
			AddBuffByBuffId(item);
		}
	}
}
