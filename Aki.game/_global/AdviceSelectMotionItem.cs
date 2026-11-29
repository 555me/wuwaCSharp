using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceSelectMotionItem : UiPanelBase
{
	private static class EComponents
	{
		public const int MoreBtn = 0;

		public const int RoleName = 1;

		public const int Scroller = 2;
	}

	private GenericScrollView<AdviceSelectMotionContent>? Scroller;

	protected Action? OnClickBtnBtnCall;

	public AdviceSelectMotionItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIScrollViewWithScrollbarComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnClick)) };
	}

	private void OnBtnClick()
	{
		OnClickBtnBtnCall?.Invoke();
	}

	public void SetClickChangeRoleCall(Action call)
	{
		OnClickBtnBtnCall = call;
	}

	protected override void OnStart()
	{
		Scroller = new GenericScrollView<AdviceSelectMotionContent>(GetScrollViewWithScrollbar(2), CreateItem);
	}

	private ILayoutItem<AdviceSelectMotionContent> CreateItem(object data, UUIItem uiItem, int index)
	{
		AdviceSelectMotionContent adviceSelectMotionContent = new AdviceSelectMotionContent(uiItem);
		adviceSelectMotionContent.RefreshView((AdviceMotionSelectData)data);
		return new LayoutItem<AdviceSelectMotionContent>
		{
			Key = index,
			Value = adviceSelectMotionContent
		};
	}

	public void RefreshView(AdviceMotionSelectData[] data)
	{
		Scroller?.RefreshByData(data);
		RefreshRoleName();
	}

	private void RefreshRoleName()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (AdviceModel.Instance.PreSelectRoleId > 0)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(AdviceModel.Instance.PreSelectRoleId);
			if (roleConfig.HasValue)
			{
				RoleConfig instance = RoleConfig.Instance;
				RoleInfo value = roleConfig.Value;
				string roleName = instance.GetRoleName(value.Name);
				UUIText? text = GetText(1);
				if (text != null)
				{
					text.SetText(roleName ?? "", true);
				}
			}
		}
		else
		{
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText("", true);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		Scroller?.ClearChildren();
	}
}
