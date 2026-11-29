using System;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RhythmGameHitResultPanel : UiPanelBase
{
	private LevelSequencePlayer? SequencePlayer;

	private UUITexture? IconHitResult;

	protected override void OnBeforeCreate()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer = new LevelSequencePlayer(RootItem);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
		UUIItem? rootItem2 = RootItem;
		object obj;
		if (rootItem2 == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)rootItem2).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITexture.StaticClass())) : null);
		}
		IconHitResult = (UUITexture?)((obj is UUITexture) ? obj : null);
	}

	public void SetHitResult(EKuroRhythmGameRating result)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		Nullable config = ConfigUiResourceById.GetConfig(RhythmGameModelDefine.RhythmGameHitResultTexture[result], true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			UiResource valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.Path;
		}
		if (obj == null)
		{
			obj = "";
		}
		SetTextureByPath((string)obj, IconHitResult);
		SequencePlayer?.StopPlayingSequence();
		SequencePlayer?.PlayLevelSequenceByName("Start");
	}
}
