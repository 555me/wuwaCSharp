using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class MotorcycleMusicSortItem : DragSortGridAbstract<int>
{
	private class ESortItemComponents
	{
		public const int Item = 0;

		public const int TogList = 1;

		public const int TxtName1 = 2;

		public const int TxtName2 = 3;

		public const int PanelItem = 4;

		public const int DragItem = 5;
	}

	protected override UUIDraggableComponent? GetDraggableComp()
	{
		return GetDraggable(5);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIDraggableComponent))
		};
	}

	protected override void OnStartImplement()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)(() => false));
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = PhonographConfig.Instance?.GetMusicById(data);
		if (!val.HasValue)
		{
			return;
		}
		UUIText? text = GetText(2);
		PhonographMusic value;
		if (text != null)
		{
			value = val.Value;
			text.ShowTextNew(value.Title);
		}
		value = val.Value;
		if (value.GetAlbumArray().Length != 0)
		{
			PhonographConfig instance = PhonographConfig.Instance;
			Nullable val2;
			if (instance == null)
			{
				val2 = null;
			}
			else
			{
				value = val.Value;
				val2 = instance.GetMusicAlbumById(value.GetAlbumArray()[0]);
			}
			Nullable val3 = val2;
			if (val3.HasValue)
			{
				UUIText? text2 = GetText(3);
				PhonographAlbum value2 = val3.Value;
				text2.ShowTextNew(value2.Title);
			}
		}
	}
}
