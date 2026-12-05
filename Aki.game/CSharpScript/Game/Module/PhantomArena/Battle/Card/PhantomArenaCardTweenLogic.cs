using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Card;

public class PhantomArenaCardTweenLogic
{
	private UUIItem CardItem;

	protected Vector FromPos = Vector.Create(0.0, 0.0, 0.0);

	protected Vector ToPos = Vector.Create(0.0, 0.0, 0.0);

	protected Vector CardWorldPos = Vector.Create(0.0, 0.0, 0.0);

	protected LguiFloatTween LocationXTween;

	protected LguiFloatTween LocationYTween;

	private Action CompleteCallback;

	private void CreateTween()
	{
		LocationXTween = new LguiFloatTween();
		LocationXTween.BindUpdateTween((float value) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			CardWorldPos.X = value;
			UUIItem cardItem = CardItem;
			FVector val = CardWorldPos.ToUeVectorOld();
			cardItem.SetUIWorldLocation(ref val);
		});
		LocationXTween.BindCompleteTween(() =>
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			CardWorldPos.X = ToPos.X;
			UUIItem cardItem = CardItem;
			FVector val = CardWorldPos.ToUeVectorOld();
			cardItem.SetUIWorldLocation(ref val);
			HandleCompleteTween();
		});
		LocationYTween = new LguiFloatTween();
		LocationYTween.BindUpdateTween((float value) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			CardWorldPos.Z = value;
			UUIItem cardItem = CardItem;
			FVector val = CardWorldPos.ToUeVectorOld();
			cardItem.SetUIWorldLocation(ref val);
		});
		LocationYTween.BindCompleteTween(() =>
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			CardWorldPos.Z = ToPos.Z;
			UUIItem cardItem = CardItem;
			FVector val = CardWorldPos.ToUeVectorOld();
			cardItem.SetUIWorldLocation(ref val);
			HandleCompleteTween();
		});
	}

	private void HandleCompleteTween()
	{
		if (LocationXTween.IsFinished && LocationYTween.IsFinished)
		{
			CompleteCallback?.Invoke();
		}
	}

	public void Init(UUIItem cardItem)
	{
		CardItem = cardItem;
		CreateTween();
	}

	public void Destroy()
	{
		LocationXTween.Destroy();
		LocationYTween.Destroy();
	}

	public void PlayLocationByItem(UUIItem fromItem, UUIItem toItem, PhantomArenaTweenLogic? data = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Vector fromPos = FromPos;
		FVectorDouble val = ((USceneComponent)fromItem).D_K2_GetComponentLocation();
		fromPos.DeepCopy(ref val);
		Vector toPos = ToPos;
		val = ((USceneComponent)toItem).D_K2_GetComponentLocation();
		toPos.DeepCopy(ref val);
		CardWorldPos.DeepCopy(FromPos);
		UUIItem cardItem = CardItem;
		FVector val2 = CardWorldPos.ToUeVectorOld();
		cardItem.SetUIWorldLocation(ref val2);
		LocationXTween.BindStartTween(data?.StartCallback);
		CompleteCallback = data?.CompleteCallback;
		float time = data?.DurationTime ?? 0.5f;
		LocationXTween.PlayTween((float)FromPos.X, (float)ToPos.X, time, data?.LocationCurveX);
		LocationYTween.PlayTween((float)FromPos.Z, (float)ToPos.Z, time, data?.LocationCurveY);
	}
}
