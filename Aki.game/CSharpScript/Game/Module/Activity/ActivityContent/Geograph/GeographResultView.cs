using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographResultView : UiViewBase
{
	private PopupCaptionItem? _caption;

	private int _levelId;

	private int _photoSessionId;

	private UTexture2D? _photoTexture;

	public GeographResultView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickConfirm));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		_caption = new PopupCaptionItem(GetItem(0));
		_caption.SetCloseCallBack(OnClickConfirm);
	}

	protected override void OnBeforeShow()
	{
		ActivityGeographDefine.GeographResultViewOpenParam geographResultViewOpenParam = OpenParam as ActivityGeographDefine.GeographResultViewOpenParam;
		_levelId = geographResultViewOpenParam?.LevelId ?? 0;
		_photoSessionId = geographResultViewOpenParam?.PhotoSessionId ?? 0;
		_photoTexture = geographResultViewOpenParam?.PhotoTexture;
		RefreshContent();
	}

	protected override void OnBeforeDestroy()
	{
		if (_photoSessionId != 0)
		{
			ActivityGeographModel.Instance.ReleasePhotoSession(_photoSessionId);
		}
		_photoTexture = null;
	}

	protected override void OnAfterPlayStartSequence()
	{
		if (GeographUiNodeUtil.HasSequence(GetRootItem(), "Loop"))
		{
			UiViewSequence?.PlaySequencePurely("Loop");
		}
	}

	protected override void OnBeforePlayCloseSequence()
	{
		UiViewSequence?.StopSequenceByKey("Loop");
	}

	private void RefreshContent()
	{
		ActivityGeographConfig instance = ActivityGeographConfig.Instance;
		TrySetTextureByPath(instance.GetTargetPhotoPath(_levelId), GetTexture(2));
		RefreshPlayerPhoto();
		GeographCardInfo.Refresh(GetItem(3), _levelId);
		string textStringId = ((instance.GetDifficulty(_levelId) == EGeographDifficulty.Hard) ? "Geograph_Difficulty_Hard" : "Geograph_Difficulty_Normal");
		LguiUtil.Instance.TrySetLocalTextNew(GetText(6), textStringId);
	}

	private void RefreshPlayerPhoto()
	{
		UUITexture texture = GetTexture(1);
		UTexture2D photoTexture = _photoTexture;
		bool flag = photoTexture != null && ((UnrealObject)photoTexture).IsValid();
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag)
		{
			GeographUiUtil.SetTextureAutoFit(texture, photoTexture);
		}
	}

	private void OnClickConfirm()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		CloseMe();
		UniTaskExtensions.Forget<int?>(ActivityGeographController.Instance.OpenGeographMainView(_levelId));
	}
}
