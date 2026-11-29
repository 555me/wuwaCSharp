using System;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiTextAdapterProxy
{
	private const int FONT_SIZE = 38;

	private const int DELAY_REFRESH_TIME = 100;

	private float DefaultFontSize;

	public int DefaultToggleItemHeight;

	private UUISizeControlByOther? TextSizeControlByOther;

	private Ticker? Ticker;

	private FIntPoint CurrentViewportSize;

	private bool IsSingleRow = true;

	private TimerHandle? DelayRefreshTextHeightTimer;

	private UUIItem? TextItem;

	public UUIText BindText { get; private set; }

	public UiTextAdapterProxy(UUIText bindText)
	{
		BindText = bindText;
	}

	public void Init()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)BindText).GetOwner();
		TextItem = ((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).GetUIItem().GetParentAsUIItem();
		UActorComponent componentByClass = ((UActorComponent)TextItem).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISizeControlByOther.StaticClass()));
		TextSizeControlByOther = (UUISizeControlByOther?)(object)((componentByClass is UUISizeControlByOther) ? componentByClass : null);
		DefaultFontSize = BindText.GetSize();
		DefaultToggleItemHeight = (int)TextItem.GetHeight();
		CurrentViewportSize = GetViewportSize();
		StartTick();
	}

	private FIntPoint GetViewportSize()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		APlayerController? playerController = Global.PlayerController;
		int x = 0;
		int y = 0;
		if (playerController != null)
		{
			playerController.GetViewportSize(ref x, ref y);
		}
		FIntPoint result = new FIntPoint();
		result.X = x;
		result.Y = y;
		return result;
	}

	public void SetLocalText(string textStringId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(BindText, textStringId, args);
		CheckAndRefresh();
	}

	public void SetText(string inText)
	{
		BindText.SetText(inText, true);
		CheckAndRefresh();
	}

	private void CheckAndRefresh()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		if (DelayRefreshTextHeightTimer == null)
		{
			DelayRefreshTextHeightTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				RefreshTextHeight();
				DelayRefreshTextHeightTimer = null;
			}), 100f, (Stat)null, (string)null, true, 1f);
		}
	}

	public void StartTick()
	{
		StopTick();
		Ticker = TickSystem.Instance.Add((Action<float>)OnTick, "UiTextSizeFitter." + ((UnrealUObject)BindText).GetName(), (ETickingGroup)0, false, 0, false);
	}

	public void StopTick()
	{
		if (Ticker != null)
		{
			TickSystem.Instance.Remove(Ticker.Id);
			Ticker = null;
		}
	}

	public void Clear()
	{
		StopTick();
		if (DelayRefreshTextHeightTimer != null && TimerSystem.Instance.Has(DelayRefreshTextHeightTimer))
		{
			TimerSystem.Instance.Remove(DelayRefreshTextHeightTimer);
			DelayRefreshTextHeightTimer = null;
		}
	}

	private void OnTick(float delta)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		FIntPoint viewportSize = GetViewportSize();
		if (CurrentViewportSize.X != viewportSize.X || CurrentViewportSize.Y != viewportSize.Y)
		{
			CurrentViewportSize = viewportSize;
			RefreshTextHeight();
		}
	}

	private void RefreshTextHeight()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (BindText == null || TextItem == null)
		{
			return;
		}
		BindText.GetRealSize();
		bool flag = BindText.GetRenderLineNum() < 2;
		if (IsSingleRow == flag)
		{
			return;
		}
		IsSingleRow = flag;
		if (IsSingleRow)
		{
			UUISizeControlByOther? textSizeControlByOther = TextSizeControlByOther;
			if (textSizeControlByOther != null)
			{
				textSizeControlByOther.SetControlHeight(false);
			}
			BindText.SetFontSize(DefaultFontSize);
			BindText.GetRealSize();
			if (BindText.GetRenderLineNum() >= 2)
			{
				BindText.SetFontSize(38f);
			}
			UUIItem? textItem = TextItem;
			if (textItem != null)
			{
				textItem.SetHeight((float)DefaultToggleItemHeight);
			}
			return;
		}
		BindText.SetFontSize(38f);
		UUISizeControlByOther? textSizeControlByOther2 = TextSizeControlByOther;
		if (textSizeControlByOther2 != null)
		{
			textSizeControlByOther2.SetControlHeight(true);
		}
		BindText.SetFontSize(38f);
		BindText.GetRealSize();
		if (BindText.GetRenderLineNum() < 2)
		{
			UUISizeControlByOther? textSizeControlByOther3 = TextSizeControlByOther;
			if (textSizeControlByOther3 != null)
			{
				textSizeControlByOther3.SetControlHeight(false);
			}
			IsSingleRow = true;
		}
		else
		{
			UUISizeControlByOther? textSizeControlByOther4 = TextSizeControlByOther;
			if (textSizeControlByOther4 != null)
			{
				textSizeControlByOther4.SetControlHeight(true);
			}
		}
	}
}
