using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

internal sealed class DiceGameBpRewardSizeItem : IDynamicScrollBaseItem<DiceGameBpRewardData>
{
	private FVector2D NormalSize;

	private FVector2D GrandSize;

	public UniTask Init(UUIItem actor)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		TArray<UUIItem> attachUIChildren = actor.GetAttachUIChildren();
		UUIItem val = ((attachUIChildren.Num() > 0) ? attachUIChildren.Get(0) : null);
		UUIItem val2 = ((attachUIChildren.Num() > 1) ? attachUIChildren.Get(1) : val);
		NormalSize = GetSize(val ?? actor);
		GrandSize = ((val2 != null) ? GetSize(val2) : NormalSize);
		return UniTask.CompletedTask;
	}

	public FVector2D GetItemSize(DiceGameBpRewardData data)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (!DiceGameBpRewardDynamicItem.ShouldUseGrandTemplate(data))
		{
			return NormalSize;
		}
		return GrandSize;
	}

	public void ClearItem()
	{
	}

	private static FVector2D GetSize(UUIItem item)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new FVector2D(item.GetWidth(), item.GetHeight());
	}
}
