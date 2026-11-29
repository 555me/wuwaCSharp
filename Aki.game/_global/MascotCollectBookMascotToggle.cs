using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MascotCollectBookMascotToggle : GridProxyAbstract<HonamiStoryMascotData>
{
	private enum EMascotCollectBookMascotToggleComponent
	{
		Toggle,
		PictureTexture,
		RewardTexture
	}

	private HonamiStoryMascotData MascotData;

	private Action<MascotCollectBookMascotToggle>? OnMascotToggleClick;

	private UiBehaviorLevelSequence? LevelPlaySequence;

	public HonamiStoryMascotData Data => MascotData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggle)) };
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "Bozai_Unlock")
		{
			RefreshItem();
		}
	}

	protected override void OnBeforeCreateImplement()
	{
		LevelPlaySequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(LevelPlaySequence);
	}

	public override void Refresh(HonamiStoryMascotData mascotData, bool isSelected, int gridIndex)
	{
		MascotData = mascotData;
		bool flag = (LocalStorage.GetPlayer(ELocalStoragePlayerKey.HonamiStoryMascotUnlockSet, new HashSet<int>()) ?? new HashSet<int>()).Contains(mascotData.Id);
		if ((mascotData.State == EHonamiStoryCollectState.Finished) & flag)
		{
			LevelPlaySequence?.PlaySequence("PnlHead_Unlock");
		}
		else
		{
			RefreshItem();
		}
	}

	private void RefreshItem()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetTexture(2)).SetUIActive(MascotData.State == EHonamiStoryCollectState.Finished);
		HonamiStoryMascot value = MascotData.Config.Value;
		string path = value.TogglePicture;
		if (MascotData.State == EHonamiStoryCollectState.Unfinished)
		{
			path = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity28/HonamiStory/HonamiStoryHead/T_HonamiStoryHeadBEmpty.T_HonamiStoryHeadBEmpty";
		}
		SetTextureByPath(path, GetTexture(1));
	}

	public void BindMascotToggleClick(Action<MascotCollectBookMascotToggle> callback)
	{
		OnMascotToggleClick = callback;
	}

	private void OnToggle(EToggleState toggleState)
	{
		OnMascotToggleClick?.Invoke(this);
	}

	public override void OnSelected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}
}
