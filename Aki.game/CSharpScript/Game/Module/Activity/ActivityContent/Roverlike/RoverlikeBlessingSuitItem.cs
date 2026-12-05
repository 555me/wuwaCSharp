using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeBlessingSuitItem : GridProxyAbstract<IRoverlikeBlessingSuitData>
{
	private class EComponents
	{
		public const int BtnRole = 0;

		public const int TxtRoleName = 1;

		public const int TexRole = 2;

		public const int SkillLayout = 3;

		public const int SkillItem = 4;

		public const int TexIconType = 5;
	}

	private GenericLayout<RoverlikeBlessingSuitBlessItem, int>? SkillLayout;

	private IRoverlikeBlessingSuitData? CurrentData;

	private Action<IRoverlikeBlessingSuitData>? OnSuitClick;

	public void BindOnSuitClick(Action<IRoverlikeBlessingSuitData> callback)
	{
		OnSuitClick = callback;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnRoleClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(IRoverlikeBlessingSuitData data, bool isSelected, int gridIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		Nullable blessGroupConfig = RoverlikeConfig.Instance.GetBlessGroupConfig(data.SuitId);
		if (blessGroupConfig.HasValue)
		{
			RoverlikeConfig instance = RoverlikeConfig.Instance;
			RoverRogueBlessGroup value = blessGroupConfig.Value;
			Nullable blessRoleConfig = instance.GetBlessRoleConfig(value.BlessRoleId);
			if (blessRoleConfig.HasValue)
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text = GetText(1);
				RoverRogueBlessRole value2 = blessRoleConfig.Value;
				instance2.SetLocalTextNew(text, value2.BlessRoleName);
				value2 = blessRoleConfig.Value;
				SetTextureShowUntilLoaded(value2.Stand, GetTexture(2));
				value2 = blessRoleConfig.Value;
				SetTextureByPath(value2.IconPath, GetTexture(5));
			}
		}
		RefreshSkillLayout(data.BlessingIdList);
	}

	private void OnBtnRoleClick()
	{
		if (CurrentData != null)
		{
			OnSuitClick?.Invoke(CurrentData);
		}
	}

	private RoverlikeBlessingSuitBlessItem CreateSkillItem()
	{
		return new RoverlikeBlessingSuitBlessItem();
	}

	private void RefreshSkillLayout(List<int> blessingIdList)
	{
		SkillLayout.RefreshByData(blessingIdList);
	}

	protected override void OnStart()
	{
		SkillLayout = new GenericLayout<RoverlikeBlessingSuitBlessItem, int>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateSkillItem);
	}

	protected override void OnBeforeDestroy()
	{
		OnSuitClick = null;
	}
}
