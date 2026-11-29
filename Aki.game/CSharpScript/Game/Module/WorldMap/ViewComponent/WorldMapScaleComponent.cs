using System;
using CSharpScript.Game.Module.Map.Base;
using CSharpScript.Game.Module.Map.View.BaseMap;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.ViewComponent;

public class WorldMapScaleComponent : MapComponent
{
	public delegate void TScaleChangeEvent(float oldScale, float newScale, EMapScaleSetType type);

	private float _mapScaleInner;

	private bool _mapScaleDirty;

	private ULTweener? ScaleTweener;

	private FLTweenFloatSetterDynamic? ScaleTweenerDelegate;

	private float ScaleTweenFrom;

	private float ScaleTweenTo;

	private Action<float, float>? ScaleTweenUpdateCallback;

	private Action? ScaleTweenCompleteCallback;

	private const float BOX_THRESHOLD_RATIO = 0.2f;

	public override EMapComponent ComponentType => EMapComponent.WorldMapScale;

	public float MapScale
	{
		get
		{
			return _mapScaleInner;
		}
		set
		{
			if (!_mapScaleInner.Equals(value))
			{
				_mapScaleInner = value;
				_mapScaleDirty = true;
			}
		}
	}

	public bool IsScaleDirty => _mapScaleDirty;

	private WorldMapUiEntity? WorldMapUiComponent
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if (!(Parent.AsT3 is WorldMapUiEntity result))
			{
				LogError((ELogAuthor)64, "[地图系统]->二级界面组件没有附加到容器下！", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return result;
		}
	}

	public bool IsTweeningScale { get; private set; }

	public TScaleChangeEvent? ScaleChangeEvent { get; set; }

	public UUISliderComponent? ScaleSlider { get; set; }

	public UUIItem? BoxPanel { get; set; }

	public UUISprite? BoxThresholdSprite { get; set; }

	public UUITexture? BoxHandleTexture { get; set; }

	public ButtonItem? BoxSwitchButton { get; set; }

	public LevelSequencePlayer? BoxBarSequencer { get; set; }

	public Action<string, UUITexture>? SetHandleTextureFunction { get; set; }

	private static float BoxThresholdWidth
	{
		get
		{
			WorldMapModel instance = WorldMapModel.Instance;
			if (!instance.IsBoxBarEnabled)
			{
				return 0f;
			}
			return (instance.MapScaleMax - instance.MapScaleMin) * 0.2f;
		}
	}

	private static float SliderMinValue => WorldMapModel.Instance.MapScaleMin - BoxThresholdWidth;

	public WorldMapScaleComponent(OneOf<MapComponent, MapComponentContainer, MapEntity> parent)
		: base(parent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	public void FlushScaleDirty()
	{
		_mapScaleDirty = false;
	}

	private static float SliderValueOf(EWorldMapScaleTier tier, float scale)
	{
		if (tier != EWorldMapScaleTier.OutBox)
		{
			return scale;
		}
		return SliderMinValue;
	}

	private static bool IsInOutBoxThreshold(float value)
	{
		if (BoxThresholdWidth > 1E-08f)
		{
			return value < WorldMapModel.Instance.MapScaleMin;
		}
		return false;
	}

	protected override void OnAdd()
	{
		ScaleTweenerDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(OnScaleTweenUpdate));
	}

