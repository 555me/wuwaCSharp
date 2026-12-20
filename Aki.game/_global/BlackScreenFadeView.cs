using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.MovieMode;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class BlackScreenFadeView : UiPanelBase
{
	private static class ECompDefine
	{
		public const int BlackTexture = 0;

		public const int BlackTexture2 = 1;
	}

	private float SaveTime;

	private float FadeTime;

	private float FullFadeTime;

	private float LerpTime;

	private float FullLerpTime;

	private bool IsFadeIn = true;

	private float FadeInAlphaFloor;

	private int TickIdFade = -1;

	private int TickIdSave = -1;

	private readonly BlackScreenViewData ViewData = new BlackScreenViewData();

	private UUITexture? TextureWidget;

	private UUITexture? TextureWidget2;

	private bool IsTransitionImageMode;

	private bool IsTransitionImageReady;

	private bool HasOriginTexture2;

	private UTexture? OriginTexture2;

	private int TransitionImageVersion;

	private const float GUARANTEED_TIME = 10000f;

	private const float MAX_FADE_VALUE = 0.9f;

	private const float EXPAND_SCALE = 3f;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ViewData.RegisterStateDelegate(BlackScreenViewData.EState.Show, ShowDelegate);
		ViewData.RegisterStateDelegate(BlackScreenViewData.EState.Hide, HideDelegate);
		TextureWidget = GetTexture(1);
		TextureWidget2 = GetTexture(0);
		ExpandBackTexture();
		UUITexture? textureWidget = TextureWidget;
		if (textureWidget != null)
		{
			((UUIItem)textureWidget).SetWidth(RootItem.GetWidth() * 3f);
		}
		LguiUtil.Instance.SetActorIsPermanent((AActor?)(object)RootActor, isPermanent: true, hasChild: true);
		ViewData.TriggerCurrentStateDelegate();
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)OnUiViewPortSizeChanged);
		EventSystem.Instance.Add<IMovieModeAspectOffset>(EEventName.MovieModeAspectOffsetUpdate, OnMovieModeAspectOffsetUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		LevelLoadingModel.Instance.CameraFadeShowPromise = null;
		LevelLoadingModel.Instance.CameraFadeHidePromise = null;
		IsFadeIn = true;
		FadeInAlphaFloor = 0f;
		FullFadeTime = 0f;
		FadeTime = 0f;
		ClearTransitionImage();
		TextureWidget = null;
		TextureWidget2 = null;
		RemoveTick(TickIdFade);
		RemoveTick(TickIdSave);
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnUiViewPortSizeChanged);
		EventSystem.Instance.Remove<IMovieModeAspectOffset>(EEventName.MovieModeAspectOffsetUpdate, OnMovieModeAspectOffsetUpdate);
	}

	private void OnCloseEvent()
	{
		if (IsFadeIn)
		{
			Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "黑幕FadeIn结束", default(ReadOnlySpan<(string, object)>));
			LevelLoadingModel.Instance.FinishCameraShowPromise();
			return;
		}
		Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "黑幕FadeOut结束", default(ReadOnlySpan<(string, object)>));
		LevelLoadingModel.Instance.FinishCameraHidePromise();
		SetActive(visibility: false);
		ClearTransitionImage();
		BlackScreenFadeController.Instance.NeedInputDis = false;
		InputDistributeModel.Instance.RefreshInputDistributeTag();
		Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "黑幕输入恢复", new ReadOnlySpan<(string, object)>(("BlackScreenFadeController.NeedInputDis", (object)BlackScreenFadeController.Instance.NeedInputDis)));
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.All, BlackScreenFadeController.Instance.CheckCanOpen);
		EventSystem.Instance.Emit(EEventName.OnBlackFadeScreenFinish);
		GameSettingsDeviceRender.Instance.CancelTemporaryDisableFrameGeneration("BlackScreen");
	}

	private void ShowDelegate()
	{
		EventSystem.Instance.Emit(EEventName.OnBlackFadeScreenStart);
		FadeInAlphaFloor = 0f;
		AddTick(TickIdFade);
		SetActive(visibility: true);
		UpdateTextureWidgetVisibility();
		UpdateBlackScreen();
	}

	private void HideDelegate()
	{
		SetActive(visibility: true);
		AddTick(TickIdFade);
		UpdateTextureWidgetVisibility();
		PlotModel.Instance.LastPlotColor = -1;
	}

	private void UpdateTextureWidgetVisibility()
	{
		if (IsTransitionImageMode || PlotModel.Instance.LastPlotColor == 1)
		{
			UUITexture? textureWidget = TextureWidget;
			if (textureWidget != null)
			{
				((UUIItem)textureWidget).SetUIActive(false);
			}
		}
		else
		{
			UUITexture? textureWidget2 = TextureWidget;
			if (textureWidget2 != null)
			{
				((UUIItem)textureWidget2).SetUIActive(true);
			}
		}
	}

	private void AddTick(int tickId)
	{
		if (tickId == -1)
		{
			if (tickId == TickIdFade)
			{
				InputDistributeController.Instance.RefreshInputTag();
				TickIdFade = TickSystem.Instance.Add((Action<float>)OnFadeTick, "BlackScreenTransitionView", (ETickingGroup)0, true, 0, true).Id;
			}
			else if (tickId == TickIdSave)
			{
				TickIdSave = TickSystem.Instance.Add((Action<float>)OnSaveTick, "BlackScreenTransitionView", (ETickingGroup)0, true, 0, true).Id;
			}
		}
	}

	private void RemoveTick(int tickId)
	{
		if (tickId == -1)
		{
			return;
		}
		if (tickId == TickIdFade)
		{
			TickSystem.Instance.Remove(TickIdFade);
			TickIdFade = -1;
			if (!IsFadeIn)
			{
				InputDistributeController.Instance.RefreshInputTag();
			}
		}
		else if (tickId == TickIdSave)
		{
			TickSystem.Instance.Remove(TickIdSave);
			TickIdSave = -1;
		}
	}

	private void OnFadeTick(float deltaTime)
	{
		if (LerpTime > 0f)
		{
			float rangePct = MathUtils.Instance.GetRangePct(0f, FullLerpTime, FullLerpTime - LerpTime);
			float blackScreenLastAspect = PlotModel.Instance.BlackScreenLastAspect;
			float blackScreenNowAspect = PlotModel.Instance.BlackScreenNowAspect;
			float aspect = blackScreenLastAspect + (blackScreenNowAspect - blackScreenLastAspect) * rangePct;
			SetAspect(aspect);
			SetFadeTime(0f);
			LerpTime -= deltaTime;
		}
		if (FadeTime > 0f)
		{
			FadeTime -= deltaTime;
			if (FadeTime <= 0f)
			{
				FadeTime = 0f;
			}
			UpdateBlackScreen();
		}
		if (FadeTime <= 0f)
		{
			FadeTime = 0f;
		}
		if (LerpTime <= 0f)
		{
			LerpTime = 0f;
		}
		if (FadeTime == 0f && LerpTime == 0f)
		{
			if (IsFadeIn)
			{
				Global.CharacterCameraManager.FadeAmount = 0f;
			}
			OnCloseEvent();
			RemoveTick(TickIdFade);
		}
	}

	private void OnSaveTick(float deltaTime)
	{
		SaveTime += deltaTime;
		if (SaveTime > 10000f)
		{
			HideItem();
		}
	}

	public void ShowItem()
	{
		ViewData.SwitchState(BlackScreenViewData.EState.Show);
	}

	public void HideItem()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		bool flag = ViewData.SwitchState(BlackScreenViewData.EState.Hide);
		LevelLoadingModel.Instance.CameraFadeHidePromise = new CustomPromise();
		if (!flag)
		{
			LevelLoadingModel.Instance.FinishCameraShowPromise();
			LevelLoadingModel.Instance.FinishCameraHidePromise();
		}
	}

	public void UpdateScreenColor(EFadeInScreenShowType screenType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)screenType != 0)
		{
			if ((int)screenType == 1)
			{
				UUITexture? textureWidget = TextureWidget;
				if (textureWidget != null)
				{
					((UUIItem)textureWidget).SetColor(ColorUtils.ColorBlack);
				}
				PlotModel.Instance.LastPlotColor = 1;
			}
		}
		else
		{
			UUITexture? textureWidget2 = TextureWidget;
			if (textureWidget2 != null)
			{
				((UUIItem)textureWidget2).SetColor(ColorUtils.ColorWhile);
			}
			PlotModel.Instance.LastPlotColor = 0;
		}
		if (!IsTransitionImageMode)
		{
			UUITexture? textureWidget3 = TextureWidget2;
			if (textureWidget3 != null)
			{
				((UUIItem)textureWidget3).SetColor(ColorUtils.ColorBlack);
			}
		}
	}

	public void UpdateScreenColorAndChangeVisible(EFadeInScreenShowType screenType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)screenType != 0)
		{
			if ((int)screenType == 1)
			{
				UUITexture? textureWidget = TextureWidget;
				if (textureWidget != null)
				{
					((UUIItem)textureWidget).SetColor(ColorUtils.ColorBlack);
				}
				PlotModel.Instance.LastPlotColor = 1;
			}
		}
		else
		{
			UUITexture? textureWidget2 = TextureWidget;
			if (textureWidget2 != null)
			{
				((UUIItem)textureWidget2).SetColor(ColorUtils.ColorWhile);
			}
			PlotModel.Instance.LastPlotColor = 0;
		}
		if (!IsTransitionImageMode)
		{
			UUITexture? textureWidget3 = TextureWidget2;
			if (textureWidget3 != null)
			{
				((UUIItem)textureWidget3).SetColor(ColorUtils.ColorBlack);
			}
		}
		UpdateTextureWidgetVisibility();
	}

	public bool ChangeAspect(float aspectRatio, bool? bInstantly = null)
	{
		float num = UiLayer.Instance.UiRootItem.GetWidth() / UiLayer.Instance.UiRootItem.GetHeight();
		if (num < 1f)
		{
			return false;
		}
		if (bInstantly == true)
		{
			PlotModel.Instance.BlackScreenLastAspect = PlotModel.Instance.BlackScreenNowAspect;
			PlotModel.Instance.BlackScreenNowAspect = (((double)aspectRatio > 2.3) ? aspectRatio : num);
			SetAspect(PlotModel.Instance.BlackScreenNowAspect);
			return false;
		}
		if ((double)PlotModel.Instance.BlackScreenNowAspect > 2.3 != (double)aspectRatio > 2.3 && PlotModel.Instance.LastPlotAspect != -1f && PlotModel.Instance.LastPlotColor == 0)
		{
			PlotModel.Instance.BlackScreenLastAspect = PlotModel.Instance.BlackScreenNowAspect;
			PlotModel.Instance.BlackScreenNowAspect = (((double)aspectRatio > 2.3) ? aspectRatio : num);
			int num2 = ConfigCommonParamById.GetIntConfig("BlackScreenFadeLerpFullTime") ?? 3;
			LerpTime = num2 * 1000;
			FullLerpTime = num2 * 1000;
			if (!IsTransitionImageMode)
			{
				UUITexture? textureWidget = TextureWidget;
				if (textureWidget != null)
				{
					((UUIItem)textureWidget).SetUIActive(true);
				}
			}
			return true;
		}
		PlotModel.Instance.BlackScreenNowAspect = (((double)aspectRatio > 2.3) ? aspectRatio : num);
		SetAspect(PlotModel.Instance.BlackScreenNowAspect);
		return false;
	}

	private void SetAspect(float aspectRatio)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (TextureWidget != null)
		{
			UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
			float height = uiRootItem.GetWidth() * ((USceneComponent)uiRootItem).K2_GetComponentScale().X / aspectRatio / ((USceneComponent)TextureWidget).K2_GetComponentScale().Y;
			((UUIItem)TextureWidget).SetHeight(height);
			UUITexture? textureWidget = TextureWidget;
			if (textureWidget != null)
			{
				((UUIItem)textureWidget).SetWidth(RootItem.GetWidth() * 3f);
			}
		}
	}

	private void ExpandBackTexture()
	{
		float num = ((IsTransitionImageMode && IsTransitionImageReady) ? 1f : 3f);
		UUITexture? textureWidget = TextureWidget2;
		if (textureWidget != null)
		{
			((UUIItem)textureWidget).SetWidth(RootItem.GetWidth() * num);
		}
		UUITexture? textureWidget2 = TextureWidget2;
		if (textureWidget2 != null)
		{
			((UUIItem)textureWidget2).SetHeight(RootItem.GetHeight() * num);
		}
	}

	private void UpdateBlackScreen()
	{
		float num = GetNowAlpha();
		if (IsFadeIn)
		{
			num = (FadeInAlphaFloor = Math.Max(num, FadeInAlphaFloor));
		}
		UUITexture? textureWidget = TextureWidget2;
		if (textureWidget != null)
		{
			((UUIItem)textureWidget).SetAlpha(num);
		}
		UUITexture? textureWidget2 = TextureWidget;
		if (textureWidget2 != null)
		{
			((UUIItem)textureWidget2).SetAlpha(num);
		}
	}

	private float GetNowAlpha()
	{
		if (IsFadeIn)
		{
			if (Global.CharacterCameraManager.FadeAmount >= 0.9f)
			{
				return 1f;
			}
			if (FullFadeTime == 0f)
			{
				return 1f;
			}
			return 1f - MathUtils.Instance.GetRangePct(0f, FullFadeTime, FadeTime);
		}
		if (FullFadeTime == 0f)
		{
			return 0f;
		}
		return MathUtils.Instance.GetRangePct(0f, FullFadeTime, FadeTime);
	}

	public void SetFadeTime(float num)
	{
		FadeTime = num;
		FullFadeTime = num;
	}

	public void SetIsFadeIn(bool value)
	{
		IsFadeIn = value;
	}

	public Nullable GetScreenColorType()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (TextureWidget == null)
		{
			return null;
		}
		FColor color = ((UUIItem)TextureWidget).GetColor();
		return (EFadeInScreenShowType)(color.Equals(ColorUtils.ColorBlack) ? 1 : 0);
	}

	public void PrepareTransitionImage(string path)
	{
		if (TextureWidget2 == null)
		{
			return;
		}
		ClearTransitionImage();
		OriginTexture2 = ((UUITextureBase)TextureWidget2).GetTexture();
		HasOriginTexture2 = true;
		int version = ++TransitionImageVersion;
		Log.Instance.Info((ELogModule)218, (ELogAuthor)75, "预加载衔接图", new ReadOnlySpan<(string, object)>(("path", (object)path)));
		SetTextureByPath(path, TextureWidget2, null, (bool result) =>
		{
			if (version != TransitionImageVersion)
			{
				if (TextureWidget2 != null && !HasOriginTexture2)
				{
					((UUITextureBase)TextureWidget2).SetTexture(OriginTexture2);
				}
			}
			else if (!result)
			{
				Log.Instance.Error((ELogModule)218, (ELogAuthor)75, "衔接图加载失败,按纯黑黑幕处理", new ReadOnlySpan<(string, object)>(("path", (object)path)));
			}
			else
			{
				IsTransitionImageReady = true;
				if (IsTransitionImageMode)
				{
					ShowTransitionImage();
				}
			}
		});
	}

	public void ApplyTransitionImage()
	{
		if (HasOriginTexture2)
		{
			IsTransitionImageMode = true;
			UUITexture? textureWidget = TextureWidget;
			if (textureWidget != null)
			{
				((UUIItem)textureWidget).SetUIActive(false);
			}
			if (IsTransitionImageReady)
			{
				ShowTransitionImage();
			}
			Log.Instance.Info((ELogModule)218, (ELogAuthor)75, "进入衔接图模式", new ReadOnlySpan<(string, object)>(("Ready", (object)IsTransitionImageReady)));
		}
	}

	public void CancelPreparedTransitionImage()
	{
		if (!IsTransitionImageMode)
		{
			ClearTransitionImage();
		}
	}

	private void ShowTransitionImage()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (TextureWidget2 != null)
		{
			float alpha = ((UUIItem)TextureWidget2).GetAlpha();
			((UUIItem)TextureWidget2).SetColor(ColorUtils.ColorWhile);
			((UUIItem)TextureWidget2).SetAlpha(alpha);
			ExpandBackTexture();
			UpdateTransitionImageUV();
		}
	}

	private void UpdateTransitionImageUV()
	{
		if (TextureWidget2 != null)
		{
			LguiUtil.Instance.SetTextureFillViewUV(TextureWidget2, ((UUIItem)TextureWidget2).GetWidth(), ((UUIItem)TextureWidget2).GetHeight(), RootItem.GetWidth(), RootItem.GetHeight());
		}
	}

	private void ClearTransitionImage()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (HasOriginTexture2)
		{
			TransitionImageVersion++;
			if (TextureWidget2 != null)
			{
				float alpha = ((UUIItem)TextureWidget2).GetAlpha();
				((UUITextureBase)TextureWidget2).SetTexture(OriginTexture2);
				TextureWidget2.SetUVRect(new FVector4(0f, 0f, 1f, 1f));
				((UUIItem)TextureWidget2).SetColor(ColorUtils.ColorBlack);
				((UUIItem)TextureWidget2).SetAlpha(alpha);
			}
			bool isTransitionImageMode = IsTransitionImageMode;
			IsTransitionImageMode = false;
			IsTransitionImageReady = false;
			HasOriginTexture2 = false;
			if (isTransitionImageMode)
			{
				ExpandBackTexture();
				UpdateTextureWidgetVisibility();
			}
			Log.Instance.Info((ELogModule)218, (ELogAuthor)75, "还原衔接图", new ReadOnlySpan<(string, object)>(("wasMode", (object)isTransitionImageMode)));
		}
	}

	private void OnUiViewPortSizeChanged()
	{
		ExpandBackTexture();
		SetAspect(PlotModel.Instance.BlackScreenNowAspect);
		if (IsTransitionImageMode && IsTransitionImageReady)
		{
			UpdateTransitionImageUV();
		}
	}

	private void OnMovieModeAspectOffsetUpdate(IMovieModeAspectOffset offset)
	{
		SetAspect(PlotModel.Instance.BlackScreenNowAspect);
	}
}
