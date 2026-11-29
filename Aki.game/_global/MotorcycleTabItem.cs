using System;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleTabItem : CommonTabItem, ITabViewRegister
{
	protected class ECommonTabItem
	{
		public const int Icon = 0;

		public const int Toggle = 1;

		public const int RedDot = 2;

		public const int Transition = 3;

		public const int SubRedDot = 4;
	}

	private ERedDotName? PreviewRedDotName;

	public Action<UiTabViewBase>? OnRegisterViewCallback;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((4, typeof(UUISprite)));
	}

	protected override void OnStart()
	{
		base.OnStart();
		string stringConfig = ConfigCommonParamById.GetStringConfig("MotorPreviewRedDotIcon");
		if (!string.IsNullOrEmpty(stringConfig))
		{
			SetSpriteByPath(stringConfig, GetSprite(4), setSize: true);
		}
	}

	public void RegisterViewModule(UiTabViewBase tabView)
	{
		tabView.AddUiTabViewBehavior<UiTabCamera>().SetTabData((EUiTabViewName)tabView.GetViewName());
		tabView.AddUiTabViewBehavior<UiTabSequence>().SetRootItem(tabView);
		OnRegisterViewCallback?.Invoke(tabView);
	}

	public void BindPreviewRedDot(ERedDotName redDotName)
	{
		UnBindPreviewRedDot();
		UUISprite sprite = GetSprite(4);
		PreviewRedDotName = redDotName;
		RedDotController.Instance.BindRedDot(redDotName, (UUIItem?)(object)sprite);
	}

	public void UnBindPreviewRedDot()
	{
		if (PreviewRedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(PreviewRedDotName.Value, (UUIItem)(object)GetSprite(4));
			PreviewRedDotName = null;
		}
	}

	public void SetSubRedDotVisible(bool isVisible)
	{
		((UUIItem)GetSprite(4)).SetUIActive(isVisible);
	}
}