	protected override void OnRemove()
	{
		KillScaleTween();
		FLTweenFloatSetterDynamic? scaleTweenerDelegate = ScaleTweenerDelegate;
		if (scaleTweenerDelegate != null && ((FScriptDelegate)scaleTweenerDelegate).IsBound())
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnScaleTweenUpdate));
		}
		ScaleTweenerDelegate = null;
	}

	public void Initialize()
	{
		WorldMapModel instance = WorldMapModel.Instance;
		((FScriptDelegate)ScaleSlider.OnValueChangeCb).Unbind();
		ScaleSlider.OnValueChangeCb.Bind((Action<float>)OnScaleSliderValueChanged);
		((FScriptDelegate)ScaleSlider.OnPointUpCallBack).Unbind();
		ScaleSlider.OnPointUpCallBack.Bind((Action<ULGUIPointerEventData>)OnScaleSliderPointUp);
		InitializeBoxBar();
		SetMapScale(instance.MapScale, EMapScaleSetType.Initialize);
		ScaleSlider.SetMinValue(SliderMinValue, false, false);
		ScaleSlider.SetMaxValue(instance.MapScaleMax, false, false);
		ScaleSlider.SetValue(SliderValueOf(instance.ScaleTier, MapScale), false);
	}

	private void InitializeBoxBar()
	{
		WorldMapModel instance = WorldMapModel.Instance;
		bool isBoxBarEnabled = instance.IsBoxBarEnabled;
		UUIItem? boxPanel = BoxPanel;
		if (boxPanel != null)
		{
			boxPanel.SetUIActive(isBoxBarEnabled);
		}
		BoxSwitchButton?.SetUiActive(isBoxBarEnabled);
		if (isBoxBarEnabled)
		{
			UUISprite? boxThresholdSprite = BoxThresholdSprite;
			if (boxThresholdSprite != null)
			{
				boxThresholdSprite.SetFillAmount(BoxThresholdWidth / (instance.MapScaleMax - SliderMinValue));
			}
			RefreshBoxHandleImage();
			RefreshBoxSwitchButtonText();
		}
	}

	private void OnScaleSliderValueChanged(float value)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		WorldMapModel instance = WorldMapModel.Instance;
		if ((int)((UUISelectableComponent)ScaleSlider).GetSelectionState() != 2)
		{
			ScaleSlider.SetValue(SliderValueOf(instance.ScaleTier, MapScale), false);
		}
		else
		{
			ApplyTierAndScale(instance.ScaleTier, value, EMapScaleSetType.Slider, sendEvent: true, reAssign: false);
		}
	}

	private void OnScaleSliderPointUp(ULGUIPointerEventData? _)
	{
		if (WorldMapModel.Instance.ScaleTier != EWorldMapScaleTier.Other)
		{
			float value = ScaleSlider.GetValue();
			EWorldMapScaleTier tier = (IsInOutBoxThreshold(value) ? EWorldMapScaleTier.OutBox : EWorldMapScaleTier.Box);
			ApplyTierAndScale(tier, value, EMapScaleSetType.Slider);
		}
	}

	public void OnScaleTierChanged()
	{
		WorldMapModel instance = WorldMapModel.Instance;
		if (instance.HasOutBoxTier)
		{
			InitializeBoxBar();
			ScaleSlider.SetMinValue(SliderMinValue, false, false);
			ScaleSlider.SetValue(SliderValueOf(instance.ScaleTier, MapScale), false);
			if (instance.IsBoxBarEnabled)
			{
				bool flag = instance.ScaleTier == EWorldMapScaleTier.OutBox;
				BoxBarSequencer?.PlayOrReplaySequenceByName(flag ? "BoxSwitchIn" : "BoxSwitchOut");
			}
		}
	}

	private void RefreshBoxSwitchButtonText()
	{
		bool flag = WorldMapModel.Instance.ScaleTier == EWorldMapScaleTier.OutBox;
		BoxSwitchButton?.SetLocalTextNew(flag ? "BoxMapChangeIn_Text" : "BoxMapChangeOut_Text");
	}

	private void RefreshBoxHandleImage()
	{
		if (BoxHandleTexture != null && SetHandleTextureFunction != null)
		{
			string resourceId = ((WorldMapModel.Instance.ScaleTier == EWorldMapScaleTier.OutBox) ? "T_MapCaseBarHandle" : "T_MapBarHandle");
			SetHandleTextureFunction(UiResourceConfig.Instance.GetResourcePath(resourceId), BoxHandleTexture);
		}
	}

	public void AddMapScale(float delta, EMapScaleSetType type)
	{
		WorldMapModel instance = WorldMapModel.Instance;
		if (instance != null && instance.HasOutBoxTier && instance.ScaleTier == EWorldMapScaleTier.OutBox)
		{
			if (delta > 0f)
			{
				SetScaleTier(EWorldMapScaleTier.Box, type);
			}
		}
		else if (delta < 0f && instance.IsBoxBarEnabled && MapScale - instance.MapScaleMin < 1E-08f)
		{
			SetScaleTier(EWorldMapScaleTier.OutBox, type);
		}
		else
		{
			SetMapScale(MapScale + delta, type);
		}
	}

	public void SetScaleTier(EWorldMapScaleTier tier, EMapScaleSetType type)
	{
		WorldMapModel instance = WorldMapModel.Instance;
		if (tier != EWorldMapScaleTier.OutBox || instance.HasOutBoxTier)
		{
			float value = ((tier == EWorldMapScaleTier.OutBox) ? instance.OutBoxScale : instance.MapScaleMin);
			ApplyTierAndScale(tier, value, type);
		}
	}

	public void SetMapScale(float value, EMapScaleSetType type, bool sendEvent = true, bool reAssign = true)
	{
		ApplyTierAndScale(WorldMapModel.Instance.ScaleTier, value, type, sendEvent, reAssign);
	}

	public bool TweenMapScale(float targetScale, float duration, LTweenEase ease, Action<float, float>? onUpdate, Action? onComplete)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		WorldMapModel instance = WorldMapModel.Instance;
		float num = MathCommon.Clamp(targetScale, instance.MapScaleMin, instance.MapScaleMax);
		if (ScaleTweenerDelegate == null || Math.Abs(MapScale - num) < 1E-08f)
		{
			return false;
		}
		KillScaleTween();
		ScaleTweenFrom = MapScale;
		ScaleTweenTo = num;
		ScaleTweenUpdateCallback = onUpdate;
		ScaleTweenCompleteCallback = onComplete;
		IsTweeningScale = true;
		ScaleTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, ScaleTweenerDelegate, 0f, 1f, duration, 0f, ease);
		ScaleTweener.OnCompleteCallBack.Bind((Action)OnScaleTweenComplete);
		return true;
	}

	public void KillScaleTween(bool snapToEnd = false)
	{
		ULTweener? scaleTweener = ScaleTweener;
		if (scaleTweener != null && ((UnrealObject)scaleTweener).IsValid())
		{
			ScaleTweener.Kill(false);
		}
		ScaleTweener = null;
		if (IsTweeningScale)
		{
			if (snapToEnd)
			{
				OnScaleTweenUpdate(1f);
				FinishScaleTween(invokeComplete: true);
			}
			else
			{
				FinishScaleTween(invokeComplete: false);
			}
		}
	}

	private void OnScaleTweenUpdate(float progress)
	{
		if (IsTweeningScale)
		{
			float num = ScaleTweenFrom + (ScaleTweenTo - ScaleTweenFrom) * progress;
			SetMapScale(num, EMapScaleSetType.Other, sendEvent: false);
			ScaleTweenUpdateCallback?.Invoke(progress, num);
		}
	}

	private void OnScaleTweenComplete()
	{
		ScaleTweener = null;
		OnScaleTweenUpdate(1f);
		FinishScaleTween(invokeComplete: true);
	}

	private void FinishScaleTween(bool invokeComplete)
	{
		Action scaleTweenCompleteCallback = ScaleTweenCompleteCallback;
		IsTweeningScale = false;
		ScaleTweenUpdateCallback = null;
		ScaleTweenCompleteCallback = null;
		if (invokeComplete)
		{
			scaleTweenCompleteCallback?.Invoke();
		}
	}

	public void ApplyMapScaleToView()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		BaseMap? map = WorldMapUiComponent.Map;
		map.SetMapScale(MapScale);
		((USceneComponent)map.SelfPlayerNode).D_SetRelativeScale3D(new FVectorDouble((double)(1f / MapScale), (double)(1f / MapScale), (double)(1f / MapScale)));
	}

	private void ApplyTierAndScale(EWorldMapScaleTier tier, float value, EMapScaleSetType type, bool sendEvent = true, bool reAssign = true)
	{
		WorldMapModel instance = WorldMapModel.Instance;
		float mapScale = MapScale;
		float num = ((tier == EWorldMapScaleTier.OutBox) ? instance.OutBoxScale : MathCommon.Clamp(value, instance.MapScaleMin, instance.MapScaleMax));
		if (type == EMapScaleSetType.Initialize || tier != instance.ScaleTier || !(Math.Abs(num - mapScale) < 1E-08f))
		{
			MapScale = num;
			instance.MapScale = num;
			bool flag = tier != instance.ScaleTier;
			if (flag)
			{
				bool flag2 = ((type == EMapScaleSetType.Initialize || type == EMapScaleSetType.Navigate) ? true : false);
				flag = !flag2;
			}
			bool flag3 = flag;
			if (!flag3)
			{
				ApplyMapScaleToView();
			}
			if (reAssign)
			{
				ScaleSlider.SetValue(SliderValueOf(tier, num), false);
			}
			if (sendEvent && !flag3)
			{
				ScaleChangeEvent?.Invoke(mapScale, num, type);
			}
			instance.SetScaleTier(tier, type);
		}
	}
}
