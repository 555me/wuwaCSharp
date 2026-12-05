using System;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class UiComponentUtil
{
	public static CSharpScript.Game.Module.RoleUi.StarItem? SetStarActiveNew(CSharpScript.Game.Module.RoleUi.StarItem[] starList, int currentCount, int? maxCount = null, bool showNextStar = true)
	{
		int num = starList.Length;
		int num2 = maxCount ?? num;
		CSharpScript.Game.Module.RoleUi.StarItem result = null;
		for (int i = 0; i < num; i++)
		{
			CSharpScript.Game.Module.RoleUi.StarItem starItem = starList[i];
			starItem.SetActive(i + 1 <= num2);
			if (i + 1 > num2)
			{
				continue;
			}
			starItem.SetImgStarOnActive(i < currentCount);
			if (showNextStar)
			{
				starItem.SetImgStarNextActive(i == currentCount);
				if (i == currentCount)
				{
					result = starItem;
				}
				starItem.SetImgStarOffActive(i > currentCount);
			}
			else
			{
				starItem.SetImgStarNextActive(active: false);
				starItem.SetImgStarOffActive(i >= currentCount);
				if (i == currentCount - 1)
				{
					result = starItem;
				}
			}
		}
		return result;
	}

	public static bool SetMoneyState(UUIText costText, UUIText ownText, int costNumber, int ownNumber)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		costText.SetText(costNumber.ToString(), true);
		bool flag = ownNumber >= costNumber;
		ownText.SetText(ownNumber.ToString(), true);
		bool flag2 = flag;
		Nullable val = ((UUIItem)ownText).changeColor;
		((UUIItem)ownText).SetChangeColor(flag2, ref val);
		((UUIItem)costText).useChangeColor = !flag;
		return flag;
	}

	public static void BindAudioEvent(UUISelectableComponent selectable)
	{
		UUISelectableComponent val = selectable;
		UUIButtonComponent val2 = (UUIButtonComponent)(object)((val is UUIButtonComponent) ? val : null);
		if (val2 != null)
		{
			val2.OnPostAudioStateEvent.Bind((Action<EButtonAudioStateTransferType, string>)((EButtonAudioStateTransferType state, string eventPath) =>
			{
				AudioController.Instance.PostSelectableAudioEvent(eventPath, ((UActorComponent)selectable).GetOwner());
			}));
			return;
		}
		UUISelectableComponent val3 = selectable;
		UUIExtendToggle val4 = (UUIExtendToggle)(object)((val3 is UUIExtendToggle) ? val3 : null);
		if (val4 != null)
		{
			val4.OnPostAudioStateEvent.Bind((Action<EToggleAudioTransitionState, string>)((EToggleAudioTransitionState state, string eventPath) =>
			{
				AudioController.Instance.PostSelectableAudioEvent(eventPath, ((UActorComponent)selectable).GetOwner());
			}));
		}
	}

	public static void UnBindAudioEventByName(string name)
	{
		AudioController.Instance.StopSelectableAudioEventByName(name);
	}

	public static void UnBindAudioEvent(UUISelectableComponent selectable)
	{
		AudioController.Instance.StopSelectableAudioEvent(((UActorComponent)selectable).GetOwner());
	}
}
