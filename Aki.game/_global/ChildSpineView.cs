using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ChildSpineView : UiPanelBase
{
	public void PlaySpineAnimation(string? spineName, bool isLoop = true)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (spineName == null || !(spineName != string.Empty))
		{
			return;
		}
		TArray<UUIItem> val = new TArray<UUIItem>();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.GetAllAttachUIChildren(ref val);
		}
		TArray<UUIItem> val2 = val;
		for (int i = 0; i < val2.Num(); i++)
		{
			UUIItem val3 = val2.Get(i);
			if (val3 is UUISpineRenderable)
			{
				UActorComponent componentByClass = ((UActorComponent)val3).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USpineSkeletonAnimationComponent.StaticClass()));
				USpineSkeletonAnimationComponent val4 = (USpineSkeletonAnimationComponent)(object)((componentByClass is USpineSkeletonAnimationComponent) ? componentByClass : null);
				if (val4 != null)
				{
					val4.SetAnimation(0, spineName, isLoop);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("spineName", spineName);
					buffer[1] = ("isLoop", isLoop);
					instance.Info((ELogModule)127, (ELogAuthor)88, "SpecialTransitionView 播放Spine动画", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
	}
}
