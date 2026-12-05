using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class AnniversaryCelebrationTitleIcon : ActivityCaptionDecorationTagBase
{
	private class EComponents
	{
		public const int TexIcon = 0;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUITexture)) };
	}

	public override UniTask OnCaptionTagRefresh(int activityId)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		string resourceId = ((LanguageSystem.Instance.PackageLanguage == "zh-Hans") ? "T_AnniversaryCelebrationLogo_CN" : "T_AnniversaryCelebrationLogo_EN");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		TrySetTextureByPath(resourcePath, GetTexture(0));
		return UniTask.CompletedTask;
	}
}
