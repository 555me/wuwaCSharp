using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SlotExtensionRegistry
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAttachAll_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<ISlotExtension>> _003C_003Et__builder;

		public ISlotMountPoint mount;

		public int position;

		private List<ISlotExtension> _003Cextensions_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			List<ISlotExtension> result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cextensions_003E5__2 = new List<ISlotExtension>
					{
						new DangoExtension(),
						new PhantomExtension(),
						new TrialExtension(),
						new SkillBranchExtension()
					};
					List<UniTask> list = new List<UniTask>();
					List<ISlotExtension>.Enumerator enumerator = _003Cextensions_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ISlotExtension current = enumerator.Current;
							list.Add(SafeAttach(current, mount, position));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAttachAll_003Ed__0>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				result = _003Cextensions_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cextensions_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cextensions_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSafeAttach_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ISlotExtension ext;

		public ISlotMountPoint mount;

		public int position;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = ext.OnAttach(mount, position);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSafeAttach_003Ed__1>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val2.GetResult();
				}
				catch (Exception item)
				{
					Log.Instance.Error((ELogModule)45, (ELogAuthor)108, $"[SlotExtensionRegistry.AttachAll] OnAttach failed position={position}", new ReadOnlySpan<(string, object)>(("err", (object)item)));
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[AsyncStateMachine(typeof(_003CAttachAll_003Ed__0))]
	public static UniTask<List<ISlotExtension>> AttachAll(ISlotMountPoint mount, int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAttachAll_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<ISlotExtension>>.Create();
		obj.mount = mount;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAttachAll_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSafeAttach_003Ed__1))]
	private static UniTask SafeAttach(ISlotExtension ext, ISlotMountPoint mount, int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSafeAttach_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.ext = ext;
		obj.mount = mount;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSafeAttach_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void DetachAll(List<ISlotExtension> extensions)
	{
		foreach (ISlotExtension extension in extensions)
		{
			try
			{
				extension.OnDetach();
			}
			catch (Exception item)
			{
				Log.Instance.Error((ELogModule)45, (ELogAuthor)108, "[SlotExtensionRegistry.DetachAll] OnDetach failed", new ReadOnlySpan<(string, object)>(("err", (object)item)));
			}
		}
	}

	public static void InvokeRefresh(List<ISlotExtension> extensions, IRoleSlotDisplayData data)
	{
		foreach (ISlotExtension extension in extensions)
		{
			try
			{
				extension.OnRefresh(data);
			}
			catch (Exception item)
			{
				Log.Instance.Error((ELogModule)45, (ELogAuthor)108, "[SlotExtensionRegistry.InvokeRefresh] OnRefresh failed", new ReadOnlySpan<(string, object)>(("err", (object)item)));
			}
		}
	}

	public static UUIItem[]? QueryGuideItem(List<ISlotExtension> extensions, string[] configParams)
	{
		foreach (ISlotExtension extension in extensions)
		{
			UUIItem[] array = extension.QueryGuideItem(configParams);
			if (array != null)
			{
				return array;
			}
		}
		return null;
	}

	public static void InvokeStartMove(List<ISlotExtension> extensions)
	{
		foreach (ISlotExtension extension in extensions)
		{
			try
			{
				extension.OnSlotStartMove();
			}
			catch (Exception item)
			{
				Log.Instance.Error((ELogModule)45, (ELogAuthor)108, "[SlotExtensionRegistry.InvokeStartMove] OnSlotStartMove failed", new ReadOnlySpan<(string, object)>(("err", (object)item)));
			}
		}
	}

	public static void InvokeStopMove(List<ISlotExtension> extensions)
	{
		foreach (ISlotExtension extension in extensions)
		{
			try
			{
				extension.OnSlotStopMove();
			}
			catch (Exception item)
			{
				Log.Instance.Error((ELogModule)45, (ELogAuthor)108, "[SlotExtensionRegistry.InvokeStopMove] OnSlotStopMove failed", new ReadOnlySpan<(string, object)>(("err", (object)item)));
			}
		}
	}
}
