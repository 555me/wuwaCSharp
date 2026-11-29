using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleLoadingView : LoadingViewBase
{
	private class EChildType
	{
		public const int Progress = 0;

		public const int ProgressText = 1;

		public const int Tips = 2;

		public const int RoleTexture = 3;

		public const int RoleName = 4;
	}

	public RoleLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		InitContent();
	}

	private void InitContent()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleLoading = LoadingModel.Instance.RoleLoading;
		if (roleLoading.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
			defaultInterpolatedStringHandler.AppendLiteral("CharacterDisplayStyle_");
			CharacterDisplayStyle value = roleLoading.Value;
			defaultInterpolatedStringHandler.AppendFormatted(value.Id);
			defaultInterpolatedStringHandler.AppendLiteral("_Desc");
			instance.SetLocalTextNew(text, defaultInterpolatedStringHandler.ToStringAndClear());
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(4);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
			defaultInterpolatedStringHandler.AppendLiteral("CharacterDisplayStyle_");
			value = roleLoading.Value;
			defaultInterpolatedStringHandler.AppendFormatted(value.Id);
			defaultInterpolatedStringHandler.AppendLiteral("_Name");
			instance2.SetLocalTextNew(text2, defaultInterpolatedStringHandler.ToStringAndClear());
			value = roleLoading.Value;
			SetTextureByPath(value.IllustrationAsset, GetTexture(3), ViewInfo.Name);
			LoadingModel.Instance.ClearRoleLoadingInfo();
		}
	}

	protected override void UpdateProgressRate(float rate)
	{
		GetSprite(0).SetFillAmount(rate);
	}

	protected override void UpdateProgressValue(float value)
	{
		SetTextProgressValue(1, value, "%");
	}
}
