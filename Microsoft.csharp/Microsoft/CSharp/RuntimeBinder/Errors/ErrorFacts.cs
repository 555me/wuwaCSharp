using System;

namespace Microsoft.CSharp.RuntimeBinder.Errors;

internal static class ErrorFacts
{
	public static string GetMessage(ErrorCode code)
	{
		return code switch
		{
			ErrorCode.ERR_BadBinaryOps => SR.BadBinaryOps, 
			ErrorCode.ERR_BadIndexLHS => SR.BadIndexLHS, 
			ErrorCode.ERR_BadIndexCount => SR.BadIndexCount, 
			ErrorCode.ERR_BadUnaryOp => SR.BadUnaryOp, 
			ErrorCode.ERR_NoImplicitConv => SR.NoImplicitConv, 
			ErrorCode.ERR_NoExplicitConv => SR.NoExplicitConv, 
			ErrorCode.ERR_ConstOutOfRange => SR.ConstOutOfRange, 
			ErrorCode.ERR_AmbigBinaryOps => SR.AmbigBinaryOps, 
			ErrorCode.ERR_AmbigUnaryOp => SR.AmbigUnaryOp, 
			ErrorCode.ERR_ValueCantBeNull => SR.ValueCantBeNull, 
			ErrorCode.ERR_NoSuchMember => SR.NoSuchMember, 
			ErrorCode.ERR_ObjectRequired => SR.ObjectRequired, 
			ErrorCode.ERR_AmbigCall => SR.AmbigCall, 
			ErrorCode.ERR_BadAccess => SR.BadAccess, 
			ErrorCode.ERR_AssgLvalueExpected => SR.AssgLvalueExpected, 
			ErrorCode.ERR_NoConstructors => SR.NoConstructors, 
			ErrorCode.ERR_PropertyLacksGet => SR.PropertyLacksGet, 
			ErrorCode.ERR_ObjectProhibited => SR.ObjectProhibited, 
			ErrorCode.ERR_AssgReadonly => SR.AssgReadonly, 
			ErrorCode.ERR_AssgReadonlyStatic => SR.AssgReadonlyStatic, 
			ErrorCode.ERR_AssgReadonlyProp => SR.AssgReadonlyProp, 
			ErrorCode.ERR_UnsafeNeeded => SR.UnsafeNeeded, 
			ErrorCode.ERR_BadBoolOp => SR.BadBoolOp, 
			ErrorCode.ERR_MustHaveOpTF => SR.MustHaveOpTF, 
			ErrorCode.ERR_ConstOutOfRangeChecked => SR.ConstOutOfRangeChecked, 
			ErrorCode.ERR_AmbigMember => SR.AmbigMember, 
			ErrorCode.ERR_NoImplicitConvCast => SR.NoImplicitConvCast, 
			ErrorCode.ERR_InaccessibleGetter => SR.InaccessibleGetter, 
			ErrorCode.ERR_InaccessibleSetter => SR.InaccessibleSetter, 
			ErrorCode.ERR_BadArity => SR.BadArity, 
			ErrorCode.ERR_TypeArgsNotAllowed => SR.TypeArgsNotAllowed, 
			ErrorCode.ERR_HasNoTypeVars => SR.HasNoTypeVars, 
			ErrorCode.ERR_NewConstraintNotSatisfied => SR.NewConstraintNotSatisfied, 
			ErrorCode.ERR_GenericConstraintNotSatisfiedRefType => SR.GenericConstraintNotSatisfiedRefType, 
			ErrorCode.ERR_GenericConstraintNotSatisfiedNullableEnum => SR.GenericConstraintNotSatisfiedNullableEnum, 
			ErrorCode.ERR_GenericConstraintNotSatisfiedNullableInterface => SR.GenericConstraintNotSatisfiedNullableInterface, 
			ErrorCode.ERR_GenericConstraintNotSatisfiedValType => SR.GenericConstraintNotSatisfiedValType, 
			ErrorCode.ERR_CantInferMethTypeArgs => SR.CantInferMethTypeArgs, 
			ErrorCode.ERR_RefConstraintNotSatisfied => SR.RefConstraintNotSatisfied, 
			ErrorCode.ERR_ValConstraintNotSatisfied => SR.ValConstraintNotSatisfied, 
			ErrorCode.ERR_AmbigUDConv => SR.AmbigUDConv, 
			ErrorCode.ERR_BindToBogus => SR.BindToBogus, 
			ErrorCode.ERR_CantCallSpecialMethod => SR.CantCallSpecialMethod, 
			ErrorCode.ERR_ConvertToStaticClass => SR.ConvertToStaticClass, 
			ErrorCode.ERR_IncrementLvalueExpected => SR.IncrementLvalueExpected, 
			ErrorCode.ERR_BadArgCount => SR.BadArgCount, 
			ErrorCode.ERR_BadArgTypes => SR.BadArgTypes, 
			ErrorCode.ERR_BadProtectedAccess => SR.BadProtectedAccess, 
			ErrorCode.ERR_BindToBogusProp2 => SR.BindToBogusProp2, 
			ErrorCode.ERR_BindToBogusProp1 => SR.BindToBogusProp1, 
			ErrorCode.ERR_BadDelArgCount => SR.BadDelArgCount, 
			ErrorCode.ERR_BadDelArgTypes => SR.BadDelArgTypes, 
			ErrorCode.ERR_BadCtorArgCount => SR.BadCtorArgCount, 
			ErrorCode.ERR_NonInvocableMemberCalled => SR.NonInvocableMemberCalled, 
			ErrorCode.ERR_BadNamedArgument => SR.BadNamedArgument, 
			ErrorCode.ERR_BadNamedArgumentForDelegateInvoke => SR.BadNamedArgumentForDelegateInvoke, 
			ErrorCode.ERR_DuplicateNamedArgument => SR.DuplicateNamedArgument, 
			ErrorCode.ERR_NamedArgumentUsedInPositional => SR.NamedArgumentUsedInPositional, 
			ErrorCode.ERR_BadNonTrailingNamedArgument => SR.BadNonTrailingNamedArgument, 
			ErrorCode.ERR_DynamicBindingComUnsupported => SR.DynamicBindingComUnsupported, 
			_ => null, 
		};
	}

	public static string GetMessage(MessageID id)
	{
		string text = id.ToString();
		return SR.GetResourceString(text, text);
	}
}
