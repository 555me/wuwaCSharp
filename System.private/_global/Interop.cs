using System;
using System.Buffers;
using System.CodeDom.Compiler;
using System.Diagnostics.Tracing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading;
using Internal.Win32.SafeHandles;
using Microsoft.Win32.SafeHandles;

internal static class Interop
{
	internal static class Globalization
	{
		internal enum ResultCode
		{
			Success,
			UnknownError,
			InsufficientBuffer,
			OutOfMemory,
			InvalidCodePoint
		}

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetCalendars", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int GetCalendars(string localeName, CalendarId[] calendars, int calendarsCapacity)
		{
			int result;
			fixed (CalendarId* ptr = &ArrayMarshaller<CalendarId, CalendarId>.ManagedToUnmanagedIn.GetPinnableReference(calendars))
			{
				void* _calendars_native = ptr;
				fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(localeName))
				{
					void* _localeName_native = ptr2;
					result = __PInvoke((ushort*)_localeName_native, (CalendarId*)_calendars_native, calendarsCapacity);
				}
			}
			return result;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetCalendars", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __localeName_native, CalendarId* __calendars_native, int __calendarsCapacity_native);
		}

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetCalendarInfo", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ResultCode GetCalendarInfo(string localeName, CalendarId calendarId, CalendarDataType calendarDataType, char* result, int resultCapacity)
		{
			ResultCode result2;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(localeName))
			{
				void* _localeName_native = ptr;
				result2 = __PInvoke((ushort*)_localeName_native, calendarId, calendarDataType, result, resultCapacity);
			}
			return result2;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetCalendarInfo", ExactSpelling = true)]
			unsafe static extern ResultCode __PInvoke(ushort* __localeName_native, CalendarId __calendarId_native, CalendarDataType __calendarDataType_native, char* __result_native, int __resultCapacity_native);
		}

		internal unsafe static bool EnumCalendarInfo(delegate* unmanaged<char*, nint, void> callback, string localeName, CalendarId calendarId, CalendarDataType calendarDataType, nint context)
		{
			return EnumCalendarInfo((nint)callback, localeName, calendarId, calendarDataType, context);
		}

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_EnumCalendarInfo", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private unsafe static bool EnumCalendarInfo(nint callback, string localeName, CalendarId calendarId, CalendarDataType calendarDataType, nint context)
		{
			int num;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(localeName))
			{
				void* _localeName_native = ptr;
				num = __PInvoke(callback, (ushort*)_localeName_native, calendarId, calendarDataType, context);
			}
			return num != 0;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_EnumCalendarInfo", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __callback_native, ushort* __localeName_native, CalendarId __calendarId_native, CalendarDataType __calendarDataType_native, nint __context_native);
		}

		[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetLatestJapaneseEra", ExactSpelling = true)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetLatestJapaneseEra")]
		internal static extern int GetLatestJapaneseEra();

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetJapaneseEraStartDate")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetJapaneseEraStartDate(int era, out int startYear, out int startMonth, out int startDay)
		{
			startYear = 0;
			startMonth = 0;
			startDay = 0;
			int num;
			fixed (int* _startDay_native = &startDay)
			{
				fixed (int* _startMonth_native = &startMonth)
				{
					fixed (int* _startYear_native = &startYear)
					{
						num = __PInvoke(era, _startYear_native, _startMonth_native, _startDay_native);
					}
				}
			}
			return num != 0;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetJapaneseEraStartDate", ExactSpelling = true)]
			unsafe static extern int __PInvoke(int __era_native, int* __startYear_native, int* __startMonth_native, int* __startDay_native);
		}

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_ChangeCase", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static void ChangeCase(char* src, int srcLen, char* dstBuffer, int dstBufferCapacity, [MarshalAs(UnmanagedType.Bool)] bool bToUpper)
		{
			int _bToUpper_native = (bToUpper ? 1 : 0);
			__PInvoke(src, srcLen, dstBuffer, dstBufferCapacity, _bToUpper_native);
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_ChangeCase", ExactSpelling = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			unsafe static extern void __PInvoke(char* __src_native, int __srcLen_native, char* __dstBuffer_native, int __dstBufferCapacity_native, int __bToUpper_native);
		}

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_ChangeCaseInvariant", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static void ChangeCaseInvariant(char* src, int srcLen, char* dstBuffer, int dstBufferCapacity, [MarshalAs(UnmanagedType.Bool)] bool bToUpper)
		{
			int _bToUpper_native = (bToUpper ? 1 : 0);
			__PInvoke(src, srcLen, dstBuffer, dstBufferCapacity, _bToUpper_native);
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_ChangeCaseInvariant", ExactSpelling = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			unsafe static extern void __PInvoke(char* __src_native, int __srcLen_native, char* __dstBuffer_native, int __dstBufferCapacity_native, int __bToUpper_native);
		}

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_ChangeCaseTurkish", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static void ChangeCaseTurkish(char* src, int srcLen, char* dstBuffer, int dstBufferCapacity, [MarshalAs(UnmanagedType.Bool)] bool bToUpper)
		{
			int _bToUpper_native = (bToUpper ? 1 : 0);
			__PInvoke(src, srcLen, dstBuffer, dstBufferCapacity, _bToUpper_native);
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_ChangeCaseTurkish", ExactSpelling = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			unsafe static extern void __PInvoke(char* __src_native, int __srcLen_native, char* __dstBuffer_native, int __dstBufferCapacity_native, int __bToUpper_native);
		}

		[DllImport("System.Globalization.Native", CharSet = CharSet.Unicode, EntryPoint = "GlobalizationNative_InitOrdinalCasingPage", ExactSpelling = true)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_InitOrdinalCasingPage", StringMarshalling = StringMarshalling.Utf16)]
		internal unsafe static extern void InitOrdinalCasingPage(int pageNumber, char* pTarget);

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetSortHandle", StringMarshalling = StringMarshalling.Utf8)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static ResultCode GetSortHandle(string localeName, out nint sortHandle)
		{
			sortHandle = 0;
			ResultCode resultCode = ResultCode.Success;
			scoped Utf8StringMarshaller.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				Span<byte> buffer = stackalloc byte[256];
				managedToUnmanagedIn.FromManaged(localeName, buffer);
				fixed (nint* _sortHandle_native = &sortHandle)
				{
					return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), _sortHandle_native);
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetSortHandle", ExactSpelling = true)]
			unsafe static extern ResultCode __PInvoke(byte* __localeName_native, nint* __sortHandle_native);
		}

		[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_CloseSortHandle", ExactSpelling = true)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_CloseSortHandle")]
		internal static extern void CloseSortHandle(nint handle);

		[DllImport("System.Globalization.Native", CharSet = CharSet.Unicode, EntryPoint = "GlobalizationNative_CompareString", ExactSpelling = true)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_CompareString", StringMarshalling = StringMarshalling.Utf16)]
		internal unsafe static extern int CompareString(nint sortHandle, char* lpStr1, int cwStr1Len, char* lpStr2, int cwStr2Len, CompareOptions options);

		[DllImport("System.Globalization.Native", CharSet = CharSet.Unicode, EntryPoint = "GlobalizationNative_IndexOf", ExactSpelling = true)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_IndexOf", StringMarshalling = StringMarshalling.Utf16)]
		internal unsafe static extern int IndexOf(nint sortHandle, char* target, int cwTargetLength, char* pSource, int cwSourceLength, CompareOptions options, int* matchLengthPtr);

		[DllImport("System.Globalization.Native", CharSet = CharSet.Unicode, EntryPoint = "GlobalizationNative_LastIndexOf", ExactSpelling = true)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_LastIndexOf", StringMarshalling = StringMarshalling.Utf16)]
		internal unsafe static extern int LastIndexOf(nint sortHandle, char* target, int cwTargetLength, char* pSource, int cwSourceLength, CompareOptions options, int* matchLengthPtr);

		[MethodImpl(MethodImplOptions.NoInlining)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_StartsWith", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool StartsWith(nint sortHandle, char* target, int cwTargetLength, char* source, int cwSourceLength, CompareOptions options, int* matchedLength)
		{
			return __PInvoke(sortHandle, target, cwTargetLength, source, cwSourceLength, options, matchedLength) != 0;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_StartsWith", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __sortHandle_native, char* __target_native, int __cwTargetLength_native, char* __source_native, int __cwSourceLength_native, CompareOptions __options_native, int* __matchedLength_native);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_EndsWith", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool EndsWith(nint sortHandle, char* target, int cwTargetLength, char* source, int cwSourceLength, CompareOptions options, int* matchedLength)
		{
			return __PInvoke(sortHandle, target, cwTargetLength, source, cwSourceLength, options, matchedLength) != 0;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_EndsWith", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __sortHandle_native, char* __target_native, int __cwTargetLength_native, char* __source_native, int __cwSourceLength_native, CompareOptions __options_native, int* __matchedLength_native);
		}

		[DllImport("System.Globalization.Native", CharSet = CharSet.Unicode, EntryPoint = "GlobalizationNative_GetSortKey", ExactSpelling = true)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetSortKey", StringMarshalling = StringMarshalling.Utf16)]
		internal unsafe static extern int GetSortKey(nint sortHandle, char* str, int strLength, byte* sortKey, int sortKeyLength, CompareOptions options);

		[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetSortVersion", ExactSpelling = true)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetSortVersion")]
		internal static extern int GetSortVersion(nint sortHandle);

		[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_LoadICU", ExactSpelling = true)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_LoadICU")]
		internal static extern int LoadICU();

		internal static void InitICUFunctions(nint icuuc, nint icuin, ReadOnlySpan<char> version, ReadOnlySpan<char> suffix)
		{
			InitICUFunctions(icuuc, icuin, version.ToString(), (suffix.Length > 0) ? suffix.ToString() : null);
		}

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_InitICUFunctions", StringMarshalling = StringMarshalling.Utf8)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static void InitICUFunctions(nint icuuc, nint icuin, string version, string suffix)
		{
			byte* ptr = default;
			byte* ptr2 = default;
			scoped Utf8StringMarshaller.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			scoped Utf8StringMarshaller.ManagedToUnmanagedIn managedToUnmanagedIn2 = default;
			try
			{
				string managed = suffix;
				Span<byte> buffer = stackalloc byte[256];
				managedToUnmanagedIn.FromManaged(managed, buffer);
				managed = version;
				buffer = stackalloc byte[256];
				managedToUnmanagedIn2.FromManaged(managed, buffer);
				ptr2 = managedToUnmanagedIn.ToUnmanaged();
				ptr = managedToUnmanagedIn2.ToUnmanaged();
				__PInvoke(icuuc, icuin, ptr, ptr2);
			}
			finally
			{
				managedToUnmanagedIn.Free();
				managedToUnmanagedIn2.Free();
			}
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_InitICUFunctions", ExactSpelling = true)]
			unsafe static extern void __PInvoke(nint __icuuc_native, nint __icuin_native, byte* __version_native, byte* __suffix_native);
		}

		[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetICUVersion", ExactSpelling = true)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetICUVersion")]
		internal static extern int GetICUVersion();

		[DllImport("System.Globalization.Native", CharSet = CharSet.Unicode, EntryPoint = "GlobalizationNative_ToAscii", ExactSpelling = true)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_ToAscii", StringMarshalling = StringMarshalling.Utf16)]
		internal unsafe static extern int ToAscii(uint flags, char* src, int srcLen, char* dstBuffer, int dstBufferCapacity);

		[DllImport("System.Globalization.Native", CharSet = CharSet.Unicode, EntryPoint = "GlobalizationNative_ToUnicode", ExactSpelling = true)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_ToUnicode", StringMarshalling = StringMarshalling.Utf16)]
		internal unsafe static extern int ToUnicode(uint flags, char* src, int srcLen, char* dstBuffer, int dstBufferCapacity);

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetLocaleName", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetLocaleName(string localeName, char* value, int valueLength)
		{
			int num;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(localeName))
			{
				void* _localeName_native = ptr;
				num = __PInvoke((ushort*)_localeName_native, value, valueLength);
			}
			return num != 0;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetLocaleName", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __localeName_native, char* __value_native, int __valueLength_native);
		}

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetLocaleInfoString", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetLocaleInfoString(string localeName, uint localeStringData, char* value, int valueLength, string uiLocaleName = null)
		{
			int num;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(uiLocaleName))
			{
				void* _uiLocaleName_native = ptr;
				fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(localeName))
				{
					void* _localeName_native = ptr2;
					num = __PInvoke((ushort*)_localeName_native, localeStringData, value, valueLength, (ushort*)_uiLocaleName_native);
				}
			}
			return num != 0;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetLocaleInfoString", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __localeName_native, uint __localeStringData_native, char* __value_native, int __valueLength_native, ushort* __uiLocaleName_native);
		}

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_IsPredefinedLocale", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool IsPredefinedLocale(string localeName)
		{
			int num;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(localeName))
			{
				void* _localeName_native = ptr;
				num = __PInvoke((ushort*)_localeName_native);
			}
			return num != 0;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_IsPredefinedLocale", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __localeName_native);
		}

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetLocaleTimeFormat", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetLocaleTimeFormat(string localeName, [MarshalAs(UnmanagedType.Bool)] bool shortFormat, char* value, int valueLength)
		{
			int _shortFormat_native = (shortFormat ? 1 : 0);
			int num;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(localeName))
			{
				void* _localeName_native = ptr;
				num = __PInvoke((ushort*)_localeName_native, _shortFormat_native, value, valueLength);
			}
			return num != 0;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetLocaleTimeFormat", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __localeName_native, int __shortFormat_native, char* __value_native, int __valueLength_native);
		}

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetLocaleInfoInt", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetLocaleInfoInt(string localeName, uint localeNumberData, ref int value)
		{
			int num;
			fixed (int* _value_native = &value)
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(localeName))
				{
					void* _localeName_native = ptr;
					num = __PInvoke((ushort*)_localeName_native, localeNumberData, _value_native);
				}
			}
			return num != 0;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetLocaleInfoInt", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __localeName_native, uint __localeNumberData_native, int* __value_native);
		}

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetLocaleInfoGroupingSizes", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetLocaleInfoGroupingSizes(string localeName, uint localeGroupingData, ref int primaryGroupSize, ref int secondaryGroupSize)
		{
			int num;
			fixed (int* _secondaryGroupSize_native = &secondaryGroupSize)
			{
				fixed (int* _primaryGroupSize_native = &primaryGroupSize)
				{
					fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(localeName))
					{
						void* _localeName_native = ptr;
						num = __PInvoke((ushort*)_localeName_native, localeGroupingData, _primaryGroupSize_native, _secondaryGroupSize_native);
					}
				}
			}
			return num != 0;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetLocaleInfoGroupingSizes", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __localeName_native, uint __localeGroupingData_native, int* __primaryGroupSize_native, int* __secondaryGroupSize_native);
		}

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetLocales", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int GetLocales([Out] char[] value, int valueLength)
		{
			int result;
			fixed (char* ptr = &ArrayMarshaller<char, char>.ManagedToUnmanagedIn.GetPinnableReference(value))
			{
				void* _value_native = ptr;
				result = __PInvoke((char*)_value_native, valueLength);
			}
			return result;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_GetLocales", ExactSpelling = true)]
			unsafe static extern int __PInvoke(char* __value_native, int __valueLength_native);
		}

		[DllImport("System.Globalization.Native", CharSet = CharSet.Unicode, EntryPoint = "GlobalizationNative_IsNormalized", ExactSpelling = true)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_IsNormalized", StringMarshalling = StringMarshalling.Utf16)]
		internal unsafe static extern int IsNormalized(NormalizationForm normalizationForm, char* src, int srcLen);

		[DllImport("System.Globalization.Native", CharSet = CharSet.Unicode, EntryPoint = "GlobalizationNative_NormalizeString", ExactSpelling = true)]
		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_NormalizeString", StringMarshalling = StringMarshalling.Utf16)]
		internal unsafe static extern int NormalizeString(NormalizationForm normalizationForm, char* src, int srcLen, char* dstBuffer, int dstBufferCapacity);

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_WindowsIdToIanaId", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int WindowsIdToIanaId(string windowsId, nint region, char* ianaId, int ianaIdLength)
		{
			int result;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(windowsId))
			{
				void* _windowsId_native = ptr;
				result = __PInvoke((ushort*)_windowsId_native, region, ianaId, ianaIdLength);
			}
			return result;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_WindowsIdToIanaId", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __windowsId_native, nint __region_native, char* __ianaId_native, int __ianaIdLength_native);
		}

		[LibraryImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_IanaIdToWindowsId", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int IanaIdToWindowsId(string ianaId, char* windowsId, int windowsIdLength)
		{
			int result;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(ianaId))
			{
				void* _ianaId_native = ptr;
				result = __PInvoke((ushort*)_ianaId_native, windowsId, windowsIdLength);
			}
			return result;
			[DllImport("System.Globalization.Native", EntryPoint = "GlobalizationNative_IanaIdToWindowsId", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __ianaId_native, char* __windowsId_native, int __windowsIdLength_native);
		}
	}

	internal enum BOOL
	{
		FALSE,
		TRUE
	}

	internal static class Kernel32
	{
		internal struct NlsVersionInfoEx
		{
			internal int dwNLSVersionInfoSize;

			internal int dwNLSVersion;

			internal int dwDefinedVersion;

			internal int dwEffectiveId;

			internal Guid guidCustomVersion;
		}

		internal struct OVERLAPPED_ENTRY
		{
			public nuint lpCompletionKey;

			public unsafe NativeOverlapped* lpOverlapped;

			public nuint Internal;

			public uint dwNumberOfBytesTransferred;
		}

		internal struct CONDITION_VARIABLE
		{
			private nint Ptr;
		}

		internal struct BY_HANDLE_FILE_INFORMATION
		{
			internal uint dwFileAttributes;

			internal FILE_TIME ftCreationTime;

			internal FILE_TIME ftLastAccessTime;

			internal FILE_TIME ftLastWriteTime;

			internal uint dwVolumeSerialNumber;

			internal uint nFileSizeHigh;

			internal uint nFileSizeLow;

			internal uint nNumberOfLinks;

			internal uint nFileIndexHigh;

			internal uint nFileIndexLow;
		}

		internal struct CRITICAL_SECTION
		{
			private nint DebugInfo;

			private int LockCount;

			private int RecursionCount;

			private nint OwningThread;

			private nint LockSemaphore;

			private nuint SpinCount;
		}

		internal struct FILE_BASIC_INFO
		{
			internal long CreationTime;

			internal long LastAccessTime;

			internal long LastWriteTime;

			internal long ChangeTime;

			internal uint FileAttributes;
		}

		internal struct FILE_ALLOCATION_INFO
		{
			internal long AllocationSize;
		}

		internal struct FILE_END_OF_FILE_INFO
		{
			internal long EndOfFile;
		}

		internal struct FILE_STANDARD_INFO
		{
			internal long AllocationSize;

			internal long EndOfFile;

			internal uint NumberOfLinks;

			internal BOOL DeletePending;

			internal BOOL Directory;
		}

		internal struct FILE_TIME
		{
			internal uint dwLowDateTime;

			internal uint dwHighDateTime;

			internal long ToTicks()
			{
				return (long)(((ulong)dwHighDateTime << 32) + dwLowDateTime);
			}

			internal DateTimeOffset ToDateTimeOffset()
			{
				return DateTimeOffset.FromFileTime(ToTicks());
			}
		}

		internal enum FINDEX_INFO_LEVELS : uint
		{
			FindExInfoStandard,
			FindExInfoBasic,
			FindExInfoMaxInfoLevel
		}

		internal enum FINDEX_SEARCH_OPS : uint
		{
			FindExSearchNameMatch,
			FindExSearchLimitToDirectories,
			FindExSearchLimitToDevices,
			FindExSearchMaxSearchOp
		}

		internal enum GET_FILEEX_INFO_LEVELS : uint
		{
			GetFileExInfoStandard,
			GetFileExMaxInfoLevel
		}

		internal struct CPINFO
		{
			internal int MaxCharSize;

			internal unsafe fixed byte DefaultChar[2];

			internal unsafe fixed byte LeadByte[12];
		}

		internal struct PROCESS_MEMORY_COUNTERS
		{
			public uint cb;

			public uint PageFaultCount;

			public nuint PeakWorkingSetSize;

			public nuint WorkingSetSize;

			public nuint QuotaPeakPagedPoolUsage;

			public nuint QuotaPagedPoolUsage;

			public nuint QuotaPeakNonPagedPoolUsage;

			public nuint QuotaNonPagedPoolUsage;

			public nuint PagefileUsage;

			public nuint PeakPagefileUsage;
		}

		internal struct MEMORY_BASIC_INFORMATION
		{
			internal unsafe void* BaseAddress;

			internal unsafe void* AllocationBase;

			internal uint AllocationProtect;

			internal nuint RegionSize;

			internal uint State;

			internal uint Protect;

			internal uint Type;
		}

		internal struct MEMORYSTATUSEX
		{
			internal uint dwLength;

			internal uint dwMemoryLoad;

			internal ulong ullTotalPhys;

			internal ulong ullAvailPhys;

			internal ulong ullTotalPageFile;

			internal ulong ullAvailPageFile;

			internal ulong ullTotalVirtual;

			internal ulong ullAvailVirtual;

			internal ulong ullAvailExtendedVirtual;
		}

		internal struct SymbolicLinkReparseBuffer
		{
			internal uint ReparseTag;

			internal ushort ReparseDataLength;

			internal ushort Reserved;

			internal ushort SubstituteNameOffset;

			internal ushort SubstituteNameLength;

			internal ushort PrintNameOffset;

			internal ushort PrintNameLength;

			internal uint Flags;
		}

		internal struct MountPointReparseBuffer
		{
			public uint ReparseTag;

			public ushort ReparseDataLength;

			public ushort Reserved;

			public ushort SubstituteNameOffset;

			public ushort SubstituteNameLength;

			public ushort PrintNameOffset;

			public ushort PrintNameLength;
		}

		internal struct SECURITY_ATTRIBUTES
		{
			internal uint nLength;

			internal unsafe void* lpSecurityDescriptor;

			internal BOOL bInheritHandle;
		}

		internal struct STORAGE_READ_CAPACITY
		{
			internal uint Version;

			internal uint Size;

			internal uint BlockLength;

			internal long NumberOfBlocks;

			internal long DiskLength;
		}

		internal struct SYSTEM_INFO
		{
			internal ushort wProcessorArchitecture;

			internal ushort wReserved;

			internal int dwPageSize;

			internal nint lpMinimumApplicationAddress;

			internal nint lpMaximumApplicationAddress;

			internal nint dwActiveProcessorMask;

			internal int dwNumberOfProcessors;

			internal int dwProcessorType;

			internal int dwAllocationGranularity;

			internal short wProcessorLevel;

			internal short wProcessorRevision;
		}

		internal struct SYSTEMTIME
		{
			internal ushort Year;

			internal ushort Month;

			internal ushort DayOfWeek;

			internal ushort Day;

			internal ushort Hour;

			internal ushort Minute;

			internal ushort Second;

			internal ushort Milliseconds;

			internal bool Equals(in SYSTEMTIME other)
			{
				if (Year == other.Year && Month == other.Month && DayOfWeek == other.DayOfWeek && Day == other.Day && Hour == other.Hour && Minute == other.Minute && Second == other.Second)
				{
					return Milliseconds == other.Milliseconds;
				}
				return false;
			}
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct TIME_DYNAMIC_ZONE_INFORMATION
		{
			internal int Bias;

			internal unsafe fixed char StandardName[32];

			internal SYSTEMTIME StandardDate;

			internal int StandardBias;

			internal unsafe fixed char DaylightName[32];

			internal SYSTEMTIME DaylightDate;

			internal int DaylightBias;

			internal unsafe fixed char TimeZoneKeyName[128];

			internal byte DynamicDaylightTimeDisabled;

			internal unsafe string GetTimeZoneKeyName()
			{
				fixed (char* timeZoneKeyName = TimeZoneKeyName)
				{
					return new string(timeZoneKeyName);
				}
			}
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct TIME_ZONE_INFORMATION
		{
			internal int Bias;

			internal unsafe fixed char StandardName[32];

			internal SYSTEMTIME StandardDate;

			internal int StandardBias;

			internal unsafe fixed char DaylightName[32];

			internal SYSTEMTIME DaylightDate;

			internal int DaylightBias;

			internal unsafe TIME_ZONE_INFORMATION(in TIME_DYNAMIC_ZONE_INFORMATION dtzi)
			{
				fixed (TIME_ZONE_INFORMATION* ptr = &this)
				{
					fixed (TIME_DYNAMIC_ZONE_INFORMATION* ptr2 = &dtzi)
					{
						*ptr = *(TIME_ZONE_INFORMATION*)ptr2;
					}
				}
			}

			internal unsafe string GetStandardName()
			{
				fixed (char* standardName = StandardName)
				{
					return new string(standardName);
				}
			}

			internal unsafe string GetDaylightName()
			{
				fixed (char* daylightName = DaylightName)
				{
					return new string(daylightName);
				}
			}
		}

		internal struct REG_TZI_FORMAT
		{
			internal int Bias;

			internal int StandardBias;

			internal int DaylightBias;

			internal SYSTEMTIME StandardDate;

			internal SYSTEMTIME DaylightDate;

			internal REG_TZI_FORMAT(in TIME_ZONE_INFORMATION tzi)
			{
				Bias = tzi.Bias;
				StandardDate = tzi.StandardDate;
				StandardBias = tzi.StandardBias;
				DaylightDate = tzi.DaylightDate;
				DaylightBias = tzi.DaylightBias;
			}
		}

		internal struct WIN32_FILE_ATTRIBUTE_DATA
		{
			internal int dwFileAttributes;

			internal FILE_TIME ftCreationTime;

			internal FILE_TIME ftLastAccessTime;

			internal FILE_TIME ftLastWriteTime;

			internal uint nFileSizeHigh;

			internal uint nFileSizeLow;

			internal void PopulateFrom(ref WIN32_FIND_DATA findData)
			{
				dwFileAttributes = (int)findData.dwFileAttributes;
				ftCreationTime = findData.ftCreationTime;
				ftLastAccessTime = findData.ftLastAccessTime;
				ftLastWriteTime = findData.ftLastWriteTime;
				nFileSizeHigh = findData.nFileSizeHigh;
				nFileSizeLow = findData.nFileSizeLow;
			}
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct WIN32_FIND_DATA
		{
			internal uint dwFileAttributes;

			internal FILE_TIME ftCreationTime;

			internal FILE_TIME ftLastAccessTime;

			internal FILE_TIME ftLastWriteTime;

			internal uint nFileSizeHigh;

			internal uint nFileSizeLow;

			internal uint dwReserved0;

			internal uint dwReserved1;

			private unsafe fixed char _cFileName[260];

			private unsafe fixed char _cAlternateFileName[14];

			internal unsafe ReadOnlySpan<char> cFileName => MemoryMarshal.CreateReadOnlySpan(in _cFileName[0], 260);
		}

		internal struct PROCESSOR_NUMBER
		{
			public ushort Group;

			public byte Number;

			public byte Reserved;
		}

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		[LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
		internal unsafe static extern int LCIDToLocaleName(int locale, char* pLocaleName, int cchName, uint dwFlags);

		[LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int LocaleNameToLCID(string lpName, uint dwFlags)
		{
			int result;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpName))
			{
				void* _lpName_native = ptr;
				result = __PInvoke((ushort*)_lpName_native, dwFlags);
			}
			return result;
			[DllImport("kernel32.dll", EntryPoint = "LocaleNameToLCID", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __lpName_native, uint __dwFlags_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int LCMapStringEx(string lpLocaleName, uint dwMapFlags, char* lpSrcStr, int cchSrc, void* lpDestStr, int cchDest, void* lpVersionInformation, void* lpReserved, nint sortHandle)
		{
			int result;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpLocaleName))
			{
				void* _lpLocaleName_native = ptr;
				Marshal.SetLastSystemError(0);
				result = __PInvoke((ushort*)_lpLocaleName_native, dwMapFlags, lpSrcStr, cchSrc, lpDestStr, cchDest, lpVersionInformation, lpReserved, sortHandle);
				lastSystemError = Marshal.GetLastSystemError();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "LCMapStringEx", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __lpLocaleName_native, uint __dwMapFlags_native, char* __lpSrcStr_native, int __cchSrc_native, void* __lpDestStr_native, int __cchDest_native, void* __lpVersionInformation_native, void* __lpReserved_native, nint __sortHandle_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll", EntryPoint = "FindNLSStringEx", SetLastError = false)]
		internal unsafe static extern int FindNLSStringEx(char* lpLocaleName, uint dwFindNLSStringFlags, char* lpStringSource, int cchSource, char* lpStringValue, int cchValue, int* pcchFound, void* lpVersionInformation, void* lpReserved, nint sortHandle);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll", EntryPoint = "CompareStringEx")]
		internal unsafe static extern int CompareStringEx(char* lpLocaleName, uint dwCmpFlags, char* lpString1, int cchCount1, char* lpString2, int cchCount2, void* lpVersionInformation, void* lpReserved, nint lParam);

		[LibraryImport("kernel32.dll", EntryPoint = "CompareStringOrdinal")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int CompareStringOrdinal(char* lpString1, int cchCount1, char* lpString2, int cchCount2, [MarshalAs(UnmanagedType.Bool)] bool bIgnoreCase)
		{
			int _bIgnoreCase_native = (bIgnoreCase ? 1 : 0);
			return __PInvoke(lpString1, cchCount1, lpString2, cchCount2, _bIgnoreCase_native);
			[DllImport("kernel32.dll", EntryPoint = "CompareStringOrdinal", ExactSpelling = true)]
			unsafe static extern int __PInvoke(char* __lpString1_native, int __cchCount1_native, char* __lpString2_native, int __cchCount2_native, int __bIgnoreCase_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll", EntryPoint = "FindStringOrdinal", SetLastError = false)]
		internal unsafe static extern int FindStringOrdinal(uint dwFindStringOrdinalFlags, char* lpStringSource, int cchSource, char* lpStringValue, int cchValue, BOOL bIgnoreCase);

		[LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool IsNLSDefinedString(int Function, uint dwFlags, nint lpVersionInformation, char* lpString, int cchStr)
		{
			return __PInvoke(Function, dwFlags, lpVersionInformation, lpString, cchStr) != 0;
			[DllImport("kernel32.dll", EntryPoint = "IsNLSDefinedString", ExactSpelling = true)]
			unsafe static extern int __PInvoke(int __Function_native, uint __dwFlags_native, nint __lpVersionInformation_native, char* __lpString_native, int __cchStr_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern BOOL GetUserPreferredUILanguages(uint dwFlags, uint* pulNumLanguages, char* pwszLanguagesBuffer, uint* pcchLanguagesBuffer);

		[LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int GetLocaleInfoEx(string lpLocaleName, uint LCType, void* lpLCData, int cchData)
		{
			int result;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpLocaleName))
			{
				void* _lpLocaleName_native = ptr;
				result = __PInvoke((ushort*)_lpLocaleName_native, LCType, lpLCData, cchData);
			}
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetLocaleInfoEx", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __lpLocaleName_native, uint __LCType_native, void* __lpLCData_native, int __cchData_native);
		}

		[LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool EnumSystemLocalesEx(delegate* unmanaged<char*, uint, void*, BOOL> lpLocaleEnumProcEx, uint dwFlags, void* lParam, nint reserved)
		{
			return __PInvoke(lpLocaleEnumProcEx, dwFlags, lParam, reserved) != 0;
			[DllImport("kernel32.dll", EntryPoint = "EnumSystemLocalesEx", ExactSpelling = true)]
			unsafe static extern int __PInvoke(delegate* unmanaged<char*, uint, void*, BOOL> __lpLocaleEnumProcEx_native, uint __dwFlags_native, void* __lParam_native, nint __reserved_native);
		}

		[LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool EnumTimeFormatsEx(delegate* unmanaged<char*, void*, BOOL> lpTimeFmtEnumProcEx, string lpLocaleName, uint dwFlags, void* lParam)
		{
			int num;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpLocaleName))
			{
				void* _lpLocaleName_native = ptr;
				num = __PInvoke(lpTimeFmtEnumProcEx, (ushort*)_lpLocaleName_native, dwFlags, lParam);
			}
			return num != 0;
			[DllImport("kernel32.dll", EntryPoint = "EnumTimeFormatsEx", ExactSpelling = true)]
			unsafe static extern int __PInvoke(delegate* unmanaged<char*, void*, BOOL> __lpTimeFmtEnumProcEx_native, ushort* __lpLocaleName_native, uint __dwFlags_native, void* __lParam_native);
		}

		[LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int GetCalendarInfoEx(string lpLocaleName, uint Calendar, nint lpReserved, uint CalType, nint lpCalData, int cchData, out int lpValue)
		{
			lpValue = 0;
			int result;
			fixed (int* _lpValue_native = &lpValue)
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpLocaleName))
				{
					void* _lpLocaleName_native = ptr;
					result = __PInvoke((ushort*)_lpLocaleName_native, Calendar, lpReserved, CalType, lpCalData, cchData, _lpValue_native);
				}
			}
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetCalendarInfoEx", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __lpLocaleName_native, uint __Calendar_native, nint __lpReserved_native, uint __CalType_native, nint __lpCalData_native, int __cchData_native, int* __lpValue_native);
		}

		[LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int GetCalendarInfoEx(string lpLocaleName, uint Calendar, nint lpReserved, uint CalType, nint lpCalData, int cchData, nint lpValue)
		{
			int result;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpLocaleName))
			{
				void* _lpLocaleName_native = ptr;
				result = __PInvoke((ushort*)_lpLocaleName_native, Calendar, lpReserved, CalType, lpCalData, cchData, lpValue);
			}
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetCalendarInfoEx", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __lpLocaleName_native, uint __Calendar_native, nint __lpReserved_native, uint __CalType_native, nint __lpCalData_native, int __cchData_native, nint __lpValue_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal static extern int GetUserGeoID(int geoClass);

		[DllImport("kernel32.dll", EntryPoint = "GetGeoInfoW", ExactSpelling = true)]
		[LibraryImport("kernel32.dll", EntryPoint = "GetGeoInfoW")]
		internal unsafe static extern int GetGeoInfo(int location, int geoType, char* lpGeoData, int cchData, int LangId);

		[LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool EnumCalendarInfoExEx(delegate* unmanaged<char*, uint, nint, void*, BOOL> pCalInfoEnumProcExEx, string lpLocaleName, uint Calendar, string lpReserved, uint CalType, void* lParam)
		{
			int num;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpReserved))
			{
				void* _lpReserved_native = ptr;
				fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(lpLocaleName))
				{
					void* _lpLocaleName_native = ptr2;
					num = __PInvoke(pCalInfoEnumProcExEx, (ushort*)_lpLocaleName_native, Calendar, (ushort*)_lpReserved_native, CalType, lParam);
				}
			}
			return num != 0;
			[DllImport("kernel32.dll", EntryPoint = "EnumCalendarInfoExEx", ExactSpelling = true)]
			unsafe static extern int __PInvoke(delegate* unmanaged<char*, uint, nint, void*, BOOL> __pCalInfoEnumProcExEx_native, ushort* __lpLocaleName_native, uint __Calendar_native, ushort* __lpReserved_native, uint __CalType_native, void* __lParam_native);
		}

		[LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetNLSVersionEx(int function, string localeName, NlsVersionInfoEx* lpVersionInformation)
		{
			int num;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(localeName))
			{
				void* _localeName_native = ptr;
				num = __PInvoke(function, (ushort*)_localeName_native, lpVersionInformation);
			}
			return num != 0;
			[DllImport("kernel32.dll", EntryPoint = "GetNLSVersionEx", ExactSpelling = true)]
			unsafe static extern int __PInvoke(int __function_native, ushort* __localeName_native, NlsVersionInfoEx* __lpVersionInformation_native);
		}

		[LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int ResolveLocaleName(string lpNameToResolve, char* lpLocaleName, int cchLocaleName)
		{
			int result;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpNameToResolve))
			{
				void* _lpNameToResolve_native = ptr;
				result = __PInvoke((ushort*)_lpNameToResolve_native, lpLocaleName, cchLocaleName);
			}
			return result;
			[DllImport("kernel32.dll", EntryPoint = "ResolveLocaleName", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __lpNameToResolve_native, char* __lpLocaleName_native, int __cchLocaleName_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool CancelIoEx(SafeHandle handle, NativeOverlapped* lpOverlapped)
		{
			bool result = false;
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(handle);
				nint _handle_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_handle_native, lpOverlapped);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CancelIoEx", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __handle_native, NativeOverlapped* __lpOverlapped_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool CancelSynchronousIo(SafeThreadHandle hThread)
		{
			bool result = false;
			SafeHandleMarshaller<SafeThreadHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hThread);
				nint _hThread_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_hThread_native);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CancelSynchronousIo", ExactSpelling = true)]
			static extern int __PInvoke(nint __hThread_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static nint CreateIoCompletionPort(nint FileHandle, nint ExistingCompletionPort, nuint CompletionKey, int NumberOfConcurrentThreads)
		{
			Marshal.SetLastSystemError(0);
			nint result = __PInvoke(FileHandle, ExistingCompletionPort, CompletionKey, NumberOfConcurrentThreads);
			Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CreateIoCompletionPort", ExactSpelling = true)]
			static extern nint __PInvoke(nint __FileHandle_native, nint __ExistingCompletionPort_native, nuint __CompletionKey_native, int __NumberOfConcurrentThreads_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool PostQueuedCompletionStatus(nint CompletionPort, uint dwNumberOfBytesTransferred, nuint CompletionKey, nint lpOverlapped)
		{
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(CompletionPort, dwNumberOfBytesTransferred, CompletionKey, lpOverlapped);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "PostQueuedCompletionStatus", ExactSpelling = true)]
			static extern int __PInvoke(nint __CompletionPort_native, uint __dwNumberOfBytesTransferred_native, nuint __CompletionKey_native, nint __lpOverlapped_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetQueuedCompletionStatus(nint CompletionPort, out uint lpNumberOfBytesTransferred, out nuint CompletionKey, out nint lpOverlapped, int dwMilliseconds)
		{
			lpNumberOfBytesTransferred = 0u;
			CompletionKey = 0u;
			lpOverlapped = 0;
			int num;
			int lastSystemError;
			fixed (nint* _lpOverlapped_native = &lpOverlapped)
			{
				fixed (nuint* _CompletionKey_native = &CompletionKey)
				{
					fixed (uint* _lpNumberOfBytesTransferred_native = &lpNumberOfBytesTransferred)
					{
						Marshal.SetLastSystemError(0);
						num = __PInvoke(CompletionPort, _lpNumberOfBytesTransferred_native, _CompletionKey_native, _lpOverlapped_native, dwMilliseconds);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetQueuedCompletionStatus", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __CompletionPort_native, uint* __lpNumberOfBytesTransferred_native, nuint* __CompletionKey_native, nint* __lpOverlapped_native, int __dwMilliseconds_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetQueuedCompletionStatusEx(nint CompletionPort, OVERLAPPED_ENTRY* lpCompletionPortEntries, int ulCount, out int ulNumEntriesRemoved, int dwMilliseconds, [MarshalAs(UnmanagedType.Bool)] bool fAlertable)
		{
			ulNumEntriesRemoved = 0;
			int _fAlertable_native = (fAlertable ? 1 : 0);
			int num;
			int lastSystemError;
			fixed (int* _ulNumEntriesRemoved_native = &ulNumEntriesRemoved)
			{
				Marshal.SetLastSystemError(0);
				num = __PInvoke(CompletionPort, lpCompletionPortEntries, ulCount, _ulNumEntriesRemoved_native, dwMilliseconds, _fAlertable_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetQueuedCompletionStatusEx", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __CompletionPort_native, OVERLAPPED_ENTRY* __lpCompletionPortEntries_native, int __ulCount_native, int* __ulNumEntriesRemoved_native, int __dwMilliseconds_native, int __fAlertable_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern void InitializeConditionVariable(CONDITION_VARIABLE* ConditionVariable);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern void WakeConditionVariable(CONDITION_VARIABLE* ConditionVariable);

		[LibraryImport("kernel32.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool SleepConditionVariableCS(CONDITION_VARIABLE* ConditionVariable, CRITICAL_SECTION* CriticalSection, int dwMilliseconds)
		{
			return __PInvoke(ConditionVariable, CriticalSection, dwMilliseconds) != 0;
			[DllImport("kernel32.dll", EntryPoint = "SleepConditionVariableCS", ExactSpelling = true)]
			unsafe static extern int __PInvoke(CONDITION_VARIABLE* __ConditionVariable_native, CRITICAL_SECTION* __CriticalSection_native, int __dwMilliseconds_native);
		}

		internal static int CopyFile(string src, string dst, bool failIfExists)
		{
			int flags = (failIfExists ? 1 : 0);
			int cancel = 0;
			if (!CopyFileEx(src, dst, IntPtr.Zero, IntPtr.Zero, ref cancel, flags))
			{
				return Marshal.GetLastPInvokeError();
			}
			return 0;
		}

		[LibraryImport("kernel32.dll", EntryPoint = "CopyFileExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private unsafe static bool CopyFileExPrivate(string src, string dst, nint progressRoutine, nint progressData, ref int cancel, int flags)
		{
			int num;
			int lastSystemError;
			fixed (int* _cancel_native = &cancel)
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(dst))
				{
					void* _dst_native = ptr;
					fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(src))
					{
						void* _src_native = ptr2;
						Marshal.SetLastSystemError(0);
						num = __PInvoke((ushort*)_src_native, (ushort*)_dst_native, progressRoutine, progressData, _cancel_native, flags);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CopyFileExW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __src_native, ushort* __dst_native, nint __progressRoutine_native, nint __progressData_native, int* __cancel_native, int __flags_native);
		}

		internal static bool CopyFileEx(string src, string dst, nint progressRoutine, nint progressData, ref int cancel, int flags)
		{
			src = PathInternal.EnsureExtendedPrefixIfNeeded(src);
			dst = PathInternal.EnsureExtendedPrefixIfNeeded(dst);
			return CopyFileExPrivate(src, dst, progressRoutine, progressData, ref cancel, flags);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "CreateDirectoryW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private unsafe static bool CreateDirectoryPrivate(string path, SECURITY_ATTRIBUTES* lpSecurityAttributes)
		{
			int num;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(path))
			{
				void* _path_native = ptr;
				Marshal.SetLastSystemError(0);
				num = __PInvoke((ushort*)_path_native, lpSecurityAttributes);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CreateDirectoryW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __path_native, SECURITY_ATTRIBUTES* __lpSecurityAttributes_native);
		}

		internal unsafe static bool CreateDirectory(string path, SECURITY_ATTRIBUTES* lpSecurityAttributes)
		{
			path = PathInternal.EnsureExtendedPrefix(path);
			return CreateDirectoryPrivate(path, lpSecurityAttributes);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "CreateFileW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static SafeFileHandle CreateFilePrivate(string lpFileName, int dwDesiredAccess, FileShare dwShareMode, SECURITY_ATTRIBUTES* lpSecurityAttributes, FileMode dwCreationDisposition, int dwFlagsAndAttributes, nint hTemplateFile)
		{
			bool flag = false;
			SafeFileHandle result = null;
			nint value = 0;
			SafeHandleMarshaller<SafeFileHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeFileHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpFileName))
				{
					void* _lpFileName_native = ptr;
					Marshal.SetLastSystemError(0);
					value = __PInvoke((ushort*)_lpFileName_native, dwDesiredAccess, dwShareMode, lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile);
					lastSystemError = Marshal.GetLastSystemError();
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CreateFileW", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(ushort* __lpFileName_native, int __dwDesiredAccess_native, FileShare __dwShareMode_native, SECURITY_ATTRIBUTES* __lpSecurityAttributes_native, FileMode __dwCreationDisposition_native, int __dwFlagsAndAttributes_native, nint __hTemplateFile_native);
		}

		internal unsafe static SafeFileHandle CreateFile(string lpFileName, int dwDesiredAccess, FileShare dwShareMode, SECURITY_ATTRIBUTES* lpSecurityAttributes, FileMode dwCreationDisposition, int dwFlagsAndAttributes, nint hTemplateFile)
		{
			lpFileName = PathInternal.EnsureExtendedPrefixIfNeeded(lpFileName);
			return CreateFilePrivate(lpFileName, dwDesiredAccess, dwShareMode, lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile);
		}

		internal unsafe static SafeFileHandle CreateFile(string lpFileName, int dwDesiredAccess, FileShare dwShareMode, FileMode dwCreationDisposition, int dwFlagsAndAttributes)
		{
			lpFileName = PathInternal.EnsureExtendedPrefixIfNeeded(lpFileName);
			return CreateFilePrivate(lpFileName, dwDesiredAccess, dwShareMode, null, dwCreationDisposition, dwFlagsAndAttributes, IntPtr.Zero);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern nint CreateThreadpoolTimer(delegate* unmanaged<void*, void*, void*, void> pfnti, nint pv, nint pcbe);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern nint SetThreadpoolTimer(nint pti, long* pftDueTime, uint msPeriod, uint msWindowLength);

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static SafeThreadPoolIOHandle CreateThreadpoolIo(SafeHandle fl, delegate* unmanaged<nint, nint, nint, uint, nuint, nint, void> pfnio, nint context, nint pcbe)
		{
			bool flag = false;
			SafeThreadPoolIOHandle result = null;
			nint num = 0;
			SafeHandleMarshaller<SafeThreadPoolIOHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeThreadPoolIOHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(fl);
				nint _fl_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				num = __PInvoke(_fl_native, pfnio, context, pcbe);
				lastSystemError = Marshal.GetLastSystemError();
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(num);
				result = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CreateThreadpoolIo", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(nint __fl_native, delegate* unmanaged<nint, nint, nint, uint, nuint, nint, void> __pfnio_native, nint __context_native, nint __pcbe_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal static extern void CloseThreadpoolIo(nint pio);

		[LibraryImport("kernel32.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static void StartThreadpoolIo(SafeThreadPoolIOHandle pio)
		{
			SafeHandleMarshaller<SafeThreadPoolIOHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(pio);
				__PInvoke(managedToUnmanagedIn.ToUnmanaged());
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("kernel32.dll", EntryPoint = "StartThreadpoolIo", ExactSpelling = true)]
			static extern void __PInvoke(nint __pio_native);
		}

		[LibraryImport("kernel32.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static void CancelThreadpoolIo(SafeThreadPoolIOHandle pio)
		{
			SafeHandleMarshaller<SafeThreadPoolIOHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(pio);
				__PInvoke(managedToUnmanagedIn.ToUnmanaged());
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("kernel32.dll", EntryPoint = "CancelThreadpoolIo", ExactSpelling = true)]
			static extern void __PInvoke(nint __pio_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern nint CreateThreadpoolWork(delegate* unmanaged<nint, nint, nint, void> pfnwk, nint pv, nint pcbe);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal static extern void SubmitThreadpoolWork(nint pwk);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal static extern void CloseThreadpoolWork(nint pwk);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern nint CreateThreadpoolWait(delegate* unmanaged<nint, nint, nint, uint, void> pfnwa, nint pv, nint pcbe);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal static extern void SetThreadpoolWait(nint pwa, nint h, nint pftTimeout);

		[LibraryImport("kernel32.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static void WaitForThreadpoolWaitCallbacks(nint pwa, [MarshalAs(UnmanagedType.Bool)] bool fCancelPendingCallbacks)
		{
			int _fCancelPendingCallbacks_native = (fCancelPendingCallbacks ? 1 : 0);
			__PInvoke(pwa, _fCancelPendingCallbacks_native);
			[DllImport("kernel32.dll", EntryPoint = "WaitForThreadpoolWaitCallbacks", ExactSpelling = true)]
			static extern void __PInvoke(nint __pwa_native, int __fCancelPendingCallbacks_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal static extern void CloseThreadpoolWait(nint pwa);

		[LibraryImport("kernel32.dll", EntryPoint = "DeleteFileW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private unsafe static bool DeleteFilePrivate(string path)
		{
			int num;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(path))
			{
				void* _path_native = ptr;
				Marshal.SetLastSystemError(0);
				num = __PInvoke((ushort*)_path_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "DeleteFileW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __path_native);
		}

		internal static bool DeleteFile(string path)
		{
			path = PathInternal.EnsureExtendedPrefixIfNeeded(path);
			return DeleteFilePrivate(path);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "DeleteVolumeMountPointW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool DeleteVolumeMountPointPrivate(string mountPoint)
		{
			int num;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(mountPoint))
			{
				void* _mountPoint_native = ptr;
				Marshal.SetLastSystemError(0);
				num = __PInvoke((ushort*)_mountPoint_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "DeleteVolumeMountPointW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __mountPoint_native);
		}

		internal static bool DeleteVolumeMountPoint(string mountPoint)
		{
			mountPoint = PathInternal.EnsureExtendedPrefixIfNeeded(mountPoint);
			return DeleteVolumeMountPointPrivate(mountPoint);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "CreateFileW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static nint CreateFilePrivate_IntPtr(string lpFileName, int dwDesiredAccess, FileShare dwShareMode, SECURITY_ATTRIBUTES* lpSecurityAttributes, FileMode dwCreationDisposition, int dwFlagsAndAttributes, nint hTemplateFile)
		{
			nint result;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpFileName))
			{
				void* _lpFileName_native = ptr;
				Marshal.SetLastSystemError(0);
				result = __PInvoke((ushort*)_lpFileName_native, dwDesiredAccess, dwShareMode, lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile);
				lastSystemError = Marshal.GetLastSystemError();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CreateFileW", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(ushort* __lpFileName_native, int __dwDesiredAccess_native, FileShare __dwShareMode_native, SECURITY_ATTRIBUTES* __lpSecurityAttributes_native, FileMode __dwCreationDisposition_native, int __dwFlagsAndAttributes_native, nint __hTemplateFile_native);
		}

		internal unsafe static nint CreateFile_IntPtr(string lpFileName, int dwDesiredAccess, FileShare dwShareMode, FileMode dwCreationDisposition, int dwFlagsAndAttributes)
		{
			lpFileName = PathInternal.EnsureExtendedPrefixIfNeeded(lpFileName);
			return CreateFilePrivate_IntPtr(lpFileName, dwDesiredAccess, dwShareMode, null, dwCreationDisposition, dwFlagsAndAttributes, IntPtr.Zero);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "CreateSymbolicLinkW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.U1)]
		private unsafe static bool CreateSymbolicLinkPrivate(string lpSymlinkFileName, string lpTargetFileName, int dwFlags)
		{
			byte b;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpTargetFileName))
			{
				void* _lpTargetFileName_native = ptr;
				fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(lpSymlinkFileName))
				{
					void* _lpSymlinkFileName_native = ptr2;
					Marshal.SetLastSystemError(0);
					b = __PInvoke((ushort*)_lpSymlinkFileName_native, (ushort*)_lpTargetFileName_native, dwFlags);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			bool result = b != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CreateSymbolicLinkW", ExactSpelling = true)]
			unsafe static extern byte __PInvoke(ushort* __lpSymlinkFileName_native, ushort* __lpTargetFileName_native, int __dwFlags_native);
		}

		internal static void CreateSymbolicLink(string symlinkFileName, string targetFileName, bool isDirectory)
		{
			string path = symlinkFileName;
			symlinkFileName = PathInternal.EnsureExtendedPrefixIfNeeded(symlinkFileName);
			targetFileName = PathInternal.EnsureExtendedPrefixIfNeeded(targetFileName);
			int num = 0;
			Version version = Environment.OSVersion.Version;
			if (version.Major >= 11 || (version.Major == 10 && version.Build >= 14972))
			{
				num = 2;
			}
			if (isDirectory)
			{
				num |= 1;
			}
			if (!CreateSymbolicLinkPrivate(symlinkFileName, targetFileName, num))
			{
				throw Win32Marshal.GetExceptionForLastWin32Error(path);
			}
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern void InitializeCriticalSection(CRITICAL_SECTION* lpCriticalSection);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern void EnterCriticalSection(CRITICAL_SECTION* lpCriticalSection);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern void LeaveCriticalSection(CRITICAL_SECTION* lpCriticalSection);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern void DeleteCriticalSection(CRITICAL_SECTION* lpCriticalSection);

		[LibraryImport("kernel32.dll", EntryPoint = "DeviceIoControl", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool DeviceIoControl(SafeHandle hDevice, uint dwIoControlCode, void* lpInBuffer, uint nInBufferSize, void* lpOutBuffer, uint nOutBufferSize, out uint lpBytesReturned, nint lpOverlapped)
		{
			lpBytesReturned = 0u;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hDevice);
				fixed (uint* _lpBytesReturned_native = &lpBytesReturned)
				{
					nint _hDevice_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_hDevice_native, dwIoControlCode, lpInBuffer, nInBufferSize, lpOutBuffer, nOutBufferSize, _lpBytesReturned_native, lpOverlapped);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "DeviceIoControl", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hDevice_native, uint __dwIoControlCode_native, void* __lpInBuffer_native, uint __nInBufferSize_native, void* __lpOutBuffer_native, uint __nOutBufferSize_native, uint* __lpBytesReturned_native, nint __lpOverlapped_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "ExpandEnvironmentStringsW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static uint ExpandEnvironmentStrings(string lpSrc, ref char lpDst, uint nSize)
		{
			uint result;
			int lastSystemError;
			fixed (char* _lpDst_native = &lpDst)
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpSrc))
				{
					void* _lpSrc_native = ptr;
					Marshal.SetLastSystemError(0);
					result = __PInvoke((ushort*)_lpSrc_native, _lpDst_native, nSize);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "ExpandEnvironmentStringsW", ExactSpelling = true)]
			unsafe static extern uint __PInvoke(ushort* __lpSrc_native, char* __lpDst_native, uint __nSize_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "FindNextFileW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool FindNextFile(SafeFindHandle hndFindFile, ref WIN32_FIND_DATA lpFindFileData)
		{
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeFindHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hndFindFile);
				fixed (WIN32_FIND_DATA* _lpFindFileData_native = &lpFindFileData)
				{
					nint _hndFindFile_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_hndFindFile_native, _lpFindFileData_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "FindNextFileW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hndFindFile_native, WIN32_FIND_DATA* __lpFindFileData_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		[SuppressGCTransition]
		internal unsafe static extern BOOL FileTimeToSystemTime(ulong* lpFileTime, SYSTEMTIME* lpSystemTime);

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool FindClose(nint hFindFile)
		{
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(hFindFile);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "FindClose", ExactSpelling = true)]
			static extern int __PInvoke(nint __hFindFile_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "FindFirstFileExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static SafeFindHandle FindFirstFileExPrivate(string lpFileName, FINDEX_INFO_LEVELS fInfoLevelId, ref WIN32_FIND_DATA lpFindFileData, FINDEX_SEARCH_OPS fSearchOp, nint lpSearchFilter, int dwAdditionalFlags)
		{
			bool flag = false;
			SafeFindHandle result = null;
			nint value = 0;
			SafeHandleMarshaller<SafeFindHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeFindHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				fixed (WIN32_FIND_DATA* _lpFindFileData_native = &lpFindFileData)
				{
					fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpFileName))
					{
						void* _lpFileName_native = ptr;
						Marshal.SetLastSystemError(0);
						value = __PInvoke((ushort*)_lpFileName_native, fInfoLevelId, _lpFindFileData_native, fSearchOp, lpSearchFilter, dwAdditionalFlags);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "FindFirstFileExW", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(ushort* __lpFileName_native, FINDEX_INFO_LEVELS __fInfoLevelId_native, WIN32_FIND_DATA* __lpFindFileData_native, FINDEX_SEARCH_OPS __fSearchOp_native, nint __lpSearchFilter_native, int __dwAdditionalFlags_native);
		}

		internal static SafeFindHandle FindFirstFile(string fileName, ref WIN32_FIND_DATA data)
		{
			fileName = PathInternal.EnsureExtendedPrefixIfNeeded(fileName);
			return FindFirstFileExPrivate(fileName, FINDEX_INFO_LEVELS.FindExInfoBasic, ref data, FINDEX_SEARCH_OPS.FindExSearchNameMatch, IntPtr.Zero, 0);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool FlushFileBuffers(SafeHandle hHandle)
		{
			bool result = false;
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hHandle);
				nint _hHandle_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_hHandle_native);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "FlushFileBuffers", ExactSpelling = true)]
			static extern int __PInvoke(nint __hHandle_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool FreeLibrary(nint hModule)
		{
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(hModule);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "FreeLibrary", ExactSpelling = true)]
			static extern int __PInvoke(nint __hModule_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		[SuppressGCTransition]
		internal static extern int GetLastError();

		[DllImport("kernel32.dll", EntryPoint = "GetComputerNameW", ExactSpelling = true)]
		[LibraryImport("kernel32.dll", EntryPoint = "GetComputerNameW")]
		private unsafe static extern int GetComputerName(char* lpBuffer, uint* nSize);

		internal unsafe static string GetComputerName()
		{
			Span<char> span = stackalloc char[16];
			uint length = (uint)span.Length;
			fixed (char* reference = &MemoryMarshal.GetReference(span))
			{
				if (GetComputerName(reference, &length) == 0)
				{
					return null;
				}
				return span.Slice(0, (int)length).ToString();
			}
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal static extern uint GetConsoleOutputCP();

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern BOOL GetCPInfo(uint codePage, CPINFO* lpCpInfo);

		[LibraryImport("kernel32.dll", EntryPoint = "GetCurrentDirectoryW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static uint GetCurrentDirectory(uint nBufferLength, ref char lpBuffer)
		{
			uint result;
			int lastSystemError;
			fixed (char* _lpBuffer_native = &lpBuffer)
			{
				Marshal.SetLastSystemError(0);
				result = __PInvoke(nBufferLength, _lpBuffer_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetCurrentDirectoryW", ExactSpelling = true)]
			unsafe static extern uint __PInvoke(uint __nBufferLength_native, char* __lpBuffer_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal static extern nint GetCurrentProcess();

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal static extern uint GetCurrentProcessId();

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		[SuppressGCTransition]
		public static extern int GetCurrentThreadId();

		[LibraryImport("kernel32.dll", EntryPoint = "GetFileAttributesExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private unsafe static bool GetFileAttributesExPrivate(string name, GET_FILEEX_INFO_LEVELS fileInfoLevel, ref WIN32_FILE_ATTRIBUTE_DATA lpFileInformation)
		{
			int num;
			int lastSystemError;
			fixed (WIN32_FILE_ATTRIBUTE_DATA* _lpFileInformation_native = &lpFileInformation)
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(name))
				{
					void* _name_native = ptr;
					Marshal.SetLastSystemError(0);
					num = __PInvoke((ushort*)_name_native, fileInfoLevel, _lpFileInformation_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetFileAttributesExW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __name_native, GET_FILEEX_INFO_LEVELS __fileInfoLevel_native, WIN32_FILE_ATTRIBUTE_DATA* __lpFileInformation_native);
		}

		internal static bool GetFileAttributesEx(string name, GET_FILEEX_INFO_LEVELS fileInfoLevel, ref WIN32_FILE_ATTRIBUTE_DATA lpFileInformation)
		{
			name = PathInternal.EnsureExtendedPrefixIfNeeded(name);
			return GetFileAttributesExPrivate(name, fileInfoLevel, ref lpFileInformation);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetFileInformationByHandle(SafeFileHandle hFile, out BY_HANDLE_FILE_INFORMATION lpFileInformation)
		{
			lpFileInformation = default;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeFileHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hFile);
				fixed (BY_HANDLE_FILE_INFORMATION* _lpFileInformation_native = &lpFileInformation)
				{
					nint _hFile_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_hFile_native, _lpFileInformation_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetFileInformationByHandle", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hFile_native, BY_HANDLE_FILE_INFORMATION* __lpFileInformation_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetFileInformationByHandleEx(SafeFileHandle hFile, int FileInformationClass, void* lpFileInformation, uint dwBufferSize)
		{
			bool result = false;
			SafeHandleMarshaller<SafeFileHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hFile);
				nint _hFile_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_hFile_native, FileInformationClass, lpFileInformation, dwBufferSize);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetFileInformationByHandleEx", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hFile_native, int __FileInformationClass_native, void* __lpFileInformation_native, uint __dwBufferSize_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static int GetFileType(SafeHandle hFile)
		{
			int result = 0;
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hFile);
				nint _hFile_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				result = __PInvoke(_hFile_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetFileType", ExactSpelling = true)]
			static extern int __PInvoke(nint __hFile_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "GetFinalPathNameByHandleW", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static uint GetFinalPathNameByHandle(SafeFileHandle hFile, char* lpszFilePath, uint cchFilePath, uint dwFlags)
		{
			uint result = 0u;
			SafeHandleMarshaller<SafeFileHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hFile);
				nint _hFile_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				result = __PInvoke(_hFile_native, lpszFilePath, cchFilePath, dwFlags);
				lastSystemError = Marshal.GetLastSystemError();
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetFinalPathNameByHandleW", ExactSpelling = true)]
			unsafe static extern uint __PInvoke(nint __hFile_native, char* __lpszFilePath_native, uint __cchFilePath_native, uint __dwFlags_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static uint GetFullPathNameW(ref char lpFileName, uint nBufferLength, ref char lpBuffer, nint lpFilePart)
		{
			uint result;
			int lastSystemError;
			fixed (char* _lpBuffer_native = &lpBuffer)
			{
				fixed (char* _lpFileName_native = &lpFileName)
				{
					Marshal.SetLastSystemError(0);
					result = __PInvoke(_lpFileName_native, nBufferLength, _lpBuffer_native, lpFilePart);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetFullPathNameW", ExactSpelling = true)]
			unsafe static extern uint __PInvoke(char* __lpFileName_native, uint __nBufferLength_native, char* __lpBuffer_native, nint __lpFilePart_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static int GetLogicalDrives()
		{
			Marshal.SetLastSystemError(0);
			int result = __PInvoke();
			Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetLogicalDrives", ExactSpelling = true)]
			static extern int __PInvoke();
		}

		[LibraryImport("kernel32.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static uint GetLongPathNameW(ref char lpszShortPath, ref char lpszLongPath, uint cchBuffer)
		{
			uint result;
			int lastSystemError;
			fixed (char* _lpszLongPath_native = &lpszLongPath)
			{
				fixed (char* _lpszShortPath_native = &lpszShortPath)
				{
					Marshal.SetLastSystemError(0);
					result = __PInvoke(_lpszShortPath_native, _lpszLongPath_native, cchBuffer);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetLongPathNameW", ExactSpelling = true)]
			unsafe static extern uint __PInvoke(char* __lpszShortPath_native, char* __lpszLongPath_native, uint __cchBuffer_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "GetModuleFileNameW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static uint GetModuleFileName(nint hModule, ref char lpFilename, uint nSize)
		{
			uint result;
			int lastSystemError;
			fixed (char* _lpFilename_native = &lpFilename)
			{
				Marshal.SetLastSystemError(0);
				result = __PInvoke(hModule, _lpFilename_native, nSize);
				lastSystemError = Marshal.GetLastSystemError();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetModuleFileNameW", ExactSpelling = true)]
			unsafe static extern uint __PInvoke(nint __hModule_native, char* __lpFilename_native, uint __nSize_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern void GetNativeSystemInfo(SYSTEM_INFO* lpSystemInfo);

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetOverlappedResult(SafeFileHandle hFile, NativeOverlapped* lpOverlapped, ref int lpNumberOfBytesTransferred, [MarshalAs(UnmanagedType.Bool)] bool bWait)
		{
			int num = 0;
			bool result = false;
			int num2 = 0;
			SafeHandleMarshaller<SafeFileHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				num = (bWait ? 1 : 0);
				managedToUnmanagedIn.FromManaged(hFile);
				fixed (int* _lpNumberOfBytesTransferred_native = &lpNumberOfBytesTransferred)
				{
					nint _hFile_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num2 = __PInvoke(_hFile_native, lpOverlapped, _lpNumberOfBytesTransferred_native, num);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num2 != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetOverlappedResult", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hFile_native, NativeOverlapped* __lpOverlapped_native, int* __lpNumberOfBytesTransferred_native, int __bWait_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "K32GetProcessMemoryInfo")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetProcessMemoryInfo(nint Process, ref PROCESS_MEMORY_COUNTERS ppsmemCounters, uint cb)
		{
			int num;
			fixed (PROCESS_MEMORY_COUNTERS* _ppsmemCounters_native = &ppsmemCounters)
			{
				num = __PInvoke(Process, _ppsmemCounters_native, cb);
			}
			return num != 0;
			[DllImport("kernel32.dll", EntryPoint = "K32GetProcessMemoryInfo", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __Process_native, PROCESS_MEMORY_COUNTERS* __ppsmemCounters_native, uint __cb_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetProcessTimes(nint handleProcess, out long creation, out long exit, out long kernel, out long user)
		{
			creation = 0L;
			exit = 0L;
			kernel = 0L;
			user = 0L;
			int num;
			int lastSystemError;
			fixed (long* _user_native = &user)
			{
				fixed (long* _kernel_native = &kernel)
				{
					fixed (long* _exit_native = &exit)
					{
						fixed (long* _creation_native = &creation)
						{
							Marshal.SetLastSystemError(0);
							num = __PInvoke(handleProcess, _creation_native, _exit_native, _kernel_native, _user_native);
							lastSystemError = Marshal.GetLastSystemError();
						}
					}
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetProcessTimes", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __handleProcess_native, long* __creation_native, long* __exit_native, long* __kernel_native, long* __user_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		[SuppressGCTransition]
		internal static extern nint GetStdHandle(int nStdHandle);

		[LibraryImport("kernel32.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static uint GetSystemDirectoryW(ref char lpBuffer, uint uSize)
		{
			uint result;
			int lastSystemError;
			fixed (char* _lpBuffer_native = &lpBuffer)
			{
				Marshal.SetLastSystemError(0);
				result = __PInvoke(_lpBuffer_native, uSize);
				lastSystemError = Marshal.GetLastSystemError();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetSystemDirectoryW", ExactSpelling = true)]
			unsafe static extern uint __PInvoke(char* __lpBuffer_native, uint __uSize_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern void GetSystemInfo(SYSTEM_INFO* lpSystemInfo);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		[SuppressGCTransition]
		internal unsafe static extern void GetSystemTime(SYSTEMTIME* lpSystemTime);

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetSystemTimes(out long idle, out long kernel, out long user)
		{
			idle = 0L;
			kernel = 0L;
			user = 0L;
			int num;
			int lastSystemError;
			fixed (long* _user_native = &user)
			{
				fixed (long* _kernel_native = &kernel)
				{
					fixed (long* _idle_native = &idle)
					{
						Marshal.SetLastSystemError(0);
						num = __PInvoke(_idle_native, _kernel_native, _user_native);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetSystemTimes", ExactSpelling = true)]
			unsafe static extern int __PInvoke(long* __idle_native, long* __kernel_native, long* __user_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "GetVolumeInformationW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetVolumeInformation(string drive, char* volumeName, int volumeNameBufLen, int* volSerialNumber, int* maxFileNameLen, out int fileSystemFlags, char* fileSystemName, int fileSystemNameBufLen)
		{
			fileSystemFlags = 0;
			int num;
			int lastSystemError;
			fixed (int* _fileSystemFlags_native = &fileSystemFlags)
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(drive))
				{
					void* _drive_native = ptr;
					Marshal.SetLastSystemError(0);
					num = __PInvoke((ushort*)_drive_native, volumeName, volumeNameBufLen, volSerialNumber, maxFileNameLen, _fileSystemFlags_native, fileSystemName, fileSystemNameBufLen);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetVolumeInformationW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __drive_native, char* __volumeName_native, int __volumeNameBufLen_native, int* __volSerialNumber_native, int* __maxFileNameLen_native, int* __fileSystemFlags_native, char* __fileSystemName_native, int __fileSystemNameBufLen_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern BOOL GlobalMemoryStatusEx(MEMORYSTATUSEX* lpBuffer);

		[LibraryImport("kernel32.dll", EntryPoint = "LoadLibraryExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static nint LoadLibraryEx(string libFilename, nint reserved, int flags)
		{
			nint result;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(libFilename))
			{
				void* _libFilename_native = ptr;
				Marshal.SetLastSystemError(0);
				result = __PInvoke((ushort*)_libFilename_native, reserved, flags);
				lastSystemError = Marshal.GetLastSystemError();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "LoadLibraryExW", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(ushort* __libFilename_native, nint __reserved_native, int __flags_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		private static extern nint LocalAlloc(uint uFlags, nuint uBytes);

		internal unsafe static void* LocalAlloc(nuint byteCount)
		{
			return (void*)LocalAlloc(0u, byteCount);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		private static extern nint LocalFree(nint hMem);

		internal unsafe static void* LocalFree(void* ptr)
		{
			return (void*)LocalFree((nint)ptr);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		private static extern nint LocalReAlloc(nint hMem, nuint uBytes, uint uFlags);

		internal unsafe static void* LocalReAlloc(void* ptr, nuint byteCount)
		{
			return (void*)LocalReAlloc((nint)ptr, byteCount, 2u);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool LockFile(SafeFileHandle handle, int offsetLow, int offsetHigh, int countLow, int countHigh)
		{
			bool result = false;
			SafeHandleMarshaller<SafeFileHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(handle);
				nint _handle_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_handle_native, offsetLow, offsetHigh, countLow, countHigh);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "LockFile", ExactSpelling = true)]
			static extern int __PInvoke(nint __handle_native, int __offsetLow_native, int __offsetHigh_native, int __countLow_native, int __countHigh_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool UnlockFile(SafeFileHandle handle, int offsetLow, int offsetHigh, int countLow, int countHigh)
		{
			bool result = false;
			SafeHandleMarshaller<SafeFileHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(handle);
				nint _handle_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_handle_native, offsetLow, offsetHigh, countLow, countHigh);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "UnlockFile", ExactSpelling = true)]
			static extern int __PInvoke(nint __handle_native, int __offsetLow_native, int __offsetHigh_native, int __countLow_native, int __countHigh_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern int MultiByteToWideChar(uint CodePage, uint dwFlags, byte* lpMultiByteStr, int cbMultiByte, char* lpWideCharStr, int cchWideChar);

		[LibraryImport("kernel32.dll", EntryPoint = "MoveFileExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private unsafe static bool MoveFileExPrivate(string src, string dst, uint flags)
		{
			int num;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(dst))
			{
				void* _dst_native = ptr;
				fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(src))
				{
					void* _src_native = ptr2;
					Marshal.SetLastSystemError(0);
					num = __PInvoke((ushort*)_src_native, (ushort*)_dst_native, flags);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "MoveFileExW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __src_native, ushort* __dst_native, uint __flags_native);
		}

		internal static bool MoveFile(string src, string dst, bool overwrite)
		{
			src = PathInternal.EnsureExtendedPrefixIfNeeded(src);
			dst = PathInternal.EnsureExtendedPrefixIfNeeded(dst);
			uint num = 2u;
			if (overwrite)
			{
				num |= 1;
			}
			return MoveFileExPrivate(src, dst, num);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal static SafeThreadHandle OpenThread(int dwDesiredAccess, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, int dwThreadId)
		{
			bool flag = false;
			int num = 0;
			SafeThreadHandle result = null;
			nint num2 = 0;
			SafeHandleMarshaller<SafeThreadHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeThreadHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				num = (bInheritHandle ? 1 : 0);
				Marshal.SetLastSystemError(0);
				num2 = __PInvoke(dwDesiredAccess, num, dwThreadId);
				lastSystemError = Marshal.GetLastSystemError();
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(num2);
				result = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "OpenThread", ExactSpelling = true)]
			static extern nint __PInvoke(int __dwDesiredAccess_native, int __bInheritHandle_native, int __dwThreadId_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "OutputDebugStringW", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static void OutputDebugString(string message)
		{
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(message))
			{
				void* _message_native = ptr;
				__PInvoke((ushort*)_message_native);
			}
			[DllImport("kernel32.dll", EntryPoint = "OutputDebugStringW", ExactSpelling = true)]
			unsafe static extern void __PInvoke(ushort* __message_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		[SuppressGCTransition]
		internal unsafe static extern BOOL QueryPerformanceCounter(long* lpPerformanceCount);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern BOOL QueryPerformanceFrequency(long* lpFrequency);

		[LibraryImport("kernel32.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool QueryUnbiasedInterruptTime(out ulong UnbiasedTime)
		{
			UnbiasedTime = 0uL;
			int num;
			fixed (ulong* _UnbiasedTime_native = &UnbiasedTime)
			{
				num = __PInvoke(_UnbiasedTime_native);
			}
			return num != 0;
			[DllImport("kernel32.dll", EntryPoint = "QueryUnbiasedInterruptTime", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ulong* __UnbiasedTime_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int ReadFile(SafeHandle handle, byte* bytes, int numBytesToRead, nint numBytesRead_mustBeZero, NativeOverlapped* overlapped)
		{
			int result = 0;
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(handle);
				nint _handle_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				result = __PInvoke(_handle_native, bytes, numBytesToRead, numBytesRead_mustBeZero, overlapped);
				lastSystemError = Marshal.GetLastSystemError();
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "ReadFile", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __handle_native, byte* __bytes_native, int __numBytesToRead_native, nint __numBytesRead_mustBeZero_native, NativeOverlapped* __overlapped_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int ReadFile(SafeHandle handle, byte* bytes, int numBytesToRead, out int numBytesRead, NativeOverlapped* overlapped)
		{
			numBytesRead = 0;
			int result = 0;
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(handle);
				fixed (int* _numBytesRead_native = &numBytesRead)
				{
					nint _handle_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					result = __PInvoke(_handle_native, bytes, numBytesToRead, _numBytesRead_native, overlapped);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "ReadFile", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __handle_native, byte* __bytes_native, int __numBytesToRead_native, int* __numBytesRead_native, NativeOverlapped* __overlapped_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int ReadFileScatter(SafeHandle hFile, long* aSegmentArray, int nNumberOfBytesToRead, nint lpReserved, NativeOverlapped* lpOverlapped)
		{
			int result = 0;
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hFile);
				nint _hFile_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				result = __PInvoke(_hFile_native, aSegmentArray, nNumberOfBytesToRead, lpReserved, lpOverlapped);
				lastSystemError = Marshal.GetLastSystemError();
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "ReadFileScatter", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hFile_native, long* __aSegmentArray_native, int __nNumberOfBytesToRead_native, nint __lpReserved_native, NativeOverlapped* __lpOverlapped_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int WriteFileGather(SafeHandle hFile, long* aSegmentArray, int nNumberOfBytesToWrite, nint lpReserved, NativeOverlapped* lpOverlapped)
		{
			int result = 0;
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hFile);
				nint _hFile_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				result = __PInvoke(_hFile_native, aSegmentArray, nNumberOfBytesToWrite, lpReserved, lpOverlapped);
				lastSystemError = Marshal.GetLastSystemError();
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "WriteFileGather", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hFile_native, long* __aSegmentArray_native, int __nNumberOfBytesToWrite_native, nint __lpReserved_native, NativeOverlapped* __lpOverlapped_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "RemoveDirectoryW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private unsafe static bool RemoveDirectoryPrivate(string path)
		{
			int num;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(path))
			{
				void* _path_native = ptr;
				Marshal.SetLastSystemError(0);
				num = __PInvoke((ushort*)_path_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "RemoveDirectoryW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __path_native);
		}

		internal static bool RemoveDirectory(string path)
		{
			path = PathInternal.EnsureExtendedPrefixIfNeeded(path);
			return RemoveDirectoryPrivate(path);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "ReplaceFileW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private unsafe static bool ReplaceFilePrivate(string replacedFileName, string replacementFileName, string backupFileName, int dwReplaceFlags, nint lpExclude, nint lpReserved)
		{
			int num;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(backupFileName))
			{
				void* _backupFileName_native = ptr;
				fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(replacementFileName))
				{
					void* _replacementFileName_native = ptr2;
					fixed (char* ptr3 = &Utf16StringMarshaller.GetPinnableReference(replacedFileName))
					{
						void* _replacedFileName_native = ptr3;
						Marshal.SetLastSystemError(0);
						num = __PInvoke((ushort*)_replacedFileName_native, (ushort*)_replacementFileName_native, (ushort*)_backupFileName_native, dwReplaceFlags, lpExclude, lpReserved);
						lastSystemError = Marshal.GetLastSystemError();
					}
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "ReplaceFileW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __replacedFileName_native, ushort* __replacementFileName_native, ushort* __backupFileName_native, int __dwReplaceFlags_native, nint __lpExclude_native, nint __lpReserved_native);
		}

		internal static bool ReplaceFile(string replacedFileName, string replacementFileName, string backupFileName, int dwReplaceFlags, nint lpExclude, nint lpReserved)
		{
			replacedFileName = PathInternal.EnsureExtendedPrefixIfNeeded(replacedFileName);
			replacementFileName = PathInternal.EnsureExtendedPrefixIfNeeded(replacementFileName);
			backupFileName = PathInternal.EnsureExtendedPrefixIfNeeded(backupFileName);
			return ReplaceFilePrivate(replacedFileName, replacementFileName, backupFileName, dwReplaceFlags, lpExclude, lpReserved);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool SetConsoleCtrlHandler(delegate* unmanaged<int, BOOL> handler, [MarshalAs(UnmanagedType.Bool)] bool Add)
		{
			int _Add_native = (Add ? 1 : 0);
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(handler, _Add_native);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "SetConsoleCtrlHandler", ExactSpelling = true)]
			unsafe static extern int __PInvoke(delegate* unmanaged<int, BOOL> __handler_native, int __Add_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "SetCurrentDirectoryW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool SetCurrentDirectory(string path)
		{
			int num;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(path))
			{
				void* _path_native = ptr;
				Marshal.SetLastSystemError(0);
				num = __PInvoke((ushort*)_path_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "SetCurrentDirectoryW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __path_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "SetFileAttributesW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private unsafe static bool SetFileAttributesPrivate(string name, int attr)
		{
			int num;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(name))
			{
				void* _name_native = ptr;
				Marshal.SetLastSystemError(0);
				num = __PInvoke((ushort*)_name_native, attr);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "SetFileAttributesW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __name_native, int __attr_native);
		}

		internal static bool SetFileAttributes(string name, int attr)
		{
			name = PathInternal.EnsureExtendedPrefixIfNeeded(name);
			return SetFileAttributesPrivate(name, attr);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool SetFileInformationByHandle(SafeFileHandle hFile, int FileInformationClass, void* lpFileInformation, uint dwBufferSize)
		{
			bool result = false;
			SafeHandleMarshaller<SafeFileHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hFile);
				nint _hFile_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_hFile_native, FileInformationClass, lpFileInformation, dwBufferSize);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "SetFileInformationByHandle", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hFile_native, int __FileInformationClass_native, void* __lpFileInformation_native, uint __dwBufferSize_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool SetFilePointerEx(SafeFileHandle hFile, long liDistanceToMove, out long lpNewFilePointer, uint dwMoveMethod)
		{
			lpNewFilePointer = 0L;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeFileHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(hFile);
				fixed (long* _lpNewFilePointer_native = &lpNewFilePointer)
				{
					nint _hFile_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_hFile_native, liDistanceToMove, _lpNewFilePointer_native, dwMoveMethod);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "SetFilePointerEx", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hFile_native, long __liDistanceToMove_native, long* __lpNewFilePointer_native, uint __dwMoveMethod_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		[SuppressGCTransition]
		internal static extern void SetLastError(int errorCode);

		[SuppressGCTransition]
		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool SetThreadErrorMode(uint dwNewMode, out uint lpOldMode)
		{
			lpOldMode = 0u;
			int num;
			int lastSystemError;
			fixed (uint* _lpOldMode_native = &lpOldMode)
			{
				Marshal.SetLastSystemError(0);
				num = __PInvoke(dwNewMode, _lpOldMode_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "SetThreadErrorMode", ExactSpelling = true)]
			[SuppressGCTransition]
			unsafe static extern int __PInvoke(uint __dwNewMode_native, uint* __lpOldMode_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		[SuppressGCTransition]
		internal unsafe static extern BOOL SystemTimeToFileTime(SYSTEMTIME* lpSystemTime, ulong* lpFileTime);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal static extern uint WaitForMultipleObjectsEx(uint nCount, nint lpHandles, BOOL bWaitAll, uint dwMilliseconds, BOOL bAlertable);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal static extern uint SignalObjectAndWait(nint hObjectToSignal, nint hObjectToWaitOn, uint dwMilliseconds, BOOL bAlertable);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal static extern nint GetCurrentThread();

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetThreadIOPendingFlag(nint hThread, out BOOL lpIOIsPending)
		{
			lpIOIsPending = BOOL.FALSE;
			int num;
			int lastSystemError;
			fixed (BOOL* _lpIOIsPending_native = &lpIOIsPending)
			{
				Marshal.SetLastSystemError(0);
				num = __PInvoke(hThread, _lpIOIsPending_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetThreadIOPendingFlag", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hThread_native, BOOL* __lpIOIsPending_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static uint GetDynamicTimeZoneInformation(out TIME_DYNAMIC_ZONE_INFORMATION pTimeZoneInformation)
		{
			pTimeZoneInformation = default;
			uint result;
			int lastSystemError;
			fixed (TIME_DYNAMIC_ZONE_INFORMATION* _pTimeZoneInformation_native = &pTimeZoneInformation)
			{
				Marshal.SetLastSystemError(0);
				result = __PInvoke(_pTimeZoneInformation_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetDynamicTimeZoneInformation", ExactSpelling = true)]
			unsafe static extern uint __PInvoke(TIME_DYNAMIC_ZONE_INFORMATION* __pTimeZoneInformation_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static uint GetTimeZoneInformation(out TIME_ZONE_INFORMATION lpTimeZoneInformation)
		{
			lpTimeZoneInformation = default;
			uint result;
			int lastSystemError;
			fixed (TIME_ZONE_INFORMATION* _lpTimeZoneInformation_native = &lpTimeZoneInformation)
			{
				Marshal.SetLastSystemError(0);
				result = __PInvoke(_lpTimeZoneInformation_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetTimeZoneInformation", ExactSpelling = true)]
			unsafe static extern uint __PInvoke(TIME_ZONE_INFORMATION* __lpTimeZoneInformation_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern BOOL TzSpecificLocalTimeToSystemTime(nint lpTimeZoneInformation, SYSTEMTIME* lpLocalTime, SYSTEMTIME* lpUniversalTime);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern void* VirtualAlloc(void* lpAddress, nuint dwSize, int flAllocationType, int flProtect);

		[LibraryImport("kernel32.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool VirtualFree(void* lpAddress, nuint dwSize, int dwFreeType)
		{
			return __PInvoke(lpAddress, dwSize, dwFreeType) != 0;
			[DllImport("kernel32.dll", EntryPoint = "VirtualFree", ExactSpelling = true)]
			unsafe static extern int __PInvoke(void* __lpAddress_native, nuint __dwSize_native, int __dwFreeType_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static nuint VirtualQuery(void* lpAddress, ref MEMORY_BASIC_INFORMATION lpBuffer, nuint dwLength)
		{
			nuint result;
			int lastSystemError;
			fixed (MEMORY_BASIC_INFORMATION* _lpBuffer_native = &lpBuffer)
			{
				Marshal.SetLastSystemError(0);
				result = __PInvoke(lpAddress, _lpBuffer_native, dwLength);
				lastSystemError = Marshal.GetLastSystemError();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "VirtualQuery", ExactSpelling = true)]
			unsafe static extern nuint __PInvoke(void* __lpAddress_native, MEMORY_BASIC_INFORMATION* __lpBuffer_native, nuint __dwLength_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern int WideCharToMultiByte(uint CodePage, uint dwFlags, char* lpWideCharStr, int cchWideChar, byte* lpMultiByteStr, int cbMultiByte, byte* lpDefaultChar, BOOL* lpUsedDefaultChar);

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int WriteFile(nint handle, byte* bytes, int numBytesToWrite, out int numBytesWritten, nint mustBeZero)
		{
			numBytesWritten = 0;
			int result;
			int lastSystemError;
			fixed (int* _numBytesWritten_native = &numBytesWritten)
			{
				Marshal.SetLastSystemError(0);
				result = __PInvoke(handle, bytes, numBytesToWrite, _numBytesWritten_native, mustBeZero);
				lastSystemError = Marshal.GetLastSystemError();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "WriteFile", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __handle_native, byte* __bytes_native, int __numBytesToWrite_native, int* __numBytesWritten_native, nint __mustBeZero_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int WriteFile(SafeHandle handle, byte* bytes, int numBytesToWrite, nint numBytesWritten_mustBeZero, NativeOverlapped* lpOverlapped)
		{
			int result = 0;
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(handle);
				nint _handle_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				result = __PInvoke(_handle_native, bytes, numBytesToWrite, numBytesWritten_mustBeZero, lpOverlapped);
				lastSystemError = Marshal.GetLastSystemError();
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "WriteFile", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __handle_native, byte* __bytes_native, int __numBytesToWrite_native, nint __numBytesWritten_mustBeZero_native, NativeOverlapped* __lpOverlapped_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int WriteFile(SafeHandle handle, byte* bytes, int numBytesToWrite, out int numBytesWritten, NativeOverlapped* lpOverlapped)
		{
			numBytesWritten = 0;
			int result = 0;
			SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(handle);
				fixed (int* _numBytesWritten_native = &numBytesWritten)
				{
					nint _handle_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					result = __PInvoke(_handle_native, bytes, numBytesToWrite, _numBytesWritten_native, lpOverlapped);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "WriteFile", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __handle_native, byte* __bytes_native, int __numBytesToWrite_native, int* __numBytesWritten_native, NativeOverlapped* __lpOverlapped_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "GetModuleHandleW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static nint GetModuleHandle(string moduleName)
		{
			nint result;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(moduleName))
			{
				void* _moduleName_native = ptr;
				Marshal.SetLastSystemError(0);
				result = __PInvoke((ushort*)_moduleName_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetModuleHandleW", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(ushort* __moduleName_native);
		}

		[LibraryImport("kernel32.dll")]
		[SuppressGCTransition]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static uint GetCurrentProcessorNumberEx(out PROCESSOR_NUMBER ProcNumber)
		{
			ProcNumber = default;
			uint result;
			fixed (PROCESSOR_NUMBER* _ProcNumber_native = &ProcNumber)
			{
				result = __PInvoke(_ProcNumber_native);
			}
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetCurrentProcessorNumberEx", ExactSpelling = true)]
			[SuppressGCTransition]
			unsafe static extern uint __PInvoke(PROCESSOR_NUMBER* __ProcNumber_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal static extern void Sleep(uint milliseconds);

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool CloseHandle(nint handle)
		{
			Marshal.SetLastSystemError(0);
			int num = __PInvoke(handle);
			int lastSystemError = Marshal.GetLastSystemError();
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CloseHandle", ExactSpelling = true)]
			static extern int __PInvoke(nint __handle_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool SetEvent(SafeWaitHandle handle)
		{
			bool result = false;
			SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(handle);
				nint _handle_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_handle_native);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "SetEvent", ExactSpelling = true)]
			static extern int __PInvoke(nint __handle_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool ResetEvent(SafeWaitHandle handle)
		{
			bool result = false;
			SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(handle);
				nint _handle_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_handle_native);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "ResetEvent", ExactSpelling = true)]
			static extern int __PInvoke(nint __handle_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "CreateEventExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static SafeWaitHandle CreateEventEx(nint lpSecurityAttributes, string name, uint flags, uint desiredAccess)
		{
			bool flag = false;
			SafeWaitHandle result = null;
			nint value = 0;
			SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(name))
				{
					void* _name_native = ptr;
					Marshal.SetLastSystemError(0);
					value = __PInvoke(lpSecurityAttributes, (ushort*)_name_native, flags, desiredAccess);
					lastSystemError = Marshal.GetLastSystemError();
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CreateEventExW", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(nint __lpSecurityAttributes_native, ushort* __name_native, uint __flags_native, uint __desiredAccess_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "OpenEventW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static SafeWaitHandle OpenEvent(uint desiredAccess, [MarshalAs(UnmanagedType.Bool)] bool inheritHandle, string name)
		{
			bool flag = false;
			int num = 0;
			SafeWaitHandle result = null;
			nint value = 0;
			SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				num = (inheritHandle ? 1 : 0);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(name))
				{
					void* _name_native = ptr;
					Marshal.SetLastSystemError(0);
					value = __PInvoke(desiredAccess, num, (ushort*)_name_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "OpenEventW", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(uint __desiredAccess_native, int __inheritHandle_native, ushort* __name_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "GetEnvironmentVariableW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static uint GetEnvironmentVariable(string lpName, ref char lpBuffer, uint nSize)
		{
			uint result;
			int lastSystemError;
			fixed (char* _lpBuffer_native = &lpBuffer)
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpName))
				{
					void* _lpName_native = ptr;
					Marshal.SetLastSystemError(0);
					result = __PInvoke((ushort*)_lpName_native, _lpBuffer_native, nSize);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "GetEnvironmentVariableW", ExactSpelling = true)]
			unsafe static extern uint __PInvoke(ushort* __lpName_native, char* __lpBuffer_native, uint __nSize_native);
		}

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern char* GetEnvironmentStringsW();

		[DllImport("kernel32.dll", ExactSpelling = true)]
		[LibraryImport("kernel32.dll")]
		internal unsafe static extern BOOL FreeEnvironmentStringsW(char* lpszEnvironmentBlock);

		[LibraryImport("kernel32.dll", EntryPoint = "FormatMessageW", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static int FormatMessage(int dwFlags, nint lpSource, uint dwMessageId, int dwLanguageId, void* lpBuffer, int nSize, nint arguments)
		{
			Marshal.SetLastSystemError(0);
			int result = __PInvoke(dwFlags, lpSource, dwMessageId, dwLanguageId, lpBuffer, nSize, arguments);
			Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
			return result;
			[DllImport("kernel32.dll", EntryPoint = "FormatMessageW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(int __dwFlags_native, nint __lpSource_native, uint __dwMessageId_native, int __dwLanguageId_native, void* __lpBuffer_native, int __nSize_native, nint __arguments_native);
		}

		internal static string GetMessage(int errorCode)
		{
			return GetMessage(errorCode, IntPtr.Zero);
		}

		internal unsafe static string GetMessage(int errorCode, nint moduleHandle)
		{
			int num = 12800;
			if (moduleHandle != IntPtr.Zero)
			{
				num |= 0x800;
			}
			Span<char> span = stackalloc char[256];
			fixed (char* lpBuffer = span)
			{
				int num2 = FormatMessage(num, moduleHandle, (uint)errorCode, 0, lpBuffer, span.Length, IntPtr.Zero);
				if (num2 > 0)
				{
					return GetAndTrimString(span.Slice(0, num2));
				}
			}
			if (Marshal.GetLastWin32Error() == 122)
			{
				nint num3 = 0;
				try
				{
					int num4 = FormatMessage(num | 0x100, moduleHandle, (uint)errorCode, 0, &num3, 0, IntPtr.Zero);
					if (num4 > 0)
					{
						return GetAndTrimString(new ReadOnlySpan<char>((void*)num3, num4));
					}
				}
				finally
				{
					Marshal.FreeHGlobal(num3);
				}
			}
			return $"Unknown error (0x{errorCode:x})";
		}

		private static string GetAndTrimString(ReadOnlySpan<char> buffer)
		{
			int num = buffer.Length;
			while (num > 0 && buffer[num - 1] <= ' ')
			{
				num--;
			}
			return buffer.Slice(0, num).ToString();
		}

		[LibraryImport("kernel32.dll", EntryPoint = "OpenMutexW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static SafeWaitHandle OpenMutex(uint desiredAccess, [MarshalAs(UnmanagedType.Bool)] bool inheritHandle, string name)
		{
			bool flag = false;
			int num = 0;
			SafeWaitHandle result = null;
			nint value = 0;
			SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				num = (inheritHandle ? 1 : 0);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(name))
				{
					void* _name_native = ptr;
					Marshal.SetLastSystemError(0);
					value = __PInvoke(desiredAccess, num, (ushort*)_name_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "OpenMutexW", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(uint __desiredAccess_native, int __inheritHandle_native, ushort* __name_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "CreateMutexExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static SafeWaitHandle CreateMutexEx(nint lpMutexAttributes, string name, uint flags, uint desiredAccess)
		{
			bool flag = false;
			SafeWaitHandle result = null;
			nint value = 0;
			SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(name))
				{
					void* _name_native = ptr;
					Marshal.SetLastSystemError(0);
					value = __PInvoke(lpMutexAttributes, (ushort*)_name_native, flags, desiredAccess);
					lastSystemError = Marshal.GetLastSystemError();
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CreateMutexExW", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(nint __lpMutexAttributes_native, ushort* __name_native, uint __flags_native, uint __desiredAccess_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool ReleaseMutex(SafeWaitHandle handle)
		{
			bool result = false;
			SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(handle);
				nint _handle_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_handle_native);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "ReleaseMutex", ExactSpelling = true)]
			static extern int __PInvoke(nint __handle_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "OpenSemaphoreW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static SafeWaitHandle OpenSemaphore(uint desiredAccess, [MarshalAs(UnmanagedType.Bool)] bool inheritHandle, string name)
		{
			bool flag = false;
			int num = 0;
			SafeWaitHandle result = null;
			nint value = 0;
			SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				num = (inheritHandle ? 1 : 0);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(name))
				{
					void* _name_native = ptr;
					Marshal.SetLastSystemError(0);
					value = __PInvoke(desiredAccess, num, (ushort*)_name_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "OpenSemaphoreW", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(uint __desiredAccess_native, int __inheritHandle_native, ushort* __name_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "CreateSemaphoreExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static SafeWaitHandle CreateSemaphoreEx(nint lpSecurityAttributes, int initialCount, int maximumCount, string name, uint flags, uint desiredAccess)
		{
			bool flag = false;
			SafeWaitHandle result = null;
			nint value = 0;
			SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(name))
				{
					void* _name_native = ptr;
					Marshal.SetLastSystemError(0);
					value = __PInvoke(lpSecurityAttributes, initialCount, maximumCount, (ushort*)_name_native, flags, desiredAccess);
					lastSystemError = Marshal.GetLastSystemError();
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "CreateSemaphoreExW", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(nint __lpSecurityAttributes_native, int __initialCount_native, int __maximumCount_native, ushort* __name_native, uint __flags_native, uint __desiredAccess_native);
		}

		[LibraryImport("kernel32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool ReleaseSemaphore(SafeWaitHandle handle, int releaseCount, out int previousCount)
		{
			previousCount = 0;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeWaitHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(handle);
				fixed (int* _previousCount_native = &previousCount)
				{
					nint _handle_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_handle_native, releaseCount, _previousCount_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "ReleaseSemaphore", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __handle_native, int __releaseCount_native, int* __previousCount_native);
		}

		[LibraryImport("kernel32.dll", EntryPoint = "SetEnvironmentVariableW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool SetEnvironmentVariable(string lpName, string lpValue)
		{
			int num;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpValue))
			{
				void* _lpValue_native = ptr;
				fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(lpName))
				{
					void* _lpName_native = ptr2;
					Marshal.SetLastSystemError(0);
					num = __PInvoke((ushort*)_lpName_native, (ushort*)_lpValue_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("kernel32.dll", EntryPoint = "SetEnvironmentVariableW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __lpName_native, ushort* __lpValue_native);
		}
	}

	internal static class Normaliz
	{
		[LibraryImport("Normaliz.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int IdnToAscii(uint dwFlags, char* lpUnicodeCharStr, int cchUnicodeChar, char* lpASCIICharStr, int cchASCIIChar)
		{
			Marshal.SetLastSystemError(0);
			int result = __PInvoke(dwFlags, lpUnicodeCharStr, cchUnicodeChar, lpASCIICharStr, cchASCIIChar);
			Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
			return result;
			[DllImport("Normaliz.dll", EntryPoint = "IdnToAscii", ExactSpelling = true)]
			unsafe static extern int __PInvoke(uint __dwFlags_native, char* __lpUnicodeCharStr_native, int __cchUnicodeChar_native, char* __lpASCIICharStr_native, int __cchASCIIChar_native);
		}

		[LibraryImport("Normaliz.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int IdnToUnicode(uint dwFlags, char* lpASCIICharStr, int cchASCIIChar, char* lpUnicodeCharStr, int cchUnicodeChar)
		{
			Marshal.SetLastSystemError(0);
			int result = __PInvoke(dwFlags, lpASCIICharStr, cchASCIIChar, lpUnicodeCharStr, cchUnicodeChar);
			Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
			return result;
			[DllImport("Normaliz.dll", EntryPoint = "IdnToUnicode", ExactSpelling = true)]
			unsafe static extern int __PInvoke(uint __dwFlags_native, char* __lpASCIICharStr_native, int __cchASCIIChar_native, char* __lpUnicodeCharStr_native, int __cchUnicodeChar_native);
		}

		[LibraryImport("Normaliz.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static BOOL IsNormalizedString(NormalizationForm normForm, char* source, int length)
		{
			Marshal.SetLastSystemError(0);
			BOOL result = __PInvoke(normForm, source, length);
			Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
			return result;
			[DllImport("Normaliz.dll", EntryPoint = "IsNormalizedString", ExactSpelling = true)]
			unsafe static extern BOOL __PInvoke(NormalizationForm __normForm_native, char* __source_native, int __length_native);
		}

		[LibraryImport("Normaliz.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int NormalizeString(NormalizationForm normForm, char* source, int sourceLength, char* destination, int destinationLength)
		{
			Marshal.SetLastSystemError(0);
			int result = __PInvoke(normForm, source, sourceLength, destination, destinationLength);
			Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
			return result;
			[DllImport("Normaliz.dll", EntryPoint = "NormalizeString", ExactSpelling = true)]
			unsafe static extern int __PInvoke(NormalizationForm __normForm_native, char* __source_native, int __sourceLength_native, char* __destination_native, int __destinationLength_native);
		}
	}

	internal static class HostPolicy
	{
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		internal delegate void corehost_resolve_component_dependencies_result_fn(nint assemblyPaths, nint nativeSearchPaths, nint resourceSearchPaths);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		internal delegate void corehost_error_writer_fn(nint message);

		[LibraryImport("hostpolicy", StringMarshalling = StringMarshalling.Utf16)]
		[UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int corehost_resolve_component_dependencies(string componentMainAssemblyPath, corehost_resolve_component_dependencies_result_fn result)
		{
			nint _result_native = ((result != null) ? Marshal.GetFunctionPointerForDelegate(result) : 0);
			int result2;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(componentMainAssemblyPath))
			{
				void* _componentMainAssemblyPath_native = ptr;
				result2 = __PInvoke((ushort*)_componentMainAssemblyPath_native, _result_native);
			}
			GC.KeepAlive(result);
			return result2;
			[DllImport("hostpolicy", EntryPoint = "corehost_resolve_component_dependencies", ExactSpelling = true)]
			[UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
			unsafe static extern int __PInvoke(ushort* __componentMainAssemblyPath_native, nint __result_native);
		}

		[DllImport("hostpolicy", ExactSpelling = true)]
		[LibraryImport("hostpolicy")]
		[UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
		internal static extern nint corehost_set_error_writer(nint errorWriter);
	}

	internal static class Advapi32
	{
		internal enum ActivityControl : uint
		{
			EVENT_ACTIVITY_CTRL_GET_ID = 1u,
			EVENT_ACTIVITY_CTRL_SET_ID,
			EVENT_ACTIVITY_CTRL_CREATE_ID,
			EVENT_ACTIVITY_CTRL_GET_SET_ID,
			EVENT_ACTIVITY_CTRL_CREATE_SET_ID
		}

		internal struct EVENT_FILTER_DESCRIPTOR
		{
			public long Ptr;

			public int Size;

			public int Type;
		}

		internal enum EVENT_INFO_CLASS
		{
			BinaryTrackInfo,
			SetEnableAllKeywords,
			SetTraits
		}

		internal enum TRACE_QUERY_INFO_CLASS
		{
			TraceGuidQueryList,
			TraceGuidQueryInfo,
			TraceGuidQueryProcess,
			TraceStackTracingInfo,
			MaxTraceSetInfoClass
		}

		internal struct TRACE_GUID_INFO
		{
			public int InstanceCount;

			public int Reserved;
		}

		internal struct TRACE_PROVIDER_INSTANCE_INFO
		{
			public int NextOffset;

			public int EnableCount;

			public int Pid;

			public int Flags;
		}

		internal struct TRACE_ENABLE_INFO
		{
			public int IsEnabled;

			public byte Level;

			public byte Reserved1;

			public ushort LoggerId;

			public int EnableProperty;

			public int Reserved2;

			public long MatchAnyKeyword;

			public long MatchAllKeyword;
		}

		internal struct TOKEN_ELEVATION
		{
			public BOOL TokenIsElevated;
		}

		internal enum TOKEN_INFORMATION_CLASS : uint
		{
			TokenUser = 1u,
			TokenGroups,
			TokenPrivileges,
			TokenOwner,
			TokenPrimaryGroup,
			TokenDefaultDacl,
			TokenSource,
			TokenType,
			TokenImpersonationLevel,
			TokenStatistics,
			TokenRestrictedSids,
			TokenSessionId,
			TokenGroupsAndPrivileges,
			TokenSessionReference,
			TokenSandBoxInert,
			TokenAuditPolicy,
			TokenOrigin,
			TokenElevationType,
			TokenLinkedToken,
			TokenElevation,
			TokenHasRestrictions,
			TokenAccessInformation,
			TokenVirtualizationAllowed,
			TokenVirtualizationEnabled,
			TokenIntegrityLevel,
			TokenUIAccess,
			TokenMandatoryPolicy,
			TokenLogonSid,
			TokenIsAppContainer,
			TokenCapabilities,
			TokenAppContainerSid,
			TokenAppContainerNumber,
			TokenUserClaimAttributes,
			TokenDeviceClaimAttributes,
			TokenRestrictedUserClaimAttributes,
			TokenRestrictedDeviceClaimAttributes,
			TokenDeviceGroups,
			TokenRestrictedDeviceGroups,
			TokenSecurityAttributes,
			TokenIsRestricted,
			MaxTokenInfoClass
		}

		[LibraryImport("advapi32.dll", EntryPoint = "EncryptFileW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private unsafe static bool EncryptFilePrivate(string lpFileName)
		{
			int num;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpFileName))
			{
				void* _lpFileName_native = ptr;
				Marshal.SetLastSystemError(0);
				num = __PInvoke((ushort*)_lpFileName_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "EncryptFileW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __lpFileName_native);
		}

		internal static bool EncryptFile(string path)
		{
			path = PathInternal.EnsureExtendedPrefixIfNeeded(path);
			return EncryptFilePrivate(path);
		}

		[LibraryImport("advapi32.dll", EntryPoint = "DecryptFileW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private unsafe static bool DecryptFileFilePrivate(string lpFileName, int dwReserved)
		{
			int num;
			int lastSystemError;
			fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpFileName))
			{
				void* _lpFileName_native = ptr;
				Marshal.SetLastSystemError(0);
				num = __PInvoke((ushort*)_lpFileName_native, dwReserved);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "DecryptFileW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __lpFileName_native, int __dwReserved_native);
		}

		internal static bool DecryptFile(string path)
		{
			path = PathInternal.EnsureExtendedPrefixIfNeeded(path);
			return DecryptFileFilePrivate(path, 0);
		}

		[LibraryImport("advapi32.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int EventActivityIdControl(ActivityControl ControlCode, ref Guid ActivityId)
		{
			int result;
			fixed (Guid* _ActivityId_native = &ActivityId)
			{
				result = __PInvoke(ControlCode, _ActivityId_native);
			}
			return result;
			[DllImport("advapi32.dll", EntryPoint = "EventActivityIdControl", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ActivityControl __ControlCode_native, Guid* __ActivityId_native);
		}

		[DllImport("advapi32.dll", ExactSpelling = true)]
		[LibraryImport("advapi32.dll")]
		internal unsafe static extern uint EventRegister(Guid* providerId, delegate* unmanaged<Guid*, int, byte, long, long, EVENT_FILTER_DESCRIPTOR*, void*, void> enableCallback, void* callbackContext, long* registrationHandle);

		[DllImport("advapi32.dll", ExactSpelling = true)]
		[LibraryImport("advapi32.dll")]
		internal unsafe static extern int EventSetInformation(long registrationHandle, EVENT_INFO_CLASS informationClass, void* eventInformation, uint informationLength);

		[LibraryImport("advapi32.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int EnumerateTraceGuidsEx(TRACE_QUERY_INFO_CLASS TraceQueryInfoClass, void* InBuffer, int InBufferSize, void* OutBuffer, int OutBufferSize, out int ReturnLength)
		{
			ReturnLength = 0;
			int result;
			fixed (int* _ReturnLength_native = &ReturnLength)
			{
				result = __PInvoke(TraceQueryInfoClass, InBuffer, InBufferSize, OutBuffer, OutBufferSize, _ReturnLength_native);
			}
			return result;
			[DllImport("advapi32.dll", EntryPoint = "EnumerateTraceGuidsEx", ExactSpelling = true)]
			unsafe static extern int __PInvoke(TRACE_QUERY_INFO_CLASS __TraceQueryInfoClass_native, void* __InBuffer_native, int __InBufferSize_native, void* __OutBuffer_native, int __OutBufferSize_native, int* __ReturnLength_native);
		}

		[DllImport("advapi32.dll", ExactSpelling = true)]
		[LibraryImport("advapi32.dll")]
		internal static extern uint EventUnregister(long registrationHandle);

		internal unsafe static int EventWriteTransfer(long registrationHandle, in EventDescriptor eventDescriptor, Guid* activityId, Guid* relatedActivityId, int userDataCount, EventProvider.EventData* userData)
		{
			int num = EventWriteTransfer_PInvoke(registrationHandle, in eventDescriptor, activityId, relatedActivityId, userDataCount, userData);
			if (num == 87 && relatedActivityId == null)
			{
				Guid empty = Guid.Empty;
				num = EventWriteTransfer_PInvoke(registrationHandle, in eventDescriptor, activityId, &empty, userDataCount, userData);
			}
			return num;
		}

		[LibraryImport("advapi32.dll", EntryPoint = "EventWriteTransfer")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static int EventWriteTransfer_PInvoke(long registrationHandle, in EventDescriptor eventDescriptor, Guid* activityId, Guid* relatedActivityId, int userDataCount, EventProvider.EventData* userData)
		{
			int result;
			fixed (EventDescriptor* _eventDescriptor_native = &eventDescriptor)
			{
				result = __PInvoke(registrationHandle, _eventDescriptor_native, activityId, relatedActivityId, userDataCount, userData);
			}
			return result;
			[DllImport("advapi32.dll", EntryPoint = "EventWriteTransfer", ExactSpelling = true)]
			unsafe static extern int __PInvoke(long __registrationHandle_native, EventDescriptor* __eventDescriptor_native, Guid* __activityId_native, Guid* __relatedActivityId_native, int __userDataCount_native, EventProvider.EventData* __userData_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool GetTokenInformation(SafeTokenHandle TokenHandle, TOKEN_INFORMATION_CLASS TokenInformationClass, void* TokenInformation, uint TokenInformationLength, out uint ReturnLength)
		{
			ReturnLength = 0u;
			bool result = false;
			int num = 0;
			SafeHandleMarshaller<SafeTokenHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(TokenHandle);
				fixed (uint* _ReturnLength_native = &ReturnLength)
				{
					nint _TokenHandle_native = managedToUnmanagedIn.ToUnmanaged();
					Marshal.SetLastSystemError(0);
					num = __PInvoke(_TokenHandle_native, TokenInformationClass, TokenInformation, TokenInformationLength, _ReturnLength_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "GetTokenInformation", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __TokenHandle_native, TOKEN_INFORMATION_CLASS __TokenInformationClass_native, void* __TokenInformation_native, uint __TokenInformationLength_native, uint* __ReturnLength_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool LookupAccountNameW(string lpSystemName, ref char lpAccountName, ref byte Sid, ref uint cbSid, ref char ReferencedDomainName, ref uint cchReferencedDomainName, out uint peUse)
		{
			peUse = 0u;
			int num;
			int lastSystemError;
			fixed (uint* _peUse_native = &peUse)
			{
				fixed (uint* _cchReferencedDomainName_native = &cchReferencedDomainName)
				{
					fixed (char* _ReferencedDomainName_native = &ReferencedDomainName)
					{
						fixed (uint* _cbSid_native = &cbSid)
						{
							fixed (byte* _Sid_native = &Sid)
							{
								fixed (char* _lpAccountName_native = &lpAccountName)
								{
									fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpSystemName))
									{
										void* _lpSystemName_native = ptr;
										Marshal.SetLastSystemError(0);
										num = __PInvoke((ushort*)_lpSystemName_native, _lpAccountName_native, _Sid_native, _cbSid_native, _ReferencedDomainName_native, _cchReferencedDomainName_native, _peUse_native);
										lastSystemError = Marshal.GetLastSystemError();
									}
								}
							}
						}
					}
				}
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "LookupAccountNameW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __lpSystemName_native, char* __lpAccountName_native, byte* __Sid_native, uint* __cbSid_native, char* __ReferencedDomainName_native, uint* __cchReferencedDomainName_native, uint* __peUse_native);
		}

		[LibraryImport("advapi32.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal unsafe static bool OpenProcessToken(nint ProcessHandle, int DesiredAccess, out SafeTokenHandle TokenHandle)
		{
			bool flag = false;
			TokenHandle = null;
			nint value = 0;
			bool result = false;
			SafeHandleMarshaller<SafeTokenHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeTokenHandle>.ManagedToUnmanagedOut();
			int lastSystemError;
			try
			{
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(ProcessHandle, DesiredAccess, &value);
				lastSystemError = Marshal.GetLastSystemError();
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				result = num != 0;
				TokenHandle = managedToUnmanagedOut.ToManaged();
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("advapi32.dll", EntryPoint = "OpenProcessToken", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __ProcessHandle_native, int __DesiredAccess_native, nint* __TokenHandle_native);
		}

		[DllImport("advapi32.dll", ExactSpelling = true)]
		[LibraryImport("advapi32.dll")]
		internal static extern int RegCloseKey(nint hKey);

		[LibraryImport("advapi32.dll", EntryPoint = "RegDeleteValueW", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int RegDeleteValue(SafeRegistryHandle hKey, string lpValueName)
		{
			int num = 0;
			SafeHandleMarshaller<SafeRegistryHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpValueName))
				{
					void* _lpValueName_native = ptr;
					return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), (ushort*)_lpValueName_native);
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("advapi32.dll", EntryPoint = "RegDeleteValueW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hKey_native, ushort* __lpValueName_native);
		}

		[LibraryImport("advapi32.dll", EntryPoint = "RegEnumKeyExW", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int RegEnumKeyEx(SafeRegistryHandle hKey, int dwIndex, ref char lpName, ref int lpcbName, int[] lpReserved, [Out] char[] lpClass, int[] lpcbClass, long[] lpftLastWriteTime)
		{
			int num = 0;
			SafeHandleMarshaller<SafeRegistryHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (long* ptr = &ArrayMarshaller<long, long>.ManagedToUnmanagedIn.GetPinnableReference(lpftLastWriteTime))
				{
					void* _lpftLastWriteTime_native = ptr;
					fixed (int* ptr2 = &ArrayMarshaller<int, int>.ManagedToUnmanagedIn.GetPinnableReference(lpcbClass))
					{
						void* _lpcbClass_native = ptr2;
						fixed (char* ptr3 = &ArrayMarshaller<char, char>.ManagedToUnmanagedIn.GetPinnableReference(lpClass))
						{
							void* _lpClass_native = ptr3;
							fixed (int* ptr4 = &ArrayMarshaller<int, int>.ManagedToUnmanagedIn.GetPinnableReference(lpReserved))
							{
								void* _lpReserved_native = ptr4;
								fixed (int* _lpcbName_native = &lpcbName)
								{
									fixed (char* _lpName_native = &lpName)
									{
										return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), dwIndex, _lpName_native, _lpcbName_native, (int*)_lpReserved_native, (char*)_lpClass_native, (int*)_lpcbClass_native, (long*)_lpftLastWriteTime_native);
									}
								}
							}
						}
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("advapi32.dll", EntryPoint = "RegEnumKeyExW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hKey_native, int __dwIndex_native, char* __lpName_native, int* __lpcbName_native, int* __lpReserved_native, char* __lpClass_native, int* __lpcbClass_native, long* __lpftLastWriteTime_native);
		}

		[LibraryImport("advapi32.dll", EntryPoint = "RegEnumValueW", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int RegEnumValue(SafeRegistryHandle hKey, int dwIndex, [Out] char[] lpValueName, ref int lpcbValueName, nint lpReserved_MustBeZero, int[] lpType, byte[] lpData, int[] lpcbData)
		{
			int num = 0;
			SafeHandleMarshaller<SafeRegistryHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (int* ptr = &ArrayMarshaller<int, int>.ManagedToUnmanagedIn.GetPinnableReference(lpcbData))
				{
					void* _lpcbData_native = ptr;
					fixed (byte* ptr2 = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(lpData))
					{
						void* _lpData_native = ptr2;
						fixed (int* ptr3 = &ArrayMarshaller<int, int>.ManagedToUnmanagedIn.GetPinnableReference(lpType))
						{
							void* _lpType_native = ptr3;
							fixed (int* _lpcbValueName_native = &lpcbValueName)
							{
								fixed (char* ptr4 = &ArrayMarshaller<char, char>.ManagedToUnmanagedIn.GetPinnableReference(lpValueName))
								{
									void* _lpValueName_native = ptr4;
									return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), dwIndex, (char*)_lpValueName_native, _lpcbValueName_native, lpReserved_MustBeZero, (int*)_lpType_native, (byte*)_lpData_native, (int*)_lpcbData_native);
								}
							}
						}
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("advapi32.dll", EntryPoint = "RegEnumValueW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hKey_native, int __dwIndex_native, char* __lpValueName_native, int* __lpcbValueName_native, nint __lpReserved_MustBeZero_native, int* __lpType_native, byte* __lpData_native, int* __lpcbData_native);
		}

		[LibraryImport("advapi32.dll", EntryPoint = "RegOpenKeyExW", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int RegOpenKeyEx(SafeRegistryHandle hKey, string lpSubKey, int ulOptions, int samDesired, out SafeRegistryHandle hkResult)
		{
			bool flag = false;
			hkResult = null;
			nint value = 0;
			int result = 0;
			SafeHandleMarshaller<SafeRegistryHandle>.ManagedToUnmanagedOut managedToUnmanagedOut = new SafeHandleMarshaller<SafeRegistryHandle>.ManagedToUnmanagedOut();
			SafeHandleMarshaller<SafeRegistryHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpSubKey))
				{
					void* _lpSubKey_native = ptr;
					result = __PInvoke(managedToUnmanagedIn.ToUnmanaged(), (ushort*)_lpSubKey_native, ulOptions, samDesired, &value);
				}
				flag = true;
				managedToUnmanagedOut.FromUnmanaged(value);
				hkResult = managedToUnmanagedOut.ToManaged();
				return result;
			}
			finally
			{
				if (flag)
				{
					managedToUnmanagedOut.Free();
				}
				managedToUnmanagedIn.Free();
			}
			[DllImport("advapi32.dll", EntryPoint = "RegOpenKeyExW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hKey_native, ushort* __lpSubKey_native, int __ulOptions_native, int __samDesired_native, nint* __hkResult_native);
		}

		[LibraryImport("advapi32.dll", EntryPoint = "RegQueryValueExW", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int RegQueryValueEx(SafeRegistryHandle hKey, string lpValueName, int* lpReserved, int* lpType, byte* lpData, uint* lpcbData)
		{
			int num = 0;
			SafeHandleMarshaller<SafeRegistryHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpValueName))
				{
					void* _lpValueName_native = ptr;
					return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), (ushort*)_lpValueName_native, lpReserved, lpType, lpData, lpcbData);
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("advapi32.dll", EntryPoint = "RegQueryValueExW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hKey_native, ushort* __lpValueName_native, int* __lpReserved_native, int* __lpType_native, byte* __lpData_native, uint* __lpcbData_native);
		}

		[LibraryImport("advapi32.dll", EntryPoint = "RegSetValueExW", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int RegSetValueEx(SafeRegistryHandle hKey, string lpValueName, int Reserved, int dwType, string lpData, int cbData)
		{
			int num = 0;
			SafeHandleMarshaller<SafeRegistryHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(hKey);
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpData))
				{
					void* _lpData_native = ptr;
					fixed (char* ptr2 = &Utf16StringMarshaller.GetPinnableReference(lpValueName))
					{
						void* _lpValueName_native = ptr2;
						return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), (ushort*)_lpValueName_native, Reserved, dwType, (ushort*)_lpData_native, cbData);
					}
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("advapi32.dll", EntryPoint = "RegSetValueExW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hKey_native, ushort* __lpValueName_native, int __Reserved_native, int __dwType_native, ushort* __lpData_native, int __cbData_native);
		}
	}

	internal static class BCrypt
	{
		internal enum NTSTATUS : uint
		{
			STATUS_SUCCESS = 0u,
			STATUS_UNSUCCESSFUL = 3221225473u,
			STATUS_NOT_FOUND = 3221226021u,
			STATUS_INVALID_PARAMETER = 3221225485u,
			STATUS_NO_MEMORY = 3221225495u,
			STATUS_BUFFER_TOO_SMALL = 3221225507u,
			STATUS_AUTH_TAG_MISMATCH = 3221266434u
		}

		[DllImport("BCrypt.dll", ExactSpelling = true)]
		[LibraryImport("BCrypt.dll")]
		internal unsafe static extern NTSTATUS BCryptGenRandom(nint hAlgorithm, byte* pbBuffer, int cbBuffer, int dwFlags);
	}

	internal static class Crypt32
	{
		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool CryptProtectMemory(SafeBuffer pData, uint cbData, uint dwFlags)
		{
			bool result = false;
			SafeHandleMarshaller<SafeBuffer>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pData);
				nint _pData_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_pData_native, cbData, dwFlags);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CryptProtectMemory", ExactSpelling = true)]
			static extern int __PInvoke(nint __pData_native, uint __cbData_native, uint __dwFlags_native);
		}

		[LibraryImport("crypt32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static bool CryptUnprotectMemory(SafeBuffer pData, uint cbData, uint dwFlags)
		{
			bool result = false;
			SafeHandleMarshaller<SafeBuffer>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			int lastSystemError;
			try
			{
				managedToUnmanagedIn.FromManaged(pData);
				nint _pData_native = managedToUnmanagedIn.ToUnmanaged();
				Marshal.SetLastSystemError(0);
				int num = __PInvoke(_pData_native, cbData, dwFlags);
				lastSystemError = Marshal.GetLastSystemError();
				result = num != 0;
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("crypt32.dll", EntryPoint = "CryptUnprotectMemory", ExactSpelling = true)]
			static extern int __PInvoke(nint __pData_native, uint __cbData_native, uint __dwFlags_native);
		}
	}

	internal enum BOOLEAN : byte
	{
		FALSE,
		TRUE
	}

	internal static class NtDll
	{
		public enum CreateDisposition : uint
		{
			FILE_SUPERSEDE,
			FILE_OPEN,
			FILE_CREATE,
			FILE_OPEN_IF,
			FILE_OVERWRITE,
			FILE_OVERWRITE_IF
		}

		public enum CreateOptions : uint
		{
			FILE_DIRECTORY_FILE = 1u,
			FILE_WRITE_THROUGH = 2u,
			FILE_SEQUENTIAL_ONLY = 4u,
			FILE_NO_INTERMEDIATE_BUFFERING = 8u,
			FILE_SYNCHRONOUS_IO_ALERT = 0x10u,
			FILE_SYNCHRONOUS_IO_NONALERT = 0x20u,
			FILE_NON_DIRECTORY_FILE = 0x40u,
			FILE_CREATE_TREE_CONNECTION = 0x80u,
			FILE_COMPLETE_IF_OPLOCKED = 0x100u,
			FILE_NO_EA_KNOWLEDGE = 0x200u,
			FILE_RANDOM_ACCESS = 0x800u,
			FILE_DELETE_ON_CLOSE = 0x1000u,
			FILE_OPEN_BY_FILE_ID = 0x2000u,
			FILE_OPEN_FOR_BACKUP_INTENT = 0x4000u,
			FILE_NO_COMPRESSION = 0x8000u,
			FILE_OPEN_REQUIRING_OPLOCK = 0x10000u,
			FILE_DISALLOW_EXCLUSIVE = 0x20000u,
			FILE_SESSION_AWARE = 0x40000u,
			FILE_RESERVE_OPFILTER = 0x100000u,
			FILE_OPEN_REPARSE_POINT = 0x200000u,
			FILE_OPEN_NO_RECALL = 0x400000u
		}

		[Flags]
		public enum DesiredAccess : uint
		{
			FILE_READ_DATA = 1u,
			FILE_LIST_DIRECTORY = FILE_READ_DATA,
			FILE_WRITE_DATA = 2u,
			FILE_ADD_FILE = FILE_WRITE_DATA,
			FILE_APPEND_DATA = 4u,
			FILE_ADD_SUBDIRECTORY = FILE_APPEND_DATA,
			FILE_CREATE_PIPE_INSTANCE = FILE_APPEND_DATA,
			FILE_READ_EA = 8u,
			FILE_WRITE_EA = 0x10u,
			FILE_EXECUTE = 0x20u,
			FILE_TRAVERSE = FILE_EXECUTE,
			FILE_DELETE_CHILD = 0x40u,
			FILE_READ_ATTRIBUTES = 0x80u,
			FILE_WRITE_ATTRIBUTES = 0x100u,
			FILE_ALL_ACCESS = 0xF01FFu,
			DELETE = 0x10000u,
			READ_CONTROL = 0x20000u,
			WRITE_DAC = 0x40000u,
			WRITE_OWNER = 0x80000u,
			SYNCHRONIZE = 0x100000u,
			STANDARD_RIGHTS_READ = READ_CONTROL,
			STANDARD_RIGHTS_WRITE = READ_CONTROL,
			STANDARD_RIGHTS_EXECUTE = READ_CONTROL,
			FILE_GENERIC_READ = 0x80000000u,
			FILE_GENERIC_WRITE = 0x40000000u,
			FILE_GENERIC_EXECUTE = 0x20000000u
		}

		public struct IO_STATUS_BLOCK
		{
			[StructLayout(LayoutKind.Explicit)]
			public struct IO_STATUS
			{
				[FieldOffset(0)]
				public uint Status;

				[FieldOffset(0)]
				public nint Pointer;
			}

			public IO_STATUS Status;

			public nint Information;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct FILE_FULL_DIR_INFORMATION
		{
			public uint NextEntryOffset;

			public uint FileIndex;

			public LongFileTime CreationTime;

			public LongFileTime LastAccessTime;

			public LongFileTime LastWriteTime;

			public LongFileTime ChangeTime;

			public long EndOfFile;

			public long AllocationSize;

			public FileAttributes FileAttributes;

			public uint FileNameLength;

			public uint EaSize;

			private char _fileName;

			public ReadOnlySpan<char> FileName => MemoryMarshal.CreateReadOnlySpan(in _fileName, (int)FileNameLength / 2);

			public unsafe static FILE_FULL_DIR_INFORMATION* GetNextInfo(FILE_FULL_DIR_INFORMATION* info)
			{
				if (info == null)
				{
					return null;
				}
				uint nextEntryOffset = info->NextEntryOffset;
				if (nextEntryOffset == 0)
				{
					return null;
				}
				return (FILE_FULL_DIR_INFORMATION*)((byte*)info + nextEntryOffset);
			}
		}

		public enum FILE_INFORMATION_CLASS : uint
		{
			FileDirectoryInformation = 1u,
			FileFullDirectoryInformation,
			FileBothDirectoryInformation,
			FileBasicInformation,
			FileStandardInformation,
			FileInternalInformation,
			FileEaInformation,
			FileAccessInformation,
			FileNameInformation,
			FileRenameInformation,
			FileLinkInformation,
			FileNamesInformation,
			FileDispositionInformation,
			FilePositionInformation,
			FileFullEaInformation,
			FileModeInformation,
			FileAlignmentInformation,
			FileAllInformation,
			FileAllocationInformation,
			FileEndOfFileInformation,
			FileAlternateNameInformation,
			FileStreamInformation,
			FilePipeInformation,
			FilePipeLocalInformation,
			FilePipeRemoteInformation,
			FileMailslotQueryInformation,
			FileMailslotSetInformation,
			FileCompressionInformation,
			FileObjectIdInformation,
			FileCompletionInformation,
			FileMoveClusterInformation,
			FileQuotaInformation,
			FileReparsePointInformation,
			FileNetworkOpenInformation,
			FileAttributeTagInformation,
			FileTrackingInformation,
			FileIdBothDirectoryInformation,
			FileIdFullDirectoryInformation,
			FileValidDataLengthInformation,
			FileShortNameInformation,
			FileIoCompletionNotificationInformation,
			FileIoStatusBlockRangeInformation,
			FileIoPriorityHintInformation,
			FileSfioReserveInformation,
			FileSfioVolumeInformation,
			FileHardLinkInformation,
			FileProcessIdsUsingFileInformation,
			FileNormalizedNameInformation,
			FileNetworkPhysicalNameInformation,
			FileIdGlobalTxDirectoryInformation,
			FileIsRemoteDeviceInformation,
			FileUnusedInformation,
			FileNumaNodeInformation,
			FileStandardLinkInformation,
			FileRemoteProtocolInformation,
			FileRenameInformationBypassAccessCheck,
			FileLinkInformationBypassAccessCheck,
			FileVolumeNameInformation,
			FileIdInformation,
			FileIdExtdDirectoryInformation,
			FileReplaceCompletionInformation,
			FileHardLinkFullIdInformation,
			FileIdExtdBothDirectoryInformation,
			FileDispositionInformationEx,
			FileRenameInformationEx,
			FileRenameInformationExBypassAccessCheck,
			FileDesiredStorageClassInformation,
			FileStatInformation
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct RTL_OSVERSIONINFOEX
		{
			internal uint dwOSVersionInfoSize;

			internal uint dwMajorVersion;

			internal uint dwMinorVersion;

			internal uint dwBuildNumber;

			internal uint dwPlatformId;

			internal unsafe fixed char szCSDVersion[128];
		}

		internal struct SYSTEM_LEAP_SECOND_INFORMATION
		{
			public BOOLEAN Enabled;

			public uint Flags;
		}

		[DllImport("ntdll.dll", ExactSpelling = true)]
		[LibraryImport("ntdll.dll")]
		private unsafe static extern uint NtCreateFile(nint* FileHandle, DesiredAccess DesiredAccess, OBJECT_ATTRIBUTES* ObjectAttributes, IO_STATUS_BLOCK* IoStatusBlock, long* AllocationSize, FileAttributes FileAttributes, FileShare ShareAccess, CreateDisposition CreateDisposition, CreateOptions CreateOptions, void* EaBuffer, uint EaLength);

		internal unsafe static (uint status, nint handle) CreateFile(ReadOnlySpan<char> path, nint rootDirectory, CreateDisposition createDisposition, DesiredAccess desiredAccess = DesiredAccess.SYNCHRONIZE | DesiredAccess.FILE_GENERIC_READ, FileShare shareAccess = FileShare.ReadWrite | FileShare.Delete, FileAttributes fileAttributes = FileAttributes.None, CreateOptions createOptions = CreateOptions.FILE_SYNCHRONOUS_IO_NONALERT, ObjectAttributes objectAttributes = ObjectAttributes.OBJ_CASE_INSENSITIVE, void* eaBuffer = null, uint eaLength = 0u, long* preallocationSize = null, SECURITY_QUALITY_OF_SERVICE* securityQualityOfService = null)
		{
			fixed (char* reference = &MemoryMarshal.GetReference(path))
			{
				UNICODE_STRING uNICODE_STRING = new UNICODE_STRING
				{
					Length = checked((ushort)(path.Length * 2)),
					MaximumLength = checked((ushort)(path.Length * 2)),
					Buffer = (nint)reference
				};
				OBJECT_ATTRIBUTES oBJECT_ATTRIBUTES = new OBJECT_ATTRIBUTES(&uNICODE_STRING, objectAttributes, rootDirectory, securityQualityOfService);
				Unsafe.SkipInit(out nint item);
				Unsafe.SkipInit(out IO_STATUS_BLOCK iO_STATUS_BLOCK);
				return (status: NtCreateFile(&item, desiredAccess, &oBJECT_ATTRIBUTES, &iO_STATUS_BLOCK, preallocationSize, fileAttributes, shareAccess, createDisposition, createOptions, eaBuffer, eaLength), handle: item);
			}
		}

		[DllImport("ntdll.dll", ExactSpelling = true)]
		[LibraryImport("ntdll.dll")]
		public static extern uint RtlNtStatusToDosError(int Status);

		[DllImport("ntdll.dll", ExactSpelling = true)]
		[LibraryImport("ntdll.dll")]
		public unsafe static extern int NtQueryDirectoryFile(nint FileHandle, nint Event, nint ApcRoutine, nint ApcContext, IO_STATUS_BLOCK* IoStatusBlock, nint FileInformation, uint Length, FILE_INFORMATION_CLASS FileInformationClass, BOOLEAN ReturnSingleEntry, UNICODE_STRING* FileName, BOOLEAN RestartScan);

		[LibraryImport("ntdll.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int NtQueryInformationFile(SafeFileHandle FileHandle, out IO_STATUS_BLOCK IoStatusBlock, void* FileInformation, uint Length, uint FileInformationClass)
		{
			IoStatusBlock = default;
			int num = 0;
			SafeHandleMarshaller<SafeFileHandle>.ManagedToUnmanagedIn managedToUnmanagedIn = default;
			try
			{
				managedToUnmanagedIn.FromManaged(FileHandle);
				fixed (IO_STATUS_BLOCK* _IoStatusBlock_native = &IoStatusBlock)
				{
					return __PInvoke(managedToUnmanagedIn.ToUnmanaged(), _IoStatusBlock_native, FileInformation, Length, FileInformationClass);
				}
			}
			finally
			{
				managedToUnmanagedIn.Free();
			}
			[DllImport("ntdll.dll", EntryPoint = "NtQueryInformationFile", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __FileHandle_native, IO_STATUS_BLOCK* __IoStatusBlock_native, void* __FileInformation_native, uint __Length_native, uint __FileInformationClass_native);
		}

		[DllImport("ntdll.dll", ExactSpelling = true)]
		[LibraryImport("ntdll.dll")]
		internal unsafe static extern uint NtQuerySystemInformation(int SystemInformationClass, void* SystemInformation, uint SystemInformationLength, uint* ReturnLength);

		[LibraryImport("ntdll.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		private unsafe static int RtlGetVersion(ref RTL_OSVERSIONINFOEX lpVersionInformation)
		{
			int result;
			fixed (RTL_OSVERSIONINFOEX* _lpVersionInformation_native = &lpVersionInformation)
			{
				result = __PInvoke(_lpVersionInformation_native);
			}
			return result;
			[DllImport("ntdll.dll", EntryPoint = "RtlGetVersion", ExactSpelling = true)]
			unsafe static extern int __PInvoke(RTL_OSVERSIONINFOEX* __lpVersionInformation_native);
		}

		internal unsafe static int RtlGetVersionEx(out RTL_OSVERSIONINFOEX osvi)
		{
			osvi = default;
			osvi.dwOSVersionInfoSize = (uint)sizeof(RTL_OSVERSIONINFOEX);
			return RtlGetVersion(ref osvi);
		}
	}

	internal static class StatusOptions
	{
		internal static bool NT_SUCCESS(uint ntStatus)
		{
			return (int)ntStatus >= 0;
		}
	}

	internal struct UNICODE_STRING
	{
		internal ushort Length;

		internal ushort MaximumLength;

		internal nint Buffer;
	}

	internal struct SECURITY_QUALITY_OF_SERVICE
	{
		public uint Length;

		public ImpersonationLevel ImpersonationLevel;

		public ContextTrackingMode ContextTrackingMode;

		public BOOLEAN EffectiveOnly;
	}

	public enum ImpersonationLevel : uint
	{
		Anonymous,
		Identification,
		Impersonation,
		Delegation
	}

	public enum ContextTrackingMode : byte
	{
		Static,
		Dynamic
	}

	internal unsafe struct OBJECT_ATTRIBUTES(UNICODE_STRING* objectName, ObjectAttributes attributes, nint rootDirectory, SECURITY_QUALITY_OF_SERVICE* securityQualityOfService = null)
	{
		public unsafe uint Length = (uint)sizeof(OBJECT_ATTRIBUTES);

		public nint RootDirectory = rootDirectory;

		public unsafe UNICODE_STRING* ObjectName = objectName;

		public ObjectAttributes Attributes = attributes;

		public unsafe void* SecurityDescriptor = null;

		public unsafe SECURITY_QUALITY_OF_SERVICE* SecurityQualityOfService = securityQualityOfService;
	}

	[Flags]
	public enum ObjectAttributes : uint
	{
		OBJ_INHERIT = 2u,
		OBJ_PERMANENT = 0x10u,
		OBJ_EXCLUSIVE = 0x20u,
		OBJ_CASE_INSENSITIVE = 0x40u,
		OBJ_OPENIF = 0x80u,
		OBJ_OPENLINK = 0x100u
	}

	internal static class OleAut32
	{
		[LibraryImport("oleaut32.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static nint SysAllocStringByteLen(byte[] str, uint len)
		{
			nint result;
			fixed (byte* ptr = &ArrayMarshaller<byte, byte>.ManagedToUnmanagedIn.GetPinnableReference(str))
			{
				void* _str_native = ptr;
				result = __PInvoke((byte*)_str_native, len);
			}
			return result;
			[DllImport("oleaut32.dll", EntryPoint = "SysAllocStringByteLen", ExactSpelling = true)]
			unsafe static extern nint __PInvoke(byte* __str_native, uint __len_native);
		}

		[DllImport("oleaut32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		[LibraryImport("oleaut32.dll", StringMarshalling = StringMarshalling.Utf16)]
		internal static extern nint SysAllocStringLen(nint src, uint len);

		[DllImport("oleaut32.dll", ExactSpelling = true)]
		[LibraryImport("oleaut32.dll")]
		internal static extern void SysFreeString(nint bstr);
	}

	internal static class Ole32
	{
		[LibraryImport("ole32.dll", StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int CLSIDFromProgID(string lpszProgID, out Guid lpclsid)
		{
			lpclsid = default;
			int result;
			fixed (Guid* _lpclsid_native = &lpclsid)
			{
				fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpszProgID))
				{
					void* _lpszProgID_native = ptr;
					result = __PInvoke((ushort*)_lpszProgID_native, _lpclsid_native);
				}
			}
			return result;
			[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", ExactSpelling = true)]
			unsafe static extern int __PInvoke(ushort* __lpszProgID_native, Guid* __lpclsid_native);
		}

		[DllImport("ole32.dll", ExactSpelling = true)]
		[LibraryImport("ole32.dll")]
		internal unsafe static extern int CoCreateGuid(Guid* guid);

		[LibraryImport("ole32.dll")]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int CoGetStandardMarshal(ref Guid riid, nint pv, int dwDestContext, nint pvDestContext, int mshlflags, out nint ppMarshal)
		{
			ppMarshal = 0;
			int result;
			fixed (nint* _ppMarshal_native = &ppMarshal)
			{
				fixed (Guid* _riid_native = &riid)
				{
					result = __PInvoke(_riid_native, pv, dwDestContext, pvDestContext, mshlflags, _ppMarshal_native);
				}
			}
			return result;
			[DllImport("ole32.dll", EntryPoint = "CoGetStandardMarshal", ExactSpelling = true)]
			unsafe static extern int __PInvoke(Guid* __riid_native, nint __pv_native, int __dwDestContext_native, nint __pvDestContext_native, int __mshlflags_native, nint* __ppMarshal_native);
		}

		[DllImport("ole32.dll", ExactSpelling = true)]
		[LibraryImport("ole32.dll")]
		internal static extern nint CoTaskMemAlloc(nuint cb);

		[DllImport("ole32.dll", ExactSpelling = true)]
		[LibraryImport("ole32.dll")]
		internal static extern nint CoTaskMemRealloc(nint pv, nuint cb);

		[DllImport("ole32.dll", ExactSpelling = true)]
		[LibraryImport("ole32.dll")]
		internal static extern void CoTaskMemFree(nint ptr);

		[DllImport("ole32.dll", ExactSpelling = true)]
		[LibraryImport("ole32.dll")]
		internal static extern void PropVariantClear(nint pObject);
	}

	internal static class Secur32
	{
		[LibraryImport("secur32.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static BOOLEAN GetUserNameExW(int NameFormat, ref char lpNameBuffer, ref uint lpnSize)
		{
			BOOLEAN result;
			int lastSystemError;
			fixed (uint* _lpnSize_native = &lpnSize)
			{
				fixed (char* _lpNameBuffer_native = &lpNameBuffer)
				{
					Marshal.SetLastSystemError(0);
					result = __PInvoke(NameFormat, _lpNameBuffer_native, _lpnSize_native);
					lastSystemError = Marshal.GetLastSystemError();
				}
			}
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("secur32.dll", EntryPoint = "GetUserNameExW", ExactSpelling = true)]
			unsafe static extern BOOLEAN __PInvoke(int __NameFormat_native, char* __lpNameBuffer_native, uint* __lpnSize_native);
		}
	}

	internal static class Shell32
	{
		[LibraryImport("shell32.dll", SetLastError = false, StringMarshalling = StringMarshalling.Utf16)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int SHGetKnownFolderPath(in Guid rfid, uint dwFlags, nint hToken, out string ppszPath)
		{
			bool flag = false;
			ppszPath = null;
			ushort* unmanaged = default;
			int result = 0;
			try
			{
				fixed (Guid* _rfid_native = &rfid)
				{
					result = __PInvoke(_rfid_native, dwFlags, hToken, &unmanaged);
				}
				flag = true;
				ppszPath = Utf16StringMarshaller.ConvertToManaged(unmanaged);
				return result;
			}
			finally
			{
				if (flag)
				{
					Utf16StringMarshaller.Free(unmanaged);
				}
			}
			[DllImport("shell32.dll", EntryPoint = "SHGetKnownFolderPath", ExactSpelling = true)]
			unsafe static extern int __PInvoke(Guid* __rfid_native, uint __dwFlags_native, nint __hToken_native, ushort** __ppszPath_native);
		}
	}

	internal static class Ucrtbase
	{
		[DllImport("ucrtbase.dll", ExactSpelling = true)]
		[LibraryImport("ucrtbase.dll")]
		[UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
		internal unsafe static extern void* _aligned_malloc(nuint size, nuint alignment);

		[DllImport("ucrtbase.dll", ExactSpelling = true)]
		[LibraryImport("ucrtbase.dll")]
		[UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
		internal unsafe static extern void _aligned_free(void* ptr);

		[DllImport("ucrtbase.dll", ExactSpelling = true)]
		[LibraryImport("ucrtbase.dll")]
		[UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
		internal unsafe static extern void* _aligned_realloc(void* ptr, nuint size, nuint alignment);

		[DllImport("ucrtbase.dll", ExactSpelling = true)]
		[LibraryImport("ucrtbase.dll")]
		[UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
		internal unsafe static extern void* calloc(nuint num, nuint size);

		[DllImport("ucrtbase.dll", ExactSpelling = true)]
		[LibraryImport("ucrtbase.dll")]
		[UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
		internal unsafe static extern void free(void* ptr);

		[DllImport("ucrtbase.dll", ExactSpelling = true)]
		[LibraryImport("ucrtbase.dll")]
		[UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
		internal unsafe static extern void* malloc(nuint size);

		[DllImport("ucrtbase.dll", ExactSpelling = true)]
		[LibraryImport("ucrtbase.dll")]
		[UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
		internal unsafe static extern void* realloc(void* ptr, nuint new_size);
	}

	internal static class User32
	{
		internal struct USEROBJECTFLAGS
		{
			public int fInherit;

			public int fReserved;

			public int dwFlags;
		}

		[LibraryImport("user32.dll", EntryPoint = "LoadStringW", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		internal unsafe static int LoadString(nint hInstance, uint uID, char* lpBuffer, int cchBufferMax)
		{
			Marshal.SetLastSystemError(0);
			int result = __PInvoke(hInstance, uID, lpBuffer, cchBufferMax);
			Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
			return result;
			[DllImport("user32.dll", EntryPoint = "LoadStringW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hInstance_native, uint __uID_native, char* __lpBuffer_native, int __cchBufferMax_native);
		}

		[DllImport("user32.dll", EntryPoint = "SendMessageTimeoutW", ExactSpelling = true)]
		[LibraryImport("user32.dll", EntryPoint = "SendMessageTimeoutW")]
		public unsafe static extern nint SendMessageTimeout(nint hWnd, int msg, nint wParam, nint lParam, int flags, int timeout, nint* pdwResult);

		[DllImport("user32.dll", ExactSpelling = true)]
		[LibraryImport("user32.dll")]
		internal static extern nint GetProcessWindowStation();

		[LibraryImport("user32.dll", SetLastError = true)]
		[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "42.42.42.42")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public unsafe static bool GetUserObjectInformationW(nint hObj, int nIndex, void* pvBuffer, uint nLength, ref uint lpnLengthNeeded)
		{
			int num;
			int lastSystemError;
			fixed (uint* _lpnLengthNeeded_native = &lpnLengthNeeded)
			{
				Marshal.SetLastSystemError(0);
				num = __PInvoke(hObj, nIndex, pvBuffer, nLength, _lpnLengthNeeded_native);
				lastSystemError = Marshal.GetLastSystemError();
			}
			bool result = num != 0;
			Marshal.SetLastPInvokeError(lastSystemError);
			return result;
			[DllImport("user32.dll", EntryPoint = "GetUserObjectInformationW", ExactSpelling = true)]
			unsafe static extern int __PInvoke(nint __hObj_native, int __nIndex_native, void* __pvBuffer_native, uint __nLength_native, uint* __lpnLengthNeeded_native);
		}
	}

	internal struct LongFileTime
	{
		internal long TicksSince1601;

		internal DateTimeOffset ToDateTimeOffset()
		{
			return new DateTimeOffset(DateTime.FromFileTimeUtc(TicksSince1601));
		}
	}

	internal static bool CallStringMethod<TArg1, TArg2, TArg3>(SpanFunc<char, TArg1, TArg2, TArg3, Globalization.ResultCode> interopCall, TArg1 arg1, TArg2 arg2, TArg3 arg3, out string result)
	{
		Span<char> span = stackalloc char[256];
		switch (interopCall(span, arg1, arg2, arg3))
		{
		case Globalization.ResultCode.Success:
			result = span.Slice(0, span.IndexOf('\0')).ToString();
			return true;
		case Globalization.ResultCode.InsufficientBuffer:
			span = new char[1280];
			if (interopCall(span, arg1, arg2, arg3) == Globalization.ResultCode.Success)
			{
				result = span.Slice(0, span.IndexOf('\0')).ToString();
				return true;
			}
			break;
		}
		result = null;
		return false;
	}

	internal unsafe static void GetRandomBytes(byte* buffer, int length)
	{
		switch (BCrypt.BCryptGenRandom(IntPtr.Zero, buffer, length, 2))
		{
		case BCrypt.NTSTATUS.STATUS_NO_MEMORY:
			throw new OutOfMemoryException();
		default:
			throw new InvalidOperationException();
		case BCrypt.NTSTATUS.STATUS_SUCCESS:
			break;
		}
	}
}
