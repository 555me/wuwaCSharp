using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MailLinkButton : UiPanelBase
{
	public Action ClickDelegate;

	private UUIButtonComponent Button;

	public MailLinkButton(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	public void SetTitle(string text)
	{
		GetText(0).SetText(text, true);
	}

	public void SetTitleByTextKey(string textKey)
	{
		if (!StringUtils.IsEmpty(textKey))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), textKey);
		}
	}

	public void SetColor(string hex)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(0)).SetColor(FColor.FromHex(hex));
	}

	public void SetJumpIcon(int jumpId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(1);
		((UUIItem)sprite).SetUIActive(true);
		Nullable mailToConfigById = MailConfig.Instance.GetMailToConfigById(jumpId);
		if (mailToConfigById.HasValue)
		{
			MailTo value = mailToConfigById.Value;
			if (!StringUtils.IsEmpty(value.IconPath))
			{
				value = mailToConfigById.Value;
				SetSpriteByPath(value.IconPath, sprite, setSize: false);
				return;
			}
		}
		if (jumpId <= 0)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_IconPageLink");
			SetSpriteByPath(resourcePath, sprite, setSize: false);
			return;
		}
		string functionIconPath = FunctionConfig.Instance.GetFunctionIconPath(jumpId);
		if (!StringUtils.IsEmpty(functionIconPath))
		{
			SetSpriteByPath(functionIconPath, sprite, setSize: false);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()));
		Button = (UUIButtonComponent)(object)((componentByClass is UUIButtonComponent) ? componentByClass : null);
		Button.OnClickCallBack.Bind((Action)OnClick);
	}

	protected override void OnBeforeDestroy()
	{
		ClickDelegate = null;
	}

	private void OnClick()
	{
		ClickDelegate?.Invoke();
	}
}
