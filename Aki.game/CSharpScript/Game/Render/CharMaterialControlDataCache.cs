using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharMaterialControlDataCache
{
	public PD_CharacterControllerData_C? Data;

	public string? DataName;

	public int RefCount;

	public Stat? StatCharMaterialControlCacheData;

	public Stat? StatCharMaterialControlUpdate;

	public float WholeLoopTime;

	public float DataLoopEnd;

	public float DataLoopStart;

	public float DataLoopTime;

	public bool IgnoreTimeDilation;

	public bool MaskOriginEffect;

	public ECharacterControllerType? DataType;

	public HashSet<string>? OtherCases;

	public HashSet<string>? WeaponCases;

	public ECharacterMeshPart[]? SpecifiedParts;

	public string[]? CustomPartNames;

	public string[]? CustomExcludePartNames;

	public bool HiddenAfterEffect;

	public ECharacterBodySpecifiedType? SpecifiedBodyType;

	public ECharacterSlotSpecifiedType? SpecifiedSlotType;

	public ECharacterControllerApplyType? MaterialModifyType;

	public bool UseRim;

	public CharMaterialControlFloatGroup? RimRange;

	public CharMaterialControlColorGroup? RimColor;

	public CharMaterialControlFloatGroup? RimIntensity;

	public int RimUseTex;

	public Nullable RimChannel;

	public bool RimRevertProperty;

	public bool UseDissolve;

	public Nullable DissolveChannel;

	public CharMaterialControlFloatGroup? DissolveProgress;

	public CharMaterialControlFloatGroup? DissolveSmooth;

	public CharMaterialControlFloatGroup? DissolveColorIntensity;

	public CharMaterialControlColorGroup? DissolveColor;

	public bool DissolveRevertProperty;

	public bool UseOutline;

	public bool OutlineRevertProperty;

	public float OutlineUseTex;

	public bool UseOuterOutlineEffect;

	public CharMaterialControlFloatGroup? OutlineWidth;

	public CharMaterialControlColorGroup? OutlineColor;

	public CharMaterialControlFloatGroup? OutlineIntensity;

	public UMaterialInterface? ReplaceMaterialInterface;

	public bool UseParameterModify;

	public FName[]? ColorParameterNames;

	public CharMaterialControlColorGroup[]? ColorParameterValues;

	public FName[]? FloatParameterNames;

	public CharMaterialControlFloatGroup[]? FloatParameterValues;

	public bool RevertMaterial;

	public CharMaterialControlColorGroup? BaseColor;

	public CharMaterialControlColorGroup? EmissionColor;

	public CharMaterialControlFloatGroup? EmissionIntensity;

	public CharMaterialControlFloatGroup? BaseColorIntensity;

	public float BaseUseTex;

	public float EmissionUseTex;

	public bool UseColor;

	public bool ColorRevertProperty;

	public bool UseTextureSample;

	public UTexture2D? MaskTexture;

	public Nullable UvSelection;

	public float UseScreenUv;

	public CharMaterialControlColorGroup? TextureScaleAndOffset;

	public CharMaterialControlColorGroup? TextureSpeed;

	public CharMaterialControlColorGroup? TextureColorTint;

	public CharMaterialControlFloatGroup? Rotation;

	public float UseAlphaToMask;

	public CharMaterialControlFloatGroup? TextureMaskRange;

	public bool TextureSampleRevertProperty;

	public bool UseMotionOffset;

	public float MotionAffectVertexRange;

	public float MotionOffsetLength;

	public CharMaterialControlFloatGroup? MotionNoiseSpeed;

	public bool MotionOffsetRevertProperty;

	public bool UseDitherEffect;

	public CharMaterialControlFloatGroup? DitherValue;

	public bool DitherRevertProperty;

	public bool UseCustomMaterialEffect;

	public bool CustomRevertProperty;

	public FName[]? CustomColorParameterNames;

	public CharMaterialControlColorGroup[]? CustomColorParameterValues;

	public FName[]? CustomFloatParameterNames;

	public CharMaterialControlFloatGroup[]? CustomFloatParameterValues;

	public FName[]? CustomTextureParameterNames;

	public CharMaterialControlTextureGroup[]? CustomTextureParameterValues;

	public CharMaterialControlDataCache(string dataName, PD_CharacterControllerData_C data)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		//IL_086c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca3: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		DataName = dataName;
		string empty = string.Empty;
		_003C_003Ey__InlineArray2<string> buffer = default;
		buffer[0] = "Render_CharMaterialControlUpdate_";
		buffer[1] = dataName;
		StatCharMaterialControlUpdate = Stat.CreateNoFlameGraph(string.Join(empty, (ReadOnlySpan<string?>)buffer), "", "");
		string empty2 = string.Empty;
		_003C_003Ey__InlineArray2<string> buffer2 = default;
		buffer2[0] = "Render_CharMaterialControlCacheData_";
		buffer2[1] = dataName;
		StatCharMaterialControlCacheData = Stat.CreateNoFlameGraph(string.Join(empty2, (ReadOnlySpan<string?>)buffer2), "", "");
		RefCount = 0;
		MaskOriginEffect = data.MaskOriginEffect;
		DataType = TEnumAsByte<ECharacterControllerType>.op_Implicit(data.DataType);
		SMaterialControllerLoopTime loopTime = data.LoopTime;
		DataLoopEnd = loopTime.End;
		DataLoopStart = loopTime.Start;
		DataLoopTime = loopTime.Loop;
		WholeLoopTime = DataLoopStart + DataLoopTime + DataLoopEnd;
		IgnoreTimeDilation = data.IgnoreTimeDilation;
		SpecifiedBodyType = TEnumAsByte<ECharacterBodySpecifiedType>.op_Implicit(data.SpecifiedBodyType);
		SpecifiedSlotType = TEnumAsByte<ECharacterSlotSpecifiedType>.op_Implicit(data.SpecifiedSlotType);
		MaterialModifyType = TEnumAsByte<ECharacterControllerApplyType>.op_Implicit(data.MaterialModifyType);
		TArray<string> otherCases = data.OtherCases;
		int num = otherCases.Num();
		if (num > 0)
		{
			OtherCases = new HashSet<string>();
			for (int i = 0; i < num; i++)
			{
				OtherCases.Add(otherCases.Get(i));
			}
		}
		TArray<string> weaponCases = data.WeaponCases;
		num = weaponCases.Num();
		if (num > 0)
		{
			WeaponCases = new HashSet<string>();
			for (int j = 0; j < num; j++)
			{
				WeaponCases.Add(weaponCases.Get(j));
			}
		}
		TArray<TEnumAsByte<ECharacterMeshPart>> specifiedParts = data.SpecifiedParts;
		num = specifiedParts.Num();
		if (num > 0)
		{
			SpecifiedParts = new ECharacterMeshPart[num];
			for (int k = 0; k < num; k++)
			{
				SpecifiedParts[k] = TEnumAsByte<ECharacterMeshPart>.op_Implicit(specifiedParts.Get(k));
			}
		}
		TArray<string> customPartNames = data.CustomPartNames;
		num = customPartNames.Num();
		if (num > 0)
		{
			CustomPartNames = new string[num];
			for (int l = 0; l < num; l++)
			{
				CustomPartNames[l] = customPartNames.Get(l);
			}
		}
		TArray<string> customExcludePartNames = data.CustomExcludePartNames;
		num = customExcludePartNames.Num();
		if (num > 0)
		{
			CustomExcludePartNames = new string[num];
			for (int m = 0; m < num; m++)
			{
				CustomExcludePartNames[m] = customExcludePartNames.Get(m);
			}
		}
		UseRim = data.UseRim;
		if (UseRim)
		{
			RimUseTex = (data.RimUseTex ? 1 : 0);
			RimChannel = RenderUtil.GetSelectedChannel(TEnumAsByte<ECharacterControllerChannelSwitch>.op_Implicit(data.RimChannel));
			RimRevertProperty = data.RimRevertProperty_DEPRECATED;
			SMaterialControllerFloatGroup rimRange = data.RimRange;
			RimRange = new CharMaterialControlFloatGroup(rimRange.End, rimRange.Loop, rimRange.Start);
			SMaterialControllerColorGroup rimColor = data.RimColor;
			RimColor = new CharMaterialControlColorGroup(rimColor.End, rimColor.Loop, rimColor.Start);
			SMaterialControllerFloatGroup rimIntensity = data.RimIntensity;
			RimIntensity = new CharMaterialControlFloatGroup(rimIntensity.End, rimIntensity.Loop, rimIntensity.Start);
		}
		UseDissolve = data.UseDissolve;
		if (UseDissolve)
		{
			if (data.DissolveChannel == TEnumAsByte<ECharacterControllerChannelSwitch>.op_Implicit(ECharacterControllerChannelSwitch.RGB))
			{
				DissolveChannel = new FLinearColor(1f, 0f, 0f, 0f);
			}
			else
			{
				DissolveChannel = RenderUtil.GetSelectedChannel(TEnumAsByte<ECharacterControllerChannelSwitch>.op_Implicit(data.DissolveChannel));
			}
			SMaterialControllerFloatGroup dissolveProgress = data.DissolveProgress;
			DissolveProgress = new CharMaterialControlFloatGroup(dissolveProgress.End, dissolveProgress.Loop, dissolveProgress.Start);
			SMaterialControllerFloatGroup dissolveSmooth = data.DissolveSmooth;
			DissolveSmooth = new CharMaterialControlFloatGroup(dissolveSmooth.End, dissolveSmooth.Loop, dissolveSmooth.Start);
			SMaterialControllerFloatGroup dissolveColorIntensity = data.DissolveColorIntensity;
			DissolveColorIntensity = new CharMaterialControlFloatGroup(dissolveColorIntensity.End, dissolveColorIntensity.Loop, dissolveColorIntensity.Start);
			SMaterialControllerColorGroup dissolveColor = data.DissolveColor;
			DissolveColor = new CharMaterialControlColorGroup(dissolveColor.End, dissolveColor.Loop, dissolveColor.Start);
			DissolveRevertProperty = data.DissolveRevertProperty_DEPRECATED;
		}
		UseOutline = data.UseOutline;
		if (UseOutline)
		{
			OutlineRevertProperty = data.OutlineRevertProperty_DEPRECATED;
			OutlineUseTex = (data.OutlineUseTex ? 1 : 0);
			UseOuterOutlineEffect = data.UseOuterOutlineEffect;
			SMaterialControllerFloatGroup outlineWidth = data.OutlineWidth;
			OutlineWidth = new CharMaterialControlFloatGroup(outlineWidth.End, outlineWidth.Loop, outlineWidth.Start);
			SMaterialControllerColorGroup outlineColor = data.OutlineColor;
			OutlineColor = new CharMaterialControlColorGroup(outlineColor.End, outlineColor.Loop, outlineColor.Start);
			SMaterialControllerFloatGroup outlineIntensity = data.OutlineIntensity;
			OutlineIntensity = new CharMaterialControlFloatGroup(outlineIntensity.End, outlineIntensity.Loop, outlineIntensity.Start);
		}
		if (GlobalData.IsEs3 && data.MobileUseDifferentMaterial && data.ReplaceMaterialMobile != null)
		{
			ReplaceMaterialInterface = data.ReplaceMaterialMobile;
		}
		else
		{
			ReplaceMaterialInterface = data.ReplaceMaterial;
		}
		FName parameterName;
		if (ReplaceMaterialInterface != null)
		{
			UseParameterModify = data.UseParameterModify;
			RevertMaterial = data.RevertMaterial_DEPRECATED;
			TArray<SMaterialControllerColorParameter> colorParameters = data.ColorParameters;
			num = colorParameters.Num();
			if (num > 0)
			{
				ColorParameterNames = new FName[num];
				List<CharMaterialControlColorGroup> list = new List<CharMaterialControlColorGroup>();
				List<FName> list2 = new List<FName>();
				for (int n = 0; n < num; n++)
				{
					SMaterialControllerColorParameter sMaterialControllerColorParameter = colorParameters.Get(n);
					parameterName = sMaterialControllerColorParameter.ParameterName;
					if (!parameterName.Equals(FNameUtil.NONE))
					{
						list2.Add(sMaterialControllerColorParameter.ParameterName);
						SMaterialControllerColorGroup parameterValue = sMaterialControllerColorParameter.ParameterValue;
						list.Add(new CharMaterialControlColorGroup(parameterValue.End, parameterValue.Loop, parameterValue.Start));
					}
				}
				ColorParameterNames = list2.ToArray();
				ColorParameterValues = list.ToArray();
			}
			TArray<SMaterialControllerFloatParameter> floatParameters = data.FloatParameters;
			num = floatParameters.Num();
			if (num > 0)
			{
				FloatParameterNames = new FName[num];
				List<CharMaterialControlFloatGroup> list3 = new List<CharMaterialControlFloatGroup>();
				List<FName> list4 = new List<FName>();
				for (int num2 = 0; num2 < num; num2++)
				{
					SMaterialControllerFloatParameter sMaterialControllerFloatParameter = floatParameters.Get(num2);
					parameterName = sMaterialControllerFloatParameter.ParameterName;
					if (!parameterName.Equals(FNameUtil.NONE))
					{
						list4.Add(sMaterialControllerFloatParameter.ParameterName);
						SMaterialControllerFloatGroup parameterValue2 = sMaterialControllerFloatParameter.ParameterValue;
						list3.Add(new CharMaterialControlFloatGroup(parameterValue2.End, parameterValue2.Loop, parameterValue2.Start));
					}
				}
				FloatParameterNames = list4.ToArray();
				FloatParameterValues = list3.ToArray();
			}
		}
		UseColor = data.UseColor;
		if (UseColor)
		{
			SMaterialControllerColorGroup baseColor = data.BaseColor;
			BaseColor = new CharMaterialControlColorGroup(baseColor.End, baseColor.Loop, baseColor.Start);
			SMaterialControllerColorGroup emissionColor = data.EmissionColor;
			EmissionColor = new CharMaterialControlColorGroup(emissionColor.End, emissionColor.Loop, emissionColor.Start);
			SMaterialControllerFloatGroup emissionIntensity = data.EmissionIntensity;
			EmissionIntensity = new CharMaterialControlFloatGroup(emissionIntensity.End, emissionIntensity.Loop, emissionIntensity.Start);
			SMaterialControllerFloatGroup baseColorIntensity = data.BaseColorIntensity;
			BaseColorIntensity = new CharMaterialControlFloatGroup(baseColorIntensity.End, baseColorIntensity.Loop, baseColorIntensity.Start);
			BaseUseTex = (data.BaseUseTex ? 1 : 0);
			EmissionUseTex = (data.EmissionUseTex ? 1 : 0);
			ColorRevertProperty = data.ColorRevertProperty_DEPRECATED;
		}
		UseTextureSample = data.UseTextureSample;
		if (UseTextureSample)
		{
			MaskTexture = data.MaskTexture;
			UseScreenUv = 0f;
			switch (TEnumAsByte<ECharacterControllerUVSwitch>.op_Implicit(data.UVSelection))
			{
			case ECharacterControllerUVSwitch.UV1:
				UvSelection = new FLinearColor(1f, 0f, 0f, 0f);
				break;
			case ECharacterControllerUVSwitch.UV2:
				UvSelection = new FLinearColor(0f, 1f, 0f, 0f);
				break;
			case ECharacterControllerUVSwitch.UV3:
				UvSelection = new FLinearColor(0f, 0f, 1f, 0f);
				break;
			case ECharacterControllerUVSwitch.UV4:
				UvSelection = new FLinearColor(0f, 0f, 0f, 1f);
				break;
			case ECharacterControllerUVSwitch.ScreenUV:
				UseScreenUv = 1f;
				UvSelection = new FLinearColor(0f, 0f, 0f, 0f);
				break;
			default:
				UvSelection = new FLinearColor(0f, 0f, 0f, 0f);
				break;
			}
			SMaterialControllerColorGroup textureScaleAndOffset = data.TextureScaleAndOffset;
			TextureScaleAndOffset = new CharMaterialControlColorGroup(textureScaleAndOffset.End, textureScaleAndOffset.Loop, textureScaleAndOffset.Start);
			SMaterialControllerColorGroup textureSpeed = data.TextureSpeed;
			TextureSpeed = new CharMaterialControlColorGroup(textureSpeed.End, textureSpeed.Loop, textureSpeed.Start);
			SMaterialControllerColorGroup textureColorTint = data.TextureColorTint;
			TextureColorTint = new CharMaterialControlColorGroup(textureColorTint.End, textureColorTint.Loop, textureColorTint.Start);
			SMaterialControllerFloatGroup rotation = data.Rotation;
			Rotation = new CharMaterialControlFloatGroup(rotation.End, rotation.Loop, rotation.Start);
			SMaterialControllerFloatGroup textureMaskRange = data.TextureMaskRange;
			TextureMaskRange = new CharMaterialControlFloatGroup(textureMaskRange.End, textureMaskRange.Loop, textureMaskRange.Start);
			UseAlphaToMask = (data.UseAlphaToMask ? 1 : 0);
			TextureSampleRevertProperty = data.TextureSampleRevertProperty;
		}
		UseMotionOffset = data.UseMotionOffset;
		if (UseMotionOffset)
		{
			MotionAffectVertexRange = data.MotionAffectVertexRange;
			MotionOffsetLength = data.MotionOffsetLength;
			SMaterialControllerFloatGroup motionNoiseSpeed = data.MotionNoiseSpeed;
			MotionNoiseSpeed = new CharMaterialControlFloatGroup(motionNoiseSpeed.End, motionNoiseSpeed.Loop, motionNoiseSpeed.Start);
			MotionOffsetRevertProperty = data.MotionOffsetRevertProperty_DEPRECATED;
		}
		UseDitherEffect = data.UseDitherEffect;
		if (UseDitherEffect)
		{
			SMaterialControllerFloatGroup ditherValue = data.DitherValue;
			DitherValue = new CharMaterialControlFloatGroup(ditherValue.End, ditherValue.Loop, ditherValue.Start);
			DitherRevertProperty = data.DitherRevertProperty_DEPRECATED;
		}
		UseCustomMaterialEffect = data.UseCustomMaterialEffect;
		if (UseCustomMaterialEffect)
		{
			CustomRevertProperty = data.CustomRevertProperty_DEPRECATED;
			TArray<SMaterialControllerColorParameter> customColorParameters = data.CustomColorParameters;
			num = customColorParameters.Num();
			if (num > 0)
			{
				List<FName> list5 = new List<FName>();
				List<CharMaterialControlColorGroup> list6 = new List<CharMaterialControlColorGroup>();
				for (int num3 = 0; num3 < num; num3++)
				{
					SMaterialControllerColorParameter sMaterialControllerColorParameter2 = customColorParameters.Get(num3);
					parameterName = sMaterialControllerColorParameter2.ParameterName;
					if (!parameterName.Equals(FNameUtil.NONE))
					{
						list5.Add(sMaterialControllerColorParameter2.ParameterName);
						SMaterialControllerColorGroup parameterValue3 = sMaterialControllerColorParameter2.ParameterValue;
						list6.Add(new CharMaterialControlColorGroup(parameterValue3.End, parameterValue3.Loop, parameterValue3.Start));
					}
				}
				CustomColorParameterNames = list5.ToArray();
				CustomColorParameterValues = list6.ToArray();
			}
			TArray<SMaterialControllerFloatParameter> customFloatParameters = data.CustomFloatParameters;
			num = customFloatParameters.Num();
			if (num > 0)
			{
				List<FName> list7 = new List<FName>();
				List<CharMaterialControlFloatGroup> list8 = new List<CharMaterialControlFloatGroup>();
				for (int num4 = 0; num4 < num; num4++)
				{
					SMaterialControllerFloatParameter sMaterialControllerFloatParameter2 = customFloatParameters.Get(num4);
					parameterName = sMaterialControllerFloatParameter2.ParameterName;
					if (!parameterName.Equals(FNameUtil.NONE))
					{
						list7.Add(sMaterialControllerFloatParameter2.ParameterName);
						SMaterialControllerFloatGroup parameterValue4 = sMaterialControllerFloatParameter2.ParameterValue;
						list8.Add(new CharMaterialControlFloatGroup(parameterValue4.End, parameterValue4.Loop, parameterValue4.Start));
					}
				}
				CustomFloatParameterNames = list7.ToArray();
				CustomFloatParameterValues = list8.ToArray();
			}
			TArray<SMaterialControllerTextureParameter> customTextureParameters = data.CustomTextureParameters;
			num = customTextureParameters.Num();
			if (num > 0)
			{
				List<FName> list9 = new List<FName>();
				List<CharMaterialControlTextureGroup> list10 = new List<CharMaterialControlTextureGroup>();
				for (int num5 = 0; num5 < num; num5++)
				{
					SMaterialControllerTextureParameter sMaterialControllerTextureParameter = customTextureParameters.Get(num5);
					parameterName = sMaterialControllerTextureParameter.ParameterName;
					if (!parameterName.Equals(FNameUtil.NONE))
					{
						list9.Add(sMaterialControllerTextureParameter.ParameterName);
						SMaterialControllerTextureGroup parameterValue5 = sMaterialControllerTextureParameter.ParameterValue;
						list10.Add(new CharMaterialControlTextureGroup(parameterValue5.End, parameterValue5.Loop, parameterValue5.Start));
					}
				}
				CustomTextureParameterNames = list9.ToArray();
				CustomTextureParameterValues = list10.ToArray();
			}
		}
		HiddenAfterEffect = data.HiddenAfterEffect;
	}
}
