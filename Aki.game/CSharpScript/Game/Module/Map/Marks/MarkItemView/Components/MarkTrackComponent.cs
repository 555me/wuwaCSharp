using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;

public class MarkTrackComponent : MarkPanelBase
{
	public static class EMarkTrackNiaComponents
	{
		public const int NiaTrace = 0;
	}

	public EMapType MapType = EMapType.WorldMap;

	public float TrackFxScale = 1f;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		UUINiagara uiNiagara = GetUiNiagara(0);
		if (uiNiagara != null)
		{
			if (MapType == EMapType.WorldMap)
			{
				uiNiagara.bAdaptPosAndSizeChanged = true;
			}
			else
			{
				uiNiagara.bAdaptPosAndSizeChanged = false;
			}
		}
		Vector val = new Vector((double)TrackFxScale, (double)TrackFxScale, 1.0);
		UUIItem? rootItem = RootItem;
		FVectorDouble val2 = val.ToUeVector(false);
		FVector val3 = FVectorDouble.op_Implicit(ref val2);
		rootItem.SetUIRelativeScale3D(ref val3);
	}
}
