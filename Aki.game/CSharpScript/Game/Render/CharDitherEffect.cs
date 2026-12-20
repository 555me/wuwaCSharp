using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharDitherEffect : CharRenderBase
{
	public CharMaterialContainer? MaterialContainer;

	public CharMaterialContainerV2? MaterialContainerV2;

	private float DitheringRate = -0f;

	private float DitherOutRangeA = -0f;

	private float DitherOutRangeB = -0f;

	private ECharacterDitherType DitherType;

	private float CachedDitherRate = -0f;

	private bool IsDithering;

	private Dictionary<ECharacterDitherType, bool>? DitherTypeMap;

	private bool OnlyDitherInMainPass;

	private readonly List<EKuroCharMeshPart> DitherMask = new List<EKuroCharMeshPart>();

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
		CachedDitherRate = 1f;
		DitheringRate = 0f;
		DitherOutRangeA = -0.2f;
		DitherOutRangeB = 1f;
		DitherType = ECharacterDitherType.UnDefined;
		IsDithering = false;
		DitherTypeMap = new Dictionary<ECharacterDitherType, bool>();
		OnInitSuccess();
	}

	public override void OnResetRenderState()
	{
		SetDitherRate(1f);
		DitherType = ECharacterDitherType.UnDefined;
		IsDithering = false;
		DitherTypeMap.Clear();
	}

	public void UpdateNpcDitherComponent()
	{
	}

	public void SetDitherEffect(float ditherRate, ECharacterDitherType ditherType)
	{
		if (ditherRate == CachedDitherRate)
		{
			return;
		}
		if (!(ditherRate < 0f) && !(ditherRate >= 1f))
		{
			DitherTypeMap[ditherType] = true;
			if (DitherType == ditherType || (int)DitherType < (int)ditherType)
			{
				DitherType = ditherType;
				if (!IsDithering)
				{
					EnableDitherEffect();
				}
				SetDitherRate(ditherRate);
			}
			return;
		}
		if (DitherTypeMap.ContainsKey(ditherType))
		{
			DitherTypeMap[ditherType] = false;
		}
		bool flag = false;
		ECharacterDitherType eCharacterDitherType = ECharacterDitherType.UnDefined;
		foreach (KeyValuePair<ECharacterDitherType, bool> item in DitherTypeMap)
		{
			bool value = item.Value;
			ECharacterDitherType key = item.Key;
			flag |= value;
			if (value && (int)eCharacterDitherType < (int)key)
			{
				eCharacterDitherType = key;
			}
		}
		DitherType = eCharacterDitherType;
		if (!flag && IsDithering)
		{
			RemoveDitherEffect();
		}
	}

	public void SetDitherMask(IEnumerable<EKuroCharMeshPart> mask, bool onlyDitherInMainPass)
	{
		DitherMask.Clear();
		DitherMask.AddRange(mask);
		OnlyDitherInMainPass = onlyDitherInMainPass;
		if (IsDithering)
		{
			DoRemoveDither();
			DoEnableDither();
			DoSetDitherParams(DitheringRate);
		}
	}

	public void RemoveDitherEffect()
	{
		DoRemoveDither();
		SetDitherRate(1f);
		IsDithering = false;
	}

	public void TempRemoveDither()
	{
		if (IsDithering)
		{
			DoRemoveDither();
		}
	}

	public void TempRecoverDither()
	{
		if (IsDithering)
		{
			DoEnableDither();
		}
	}

	private void EnableDitherEffect()
	{
		DoEnableDither();
		IsDithering = true;
	}

	public override void PreBodyInfoRuntimeInit(FName bodyName)
	{
		if (IsDithering)
		{
			DoRemoveDither();
		}
	}

	public override void PostBodyInfoRuntimeInit(FName bodyName)
	{
		if (IsDithering)
		{
			DoEnableDither();
			DoSetDitherParams(DitheringRate);
		}
	}

	public override void Update()
	{
	}

	public override int GetComponentId()
	{
		return 3;
	}

	public float GetDitherRate()
	{
		return CachedDitherRate;
	}

	private void SetDitherRate(float ditherRate)
	{
		DitheringRate = MathUtils.Instance.RangeClamp(ditherRate, 0f, 1f, DitherOutRangeA, DitherOutRangeB);
		if (!((double)Math.Abs(CachedDitherRate - ditherRate) < 1E-06))
		{
			DoSetDitherParams(DitheringRate);
			CachedDitherRate = ditherRate;
		}
	}

	private void DoEnableDither()
	{
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		if (GetRenderingComponent().RenderType != ECharacterRenderingType.Npc)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CharName", GetRenderingComponent()?.GetCachedOwnerName());
			buffer[1] = ("Entity", ((ObjectBase)(GetRenderingComponent()?.GetCachedOwnerEntity()?)).Id);
			buffer[2] = ("Type", DitherType);
			instance.Info((ELogModule)77, (ELogAuthor)26, "CharacterEnableDither", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (MaterialContainerV2 != null)
		{
			MaterialContainerV2.AddAlphaTestCount((EKuroCharBodySpecifiedType)0);
			if (DitherMask.Count > 0)
			{
				foreach (EKuroCharMeshPart item in DitherMask)
				{
					MaterialContainerV2.SetFloatUpdateParamPermanent(RenderConfig.UseDitherEffect, 1f, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0, item);
				}
				return;
			}
			MaterialContainerV2.SetFloatUpdateParamPermanent(RenderConfig.UseDitherEffect, 1f, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0);
		}
		else if (MaterialContainer != null)
		{
			MaterialContainer.UseAlphaTestCommon();
			MaterialContainer.SetFloat(RenderConfig.UseDitherEffect, 1f);
		}
	}

	private void DoSetDitherParams(float value)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (MaterialContainerV2 != null)
		{
			MaterialContainerV2.SetFloatUpdateParamPermanent(RenderConfig.DitherValue, OnlyDitherInMainPass ? 1.2f : value, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0);
			MaterialContainerV2.SetFloatUpdateParamPermanent(RenderConfig.DitherValueMainPass, OnlyDitherInMainPass ? value : 1.2f, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0);
		}
		else if (MaterialContainer != null)
		{
			MaterialContainer.SetFloat(RenderConfig.DitherValue, OnlyDitherInMainPass ? 1.2f : value);
			MaterialContainer.SetFloat(RenderConfig.DitherValueMainPass, OnlyDitherInMainPass ? value : 1.2f);
		}
	}

	private void DoRemoveDither()
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("CharName", GetRenderingComponent()?.GetCachedOwnerName());
		buffer[1] = ("Entity", ((ObjectBase)(GetRenderingComponent()?.GetCachedOwnerEntity()?)).Id);
		buffer[2] = ("Type", DitherType);
		instance.Info((ELogModule)77, (ELogAuthor)26, "CharacterDisableDither", (ReadOnlySpan<(string, object)>)buffer);
		if (MaterialContainerV2 != null)
		{
			MaterialContainerV2.RemoveFloatUpdateParamPermanent(RenderConfig.UseDitherEffect, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0);
			MaterialContainerV2.RemoveFloatUpdateParamPermanent(RenderConfig.DitherValue, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0);
			MaterialContainerV2.RemoveFloatUpdateParamPermanent(RenderConfig.DitherValueMainPass, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0);
			MaterialContainerV2.RemoveAlphaTestCount((EKuroCharBodySpecifiedType)0);
		}
		else if (MaterialContainer != null)
		{
			MaterialContainer.RevertAlphaTestCommon();
			MaterialContainer.SetFloat(RenderConfig.UseDitherEffect, 0f);
		}
	}

	public override string GetStatName()
	{
		return "CharDitherEffect";
	}
}
