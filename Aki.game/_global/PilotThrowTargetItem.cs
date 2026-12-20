using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelGamePlay.Common;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class PilotThrowTargetItem : CommonMarkItem
{
	private class EViewComponent
	{
		public const int DirectionItem = 0;

		public const int DefaultContent = 1;

		public const int MainContent = 2;

		public const int LockContent = 3;

		public const int MainEffect = 4;

		public const int PnlInfo = 5;

		public const int LockDefaultContent = 6;

		public const int LockMainContent = 7;

		public const int TargetNameText = 8;
	}

	private UUIItem? LockContent;

	protected Rotator RootActorRotation = Rotator.Create();

	private readonly Vector AimTarget = Vector.Create();

	private readonly bool IsMainStoryTarget;

	private readonly bool IsPlantFlagTarget;

	private LevelSequencePlayer? SequencePlayer;

	public Action<bool>? OnTargetInOutRange;

	[StaticVariableRuleIgnore]
	private static UTraceLineElement? LineTrace = null;

	private int? EffectHandle;

	private bool LastInTargetRange;

	private const string EFFECT_PATH = "/Game/Aki/Effect/EffectGroup/BigWorld/LHL/DA_Fx_Group_Sl2_LHL_Guangzhu_60M.DA_Fx_Group_Sl2_LHL_Guangzhu_60M";

	private static readonly FLinearColor LineTraceColor = new FLinearColor(1f, 0f, 0f, 1f);

	private const string TEXT_TARGET_NAME_KEY = "FlagChallenge_BossWarning";

	public PilotThrowTargetItem(IPilotThrowTarget config)
		: base(Vector.Create((double)config.Position.X.GetValueOrDefault(), (double)config.Position.Y.GetValueOrDefault(), (double)config.Position.Z.GetValueOrDefault()).ToUeVector(false))
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Invalid comparison between Unknown and I4
		AimTarget.Set(TargetPosition.X, TargetPosition.Y, TargetPosition.Z);
		IsMainStoryTarget = (int)config.VisualType == 1;
		IsPlantFlagTarget = (int)config.VisualType == 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		Rotator rootActorRotation = RootActorRotation;
		FRotator val = ((AActor)RootActor).K2_GetActorRotation();
		rootActorRotation.FromUeRotator(ref val);
		LockContent = GetItem(3);
		UUIItem? lockContent = LockContent;
		if (lockContent != null)
		{
			lockContent.SetUIActive(false);
		}
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAsFirstHierarchy();
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!IsMainStoryTarget);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(IsMainStoryTarget);
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(IsMainStoryTarget);
		}
		UUIItem? item4 = GetItem(6);
		if (item4 != null)
		{
			item4.SetUIActive(!IsMainStoryTarget);
		}
		UUIItem? item5 = GetItem(7);
		if (item5 != null)
		{
			item5.SetUIActive(IsMainStoryTarget);
		}
		if (IsPlantFlagTarget)
		{
			UUIItem? item6 = GetItem(5);
			if (item6 != null)
			{
				item6.SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "FlagChallenge_BossWarning");
		}
		else
		{
			UUIItem? item7 = GetItem(5);
			if (item7 != null)
			{
				item7.SetUIActive(false);
			}
		}
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
		SequencePlayer?.PlayLevelSequenceByName("Start");
		UUIItem? rootItem2 = RootItem;
		if (rootItem2 != null)
		{
			rootItem2.SetUIRelativeLocation(UKismetMathLibrary.Conv_VectorDoubleToVector(TargetPosition));
		}
		UpdateScale();
		UUIItem? item8 = GetItem(0);
		if (item8 != null)
		{
			item8.SetUIActive(false);
		}
		InitEffect();
		Log.Instance.Info((ELogModule)312, (ELogAuthor)32, "[PilotThrowTargetItem.OnStart] 初始化目标点", new ReadOnlySpan<(string, object)>(("Id", (object)PilotThrowModel.Instance.GetCurrentInteractHookPoint())));
	}

	private void InitEffect()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		if (LineTrace == null)
		{
			InitLineTraceInfo();
		}
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)TargetPosition);
		ref FVectorDouble targetPosition = ref TargetPosition;
		FVectorDouble val = new FVectorDouble(0.0, 0.0, -6000.0);
		FVectorDouble val2 = (ref targetPosition) + (ref val);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)val2);
		if (TraceElementCommon.Instance.LineTrace(LineTrace, "PilotThrowTargetItem"))
		{
			Vector val3 = Vector.Create();
			TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)LineTrace).HitResult, 0, (IVector)(object)val3);
			FTransformDouble value = new FTransformDouble(ref MathUtils.Instance.DefaultTransform);
			val = val3.ToUeVector(false);
			value.SetLocation(ref val);
			EffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value), "/Game/Aki/Effect/EffectGroup/BigWorld/LHL/DA_Fx_Group_Sl2_LHL_Guangzhu_60M.DA_Fx_Group_Sl2_LHL_Guangzhu_60M", "PilotThrowTargetItem");
		}
	}

	private static void InitLineTraceInfo()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		LineTrace = new UTraceLineElement();
		((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)LineTrace).bIsSingle = false;
		((UTraceBaseElement)LineTrace).bIgnoreSelf = true;
		((UTraceBaseElement)LineTrace).bIsProfile = true;
		((UTraceBaseElement)LineTrace).DrawTime = 0.5f;
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)LineTrace, LineTraceColor);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)LineTrace, new FLinearColor(0f, 1f, 0f, 1f));
	}

	private void OnSequenceClose(string sequenceName)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (sequenceName == "Lock_Out_new")
		{
			UUIItem? lockContent = LockContent;
			if (lockContent != null)
			{
				lockContent.SetUIActive(false);
			}
		}
		else if (sequenceName == "Close")
		{
			UniTaskExtensions.Forget<bool>(CloseMeAsync());
		}
	}

	public void Close()
	{
		SequencePlayer?.PlayLevelSequenceByName("Close");
		int? effectHandle = EffectHandle;
		if (effectHandle.HasValue && effectHandle.GetValueOrDefault() != 0)
		{
			EffectSystem.Instance.StopEffectById(EffectHandle.Value, "PilotThrowTargetItem", immediately: false);
		}
		Log.Instance.Info((ELogModule)312, (ELogAuthor)32, "[PilotThrowTargetItem.Close] 关闭目标点", new ReadOnlySpan<(string, object)>(("Id", (object)PilotThrowModel.Instance.GetCurrentInteractHookPoint())));
	}

	public override void OnTick(float delta)
	{
		UpdateRotation();
		bool flag = PilotThrowModel.Instance.IsInProjectileSplineLastPointRange(AimTarget);
		if (flag == LastInTargetRange)
		{
			return;
		}
		SequencePlayer?.StopPlayingSequence();
		if (flag)
		{
			UUIItem? lockContent = LockContent;
			if (lockContent != null)
			{
				lockContent.SetUIActive(flag);
			}
			PilotThrowModel.Instance.CurrentInRangePoint = Vector.Create(TargetPosition.X, TargetPosition.Y, TargetPosition.Z);
		}
		else
		{
			PilotThrowModel.Instance.CurrentInRangePoint = null;
		}
		SequencePlayer?.PlayLevelSequenceByName(flag ? "Lock_In_new" : "Lock_Out_new");
		LastInTargetRange = flag;
		OnTargetInOutRange?.Invoke(flag);
	}

	public void UpdateRotation()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Rotator cameraRotator = CameraController.Instance.MainModel.CameraRotator;
		RootActorRotation.Yaw = cameraRotator.Yaw + 90f;
		RootActorRotation.Roll = cameraRotator.Pitch - 90f;
		RootActorRotation.Pitch = 0f;
		UUIItem? rootItem = RootItem;
		FRotator val = RootActorRotation.ToUeRotator();
		rootItem.SetUIRelativeRotation(ref val);
	}

	public void UpdateScale()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)Vector.Dist(Vector.Create((IVector)(object)CameraController.Instance.MainModel.CameraLocation), AimTarget) / 100f;
		float floatValue = PilotThrowModel.Instance.Setting.缩放曲线.GetFloatValue(num);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			((USceneComponent)rootItem).SetRelativeScale3D(new FVector(floatValue, floatValue, floatValue));
		}
	}

	static PilotThrowTargetItem()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
	}
}
