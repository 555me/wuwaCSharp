using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MusicalInstrument;

public class GuqinKeyItem : MusicalInstrumentKeyItem
{
	private enum EGuqinKeyItemComponent
	{
		Button,
		PnlFundamentalTone,
		PnlOverTone,
		SprPoint,
		SprNum,
		TextNote,
		PnlErrorState,
		PnlSuccessState,
		PnlQte
	}

	private UiSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			button.OnPointDownCallBack.Bind((Action)OnPointerDown);
		}
		LevelSequencePlayer = new UiSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(0)).RootUIComp));
	}

	protected override void OnBeforeDestroy()
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((FScriptDelegate)button.OnPointDownCallBack).Unbind();
		}
	}

	public void RefreshMode(EZitherAudioType audioType)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(audioType == EZitherAudioType.FundamentalTone);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(audioType == EZitherAudioType.OverTone);
		}
	}

	public override void OnQteFocus(bool isFocus)
	{
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(isFocus);
		}
	}

	public override void OnQtePerformance(bool success)
	{
		LevelSequencePlayer?.StopPrevSequence(needEvent: false, toLastFrame: true);
		LevelSequencePlayer?.PlayOrReplaySequenceByName(success ? "Right" : "Wrong");
	}

	private void OnPointerDown()
	{
		OnPointerDownCallback?.Invoke(RowIndex, ColumnIndex);
		LevelSequencePlayer?.PlayOrReplaySequenceByName("Aftermath");
	}

	public void SetInteractive(bool isInteractive)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(isInteractive);
		}
	}
}
