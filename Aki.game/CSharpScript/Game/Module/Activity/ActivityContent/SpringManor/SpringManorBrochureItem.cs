using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorBrochureItem : GridProxyAbstract<BrochureItemData>
{
	private Action<BrochureItemData?>? OnToggleCallBack;

	private Action<BrochureItemData?>? OnClickGetButtonCallBack;

	private BrochureItemData? Data;

	private UUITextureTransitionComponent? TextureTransitionComp;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClick)),
			(3, new Action(OnClickGetButton))
		};
	}

	protected override void OnStart()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnPlaySequenceEvent);
		}
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "Sequence_Brochure_Unlock" && Data != null)
		{
			Refresh(Data, isSelected: false, 0);
		}
	}

	private void OnClick()
	{
		if (OnToggleCallBack != null)
		{
			OnToggleCallBack(Data);
		}
	}

	private void OnClickGetButton()
	{
		if (OnClickGetButtonCallBack != null)
		{
			OnClickGetButtonCallBack(Data);
		}
	}

	public void SetToggleCallBack(Action<BrochureItemData?> callBack)
	{
		OnToggleCallBack = callBack;
	}

	public void SetClickGetButtonCallBack(Action<BrochureItemData?> callBack)
	{
		OnClickGetButtonCallBack = callBack;
	}

	public override void Refresh(BrochureItemData data, bool isSelected, int gridIndex)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		EBrochureState eBrochureState = data.State;
		if (eBrochureState == EBrochureState.Unlock && IsNeedPlayUnlockSequence(Data.ConfigId))
		{
			eBrochureState = EBrochureState.Lock;
		}
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBookItemById(data.ConfigId);
		if (!val.HasValue)
		{
			return;
		}
		bool flag = eBrochureState == EBrochureState.Lock;
		BookItem value;
		string text;
		if (!flag)
		{
			value = val.Value;
			text = value.UnlockIcon;
		}
		else
		{
			value = val.Value;
			text = value.LockIcon;
		}
		string path = text;
		TrySetTextureByPath(path, GetTexture(1));
		if (TextureTransitionComp == null)
		{
			UActorComponent componentByClass = ((UActorComponent)GetTexture(1)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITextureTransitionComponent.StaticClass()));
			TextureTransitionComp = (UUITextureTransitionComponent?)(object)((componentByClass is UUITextureTransitionComponent) ? componentByClass : null);
		}
		SetTextureTransitionByPath(path, TextureTransitionComp, (EUISelectableSelectionState)5);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(eBrochureState == EBrochureState.Unlock);
			}
		}
		if (flag)
		{
			value = val.Value;
			bool flag2 = !string.IsNullOrEmpty(value.GuideTitle);
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				string text3;
				if (!flag2)
				{
					value = val.Value;
					text3 = value.DescriptionTitle;
				}
				else
				{
					value = val.Value;
					text3 = value.GuideTitle;
				}
				text2.ShowTextNew(text3);
			}
		}
		else
		{
			UUIText? text4 = GetText(5);
			if (text4 != null)
			{
				value = val.Value;
				text4.ShowTextNew(value.DescriptionTitle);
			}
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath($"SP_BrochureSort0{data.Index + 1}");
		SetSpriteByPath(resourcePath, GetSprite(4), setSize: false);
		PlayRewardSequence(eBrochureState == EBrochureState.Unlock);
	}

	private void PlayRewardSequence(bool isPlay)
	{
		if (isPlay)
		{
			SequencePlayer?.PlayLevelSequenceByName("Gift_Loop");
		}
		else
		{
			SequencePlayer?.StopSequenceByKey("Gift_Loop");
		}
	}

	private bool IsNeedPlayUnlockSequence(int configId)
	{
		HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.SpringManorBrochureUnlockSequencePlayed);
		if (player != null && player.Contains(configId))
		{
			return false;
		}
		return true;
	}

	public void CheckPlayUnlockSequence()
	{
		if (Data != null && Data.State == EBrochureState.Unlock)
		{
			HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.SpringManorBrochureUnlockSequencePlayed) ?? new HashSet<int>();
			if (!hashSet.Contains(Data.ConfigId))
			{
				hashSet.Add(Data.ConfigId);
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.SpringManorBrochureUnlockSequencePlayed, hashSet);
				SequencePlayer?.PlayLevelSequenceByName("Unlock");
			}
		}
	}
}
