using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckUiItemShow : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		string limitParams = inConditionInfo.GetLimitParams("ViewName");
		string limitParams2 = inConditionInfo.GetLimitParams("MarkName");
		if (limitParams == null || limitParams2 == null)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)75, "LevelConditionCheckUiItemShow: 配置错误，参数不能为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		UiViewBase viewByName = UiManager.Instance.GetViewByName((EUiViewName)limitParams);
		if (viewByName == null || !viewByName.IsShowOrShowing)
		{
			return false;
		}
		AActor? rootActor = viewByName.GetRootActor();
		UActorComponent obj = ((rootActor != null) ? rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIGuideMarkComponent.StaticClass())) : null);
		UUIGuideMarkComponent val = (UUIGuideMarkComponent)(object)((obj is UUIGuideMarkComponent) ? obj : null);
		if (val == null)
		{
			Log.Instance.Info((ELogModule)52, (ELogAuthor)75, "LevelConditionCheckUiItemShow: 没有挂载UIGuideMarkComponent组件", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<string, TWeakObjectPtr<AActor>>((IReadOnlyDictionary<string, TWeakObjectPtr<AActor>>)val.Children, limitParams2);
		AUIBaseActor val2 = (AUIBaseActor)(valueOrNull.HasValue ? TWeakObjectPtr<AActor>.op_Implicit(valueOrNull.GetValueOrDefault()) : null);
		if (val2 == null)
		{
			Log.Instance.Info((ELogModule)123, (ELogAuthor)75, "LevelConditionCheckUiItemShow: 没有找到对应的引导标记", new ReadOnlySpan<(string, object)>(("MarkName", (object)limitParams2)));
			return false;
		}
		UUIItem uIItem = val2.GetUIItem();
		if (uIItem != null)
		{
			return uIItem.IsUIActiveInHierarchy();
		}
		return false;
	}
}
