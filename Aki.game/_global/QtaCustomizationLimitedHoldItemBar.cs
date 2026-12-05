using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.QuickTimeAction.Context;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QtaCustomizationLimitedHoldItemBar : UiPanelBase
{
	private class EChildType
	{
		public const int TexBarA = 0;

		public const int TexBarB = 1;

		public const int FxBarA = 2;

		public const int FxBarB = 3;
	}

	private UUITexture? TexBarA;

	private UUITexture? TexBarB;

	private UUINiagara? FxBarA;

	private UUINiagara? FxBarB;

	private bool IsTexMode;

	private readonly FName P1Name = new FName("Anchor");

	private readonly FName P2Name = new FName("Progress");

	private FRotator TmpRotation = new FRotator();

	private FLinearColor TmpAnchor = new FLinearColor(0f, 0.25f, 0.5f, 0.75f);

	private QtaCzBgBarValue? LastBgValue;

	private float? LastBgPercent;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUINiagara));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		SetActive(visibility: true);
		TexBarA = GetTexture(0);
		TexBarB = GetTexture(1);
		FxBarA = GetUiNiagara(2);
		FxBarB = GetUiNiagara(3);
	}

	public void SetValid(bool isValid)
	{
		if (LastBgValue != null)
		{
			SetBgParam(LastBgValue);
		}
		if (LastBgPercent.HasValue && LastBgPercent.Value != 0f)
		{
			SetBgPercent(LastBgPercent.Value);
		}
	}

	public void SetBgParam(QtaCzBgBarValue bgValue)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		LastBgValue = bgValue;
		TmpRotation.Yaw = bgValue.Angle;
		if (IsTexMode)
		{
			((UUIItem)TexBarA).SetUIRelativeRotation(ref TmpRotation);
			((UUIBatchGeometryRenderable)TexBarA).SetCustomMaterialVectorParameter(P1Name, bgValue.Anchor ?? TmpAnchor);
			((UUIBatchGeometryRenderable)TexBarA).SetCustomMaterialScalarParameter(P2Name, bgValue.Progress);
			((UUIItem)TexBarB).SetUIRelativeRotation(ref TmpRotation);
			((UUIBatchGeometryRenderable)TexBarB).SetCustomMaterialVectorParameter(P1Name, bgValue.Anchor ?? TmpAnchor);
			((UUIBatchGeometryRenderable)TexBarB).SetCustomMaterialScalarParameter(P2Name, bgValue.Progress);
		}
		else
		{
			((UUIItem)FxBarA).SetUIRelativeRotation(ref TmpRotation);
			((UUIItem)FxBarB).SetUIRelativeRotation(ref TmpRotation);
		}
	}

	public void SetBgPercent(float p)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		LastBgPercent = p;
		if (IsTexMode)
		{
			((UUIBatchGeometryRenderable)TexBarA).SetCustomMaterialScalarParameter(P2Name, p);
			((UUIBatchGeometryRenderable)TexBarB).SetCustomMaterialScalarParameter(P2Name, p);
			return;
		}
		FxBarA.SetNiagaraVarFloat("Dissolve", p);
		FxBarA.ActivateSystem(true);
		FxBarB.SetNiagaraVarFloat("Dissolve", p);
		FxBarB.ActivateSystem(true);
	}

	public QtaCustomizationLimitedHoldItemBar()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
	}
}
