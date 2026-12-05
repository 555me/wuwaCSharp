using System;
using CSharpScript.Launcher.Ui.HotFix;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.SdkView;

internal class ProtocolItem : LaunchComponentsAction
{
	private static class EProtocolItemComponents
	{
		public const int ClickButton = 0;

		public const int DescText = 1;
	}

	public SdkProtocolViewLayoutData? Data;

	private UUIButtonComponent? ClickButton;

	private UUIText? DescText;

	public SdkProtocolView Owner { get; }

	public ProtocolItem(SdkProtocolView owner)
	{
		Owner = owner;
	}

	public void SetActor(AActor actor)
	{
		SetRootActorLaunchComponentsAction(actor);
	}

	protected override void OnStart()
	{
		ClickButton = GetButton(0);
		UUIButtonComponent? clickButton = ClickButton;
		if (clickButton != null)
		{
			clickButton.OnClickCallBack.Bind((Action)OnClickButton);
		}
		DescText = GetText(1);
	}

	private void OnClickButton()
	{
		Data?.ClickCallBack?.Invoke(Owner);
	}

	public void Refresh(SdkProtocolViewLayoutData data)
	{
		Data = data;
		HotFixManager.SetLocalText(DescText, data.TextId);
	}
}
