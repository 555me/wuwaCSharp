using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SkillButtonDotIndicator : UiPanelBase
{
	private enum EDotChildType
	{
		LightDot,
		AniIn,
		AniOut
	}

	private BattleUiTweenAnimPlayer? TweenAnimPlayer;

	private UTexture? DefaultTextureData;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SkipDestroyActor = true;
		InitTweenAnim(1);
		InitTweenAnim(2);
		SetUiActive(visibility: true);
		((UUIItem)GetTexture(0)).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		if (DefaultTextureData != null)
		{
			SetIconResource(null);
		}
		base.OnBeforeDestroy();
	}

	private void InitTweenAnim(int componentType)
	{
		if (TweenAnimPlayer == null)
		{
			TweenAnimPlayer = new BattleUiTweenAnimPlayer();
		}
		TweenAnimPlayer.InitTweenAnim(componentType, GetItem(componentType));
	}

	public void SetDotState(bool bIn, bool force = false)
	{
		if (force)
		{
			UUITexture? texture = GetTexture(0);
			((UUIItem)texture).SetUIActive(bIn);
			((UUIItem)texture).SetAlpha((float)(bIn ? 1 : 0));
		}
		else
		{
			if (TweenAnimPlayer == null)
			{
				return;
			}
			UUITexture texture2 = GetTexture(0);
			bool flag = ((UUIItem)texture2).bIsUIActive && ((UUIItem)texture2).GetAlpha() == 1f;
			bool flag2 = !((UUIItem)texture2).bIsUIActive || ((UUIItem)texture2).GetAlpha() == 0f;
			if (!(bIn & flag) && !(!bIn & flag2))
			{
				if (!((UUIItem)texture2).bIsUIActive)
				{
					((UUIItem)texture2).SetUIActive(true);
				}
				TweenAnimPlayer.StopTweenAnim((!bIn) ? 1 : 2);
				TweenAnimPlayer.PlayTweenAnim(bIn ? 1 : 2);
			}
		}
	}

	public void SetIconResource(UTexture? textureData)
	{
		UUITexture texture = GetTexture(0);
		if (texture == null)
		{
			return;
		}
		if (textureData != null)
		{
			if (DefaultTextureData == null)
			{
				DefaultTextureData = ((UUITextureBase)texture).GetTexture();
			}
			((UUITextureBase)texture).SetTexture(textureData);
		}
		else if (DefaultTextureData != null)
		{
			((UUITextureBase)texture).SetTexture(DefaultTextureData);
			DefaultTextureData = null;
		}
	}
}
