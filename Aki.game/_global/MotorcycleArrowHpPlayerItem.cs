using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleArrowHpPlayerItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int Self = 0;

		public const int HpText = 1;

		public const int Hit = 2;

		public const int Life = 3;

		public const int HitEnd = 4;

		public const int LifeEnd = 5;
	}

	private const int SCROLL_DURATION = 500;

	private const string HURT_EVENT_NAME = "play_ui_moto_battle_hurt_start";

	protected UUIArtText? HpText;

	private TMap<EKSC_AttrType, int>? AttrMap;

	private LevelSequencePlayer? SequencePlayer;

	private int LastHp = -1;

	private bool IsFirst = true;

	private readonly DigitScroll DigitScroll = new DigitScroll();

	private readonly BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIArtText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		HpText = GetArtText(1);
		SequencePlayer = new LevelSequencePlayer(RootItem);
		TweenAnimPlayer.InitTweenAnim(2, GetItem(2));
		TweenAnimPlayer.InitTweenAnim(3, GetItem(3));
		TweenAnimPlayer.InitTweenAnim(4, GetItem(4));
		TweenAnimPlayer.InitTweenAnim(5, GetItem(5));
		DigitScroll.Init(0f, 0f, 500f);
	}

	protected override void OnBeforeShow()
	{
		OnAddEventListener();
		InitPlayerData();
		SequencePlayer.PlaySequencePurely("Start");
	}

	protected override void OnBeforeHide()
	{
		OnRemoveEventListener();
	}

	protected void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnKscPlayerHpChanged, (Action)OnKscPlayerHpChanged);
		EventSystem.Instance.Add(EEventName.OnKscPlayerCreate, (Action)OnKscPlayerCreate);
	}

	protected void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnKscPlayerHpChanged, (Action)OnKscPlayerHpChanged);
		EventSystem.Instance.Remove(EEventName.OnKscPlayerCreate, (Action)OnKscPlayerCreate);
	}

	private void OnKscPlayerCreate()
	{
		InitPlayerData();
	}

	public void InitPlayerData()
	{
		AKSC_Entity val = KuroSimpleCombatController.Instance.CurSubModel?.KscPlayerEntity;
		if (val != null)
		{
			UKSC_SkillComp skillComp = val.GetSkillComp();
			object obj;
			if (skillComp == null)
			{
				obj = null;
			}
			else
			{
				UKSC_AttrSet attrSet_ = skillComp.AttrSet_;
				obj = ((attrSet_ != null) ? attrSet_.Attrs_ : null);
			}
			TMap<EKSC_AttrType, int> val2 = (TMap<EKSC_AttrType, int>)obj;
			if (val2 != null)
			{
				Log.Instance.Info((ELogModule)71, (ELogAuthor)86, "[摩托战斗]UI初始化角色生命值成功", default(ReadOnlySpan<(string, object)>));
				AttrMap = val2;
				RefreshHpInfo();
			}
		}
	}

	private void OnKscPlayerHpChanged()
	{
		RefreshHpInfo();
	}

	public void RefreshHpInfo()
	{
		int num = 0;
		if (AttrMap != null)
		{
			num = AttrMap.Get((EKSC_AttrType)3);
		}
		if (LastHp == num)
		{
			return;
		}
		if (!IsFirst)
		{
			DigitScroll.SetTarget(num);
			SequencePlayer.StopPlayingSequence();
			if (num > LastHp)
			{
				TweenAnimPlayer.PlayTweenAnim(5);
				TweenAnimPlayer.PlayTweenAnim(3);
			}
			else
			{
				TweenAnimPlayer.PlayTweenAnim(4);
				TweenAnimPlayer.PlayTweenAnim(2);
				AudioSystem.Instance.PostEvent("play_ui_moto_battle_hurt_start");
			}
		}
		else
		{
			DigitScroll.Reset(num);
			UUIArtText? hpText = HpText;
			if (hpText != null)
			{
				hpText.SetText(MotorcycleUtil.CompactNumberFormat(num));
			}
		}
		IsFirst = false;
		LastHp = num;
	}

	public void OnTick(float delta)
	{
		if (!DigitScroll.IsFinished())
		{
			float num = DigitScroll.Tick(delta);
			UUIArtText? hpText = HpText;
			if (hpText != null)
			{
				hpText.SetText(MotorcycleUtil.CompactNumberFormat((float)Math.Floor(num)));
			}
		}
	}
}
