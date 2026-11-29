using System;
using System.Collections.Generic;
using UnrealEngine;

public class PhantomGridItem : SyncGridProxyAbstract<PhantomInteractEditGridViewModel>
{
	private PhantomInteractGridMediumItemGrid? GridItem;

	public Action<IPhantomInteractGridViewModel, int> OnClickCb;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIExtendToggle)) };
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		UUIItem val = ((extendToggle != null) ? ((ULGUIBehaviour)extendToggle).GetRootComponent() : null);
		GridItem = new PhantomInteractGridMediumItemGrid();
		GridItem.CreateThenShowByActor(((UActorComponent)val).GetOwner());
		GridItem.SetOnClickCallBack((IPhantomInteractGridViewModel data, int gridIndex) =>
		{
			OnClickCb(data, gridIndex);
		});
	}

	public override void Refresh(PhantomInteractEditGridViewModel data)
	{
		if (data != null)
		{
			if (data.IsSelected && PhantomInteractModel.Instance.CheckPhantomInteractUnlockRedDot(data.MonsterId))
			{
				PhantomInteractModel.Instance.SetPhantomInteractUnlockRedDot(data.MonsterId, value: false);
			}
			GridItem.Refresh(data, select: false, GridIndex);
			SetToggleState(data.IsSelected);
		}
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, true);
	}
}
