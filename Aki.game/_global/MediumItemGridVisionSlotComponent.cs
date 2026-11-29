using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class MediumItemGridVisionSlotComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int OneStateASprite = 0;

		public const int OneStateBSprite = 1;

		public const int OneStateCSprite = 2;

		public const int OneStateDSprite = 3;

		public const int TwoStateASprite = 4;

		public const int TwoStateBSprite = 5;

		public const int TwoStateCSprite = 6;

		public const int TwoStateDSprite = 7;

		public const int ThreeStateASprite = 8;

		public const int ThreeStateBSprite = 9;

		public const int ThreeStateCSprite = 10;

		public const int ThreeStateDSprite = 11;
	}

	private const int UNLOCK_AND_HAVE_PROP_INDEX = 0;

	private const int UNLOCK_AND_NO_PROP_INDEX = 1;

	private const int PREVIEW_UNLOCK_INDEX = 2;

	private const int LOCK_INDEX = 3;

	private const int STATE_COUNT = 4;

	private const int STATE_SLOT_COUNT = 3;

	private UUISprite[][] SlotSpriteList = new UUISprite[0][];

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemVisionStateA";
	}

	protected override void OnActivate()
	{
		SlotSpriteList = new UUISprite[3][]
		{
			new UUISprite[4]
			{
				GetSprite(0),
				GetSprite(1),
				GetSprite(2),
				GetSprite(3)
			},
			new UUISprite[4]
			{
				GetSprite(4),
				GetSprite(5),
				GetSprite(6),
				GetSprite(7)
			},
			new UUISprite[4]
			{
				GetSprite(8),
				GetSprite(9),
				GetSprite(10),
				GetSprite(11)
			}
		};
	}

	protected override void OnDeactivate()
	{
		SlotSpriteList = new UUISprite[0][];
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is EMediumItemGridVisionSlotState[] array))
		{
			SetActive(visibility: false);
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			EMediumItemGridVisionSlotState? state = ((i < array.Length) ? new EMediumItemGridVisionSlotState?(array[i]) : ((EMediumItemGridVisionSlotState?)null));
			SetState(i, state);
		}
		SetActive(visibility: true);
	}

	private void SetState(int slotIndex, EMediumItemGridVisionSlotState? state)
	{
		if (slotIndex >= SlotSpriteList.Length)
		{
			return;
		}
		UUISprite[] array = SlotSpriteList[slotIndex];
		if (array == null || array.Length < 4)
		{
			return;
		}
		if (!state.HasValue)
		{
			UUISprite[] array2 = array;
			foreach (UUISprite obj in array2)
			{
				if (obj != null)
				{
					((UUIItem)obj).SetUIActive(false);
				}
			}
			return;
		}
		switch (state.Value)
		{
		case EMediumItemGridVisionSlotState.Lock:
		{
			UUISprite obj14 = array[0];
			if (obj14 != null)
			{
				((UUIItem)obj14).SetUIActive(false);
			}
			UUISprite obj15 = array[1];
			if (obj15 != null)
			{
				((UUIItem)obj15).SetUIActive(false);
			}
			UUISprite obj16 = array[2];
			if (obj16 != null)
			{
				((UUIItem)obj16).SetUIActive(false);
			}
			UUISprite obj17 = array[3];
			if (obj17 != null)
			{
				((UUIItem)obj17).SetUIActive(true);
			}
			break;
		}
		case EMediumItemGridVisionSlotState.PreviewUnLock:
		{
			UUISprite obj6 = array[0];
			if (obj6 != null)
			{
				((UUIItem)obj6).SetUIActive(false);
			}
			UUISprite obj7 = array[1];
			if (obj7 != null)
			{
				((UUIItem)obj7).SetUIActive(false);
			}
			UUISprite obj8 = array[2];
			if (obj8 != null)
			{
				((UUIItem)obj8).SetUIActive(true);
			}
			UUISprite obj9 = array[3];
			if (obj9 != null)
			{
				((UUIItem)obj9).SetUIActive(false);
			}
			break;
		}
		case EMediumItemGridVisionSlotState.UnlockAndNoProp:
		{
			UUISprite obj10 = array[0];
			if (obj10 != null)
			{
				((UUIItem)obj10).SetUIActive(false);
			}
			UUISprite obj11 = array[1];
			if (obj11 != null)
			{
				((UUIItem)obj11).SetUIActive(true);
			}
			UUISprite obj12 = array[2];
			if (obj12 != null)
			{
				((UUIItem)obj12).SetUIActive(false);
			}
			UUISprite obj13 = array[3];
			if (obj13 != null)
			{
				((UUIItem)obj13).SetUIActive(false);
			}
			break;
		}
		case EMediumItemGridVisionSlotState.UnlockAndHaveProp:
		{
			UUISprite obj2 = array[0];
			if (obj2 != null)
			{
				((UUIItem)obj2).SetUIActive(true);
			}
			UUISprite obj3 = array[1];
			if (obj3 != null)
			{
				((UUIItem)obj3).SetUIActive(false);
			}
			UUISprite obj4 = array[2];
			if (obj4 != null)
			{
				((UUIItem)obj4).SetUIActive(false);
			}
			UUISprite obj5 = array[3];
			if (obj5 != null)
			{
				((UUIItem)obj5).SetUIActive(false);
			}
			break;
		}
		}
	}
}
