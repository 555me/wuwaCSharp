using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.PhoneMessage.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class GamepadPhoneMessageButton : UiPanelBase, IPhoneMessageButtonImplement
{
	private enum EChildType
	{
		Button,
		RedDotItem,
		SpriteEnterIcon,
		TexPhoneBlue,
		PanelPrefabHead,
		TexIconHead,
		BubbleItem,
		NiagaraItem
	}

	private PhoneMessageButtonHelper? Helper;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetItem(1).SetUIActive(false);
		Helper = new PhoneMessageButtonHelper(RootItem, RootActor, GetItem(1), GetSprite(2), GetItem(4), GetTexture(5), GetItem(6), GetUiNiagara(7), (string path, UUITexture texture) =>
		{
			SetTextureByPath(path, texture);
		});
		Helper.Init();
	}

	public void OnShowGamepadTopPanel()
	{
		Helper?.OnShowBattleChildView();
	}

	public void OnHideGamepadTopPanel()
	{
		Helper?.OnHideBattleChildView();
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		Helper?.Clear();
	}

	private void OnButtonClick()
	{
		PhoneMsgController.Instance.OpenAndJumpShowTipShortMessage(EPhoneMsgOpenWay.HUD, EPhoneMsgViewType.Big);
	}

	public void CheckAndPlayPhoneSequence()
	{
		Helper?.CheckAndPlayPhoneSequence();
	}

	public void PopShowHeadIcon()
	{
		Helper?.PopShowHeadIcon();
	}

	public void HideHeadIcon()
	{
		Helper?.HideHeadIcon();
	}
}
