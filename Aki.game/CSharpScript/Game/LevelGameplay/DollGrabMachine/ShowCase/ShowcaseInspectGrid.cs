using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Common.DollMachine;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.ShowCase;

internal class ShowcaseInspectGrid : UiPanelBase
{
	private DollItemInfo? DollItemInfo;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		index = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(index);
		CollectionsMarshal.SetCount(list2, index);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnPreview));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		InitTransform();
	}

	public void InitTransform()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (((rootItem != null) ? rootItem.GetCanvasScaler() : null) != null)
		{
			BP_DollShowCaseActor_C bP_DollShowCaseActor_C = DollItemInfo?.DollShowCaseActor;
			if (bP_DollShowCaseActor_C != null && ((UnrealObject)bP_DollShowCaseActor_C).IsValid())
			{
				Vector val = Vector.Create();
				LguiUtil.Instance.ConvertSceneActorPositionToLguiPosition((AActor)(object)bP_DollShowCaseActor_C, val);
				UUIItem? rootItem2 = RootItem;
				FVector val2 = val.ToUeVectorOld();
				rootItem2.SetUIWorldLocation(ref val2);
			}
		}
	}

	public void SetDollItemInfo(DollItemInfo dollItemInfo)
	{
		DollItemInfo = dollItemInfo;
	}

	private void OnPreview()
	{
		if (DollItemInfo != null)
		{
			UiManager.Instance.OpenView(EUiViewName.DollGrabShowcaseFocusView, DollItemInfo);
		}
	}
}
