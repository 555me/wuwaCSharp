using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharPropertyModifier : CharRenderBase
{
	private CharMaterialContainer? MaterialContainer;

	private CharMaterialContainerV2? MaterialContainerV2;

	private Dictionary<int, PropertyTimeCounter>? AllCurveData;

	private int IndexCount;

	private List<int>? TempRemoveList;

	public override void Start()
	{
		IndexCount = 0;
		AllCurveData = new Dictionary<int, PropertyTimeCounter>();
		TempRemoveList = new List<int>();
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
			Log.Instance.Error((ELogModule)77, (ELogAuthor)26, "材质属性编辑器初始化失败，不存在CharMaterialContainer", new ReadOnlySpan<(string, object)>(("Actor", (object)((UActorComponent)GetRenderingComponent()).GetOwner())));
		}
		else
		{
			OnInitSuccess();
		}
	}

	public void UpdateCurveData(float delta, PropertyTimeCounter data)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		data.Factor = data.Counter / data.WholeTime;
		if (data.DataType == EPropertyCurveDataType.Float)
		{
			float value = RenderUtil.GetFloat(data.CurveFloatData, data.Factor);
			SetPropertyFloat(data.BodyType, data.SectionIndex, data.SlotType, data.PropertyName, value);
		}
		else
		{
			FLinearColor color = RenderUtil.GetColor(data.CurveColorData, data.Factor);
			SetPropertyColor(data.BodyType, data.SectionIndex, data.SlotType, data.PropertyName, color);
		}
		data.Counter += delta;
	}

	public override void Update()
	{
		float deltaTime = GetDeltaTime();
		foreach (PropertyTimeCounter value in AllCurveData.Values)
		{
			UpdateCurveData(deltaTime, value);
		}
		foreach (PropertyTimeCounter value2 in AllCurveData.Values)
		{
			if (value2.Counter >= value2.WholeTime)
			{
				TempRemoveList.Add(value2.Id);
			}
		}
		if (TempRemoveList.Count <= 0)
		{
			return;
		}
		foreach (int tempRemove in TempRemoveList)
		{
			AllCurveData.Remove(tempRemove);
		}
		TempRemoveList = new List<int>();
	}

	public bool SetPropertyFloat(ECharacterBodySpecifiedType bodyType, int sectionIndex, ECharacterSlotSpecifiedType slotType, Nullable propertyName, float value)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (!propertyName.HasValue)
		{
			return false;
		}
		if (sectionIndex >= 0)
		{
			Log.Instance.Error((ELogModule)77, (ELogAuthor)26, "SetColor: 不支持指定SectionIndex", default(ReadOnlySpan<(string, object)>));
		}
		if (MaterialContainer != null)
		{
			MaterialContainer.SetFloat(propertyName, value, bodyType, slotType);
			return true;
		}
		if (MaterialContainerV2 != null)
		{
			MaterialContainerV2.SetFloatUpdateParamPermanent(propertyName.Value, value, (EKuroCharBodySpecifiedType)bodyType, (EKuroCharSlotSpecifiedType)slotType);
			return true;
		}
		return false;
	}

	public bool SetPropertyColor(ECharacterBodySpecifiedType bodyType, int sectionIndex, ECharacterSlotSpecifiedType slotType, Nullable propertyName, FLinearColor value)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (!propertyName.HasValue)
		{
			return false;
		}
		if (sectionIndex >= 0)
		{
			Log.Instance.Error((ELogModule)77, (ELogAuthor)26, "SetColor: 不支持指定SectionIndex", default(ReadOnlySpan<(string, object)>));
		}
		if (MaterialContainer != null)
		{
			MaterialContainer.SetColor(propertyName, value, bodyType, slotType);
			return true;
		}
		if (MaterialContainerV2 != null)
		{
			MaterialContainerV2.SetColorUpdateParamPermanent(propertyName.Value, value, (EKuroCharBodySpecifiedType)bodyType, (EKuroCharSlotSpecifiedType)slotType);
			return true;
		}
		return false;
	}

	public bool SetPropertyLinearFloat(ECharacterBodySpecifiedType bodyType, int sectionIndex, ECharacterSlotSpecifiedType slotType, FName propertyName, PD_CurveFloatData_C value, float factor = -1f)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (MaterialContainer != null || MaterialContainerV2 != null)
		{
			if (!(factor < 0f))
			{
				if (sectionIndex >= 0)
				{
					Log.Instance.Error((ELogModule)77, (ELogAuthor)26, "SetPropertyLinearFloat: 不支持指定SectionIndex", default(ReadOnlySpan<(string, object)>));
				}
				float value2 = RenderUtil.GetFloat(value.FloatData, factor);
				if (MaterialContainer != null)
				{
					MaterialContainer.SetFloat(propertyName, value2, bodyType, slotType);
					return true;
				}
				if (MaterialContainerV2 != null)
				{
					MaterialContainerV2.SetFloatUpdateParamPermanent(propertyName, value2, (EKuroCharBodySpecifiedType)bodyType, (EKuroCharSlotSpecifiedType)slotType);
					return true;
				}
				return true;
			}
			IndexCount++;
			PropertyTimeCounter propertyTimeCounter = new PropertyTimeCounter();
			propertyTimeCounter.Init(IndexCount, bodyType, sectionIndex, slotType, propertyName, value.FloatData, null, value.Time, EPropertyCurveDataType.Float);
			AllCurveData[IndexCount] = propertyTimeCounter;
		}
		return false;
	}

	public bool SetPropertyLinearColor(ECharacterBodySpecifiedType bodyType, int sectionIndex, ECharacterSlotSpecifiedType slotType, FName propertyName, PD_CurveLinearColorData_C value, float factor = -1f)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (MaterialContainer != null || MaterialContainerV2 != null)
		{
			if (!(factor < 0f))
			{
				if (sectionIndex >= 0)
				{
					Log.Instance.Error((ELogModule)77, (ELogAuthor)26, "SetPropertyLinearColor: 不支持指定SectionIndex", default(ReadOnlySpan<(string, object)>));
				}
				FLinearColor color = RenderUtil.GetColor(value.LinearColor, factor);
				if (MaterialContainer != null)
				{
					MaterialContainer.SetColor(propertyName, color, bodyType, slotType);
					return true;
				}
				if (MaterialContainerV2 != null)
				{
					MaterialContainerV2.SetColorUpdateParamPermanent(propertyName, color, (EKuroCharBodySpecifiedType)bodyType, (EKuroCharSlotSpecifiedType)slotType);
					return true;
				}
				return true;
			}
			IndexCount++;
			PropertyTimeCounter propertyTimeCounter = new PropertyTimeCounter();
			propertyTimeCounter.Init(IndexCount, bodyType, sectionIndex, slotType, propertyName, null, value.LinearColor, value.Time, EPropertyCurveDataType.Color);
			AllCurveData[IndexCount] = propertyTimeCounter;
		}
		return false;
	}

	public override int GetComponentId()
	{
		return 6;
	}

	public override string GetStatName()
	{
		return "CharPropertyModifier";
	}
}
