using Aki.Config;
using UnrealEngine;

public class PersonalCardItem : PersonalCardBaseItem
{
	private bool IsOtherCardItem;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((3, typeof(UUIItem)));
		ComponentRegisterInfos.Add((4, typeof(UUIItem)));
	}

	public override void Refresh(PersonalCardData data, bool isSelected, int gridIndex)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		base.Refresh(data, isSelected, gridIndex);
		UUIItem? item = GetItem(3);
		UUIItem item2 = GetItem(4);
		PersonalController instance = PersonalController.Instance;
		BackgroundCard value = CardConfig.Value;
		item.SetUIActive(instance.CheckCardIsUsing(value.Id) && !IsOtherCardItem);
		item2.SetUIActive(!data.IsUnLock);
	}

	public void SetIsOtherCardItem(bool isOther)
	{
		IsOtherCardItem = isOther;
	}
}
