using System;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix.NetWorkDetection;

public class HotFixNetworkDetectionTips : LaunchComponentsAction
{
	private static class EComponents
	{
		public const int TxtTips = 0;

		public const int TexIcon = 1;
	}

	private UKuroTickManager? TickManager;

	private Action<float>? TickDelegate;

	private double TickTimeSinceStartup;

	public void InitTickManager(UObject worldContext, string tickName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		TickManager = new UKuroTickManager((UnrealUObject)(object)worldContext, tickName, (EObjectFlags)0);
	}

	protected override void OnShow()
	{
		SetTextureIconActive(active: true);
		SequencePlayer?.PlaySequence("Loop");
	}

	protected override void OnBeforeDestroy()
	{
		if (TickManager != null)
		{
			RemoveTickDelegate();
			TickManager = null;
		}
	}

	public void SetTextureIconActive(bool active)
	{
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(active);
		}
	}

	public void SetTipsText(string text)
	{
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetTipsLocalText(string textKey)
	{
		HotFixManager.SetLocalText(GetText(0), textKey);
	}

	public void ShowTip(string textKey)
	{
		SetTipsLocalText(textKey);
		SetActive(visibility: true);
		SetTextureIconActive(active: false);
		RemoveTickDelegate();
		TickDelegate = TickCallback;
		TickManager.AddTick((ETickingGroup)0, DelegateUtils.ToManualReleaseDelegate<FTickHandler>((Delegate)TickDelegate), 0);
	}

	private void TickCallback(float delta)
	{
		TickTimeSinceStartup += delta;
		if (TickTimeSinceStartup > 1.2)
		{
			SetActive(visibility: false);
			RemoveTickDelegate();
		}
	}

	private void RemoveTickDelegate()
	{
		if (TickDelegate != null)
		{
			TickManager.RemoveTick((ETickingGroup)0);
			DelegateUtils.ReleaseManualReleaseDelegate(TickDelegate);
			TickDelegate = null;
		}
		TickTimeSinceStartup = -1.0;
	}
}
