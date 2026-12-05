using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.DangoBrawl.Item;

public class DangoBrawlBattleLogToggle : UiPanelBase
{
	private enum EComp
	{
		TogTab,
		TexIcon,
		TexIconMask
	}

	private readonly bool IsSelf;

	private int CurDangoId;

	private Action<EToggleState>? OnToggleCallback;

	public DangoBrawlBattleLogToggle(bool isSelf)
	{
		IsSelf = isSelf;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleTab));
		BtnBindInfo = list2;
	}

	public void SetOnToggleCallback(Action<EToggleState> callback)
	{
		OnToggleCallback = callback;
	}

	public void SetSelected(bool isSelected)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	public void Refresh(bool isSelf)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager == null)
		{
			return;
		}
		int dangoId = battleManager.GetDangoId(IsSelf);
		if (dangoId != CurDangoId)
		{
			CurDangoId = dangoId;
			string path = "";
			if (IsSelf)
			{
				Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(CurDangoId);
				if (roleConfigById.HasValue)
				{
					DangoBrawlRole value = roleConfigById.Value;
					path = value.LogIcon;
				}
			}
			else
			{
				Nullable opponentConfigById = DangoBrawlConfig.Instance.GetOpponentConfigById(CurDangoId);
				if (opponentConfigById.HasValue)
				{
					DangoBrawlOpponent value2 = opponentConfigById.Value;
					path = value2.RoleIcon;
				}
			}
			SetTextureByPath(path, GetTexture(1));
			SetTextureByPath(path, GetTexture(2));
		}
		SetSelected(isSelf == IsSelf);
	}

	private void OnToggleTab(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		OnToggleCallback?.Invoke(state);
	}
}
