using System;
using CSharpScript.Game;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckInPlayerView.TsDecoratorCheckInPlayerView_C")]
public class TsDecoratorCheckInPlayerView : UBTDecorator_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private const double OCCUPY_SCREEN_RATIO = 0.25;

	private bool IsInitTsVariables;

	private float TsVisibleRatio;

	private bool TsDebugDraw;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckInPlayerView.TsDecoratorCheckInPlayerView_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_VisibleRatio;

	private static int __PropertyOffset_DebugDraw;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float VisibleRatio
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VisibleRatio);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VisibleRatio) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DebugDraw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsVisibleRatio = VisibleRatio;
			TsDebugDraw = DebugDraw;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool PerformConditionCheckAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDecoratorCheckInPlayerView) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PerformConditionCheckAI"), StaticClass(), ref num, ref num2))
		{
			return PerformConditionCheckAI_Implementation(ownerController, controlledPawn);
		}
		__PerformConditionCheckAI_FunctionParams* ptr = (__PerformConditionCheckAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__PerformConditionCheckAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__PerformConditionCheckAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__PerformConditionCheckAI_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool PerformConditionCheckAI_Implementation(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			object item;
			if (ownerController == null)
			{
				item = null;
			}
			else
			{
				UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
				item = val.GetName();
			}
			(string, object) reference = ("Type", item);
			instance.Error((ELogModule)27, (ELogAuthor)116, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		InitTsVariables();
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (charActorComp == null || !((EntityComponent)charActorComp).Valid)
		{
			return false;
		}
		AActor owner = charActorComp.Owner;
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			return false;
		}
		APlayerController playerController = Global.PlayerController;
		if (playerController == null)
		{
			return false;
		}
		if (!owner.WasRecentlyRenderedOnScreen(0.2f))
		{
			DrawDebug(charActorComp, 0.0, 0.0, 0.0, inScreen: false);
			return false;
		}
		if (!ScreenUtils.ProjectActorCapsuleToScreenRect(charActorComp, out var minX, out var minY, out var maxX, out var maxY))
		{
			DrawDebug(charActorComp, 0.0, 0.0, 1.0, inScreen: false);
			return false;
		}
		int num = 0;
		int num2 = 0;
		playerController.GetViewportSize(ref num, ref num2);
		double num3 = Math.Min(maxX, num) - Math.Max(minX, 0.0);
		double num4 = Math.Min(maxY, num2) - Math.Max(minY, 0.0);
		double num5 = ((num3 > 0.0 && num4 > 0.0) ? (num3 * num4) : 0.0);
		double num6 = (maxX - minX) * (maxY - minY);
		double num7;
		bool flag;
		if (num6 <= 0.0)
		{
			num7 = 0.0;
			flag = minX >= 0.0 && minX <= (double)num && minY >= 0.0 && minY <= (double)num2;
		}
		else
		{
			num7 = num5 / num6;
			bool flag2 = num5 / ((double)num * (double)num2) > 0.25;
			flag = (num7 >= (double)TsVisibleRatio) | flag2;
		}
		if (!flag)
		{
			DrawDebug(charActorComp, num5, num6, num7, inScreen: false);
			return false;
		}
		DrawDebug(charActorComp, num5, num6, num7, inScreen: true);
		return true;
	}

	private void DrawDebug(CharacterActorComponent charActorComp, double visibleArea, double totalArea, double ratio, bool inScreen)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (TsDebugDraw)
		{
			FLinearColor val = (inScreen ? ColorUtils.LinearGreen : ColorUtils.LinearRed);
			FVectorDouble val2 = charActorComp.ActorLocationProxy.ToUeVector(false);
			double num = charActorComp.ScaledRadius;
			double num2 = charActorComp.ScaledHalfHeight;
			UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)GlobalData.World, val2, new FVectorDouble(num, num, num2), val, charActorComp.ActorRotation, 0f, 2f);
			UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, val2, $"Ratio={ratio:F2} Vis={visibleArea:F0}/{totalArea:F0}", (AActor)null, (Nullable)val, 0f);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("State", inScreen ? "Passed" : "OutOfScreen");
			buffer[1] = ("VisibleArea", visibleArea);
			buffer[2] = ("TotalArea", totalArea);
			buffer[3] = ("Ratio", ratio);
			buffer[4] = ("Threshold", TsVisibleRatio);
			instance.Info((ELogModule)27, (ELogAuthor)116, "TsDecoratorCheckInPlayerView 判定", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckInPlayerView.TsDecoratorCheckInPlayerView_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsDecoratorCheckInPlayerView()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsDecoratorCheckInPlayerView(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsDecoratorCheckInPlayerView(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_PerformConditionCheckAI_Implementation(__PerformConditionCheckAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__PerformConditionCheckAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__PerformConditionCheckAI_FunctionParams)__Params).ControlledPawn);
		((__PerformConditionCheckAI_FunctionParams)__Params).__Result = PerformConditionCheckAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
