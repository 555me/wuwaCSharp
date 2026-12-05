using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixLguiUtils
{
	public static UUIItem? CopyItem(UUIItem item, USceneComponent? parent)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		AActor val = DuplicateActor(((UActorComponent)item).GetOwner(), parent);
		if (val == null)
		{
			return null;
		}
		UActorComponent componentByClass = val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		return (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
	}

	public static AActor? DuplicateActor(AActor actor, USceneComponent? parent)
	{
		return ULGUIBPLibrary.DuplicateActor(actor, parent);
	}
}
