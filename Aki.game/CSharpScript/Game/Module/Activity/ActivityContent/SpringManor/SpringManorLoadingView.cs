using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorLoadingView(UiViewInfo viewInfo) : LoadingViewBase(viewInfo)
{
	private readonly List<SpineAnimationQueue> SpineList = new List<SpineAnimationQueue>();

	private UUINiagara? NiagaraBar;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(USpineSkeletonAnimationComponent)),
			(3, typeof(USpineSkeletonAnimationComponent)),
			(4, typeof(USpineSkeletonAnimationComponent)),
			(5, typeof(USpineSkeletonAnimationComponent)),
			(6, typeof(UUINiagara))
		};
	}

	protected override void OnStart()
	{
		base.OnStart();
		SpineList.Add(new SpineAnimationQueue(GetSpine(2)));
		SpineList.Add(new SpineAnimationQueue(GetSpine(3)));
		SpineList.Add(new SpineAnimationQueue(GetSpine(4)));
		SpineList.Add(new SpineAnimationQueue(GetSpine(5)));
		foreach (SpineAnimationQueue spine in SpineList)
		{
			spine.PushAnimation(0, "start", loop: false);
			spine.PushAnimation(0, "idle", loop: true);
		}
		NiagaraBar = GetUiNiagara(6);
	}

	protected override void UpdateProgressRate(float rate)
	{
		UUINiagara? niagaraBar = NiagaraBar;
		if (niagaraBar != null)
		{
			niagaraBar.SetNiagaraVarFloat("Dissolve", rate);
		}
	}

	protected override void UpdateShowTipsUi(string title, string tips)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(tips);
		}
	}

	protected override void UpdateProgressValue(float value)
	{
	}
}
