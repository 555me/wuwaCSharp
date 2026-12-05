using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ArtemisDaysItem : GridProxyAbstract<IArtemisDayItemData>
{
	private class EComponents
	{
		public const int ToggleNode = 0;

		public const int MainContentNode = 1;

		public const int Completion = 2;

		public const int DayCountText = 3;

		public const int LockedState = 4;

		public const int DayCountTextBlack = 5;
	}

	private int Day;

	private bool LockState;

	private Action<int> ClickCallback = (int _) =>
	{
	};

	private readonly FColor RewardColor = FColor.FromHex("838383");

	private readonly FColor UnlockColor = FColor.FromHex("FFFFFF");

	private readonly FColor ChoseColor = FColor.FromHex("212224");

	private readonly FColor LockColor = FColor.FromHex("838383");

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIArtText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIArtText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClicked)) };
	}

	public override void Refresh(IArtemisDayItemData data, bool isSelected, int gridIndex)
	{
		if (data != null)
		{
			Day = data.Index;
			string text = $"0{data.Index + 1}";
			UUIArtText? artText = GetArtText(3);
			if (artText != null)
			{
				artText.SetText(text);
			}
			UUIArtText? artText2 = GetArtText(5);
			if (artText2 != null)
			{
				artText2.SetText(text);
			}
			UpdateState(data.State);
		}
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	public void UpdateState(EArtemisState? state)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		LockState = state == EArtemisState.Lock;
		bool flag = !LockState && Day == ArtemisActivityController.Instance.CurrentDayIndex;
		GetExtendToggle(0).bLockStateOnSelect = !LockState;
		GetItem(4).SetUIActive(LockState);
		SetDayCountColor(flag, state.GetValueOrDefault());
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(flag ? 1 : 0), false, false, false);
		}
		LoadMaterial(state == EArtemisState.Unlock);
	}

	private void SetDayCountColor(bool isSelected, EArtemisState state)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		bool flag = state == EArtemisState.Rewarded;
		bool flag2 = isSelected && state == EArtemisState.Unlock;
		UUIArtText? artText = GetArtText(3);
		if (artText != null)
		{
			((UUIItem)artText).SetUIActive(!flag2);
		}
		UUIArtText? artText2 = GetArtText(5);
		if (artText2 != null)
		{
			((UUIItem)artText2).SetUIActive(flag2);
		}
		((UUIItem)GetTexture(2)).SetUIActive(flag);
		FColor color = UnlockColor;
		if (isSelected)
		{
			color = ChoseColor;
		}
		else if (flag)
		{
			color = RewardColor;
		}
		else if (state == EArtemisState.Lock)
		{
			color = LockColor;
		}
		((UUIItem)GetArtText(3)).SetColor(color);
		((UUIItem)GetArtText(5)).SetColor(color);
		if (flag)
		{
			((UUIItem)GetTexture(2)).SetColor(color);
		}
	}

	private void OnClicked(EToggleState toggleState)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (LockState)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)0, false, false, false);
			}
		}
		ClickCallback(Day);
	}

	public void LoadMaterial(bool loadMaterial)
	{
		if (loadMaterial)
		{
			string text = UiResourceConfig.Instance?.GetResourcePath("MI_GlitchAimis");
			if (text == null)
			{
				return;
			}
			ResourceSystem.Instance.LoadAsync<UMaterialInterface>(text, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
			{
				UUIArtText? artText3 = GetArtText(3);
				if (artText3 != null)
				{
					((UUIBatchGeometryRenderable)artText3).SetCustomUIMaterial(material);
				}
				UUIArtText? artText4 = GetArtText(5);
				if (artText4 != null)
				{
					((UUIBatchGeometryRenderable)artText4).SetCustomUIMaterial(material);
				}
			}), (EResourceLoadPriority)102, MemoryTag);
		}
		else
		{
			UUIArtText? artText = GetArtText(3);
			if (artText != null)
			{
				((UUIBatchGeometryRenderable)artText).SetCustomUIMaterial((UMaterialInterface)null);
			}
			UUIArtText? artText2 = GetArtText(5);
			if (artText2 != null)
			{
				((UUIBatchGeometryRenderable)artText2).SetCustomUIMaterial((UMaterialInterface)null);
			}
		}
	}

	public ArtemisDaysItem()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
	}
}
