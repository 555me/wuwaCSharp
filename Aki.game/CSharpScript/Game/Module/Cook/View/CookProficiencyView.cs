using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class CookProficiencyView : UiPanelBase
{
	private enum EProficiencyViewComponents
	{
		TxtAddNum,
		TexRole,
		BtnChange,
		TxtType
	}

	private Action? ChangeClickCall;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, (Action)(() =>
		{
			OnChangeRoleClick();
		}));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(((ULGUIBehaviour)GetButton(2)).GetRootComponent());
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer.Clear();
	}

	private void OnChangeRoleClick()
	{
		ChangeClickCall?.Invoke();
	}

	public void BindChangeRoleClick(Action func)
	{
		ChangeClickCall = func;
	}

	public void SetExpNum(int cookCount, int single, int sum, int times)
	{
		int num = single * sum;
		int num2 = cookCount * single;
		int num3 = num - num2;
		string text = StringUtils.Format(TextConfig.Instance.GetTextById("CumulativeProficiency"), new string[2]
		{
			num2.ToString(),
			num.ToString()
		});
		if (num3 > 0)
		{
			int val = Math.Min(num3, single * times);
			string text2 = StringUtils.Format(TextConfig.Instance.GetTextById("AddProficiency"), new string[1] { $"+{Math.Min(val, num3)}" }) + " (" + text + ")";
			GetText(0).SetText(text2, true);
		}
		else
		{
			string text3 = StringUtils.Format(TextConfig.Instance.GetTextById("AddProficiency"), new string[1] { "" }) + " (" + text + ")";
			GetText(0).SetText(text3, true);
		}
	}

	public void SetRoleTexture(int roleId, int itemId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		RoleInfo roleConfig = roleDataById.GetRoleConfig();
		SetRoleIcon(roleConfig.RoleHeadIconLarge, GetTexture(1), roleId);
		if (CookController.Instance.CheckIsBuffEx(roleId, itemId))
		{
			if (SequencePlayer.GetCurrentSequence() == null)
			{
				SequencePlayer.PlayLevelSequenceByName("Show");
			}
			else
			{
				SequencePlayer.ReplaySequenceByKey("Show");
			}
		}
		else
		{
			SequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		}
	}

	public void SetTypeContent(string? content = null)
	{
		UUIText text = GetText(3);
		if (content != null)
		{
			((UUIItem)text).SetUIActive(true);
			text.SetText(content, true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}
}
