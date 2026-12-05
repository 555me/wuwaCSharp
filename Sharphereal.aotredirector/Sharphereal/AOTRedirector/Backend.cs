using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Sharphereal.AOTRedirector.Attributes;

namespace Sharphereal.AOTRedirector;

public sealed class Backend
{
	public string assemblyName;

	public bool patchSwitch;

	private byte[] MethodChunkSwitches = new byte[1288];

	private byte[] MethodSwitches = new byte[10086];

	private Dictionary<int, Delegate> MethodRedirectDelegates = new Dictionary<int, Delegate>();

	private Dictionary<(Type, int), Delegate> GenericMethodRedirectDelegates = new Dictionary<(Type, int), Delegate>();

	private Dictionary<(Type, int), Delegate> GenericTypeMethodRedirectDelegates = new Dictionary<(Type, int), Delegate>();

	private Dictionary<int, MethodInfo> GenericRedirectMethodInfos = new Dictionary<int, MethodInfo>();

	private Dictionary<Type, Type> SourceGenericTypeToRedirectGenericDefinitionTypes = new Dictionary<Type, Type>();

	private Dictionary<Type, Type> SourceGenericTypeToRedirectGenericInstanceTypes = new Dictionary<Type, Type>();

	private ConditionalWeakTable<object, object> FieldRedirectExtensions = new ConditionalWeakTable<object, object>();

