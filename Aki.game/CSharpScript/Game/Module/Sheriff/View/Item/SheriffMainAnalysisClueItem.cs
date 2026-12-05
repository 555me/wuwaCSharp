using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Item;

public class SheriffMainAnalysisClueItem : UiPanelBase
{
	private static class EDefine
	{
		public const int Tog = 0;

		public const int TxtName = 1;

		public const int TxtIcon = 2;

		public const int PanelLock = 3;

		public const int BtnCommon = 4;

		public const int PanelHint = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		((UActorComponent)GetExtendToggle(0)).SetActive(false, false);
		GetExtendToggle(0).SetToggleState((EToggleState)2, false, false, false);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(false);
		GetItem(3).SetUIActive(false);
		GetItem(5).SetUIActive(false);
	}

	public void Refresh(int? clueId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		SetUiActive(clueId.HasValue);
		if (clueId.HasValue)
		{
			SheriffClue value = SheriffConfig.Instance.GetClueConfigById(clueId.Value).Value;
			GetText(1).ShowTextNew(value.Name);
			SetTextureByPath(value.Icon, GetTexture(2));
		}
	}
}
