using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SVisionCounterAttack.SVisionCounterAttack")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SVisionCounterAttack : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SVisionCounterAttack.SVisionCounterAttack";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_对策动作效果;

	private SCounterAttackEffect? _对策动作效果;

	internal static int __PropertyOffset_被对策者应用BuffID;

	internal static int __PropertyOffset_攻击者应用BuffID;

	internal static int __PropertyOffset_广播对策事件;

	internal static int __PropertyOffset_对策事件ID;

	public SCounterAttackEffect 对策动作效果
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _对策动作效果 ?? (_对策动作效果 = new SCounterAttackEffect(((UnrealObject)this).NativePtr + __PropertyOffset_对策动作效果, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCounterAttackEffect.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_对策动作效果, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe long 被对策者应用BuffID
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_被对策者应用BuffID);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_被对策者应用BuffID) = value;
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

	public unsafe bool 广播对策事件
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_广播对策事件);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_广播对策事件) = value;
		}
	}

	public unsafe int 对策事件ID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_对策事件ID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_对策事件ID) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SVisionCounterAttack.SVisionCounterAttack", ref _ScriptStructPtr));
	}

	public SVisionCounterAttack()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SVisionCounterAttack(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SVisionCounterAttack(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SVisionCounterAttack(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SVisionCounterAttack(Pointer, MemoryOwner);
	}
}
