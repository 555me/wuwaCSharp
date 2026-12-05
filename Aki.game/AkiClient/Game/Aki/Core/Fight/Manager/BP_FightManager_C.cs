using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Core.Fight.Manager;

[UnrealObjectPath("/Game/Aki/Core/Fight/Manager/BP_FightManager.BP_FightManager_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_FightManager_C : BP_ManagerBase_C, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __RemoveDebugEntity_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(8)]
		public FString ObjectName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __AddDebugEntity_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(8)]
		public FString ObjectName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 296)]
	protected ref struct __查询受击类型覆盖_FunctionParams
	{
		[FieldOffset(0)]
		public int ID;

		[FieldOffset(8)]
		public byte 受击覆盖;

		[FieldOffset(48)]
		public bool 是否找到;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __站位控制_FunctionParams
	{
		[FieldOffset(0)]
		public byte 怪物数组;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __删除Debug的对象_FunctionParams
	{
		[FieldOffset(0)]
		public nint baseChar;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __添加Debug的对象_FunctionParams
	{
		[FieldOffset(0)]
		public nint baseChar;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __注册BPai_FunctionParams
	{
		[FieldOffset(0)]
		public nint BPAI对象;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __阵营判断_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ECamp> 自身阵营;

		[FieldOffset(1)]
		public TEnumAsByte<ECamp> 目标阵营;

		[FieldOffset(2)]
		public TEnumAsByte<ERelation> 关系;

		[FieldOffset(4)]
		public int 关系整数;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __Tick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public new const string __ObjectPath = "/Game/Aki/Core/Fight/Manager/BP_FightManager.BP_FightManager_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __删除Debug的FightAttribute__DelegateSignature_NativeFunctionPtr;

	public static nint __添加Debug的FightAttribute__DelegateSignature_NativeFunctionPtr;

	public static nint __队伍角色加载完成__DelegateSignature_NativeFunctionPtr;

	public static nint __破白条触发__DelegateSignature_NativeFunctionPtr;

	public static nint __击飞触发__DelegateSignature_NativeFunctionPtr;

	public static nint __三消触发__DelegateSignature_NativeFunctionPtr;

	public static nint __三红触发__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_初始化完成;

	internal static int __PropertyOffset_三消触发;

	private 三消触发? _三消触发;

	internal static int __PropertyOffset_击飞触发;

	private 击飞触发? _击飞触发;

	internal static int __PropertyOffset_破白条触发;

	private 破白条触发? _破白条触发;

	internal static int __PropertyOffset_三红触发;

	private 三红触发? _三红触发;

	internal static int __PropertyOffset_阵营关系数据;

	internal static int __PropertyOffset_队伍角色加载完成;

	private 队伍角色加载完成? _队伍角色加载完成;

	internal static int __PropertyOffset_BPai数组;

	private TMap<int, UObject>? _BPai数组;

	internal static int __PropertyOffset_怪物临时BPAI数组;

	private TArray<UObject>? _怪物临时BPAI数组;

	internal static int __PropertyOffset_场景加载完成;

	internal static int __PropertyOffset_Debug的对象集合;

	private TMap<string, ABaseCharacter>? _Debug的对象集合;

	internal static int __PropertyOffset_添加Debug的FightAttribute;

	private 添加Debug的FightAttribute? _添加Debug的FightAttribute;

	internal static int __PropertyOffset_删除Debug的FightAttribute;

	private 删除Debug的FightAttribute? _删除Debug的FightAttribute;

	internal static int __PropertyOffset_站位怪物数量;

	private TMap<int, int>? _站位怪物数量;

	internal static int __PropertyOffset_受击类型覆盖表;

	internal static int __PropertyOffset_攻击位数量;

	internal static int __PropertyOffset_DebugEntityMap;

	private TMap<string, int>? _DebugEntityMap;

	private static nint __RemoveDebugEntity_NativeFunctionPtr;

	private static nint __AddDebugEntity_NativeFunctionPtr;

	private static nint __查询受击类型覆盖_NativeFunctionPtr;

	private static nint __站位控制_NativeFunctionPtr;

	private static nint __删除Debug的对象_NativeFunctionPtr;

	private static nint __添加Debug的对象_NativeFunctionPtr;

	private static nint __注册BPai_NativeFunctionPtr;

	private static nint __烈度获取所有Actor_NativeFunctionPtr;

	private static nint __烈度返回NPC_NativeFunctionPtr;

	private static nint __阵营判断_NativeFunctionPtr;

	private static nint __战斗初始化_NativeFunctionPtr;

	private static nint __Tick_NativeFunctionPtr;

	private static nint __当阵容加载完成时_NativeFunctionPtr;

	public unsafe bool 初始化完成
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始化完成);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_初始化完成) = value;
		}
	}

	public 三消触发 三消触发
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _三消触发 ?? (_三消触发 = new 三消触发(((UnrealObject)this).NativePtr + __PropertyOffset_三消触发, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_三消触发, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 击飞触发 击飞触发
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _击飞触发 ?? (_击飞触发 = new 击飞触发(((UnrealObject)this).NativePtr + __PropertyOffset_击飞触发, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_击飞触发, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 破白条触发 破白条触发
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _破白条触发 ?? (_破白条触发 = new 破白条触发(((UnrealObject)this).NativePtr + __PropertyOffset_破白条触发, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_破白条触发, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 三红触发 三红触发
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _三红触发 ?? (_三红触发 = new 三红触发(((UnrealObject)this).NativePtr + __PropertyOffset_三红触发, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_三红触发, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public unsafe UDataTable? 阵营关系数据
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_阵营关系数据));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_阵营关系数据), (IUnrealUObject)(object)value);
		}
	}

	public 队伍角色加载完成 队伍角色加载完成
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _队伍角色加载完成 ?? (_队伍角色加载完成 = new 队伍角色加载完成(((UnrealObject)this).NativePtr + __PropertyOffset_队伍角色加载完成, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_队伍角色加载完成, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public TMap<int, UObject> BPai数组
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BPai数组 ?? (_BPai数组 = new TMap<int, UObject>(((UnrealObject)this).NativePtr + __PropertyOffset_BPai数组, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, UObject>(BPai数组, value);
		}
	}

	public TArray<UObject> 怪物临时BPAI数组
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _怪物临时BPAI数组 ?? (_怪物临时BPAI数组 = new TArray<UObject>(((UnrealObject)this).NativePtr + __PropertyOffset_怪物临时BPAI数组, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UObject>(怪物临时BPAI数组, value);
		}
	}

	public unsafe bool 场景加载完成
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_场景加载完成);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_场景加载完成) = value;
		}
	}

	public TMap<string, ABaseCharacter> Debug的对象集合
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Debug的对象集合 ?? (_Debug的对象集合 = new TMap<string, ABaseCharacter>(((UnrealObject)this).NativePtr + __PropertyOffset_Debug的对象集合, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, ABaseCharacter>(Debug的对象集合, value);
		}
	}

	public 添加Debug的FightAttribute 添加Debug的FightAttribute
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _添加Debug的FightAttribute ?? (_添加Debug的FightAttribute = new 添加Debug的FightAttribute(((UnrealObject)this).NativePtr + __PropertyOffset_添加Debug的FightAttribute, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_添加Debug的FightAttribute, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public 删除Debug的FightAttribute 删除Debug的FightAttribute
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _删除Debug的FightAttribute ?? (_删除Debug的FightAttribute = new 删除Debug的FightAttribute(((UnrealObject)this).NativePtr + __PropertyOffset_删除Debug的FightAttribute, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_删除Debug的FightAttribute, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public TMap<int, int> 站位怪物数量
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _站位怪物数量 ?? (_站位怪物数量 = new TMap<int, int>(((UnrealObject)this).NativePtr + __PropertyOffset_站位怪物数量, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, int>(站位怪物数量, value);
		}
	}

	public unsafe UDataTable? 受击类型覆盖表
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_受击类型覆盖表));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_受击类型覆盖表), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int 攻击位数量
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击位数量);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击位数量) = value;
		}
	}

	public TMap<string, int> DebugEntityMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DebugEntityMap ?? (_DebugEntityMap = new TMap<string, int>(((UnrealObject)this).NativePtr + __PropertyOffset_DebugEntityMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, int>(DebugEntityMap, value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Core/Fight/Manager/BP_FightManager.BP_FightManager_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_FightManager_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_FightManager_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void RemoveDebugEntity(int EntityId, string ObjectName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		__RemoveDebugEntity_FunctionParams* ptr = (__RemoveDebugEntity_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RemoveDebugEntity_NativeFunctionPtr), (void*)ptr, 1);
		ptr->EntityId = EntityId;
		FString.CopyFrom((void*)(&ptr->ObjectName), ObjectName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RemoveDebugEntity_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__RemoveDebugEntity_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void AddDebugEntity(int EntityId, string ObjectName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		__AddDebugEntity_FunctionParams* ptr = (__AddDebugEntity_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddDebugEntity_NativeFunctionPtr), (void*)ptr, 1);
		ptr->EntityId = EntityId;
		FString.CopyFrom((void*)(&ptr->ObjectName), ObjectName);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AddDebugEntity_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddDebugEntity_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 查询受击类型覆盖(int ID, ref SHitMapping? 受击覆盖, ref bool 是否找到)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		__查询受击类型覆盖_FunctionParams* ptr = (__查询受击类型覆盖_FunctionParams*)(((long)stackalloc byte[311] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__查询受击类型覆盖_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ID = ID;
		if ((UnrealScriptStructProxy)(object)受击覆盖 != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SHitMapping.StaticStruct(), (nint)(&ptr->受击覆盖), ((UnrealObject)受击覆盖).NativePtr, 1, false);
		}
		ptr->是否找到 = 是否找到;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __查询受击类型覆盖_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)受击覆盖 != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SHitMapping.StaticStruct(), ((UnrealObject)受击覆盖).NativePtr, (nint)(&ptr->受击覆盖), 1, false);
		}
		是否找到 = ptr->是否找到;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__查询受击类型覆盖_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 站位控制(ref TArray<UObject>? 怪物数组)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		__站位控制_FunctionParams* ptr = (__站位控制_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__站位控制_NativeFunctionPtr), (void*)ptr, 1);
		TArray<UObject>? obj = 怪物数组;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<UObject>(obj, (nint)(&ptr->怪物数组));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __站位控制_NativeFunctionPtr, (void*)ptr);
		TArray<UObject>? obj2 = 怪物数组;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->怪物数组));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__站位控制_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 删除Debug的对象(in ABaseCharacter? baseChar)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__删除Debug的对象_FunctionParams* ptr = (__删除Debug的对象_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__删除Debug的对象_NativeFunctionPtr), (void*)ptr, 1);
		ABaseCharacter? obj = baseChar;
		ptr->baseChar = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __删除Debug的对象_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 添加Debug的对象(in ABaseCharacter? baseChar)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__添加Debug的对象_FunctionParams* ptr = (__添加Debug的对象_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__添加Debug的对象_NativeFunctionPtr), (void*)ptr, 1);
		ABaseCharacter? obj = baseChar;
		ptr->baseChar = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __添加Debug的对象_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 注册BPai(UObject? BPAI对象)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__注册BPai_FunctionParams* ptr = (__注册BPai_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__注册BPai_NativeFunctionPtr), (void*)ptr, 1);
		ptr->BPAI对象 = ((BPAI对象 != null) ? ((UnrealObject)BPAI对象).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __注册BPai_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 烈度获取所有Actor()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __烈度获取所有Actor_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 烈度返回NPC()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __烈度返回NPC_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 阵营判断(ECamp 自身阵营, ECamp 目标阵营, ref ERelation 关系, ref int 关系整数)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		__阵营判断_FunctionParams* ptr = (__阵营判断_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__阵营判断_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->自身阵营, TEnumAsByte<ECamp>.op_Implicit(自身阵营));
		Unsafe.Write(&ptr->目标阵营, TEnumAsByte<ECamp>.op_Implicit(目标阵营));
		Unsafe.Write(&ptr->关系, TEnumAsByte<ERelation>.op_Implicit(关系));
		ptr->关系整数 = 关系整数;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __阵营判断_NativeFunctionPtr, (void*)ptr);
		关系 = TEnumAsByte<ERelation>.op_Implicit(ptr->关系);
		关系整数 = ptr->关系整数;
	}

	[SkipLocalsInit]
	public unsafe virtual void 战斗初始化()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __战斗初始化_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Tick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__Tick_FunctionParams* ptr = (__Tick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Tick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Tick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 当阵容加载完成时()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __当阵容加载完成时_NativeFunctionPtr, (void*)null);
	}

	protected BP_FightManager_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
