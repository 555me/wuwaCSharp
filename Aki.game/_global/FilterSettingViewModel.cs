using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FilterSettingViewModel
{
	public static class Flags
	{
		public const int PointTexturePosition = 1;

		public const int IntensityNormalized = 2;

		public const int HorizontalNormalized = 4;

		public const int VerticalNormalized = 8;

		public const int FilterNameTextId = 16;

		public const int FilterPadTexturePath = 32;

		public const int IsHideByPad = 64;

		public const int IsHideByClick = 128;

		public const int IsSliderActive = 256;

		public const int IsSeniorParamRefresh = 512;
	}

	private int DirtyFlags;

	private float? ControlCameraRateInternal;

	private float? IntensityNormalizedInternal;

	private float? HorizontalNormalizedInternal;

	private float? VerticalNormalizedInternal;

	private float? HorizontalRealInternal;

	private float? VerticalRealInternal;

	private string? FilterNameTextIdInternal;

	private string? FilterPadTexturePathInternal;

	private bool IsHideByPadInternal;

	private bool IsHideByClickInternal;

	private bool IsSliderActiveInternal = true;

	private bool IsSeniorParamRefreshInternal;

	public bool IsApplyClicked;

	private bool IsFilterChangedInternal;

	public bool IsLeftStickHorizontalMoved;

	public bool IsLeftStickVerticalMoved;

	public Nullable LastMoveVector;

	public Nullable UpLeftPos;

	public Nullable UpRightPos;

	public Nullable DownLeftPos;

	public UiCameraPhotographerComponent? PhotographerComponent;

	public readonly Dictionary<EPhotoSetupValueType, float> PhotographOptionMap = new Dictionary<EPhotoSetupValueType, float>();

	public int? EntityDisableId = 0;

	public EntityHandle? SetDisableEntity;

	public bool CameraRotationLock;

	public bool PadLock;

	public int InitFilterIndex;

	private FilterSetting[]? FilterListInternal;

	public Action? OnHideClick;

	public Action? OnResetClick;

	public Action? OnResetPointClick;

	public Action? OnResetAllSeniorParamClick;

	public Action<EFilterSettingValueIndex>? OnResetSingleParamClick;

	public Action? OnConfirmClick;

	public Action? OnCloseClick;

	public Action? OnPadChanged;

	public Action? OnPadChangeStop;

	public Action? OnSliderChanged;

	public Action<EFilterSettingValueIndex, float>? OnSeniorSliderChanged;

	public Action? OnViewBeforeCreate;

	public Action? OnViewBeforeStart;

	public Action<string>? OnViewBeforeShow;

	public Action<string>? OnViewAfterHide;

	public Action? OnViewDestroy;

	public Action<ULGUIPointerEventData?>? OnDragMoved;

	public Action? OnDragBegin;

	public Action? OnDragEnded;

	public Action<string, float>? OnInputUiLookUp;

	public Action<string, float>? OnInputUiTurn;

	public Action<string, float>? OnInputUiMoveForward;

	public Action<string, float>? OnInputUiMoveRight;

	public Action<int>? OnIndexChanged;

	public Action? OnLeftArrowClick;

	public Action? OnRightArrowClick;

	public float ControlCameraRate
	{
		get
		{
			if (!ControlCameraRateInternal.HasValue)
			{
				ControlCameraRateInternal = ConfigCommonParamById.GetIntConfig("ControlCameraRate") / 100;
			}
			return ControlCameraRateInternal.Value;
		}
	}

	public string CoordinateTextId => "PrefabTextItem_2070808429_Text";

	public float IntensityNormalized
	{
		get
		{
			return IntensityNormalizedInternal ?? 0.5f;
		}
		set
		{
			if (IntensityNormalizedInternal != value)
			{
				IntensityNormalizedInternal = value;
				DirtyFlags |= 2;
			}
		}
	}

	public string IntensityString => Math.Round(IntensityNormalized * 100f).ToString();

	public float HorizontalNormalized
	{
		get
		{
			return HorizontalNormalizedInternal ?? 0.5f;
		}
		set
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			float num = MathUtils.Instance.Clamp(value, 0f, 1f);
			SetHorizontalNormalized(num);
			if (UpLeftPos.HasValue && UpRightPos.HasValue)
			{
				float x = UpLeftPos.Value.X;
				float x2 = UpRightPos.Value.X;
				HorizontalRealInternal = MathUtils.Instance.Lerp(x, x2, num);
			}
		}
	}

	public string HorizontalString => Math.Round(MathUtils.Instance.Lerp(-5f, 5f, HorizontalNormalized)).ToString();

	public float VerticalNormalized
	{
		get
		{
			return VerticalNormalizedInternal ?? 0.5f;
		}
		set
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			float num = MathUtils.Instance.Clamp(value, 0f, 1f);
			SetVerticalNormalized(num);
			if (DownLeftPos.HasValue && UpLeftPos.HasValue)
			{
				float z = DownLeftPos.Value.Z;
				float z2 = UpLeftPos.Value.Z;
				VerticalRealInternal = MathUtils.Instance.Lerp(z, z2, num);
			}
		}
	}

	public string VerticalString => Math.Round(MathUtils.Instance.Lerp(-5f, 5f, VerticalNormalized)).ToString();

	public float? HorizontalReal
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			if (!HorizontalRealInternal.HasValue && UpLeftPos.HasValue && UpRightPos.HasValue)
			{
				float x = UpLeftPos.Value.X;
				float x2 = UpRightPos.Value.X;
				HorizontalRealInternal = MathUtils.Instance.Lerp(x, x2, HorizontalNormalized);
			}
			return HorizontalRealInternal;
		}
		set
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			if (value.HasValue && UpLeftPos.HasValue && UpRightPos.HasValue)
			{
				float x = UpLeftPos.Value.X;
				float x2 = UpRightPos.Value.X;
				HorizontalRealInternal = MathUtils.Instance.Clamp(value.Value, x, x2);
				float horizontalNormalized = (float)MathUtils.Instance.GetRoundToNDecimalPlaces(MathUtils.Instance.InverseLerp((double)HorizontalRealInternal.Value, (double)x, (double)x2), 1);
				SetHorizontalNormalized(horizontalNormalized);
			}
		}
	}

	public float? VerticalReal
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			if (!VerticalRealInternal.HasValue && DownLeftPos.HasValue && UpLeftPos.HasValue)
			{
				float z = DownLeftPos.Value.Z;
				float z2 = UpLeftPos.Value.Z;
				VerticalRealInternal = MathUtils.Instance.Lerp(z, z2, VerticalNormalized);
			}
			return VerticalRealInternal;
		}
		set
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			if (value.HasValue && DownLeftPos.HasValue && UpLeftPos.HasValue)
			{
				float z = DownLeftPos.Value.Z;
				float z2 = UpLeftPos.Value.Z;
				VerticalRealInternal = MathUtils.Instance.Clamp(value.Value, z, z2);
				float verticalNormalized = (float)MathUtils.Instance.GetRoundToNDecimalPlaces(MathUtils.Instance.InverseLerp((double)VerticalRealInternal.Value, (double)z, (double)z2), 1);
				SetVerticalNormalized(verticalNormalized);
			}
		}
	}

	public string? FilterNameTextId
	{
		get
		{
			return FilterNameTextIdInternal;
		}
		set
		{
			if (FilterNameTextIdInternal != value)
			{
				FilterNameTextIdInternal = value;
				DirtyFlags |= 16;
			}
		}
	}

	public string? FilterPadTexturePath
	{
		get
		{
			return FilterPadTexturePathInternal;
		}
		set
		{
			if (FilterPadTexturePathInternal != value)
			{
				FilterPadTexturePathInternal = value;
				DirtyFlags |= 32;
			}
		}
	}

	public bool IsHideByPad
	{
		get
		{
			return IsHideByPadInternal;
		}
		set
		{
			if (IsHideByPadInternal != value)
			{
				IsHideByPadInternal = value;
				DirtyFlags |= 64;
				LoadingModel.Instance.IsShowUidView = !value;
			}
		}
	}

	public bool IsHideByClick
	{
		get
		{
			return IsHideByClickInternal;
		}
		set
		{
			if (IsHideByClickInternal != value)
			{
				IsHideByClickInternal = value;
				DirtyFlags |= 128;
				LoadingModel.Instance.IsShowUidView = !value;
			}
		}
	}

	public bool IsSliderActive
	{
		get
		{
			return IsSliderActiveInternal;
		}
		set
		{
			if (IsSliderActiveInternal != value)
			{
				IsSliderActiveInternal = value;
				DirtyFlags |= 256;
			}
		}
	}

	public bool IsSeniorParamRefresh
	{
		get
		{
			return IsSeniorParamRefreshInternal;
		}
		set
		{
			IsSeniorParamRefreshInternal = value;
			if (value)
			{
				DirtyFlags |= 512;
			}
		}
	}

	public bool IsFilterChanged
	{
		get
		{
			return IsFilterChangedInternal;
		}
		set
		{
			IsFilterChangedInternal = value;
			if (value)
			{
				IsApplyClicked = false;
				MenuModel.Instance.FilterChangedMap[MenuModel.Instance.FilterSettingIdCache] = true;
			}
		}
	}

	public bool IsOtherViewOpen => UiManager.Instance.IsViewOpen(EUiViewName.HelpView);

	public FilterSetting[] FilterList
	{
		get
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			if (FilterListInternal == null)
			{
				IReadOnlyList<FilterSetting> configList = ConfigFilterSettingAll.GetConfigList(true);
				if (configList != null)
				{
					FilterListInternal = new FilterSetting[configList.Count];
					for (int i = 0; i < configList.Count; i++)
					{
						FilterListInternal[i] = configList[i];
					}
				}
				else
				{
					FilterListInternal = new FilterSetting[0];
				}
			}
			return FilterListInternal;
		}
	}

	public bool IsDirty => DirtyFlags != 0;

	private void SetHorizontalNormalized(float value)
	{
		if (HorizontalNormalizedInternal != value)
		{
			HorizontalNormalizedInternal = MathUtils.Instance.Clamp(value, 0f, 1f);
			DirtyFlags |= 4;
		}
	}

	private void SetVerticalNormalized(float value)
	{
		if (VerticalNormalizedInternal != value)
		{
			VerticalNormalizedInternal = MathUtils.Instance.Clamp(value, 0f, 1f);
			DirtyFlags |= 8;
		}
	}

	public bool IsPropertyDirty(int flag)
	{
		return (DirtyFlags & flag) != 0;
	}

	public void CleanDirty()
	{
		DirtyFlags = 0;
	}
}
