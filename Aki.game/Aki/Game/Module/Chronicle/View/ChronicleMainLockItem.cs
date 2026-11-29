using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleMainLockItem : GridProxyAbstract<ChronicleUnlockConditionData>
{
	private enum ELockChildType
	{
		SprLock,
		SprNor,
		SprFinish,
		TextContent
	}

	private ChronicleUnlockConditionData? Data;

	private UUIButtonComponent? Button;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()));
		Button = (UUIButtonComponent?)(object)((componentByClass is UUIButtonComponent) ? componentByClass : null);
		Button.OnClickCallBack.Bind((Action)OnClick);
	}

	protected override void OnBeforeDestroy()
	{
		UUIButtonComponent? button = Button;
		if (button != null)
		{
			((FScriptDelegate)button.OnClickCallBack).Unbind();
		}
	}

	public override void Refresh(ChronicleUnlockConditionData data, bool isSelected, int gridIndex)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		bool isFinished = data.IsFinished;
		bool flag = !isFinished && data.HasGoto;
		((UUIItem)GetSprite(0)).SetUIActive(flag);
		((UUIItem)GetSprite(1)).SetUIActive(!isFinished && !flag);
		((UUIItem)GetSprite(2)).SetUIActive(isFinished);
		((UUISelectableComponent)Button).SetSelfInteractive(flag);
		UUIText text = GetText(3);
		Condition conditionConfig = data.ConditionConfig;
		if (!string.IsNullOrEmpty(conditionConfig.Description))
		{
			LguiUtil instance = LguiUtil.Instance;
			conditionConfig = data.ConditionConfig;
			instance.SetLocalTextNew(text, conditionConfig.Description);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.TextKey, data.TextParams);
		}
	}

	public override object GetKey(ChronicleUnlockConditionData data, int displayIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Condition conditionConfig = data.ConditionConfig;
		return conditionConfig.Id;
	}

	private void OnClick()
	{
		if (Data != null)
		{
			ChronicleController.Instance.GotoUnlockCondition(Data);
		}
	}
}
