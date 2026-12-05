using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Vision;

[UnrealObjectPath("/Game/Aki/Character/Vision/SVisionData.SVisionData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SVisionData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/Vision/SVisionData.SVisionData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Id;

	internal static int __PropertyOffset_说明;

	internal static int __PropertyOffset_实体配置表Id;

	internal static int __PropertyOffset_类型;

	internal static int __PropertyOffset_技能ID;

	internal static int __PropertyOffset_空中能否释放;

	internal static int __PropertyOffset_出生隐藏;

	internal static int __PropertyOffset_葫芦轨迹子弹列表;

	private TArray<long>? _葫芦轨迹子弹列表;

	internal static int __PropertyOffset_战时是否播放出生动画;

	internal static int __PropertyOffset_生命中Tag;

	private TArray<FGameplayTagContainer>? _生命中Tag;

	internal static int __PropertyOffset_出生Buff;

	private TArray<int>? _出生Buff;

	internal static int __PropertyOffset_出生时给召唤者Buff;

	private TArray<int>? _出生时给召唤者Buff;

	internal static int __PropertyOffset_出生施放主动技能;

	internal static int __PropertyOffset_同步Tags;

	private TArray<FGameplayTag>? _同步Tags;

	internal static int __PropertyOffset_buff是否转移;

	public unsafe int Id
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Id);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Id) = value;
		}
	}

	public unsafe string 说明
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_说明));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_说明), value);
		}
	}

	public unsafe int 实体配置表Id
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_实体配置表Id);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_实体配置表Id) = value;
		}
	}

	public unsafe TEnumAsByte<EVisionType> 类型
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EVisionType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_类型));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_类型), value);
		}
	}

	public unsafe int 技能ID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能ID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能ID) = value;
		}
	}

	public unsafe bool 空中能否释放
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_空中能否释放);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_空中能否释放) = value;
		}
	}

	public unsafe bool 出生隐藏
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生隐藏);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生隐藏) = value;
		}
	}

	public TArray<long> 葫芦轨迹子弹列表
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _葫芦轨迹子弹列表 ?? (_葫芦轨迹子弹列表 = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_葫芦轨迹子弹列表, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(葫芦轨迹子弹列表, value);
		}
	}

	public unsafe bool 战时是否播放出生动画
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_战时是否播放出生动画);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_战时是否播放出生动画) = value;
		}
	}

	public TArray<FGameplayTagContainer> 生命中Tag
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _生命中Tag ?? (_生命中Tag = new TArray<FGameplayTagContainer>(((UnrealObject)this).NativePtr + __PropertyOffset_生命中Tag, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTagContainer>(生命中Tag, value);
		}
	}

	public TArray<int> 出生Buff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _出生Buff ?? (_出生Buff = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_出生Buff, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(出生Buff, value);
		}
	}

	public TArray<int> 出生时给召唤者Buff
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _出生时给召唤者Buff ?? (_出生时给召唤者Buff = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_出生时给召唤者Buff, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(出生时给召唤者Buff, value);
		}
	}

	public unsafe FName 出生施放主动技能
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生施放主动技能));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_出生施放主动技能), value);
		}
	}

	public TArray<FGameplayTag> 同步Tags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _同步Tags ?? (_同步Tags = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_同步Tags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(同步Tags, value);
		}
	}

	public unsafe bool buff是否转移
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_buff是否转移);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_buff是否转移) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/Vision/SVisionData.SVisionData", ref _ScriptStructPtr));
	}

	public SVisionData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SVisionData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SVisionData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SVisionData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SVisionData(Pointer, MemoryOwner);
	}
}
