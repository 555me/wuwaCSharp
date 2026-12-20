using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Module.Battle;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyLinkBurst.TsAnimNotifyLinkBurst_C")]
public class TsAnimNotifyLinkBurst : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyLinkBurst.TsAnimNotifyLinkBurst_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_LinkBurstConfig;

	private SLinkBurstNotifyConfig? _LinkBurstConfig;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SLinkBurstNotifyConfig LinkBurstConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _LinkBurstConfig ?? (_LinkBurstConfig = new SLinkBurstNotifyConfig(((UnrealObject)this).NativePtr + __PropertyOffset_LinkBurstConfig, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SLinkBurstNotifyConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_LinkBurstConfig, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_Notify(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyLinkBurst) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
		{
			return K2_Notify_Implementation(meshComp, animation);
		}
		__K2_Notify_FunctionParams* ptr = (__K2_Notify_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_Notify_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_Notify_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_Notify_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_Notify_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		SLinkBurstNotifyConfig linkBurstConfig = LinkBurstConfig;
		if ((UnrealScriptStructProxy)(object)linkBurstConfig == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN未配置Link分屏爆发参数", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!(((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null) is TsBaseCharacter tsBaseCharacter))
		{
			return false;
		}
		if (!CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(CreatureModel.Instance.GetEntityById(tsBaseCharacter.EntityId)))
		{
			return false;
		}
		List<int> roleIds = GetRoleIds(linkBurstConfig);
		if (roleIds == null)
		{
			return false;
		}
		string seqPath = GetSeqPath(linkBurstConfig);
		SLinkBurstSequenceCameraHandoffConfig enableSequenceCameraHandoff = linkBurstConfig.EnableSequenceCameraHandoff;
		bool flag = enableSequenceCameraHandoff.Enable;
		float num = 0f;
		if (flag)
		{
			num = enableSequenceCameraHandoff.Timeout * 1000f;
			if (float.IsNaN(num) || float.IsInfinity(num) || num < 20f || num > 180000f)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)18, "[BattleLink][BattleLinkHandoff]AN相机交接超时时间配置非法，本次不启用相机交接", new ReadOnlySpan<(string, object)>(("timeoutSeconds", (object)enableSequenceCameraHandoff.Timeout)));
				flag = false;
			}
		}
		return BattleLinkController.Instance.PlayAnLinkBurst(roleIds, seqPath, linkBurstConfig.RoleCount, flag, num);
	}

	private List<int>? GetRoleIds(SLinkBurstNotifyConfig config)
	{
		TArray<int> linkCharacterIds = config.LinkCharacterIds;
		int num = linkCharacterIds?.Num() ?? 0;
		if (num == 0)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]AN未配置参与Link的角色", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		List<int> list = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(linkCharacterIds.Get(i));
		}
		return list;
	}

	private string GetSeqPath(SLinkBurstNotifyConfig config)
	{
		TSoftObjectPtr<ULevelSequence> splitScreenSequence = config.SplitScreenSequence;
		if (!ObjectUtils.SoftObjectReferenceValid<ULevelSequence>(splitScreenSequence))
		{
			return string.Empty;
		}
		return ((FSoftObjectPtr)splitScreenSequence).ToAssetPathName();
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
		if (((object)this).GetType() == typeof(TsAnimNotifyLinkBurst) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotify)this).GetNotifyName_Implementation();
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
		return "Link分屏爆发 (纯分屏表现, 必须提前预加载资源)";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyLinkBurst.TsAnimNotifyLinkBurst_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyLinkBurst()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyLinkBurst(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyLinkBurst(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = K2_Notify_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName_Implementation());
	}
}
