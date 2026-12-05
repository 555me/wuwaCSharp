using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SCounterAttack.SCounterAttack")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCounterAttack : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SCounterAttack.SCounterAttack";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_弹反部位;

	private TArray<FName>? _弹反部位;

	internal static int __PropertyOffset_无弹反动作效果;

	private SCounterAttackEffect? _无弹反动作效果;

	internal static int __PropertyOffset_有弹反动作效果;

	private SCounterAttackEffect? _有弹反动作效果;

	internal static int __PropertyOffset_削韧倍率;

	internal static int __PropertyOffset_最大触发距离;

	internal static int __PropertyOffset_最大触发夹角;

	internal static int __PropertyOffset_被弹反者应用BuffID;

	internal static int __PropertyOffset_攻击者应用BuffID;

	internal static int __PropertyOffset_受击动画忽略Buff检测;

	internal static int __PropertyOffset_检测Buff列表;

	private TArray<SCounterAttackBuff>? _检测Buff列表;

	internal static int __PropertyOffset_ANS期间被弹反者生效的BuffID;

	internal static int __PropertyOffset_结束事件Tag;

	internal static int __PropertyOffset_QTE弹刀忽略角度距离检测;

	public TArray<FName> 弹反部位
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _弹反部位 ?? (_弹反部位 = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_弹反部位, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(弹反部位, value);
		}
	}

	public SCounterAttackEffect 无弹反动作效果
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _无弹反动作效果 ?? (_无弹反动作效果 = new SCounterAttackEffect(((UnrealObject)this).NativePtr + __PropertyOffset_无弹反动作效果, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCounterAttackEffect.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_无弹反动作效果, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCounterAttackEffect 有弹反动作效果
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _有弹反动作效果 ?? (_有弹反动作效果 = new SCounterAttackEffect(((UnrealObject)this).NativePtr + __PropertyOffset_有弹反动作效果, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCounterAttackEffect.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_有弹反动作效果, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float 削韧倍率
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_削韧倍率);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_削韧倍率) = value;
		}
	}

	public unsafe float 最大触发距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大触发距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大触发距离) = value;
		}
	}

	public unsafe float 最大触发夹角
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大触发夹角);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大触发夹角) = value;
		}
	}

	public unsafe long 被弹反者应用BuffID
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_被弹反者应用BuffID);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_被弹反者应用BuffID) = value;
		}
	}

	public unsafe long 攻击者应用BuffID
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击者应用BuffID);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击者应用BuffID) = value;
		}
	}

	public unsafe bool 受击动画忽略Buff检测
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击动画忽略Buff检测);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击动画忽略Buff检测) = value;
		}
	}

	public TArray<SCounterAttackBuff> 检测Buff列表
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _检测Buff列表 ?? (_检测Buff列表 = new TArray<SCounterAttackBuff>(((UnrealObject)this).NativePtr + __PropertyOffset_检测Buff列表, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SCounterAttackBuff>(检测Buff列表, value);
		}
	}

	public unsafe long ANS期间被弹反者生效的BuffID
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_ANS期间被弹反者生效的BuffID);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_ANS期间被弹反者生效的BuffID) = value;
		}
	}

	public unsafe FGameplayTag 结束事件Tag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_结束事件Tag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_结束事件Tag), value);
		}
	}

	public unsafe bool QTE弹刀忽略角度距离检测
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_QTE弹刀忽略角度距离检测);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_QTE弹刀忽略角度距离检测) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SCounterAttack.SCounterAttack", ref _ScriptStructPtr));
	}

	public SCounterAttack()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCounterAttack(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCounterAttack(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCounterAttack(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCounterAttack(Pointer, MemoryOwner);
	}
}
