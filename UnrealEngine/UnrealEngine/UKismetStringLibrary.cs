using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.KismetStringLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKismetStringLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.KismetStringLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKismetStringLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKismetStringLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static string TrimTrailing(string SourceString)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		string result = FString.ToStringAndDeleteNativePtr(__TrimTrailing_Internal(in SourceString2));
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static string Trim(string SourceString)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		string result = FString.ToStringAndDeleteNativePtr(__Trim_Internal(in SourceString2));
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static string ToUpper(string SourceString)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		string result = FString.ToStringAndDeleteNativePtr(__ToUpper_Internal(in SourceString2));
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static string ToLower(string SourceString)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		string result = FString.ToStringAndDeleteNativePtr(__ToLower_Internal(in SourceString2));
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static string TimeSecondsToString(float InSeconds)
	{
		return FString.ToStringAndDeleteNativePtr(__TimeSecondsToString_Internal(InSeconds));
	}

	public unsafe static bool StartsWith(string SourceString, string InPrefix, ESearchCase SearchCase = ESearchCase.IgnoreCase)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		FString InPrefix2 = FString.AllocTemp(InPrefix);
		bool result = __StartsWith_Internal(in SourceString2, in InPrefix2, SearchCase);
		FString.NativeDestruct(&SourceString2);
		FString.NativeDestruct(&InPrefix2);
		return result;
	}

	public unsafe static bool Split(string SourceString, string InStr, ref string LeftS, ref string RightS, ESearchCase SearchCase = ESearchCase.IgnoreCase, ESearchDir SearchDir = ESearchDir.FromStart)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		FString InStr2 = FString.AllocTemp(InStr);
		FString LeftS2 = FString.AllocTemp(LeftS);
		FString RightS2 = FString.AllocTemp(RightS);
		bool result = __Split_Internal(in SourceString2, in InStr2, ref LeftS2, ref RightS2, SearchCase, SearchDir);
		FString.NativeDestruct(&SourceString2);
		FString.NativeDestruct(&InStr2);
		LeftS = FString.ToString(in LeftS2);
		FString.NativeDestruct(&LeftS2);
		RightS = FString.ToString(in RightS2);
		FString.NativeDestruct(&RightS2);
		return result;
	}

	public unsafe static string RightPad(string SourceString, int ChCount)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		string result = FString.ToStringAndDeleteNativePtr(__RightPad_Internal(in SourceString2, ChCount));
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static string RightChop(string SourceString, int Count)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		string result = FString.ToStringAndDeleteNativePtr(__RightChop_Internal(in SourceString2, Count));
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static string Right(string SourceString, int Count)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		string result = FString.ToStringAndDeleteNativePtr(__Right_Internal(in SourceString2, Count));
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static string Reverse(string SourceString)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		string result = FString.ToStringAndDeleteNativePtr(__Reverse_Internal(in SourceString2));
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static int ReplaceInline(ref string SourceString, string SearchText, string ReplacementText, ESearchCase SearchCase = ESearchCase.IgnoreCase)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		FString SearchText2 = FString.AllocTemp(SearchText);
		FString ReplacementText2 = FString.AllocTemp(ReplacementText);
		int result = __ReplaceInline_Internal(ref SourceString2, in SearchText2, in ReplacementText2, SearchCase);
		SourceString = FString.ToString(in SourceString2);
		FString.NativeDestruct(&SourceString2);
		FString.NativeDestruct(&SearchText2);
		FString.NativeDestruct(&ReplacementText2);
		return result;
	}

	public unsafe static string Replace(string SourceString, string From, string To, ESearchCase SearchCase = ESearchCase.IgnoreCase)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		FString From2 = FString.AllocTemp(From);
		FString To2 = FString.AllocTemp(To);
		string result = FString.ToStringAndDeleteNativePtr(__Replace_Internal(in SourceString2, in From2, in To2, SearchCase));
		FString.NativeDestruct(&SourceString2);
		FString.NativeDestruct(&From2);
		FString.NativeDestruct(&To2);
		return result;
	}

	public unsafe static TArray<string> ParseIntoArray(string SourceString, string Delimiter = " ", bool CullEmptyStrings = true)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		FString Delimiter2 = FString.AllocTemp(Delimiter);
		TArray<string> result = new TArray<string>(__ParseIntoArray_Internal(in SourceString2, in Delimiter2, CullEmptyStrings), null);
		FString.NativeDestruct(&SourceString2);
		FString.NativeDestruct(&Delimiter2);
		return result;
	}

	public unsafe static bool NotEqual_StrStr(string A, string B)
	{
		FString A2 = FString.AllocTemp(A);
		FString B2 = FString.AllocTemp(B);
		bool result = __NotEqual_StrStr_Internal(in A2, in B2);
		FString.NativeDestruct(&A2);
		FString.NativeDestruct(&B2);
		return result;
	}

	public unsafe static bool NotEqual_StriStri(string A, string B)
	{
		FString A2 = FString.AllocTemp(A);
		FString B2 = FString.AllocTemp(B);
		bool result = __NotEqual_StriStri_Internal(in A2, in B2);
		FString.NativeDestruct(&A2);
		FString.NativeDestruct(&B2);
		return result;
	}

	public unsafe static string Mid(string SourceString, int Start, int Count)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		string result = FString.ToStringAndDeleteNativePtr(__Mid_Internal(in SourceString2, Start, Count));
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static bool MatchesWildcard(string SourceString, string Wildcard, ESearchCase SearchCase = ESearchCase.IgnoreCase)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		FString Wildcard2 = FString.AllocTemp(Wildcard);
		bool result = __MatchesWildcard_Internal(in SourceString2, in Wildcard2, SearchCase);
		FString.NativeDestruct(&SourceString2);
		FString.NativeDestruct(&Wildcard2);
		return result;
	}

	public unsafe static int LenInUTF8(string S)
	{
		FString S2 = FString.AllocTemp(S);
		int result = __LenInUTF8_Internal(in S2);
		FString.NativeDestruct(&S2);
		return result;
	}

	public unsafe static int Len(string S)
	{
		FString S2 = FString.AllocTemp(S);
		int result = __Len_Internal(in S2);
		FString.NativeDestruct(&S2);
		return result;
	}

	public unsafe static string LeftPad(string SourceString, int ChCount)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		string result = FString.ToStringAndDeleteNativePtr(__LeftPad_Internal(in SourceString2, ChCount));
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static string LeftChop(string SourceString, int Count)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		string result = FString.ToStringAndDeleteNativePtr(__LeftChop_Internal(in SourceString2, Count));
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static string Left(string SourceString, int Count)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		string result = FString.ToStringAndDeleteNativePtr(__Left_Internal(in SourceString2, Count));
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static string JoinStringArray(in TArray<string>? SourceArray, string Separator = " ")
	{
		FString Separator2 = FString.AllocTemp(Separator);
		string result = FString.ToStringAndDeleteNativePtr(__JoinStringArray_Internal((SourceArray ?? new TArray<string>()).NativePtr, in Separator2));
		FString.NativeDestruct(&Separator2);
		return result;
	}

	public unsafe static bool IsNumeric(string SourceString)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		bool result = __IsNumeric_Internal(in SourceString2);
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static bool IsEmpty(string InString)
	{
		FString InString2 = FString.AllocTemp(InString);
		bool result = __IsEmpty_Internal(in InString2);
		FString.NativeDestruct(&InString2);
		return result;
	}

	public unsafe static string GetSubstring(string SourceString, int StartIndex = 0, int Length = 1)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		string result = FString.ToStringAndDeleteNativePtr(__GetSubstring_Internal(in SourceString2, StartIndex, Length));
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static int GetCharacterAsNumber(string SourceString, int Index = 0)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		int result = __GetCharacterAsNumber_Internal(in SourceString2, Index);
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static TArray<string> GetCharacterArrayFromString(string SourceString)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		TArray<string> result = new TArray<string>(__GetCharacterArrayFromString_Internal(in SourceString2), null);
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static int FindSubstring(string SearchIn, string Substring, bool bUseCase = false, bool bSearchFromEnd = false, int StartPosition = -1)
	{
		FString SearchIn2 = FString.AllocTemp(SearchIn);
		FString Substring2 = FString.AllocTemp(Substring);
		int result = __FindSubstring_Internal(in SearchIn2, in Substring2, bUseCase, bSearchFromEnd, StartPosition);
		FString.NativeDestruct(&SearchIn2);
		FString.NativeDestruct(&Substring2);
		return result;
	}

	public unsafe static bool EqualEqual_StrStr(string A, string B)
	{
		FString A2 = FString.AllocTemp(A);
		FString B2 = FString.AllocTemp(B);
		bool result = __EqualEqual_StrStr_Internal(in A2, in B2);
		FString.NativeDestruct(&A2);
		FString.NativeDestruct(&B2);
		return result;
	}

	public unsafe static bool EqualEqual_StriStri(string A, string B)
	{
		FString A2 = FString.AllocTemp(A);
		FString B2 = FString.AllocTemp(B);
		bool result = __EqualEqual_StriStri_Internal(in A2, in B2);
		FString.NativeDestruct(&A2);
		FString.NativeDestruct(&B2);
		return result;
	}

	public unsafe static bool EndsWith(string SourceString, string InSuffix, ESearchCase SearchCase = ESearchCase.IgnoreCase)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		FString InSuffix2 = FString.AllocTemp(InSuffix);
		bool result = __EndsWith_Internal(in SourceString2, in InSuffix2, SearchCase);
		FString.NativeDestruct(&SourceString2);
		FString.NativeDestruct(&InSuffix2);
		return result;
	}

	public unsafe static string D_Conv_VectorToString(FVectorDouble InVec)
	{
		return FString.ToStringAndDeleteNativePtr(__D_Conv_VectorToString_Internal(InVec));
	}

	public unsafe static string D_Conv_TransformToString(in FTransformDouble InTrans)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FTransformDouble*)num = InTrans;
		return FString.ToStringAndDeleteNativePtr(__D_Conv_TransformToString_Internal(in *(FTransformDouble*)num));
	}

	public unsafe static string D_Conv_FloatToString(double InDouble)
	{
		return FString.ToStringAndDeleteNativePtr(__D_Conv_FloatToString_Internal(InDouble));
	}

	public unsafe static int CullArray(string SourceString, ref TArray<string>? InArray)
	{
		FString SourceString2 = FString.AllocTemp(SourceString);
		int result = __CullArray_Internal(in SourceString2, (InArray ?? new TArray<string>()).NativePtr);
		FString.NativeDestruct(&SourceString2);
		return result;
	}

	public unsafe static string Conv_VectorToString(FVector InVec)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_VectorToString_Internal(InVec));
	}

	public unsafe static string Conv_Vector2dToString(FVector2D InVec)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_Vector2dToString_Internal(InVec));
	}

	public unsafe static string Conv_Vector2dDoubleToString(FVector2DDouble InVec)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_Vector2dDoubleToString_Internal(InVec));
	}

	public unsafe static string Conv_TransformToString(in FTransform InTrans)
	{
		nuint num = (nuint)(((long)stackalloc byte[63] + 15L) & -16);
		*(FTransform*)num = InTrans;
		return FString.ToStringAndDeleteNativePtr(__Conv_TransformToString_Internal(in *(FTransform*)num));
	}

	public unsafe static void Conv_StringToVector2D(string InString, ref FVector2D OutConvertedVector2D, ref bool OutIsValid)
	{
		FString InString2 = FString.AllocTemp(InString);
		fixed (FVector2D* ptr = &OutConvertedVector2D)
		{
			void* ptr2 = ptr;
			fixed (bool* ptr3 = &OutIsValid)
			{
				void* ptr4 = ptr3;
				__Conv_StringToVector2D_Internal(in InString2, ref OutConvertedVector2D, ref OutIsValid);
				FString.NativeDestruct(&InString2);
			}
		}
	}

	public unsafe static void Conv_StringToVector(string InString, ref FVector OutConvertedVector, ref bool OutIsValid)
	{
		FString InString2 = FString.AllocTemp(InString);
		fixed (FVector* ptr = &OutConvertedVector)
		{
			void* ptr2 = ptr;
			fixed (bool* ptr3 = &OutIsValid)
			{
				void* ptr4 = ptr3;
				__Conv_StringToVector_Internal(in InString2, ref OutConvertedVector, ref OutIsValid);
				FString.NativeDestruct(&InString2);
			}
		}
	}

	public unsafe static void Conv_StringToRotator(string InString, ref FRotator OutConvertedRotator, ref bool OutIsValid)
	{
		FString InString2 = FString.AllocTemp(InString);
		fixed (FRotator* ptr = &OutConvertedRotator)
		{
			void* ptr2 = ptr;
			fixed (bool* ptr3 = &OutIsValid)
			{
				void* ptr4 = ptr3;
				__Conv_StringToRotator_Internal(in InString2, ref OutConvertedRotator, ref OutIsValid);
				FString.NativeDestruct(&InString2);
			}
		}
	}

	public unsafe static FName Conv_StringToName(string InString)
	{
		FString InString2 = FString.AllocTemp(InString);
		FName result = __Conv_StringToName_Internal(in InString2);
		FString.NativeDestruct(&InString2);
		return result;
	}

	public unsafe static long Conv_StringToInt64(string InString)
	{
		FString InString2 = FString.AllocTemp(InString);
		long result = __Conv_StringToInt64_Internal(in InString2);
		FString.NativeDestruct(&InString2);
		return result;
	}

	public unsafe static int Conv_StringToInt(string InString)
	{
		FString InString2 = FString.AllocTemp(InString);
		int result = __Conv_StringToInt_Internal(in InString2);
		FString.NativeDestruct(&InString2);
		return result;
	}

	public unsafe static float Conv_StringToFloat(string InString)
	{
		FString InString2 = FString.AllocTemp(InString);
		float result = __Conv_StringToFloat_Internal(in InString2);
		FString.NativeDestruct(&InString2);
		return result;
	}

	public unsafe static void Conv_StringToColor(string InString, ref FLinearColor OutConvertedColor, ref bool OutIsValid)
	{
		FString InString2 = FString.AllocTemp(InString);
		fixed (FLinearColor* ptr = &OutConvertedColor)
		{
			void* ptr2 = ptr;
			fixed (bool* ptr3 = &OutIsValid)
			{
				void* ptr4 = ptr3;
				__Conv_StringToColor_Internal(in InString2, ref OutConvertedColor, ref OutIsValid);
				FString.NativeDestruct(&InString2);
			}
		}
	}

	public unsafe static string Conv_RotatorToString(FRotator InRot)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_RotatorToString_Internal(InRot));
	}

	public unsafe static string Conv_ObjectToString(UObject? InObj)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_ObjectToString_Internal(InObj?.NativePtr ?? IntPtr.Zero));
	}

	public unsafe static string Conv_NameToString(FName InName)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_NameToString_Internal(InName));
	}

	public unsafe static string Conv_MatrixToString(in FMatrix InMatrix)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = InMatrix;
		return FString.ToStringAndDeleteNativePtr(__Conv_MatrixToString_Internal(in *(FMatrix*)num));
	}

	public unsafe static string Conv_IntVectorToString(FIntVector InIntVec)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_IntVectorToString_Internal(InIntVec));
	}

	public unsafe static string Conv_IntToString(int InInt)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_IntToString_Internal(InInt));
	}

	public unsafe static string Conv_IntPointToString(FIntPoint InIntPoint)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_IntPointToString_Internal(InIntPoint));
	}

	public unsafe static string Conv_Int64ToString(long InInt64)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_Int64ToString_Internal(InInt64));
	}

	public unsafe static string Conv_FloatToString(float InFloat)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_FloatToString_Internal(InFloat));
	}

	public unsafe static string Conv_ColorToString(FLinearColor InColor)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_ColorToString_Internal(InColor));
	}

	public unsafe static string Conv_ByteToString(byte InByte)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_ByteToString_Internal(InByte));
	}

	public unsafe static string Conv_BoolToString(bool InBool)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_BoolToString_Internal(InBool));
	}

	public unsafe static bool Contains(string SearchIn, string Substring, bool bUseCase = false, bool bSearchFromEnd = false)
	{
		FString SearchIn2 = FString.AllocTemp(SearchIn);
		FString Substring2 = FString.AllocTemp(Substring);
		bool result = __Contains_Internal(in SearchIn2, in Substring2, bUseCase, bSearchFromEnd);
		FString.NativeDestruct(&SearchIn2);
		FString.NativeDestruct(&Substring2);
		return result;
	}

	public unsafe static string Concat_StrStr(string A, string B)
	{
		FString A2 = FString.AllocTemp(A);
		FString B2 = FString.AllocTemp(B);
		string result = FString.ToStringAndDeleteNativePtr(__Concat_StrStr_Internal(in A2, in B2));
		FString.NativeDestruct(&A2);
		FString.NativeDestruct(&B2);
		return result;
	}

	public unsafe static string BuildString_Vector2d(string AppendTo, string Prefix, FVector2D InVector2d, string Suffix)
	{
		FString AppendTo2 = FString.AllocTemp(AppendTo);
		FString Prefix2 = FString.AllocTemp(Prefix);
		FString Suffix2 = FString.AllocTemp(Suffix);
		string result = FString.ToStringAndDeleteNativePtr(__BuildString_Vector2d_Internal(in AppendTo2, in Prefix2, InVector2d, in Suffix2));
		FString.NativeDestruct(&AppendTo2);
		FString.NativeDestruct(&Prefix2);
		FString.NativeDestruct(&Suffix2);
		return result;
	}

	public unsafe static string BuildString_Vector(string AppendTo, string Prefix, FVector InVector, string Suffix)
	{
		FString AppendTo2 = FString.AllocTemp(AppendTo);
		FString Prefix2 = FString.AllocTemp(Prefix);
		FString Suffix2 = FString.AllocTemp(Suffix);
		string result = FString.ToStringAndDeleteNativePtr(__BuildString_Vector_Internal(in AppendTo2, in Prefix2, InVector, in Suffix2));
		FString.NativeDestruct(&AppendTo2);
		FString.NativeDestruct(&Prefix2);
		FString.NativeDestruct(&Suffix2);
		return result;
	}

	public unsafe static string BuildString_Rotator(string AppendTo, string Prefix, FRotator InRot, string Suffix)
	{
		FString AppendTo2 = FString.AllocTemp(AppendTo);
		FString Prefix2 = FString.AllocTemp(Prefix);
		FString Suffix2 = FString.AllocTemp(Suffix);
		string result = FString.ToStringAndDeleteNativePtr(__BuildString_Rotator_Internal(in AppendTo2, in Prefix2, InRot, in Suffix2));
		FString.NativeDestruct(&AppendTo2);
		FString.NativeDestruct(&Prefix2);
		FString.NativeDestruct(&Suffix2);
		return result;
	}

	public unsafe static string BuildString_Object(string AppendTo, string Prefix, UObject? InObj, string Suffix)
	{
		FString AppendTo2 = FString.AllocTemp(AppendTo);
		FString Prefix2 = FString.AllocTemp(Prefix);
		FString Suffix2 = FString.AllocTemp(Suffix);
		string result = FString.ToStringAndDeleteNativePtr(__BuildString_Object_Internal(in AppendTo2, in Prefix2, InObj?.NativePtr ?? IntPtr.Zero, in Suffix2));
		FString.NativeDestruct(&AppendTo2);
		FString.NativeDestruct(&Prefix2);
		FString.NativeDestruct(&Suffix2);
		return result;
	}

	public unsafe static string BuildString_Name(string AppendTo, string Prefix, FName InName, string Suffix)
	{
		FString AppendTo2 = FString.AllocTemp(AppendTo);
		FString Prefix2 = FString.AllocTemp(Prefix);
		FString Suffix2 = FString.AllocTemp(Suffix);
		string result = FString.ToStringAndDeleteNativePtr(__BuildString_Name_Internal(in AppendTo2, in Prefix2, InName, in Suffix2));
		FString.NativeDestruct(&AppendTo2);
		FString.NativeDestruct(&Prefix2);
		FString.NativeDestruct(&Suffix2);
		return result;
	}

	public unsafe static string BuildString_IntVector(string AppendTo, string Prefix, FIntVector InIntVector, string Suffix)
	{
		FString AppendTo2 = FString.AllocTemp(AppendTo);
		FString Prefix2 = FString.AllocTemp(Prefix);
		FString Suffix2 = FString.AllocTemp(Suffix);
		string result = FString.ToStringAndDeleteNativePtr(__BuildString_IntVector_Internal(in AppendTo2, in Prefix2, InIntVector, in Suffix2));
		FString.NativeDestruct(&AppendTo2);
		FString.NativeDestruct(&Prefix2);
		FString.NativeDestruct(&Suffix2);
		return result;
	}

	public unsafe static string BuildString_Int(string AppendTo, string Prefix, int InInt, string Suffix)
	{
		FString AppendTo2 = FString.AllocTemp(AppendTo);
		FString Prefix2 = FString.AllocTemp(Prefix);
		FString Suffix2 = FString.AllocTemp(Suffix);
		string result = FString.ToStringAndDeleteNativePtr(__BuildString_Int_Internal(in AppendTo2, in Prefix2, InInt, in Suffix2));
		FString.NativeDestruct(&AppendTo2);
		FString.NativeDestruct(&Prefix2);
		FString.NativeDestruct(&Suffix2);
		return result;
	}

	public unsafe static string BuildString_Float(string AppendTo, string Prefix, float InFloat, string Suffix)
	{
		FString AppendTo2 = FString.AllocTemp(AppendTo);
		FString Prefix2 = FString.AllocTemp(Prefix);
		FString Suffix2 = FString.AllocTemp(Suffix);
		string result = FString.ToStringAndDeleteNativePtr(__BuildString_Float_Internal(in AppendTo2, in Prefix2, InFloat, in Suffix2));
		FString.NativeDestruct(&AppendTo2);
		FString.NativeDestruct(&Prefix2);
		FString.NativeDestruct(&Suffix2);
		return result;
	}

	public unsafe static string BuildString_Color(string AppendTo, string Prefix, FLinearColor InColor, string Suffix)
	{
		FString AppendTo2 = FString.AllocTemp(AppendTo);
		FString Prefix2 = FString.AllocTemp(Prefix);
		FString Suffix2 = FString.AllocTemp(Suffix);
		string result = FString.ToStringAndDeleteNativePtr(__BuildString_Color_Internal(in AppendTo2, in Prefix2, InColor, in Suffix2));
		FString.NativeDestruct(&AppendTo2);
		FString.NativeDestruct(&Prefix2);
		FString.NativeDestruct(&Suffix2);
		return result;
	}

	public unsafe static string BuildString_Bool(string AppendTo, string Prefix, bool InBool, string Suffix)
	{
		FString AppendTo2 = FString.AllocTemp(AppendTo);
		FString Prefix2 = FString.AllocTemp(Prefix);
		FString Suffix2 = FString.AllocTemp(Suffix);
		string result = FString.ToStringAndDeleteNativePtr(__BuildString_Bool_Internal(in AppendTo2, in Prefix2, InBool, in Suffix2));
		FString.NativeDestruct(&AppendTo2);
		FString.NativeDestruct(&Prefix2);
		FString.NativeDestruct(&Suffix2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __TrimTrailing_Internal(in FString SourceString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Trim_Internal(in FString SourceString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ToUpper_Internal(in FString SourceString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ToLower_Internal(in FString SourceString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __TimeSecondsToString_Internal(float InSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StartsWith_Internal(in FString SourceString, in FString InPrefix, TEnumAsByte<ESearchCase> SearchCase);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Split_Internal(in FString SourceString, in FString InStr, ref FString LeftS, ref FString RightS, TEnumAsByte<ESearchCase> SearchCase, TEnumAsByte<ESearchDir> SearchDir);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __RightPad_Internal(in FString SourceString, int ChCount);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __RightChop_Internal(in FString SourceString, int Count);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Right_Internal(in FString SourceString, int Count);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Reverse_Internal(in FString SourceString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __ReplaceInline_Internal(ref FString SourceString, in FString SearchText, in FString ReplacementText, TEnumAsByte<ESearchCase> SearchCase);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Replace_Internal(in FString SourceString, in FString From, in FString To, TEnumAsByte<ESearchCase> SearchCase);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ParseIntoArray_Internal(in FString SourceString, in FString Delimiter, bool CullEmptyStrings);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NotEqual_StrStr_Internal(in FString A, in FString B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NotEqual_StriStri_Internal(in FString A, in FString B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Mid_Internal(in FString SourceString, int Start, int Count);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __MatchesWildcard_Internal(in FString SourceString, in FString Wildcard, TEnumAsByte<ESearchCase> SearchCase);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __LenInUTF8_Internal(in FString S);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __Len_Internal(in FString S);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __LeftPad_Internal(in FString SourceString, int ChCount);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __LeftChop_Internal(in FString SourceString, int Count);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Left_Internal(in FString SourceString, int Count);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __JoinStringArray_Internal(nint SourceArray, in FString Separator);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsNumeric_Internal(in FString SourceString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsEmpty_Internal(in FString InString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetSubstring_Internal(in FString SourceString, int StartIndex, int Length);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetCharacterAsNumber_Internal(in FString SourceString, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCharacterArrayFromString_Internal(in FString SourceString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __FindSubstring_Internal(in FString SearchIn, in FString Substring, bool bUseCase, bool bSearchFromEnd, int StartPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_StrStr_Internal(in FString A, in FString B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_StriStri_Internal(in FString A, in FString B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EndsWith_Internal(in FString SourceString, in FString InSuffix, TEnumAsByte<ESearchCase> SearchCase);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __D_Conv_VectorToString_Internal(FVectorDouble InVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __D_Conv_TransformToString_Internal(in FTransformDouble InTrans);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __D_Conv_FloatToString_Internal(double InDouble);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __CullArray_Internal(in FString SourceString, nint InArray);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_VectorToString_Internal(FVector InVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_Vector2dToString_Internal(FVector2D InVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_Vector2dDoubleToString_Internal(FVector2DDouble InVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_TransformToString_Internal(in FTransform InTrans);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Conv_StringToVector2D_Internal(in FString InString, ref FVector2D OutConvertedVector2D, ref bool OutIsValid);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Conv_StringToVector_Internal(in FString InString, ref FVector OutConvertedVector, ref bool OutIsValid);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Conv_StringToRotator_Internal(in FString InString, ref FRotator OutConvertedRotator, ref bool OutIsValid);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __Conv_StringToName_Internal(in FString InString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __Conv_StringToInt64_Internal(in FString InString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __Conv_StringToInt_Internal(in FString InString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Conv_StringToFloat_Internal(in FString InString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Conv_StringToColor_Internal(in FString InString, ref FLinearColor OutConvertedColor, ref bool OutIsValid);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_RotatorToString_Internal(FRotator InRot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_ObjectToString_Internal(nint InObj);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_NameToString_Internal(FName InName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_MatrixToString_Internal(in FMatrix InMatrix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_IntVectorToString_Internal(FIntVector InIntVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_IntToString_Internal(int InInt);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_IntPointToString_Internal(FIntPoint InIntPoint);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_Int64ToString_Internal(long InInt64);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_FloatToString_Internal(float InFloat);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_ColorToString_Internal(FLinearColor InColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_ByteToString_Internal(byte InByte);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_BoolToString_Internal(bool InBool);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Contains_Internal(in FString SearchIn, in FString Substring, bool bUseCase, bool bSearchFromEnd);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Concat_StrStr_Internal(in FString A, in FString B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __BuildString_Vector2d_Internal(in FString AppendTo, in FString Prefix, FVector2D InVector2d, in FString Suffix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __BuildString_Vector_Internal(in FString AppendTo, in FString Prefix, FVector InVector, in FString Suffix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __BuildString_Rotator_Internal(in FString AppendTo, in FString Prefix, FRotator InRot, in FString Suffix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __BuildString_Object_Internal(in FString AppendTo, in FString Prefix, nint InObj, in FString Suffix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __BuildString_Name_Internal(in FString AppendTo, in FString Prefix, FName InName, in FString Suffix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __BuildString_IntVector_Internal(in FString AppendTo, in FString Prefix, FIntVector InIntVector, in FString Suffix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __BuildString_Int_Internal(in FString AppendTo, in FString Prefix, int InInt, in FString Suffix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __BuildString_Float_Internal(in FString AppendTo, in FString Prefix, float InFloat, in FString Suffix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __BuildString_Color_Internal(in FString AppendTo, in FString Prefix, FLinearColor InColor, in FString Suffix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __BuildString_Bool_Internal(in FString AppendTo, in FString Prefix, bool InBool, in FString Suffix);

	static UKismetStringLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.KismetStringLibrary");
	}

	protected UKismetStringLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
