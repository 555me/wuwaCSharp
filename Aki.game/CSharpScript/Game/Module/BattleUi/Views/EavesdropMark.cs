using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Controller;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class EavesdropMark : UiPanelBase
{
	private enum EComponents
	{
		NormalItem,
		DistText,
		TakingItem,
		FoundItem
	}

	private enum ESeqState
	{
		Normal,
		Taking,
		Found,
		None
	}

	private const float UPDATE_TOLERATION = 0.1f;

	private const float HEAD_OFFSET = 150f;

	private const string NORMAL_START = "Eavesdrop_Start";

	private const string NORMAL_END = "Eavesdrop_Close";

	private const string TAKING_START = "Talk_Start";

	private const string TAKING_LOOP = "Loop";

	private const string TAKING_END = "Talk_Close";

	private const string FOUND = "BeFound_Start";

	[StaticVariableRuleIgnore]
	private static readonly int NormalTag = GameplayTagDefine.EGameplayTagId["怪物.common.关卡.偷听玩法.常态"];

	[StaticVariableRuleIgnore]
	private static readonly int StartTakingTag = GameplayTagDefine.EGameplayTagId["怪物.common.关卡.偷听玩法.剧情中"];

	[StaticVariableRuleIgnore]
	private static readonly int EndTag = GameplayTagDefine.EGameplayTagId["怪物.common.关卡.偷听玩法.剧情结束"];

	[StaticVariableRuleIgnore]
	private static readonly FName HeadName = new FName("Bip001Head");

	private readonly AActor? TrackingActor;

	private readonly int? TrackingEntityId;

	private readonly BaseTagComponent? TargetTagComp;

	private USkeletalMeshComponent? MeshComp;

	private UUIItem? NormalItem;

	private UUIText? DistText;

	private UUIItem? TakingItem;

	private UUIItem? FoundItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly Rotator RootActorRotation = Rotator.Create();

	private ESeqState SeqState = ESeqState.None;

	private ESeqState NextSeqState = ESeqState.None;

	private float ShowDist = -1f;

	public EavesdropMark(AActor trackActor, int entityId)
	{
		if (GlobalData.World != null)
		{
			TrackingActor = trackActor;
			TrackingEntityId = entityId;
			Entity val = EntitySystem.Instance.Get(entityId);
			if (val != null)
			{
				TargetTagComp = val.GetComponent<BaseTagComponent>();
				TargetTagComp.AddTagAddOrRemoveListener(NormalTag, OnChangeToNormal);
				TargetTagComp.AddTagAddOrRemoveListener(StartTakingTag, OnStartTaking);
				TargetTagComp.AddTagAddOrRemoveListener(EndTag, OnGameplayEnd);
			}
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		NormalItem = GetItem(0);
		DistText = GetText(1);
		TakingItem = GetItem(2);
		FoundItem = GetItem(3);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer?.BindSequenceCloseEvent(SequenceFinishEvent);
		UUIItem? normalItem = NormalItem;
		if (normalItem != null)
		{
			normalItem.SetUIActive(true);
		}
		UUIItem? takingItem = TakingItem;
		if (takingItem != null)
		{
			takingItem.SetUIActive(false);
		}
		UUIItem? foundItem = FoundItem;
		if (foundItem != null)
		{
			foundItem.SetUIActive(false);
		}
		LevelSequencePlayer.PlaySequencePurely("Eavesdrop_Start");
		SeqState = ESeqState.Normal;
		UActorComponent componentByClass = TrackingActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		MeshComp = (USkeletalMeshComponent?)(object)((componentByClass is USkeletalMeshComponent) ? componentByClass : null);
		double? num = UpdateDistText();
		UpdateRotation();
		UpdateLocation();
		if (num.HasValue && SneakController.Instance.IsSneaking)
		{
			if ((double)ShowDist < num && !GetActive())
			{
				SetActive(visibility: true);
			}
			else if ((double)ShowDist >= num && GetActive())
			{
				SetActive(visibility: false);
			}
		}
		UUIItem? rootItem = RootItem;
		FVector val = Vector.Create(0.5, 0.5, 0.5).ToUeVectorOld();
		rootItem.SetUIRelativeScale3D(ref val);
	}

	public void Update()
	{
		double? num = UpdateDistText();
		UpdateRotation();
		UpdateLocation();
		if (num.HasValue && SneakController.Instance.IsSneaking)
		{
			if ((double)ShowDist < num && GetActive())
			{
				SetActive(visibility: false);
			}
			else if ((double)ShowDist >= num && !GetActive())
			{
				SetActive(visibility: true);
			}
		}
	}

	private void UpdateRotation()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		Rotator cameraRotator = CameraController.Instance.MainModel.CameraRotator;
		float num = cameraRotator.Yaw + 90f;
		float num2 = cameraRotator.Pitch - 90f;
		Rotator val = Rotator.Create((IRotator)(object)((USceneComponent)RootItem).RelativeRotation);
		if (!(Math.Abs(num - RootActorRotation.Yaw) < 0.1f) || !(Math.Abs(num2 - RootActorRotation.Roll) < 0.1f) || !val.Equals(RootActorRotation, 0.1f))
		{
			RootActorRotation.Yaw = num;
			RootActorRotation.Pitch = 0f;
			RootActorRotation.Roll = num2;
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				FRotator val2 = RootActorRotation.ToUeRotator();
				rootItem.SetUIRelativeRotation(ref val2);
			}
		}
	}

	private double? UpdateDistText()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
		AActor? trackingActor = TrackingActor;
		Nullable val2 = ((trackingActor != null) ? new Nullable(trackingActor.D_K2_GetActorLocation()) : ((Nullable)null));
		if (val != null && val2.HasValue)
		{
			Vector val3 = Vector.Create((IVector)(object)val2).SubtractionEqual(Vector.Create((IVector)(object)val));
			UUIText? distText = DistText;
			if (distText != null)
			{
				distText.SetText(Math.Round(val3.Size() / 100.0) + " 米", true);
			}
			return val3.Size();
		}
		UUIText? distText2 = DistText;
		if (distText2 != null)
		{
			distText2.SetText(string.Empty, true);
		}
		return null;
	}

	private void UpdateLocation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((USceneComponent)MeshComp).D_GetSocketLocation(HeadName);
		val.Z += 150.0;
		FVector uIRelativeLocation = UKismetMathLibrary.Conv_VectorDoubleToVector(val);
		RootItem.SetUIRelativeLocation(uIRelativeLocation);
	}

	private void OnChangeToNormal(int tagId, bool tagExist)
	{
		if (tagExist && SeqState != ESeqState.Normal)
		{
			PlayChangeToNormalSeq();
		}
	}

	private void OnStartTaking(int tagId, bool tagExist)
	{
		if (tagExist && SeqState == ESeqState.Normal)
		{
			PlayTakingSeq();
		}
	}

	private void OnGameplayEnd(int tagId, bool tagExist)
	{
		if (tagExist && SeqState != ESeqState.None)
		{
			PlayEndSeq();
		}
	}

	public void PlayFoundSeq()
	{
		if (SeqState != ESeqState.Found)
		{
			if (SeqState == ESeqState.Normal)
			{
				LevelSequencePlayer?.PlaySequencePurely("Eavesdrop_Close");
				NextSeqState = ESeqState.Found;
			}
			else if (SeqState == ESeqState.Taking)
			{
				LevelSequencePlayer?.PlaySequencePurely("Talk_Close");
				NextSeqState = ESeqState.Found;
			}
		}
	}

	private void PlayFoundSeqInternal()
	{
		LevelSequencePlayer?.PlaySequencePurely("BeFound_Start");
		SeqState = ESeqState.Found;
		NextSeqState = ESeqState.None;
	}

	private void PlayNormalSeqInternal()
	{
		LevelSequencePlayer?.PlaySequencePurely("Eavesdrop_Start");
		SeqState = ESeqState.Normal;
		NextSeqState = ESeqState.None;
	}

	public void PlayEndSeq()
	{
		if (SeqState != ESeqState.None)
		{
			if (SeqState == ESeqState.Taking)
			{
				LevelSequencePlayer?.PlaySequencePurely("Talk_Close");
			}
			else if (SeqState == ESeqState.Normal)
			{
				LevelSequencePlayer?.PlaySequencePurely("Eavesdrop_Close");
			}
			SeqState = ESeqState.None;
		}
	}

	public void PlayTakingSeq()
	{
		if (SeqState != ESeqState.Taking && SeqState == ESeqState.Normal)
		{
			LevelSequencePlayer?.PlaySequencePurely("Eavesdrop_Close");
			NextSeqState = ESeqState.Taking;
		}
	}

	public void PlayChangeToNormalSeq()
	{
		if (SeqState != ESeqState.Normal && SeqState == ESeqState.Taking)
		{
			LevelSequencePlayer?.PlaySequencePurely("Talk_Close");
			NextSeqState = ESeqState.Normal;
		}
	}

	private void PlayTakingSeqInternal()
	{
		LevelSequencePlayer?.PlaySequencePurely("Talk_Start");
		SeqState = ESeqState.Taking;
		NextSeqState = ESeqState.None;
	}

	private void SequenceFinishEvent(string sequenceName)
	{
		switch (sequenceName)
		{
		case "Eavesdrop_Close":
		case "Talk_Close":
			if (sequenceName == "Eavesdrop_Close")
			{
				UUIItem? normalItem = NormalItem;
				if (normalItem != null)
				{
					normalItem.SetUIActive(false);
				}
			}
			else if (sequenceName == "Talk_Close")
			{
				UUIItem? takingItem = TakingItem;
				if (takingItem != null)
				{
					takingItem.SetUIActive(false);
				}
			}
			switch (NextSeqState)
			{
			case ESeqState.Taking:
			{
				UUIItem? takingItem2 = TakingItem;
				if (takingItem2 != null)
				{
					takingItem2.SetUIActive(true);
				}
				PlayTakingSeqInternal();
				break;
			}
			case ESeqState.Found:
			{
				UUIItem? foundItem = FoundItem;
				if (foundItem != null)
				{
					foundItem.SetUIActive(true);
				}
				PlayFoundSeqInternal();
				break;
			}
			case ESeqState.Normal:
			{
				UUIItem? normalItem2 = NormalItem;
				if (normalItem2 != null)
				{
					normalItem2.SetUIActive(true);
				}
				PlayNormalSeqInternal();
				break;
			}
			case ESeqState.None:
				EventSystem.Instance.Emit(EEventName.RemoveEavesdropMark, TrackingEntityId.Value);
				break;
			}
			break;
		case "Talk_Start":
			LevelSequencePlayer?.PlaySequencePurely("Loop");
			break;
		}
	}

	public void Initialize(UUIItem parent, float showDist)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_Eavesdrop", parent));
		ShowDist = showDist;
		SetActive(SneakController.Instance.IsSneaking);
		EventSystem.Instance.Add(EEventName.SneakStart, (Action)OnSneakStart);
		EventSystem.Instance.Add(EEventName.SneakEnd, (Action)OnSneakEnd);
	}

	private void OnSneakStart()
	{
		SetActive(visibility: true);
	}

	private void OnSneakEnd()
	{
		SetActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.SneakStart, (Action)OnSneakStart);
		EventSystem.Instance.Remove(EEventName.SneakEnd, (Action)OnSneakEnd);
	}

	static EavesdropMark()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
	}
}
