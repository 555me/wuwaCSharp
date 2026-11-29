using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;
using UnrealEngine.Extension;

public class ProjectionPhotoSlider : UiPanelBase
{
	private enum EViewComponent
	{
		NiaBgPoint,
		PnlHandle,
		SprCursor,
		SprPointLine,
		SprConfirm,
		NiaGlow,
		NiaCalibration,
		NiaRange
	}

	private const float VerticalOffsetMin = 0.45f;

	private const string RIGHT_RANGE_AUDIO_EVENT = "play_interact_camera_ui_slider_flash";

	private float originValue;

	private float targetValue;

	private float sliderTolerance;

	private bool isHorizontal;

	private bool finishFlag;

	private bool valueFirstChange;

	private bool isAxisInput;

	private bool wasAxisInput;

	private bool uiIncreaseAxisInput;

	private bool uiReduceAxisInput;

	private LevelSequencePlayer? sequencePlayer;

	private UUISliderComponent rootSlider;

	private UUINiagara niaBgPoint;

	private UUINiagara niaGlow;

	private UUINiagara niaRange;

	private UUIItem itemConfirm;

	private UUISprite cursorSprite;

	private UUISprite pointLineSprite;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUINiagara)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUINiagara)),
			(6, typeof(UUINiagara)),
			(7, typeof(UUINiagara))
		};
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		object obj;
		if (rootItem == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)rootItem).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISliderComponent.StaticClass())) : null);
		}
		rootSlider = (UUISliderComponent)((obj is UUISliderComponent) ? obj : null);
		UUISliderComponent val = rootSlider;
		if (val != null)
		{
			val.SetValue(originValue, true);
		}
		if (rootSlider != null)
		{
			rootSlider.OnValueChangeCb.Bind((Action<float>)OnValueChange);
			rootSlider.OnPointUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointUp);
		}
		niaBgPoint = GetUiNiagara(0);
		niaGlow = GetUiNiagara(5);
		UUINiagara val2 = niaGlow;
		if (val2 != null)
		{
			((UUIItem)val2).SetUIActive(false);
		}
		niaRange = GetUiNiagara(7);
		UUINiagara val3 = niaRange;
		if (val3 != null)
		{
			((UUIItem)val3).SetUIActive(false);
		}
		ApplyNiaRangeAnchorByTarget();
		itemConfirm = GetItem(4);
		UUIItem val4 = itemConfirm;
		if (val4 != null)
		{
			val4.SetUIActive(false);
		}
		cursorSprite = GetSprite(2);
		pointLineSprite = GetSprite(3);
		UUINiagara val5 = niaBgPoint;
		if (val5 != null)
		{
			val5.SetNiagaraVarFloat("Offset", GetSliderOffsetValue(originValue));
		}
		UMaterialParameterCollection sceneCaptureParameterCollection = RenderDataManager.Instance.GetSceneCaptureParameterCollection();
		string text = (isHorizontal ? "BlurIntensity" : "ColorSplitIntensity");
		if (sceneCaptureParameterCollection != null)
		{
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), sceneCaptureParameterCollection, FNameUtil.GetDynamicFName(text).Value, 0f);
		}
		EventSystem.Instance.Add(EEventName.OnProjectionPhotoFinishDrag, (Action)OnProjectionPhotoFinishDrag);
		if (!isHorizontal)
		{
			InputDistributeController.Instance.BindAxis("UiScroll1", OnAxisInput);
		}
		else
		{
			InputDistributeController.Instance.BindAxes(new string[2] { "UiIncrease", "UiReduce" }, OnAxisInput);
		}
		sequencePlayer = new LevelSequencePlayer(RootItem);
		return base.OnBeforeStartAsync();
	}

	protected override void OnAfterShow()
	{
		if (RootItem != null)
		{
			RootItem.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (rootSlider != null)
		{
			((FScriptDelegate)rootSlider.OnValueChangeCb).Unbind();
			((FScriptDelegate)rootSlider.OnPointUpCallBack).Unbind();
		}
		if (!isHorizontal)
		{
			InputDistributeController.Instance.UnBindAxis("UiScroll1", OnAxisInput);
		}
		else
		{
			InputDistributeController.Instance.UnBindAxes(new string[2] { "UiIncrease", "UiReduce" }, OnAxisInput);
		}
		EventSystem.Instance.Remove(EEventName.OnProjectionPhotoFinishDrag, (Action)OnProjectionPhotoFinishDrag);
		sequencePlayer?.Clear();
		sequencePlayer = null;
	}

	public void SetConfig(float originValue, float targetValue, float sliderTolerance, bool isHorizontal)
	{
		this.originValue = originValue;
		this.targetValue = targetValue;
		this.sliderTolerance = sliderTolerance;
		this.isHorizontal = isHorizontal;
	}

	private void OnValueChange(float value)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if (valueFirstChange && isHorizontal)
		{
			valueFirstChange = false;
			EventSystem.Instance.Emit(EEventName.OnHorizontalSliderValueFirstChange);
		}
		bool flag = finishFlag;
		finishFlag = Math.Abs(value - targetValue) < sliderTolerance;
		if (flag != finishFlag)
		{
			PlayRangeSequence(finishFlag);
		}
		if (!flag && finishFlag)
		{
			AudioSystem.Instance.PostEvent("play_interact_camera_ui_slider_flash");
		}
		UpdateIndicatorChangeColor();
		float sliderOffsetValue = GetSliderOffsetValue(value);
		UUINiagara val = niaBgPoint;
		if (val != null)
		{
			val.SetNiagaraVarFloat("Offset", sliderOffsetValue);
		}
		float normalizedDistance = GetNormalizedDistance(value, targetValue);
		UMaterialParameterCollection sceneCaptureParameterCollection = RenderDataManager.Instance.GetSceneCaptureParameterCollection();
		string text = (isHorizontal ? "BlurIntensity" : "ColorSplitIntensity");
		if (sceneCaptureParameterCollection != null)
		{
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), sceneCaptureParameterCollection, FNameUtil.GetDynamicFName(text).Value, normalizedDistance);
		}
	}

	private void OnPointUp(ULGUIPointerEventData eventData)
	{
		FinishEffect();
	}

	private void OnProjectionPhotoFinishDrag()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDisabled() && RootItem != null)
		{
			RootItem.SetUIActive(true);
			valueFirstChange = true;
			UMaterialParameterCollection sceneCaptureParameterCollection = RenderDataManager.Instance.GetSceneCaptureParameterCollection();
			string text = (isHorizontal ? "BlurIntensity" : "ColorSplitIntensity");
			float normalizedDistance = GetNormalizedDistance(originValue, targetValue);
			if (sceneCaptureParameterCollection != null)
			{
				UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), sceneCaptureParameterCollection, FNameUtil.GetDynamicFName(text).Value, normalizedDistance);
			}
		}
	}

	private void PlayRangeSequence(bool isFinish)
	{
		sequencePlayer?.StopPlayingSequence();
		sequencePlayer?.PlayLevelSequenceByName(isFinish ? "On" : "Off");
	}

	private void FinishEffect()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Emit(EEventName.OnProjectionPhotoSliderEndDrag);
		if (finishFlag)
		{
			UUINiagara val = niaGlow;
			if (val != null)
			{
				((UUIItem)val).SetUIActive(true);
			}
			UUISliderComponent val2 = rootSlider;
			if (val2 != null)
			{
				((UUISelectableComponent)val2).SetSelfInteractive(false);
			}
			UUINiagara val3 = niaBgPoint;
			if (val3 != null)
			{
				((UUIItem)val3).SetAlpha(0.5f);
			}
			UUISprite val4 = cursorSprite;
			if (val4 != null)
			{
				Nullable val5 = ((UUIItem)cursorSprite).changeColor;
				((UUIItem)val4).SetChangeColor(false, ref val5);
			}
			UUISprite val6 = pointLineSprite;
			if (val6 != null)
			{
				Nullable val5 = ((UUIItem)pointLineSprite).changeColor;
				((UUIItem)val6).SetChangeColor(false, ref val5);
			}
			UUISprite val7 = cursorSprite;
			if (val7 != null)
			{
				((UUIBatchGeometryRenderable)val7).SetIsGray(true);
			}
			UUISprite val8 = pointLineSprite;
			if (val8 != null)
			{
				((UUIBatchGeometryRenderable)val8).SetIsGray(true);
			}
		}
	}

	private void OnAxisInput(string axisName, float value, InputIdentification _)
	{
		if (!GetActive())
		{
			return;
		}
		wasAxisInput = isAxisInput;
		if (isHorizontal)
		{
			if (axisName == "UiIncrease")
			{
				uiIncreaseAxisInput = value != 0f;
			}
			else if (axisName == "UiReduce")
			{
				uiReduceAxisInput = value != 0f;
			}
			isAxisInput = uiIncreaseAxisInput || uiReduceAxisInput;
		}
		else
		{
			isAxisInput = value != 0f;
		}
		if (wasAxisInput && !isAxisInput)
		{
			FinishEffect();
		}
	}

	private float GetSliderTrackWidth()
	{
		UUIItem? sliderTrackUiItem = GetSliderTrackUiItem();
		float num = ((sliderTrackUiItem != null) ? sliderTrackUiItem.GetWidth() : 0f);
		if (!(num > 0f))
		{
			return 0f;
		}
		return num;
	}

	private UUIItem? GetSliderTrackUiItem()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		UUISliderComponent val = rootSlider;
		if (val != null)
		{
			UUIItem val2 = TryItem(TWeakObjectPtr<UUIItem>.op_Implicit(val.FillArea));
			if (val2 != null)
			{
				return val2;
			}
			UUIItem val3 = TryItem(TWeakObjectPtr<UUIItem>.op_Implicit(val.HandleArea));
			if (val3 != null)
			{
				return val3;
			}
			UUIItem val4 = TryItem(TWeakObjectPtr<UUIItem>.op_Implicit(val.Fill));
			if (val4 != null)
			{
				return val4;
			}
		}
		return GetItem(1);
		static UUIItem? TryItem(UUIItem? item)
		{
			if (item == null || !(item.GetWidth() > 0f))
			{
				return null;
			}
			return item;
		}
	}

	private void ApplyNiaRangeAnchorByTarget()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDisabled() && niaRange != null)
		{
			float sliderTrackWidth = GetSliderTrackWidth();
			if (!(sliderTrackWidth <= 0f))
			{
				float num = (isHorizontal ? 1f : 0.55f);
				float num2 = (GetSliderOffsetValue(targetValue) - GetSliderOffsetValue(0.5f)) / num * sliderTrackWidth;
				FVector2D anchorOffset = ((UUIItem)niaRange).GetAnchorOffset();
				((UUIItem)niaRange).SetAnchorOffset(new FVector2D(num2, anchorOffset.Y));
			}
		}
	}

	private void UpdateIndicatorChangeColor()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !finishFlag;
		UUISprite val = cursorSprite;
		if (val != null)
		{
			bool flag2 = flag;
			Nullable val2 = ((UUIItem)cursorSprite).changeColor;
			((UUIItem)val).SetChangeColor(flag2, ref val2);
		}
		UUISprite val3 = pointLineSprite;
		if (val3 != null)
		{
			bool flag3 = flag;
			Nullable val2 = ((UUIItem)pointLineSprite).changeColor;
			((UUIItem)val3).SetChangeColor(flag3, ref val2);
		}
	}

	private bool IsDisabled()
	{
		if (originValue == -1f)
		{
			return targetValue == -1f;
		}
		return false;
	}

	private float GetSliderOffsetValue(float value)
	{
		if (!isHorizontal)
		{
			return 0.45f + value * 0.55f;
		}
		return value;
	}

	private float GetNormalizedDistance(float value, float targetValue)
	{
		float num = Math.Max(targetValue, 1f - targetValue);
		return Math.Min(Math.Abs(value - targetValue) / num, 1f);
	}

	public bool IsFinish()
	{
		if (IsDisabled())
		{
			return true;
		}
		return finishFlag;
	}
}
