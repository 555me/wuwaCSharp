using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class QuickHackBuffItem : BuffItemBase
{
	private class EChildType
	{
		public const int BgTexture = 0;

		public const int BarTexture = 1;

		public const int IconTexture = 2;

		public const int IconMaskTexture = 3;
	}

	private const double ACTIVATE_FILL_TIME = 200.0;

	private IActiveBuff? Buff;

	private UUITexture? BarTexture;

	private UUITexture? IconTexture;

	private UUITexture? IconMaskTexture;

	private float Percent;

	private double FillFinishTime;

	private int LoopAudioEventHandle;

	public QuickHackBuffItem(USceneComponent parentItem)
	{
		AActor quickHackBuffItem = BattleUiControl.Instance.Pool.GetQuickHackBuffItem(parentItem);
		CreateThenShowByActor(quickHackBuffItem);
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		BarTexture = GetTexture(1);
		BarTexture.SetFillAmount(0f);
		IconTexture = GetTexture(2);
		IconMaskTexture = GetTexture(3);
		IconMaskTexture.SetFillAmount(0f);
	}

	public override void Activate(GameplayCue buffCueConfig, IActiveBuff? buff, bool playAnim, int buffNum)
	{
		Buff = buff;
		if (playAnim)
		{
			FillFinishTime = Time.Instance.Now + 200.0;
			SetPercent(0f);
			StartLoopAudio();
		}
		else
		{
			FillFinishTime = 0.0;
			float percent = ((buff != null && buff.Duration > 0f) ? (buff.GetRemainDuration() / buff.Duration) : 1f);
			SetPercent(percent);
		}
		SetUiActive(visibility: true);
		string path = buffCueConfig.Path;
		((UUIItem)IconTexture).SetUIActive(false);
		SetTextureByPath(path, IconTexture, null, (bool result) =>
		{
			if (result)
			{
				UUITexture? iconTexture = IconTexture;
				if (iconTexture != null)
				{
					((UUIItem)iconTexture).SetUIActive(true);
				}
			}
		});
		((UUIItem)IconMaskTexture).SetUIActive(false);
		SetTextureByPath(path, IconMaskTexture, null, (bool result) =>
		{
			if (result)
			{
				UUITexture? iconMaskTexture = IconMaskTexture;
				if (iconMaskTexture != null)
				{
					((UUIItem)iconMaskTexture).SetUIActive(true);
				}
			}
		});
	}

	public override void Tick(float delta)
	{
		if (FillFinishTime > 0.0)
		{
			TickFill();
		}
		else if (Buff != null && Buff.Duration > 0f)
		{
			SetPercent(Buff.GetRemainDuration() / Buff.Duration);
		}
	}

	private void TickFill()
	{
		double now = Time.Instance.Now;
		float num = (float)(1.0 - (FillFinishTime - now) / 200.0);
		if (num >= 1f)
		{
			SetPercent(1f);
			FillFinishTime = 0.0;
			StopLoopAudio();
			AudioSystem.Instance.PostEvent("play_role_lucy_bat_burst01_qh_done");
		}
		else
		{
			SetPercent(num);
		}
	}

	private void SetPercent(float percent)
	{
		if (percent != Percent)
		{
			Percent = percent;
			UUITexture? barTexture = BarTexture;
			if (barTexture != null)
			{
				barTexture.SetFillAmount(percent);
			}
			UUITexture? iconMaskTexture = IconMaskTexture;
			if (iconMaskTexture != null)
			{
				iconMaskTexture.SetFillAmount(percent);
			}
		}
	}

	public override bool TickHiding(float delta)
	{
		if (FillFinishTime > 0.0)
		{
			TickFill();
			return true;
		}
		SetUiActive(visibility: false);
		return false;
	}

	public override void Deactivate()
	{
		SetUiActive(visibility: false);
		FillFinishTime = 0.0;
	}

	public override void DeactivateWithCloseAnim()
	{
	}

	protected override bool DestroyOverride()
	{
		if (RootActor != null)
		{
			BattleUiControl.Instance.Pool.RecycleQuickHackBuffItem((AActor)(object)RootActor);
		}
		return true;
	}

	private void StartLoopAudio()
	{
		if (LoopAudioEventHandle == 0)
		{
			int num = AudioSystem.Instance.PostEvent("play_role_lucy_bat_burst01_qh_loop");
			if (num != 0)
			{
				LoopAudioEventHandle = num;
				EventSystem.Instance.Add(EEventName.OnQuickHackClose, (Action)OnQuickHackClose);
			}
		}
	}

	private void OnQuickHackClose()
	{
		StopLoopAudio();
	}

	private void StopLoopAudio()
	{
		if (LoopAudioEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(LoopAudioEventHandle, (EAudioActionType)0, (Nullable)null);
			LoopAudioEventHandle = 0;
			EventSystem.Instance.Remove(EEventName.OnQuickHackClose, (Action)OnQuickHackClose);
		}
	}
}
