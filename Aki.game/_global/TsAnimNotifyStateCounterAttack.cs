using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Tools;
using UnrealEngine;
using UnrealEngine.Extension;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCounterAttack.TsAnimNotifyStateCounterAttack_C")]
public class TsAnimNotifyStateCounterAttack : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private long? AnMessageId;

	private int SkillId;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCounterAttack.TsAnimNotifyStateCounterAttack_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_弹反摄像机预设;

	private static int __PropertyOffset_弹反特效预设;

	private static int __PropertyOffset_弹反设置;

	private SCounterAttack? _弹反设置;

	private static int __PropertyOffset_生成子弹ID;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe CounterAttackCameraData? 弹反摄像机预设
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<CounterAttackCameraData>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_弹反摄像机预设));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_弹反摄像机预设), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe CounterAttackEffectData? 弹反特效预设
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<CounterAttackEffectData>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_弹反特效预设));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_弹反特效预设), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SCounterAttack 弹反设置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _弹反设置 ?? (_弹反设置 = new SCounterAttack(((UnrealObject)this).NativePtr + __PropertyOffset_弹反设置, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCounterAttack.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_弹反设置, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName 生成子弹ID
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_生成子弹ID));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_生成子弹ID), value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCounterAttack) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		Log.Instance.Info((ELogModule)35, (ELogAuthor)21, "CounterAttack Begin", new ReadOnlySpan<(string, object)>(("Owner", (object)owner)));
		if (owner is TsBaseCharacter)
		{
			CharacterActorComponent? characterActorComponent = (owner as TsBaseCharacter).CharacterActorComponent;
			Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			if (val == null || !((ObjectBase)val).Valid)
			{
				return false;
			}
			AnMessageId = val.GetComponent<BaseBuffComponent>()?.CreateAnimNotifyContent(((UnrealUObject)animation).GetName(), ((UKuroAnimNotifyState)this).exportIndex);
			CharacterSkillComponent component = val.GetComponent<CharacterSkillComponent>();
			CharacterHitComponent component2 = val.GetComponent<CharacterHitComponent>();
			if (component == null || !((EntityComponent)component).Valid || component2 == null || !((EntityComponent)component2).Valid)
			{
				return false;
			}
			if ((UnrealScriptStructProxy)(object)弹反设置 == (UnrealScriptStructProxy)null)
			{
				return false;
			}
			component2.SetCounterAttackAnsInfo(AnMessageId, ((UKuroAnimNotifyState)this).exportIndex);
			if (弹反摄像机预设 != null || 弹反特效预设 != null)
			{
				SCounterAttack sCounterAttack = new SCounterAttack
				{
					弹反部位 = 弹反设置.弹反部位,
					无弹反动作效果 = 弹反设置.无弹反动作效果,
					有弹反动作效果 = 弹反设置.有弹反动作效果,
					削韧倍率 = 弹反设置.削韧倍率,
					最大触发距离 = 弹反设置.最大触发距离,
					最大触发夹角 = 弹反设置.最大触发夹角,
					被弹反者应用BuffID = 弹反设置.被弹反者应用BuffID,
					攻击者应用BuffID = 弹反设置.攻击者应用BuffID,
					受击动画忽略Buff检测 = 弹反设置.受击动画忽略Buff检测,
					检测Buff列表 = 弹反设置.检测Buff列表,
					ANS期间被弹反者生效的BuffID = 弹反设置.ANS期间被弹反者生效的BuffID,
					结束事件Tag = 弹反设置.结束事件Tag,
					QTE弹刀忽略角度距离检测 = 弹反设置.QTE弹刀忽略角度距离检测
				};
				if (弹反摄像机预设 != null)
				{
					sCounterAttack.无弹反动作效果.摄像机设置 = 弹反摄像机预设.CameraData;
					sCounterAttack.无弹反动作效果.攻击者顿帧 = 弹反摄像机预设.AttackerTimeScale;
					sCounterAttack.无弹反动作效果.被击者顿帧 = 弹反摄像机预设.VictimTimeScale;
					sCounterAttack.无弹反动作效果.震屏 = 弹反摄像机预设.CameraShake;
					sCounterAttack.有弹反动作效果.摄像机设置 = 弹反摄像机预设.CameraData;
					sCounterAttack.有弹反动作效果.攻击者顿帧 = 弹反摄像机预设.AttackerTimeScale;
					sCounterAttack.有弹反动作效果.被击者顿帧 = 弹反摄像机预设.VictimTimeScale;
					sCounterAttack.有弹反动作效果.震屏 = 弹反摄像机预设.CameraShake;
				}
				if (弹反特效预设 != null)
				{
					sCounterAttack.无弹反动作效果.特效DA = 弹反特效预设.EffectDA;
					sCounterAttack.无弹反动作效果.特效Offset = 弹反特效预设.Offset;
					sCounterAttack.无弹反动作效果.特效Scale = 弹反特效预设.Scale;
					sCounterAttack.有弹反动作效果.特效DA = 弹反特效预设.EffectDA;
					sCounterAttack.有弹反动作效果.特效Offset = 弹反特效预设.Offset;
					sCounterAttack.有弹反动作效果.特效Scale = 弹反特效预设.Scale;
				}
				component2.SetCounterAttackInfo(sCounterAttack);
				component2.SetCounterAttackEndTime(totalDuration);
				GlobalData.BpEventManager?.单位可被弹反时.Broadcast(((ObjectBase)val).Id);
				return true;
			}
			SkillId = component.GetCurrentMontageCorrespondingSkillId();
			component2.SetCounterAttackInfo(弹反设置);
			component2.SetCounterAttackEndTime(totalDuration);
			GlobalData.BpEventManager?.单位可被弹反时.Broadcast(((ObjectBase)val).Id);
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCounterAttack) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Invalid comparison between Unknown and I4
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Invalid comparison between Unknown and I4
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		Log.Instance.Info((ELogModule)35, (ELogAuthor)21, "CounterAttack End", new ReadOnlySpan<(string, object)>(("Owner", (object)owner)));
		if (owner is TsBaseCharacter { CharacterActorComponent: var characterActorComponent } tsBaseCharacter)
		{
			Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			if (val == null || !((ObjectBase)val).Valid)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "CounterAttack End entity not valid", new ReadOnlySpan<(string, object)>(("Owner", (object)tsBaseCharacter)));
				return false;
			}
			CharacterSkillComponent component = val.GetComponent<CharacterSkillComponent>();
			CharacterHitComponent component2 = val.GetComponent<CharacterHitComponent>();
			if (component == null || !((EntityComponent)component).Valid || component2 == null || !((EntityComponent)component2).Valid)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("Owner", tsBaseCharacter);
				buffer[1] = ("SkillComp", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
				buffer[2] = ("HitComp", (component2 != null) ? new bool?(((EntityComponent)component2).Valid) : ((bool?)null));
				instance.Error((ELogModule)35, (ELogAuthor)21, "CounterAttack End skillComp or hitComp not valid", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			bool hadTriggerCounterAttack = component2.HadTriggerCounterAttack;
			component2.CounterAttackEnd();
			if (hadTriggerCounterAttack)
			{
				return true;
			}
			if (FNameUtil.IsNothing(生成子弹ID))
			{
				return false;
			}
			BulletUtil.CreateBulletFromAN(tsBaseCharacter, ((object)生成子弹ID/*cast due to constrained. prefix*/).ToString(), null, SkillId, needSync: false, AnMessageId);
			return true;
		}
		if (FNameUtil.IsNothing(生成子弹ID))
		{
			return false;
		}
		BP_EWorldType worldType = UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldType((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)owner));
		if ((int)worldType != 2 && (int)worldType != 4)
		{
			return false;
		}
		ResourceSystem.Instance.LoadTypeAsync("BPL_BulletPreview", (Action)(() =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			AActor Ret = null;
			BPL_BulletPreview_C.ShowBulletPreview(UKismetSystemLibrary.GetPathName(UKismetSystemLibrary.GetOuterObject((UObject)(object)this)), 生成子弹ID, owner, meshComp, (UObject?)(object)UObjectExtensions.GetWorld((UObject)(object)owner), ref Ret);
		}), "js_undefined");
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCounterAttack) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "弹反配置";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCounterAttack.TsAnimNotifyStateCounterAttack_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateCounterAttack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateCounterAttack(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateCounterAttack(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
