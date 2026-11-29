using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaDiyPresetChromaDisplayItem : UiPanelBase
{
	private enum EComponents
	{
		ChromaTexture,
		ChromaNiagara,
		LockPnl,
		ChromaBtn
	}

	private int ChromaId;

	private bool IsLocked;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUINiagara));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickChromaBtn));
		BtnBindInfo = list2;
	}

	public void Refresh(MechaDiyPresetChromaDisplayData data)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		ChromaId = data.ChromaId;
		IsLocked = data.IsLocked;
		bool flag = data.ChromaId != 0;
		((UUIItem)GetTexture(0)).SetUIActive(flag);
		((UUIItem)GetUiNiagara(1)).SetUIActive(flag);
		GetItem(2).SetUIActive(flag && data.IsLocked);
		if (flag)
		{
			Nullable chromaConfig = MechaSystemConfig.Instance.GetChromaConfig(data.ChromaId);
			object path;
			if (!chromaConfig.HasValue)
			{
				path = null;
			}
			else
			{
				MechaChroma valueOrDefault = chromaConfig.GetValueOrDefault();
				path = valueOrDefault.IconTexture;
			}
			TrySetTextureByPath((string?)path, GetTexture(0));
		}
	}

	public void Clear()
	{
		((UUIItem)GetTexture(0)).SetUIActive(false);
		((UUIItem)GetUiNiagara(1)).SetUIActive(false);
		GetItem(2).SetUIActive(false);
	}

	private void OnClickChromaBtn()
	{
		if (IsLocked)
		{
			ItemController.Instance.OpenItemTipsByItemId(ChromaId);
		}
	}
}