	public Backend(string assemblyName)
	{
		this.assemblyName = assemblyName;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool HasMethodChunkRedirect(int cid)
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool HasMethodRedirect(int chunkID, int methodID)
	{
		if (!HasMethodChunkRedirect(chunkID))
		{
			return false;
		}
		byte b = MethodSwitches[methodID / 8];
		return b != 0 && (b & (1 << methodID % 8)) != 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetMethodRedirect(int mid)
	{
		ref byte reference = ref MethodSwitches[mid / 8];
		reference = (byte)(reference | (1 << mid % 8));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetRedirectDelegate(int mid, Delegate @delegate)
	{
		MethodRedirectDelegates.Add(mid, @delegate);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetRedirectGenericMethodInfo(int mid, MethodInfo methodInfo)
	{
		GenericRedirectMethodInfos.Add(mid, methodInfo);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetRedirectGenericType(Type sourceGenericDefinitionType, Type destinationGenericDefinitionType)
	{
		SourceGenericTypeToRedirectGenericDefinitionTypes.Add(sourceGenericDefinitionType, destinationGenericDefinitionType);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T GetRedirectDelegate<T>(int mid) where T : Delegate
	{
		return (T)MethodRedirectDelegates[mid];
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public TDelegate GetRedirectGenericMethodDelegate<TDelegate>(int mid) where TDelegate : Delegate
	{
		Type typeFromHandle = typeof(TDelegate);
		(Type, int) key = (typeFromHandle, mid);
		if (GenericMethodRedirectDelegates.TryGetValue(key, out Delegate value))
		{
			return (TDelegate)value;
		}
		MethodInfo methodInfo = GenericRedirectMethodInfos[mid];
		MethodInfo methodInfo2 = methodInfo.MakeGenericMethod(typeFromHandle.GenericTypeArguments);
		value = methodInfo2.CreateDelegate(typeFromHandle);
		GenericMethodRedirectDelegates.Add(key, value);
		return (TDelegate)value;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public TDelegate GetRedirectGenericMethodDelegate<TDelegate, TMethodGenericTypeProvider>(int mid) where TDelegate : Delegate
	{
		Type typeFromHandle = typeof(TMethodGenericTypeProvider);
		(Type, int) key = (typeFromHandle, mid);
		if (GenericMethodRedirectDelegates.TryGetValue(key, out Delegate value))
		{
			return (TDelegate)value;
		}
		MethodInfo methodInfo = GenericRedirectMethodInfos[mid];
		MethodInfo methodInfo2 = methodInfo.MakeGenericMethod(typeFromHandle.GenericTypeArguments);
		return (TDelegate)methodInfo2.CreateDelegate(typeof(TDelegate));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private (Type, int) FindRedirectGenericType(int mid, Type sourceGenericInstanceType)
	{
		if (SourceGenericTypeToRedirectGenericInstanceTypes.TryGetValue(sourceGenericInstanceType, out Type value))
		{
			return (value, mid);
		}
		value = SourceGenericTypeToRedirectGenericDefinitionTypes[sourceGenericInstanceType.GetGenericTypeDefinition()].MakeGenericType(sourceGenericInstanceType.GenericTypeArguments);
		SourceGenericTypeToRedirectGenericInstanceTypes.Add(sourceGenericInstanceType, value);
		return (value, mid);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private MethodInfo FindRedirectGenericTypeMethodInfo(int mid, Type sourceGenericInstanceType, Type redirectGenericInstanceType)
	{
		MethodInfo[] methods = redirectGenericInstanceType.GetMethods();
		foreach (MethodInfo methodInfo in methods)
		{
			if (methodInfo.GetCustomAttribute(typeof(RedirectAttribute)) is RedirectAttribute redirectAttribute && redirectAttribute.RRID == mid)
			{
				return methodInfo;
			}
		}
		MethodInfo methodInfo2 = sourceGenericInstanceType.GetMethods().First((MethodInfo x) =>
		{
			int metadataToken = x.MetadataToken;
			int num = metadataToken & 0xFFFFFF;
			return num == mid;
		});
		return redirectGenericInstanceType.GetMethod(methodInfo2.Name, BindingFlags.Static | BindingFlags.Public);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public TDelegate GetRedirectGenericTypeMethodDelegate<TDelegate, TGenericType>(int mid) where TDelegate : Delegate
	{
		Type typeFromHandle = typeof(TDelegate);
		Type typeFromHandle2 = typeof(TGenericType);
		(Type, int) key = FindRedirectGenericType(mid, typeFromHandle2);
		if (GenericTypeMethodRedirectDelegates.TryGetValue(key, out Delegate value))
		{
			return (TDelegate)value;
		}
		MethodInfo methodInfo = FindRedirectGenericTypeMethodInfo(mid, typeFromHandle2, key.Item1);
		value = methodInfo.CreateDelegate(typeFromHandle);
		if ((object)value == null)
		{
			throw new Exception($"Unable to create redirect delegate by method RRID: {mid}");
		}
		GenericTypeMethodRedirectDelegates.Add(key, value);
		return (TDelegate)value;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public TDelegate GetRedirectGenericTypeGenericMethodDelegate<TDelegate, TGenericType, TMethodGenericTypeProvider>(int mid) where TDelegate : Delegate
	{
		Type typeFromHandle = typeof(TGenericType);
		(Type, int) key = FindRedirectGenericType(mid, typeFromHandle);
		if (GenericTypeMethodRedirectDelegates.TryGetValue(key, out Delegate value))
		{
			return (TDelegate)value;
		}
		MethodInfo methodInfo = FindRedirectGenericTypeMethodInfo(mid, typeFromHandle, key.Item1);
		MethodInfo methodInfo2 = methodInfo.MakeGenericMethod(typeof(TMethodGenericTypeProvider).GenericTypeArguments);
		value = methodInfo2.CreateDelegate(typeof(TDelegate));
		if ((object)value == null)
		{
			throw new Exception($"Unable to create redirect delegate by method RRID: {mid}");
		}
		GenericTypeMethodRedirectDelegates.Add(key, value);
		return (TDelegate)value;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T GetFieldRedirectExtensionObject<T>(object key) where T : new()
	{
		FieldRedirectExtensions.TryGetValue(key, out object value);
		if (value == null)
		{
			value = new T();
			FieldRedirectExtensions.Add(key, value);
		}
		return (T)value;
	}
}
