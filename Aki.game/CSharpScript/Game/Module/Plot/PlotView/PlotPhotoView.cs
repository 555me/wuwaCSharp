using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotPhotoView : UiViewBase
{
	private static class EPhotoFullComponents
	{
		public const int LastButton = 0;

		public const int NextButton = 1;

		public const int CloseButton = 2;

		public const int Texture = 3;

		public const int UITextDark = 4;

		public const int UITextName = 5;

		public const int UITextDate = 6;

		public const int UITextNumber = 7;

		public const int UITextDescription = 8;
	}

	private Action? Callback;

	public PlotPhotoView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickCloseButton));
		BtnBindInfo = list2;
	}

	private void OnClickCloseButton()
	{
		UiManager.Instance.CloseView(EUiViewName.PlotPhotoView);
	}

	protected override void OnAddEventListener()
	{
	}

	protected override void OnRemoveEventListener()
	{
	}

	protected override void OnStart()
	{
		Callback = OpenParam as Action;
	}

	protected override void OnAfterShow()
	{
		((UUIItem)GetSprite(0)).SetUIActive(false);
		((UUIItem)GetSprite(1)).SetUIActive(false);
		((UUIItem)GetText(4)).SetUIActive(false);
		((UUIItem)GetText(6)).SetUIActive(false);
		((UUIItem)GetText(7)).SetUIActive(false);
		((UUIItem)GetText(8)).SetUIActive(false);
		((UUIItem)GetTexture(3)).SetUIActive(false);
		GetText(5).SetText("test/残鸣初奏", true);
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		string resourcePath = UiResourceConfig.Instance.GetResourcePath((playerGender == EPlayerGender.Male) ? "PlotPhoto_Male" : "PlotPhoto_Female");
		ResourceSystem.Instance.LoadAsync<UTexture>(resourcePath, (Action<UTexture, string>)((UTexture? loadObject, string _) =>
		{
			if (loadObject != null && ((UnrealObject)loadObject).IsValid())
			{
				((UUITextureBase)GetTexture(3)).SetTexture(loadObject);
				((UUIItem)GetTexture(3)).SetUIActive(true);
			}
		}), 100, "js_undefined");
	}

	protected override void OnBeforeDestroy()
	{
		if (Callback != null)
		{
			Callback();
			Callback = null;
		}
	}
}
