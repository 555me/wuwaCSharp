using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelScreenEffects
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelScreenEffects _003C_003E4__this;

		public string path;

		public bool persistent;

		private VisualNovelScreenEffectItem _003Citem_003E5__2;

		private bool _003Cstarted_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelScreenEffects visualNovelScreenEffects = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_01eb;
				}
				AActor val = default;
				if (!visualNovelScreenEffects.Context.IsStopped && !visualNovelScreenEffects.Owner.WaitToDestroy && !visualNovelScreenEffects.Owner.IsDestroyOrDestroying)
				{
					if (string.IsNullOrEmpty(path))
					{
						Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "视觉小说屏幕表现缺少预制体路径", default(ReadOnlySpan<(string, object)>));
					}
					else if ((!persistent || !visualNovelScreenEffects.PersistentItems.ContainsKey(path)) && (persistent || visualNovelScreenEffects.Context.PlaybackMode != EVisualNovelPlaybackMode.Skip))
					{
						UPrefabAsset screenEffectPrefab = visualNovelScreenEffects.Context.Assets.GetScreenEffectPrefab(path);
						if (screenEffectPrefab == null)
						{
							Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "视觉小说屏幕表现没有可用的预加载资源", new ReadOnlySpan<(string, object)>(("path", (object)path)));
						}
						else
						{
							UUIItem rootItem = visualNovelScreenEffects.Owner.GetRootItem();
							val = ULGUIBPLibrary.LoadPrefabWithAsset((UObject)(object)GlobalData.World, screenEffectPrefab, (USceneComponent)(object)rootItem);
							if (val != null)
							{
								string rootActorMemoryTag = LguiUtil.Instance.GetRootActorMemoryTag(rootItem);
								LguiUtil.SetRootActorMemoryTag(val, rootActorMemoryTag);
								_003Citem_003E5__2 = new VisualNovelScreenEffectItem(path);
								visualNovelScreenEffects.Items.Add(_003Citem_003E5__2);
								if (persistent)
								{
									visualNovelScreenEffects.PersistentItems.Add(path, _003Citem_003E5__2);
								}
								visualNovelScreenEffects.Owner.AddChild(_003Citem_003E5__2);
								_003Citem_003E5__2.SetPlaybackRate(visualNovelScreenEffects.Context.PlaybackRate);
								_003Citem_003E5__2.SetPaused(visualNovelScreenEffects.Context.IsPaused);
								_003Cstarted_003E5__3 = false;
								goto IL_01eb;
							}
							Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "视觉小说屏幕表现预制体创建失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
						}
					}
				}
				goto end_IL_000e;
				IL_01eb:
				try
				{
					Awaiter val2;
					UniTask val3;
					if (num != 0)
					{
						if (num == 1)
						{
							val2 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_02f7;
						}
						val3 = _003Citem_003E5__2.InitializeAsync(val);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__5>(ref val2, ref this);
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
					if (visualNovelScreenEffects.Items.Contains(_003Citem_003E5__2))
					{
						if (visualNovelScreenEffects.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
						{
							_003Citem_003E5__2.Complete();
						}
						if (persistent)
						{
							val3 = _003Citem_003E5__2.PlayStartAsync();
							val2 = val3.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__5>(ref val2, ref this);
								return;
							}
							goto IL_02f7;
						}
						UniTaskExtensions.Forget(visualNovelScreenEffects.PlayOneShotAsync(_003Citem_003E5__2));
						goto IL_0311;
					}
					goto end_IL_01eb;
					IL_02f7:
					val2.GetResult();
					goto IL_0311;
					IL_0311:
					_003Cstarted_003E5__3 = true;
					end_IL_01eb:;
				}
				finally
				{
					if (num < 0 && !_003Cstarted_003E5__3)
					{
						visualNovelScreenEffects.Remove(_003Citem_003E5__2);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayOneShotAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelScreenEffectItem item;

		public VisualNovelScreenEffects _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelScreenEffects visualNovelScreenEffects = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = item.PlayStartAsync();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayOneShotAsync_003Ed__12>(ref val2, ref this);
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
				finally
				{
					if (num < 0)
					{
						visualNovelScreenEffects.Remove(item);
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStopAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelScreenEffects _003C_003E4__this;

		public string path;

		private VisualNovelScreenEffectItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelScreenEffects visualNovelScreenEffects = _003C_003E4__this;
			try
			{
				if (num == 0 || visualNovelScreenEffects.PersistentItems.Remove(path, out _003Citem_003E5__2))
				{
					try
					{
						Awaiter val2;
						if (num != 0)
						{
							UniTask val = _003Citem_003E5__2.PlayCloseAsync();
							if (visualNovelScreenEffects.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
							{
								_003Citem_003E5__2.Complete();
							}
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStopAsync_003Ed__6>(ref val2, ref this);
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
					finally
					{
						if (num < 0)
						{
							visualNovelScreenEffects.Remove(_003Citem_003E5__2);
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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

	private readonly UiPanelBase Owner;

	private readonly VisualNovelContext Context;

	private readonly List<VisualNovelScreenEffectItem> Items = new List<VisualNovelScreenEffectItem>();

	private readonly Dictionary<string, VisualNovelScreenEffectItem> PersistentItems = new Dictionary<string, VisualNovelScreenEffectItem>();

	public VisualNovelScreenEffects(UiPanelBase owner, VisualNovelContext context)
	{
		Owner = owner;
		Context = context;
	}

	[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__5))]
	public UniTask PlayAsync(string path, bool persistent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.persistent = persistent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStopAsync_003Ed__6))]
	public UniTask StopAsync(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStopAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStopAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Complete(string path)
	{
		VisualNovelScreenEffectItem[] array = Items.ToArray();
		foreach (VisualNovelScreenEffectItem visualNovelScreenEffectItem in array)
		{
			if (visualNovelScreenEffectItem.Path == path)
			{
				visualNovelScreenEffectItem.Complete();
			}
		}
	}

	public void CompleteAll()
	{
		VisualNovelScreenEffectItem[] array = Items.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Complete();
		}
	}

	public void SetPlaybackRate(float playbackRate)
	{
		foreach (VisualNovelScreenEffectItem item in Items)
		{
			item.SetPlaybackRate(playbackRate);
		}
	}

	public void SetPaused(bool paused)
	{
		VisualNovelScreenEffectItem[] array = Items.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetPaused(paused);
		}
	}

	public void Clear()
	{
		VisualNovelScreenEffectItem[] array = Items.ToArray();
		Items.Clear();
		PersistentItems.Clear();
		VisualNovelScreenEffectItem[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].Dispose();
		}
	}

	[AsyncStateMachine(typeof(_003CPlayOneShotAsync_003Ed__12))]
	private UniTask PlayOneShotAsync(VisualNovelScreenEffectItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayOneShotAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayOneShotAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Remove(VisualNovelScreenEffectItem item)
	{
		Items.Remove(item);
		if (PersistentItems.TryGetValue(item.Path, out VisualNovelScreenEffectItem value) && value == item)
		{
			PersistentItems.Remove(item.Path);
		}
		item.Dispose();
	}
}
