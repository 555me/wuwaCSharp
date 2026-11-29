using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class UiRoleBuffPreviewComponent : UiModelBuffComponent
{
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
		List<long> currentPreviewItemBuffList = BuffItemModel.Instance.GetCurrentPreviewItemBuffList();
		if (currentPreviewItemBuffList == null || currentPreviewItemBuffList.Count == 0)
		{
			return;
		}
		foreach (long item in currentPreviewItemBuffList)
		{
			AddBuffByBuffId(item);
		}
	}
}
