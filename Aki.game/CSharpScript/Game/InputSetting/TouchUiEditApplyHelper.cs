using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class TouchUiEditApplyHelper : IStaticVariableResetter
{
	private static Dictionary<int, (float, float)> OriginalOffsetCache;

	static TouchUiEditApplyHelper()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private static bool TryGetDataFacade(ECommonTouchUiEditGroup group, out CommonTouchUiEditDataFacade? dataFacade)
	{
		dataFacade = null;
		if (!Info.Instance.IsInTouch())
		{
			return false;
		}
		dataFacade = TouchUiEditController.Instance.GetDataFacade<CommonTouchUiEditDataFacade>();
		if (dataFacade == null)
		{
			return false;
		}
		dataFacade.SetGroup((int)group);
		return true;
	}

	private static void CacheData(UiPanelBase panel, string resId, ITouchUiEditDataFacade dataFacade)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		AActor rootActor = panel.GetRootActor();
		if (rootActor == null || !((UnrealObject)rootActor).IsValid())
		{
			Log.Instance.Warn((ELogModule)285, (ELogAuthor)75, "遍历触屏键位失败, 传入的Panel可能已经销毁, 请检查调用时机", new ReadOnlySpan<(string, object)>(("Panel", (object)resId)));
			return;
		}
		UActorComponent componentByClass = rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIComponentsRegistry.StaticClass()));
		ULGUIComponentsRegistry val = (ULGUIComponentsRegistry)(object)((componentByClass is ULGUIComponentsRegistry) ? componentByClass : null);
		if (val == null)
		{
			return;
		}
		for (int i = -1; i < val.Components.Num(); i++)
		{
			int storageId = dataFacade.GetStorageId(resId, i);
			if (storageId == 0)
			{
				continue;
			}
			AActor val2 = ((i == -1) ? rootActor : val.Components.Get(i));
			if (val2 != null)
			{
				UActorComponent componentByClass2 = val2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				UUIItem val3 = (UUIItem)(object)((componentByClass2 is UUIItem) ? componentByClass2 : null);
				if (val3 != null && !OriginalOffsetCache.ContainsKey(storageId))
				{
					OriginalOffsetCache[storageId] = (val3.GetAnchorOffsetX(), val3.GetAnchorOffsetY());
				}
			}
		}
	}

	private static void ApplyData(UiPanelBase panel, string resId, ITouchUiEditDataFacade dataFacade)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		AActor rootActor = panel.GetRootActor();
		if (rootActor == null || !((UnrealObject)rootActor).IsValid())
		{
			Log.Instance.Warn((ELogModule)285, (ELogAuthor)75, "遍历触屏键位失败, 传入的Panel可能已经销毁, 请检查调用时机", new ReadOnlySpan<(string, object)>(("Panel", (object)resId)));
			return;
		}
		UActorComponent componentByClass = rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIComponentsRegistry.StaticClass()));
		ULGUIComponentsRegistry val = (ULGUIComponentsRegistry)(object)((componentByClass is ULGUIComponentsRegistry) ? componentByClass : null);
		if (val == null)
		{
			return;
		}
		for (int i = -1; i < val.Components.Num(); i++)
		{
			int storageId = dataFacade.GetStorageId(resId, i);
			if (storageId == 0)
			{
				continue;
			}
			AActor val2 = null;
			val2 = ((i != -1) ? val.Components.Get(i) : rootActor);
			if (val2 == null)
			{
				continue;
			}
			UActorComponent componentByClass2 = val2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			UUIItem val3 = (UUIItem)(object)((componentByClass2 is UUIItem) ? componentByClass2 : null);
			if (val3 != null && storageId != 0)
			{
				if (!OriginalOffsetCache.ContainsKey(storageId))
				{
					OriginalOffsetCache[storageId] = (val3.GetAnchorOffsetX(), val3.GetAnchorOffsetY());
				}
				ITouchUiEditData data = dataFacade.GetData(resId, i);
				if (data.Editable)
				{
					val3.SetUIItemScale(new FVector(data.Scale, data.Scale, data.Scale));
					(float, float) tuple = OriginalOffsetCache[storageId];
					val3.SetAnchorOffsetX(tuple.Item1 + data.OffsetX);
					val3.SetAnchorOffsetY(tuple.Item2 + data.OffsetY);
					val3.SetUIItemAlpha(data.Alpha);
					val3.SetHierarchyIndex(data.HierarchyIndex);
				}
			}
		}
	}

	public static void ApplyCommonTouchUiEditData(ECommonTouchUiEditGroup group, UiPanelBase panel, string resId)
	{
		if (TryGetDataFacade(group, out CommonTouchUiEditDataFacade dataFacade) && dataFacade != null)
		{
			ApplyData(panel, resId, dataFacade);
		}
	}

	public static void CacheTouchUiEditInitData(ECommonTouchUiEditGroup group, UiPanelBase panel, string resId)
	{
		if (TryGetDataFacade(group, out CommonTouchUiEditDataFacade dataFacade) && dataFacade != null)
		{
			CacheData(panel, resId, dataFacade);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		OriginalOffsetCache = new Dictionary<int, (float, float)>();
	}

	public static void ResetStaticDefaultValue()
	{
		OriginalOffsetCache = null;
	}
}
