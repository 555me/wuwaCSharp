using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RacingBetsLoadingView : LoadingViewBase
{
	private class EChildType
	{
		public const int TextureProgress = 0;

		public const int ItemNiagaraRoot = 1;

		public const int NiagaraProgress = 2;
	}

	private float FullSize;

	public RacingBetsLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUIItem? item = GetItem(1);
		FullSize = ((item != null) ? item.Width : 0f);
	}

	protected override void OnBeforeShow()
	{
		GameAudioController.Instance.UpdateLoadingType(ELoadingPerform.Loading);
	}

	protected override void OnBeforeHide()
	{
		GameAudioController.Instance.UpdateLoadingType(null);
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override void UpdateProgressRate(float rate)
	{
		SetTextureProgressRate(0, rate);
		float anchorOffsetX = FullSize * rate;
		UUINiagara? uiNiagara = GetUiNiagara(2);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetAnchorOffsetX(anchorOffsetX);
		}
	}

	protected override void UpdateProgressValue(float value)
	{
	}

	protected override void OnLevelSequencePlayerBandStateChange(bool state)
	{
		PlaySequence("Start01");
	}
}
