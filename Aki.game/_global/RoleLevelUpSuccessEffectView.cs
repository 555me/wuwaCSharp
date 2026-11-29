using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleLevelUpSuccessEffectView : UiViewBase
{
	public enum ERoleSuccessEffectNode
	{
		TextScrollLayout,
		TextItem,
		Title,
		TipsText,
		TipsButton,
		TipsButton2
	}

	private ILevelUpSuccessEffectData? Data;

	private GenericScrollViewNew<SuccessDescriptionItem, SingleText>? EffectTextLayout;

	public RoleLevelUpSuccessEffectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickButton)),
			(5, new Action(OnClickButton))
		};
	}

	protected override void OnBeforeCreate()
	{
		if (OpenParam == null)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)38, "RoleLevelUpSuccessEffectView 打开失败,未传入界面数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Data = (ILevelUpSuccessEffectData)OpenParam;
		SetAudioInternal();
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(1);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
		Func<SuccessDescriptionItem> gridProxyCreateFunction = CreateTextItem;
		AActor owner = ((UActorComponent)item).GetOwner();
		EffectTextLayout = new GenericScrollViewNew<SuccessDescriptionItem, SingleText>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	protected override void OnBeforeShow()
	{
		SetTitleInternal();
		SetViewContentInternal();
		SetTipsTextInternal();
	}

	private void SetAudioInternal()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		string audioId = Data.AudioId;
		if (audioId != null)
		{
			Audio value = AudioConfig.Instance.GetAudioPath(audioId).Value;
			string path = value.Path;
			SetAudioEvent(path);
		}
	}

	private void OnClickButton()
	{
		Data.ClickFunction?.Invoke();
		CloseMe();
	}

	private SuccessDescriptionItem CreateTextItem()
	{
		return new SuccessDescriptionItem();
	}

	private void SetTipsTextInternal()
	{
		string text = Data.ClickText ?? "Text_BackToView_Text";
		GetText(3).ShowTextNew(text);
	}

	private void SetTitleInternal()
	{
		string text = Data.Title ?? "Text_ActivedSucceed_Text";
		GetText(2).ShowTextNew(text);
	}

	private void SetViewContentInternal()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (EffectTextLayout != null)
		{
			List<SingleText> textList = Data.TextList;
			if (textList != null)
			{
				EffectTextLayout.RefreshByData(textList);
			}
			else
			{
				((ULGUIBehaviour)GetScrollViewWithScrollbar(0)).RootUIComp.Get().SetUIActive(false);
			}
		}
	}
}
