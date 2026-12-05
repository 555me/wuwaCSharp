using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeBlessingSuitBlessItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int SpriteBg = 0;

		public const int SpriteBlessIcon = 1;

		public const int TogBlessing = 2;
	}

	private int CurrentBlessId;

	private Action<int>? OnItemClick;

	public void BindOnItemClick(Action<int> callback)
	{
		OnItemClick = callback;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(OnTogBlessingStateChanged));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
	}

	public override void Refresh(int blessId, bool isSelected, int gridIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		CurrentBlessId = blessId;
		Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(blessId);
		if (!blessConfig.HasValue)
		{
			return;
		}
		RoverRogueBless value = blessConfig.Value;
		SetSpriteByPath(value.Icon, GetSprite(1), setSize: false);
		RoverlikeConfig instance = RoverlikeConfig.Instance;
		value = blessConfig.Value;
		Nullable qualityConfig = instance.GetQualityConfig(value.Quality);
		if (qualityConfig.HasValue)
		{
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				RoverRogueQuality value2 = qualityConfig.Value;
				((UUIItem)sprite).SetColor(FColor.FromHex(value2.BlessSuitIcon));
			}
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	private void OnTogBlessingStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && CurrentBlessId > 0)
		{
			OnItemClick?.Invoke(CurrentBlessId);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	public override object GetKey(int data, int displayIndex)
	{
		return data;
	}
}
