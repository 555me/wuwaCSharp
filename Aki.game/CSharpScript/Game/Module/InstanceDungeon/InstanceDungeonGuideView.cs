using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonGuideView : UiViewBase
{
	private static class EChildType
	{
		public const int TextTitle = 0;

		public const int DescriptionTexture = 1;

		public const int EffectItem = 2;

		public const int TextDescription = 3;

		public const int DetailButton = 4;

		public const int ItemElement = 5;

		public const int CloseButton = 6;

		public const int TrialPanel = 7;

		public const int BigTitle = 8;
	}

	public InstanceDungeonGuideView(UiViewInfo viewInfo)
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
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickedCloseButton));
		BtnBindInfo = list2;
	}

	private void OnClickedCloseButton()
	{
		CloseMe();
	}

	protected override float OnGetTimeDilation()
	{
		if (!RoleTowerModel.Instance.IsInRoleTowerDungeon())
		{
			return base.OnGetTimeDilation();
		}
		return 1f;
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(false);
		GetItem(7).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		GetItem(2).SetUIActive(false);
		RefreshGuideView();
	}

	private void RefreshGuideView()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		int num = ((OpenParam is int num2 && num2 > 0) ? num2 : InstanceDungeonGuideModel.Instance.GetCurrentInstanceDungeonGuideValue());
		if (num == 0)
		{
			return;
		}
		IReadOnlyList<HelpText> helpContentInfoByGroupId = HelpConfig.Instance.GetHelpContentInfoByGroupId(num);
		if (helpContentInfoByGroupId != null && helpContentInfoByGroupId.Count >= 1)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			HelpText val = helpContentInfoByGroupId[0];
			instance.SetLocalTextNew(text, val.Title);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(3);
			val = helpContentInfoByGroupId[0];
			instance2.SetLocalTextNew(text2, val.Content);
			val = helpContentInfoByGroupId[0];
			string picture = val.Picture;
			if (string.IsNullOrEmpty(picture))
			{
				((UUIItem)GetTexture(1)).SetUIActive(false);
				return;
			}
			((UUIItem)GetTexture(1)).SetUIActive(true);
			SetTextureByPath(picture, GetTexture(1));
		}
	}
}
