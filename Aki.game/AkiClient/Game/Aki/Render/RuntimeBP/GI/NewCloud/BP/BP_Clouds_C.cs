using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.GI.NewCloud.BP;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/GI/NewCloud/BP/BP_Clouds.BP_Clouds_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_Clouds_C : AKuroCloudsActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __Get_GIParams_FunctionParams
	{
		[FieldOffset(0)]
		public float CurTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __OnLoaded_63FE5E2B437AFAD504FBCAB26242EB8A_FunctionParams
	{
		[FieldOffset(0)]
		public nint Loaded;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __LoadAndSwitch_FunctionParams
	{
		[FieldOffset(0)]
		public byte Asset;

		[FieldOffset(48)]
		public float ChangeSpeed;

		[FieldOffset(52)]
		public bool IsInEditor;

		[FieldOffset(53)]
		public bool IsAudio;

		[FieldOffset(54)]
		public bool InstantHide;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/GI/NewCloud/BP/BP_Clouds.BP_Clouds_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Cloud02;

	internal static int __PropertyOffset_Cloud01;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_Counting;

	internal static int __PropertyOffset_SortNumber;

	private TArray<int>? _SortNumber;

	internal static int __PropertyOffset_CachedAudioEvent2D;

	internal static int __PropertyOffset_IsSkyOcean;

	internal static int __PropertyOffset_SkyOceanAudio;

	internal static int __PropertyOffset_Override_Cloud_Rotation;

	internal static int __PropertyOffset_Cloud_Speed;

	internal static int __PropertyOffset_Cloud_Offset;

	internal static int __PropertyOffset_IsReversed_;

	internal static int __PropertyOffset_ReversedZHeightBias;

	internal static int __PropertyOffset_FeatureLevel;

	internal static int __PropertyOffset_IsHiddenClouds;

	private static nint ___16_革新场域三阶段_NativeFunctionPtr;

	private static nint ___15_革新场域二阶段_NativeFunctionPtr;

	private static nint ___14_革新场域一阶段_NativeFunctionPtr;

	private static nint ___13_能量海_NativeFunctionPtr;

	private static nint ___12_约会地点_NativeFunctionPtr;

	private static nint ___11_水母天空_NativeFunctionPtr;

	private static nint ___10_裂缝天空_NativeFunctionPtr;

	private static nint ___09_新联邦阴天_NativeFunctionPtr;

	private static nint ___08_龙卷风_NativeFunctionPtr;

	private static nint ___07_局部暴流_NativeFunctionPtr;

	private static nint ___06_暴雨季夜晚_NativeFunctionPtr;

	private static nint ___05_暴雨季白天_NativeFunctionPtr;

	private static nint ___04_丰水季夜晚_NativeFunctionPtr;

	private static nint ___03_丰水季白天_NativeFunctionPtr;

	private static nint ___02_枯水季夜晚_NativeFunctionPtr;

	private static nint ___01_枯水季白天_NativeFunctionPtr;

	private static nint ___45_梦境列车星空云_NativeFunctionPtr;

	private static nint ___44_梦境列车星空_NativeFunctionPtr;

	private static nint ___43_梦境列车阴天_NativeFunctionPtr;

	private static nint ___42_梦境列车晴天_NativeFunctionPtr;

	private static nint ___41_金匣冷调_NativeFunctionPtr;

	private static nint ___40_天演幻心二阶段_NativeFunctionPtr;

	private static nint ___39_天演幻心_NativeFunctionPtr;

	private static nint ___38_金匣_NativeFunctionPtr;

	private static nint ___37_水匣_NativeFunctionPtr;

	private static nint ___36_火匣_NativeFunctionPtr;

	private static nint ___35_心湖_NativeFunctionPtr;

	private static nint ___34_天境_NativeFunctionPtr;

	private static nint ___33_地境_NativeFunctionPtr;

	private static nint ___32_人境_NativeFunctionPtr;

	private static nint ___31_梦州特殊2_NativeFunctionPtr;

	private static nint ___30_梦州特殊1_NativeFunctionPtr;

	private static nint ___29_宅邸解谜后_NativeFunctionPtr;

	private static nint ___28_宅邸解谜前_NativeFunctionPtr;

	private static nint ___27_梦州初见_NativeFunctionPtr;

	private static nint ___26_梦州阴天_NativeFunctionPtr;

	private static nint ___25_梦州夜晚_NativeFunctionPtr;

	private static nint ___24_梦州白天_NativeFunctionPtr;

	private static nint ___23_高达Boss三阶_NativeFunctionPtr;

	private static nint ___22_高达Boss一阶_NativeFunctionPtr;

	private static nint ___21_日灵棺解密后_NativeFunctionPtr;

	private static nint ___20_日灵棺解密前_NativeFunctionPtr;

	private static nint ___19_拉海洛初见_NativeFunctionPtr;

	private static nint ___18_星海BOSS三阶_NativeFunctionPtr;

	private static nint ___17_星海BOSS一阶_NativeFunctionPtr;

	private static nint ___16_罗伊初见_NativeFunctionPtr;

	private static nint ___15_罗伊极光_NativeFunctionPtr;

	private static nint ___14_罗伊夜晚_NativeFunctionPtr;

	private static nint ___13_罗伊白天_NativeFunctionPtr;

	private static nint ___24_不渲染BP_Cloud控制的云_NativeFunctionPtr;

	private static nint ___12_梵高_NativeFunctionPtr;

	private static nint ___11_拉海洛阴天_NativeFunctionPtr;

	private static nint ___10_浮光林夜晚_NativeFunctionPtr;

	private static nint ___09_浮光林白天_NativeFunctionPtr;

	private static nint ___08_炉芯领主_NativeFunctionPtr;

	private static nint ___07_炉芯内部_NativeFunctionPtr;

	private static nint ___06_坠落炉芯_NativeFunctionPtr;

	private static nint ___05_星门Boss_NativeFunctionPtr;

	private static nint ___04_磁暴后置_NativeFunctionPtr;

	private static nint ___03_磁暴前置_NativeFunctionPtr;

	private static nint ___02_拉海洛夜晚_NativeFunctionPtr;

	private static nint ___01_拉海落白天_NativeFunctionPtr;

	private static nint ___23_安全点夜晚_NativeFunctionPtr;

	private static nint ___22_安全点白天_NativeFunctionPtr;

	private static nint ___23_穗波阴天_NativeFunctionPtr;

	private static nint ___22_穗波枯山水_NativeFunctionPtr;

	private static nint ___21_穗波夜晚_NativeFunctionPtr;

	private static nint ___20_穗波白天_NativeFunctionPtr;

	private static nint ___21_总督日月同辉_NativeFunctionPtr;

	private static nint ___21_烈阳天气_NativeFunctionPtr;

	private static nint ___20_黑潮风暴加强_NativeFunctionPtr;

	private static nint ___19_黑潮风暴_NativeFunctionPtr;

	private static nint ___18_失亡彼岸_NativeFunctionPtr;

	private static nint ___17_隐海试验场_NativeFunctionPtr;

	private static nint ___16_巡游天国_NativeFunctionPtr;

	private static nint ___15_光路幻境_NativeFunctionPtr;

	private static nint ___14_黑潮内里世界_NativeFunctionPtr;

	private static nint ___13_黑潮内表世界_NativeFunctionPtr;

	private static nint ___12_黑潮侵蚀_NativeFunctionPtr;

	private static nint ___19_狄斯台地月相_NativeFunctionPtr;

	private static nint ___18_狄斯台地受蚀地_NativeFunctionPtr;

	private static nint ___17_狄斯台地烈日天空_NativeFunctionPtr;

	private static nint ___16_狄斯台地日月同辉_NativeFunctionPtr;

	private static nint ___15_狄斯台地夜晚_NativeFunctionPtr;

	private static nint ___14_狄斯台地白天_NativeFunctionPtr;

	private static nint ___13_七丘夜晚_NativeFunctionPtr;

	private static nint ___12_观测塔_NativeFunctionPtr;

	private static nint ___11_尖刺山_NativeFunctionPtr;

	private static nint ___10_残破竞技场_NativeFunctionPtr;

	private static nint ___09_七丘阴天_NativeFunctionPtr;

	private static nint ___08_初见七丘_NativeFunctionPtr;

	private static nint ___07_七丘_NativeFunctionPtr;

	private static nint ___11_颠倒塔流星_NativeFunctionPtr;

	private static nint ___10_颠倒塔夜晚_NativeFunctionPtr;

	private static nint ___09_颠倒塔白天_NativeFunctionPtr;

	private static nint ___08_彩虹天气_NativeFunctionPtr;

	private static nint __CloudMainParamsUpdate_NativeFunctionPtr;

	private static nint ___07_费洛洛出场_NativeFunctionPtr;

	private static nint ___06_金库上解密后_NativeFunctionPtr;

	private static nint ___05_罗墓岛夜晚_NativeFunctionPtr;

	private static nint ___06_黎娜夕塔阴_NativeFunctionPtr;

	private static nint ___04_云海区_NativeFunctionPtr;

	private static nint ___03_槲生半岛解密后_NativeFunctionPtr;

	private static nint ___05_狂欢节_NativeFunctionPtr;

	private static nint __显示云移动范围_NativeFunctionPtr;

	private static nint __关闭云跟随摄像机移动_NativeFunctionPtr;

	private static nint __开启云跟随摄像机移动_NativeFunctionPtr;

	private static nint ___04_金库上层_NativeFunctionPtr;

	private static nint ___03_狄萨莱海脊永夜解密后_NativeFunctionPtr;

	private static nint ___02_狄萨莱海脊永夜解密前_NativeFunctionPtr;

	private static nint ___01_槲生半岛_NativeFunctionPtr;

	private static nint ___02_帕尔米罗墓地_NativeFunctionPtr;

	private static nint ___01_黎娜汐塔_NativeFunctionPtr;

	private static nint ___020黑海岸天气_阴_NativeFunctionPtr;

	private static nint ___019肉鸽月亮05_NativeFunctionPtr;

	private static nint ___018肉鸽月亮04_NativeFunctionPtr;

	private static nint ___017肉鸽月亮03_NativeFunctionPtr;

	private static nint ___016肉鸽月亮02_NativeFunctionPtr;

	private static nint ___015肉鸽月亮01_NativeFunctionPtr;

	private static nint ___014黑海岸夜晚_NativeFunctionPtr;

	private static nint ___08黑海岸下层_NativeFunctionPtr;

	private static nint ___07黑海岸上层_NativeFunctionPtr;

	private static nint __Get_GIParams_NativeFunctionPtr;

	private static nint ___06乘宵山_NativeFunctionPtr;

	private static nint ___05怨鸟泽_NativeFunctionPtr;

	private static nint ___013乘宵山异象_NativeFunctionPtr;

	private static nint ___012夜晚异象_NativeFunctionPtr;

	private static nint ___011黄昏异象_NativeFunctionPtr;

	private static nint ___010阴天异象_NativeFunctionPtr;

	private static nint ___09鸣潮天气_NativeFunctionPtr;

	private static nint ___08漩涡云01_NativeFunctionPtr;

	private static nint ___07无音区05_NativeFunctionPtr;

	private static nint ___06无音区04_NativeFunctionPtr;

	private static nint ___05无音区03_NativeFunctionPtr;

	private static nint ___04无音区02_NativeFunctionPtr;

	private static nint __原画测试用云_NativeFunctionPtr;

	private static nint ___04中曲台地_NativeFunctionPtr;

	private static nint __Hidden_Old_NativeFunctionPtr;

	private static nint ___03无音区01_NativeFunctionPtr;

	private static nint ___02无音区沉寂态_NativeFunctionPtr;

	private static nint ___01登录界面_NativeFunctionPtr;

	private static nint ___03无光之森_NativeFunctionPtr;

	private static nint ___02遗落原乡_NativeFunctionPtr;

	private static nint ___01天城_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __OnLoaded_63FE5E2B437AFAD504FBCAB26242EB8A_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __ChangeCloud_NativeFunctionPtr;

	private static nint __LoadAndSwitch_NativeFunctionPtr;

	public unsafe UChildActorComponent? Cloud02
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UChildActorComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud02));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud02), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UChildActorComponent? Cloud01
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UChildActorComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud01));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud01), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool Counting
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Counting);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Counting) = value;
		}
	}

	public TArray<int> SortNumber
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SortNumber ?? (_SortNumber = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_SortNumber, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(SortNumber, value);
		}
	}

	public unsafe UAkAudioEvent? CachedAudioEvent2D
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedAudioEvent2D));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CachedAudioEvent2D), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool IsSkyOcean
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsSkyOcean);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsSkyOcean) = value;
		}
	}

	public unsafe UAkAudioEvent? SkyOceanAudio
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkyOceanAudio));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkyOceanAudio), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool Override_Cloud_Rotation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Override_Cloud_Rotation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Override_Cloud_Rotation) = value;
		}
	}

	public unsafe float Cloud_Speed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud_Speed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud_Speed) = value;
		}
	}

	public unsafe float Cloud_Offset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud_Offset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Cloud_Offset) = value;
		}
	}

	public unsafe bool IsReversed_
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsReversed_);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsReversed_) = value;
		}
	}

	public unsafe float ReversedZHeightBias
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReversedZHeightBias);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReversedZHeightBias) = value;
		}
	}

	public unsafe KuroFeatureLevel FeatureLevel
	{
		get
		{
			return (KuroFeatureLevel)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_FeatureLevel));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_FeatureLevel) = (sbyte)(int)value;
		}
	}

	public unsafe bool IsHiddenClouds
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHiddenClouds);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsHiddenClouds) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/GI/NewCloud/BP/BP_Clouds.BP_Clouds_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_Clouds_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_Clouds_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void _16_革新场域三阶段()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___16_革新场域三阶段_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _15_革新场域二阶段()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___15_革新场域二阶段_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _14_革新场域一阶段()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___14_革新场域一阶段_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _13_能量海()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___13_能量海_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _12_约会地点()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___12_约会地点_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _11_水母天空()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___11_水母天空_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _10_裂缝天空()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___10_裂缝天空_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _09_新联邦阴天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___09_新联邦阴天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _08_龙卷风()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___08_龙卷风_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _07_局部暴流()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___07_局部暴流_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _06_暴雨季夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___06_暴雨季夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _05_暴雨季白天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___05_暴雨季白天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _04_丰水季夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___04_丰水季夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _03_丰水季白天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___03_丰水季白天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _02_枯水季夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___02_枯水季夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _01_枯水季白天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___01_枯水季白天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _45_梦境列车星空云()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___45_梦境列车星空云_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _44_梦境列车星空()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___44_梦境列车星空_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _43_梦境列车阴天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___43_梦境列车阴天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _42_梦境列车晴天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___42_梦境列车晴天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _41_金匣冷调()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___41_金匣冷调_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _40_天演幻心二阶段()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___40_天演幻心二阶段_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _39_天演幻心()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___39_天演幻心_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _38_金匣()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___38_金匣_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _37_水匣()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___37_水匣_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _36_火匣()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___36_火匣_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _35_心湖()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___35_心湖_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _34_天境()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___34_天境_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _33_地境()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___33_地境_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _32_人境()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___32_人境_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _31_梦州特殊2()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___31_梦州特殊2_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _30_梦州特殊1()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___30_梦州特殊1_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _29_宅邸解谜后()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___29_宅邸解谜后_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _28_宅邸解谜前()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___28_宅邸解谜前_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _27_梦州初见()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___27_梦州初见_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _26_梦州阴天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___26_梦州阴天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _25_梦州夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___25_梦州夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _24_梦州白天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___24_梦州白天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _23_高达Boss三阶()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___23_高达Boss三阶_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _22_高达Boss一阶()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___22_高达Boss一阶_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _21_日灵棺解密后()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___21_日灵棺解密后_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _20_日灵棺解密前()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___20_日灵棺解密前_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _19_拉海洛初见()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___19_拉海洛初见_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _18_星海BOSS三阶()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___18_星海BOSS三阶_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _17_星海BOSS一阶()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___17_星海BOSS一阶_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _16_罗伊初见()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___16_罗伊初见_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _15_罗伊极光()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___15_罗伊极光_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _14_罗伊夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___14_罗伊夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _13_罗伊白天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___13_罗伊白天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _24_不渲染BP_Cloud控制的云()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___24_不渲染BP_Cloud控制的云_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _12_梵高()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___12_梵高_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _11_拉海洛阴天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___11_拉海洛阴天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _10_浮光林夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___10_浮光林夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _09_浮光林白天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___09_浮光林白天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _08_炉芯领主()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___08_炉芯领主_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _07_炉芯内部()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___07_炉芯内部_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _06_坠落炉芯()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___06_坠落炉芯_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _05_星门Boss()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___05_星门Boss_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _04_磁暴后置()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___04_磁暴后置_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _03_磁暴前置()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___03_磁暴前置_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _02_拉海洛夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___02_拉海洛夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _01_拉海落白天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___01_拉海落白天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _23_安全点夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___23_安全点夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _22_安全点白天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___22_安全点白天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _23_穗波阴天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___23_穗波阴天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _22_穗波枯山水()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___22_穗波枯山水_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _21_穗波夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___21_穗波夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _20_穗波白天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___20_穗波白天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _21_总督日月同辉()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___21_总督日月同辉_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _21_烈阳天气()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___21_烈阳天气_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _20_黑潮风暴加强()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___20_黑潮风暴加强_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _19_黑潮风暴()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___19_黑潮风暴_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _18_失亡彼岸()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___18_失亡彼岸_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _17_隐海试验场()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___17_隐海试验场_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _16_巡游天国()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___16_巡游天国_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _15_光路幻境()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___15_光路幻境_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _14_黑潮内里世界()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___14_黑潮内里世界_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _13_黑潮内表世界()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___13_黑潮内表世界_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _12_黑潮侵蚀()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___12_黑潮侵蚀_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _19_狄斯台地月相()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___19_狄斯台地月相_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _18_狄斯台地受蚀地()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___18_狄斯台地受蚀地_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _17_狄斯台地烈日天空()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___17_狄斯台地烈日天空_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _16_狄斯台地日月同辉()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___16_狄斯台地日月同辉_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _15_狄斯台地夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___15_狄斯台地夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _14_狄斯台地白天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___14_狄斯台地白天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _13_七丘夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___13_七丘夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _12_观测塔()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___12_观测塔_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _11_尖刺山()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___11_尖刺山_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _10_残破竞技场()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___10_残破竞技场_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _09_七丘阴天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___09_七丘阴天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _08_初见七丘()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___08_初见七丘_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _07_七丘()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___07_七丘_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _11_颠倒塔流星()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___11_颠倒塔流星_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _10_颠倒塔夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___10_颠倒塔夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _09_颠倒塔白天()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___09_颠倒塔白天_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _08_彩虹天气()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___08_彩虹天气_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CloudMainParamsUpdate()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CloudMainParamsUpdate_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _07_费洛洛出场()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___07_费洛洛出场_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _06_金库上解密后()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___06_金库上解密后_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _05_罗墓岛夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___05_罗墓岛夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _06_黎娜夕塔阴()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___06_黎娜夕塔阴_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _04_云海区()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___04_云海区_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _03_槲生半岛解密后()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___03_槲生半岛解密后_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _05_狂欢节()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___05_狂欢节_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 显示云移动范围()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __显示云移动范围_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 关闭云跟随摄像机移动()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __关闭云跟随摄像机移动_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 开启云跟随摄像机移动()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __开启云跟随摄像机移动_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _04_金库上层()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___04_金库上层_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _03_狄萨莱海脊永夜解密后()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___03_狄萨莱海脊永夜解密后_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _02_狄萨莱海脊永夜解密前()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___02_狄萨莱海脊永夜解密前_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _01_槲生半岛()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___01_槲生半岛_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _02_帕尔米罗墓地()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___02_帕尔米罗墓地_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _01_黎娜汐塔()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___01_黎娜汐塔_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _020黑海岸天气_阴()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___020黑海岸天气_阴_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _019肉鸽月亮05()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___019肉鸽月亮05_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _018肉鸽月亮04()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___018肉鸽月亮04_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _017肉鸽月亮03()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___017肉鸽月亮03_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _016肉鸽月亮02()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___016肉鸽月亮02_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _015肉鸽月亮01()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___015肉鸽月亮01_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _014黑海岸夜晚()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___014黑海岸夜晚_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _08黑海岸下层()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___08黑海岸下层_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _07黑海岸上层()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___07黑海岸上层_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Get_GIParams(float CurTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__Get_GIParams_FunctionParams* ptr = (__Get_GIParams_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Get_GIParams_NativeFunctionPtr), (void*)ptr, 1);
		ptr->CurTime = CurTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Get_GIParams_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void _06乘宵山()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___06乘宵山_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _05怨鸟泽()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___05怨鸟泽_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _013乘宵山异象()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___013乘宵山异象_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _012夜晚异象()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___012夜晚异象_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _011黄昏异象()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___011黄昏异象_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _010阴天异象()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___010阴天异象_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _09鸣潮天气()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___09鸣潮天气_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _08漩涡云01()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___08漩涡云01_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _07无音区05()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___07无音区05_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _06无音区04()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___06无音区04_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _05无音区03()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___05无音区03_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _04无音区02()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___04无音区02_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 原画测试用云()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __原画测试用云_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _04中曲台地()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___04中曲台地_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Hidden_Old()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Hidden_Old_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _03无音区01()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___03无音区01_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _02无音区沉寂态()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___02无音区沉寂态_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _01登录界面()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___01登录界面_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _03无光之森()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___03无光之森_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _02遗落原乡()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___02遗落原乡_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _01天城()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___01天城_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnLoaded_63FE5E2B437AFAD504FBCAB26242EB8A(UObject? Loaded)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__OnLoaded_63FE5E2B437AFAD504FBCAB26242EB8A_FunctionParams* ptr = (__OnLoaded_63FE5E2B437AFAD504FBCAB26242EB8A_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnLoaded_63FE5E2B437AFAD504FBCAB26242EB8A_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Loaded = ((Loaded != null) ? ((UnrealObject)Loaded).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnLoaded_63FE5E2B437AFAD504FBCAB26242EB8A_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void EditorTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EditorTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ChangeCloud()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ChangeCloud_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void LoadAndSwitch(TSoftObjectPtr<UObject> Asset, float ChangeSpeed, bool IsInEditor, bool IsAudio, bool InstantHide)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		__LoadAndSwitch_FunctionParams* ptr = (__LoadAndSwitch_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadAndSwitch_NativeFunctionPtr), (void*)ptr, 1);
		if (Asset != (TSoftObjectPtr<UObject>)null)
		{
			FSoftObjectPtr.NativeCopy((nint)(&ptr->Asset), ((UnrealObject)Asset).NativePtr, 1);
		}
		ptr->ChangeSpeed = ChangeSpeed;
		ptr->IsInEditor = IsInEditor;
		ptr->IsAudio = IsAudio;
		ptr->InstantHide = InstantHide;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __LoadAndSwitch_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadAndSwitch_NativeFunctionPtr), (void*)ptr, 1);
	}

	protected BP_Clouds_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
