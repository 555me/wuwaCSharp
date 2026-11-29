using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

public class CardSkillComponent : CardComponentBase<ICardSkillComponentData>
{
	private static class EComponentDefine
	{
		public const int NormalItem = 0;

		public const int NormalIcon = 1;

		public const int CountDownIcon = 2;

		public const int SkillBtn = 3;
	}

	public Action SkillBtnClick;

	protected UiSequencePlayer Sequence;

	protected ICardSkillComponentData Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnSkillBtnClick)) };
	}

	protected override void OnStart()
	{
		Sequence = new UiSequencePlayer(RootItem);
		Sequence.BindOnEndSequenceEvent(OnSequenceEndEvent);
	}

	protected override void OnBeforeDestroy()
	{
		Sequence.Clear();
	}

	private void OnSkillBtnClick()
	{
		SkillBtnClick();
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		switch (sequenceName)
		{
		case "NorToUse":
			GetItem(0).SetUIActive(false);
			break;
		case "UseToNor":
			((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(false);
			break;
		case "UseToCd":
			((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(false);
			break;
		case "CdToNor":
			((UUIItem)GetSprite(2)).SetUIActive(false);
			break;
		}
	}

	private void SwitchUseToNor()
	{
		Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		Sequence.PlaySequence("UseToNor");
		GetItem(0).SetUIActive(true);
	}

	private void SwitchNorToUse()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		Sequence.PlaySequence("NorToUse");
		GetItem(0).SetUIActive(true);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(true);
	}

	private void SwitchCdToNor()
	{
		Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		Sequence.PlaySequence("CdToNor");
		((UUIItem)GetSprite(1)).SetUIActive(true);
	}

	private void SwitchUseToCd()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		Sequence.PlaySequence("UseToCd");
		GetItem(0).SetUIActive(true);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(false);
		((UUIItem)GetSprite(2)).SetUIActive(true);
	}

	public override void Refresh(ICardSkillComponentData data)
	{
		if (!data.InFight)
		{
			SetActive(visibility: false);
			Data = data;
			return;
		}
		SetActive(visibility: true);
		if (data.InSelect && data.SkillCd <= 0)
		{
			TriggerCanUseState();
		}
		else
		{
			TriggerNormalState(data);
		}
		Data = data;
	}

	public void TriggerCanUseState()
	{
		SwitchNorToUse();
	}

	public void TriggerNormalState(ICardSkillComponentData data)
	{
		ICardSkillComponentData data2 = Data;
		int num;
		if (data2 != null)
		{
			_ = data2.SkillCd;
			if (true)
			{
				num = ((Data.SkillCd > 0) ? 1 : 0);
				goto IL_0027;
			}
		}
		num = 0;
		goto IL_0027;
		IL_0027:
		bool flag = (byte)num != 0;
		if (data.SkillCd > 0)
		{
			if (!flag)
			{
				SwitchUseToCd();
			}
		}
		else if (flag)
		{
			SwitchCdToNor();
		}
		else if (!data.InSelect)
		{
			ICardSkillComponentData data3 = Data;
			if (data3 != null && data3.InSelect)
			{
				SwitchUseToNor();
			}
		}
	}
}
