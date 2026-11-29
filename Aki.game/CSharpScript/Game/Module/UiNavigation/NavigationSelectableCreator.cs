using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationSelectableCreator : IStaticVariableResetter
{
	private static Dictionary<string, Type>? _navigationBehaviorMap;

	private static Dictionary<string, Type> NavigationBehaviorMap => _navigationBehaviorMap;

	static NavigationSelectableCreator()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private static (Type, string) GetBaseBehaviorCtorData(ULGUIBehaviour behavior)
	{
		ENavigationSelectableDefine eNavigationSelectableDefine = ((behavior is UUIExtendToggle) ? ENavigationSelectableDefine.Toggle : ((behavior is UUIButtonComponent) ? ENavigationSelectableDefine.Button : ((behavior is UUIScrollViewWithScrollbarComponent) ? ENavigationSelectableDefine.Scrollbar : ((behavior is UUISliderComponent) ? ENavigationSelectableDefine.Slider : ((behavior is UUIDraggableComponent) ? ENavigationSelectableDefine.DragComponent : ENavigationSelectableDefine.Selectable)))));
		return (NavigationBehaviorMap[eNavigationSelectableDefine.ToString()], eNavigationSelectableDefine.ToString());
	}

	private static ULGUIBehaviour? GetActorBehavior(AActor actor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISelectableComponent.StaticClass()));
		ULGUIBehaviour val = (ULGUIBehaviour)(object)((componentByClass is UUISelectableComponent) ? componentByClass : null);
		if (val == null)
		{
			UActorComponent componentByClass2 = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIScrollViewComponent.StaticClass()));
			val = (ULGUIBehaviour)(object)((componentByClass2 is UUIScrollViewComponent) ? componentByClass2 : null);
		}
		if (val == null)
		{
			UActorComponent componentByClass3 = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
			val = (ULGUIBehaviour)(object)((componentByClass3 is UUIDraggableComponent) ? componentByClass3 : null);
		}
		if (val == null)
		{
			UActorComponent componentByClass4 = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			UUIItem val2 = (UUIItem)(object)((componentByClass4 is UUIItem) ? componentByClass4 : null);
			AActor obj = ((val2 != null) ? ((UActorComponent)val2).GetOwner() : null);
			AUIBaseActor actor2 = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("节点名", (val2 != null) ? val2.displayName : null);
			buffer[1] = ("节点路径", LguiUtil.Instance.GetActorFullPath((AActor?)(object)actor2));
			instance.Error((ELogModule)152, (ELogAuthor)108, "监听组件挂载节点获取不到交互组件", (ReadOnlySpan<(string, object)>)buffer);
		}
		return val;
	}

	public static void RegisterNavigationBehavior(string type, Type ctor)
	{
		NavigationBehaviorMap[type] = ctor;
	}

	public static NavigationSelectableBase? CreateNavigationBehavior(AActor? actor, string tag, List<string> paramList)
	{
		if (actor == null)
		{
			return null;
		}
		ULGUIBehaviour actorBehavior = GetActorBehavior(actor);
		if (actorBehavior == null)
		{
			return null;
		}
		string text = tag;
		if (string.IsNullOrEmpty(tag) || !NavigationBehaviorMap.TryGetValue(tag, out Type value))
		{
			(Type, string) baseBehaviorCtorData = GetBaseBehaviorCtorData(actorBehavior);
			Type item = baseBehaviorCtorData.Item1;
			string item2 = baseBehaviorCtorData.Item2;
			value = item;
			text = item2;
		}
		return Activator.CreateInstance(value, actorBehavior, text, paramList) as NavigationSelectableBase;
	}

	public static void CreateStaticDefaultValue()
	{
		_navigationBehaviorMap = new Dictionary<string, Type>();
	}

	public static void ResetStaticDefaultValue()
	{
		_navigationBehaviorMap = null;
	}
}
