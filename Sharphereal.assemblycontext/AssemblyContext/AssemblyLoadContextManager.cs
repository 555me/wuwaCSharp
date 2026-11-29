using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using System.Threading;

namespace AssemblyContext;

public static class AssemblyLoadContextManager
{
	private static AssemblyLoadContext? s_CurrentContext;

	private static WeakReference? s_AlcWeakRef;

	private static bool isInEditor;

	public unsafe static void InitializeContext(bool isInEditor, bool isWaitForAttach, nint LoadAssemblyToALCFromName, nint* OutLoadAssemblyToALC)
	{
		if (isWaitForAttach)
		{
			while (!Debugger.IsAttached)
			{
				Thread.Sleep(100);
			}
			Debugger.Break();
		}
		if (s_CurrentContext != null)
		{
			throw new InvalidOperationException("Already initialized");
		}
		AssemblyLoadContextManager.isInEditor = isInEditor;
		s_CurrentContext = (isInEditor ? new SharpherealAssemblyLoadContext("GameAssemblyLoadContext " + DateTime.Now.ToString("HH:mm:ss zz")) : AssemblyLoadContext.Default);
		if (s_CurrentContext.IsCollectible)
		{
			s_AlcWeakRef = new WeakReference(s_CurrentContext, trackResurrection: true);
		}
	}

	public static Assembly LoadAssembly(string assemblyPath)
	{
		if (s_CurrentContext == null)
		{
			throw new InvalidOperationException("Not initialized");
		}
		string path = Path.ChangeExtension(assemblyPath, ".pdb");
		using FileStream assembly = new FileStream(assemblyPath, FileMode.Open, FileAccess.Read);
		if (File.Exists(path))
		{
			using (FileStream assemblySymbols = new FileStream(path, FileMode.Open, FileAccess.Read))
			{
				return s_CurrentContext.LoadFromStream(assembly, assemblySymbols);
			}
		}
		return s_CurrentContext.LoadFromStream(assembly);
	}

	public unsafe static Assembly LoadAssemblyFromUnmanagedMemory(byte* assemblyBytes, long assemblyLength, byte* pdbBytes, long pdbLength)
	{
		if (s_CurrentContext == null)
		{
			throw new InvalidOperationException("Not initialized");
		}
		using UnmanagedMemoryStream assembly = new UnmanagedMemoryStream(assemblyBytes, assemblyLength);
		if (pdbBytes != null && pdbLength > 0)
		{
			using (UnmanagedMemoryStream assemblySymbols = new UnmanagedMemoryStream(pdbBytes, pdbLength))
			{
				return s_CurrentContext.LoadFromStream(assembly, assemblySymbols);
			}
		}
		return s_CurrentContext.LoadFromStream(assembly);
	}

	public static object? StartUnload()
	{
		if (s_CurrentContext != null)
		{
			if (!s_CurrentContext.IsCollectible)
			{
				s_CurrentContext = null;
				return null;
			}
			FieldInfo field = typeof(AssemblyLoadContext).GetField("_nativeAssemblyLoadContext", BindingFlags.Instance | BindingFlags.NonPublic);
			object result = null;
			if (field != null)
			{
				result = field.GetValue(s_CurrentContext);
			}
			s_CurrentContext.Unload();
			s_CurrentContext = null;
			return result;
		}
		return null;
	}

	public static void WaitForGC(int count)
	{
		if (isInEditor)
		{
			int num = 0;
			while ((s_AlcWeakRef == null || s_AlcWeakRef.IsAlive) && num < count)
			{
				GC.Collect();
				GC.WaitForPendingFinalizers();
				num++;
			}
			s_AlcWeakRef = null;
		}
	}
}
