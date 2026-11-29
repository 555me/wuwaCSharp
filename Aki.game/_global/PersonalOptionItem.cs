using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PersonalOptionItem : GridProxyAbstract<int>
{
	private class EPersonalOptionItemDefine
	{
		public const int Button = 0;

		public const int Description = 1;

		public const int Icon = 2;

		public const int RedDot = 3;
	}

	private int OptionId;

	private Action? ClickFunction;

	public PersonalOptionItem(UUIItem item)
	{
		if (item != null)
		{
			CreateThenShowByActor(((UActorComponent)item).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISpriteTransition));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickItem));
		BtnBindInfo = list2;
	}

	public override void Refresh(int optionId, bool isSelected, int gridIndex)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		OptionId = optionId;
		Nullable config = ConfigPersonalTipsById.GetConfig(OptionId, true);
		PersonalTips value;
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			value = config.Value;
			(string, object) reference = ("config!.Id", value.Id);
			instance.Error((ELogModule)65, (ELogAuthor)44, "个性化弹窗配置找不到,id为", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		UUIText? text = GetText(1);
		value = config.Value;
		text.ShowTextNew(value.Description);
		UUISpriteTransition transition = GetUiSpriteTransition(2);
		ResourceSystem instance2 = ResourceSystem.Instance;
		value = config.Value;
		instance2.LoadAsync<ULGUISpriteData_BaseObject>(value.IconPath, (Action<ULGUISpriteData_BaseObject, string>)((ULGUISpriteData_BaseObject? sprite, string path) =>
		{
			if (((UnrealObject)sprite).IsValid() && ((UnrealObject)transition).IsValid())
			{
				transition.SetAllTransitionSprite(sprite);
			}
		}), 100, "js_undefined");
		value = config.Value;
		if (value.RedDotName != "")
		{
			RedDotController instance3 = RedDotController.Instance;
			value = config.Value;
			instance3.BindRedDot(Enum.Parse<ERedDotName>(value.RedDotName), GetItem(3));
		}
	}

	private void OnClickItem()
	{
		ClickFunction = PersonalOptionController.Instance.GetOptionFunc((EPersonalOptionDefine)OptionId);
		ClickFunction();
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPersonalTipsById.GetConfig(OptionId, true);
		PersonalTips value;
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			value = config.Value;
			(string, object) reference = ("config!.Id", value.Id);
			instance.Error((ELogModule)65, (ELogAuthor)44, "个性化弹窗配置找不到,id为", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		value = config.Value;
		if (value.RedDotName != "")
		{
			RedDotController instance2 = RedDotController.Instance;
			value = config.Value;
			instance2.UnBindGivenUi(Enum.Parse<ERedDotName>(value.RedDotName), GetItem(3));
		}
	}
}
