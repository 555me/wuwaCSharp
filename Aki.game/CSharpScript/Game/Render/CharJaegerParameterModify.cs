using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharJaegerParameterModify : CharRenderBase
{
	public CharMaterialContainer? MaterialContainer;

	public CharMaterialContainerV2? MaterialContainerV2;

	private JaegerParameter JaegerParameter = new JaegerParameter();

	private JaegerParameter CacheJaegerParameter = new JaegerParameter();

	private bool IsModifying;

	private readonly List<EKuroCharMeshPart> ModifyMask = new List<EKuroCharMeshPart>();

	public override void Start()
	{
		if (RenderComponent.UseMaterialContainerV2)
		{
			MaterialContainerV2 = RenderComponent.GetComponent(13) as CharMaterialContainerV2;
			MaterialContainer = null;
		}
		else
		{
			MaterialContainer = RenderComponent.GetComponent(1) as CharMaterialContainer;
			MaterialContainerV2 = null;
		}
		if (MaterialContainer == null && MaterialContainerV2 == null)
		{
			Log.Instance.Error((ELogModule)77, (ELogAuthor)11, "非NPC类型没有添加组件 material container", default(ReadOnlySpan<(string, object)>));
		}
		JaegerParameter.Reset();
		CacheJaegerParameter.Reset();
		IsModifying = false;
		OnInitSuccess();
	}

	public override void OnResetRenderState()
	{
		JaegerParameter.Reset();
		IsModifying = false;
	}

	public void SetModifyParams(JaegerParameter InJaegerParameter, string JaegerPartName)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!InJaegerParameter.Equals(CacheJaegerParameter))
		{
			if (!IsModifying)
			{
				EnableModifyEffect();
			}
			SetParams(InJaegerParameter, FName.op_Implicit(JaegerPartName));
		}
	}

	public void SetModifyMask(List<EKuroCharMeshPart> mask, FName bodyName)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		ModifyMask.Clear();
		ModifyMask.AddRange(mask);
		if (IsModifying)
		{
			DoRemoveModify(bodyName);
			DoSetModifyParams(JaegerParameter, bodyName);
		}
	}

	public void RemoveModifyParams(FName bodyName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		DoRemoveModify(bodyName);
		JaegerParameter.Reset();
		IsModifying = false;
	}

	public void TempRemoveModify(FName bodyName)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (IsModifying)
		{
			DoRemoveModify(bodyName);
		}
	}

	public void TempRecoverModify()
	{
	}

	private void EnableModifyEffect()
	{
		IsModifying = true;
	}

	public override void PreBodyInfoRuntimeInit(FName bodyName)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (IsModifying)
		{
			DoRemoveModify(bodyName);
		}
	}

	public override void PostBodyInfoRuntimeInit(FName bodyName)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (IsModifying)
		{
			DoSetModifyParams(JaegerParameter, bodyName);
		}
	}

	public override void Update()
	{
	}

	public override int GetComponentId()
	{
		return 16;
	}

	public JaegerParameter GetModifyParams()
	{
		return CacheJaegerParameter;
	}

	private void SetParams(JaegerParameter jaegerParameter, FName BodyName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		DoSetModifyParams(jaegerParameter, BodyName);
		CacheJaegerParameter = jaegerParameter;
	}

	private void DoSetModifyParams(JaegerParameter jaegerParameter, FName BodyName)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		if (MaterialContainerV2 != null)
		{
			MaterialContainerV2.SetColorUpdateParamPermanentCustom(FName.op_Implicit("0_DyeColor"), jaegerParameter.DyeColor0, BodyName, (EKuroCharSlotSpecifiedType)0);
			MaterialContainerV2.SetColorUpdateParamPermanentCustom(FName.op_Implicit("1_DyeColor"), jaegerParameter.DyeColor1, BodyName, (EKuroCharSlotSpecifiedType)0);
			MaterialContainerV2.SetColorUpdateParamPermanentCustom(FName.op_Implicit("2_DyeColor"), jaegerParameter.DyeColor2, BodyName, (EKuroCharSlotSpecifiedType)0);
			MaterialContainerV2.SetColorUpdateParamPermanentCustom(FName.op_Implicit("3_DyeColor"), jaegerParameter.DyeColor3, BodyName, (EKuroCharSlotSpecifiedType)0);
		}
		else if (MaterialContainer != null)
		{
			MaterialContainer.SetColor(FName.op_Implicit("0_DyeColor"), jaegerParameter.DyeColor0);
			MaterialContainer.SetColor(FName.op_Implicit("1_DyeColor"), jaegerParameter.DyeColor1);
			MaterialContainer.SetColor(FName.op_Implicit("2_DyeColor"), jaegerParameter.DyeColor2);
			MaterialContainer.SetColor(FName.op_Implicit("3_DyeColor"), jaegerParameter.DyeColor3);
		}
	}

	private void DoRemoveModify(FName bodyName)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		if (MaterialContainerV2 != null)
		{
			MaterialContainerV2.RemoveColorUpdateParamPermanentCustom(FName.op_Implicit("0_DyeColor"), bodyName, (EKuroCharSlotSpecifiedType)0);
			MaterialContainerV2.RemoveColorUpdateParamPermanentCustom(FName.op_Implicit("1_DyeColor"), bodyName, (EKuroCharSlotSpecifiedType)0);
			MaterialContainerV2.RemoveColorUpdateParamPermanentCustom(FName.op_Implicit("2_DyeColor"), bodyName, (EKuroCharSlotSpecifiedType)0);
			MaterialContainerV2.RemoveColorUpdateParamPermanentCustom(FName.op_Implicit("3_DyeColor"), bodyName, (EKuroCharSlotSpecifiedType)0);
			MaterialContainerV2.RemoveAlphaTestCount((EKuroCharBodySpecifiedType)0);
		}
		else if (MaterialContainer != null)
		{
			MaterialContainer.SetColor(FName.op_Implicit("0_DyeColor"), FLinearColor.White);
			MaterialContainer.SetColor(FName.op_Implicit("1_DyeColor"), FLinearColor.White);
			MaterialContainer.SetColor(FName.op_Implicit("2_DyeColor"), FLinearColor.White);
			MaterialContainer.SetColor(FName.op_Implicit("3_DyeColor"), FLinearColor.White);
		}
	}

	public override string GetStatName()
	{
		return "CharJaegerParameterModify";
	}
}
