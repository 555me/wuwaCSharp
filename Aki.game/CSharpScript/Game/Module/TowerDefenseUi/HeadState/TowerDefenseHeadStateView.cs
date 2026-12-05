using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefenseUi.HeadState;

public class TowerDefenseHeadStateView : UiPanelBase
{
	private enum EChildType
	{
		HpBarSprite,
		HpBarBufferSprite,
		ShieldBarSprite
	}

	private UUISprite? HpBarSprite;

	private UUISprite? HpBarBufferSprite;

	private UUISprite? ShieldBarSprite;

	private readonly List<UUITextAdditionalUVModifier> UvModifierList = new List<UUITextAdditionalUVModifier>();

	private readonly Vector TmpVector = Vector.Create();

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		HpBarSprite = GetSprite(0);
		HpBarBufferSprite = GetSprite(1);
		ShieldBarSprite = GetSprite(2);
		InitUvModifier();
	}

	private void InitUvModifier()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<UActorComponent> enumerator = ULGUIBPLibrary.GetComponentsInChildrenWithHirerarchyIndex(RootActor, TSubclassOf<UActorComponent>.op_Implicit(UUITextAdditionalUVModifier.StaticClass()), false).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				UActorComponent current = enumerator.Current;
				UvModifierList.Add((UUITextAdditionalUVModifier)(object)((current is UUITextAdditionalUVModifier) ? current : null));
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public void Refresh(TowerDefenseHeadStateData headStateData, Vector rootWorldPos)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		headStateData.Position.Subtraction(rootWorldPos, TmpVector);
		FVector2D val = new FVector2D((float)TmpVector.X, (float)TmpVector.Y);
		foreach (UUITextAdditionalUVModifier uvModifier in UvModifierList)
		{
			uvModifier.SetAdditionalUV(0, ref val);
		}
		val = new FVector2D((float)TmpVector.Z, (float)headStateData.ActorScale.X);
		foreach (UUITextAdditionalUVModifier uvModifier2 in UvModifierList)
		{
			uvModifier2.SetAdditionalUV(1, ref val);
		}
		FVector2D val3;
		foreach (UUITextAdditionalUVModifier uvModifier3 in UvModifierList)
		{
			AActor owner = ((UActorComponent)uvModifier3).GetOwner();
			AActor obj = ((owner is AUIBaseActor) ? owner : null);
			UUIItem val2 = ((obj != null) ? ((AUIBaseActor)obj).GetUIItem() : null);
			float num = ((val2 != null) ? val2.GetPivot().X : 0f);
			float num2 = ((val2 != null) ? val2.GetWidth() : 1f);
			val3 = new FVector2D(num, num2);
			uvModifier3.SetAdditionalUV(2, ref val3);
			val3 = new FVector2D(1f, 0f);
			uvModifier3.SetAdditionalUV(-1, ref val3);
		}
		UActorComponent componentByClass = ((UActorComponent)HpBarSprite).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITextAdditionalUVModifier.StaticClass()));
		UUITextAdditionalUVModifier val4 = (UUITextAdditionalUVModifier)(object)((componentByClass is UUITextAdditionalUVModifier) ? componentByClass : null);
		UActorComponent componentByClass2 = ((UActorComponent)HpBarBufferSprite).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITextAdditionalUVModifier.StaticClass()));
		UUITextAdditionalUVModifier val5 = (UUITextAdditionalUVModifier)(object)((componentByClass2 is UUITextAdditionalUVModifier) ? componentByClass2 : null);
		UActorComponent componentByClass3 = ((UActorComponent)ShieldBarSprite).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITextAdditionalUVModifier.StaticClass()));
		UActorComponent obj2 = ((componentByClass3 is UUITextAdditionalUVModifier) ? componentByClass3 : null);
		val3 = new FVector2D(headStateData.HpPercent, 0f);
		val4.SetAdditionalUV(-1, ref val3);
		val3 = new FVector2D(headStateData.HpBufferPercent, 0f);
		val5.SetAdditionalUV(-1, ref val3);
		val3 = new FVector2D(headStateData.ShieldPercent, 0f);
		((UUITextAdditionalUVModifier)obj2).SetAdditionalUV(-1, ref val3);
	}
}
