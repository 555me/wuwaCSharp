using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public class MatchThreeSkillPointView : UiPanelBase
{
	private enum EComponent
	{
		SprBgFill,
		PnlDone,
		SprIcon,
		TxtNum
	}

	private const string IconColorIdle = "857A7E";

	private const string IconColorCharged = "312126";

	private const string IconColorReleased = "DF9B28";

	private readonly Vector2D TempLocation = Vector2D.Create();

	private UiSequencePlayer? SequencePlayer;

	private bool PrevCharged;

	private bool PrevReleased;

	public MatchThreeSkillPointView(UUIItem? item)
	{
		if (item != null)
		{
			CreateThenShowByActor(((UActorComponent)item).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(SkillPointDisplayData data)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		PlayStateAnim(data);
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(data.EnergyNode.ToString(), true);
		}
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.Charged);
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(data.Released);
		}
		UUISprite sprite2 = GetSprite(2);
		if (sprite2 != null)
		{
			if (!string.IsNullOrEmpty(data.Icon))
			{
				SetSpriteByPath(data.Icon, sprite2, setSize: false);
			}
			_003F val = sprite2;
			string text2;
			if (data.Released)
			{
				text2 = "DF9B28";
			}
			else
			{
				text2 = (data.Charged ? "312126" : "857A7E");
			}
			((UUIItem)val).SetColor(FColor.FromHex(text2));
		}
	}

	public void SetOffsetX(float x)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null)
		{
			TempLocation.Set((double)x, (double)RootItem.GetAnchorOffsetY());
			RootItem.SetAnchorOffset(TempLocation.ToUeVector2D(true));
		}
	}

	private void PlayStateAnim(SkillPointDisplayData data)
	{
		bool charged = data.Charged;
		bool released = data.Released;
		if (charged && !PrevCharged)
		{
			PlayAnim("Up");
		}
		if (released && !PrevReleased)
		{
			PlayAnim("Get");
		}
		PrevCharged = charged;
		PrevReleased = released;
	}

	private void PlayAnim(string sequence)
	{
		if (RootItem != null)
		{
			if (SequencePlayer == null)
			{
				SequencePlayer = new UiSequencePlayer(RootItem);
			}
			SequencePlayer.PlaySequence(sequence);
		}
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}
}
