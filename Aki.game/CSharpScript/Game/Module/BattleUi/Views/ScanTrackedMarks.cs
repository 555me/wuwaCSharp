using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ScanTrackedMarks : UiPanelBase, IStaticVariableResetter
{
	private enum EComponents
	{
		UISpriteActor1,
		UISpriteActor2,
		UISpriteActor3,
		DistanceText,
		ArrowSprite
	}

	private const string PROFILE_KEY = "ScanTrackedMarks_CreateTrackEffect";

	private const float OFFSET_Z = 1000f;

	private const float MIN_SHOW_DISTANCE = 3f;

	[StaticVariableRuleIgnore]
	private static readonly FName MARK_CASE_NAME;

	[StaticVariableRuleIgnore]
	private static readonly string[] SpriteColors;

	private readonly Nullable OriginalPosition;

	private readonly AActor? TrackingActor;

	private FVector2D ScreenPositionRef = new FVector2D();

	private readonly Vector2D ViewportSize = new Vector2D(0.0, 0.0);

	private readonly Vector2D PointTransport = new Vector2D(1.0, -1.0);

	private readonly float MarkHideDis;

	private int TrackedEffect;

	private readonly Vector? Offset;

	private readonly int? Level = 0;

	private readonly bool ShowDistance;

	private readonly bool NeedClampToEllipse;

	private float? MaxWidth = 0f;

	private float? MaxHeight = 0f;

	private readonly ULGUISpriteData_BaseObject? IconSprite;

	private readonly string EffectPath = string.Empty;

	private readonly Vector HitLocation = Vector.Create();

	private static UTraceLineElement? LineTrace;

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly float LimitA;

	private readonly float LimitB;

	private Nullable TrackingPosition
	{
		get
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			AActor? trackingActor = TrackingActor;
			if (trackingActor != null && ((UnrealObject)trackingActor).IsValid())
			{
				Vector val = Vector.Create();
				Vector val2 = Vector.Create();
				if (TrackingActor is TsBaseCharacter tsBaseCharacter)
				{
					bool flag = false;
					TArray<FName> allSocketNames = ((USceneComponent)((ACharacter)tsBaseCharacter).Mesh).GetAllSocketNames();
					int num = allSocketNames.Num();
					for (int i = 0; i < num; i++)
					{
						if (allSocketNames.Get(i) == MARK_CASE_NAME)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						FVectorDouble val3 = ((USceneComponent)((ACharacter)tsBaseCharacter).Mesh).D_GetSocketLocation(MARK_CASE_NAME);
						val2.FromUeVector(ref val3);
					}
					else
					{
						FVectorDouble val3 = ((USceneComponent)((ACharacter)tsBaseCharacter).Mesh).D_K2_GetComponentLocation();
						val2.FromUeVector(ref val3);
					}
				}
				else
				{
					FVectorDouble val3 = TrackingActor.D_K2_GetActorLocation();
					val2.FromUeVector(ref val3);
				}
				val2.Addition(Offset, val);
				return val.ToUeVector(false);
			}
			return OriginalPosition;
		}
	}

	static ScanTrackedMarks()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		MARK_CASE_NAME = new FName("MarkCase");
		SpriteColors = new string[12]
		{
			"FF5252FF", "FF5A5FCC", "FFB137FF", "FFC954FF", "BC6AFEFF", "C67FFFFF", "85A3FFFF", "8AA7FFFF", "90B99AFF", "AAD3B3FF",
			"A5A5A5FF", "D1D1D1FF"
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LineTrace = null;
	}

	private static void InitLineTrace()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		UTraceLineElement val = new UTraceLineElement
		{
			WorldContextObject = (UObject)(object)GlobalData.World,
			bIsSingle = true
		};
		((UTraceBaseElement)val).SetTraceTypeQuery(KuroTraceTypeQuery.Water);
		LineTrace = val;
	}

	private void OnSequenceFinish(string name)
	{
		if (name == "Start")
		{
			LevelSequencePlayer.PlaySequencePurely("Loop");
		}
		else if (name == "Close")
		{
			Destroy();
		}
	}

	public ScanTrackedMarks(UUIItem? parent, ULGUISpriteData_BaseObject iconSprite, float markHideDis, string effectPath, Nullable originPosition = null, AActor? trackActor = null, Vector? offset = null, int? level = null, bool? showDistance = null, bool? needClampToEllipse = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World != null)
		{
			if (LineTrace == null)
			{
				InitLineTrace();
			}
			IconSprite = iconSprite;
			EffectPath = effectPath;
			Offset = offset;
			MarkHideDis = markHideDis;
			Level = level;
			ShowDistance = showDistance == true;
			NeedClampToEllipse = needClampToEllipse == true;
			UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_Scanning_Prefab", parent));
			OriginalPosition = originPosition ?? new FVectorDouble();
			TrackingActor = trackActor;
			UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
			LimitA = Math.Min(1176f, (((uiRootItem != null) ? uiRootItem.GetWidth() : 0f) - 1008f) / 2f);
			LimitB = Math.Min(712.5f, (((uiRootItem != null) ? uiRootItem.GetHeight() : 0f) - 495f) / 2f);
		}
	}

	private void SetSprite(ULGUISpriteData_BaseObject iconSprite)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(0);
		UUISprite sprite2 = GetSprite(1);
		UUISprite sprite3 = GetSprite(2);
		UUISprite sprite4 = GetSprite(4);
		((UUIItem)sprite).SetColor(FColor.FromHex(SpriteColors[Level.Value * 2]));
		((UUIItem)sprite2).SetColor(FColor.FromHex(SpriteColors[Level.Value * 2 + 1]));
		((UUISpriteBase)sprite3).SetSprite(iconSprite, true);
		((UUIItem)sprite4).SetUIActive(false);
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(ShowDistance);
		}
		SetSprite(IconSprite);
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		MaxWidth = ((uiRootItem != null) ? new float?(uiRootItem.GetWidth()) : ((float?)null));
		MaxHeight = ((uiRootItem != null) ? new float?(uiRootItem.GetHeight()) : ((float?)null));
		if (!string.IsNullOrEmpty(EffectPath))
		{
			TrackedEffect = CreateTrackEffect(EffectPath);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceFinish);
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
		RootItem.SetUIActive(false);
		SetTrackedEffectHidden(bHidden: true);
	}

	public void Update()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World == null || RootItem == null)
		{
			return;
		}
		AActor? trackingActor = TrackingActor;
		if (trackingActor == null || !((UnrealObject)trackingActor).IsValid())
		{
			return;
		}
		double num = UKismetMathLibrary.D_Vector_Distance(GeneralLogicTreeUtil.Instance.GetPlayerLocation().ToUeVector(false), TrackingPosition.Value) * 0.009999999776482582;
		if (num <= (double)MarkHideDis)
		{
			RootItem.SetUIActive(false);
			SetTrackedEffectHidden(bHidden: true);
			return;
		}
		TsCharacterController characterController = Global.CharacterController;
		FVectorDouble value = TrackingPosition.Value;
		bool flag = UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref value, ref ScreenPositionRef, false);
		if (!flag)
		{
			if (!NeedClampToEllipse)
			{
				RootItem.SetUIActive(false);
				SetTrackedEffectHidden(bHidden: true);
				return;
			}
			FTransformDouble value2 = CameraModel.Instance.MainModel.CameraTransform.Value;
			value = TrackingPosition.Value;
			FVectorDouble val = value2.InverseTransformPositionNoScale(ref value);
			val.X = 0.0 - val.X;
			FVectorDouble val2 = value2.TransformPositionNoScale(ref val);
			UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val2, ref ScreenPositionRef, false);
		}
		FVector2D screenPositionRef = ScreenPositionRef;
		int num2 = 0;
		int num3 = 0;
		((APlayerController)characterController).GetViewportSize(ref num2, ref num3);
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		if (uiRootItem == null)
		{
			return;
		}
		ViewportSize.X = uiRootItem.GetWidth();
		ViewportSize.Y = uiRootItem.GetHeight();
		FVector2D val3 = (ref screenPositionRef) * (uiRootItem.GetWidth() / (float)num2);
		FVector2D val4 = ViewportSize.ToUeVector2D(false);
		FVector2D val5 = (ref val4) * 0.5f;
		FVector2D val6 = (ref val3) - (ref val5);
		FVector2D val7 = PointTransport.ToUeVector2D(false);
		screenPositionRef = (ref val6) * (ref val7);
		bool flag2;
		(screenPositionRef, flag2) = ClampToEllipse(screenPositionRef, flag, NeedClampToEllipse);
		if (!flag2 && !NeedClampToEllipse)
		{
			RootItem.SetUIActive(false);
			SetTrackedEffectHidden(bHidden: true);
			return;
		}
		val3 = TrackDefine.center.ToUeVector2D(false);
		FVector2D anchorOffset = (ref screenPositionRef) + (ref val3);
		RootItem.SetAnchorOffset(anchorOffset);
		if (NeedClampToEllipse)
		{
			UUISprite sprite = GetSprite(4);
			if (!flag2)
			{
				Rotator val8 = Rotator.Create(0f, (float)(Math.Atan2(screenPositionRef.Y, screenPositionRef.X) * (180.0 / Math.PI)), 0f);
				FRotator val9 = val8.ToUeRotator();
				((UUIItem)sprite).SetUIRelativeRotation(ref val9);
				((UUIItem)sprite).SetUIActive(true);
			}
			else
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		if (ShowDistance)
		{
			int num4 = (int)Math.Round(num);
			UUIText text = GetText(3);
			bool flag3 = !float.IsNaN(num4) && !float.IsInfinity(num4) && (float)num4 >= 3f;
			if (flag3)
			{
				LguiUtil.Instance.SetLocalText(text, "Meter", new _003C_003Ez__ReadOnlySingleElementList<object>(num4));
			}
			if (((UUIItem)text).IsUIActiveSelf() != flag3)
			{
				((UUIItem)text).SetUIActive(flag3);
			}
		}
		RootItem.SetUIActive(true);
		SetTrackedEffectHidden(bHidden: false);
	}

	private (FVector2D, bool) ClampToEllipse(FVector2D vector, bool inFront, bool needClamp)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		float x = vector.X;
		float y = vector.Y;
		float limitA = LimitA;
		float limitB = LimitB;
		if (needClamp)
		{
			if (inFront && x * x / (limitA * limitA) + y * y / (limitB * limitB) <= 1f)
			{
				return (vector, true);
			}
			float num = limitA * limitB / (float)Math.Sqrt(limitB * limitB * x * x + limitA * limitA * y * y);
			return (new FVector2D(x * num, y * num), false);
		}
		float? num2 = MaxWidth + 10f;
		float? num3 = MaxHeight + 10f;
		if (x < 0f - num2 || x > num2 || y < 0f - num3 || y > num3)
		{
			return (vector, false);
		}
		return (vector, true);
	}

	private int CreateTrackEffect(string effectPath)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		UTraceLineElement lineTrace = LineTrace;
		FVectorDouble value = OriginalPosition.Value;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)value);
		((UTraceBaseElement)lineTrace).SetEndLocation(value.X, value.Y, value.Z + 1000.0);
		HitLocation.FromUeVector(ref value);
		bool flag = TraceElementCommon.Instance.LineTrace(lineTrace, "ScanTrackedMarks_CreateTrackEffect");
		UKuroHitResult hitResult = ((UTraceBaseElement)lineTrace).HitResult;
		if (flag && hitResult.bBlockingHit)
		{
			HitLocation.Z = hitResult.LocationZ_Array[0];
		}
		Vector hitLocation = HitLocation;
		hitLocation.Z -= 5.0;
		int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(new FTransformDouble()), effectPath, "[ScanTrackedMarks.CreateTrackEffect]");
		if (EffectSystem.Instance.IsValid(num))
		{
			OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(num);
			if (effectActor.IsValid())
			{
				effectActor.D_K2_SetActorLocationAndRotation(HitLocation.ToUeVector(false), in FRotator.ZeroRotator, bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: false);
			}
		}
		return num;
	}

	private void SetTrackedEffectHidden(bool bHidden)
	{
		EffectSystem.Instance.SetEffectHidden(TrackedEffect, bHidden);
	}

	public void ToClose()
	{
		if (RootItem == null)
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)32, "[ScanTrackedMarks.ToClose] RootItem is null", default(ReadOnlySpan<(string, object)>));
			Destroy();
		}
		else if (RootItem.bIsUIActive)
		{
			LevelSequencePlayer.StopCurrentSequence();
			LevelSequencePlayer.PlayLevelSequenceByName("Close");
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (TrackedEffect != 0)
		{
			EffectSystem.Instance.StopEffectById(TrackedEffect, "[ScanTrackedMarks.Destroy]", immediately: true);
			TrackedEffect = 0;
		}
		LevelSequencePlayer?.Clear();
	}

	protected override void OnBeforeShow()
	{
		if (TrackingActor == null || !((UnrealObject)TrackingActor).IsValid())
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)32, "[ScanTrackedMarks.OnBeforeShow] TrackingActor is null", default(ReadOnlySpan<(string, object)>));
			Destroy();
		}
	}
}
