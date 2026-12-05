using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueEndingCollectionItem : GridProxyAbstract<IRogueEndingItemParam>
{
	private IRogueEndingItemParam? Config;

	public Action<int>? OnItemClickCall;

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.RogueResEndingRedDotUpdate, (Action)RefreshEndingRedDot);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.RogueResEndingRedDotUpdate, (Action)RefreshEndingRedDot);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITextureTransitionComponent)),
			(2, typeof(UUIArtText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBtn)) };
	}

	public override void Refresh(IRogueEndingItemParam data, bool isSelected, int gridIndex)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		Config = data;
		int index = Config.Index;
		string text = ((index >= 10) ? index.ToString() : $"0{index}");
		UUIArtText? artText = GetArtText(2);
		if (artText != null)
		{
			artText.SetText(text);
		}
		RogueResEnd value = ConfigRogueResEndById.GetConfig(Config.ConfigId, true).Value;
		string text2 = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? value.CGF : value.CGM);
		if (!StringUtils.IsBlank(text2) && data.IsUnlock)
		{
			UUITextureTransitionComponent? uiTextureTransitionComponent = GetUiTextureTransitionComponent(1);
			if (uiTextureTransitionComponent != null)
			{
				((ULGUIBehaviour)uiTextureTransitionComponent).RootUIComp.Get().SetUIActive(true);
			}
			SetTextureTransitionByPath(text2, GetUiTextureTransitionComponent(1), (EUISelectableSelectionState)5);
		}
		else
		{
			UUITextureTransitionComponent? uiTextureTransitionComponent2 = GetUiTextureTransitionComponent(1);
			if (uiTextureTransitionComponent2 != null)
			{
				((ULGUIBehaviour)uiTextureTransitionComponent2).RootUIComp.Get().SetUIActive(false);
			}
		}
		string textStringId = (data.IsUnlock ? value.Title : "RogueRes_CollectionEventLock");
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textStringId);
		RogueResDungeonConfig value2 = ConfigRogueResDungeonConfigById.GetConfig(value.InstId, true).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(4), value2.Title);
		SetRedDotActive();
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(!data.IsUnlock);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(!data.IsUnlock);
		}
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(!data.IsSubView);
		}
		if (!data.IsSubView)
		{
			Rotator val = Rotator.Create();
			val.Pitch = data.Rotation.Value;
			val.Yaw = 0f;
			val.Roll = -90f;
			AActor owner = ((UActorComponent)GetButton(0)).GetOwner();
			if (owner != null)
			{
				owner.K2_SetActorRotation(val.ToUeRotator(), false);
			}
		}
	}

	private void OnClickBtn()
	{
		if (OnItemClickCall != null)
		{
			OnItemClickCall(Config.ConfigId);
		}
	}

	private void SetRedDotActive()
	{
		if (Config.IsSubView)
		{
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		bool cacheEndingOpen = ActivityPermanentRogueModel.Instance.GetCacheEndingOpen(Config.ConfigId);
		bool isUnlock = Config.IsUnlock;
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive((!cacheEndingOpen & isUnlock) && Config.Rotation != 0f);
		}
	}

	private void RefreshEndingRedDot()
	{
		SetRedDotActive();
	}
}
