using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyReSkillByTagCount.TsAnimNotifyReSkillByTagCount_C")]
public class TsAnimNotifyReSkillByTagCount : TsAnimNotifyReSkillEvent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyReSkillByTagCount.TsAnimNotifyReSkillByTagCount_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_层数Tag;

	private static int __PropertyOffset_子弹数组Tag条件;

	private TArray<string>? _子弹数组Tag条件;

	private static int __PropertyOffset_子弹数据名Tag条件;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FGameplayTag 层数Tag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_层数Tag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_层数Tag), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<string> 子弹数组Tag条件
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _子弹数组Tag条件 ?? (_子弹数组Tag条件 = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_子弹数组Tag条件, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string? 子弹数据名Tag条件
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹数据名Tag条件));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹数据名Tag条件), value);
		}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyReSkillByTagCount) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "根据Tag层数添加子弹";
	}

	protected override bool CanCreateBullet(AActor owner, UAnimSequenceBase animation, int index)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		_ = 层数Tag;
		FGameplayTag val = 层数Tag;
		if (StringUtils.IsNothing(((object)val.TagName/*cast due to constrained. prefix*/).ToString()))
		{
			return true;
		}
		BaseTagComponent component = (owner as TsBaseCharacter).GetEntityNoBlueprint().GetComponent<BaseTagComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "动画Character没有Tag组件", new ReadOnlySpan<(string, object)>(("AnimSequence", (object)UKismetSystemLibrary.GetPathName((UObject)(object)animation))));
			return false;
		}
		int tagId = GameplayTagExtensions.TagId(层数Tag);
		if (使用子弹id数组)
		{
			int num = 子弹数组Tag条件.Num();
			if (index < num)
			{
				int tagCount = component.GetTagCount(tagId);
				string stackCountConditionConf = 子弹数组Tag条件.Get(index);
				return BulletUtil.TagStackCountCondition(tagCount, stackCountConditionConf);
			}
			return true;
		}
		int tagCount2 = component.GetTagCount(tagId);
		string stackCountConditionConf2 = 子弹数据名Tag条件;
		return BulletUtil.TagStackCountCondition(tagCount2, stackCountConditionConf2);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyReSkillByTagCount.TsAnimNotifyReSkillByTagCount_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyReSkillByTagCount()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyReSkillByTagCount(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyReSkillByTagCount(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName_Implementation());
	}
}
