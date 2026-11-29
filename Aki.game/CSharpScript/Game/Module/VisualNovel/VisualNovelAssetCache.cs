using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Data.SpineMouthAnimation.Struct;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Plot;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelAssetCache
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnsureCharacterAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public VisualNovelAssetCache _003C_003E4__this;

		public int characterId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelAssetCache visualNovelAssetCache = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				}
				if (!visualNovelAssetCache.SpineAssetsByCharacterId.ContainsKey(characterId) && !visualNovelAssetCache.CharacterTextures.ContainsKey(characterId))
				{
					UniTask val2 = visualNovelAssetCache.PreloadCharacterAsync(characterId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureCharacterAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_0099;
				}
				result = true;
				goto end_IL_000e;
				IL_0099:
				val.GetResult();
				result = visualNovelAssetCache.SpineAssetsByCharacterId.ContainsKey(characterId) || visualNovelAssetCache.CharacterTextures.ContainsKey(characterId);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CPreloadAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelAssetCache _003C_003E4__this;

		public VisualNovelItem item;

		private int _003CloadVersion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelAssetCache visualNovelAssetCache = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CloadVersion_003E5__2 = visualNovelAssetCache.LoadVersion;
					HashSet<int> hashSet = new HashSet<int>();
					HashSet<int> hashSet2 = new HashSet<int>();
					HashSet<string> hashSet3 = new HashSet<string>();
					CollectCharacterIds(item, hashSet);
					CollectCgIds(item, hashSet2);
					CollectScreenEffectPaths(item.StartPerformances, hashSet3);
					CollectScreenEffectPaths(item.EndPerformances, hashSet3);
					visualNovelAssetCache.RemoveUnusedAssets(hashSet, hashSet2, hashSet3);
					List<UniTask> list = new List<UniTask>(hashSet.Count + hashSet2.Count + hashSet3.Count + 1) { visualNovelAssetCache.PreloadMouthAnimationAsync(item) };
					HashSet<int>.Enumerator enumerator = hashSet.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (!visualNovelAssetCache.SpineAssetsByCharacterId.ContainsKey(current) && !visualNovelAssetCache.CharacterTextures.ContainsKey(current))
							{
								list.Add(visualNovelAssetCache.PreloadCharacterAsync(current));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					enumerator = hashSet2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current2 = enumerator.Current;
							if (!visualNovelAssetCache.CgImageAssetsById.ContainsKey(current2) && !visualNovelAssetCache.CgPrefabAssetsById.ContainsKey(current2))
							{
								list.Add(visualNovelAssetCache.PreloadCgAsync(current2));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					HashSet<string>.Enumerator enumerator2 = hashSet3.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							string current3 = enumerator2.Current;
							if (!visualNovelAssetCache.ScreenEffectPrefabs.ContainsKey(current3))
							{
								list.Add(visualNovelAssetCache.PreloadScreenEffectAsync(current3));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadAsync_003Ed__17>(ref val2, ref this);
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
				_ = _003CloadVersion_003E5__2;
				_ = visualNovelAssetCache.LoadVersion;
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
	private struct _003CPreloadCgAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int cgId;

		public VisualNovelAssetCache _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelAssetCache visualNovelAssetCache = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e9;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0164;
				}
				Nullable config = ConfigAvgCgById.GetConfig(cgId, true);
				if (config.HasValue)
				{
					AvgCg value = config.Value;
					if (!string.IsNullOrEmpty(value.Data))
					{
						value = config.Value;
						VisualNovelCgConfig config2 = Json.Parse<VisualNovelCgConfig>(value.Data, (JsonSerializerOptions)null);
						UniTask val2;
						if (config2.Type == "Image")
						{
							int num2 = cgId;
							value = config.Value;
							val2 = visualNovelAssetCache.PreloadCgImageAsync(num2, value.Level, config2);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadCgAsync_003Ed__32>(ref val, ref this);
								return;
							}
							goto IL_00e9;
						}
						if (config2.Type == "Prefab")
						{
							val2 = visualNovelAssetCache.PreloadCgPrefabAsync(cgId, config2);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadCgAsync_003Ed__32>(ref val, ref this);
								return;
							}
							goto IL_0164;
						}
					}
				}
				goto end_IL_000e;
				IL_0164:
				val.GetResult();
				goto end_IL_000e;
				IL_00e9:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CPreloadCgImageAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelAssetCache _003C_003E4__this;

		public VisualNovelCgConfig config;

		public int cgId;

		public string level;

		private int _003CloadVersion_003E5__2;

		private LoadAsyncPromise<UTexture> _003CtexturePromise_003E5__3;

		private Awaiter<UTexture> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelAssetCache visualNovelAssetCache = _003C_003E4__this;
			try
			{
				Awaiter<UTexture> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ce;
				}
				string cgResourcePath = visualNovelAssetCache.ConfigCenter.GetCgResourcePath(config.PicPath, config.PicPathMaleVariant);
				if (!string.IsNullOrEmpty(cgResourcePath))
				{
					_003CloadVersion_003E5__2 = visualNovelAssetCache.LoadVersion;
					_003CtexturePromise_003E5__3 = new LoadAsyncPromise<UTexture>(cgResourcePath, (EResourceLoadPriority)100);
					visualNovelAssetCache.TextureLoadPromises.Add(_003CtexturePromise_003E5__3);
					val = _003CtexturePromise_003E5__3.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CPreloadCgImageAsync_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_00ce;
				}
				goto end_IL_000e;
				IL_00ce:
				UTexture result = val.GetResult();
				visualNovelAssetCache.TextureLoadPromises.Remove(_003CtexturePromise_003E5__3);
				if (_003CloadVersion_003E5__2 == visualNovelAssetCache.LoadVersion && result != null)
				{
					visualNovelAssetCache.CgImageAssetsById[cgId] = new VisualNovelCgImageAssets(level, result);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtexturePromise_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtexturePromise_003E5__3 = null;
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
	private struct _003CPreloadCgPrefabAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelAssetCache _003C_003E4__this;

		public VisualNovelCgConfig config;

		public int cgId;

		private int _003CloadVersion_003E5__2;

		private LoadAsyncPromise<UPrefabAsset> _003CprefabPromise_003E5__3;

		private Awaiter<UPrefabAsset> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelAssetCache visualNovelAssetCache = _003C_003E4__this;
			try
			{
				Awaiter<UPrefabAsset> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ce;
				}
				string cgResourcePath = visualNovelAssetCache.ConfigCenter.GetCgResourcePath(config.PrefabPath, config.PrefabPathMaleVariant);
				if (!string.IsNullOrEmpty(cgResourcePath))
				{
					_003CloadVersion_003E5__2 = visualNovelAssetCache.LoadVersion;
					_003CprefabPromise_003E5__3 = new LoadAsyncPromise<UPrefabAsset>(cgResourcePath, (EResourceLoadPriority)100);
					visualNovelAssetCache.PrefabLoadPromises.Add(_003CprefabPromise_003E5__3);
					val = _003CprefabPromise_003E5__3.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UPrefabAsset>, _003CPreloadCgPrefabAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_00ce;
				}
				goto end_IL_000e;
				IL_00ce:
				UPrefabAsset result = val.GetResult();
				visualNovelAssetCache.PrefabLoadPromises.Remove(_003CprefabPromise_003E5__3);
				if (_003CloadVersion_003E5__2 == visualNovelAssetCache.LoadVersion && result != null)
				{
					visualNovelAssetCache.CgPrefabAssetsById[cgId] = result;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CprefabPromise_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CprefabPromise_003E5__3 = null;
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
	private struct _003CPreloadCharacterAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelAssetCache _003C_003E4__this;

		public int characterId;

		private int _003CloadVersion_003E5__2;

		private VisualNovelCharacterResource? _003Cresource_003E5__3;

		private LoadAsyncPromise<USpineAtlasAsset> _003CatlasPromise_003E5__4;

		private LoadAsyncPromise<USpineSkeletonDataAsset> _003CskeletonPromise_003E5__5;

		private Awaiter _003C_003Eu__1;

		private Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelAssetCache visualNovelAssetCache = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0102;
				}
				Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bc;
				}
				_003CloadVersion_003E5__2 = visualNovelAssetCache.LoadVersion;
				_003Cresource_003E5__3 = visualNovelAssetCache.ConfigCenter.GetCharacterResource(characterId);
				if (_003Cresource_003E5__3.HasValue)
				{
					string atlasPath = _003Cresource_003E5__3.Value.AtlasPath;
					string skeletonDataPath = _003Cresource_003E5__3.Value.SkeletonDataPath;
					if (string.IsNullOrEmpty(atlasPath) || string.IsNullOrEmpty(skeletonDataPath))
					{
						UniTask val3 = visualNovelAssetCache.PreloadCharacterTextureAsync(characterId, _003Cresource_003E5__3.Value.TexturePath);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadCharacterAsync_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_0102;
					}
					_003CatlasPromise_003E5__4 = new LoadAsyncPromise<USpineAtlasAsset>(atlasPath, (EResourceLoadPriority)100);
					_003CskeletonPromise_003E5__5 = new LoadAsyncPromise<USpineSkeletonDataAsset>(skeletonDataPath, (EResourceLoadPriority)100);
					visualNovelAssetCache.AtlasLoadPromises.Add(_003CatlasPromise_003E5__4);
					visualNovelAssetCache.SkeletonLoadPromises.Add(_003CskeletonPromise_003E5__5);
					val2 = UniTask.WhenAll<USpineAtlasAsset, USpineSkeletonDataAsset>(_003CatlasPromise_003E5__4.Promise, _003CskeletonPromise_003E5__5.Promise).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)>, _003CPreloadCharacterAsync_003Ed__35>(ref val2, ref this);
						return;
					}
					goto IL_01bc;
				}
				goto end_IL_000e;
				IL_0102:
				val.GetResult();
				goto end_IL_000e;
				IL_01bc:
				(USpineAtlasAsset, USpineSkeletonDataAsset) result = val2.GetResult();
				visualNovelAssetCache.AtlasLoadPromises.Remove(_003CatlasPromise_003E5__4);
				visualNovelAssetCache.SkeletonLoadPromises.Remove(_003CskeletonPromise_003E5__5);
				if (_003CloadVersion_003E5__2 == visualNovelAssetCache.LoadVersion && result.Item1 != null && result.Item2 != null)
				{
					visualNovelAssetCache.SpineAssetsByCharacterId[characterId] = new VisualNovelSpineCharacterAssets(result.Item1, result.Item2, _003Cresource_003E5__3.Value.PortraitTransform);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cresource_003E5__3 = null;
				_003CatlasPromise_003E5__4 = null;
				_003CskeletonPromise_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cresource_003E5__3 = null;
			_003CatlasPromise_003E5__4 = null;
			_003CskeletonPromise_003E5__5 = null;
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
	private struct _003CPreloadCharacterTextureAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string path;

		public VisualNovelAssetCache _003C_003E4__this;

		public int characterId;

		private int _003CloadVersion_003E5__2;

		private LoadAsyncPromise<UTexture> _003Cpromise_003E5__3;

		private Awaiter<UTexture> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelAssetCache visualNovelAssetCache = _003C_003E4__this;
			try
			{
				Awaiter<UTexture> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b3;
				}
				if (!string.IsNullOrEmpty(path))
				{
					_003CloadVersion_003E5__2 = visualNovelAssetCache.LoadVersion;
					_003Cpromise_003E5__3 = new LoadAsyncPromise<UTexture>(path, (EResourceLoadPriority)100);
					visualNovelAssetCache.TextureLoadPromises.Add(_003Cpromise_003E5__3);
					val = _003Cpromise_003E5__3.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CPreloadCharacterTextureAsync_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_00b3;
				}
				goto end_IL_000e;
				IL_00b3:
				UTexture result = val.GetResult();
				visualNovelAssetCache.TextureLoadPromises.Remove(_003Cpromise_003E5__3);
				if (_003CloadVersion_003E5__2 == visualNovelAssetCache.LoadVersion && result != null)
				{
					visualNovelAssetCache.CharacterTextures[characterId] = result;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpromise_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpromise_003E5__3 = null;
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
	private struct _003CPreloadMouthAnimationAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelItem item;

		public VisualNovelAssetCache _003C_003E4__this;

		private LoadAsyncPromise<BP_SpineMouthAnimation_C> _003Cpromise_003E5__2;

		private Awaiter<BP_SpineMouthAnimation_C> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelAssetCache visualNovelAssetCache = _003C_003E4__this;
			try
			{
				Awaiter<BP_SpineMouthAnimation_C> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010c;
				}
				string mouthAnimationMediaName = GetMouthAnimationMediaName(item);
				if (!(visualNovelAssetCache.MouthAnimationMediaName == mouthAnimationMediaName))
				{
					visualNovelAssetCache.ClearMouthAnimation();
					if (!string.IsNullOrEmpty(mouthAnimationMediaName))
					{
						visualNovelAssetCache.MouthAnimationMediaName = mouthAnimationMediaName;
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(mouthAnimationMediaName);
						string text = "/Game/Aki/Data/SpineMouthAnimation/DA/" + fileNameWithoutExtension + "." + fileNameWithoutExtension;
						IAssetRegistry assetRegistry = UAssetRegistryHelpers.GetAssetRegistry();
						if (assetRegistry != null)
						{
							FAssetData assetByObjectPath = assetRegistry.GetAssetByObjectPath(new FName(text), false);
							if (UAssetRegistryHelpers.IsValid(ref assetByObjectPath))
							{
								_003Cpromise_003E5__2 = new LoadAsyncPromise<BP_SpineMouthAnimation_C>(text, (EResourceLoadPriority)100);
								visualNovelAssetCache.MouthAnimationLoadPromise = _003Cpromise_003E5__2;
								val = _003Cpromise_003E5__2.Promise.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_SpineMouthAnimation_C>, _003CPreloadMouthAnimationAsync_003Ed__28>(ref val, ref this);
									return;
								}
								goto IL_010c;
							}
						}
					}
				}
				goto end_IL_000e;
				IL_010c:
				BP_SpineMouthAnimation_C result = val.GetResult();
				if (visualNovelAssetCache.MouthAnimationLoadPromise == _003Cpromise_003E5__2)
				{
					visualNovelAssetCache.MouthAnimationLoadPromise = null;
					if (result != null)
					{
						visualNovelAssetCache.MouthAnimation = new SpineMouthAnimation(result);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpromise_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpromise_003E5__2 = null;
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
	private struct _003CPreloadScreenEffectAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelAssetCache _003C_003E4__this;

		public string path;

		private int _003CloadVersion_003E5__2;

		private LoadAsyncPromise<UPrefabAsset> _003Cpromise_003E5__3;

		private Awaiter<UPrefabAsset> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelAssetCache visualNovelAssetCache = _003C_003E4__this;
			try
			{
				Awaiter<UPrefabAsset> val;
				if (num != 0)
				{
					_003CloadVersion_003E5__2 = visualNovelAssetCache.LoadVersion;
					_003Cpromise_003E5__3 = new LoadAsyncPromise<UPrefabAsset>(path, (EResourceLoadPriority)100);
					visualNovelAssetCache.PrefabLoadPromises.Add(_003Cpromise_003E5__3);
					val = _003Cpromise_003E5__3.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UPrefabAsset>, _003CPreloadScreenEffectAsync_003Ed__31>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UPrefabAsset result = val.GetResult();
				visualNovelAssetCache.PrefabLoadPromises.Remove(_003Cpromise_003E5__3);
				if (_003CloadVersion_003E5__2 == visualNovelAssetCache.LoadVersion)
				{
					if (result == null)
					{
						Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "视觉小说屏幕表现预制体加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
					}
					else
					{
						visualNovelAssetCache.ScreenEffectPrefabs[path] = result;
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpromise_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpromise_003E5__3 = null;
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

	private readonly Dictionary<int, VisualNovelSpineCharacterAssets> SpineAssetsByCharacterId = new Dictionary<int, VisualNovelSpineCharacterAssets>();

	private readonly Dictionary<int, UTexture> CharacterTextures = new Dictionary<int, UTexture>();

	private readonly Dictionary<int, VisualNovelCgImageAssets> CgImageAssetsById = new Dictionary<int, VisualNovelCgImageAssets>();

	private readonly Dictionary<int, UPrefabAsset> CgPrefabAssetsById = new Dictionary<int, UPrefabAsset>();

	private readonly Dictionary<string, UPrefabAsset> ScreenEffectPrefabs = new Dictionary<string, UPrefabAsset>();

	private readonly List<LoadAsyncPromise<UTexture>> TextureLoadPromises = new List<LoadAsyncPromise<UTexture>>();

	private readonly List<LoadAsyncPromise<UPrefabAsset>> PrefabLoadPromises = new List<LoadAsyncPromise<UPrefabAsset>>();

	private readonly List<LoadAsyncPromise<USpineAtlasAsset>> AtlasLoadPromises = new List<LoadAsyncPromise<USpineAtlasAsset>>();

	private readonly List<LoadAsyncPromise<USpineSkeletonDataAsset>> SkeletonLoadPromises = new List<LoadAsyncPromise<USpineSkeletonDataAsset>>();

	private LoadAsyncPromise<BP_SpineMouthAnimation_C>? MouthAnimationLoadPromise;

	private string MouthAnimationMediaName = string.Empty;

	private SpineMouthAnimation? MouthAnimation;

	private int LoadVersion;

	internal VisualNovelConfigCenter ConfigCenter { get; }

	public VisualNovelAssetCache(VisualNovelConfigCenter configCenter)
	{
		ConfigCenter = configCenter;
	}

	[AsyncStateMachine(typeof(_003CPreloadAsync_003Ed__17))]
	public UniTask PreloadAsync(VisualNovelItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RemoveUnusedAssets(HashSet<int> characterIds, HashSet<int> cgIds, HashSet<string> screenEffectPaths)
	{
		foreach (int key in SpineAssetsByCharacterId.Keys)
		{
			if (!characterIds.Contains(key))
			{
				SpineAssetsByCharacterId.Remove(key);
			}
		}
		foreach (int key2 in CharacterTextures.Keys)
		{
			if (!characterIds.Contains(key2))
			{
				CharacterTextures.Remove(key2);
			}
		}
		foreach (int key3 in CgImageAssetsById.Keys)
		{
			if (!cgIds.Contains(key3))
			{
				CgImageAssetsById.Remove(key3);
			}
		}
		foreach (int key4 in CgPrefabAssetsById.Keys)
		{
			if (!cgIds.Contains(key4))
			{
				CgPrefabAssetsById.Remove(key4);
			}
		}
		foreach (string key5 in ScreenEffectPrefabs.Keys)
		{
			if (!screenEffectPaths.Contains(key5))
			{
				ScreenEffectPrefabs.Remove(key5);
			}
		}
	}

	public VisualNovelSpineCharacterAssets? GetSpineAssets(int characterId)
	{
		if (!SpineAssetsByCharacterId.TryGetValue(characterId, out VisualNovelSpineCharacterAssets value))
		{
			return null;
		}
		return value;
	}

	public UTexture? GetCharacterTexture(int characterId)
	{
		return CharacterTextures.GetValueOrDefault(characterId);
	}

	public int GetTextureCharacterCount()
	{
		return CharacterTextures.Count;
	}

	public VisualNovelCgImageAssets? GetCgImage(int cgId)
	{
		if (!CgImageAssetsById.TryGetValue(cgId, out VisualNovelCgImageAssets value))
		{
			return null;
		}
		return value;
	}

	public UPrefabAsset? GetCgPrefab(int cgId)
	{
		if (!CgPrefabAssetsById.TryGetValue(cgId, out UPrefabAsset value))
		{
			return null;
		}
		return value;
	}

	public UPrefabAsset? GetScreenEffectPrefab(string path)
	{
		return ScreenEffectPrefabs.GetValueOrDefault(path);
	}

	public SpineMouthAnimation? GetMouthAnimation(string mediaName)
	{
		if (!(MouthAnimationMediaName == mediaName))
		{
			return null;
		}
		return MouthAnimation;
	}

	[AsyncStateMachine(typeof(_003CEnsureCharacterAsync_003Ed__26))]
	public UniTask<bool> EnsureCharacterAsync(int characterId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureCharacterAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.characterId = characterId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureCharacterAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Clear()
	{
		LoadVersion++;
		ClearMouthAnimation();
		LoadAsyncPromise<UTexture>[] array = TextureLoadPromises.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].CancelAsyncLoad();
		}
		LoadAsyncPromise<UPrefabAsset>[] array2 = PrefabLoadPromises.ToArray();
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].CancelAsyncLoad();
		}
		LoadAsyncPromise<USpineAtlasAsset>[] array3 = AtlasLoadPromises.ToArray();
		for (int i = 0; i < array3.Length; i++)
		{
			array3[i].CancelAsyncLoad();
		}
		LoadAsyncPromise<USpineSkeletonDataAsset>[] array4 = SkeletonLoadPromises.ToArray();
		for (int i = 0; i < array4.Length; i++)
		{
			array4[i].CancelAsyncLoad();
		}
		TextureLoadPromises.Clear();
		PrefabLoadPromises.Clear();
		AtlasLoadPromises.Clear();
		SkeletonLoadPromises.Clear();
		SpineAssetsByCharacterId.Clear();
		CharacterTextures.Clear();
		CgImageAssetsById.Clear();
		CgPrefabAssetsById.Clear();
		ScreenEffectPrefabs.Clear();
	}

	[AsyncStateMachine(typeof(_003CPreloadMouthAnimationAsync_003Ed__28))]
	private UniTask PreloadMouthAnimationAsync(VisualNovelItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadMouthAnimationAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadMouthAnimationAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static string GetMouthAnimationMediaName(VisualNovelItem item)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (!item.PlayVoice || item.SpeakerId == 0 || string.IsNullOrEmpty(item.TextKey))
		{
			return string.Empty;
		}
		Nullable config = ConfigPlotAudioById.GetConfig(item.TextKey, true);
		if (config.HasValue)
		{
			PlotAudio value = config.Value;
			if (value.GenLipSync)
			{
				return PlotAudioModel.Instance.GetExternalSourcesMediaName(config.Value);
			}
		}
		return string.Empty;
	}

	private void ClearMouthAnimation()
	{
		MouthAnimationMediaName = string.Empty;
		MouthAnimation = null;
		LoadAsyncPromise<BP_SpineMouthAnimation_C>? mouthAnimationLoadPromise = MouthAnimationLoadPromise;
		MouthAnimationLoadPromise = null;
		mouthAnimationLoadPromise?.CancelAsyncLoad();
	}

	[AsyncStateMachine(typeof(_003CPreloadScreenEffectAsync_003Ed__31))]
	private UniTask PreloadScreenEffectAsync(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadScreenEffectAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadScreenEffectAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadCgAsync_003Ed__32))]
	private UniTask PreloadCgAsync(int cgId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadCgAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cgId = cgId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadCgAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadCgImageAsync_003Ed__33))]
	private UniTask PreloadCgImageAsync(int cgId, string level, VisualNovelCgConfig config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadCgImageAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cgId = cgId;
		obj.level = level;
		obj.config = config;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadCgImageAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadCgPrefabAsync_003Ed__34))]
	private UniTask PreloadCgPrefabAsync(int cgId, VisualNovelCgConfig config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadCgPrefabAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cgId = cgId;
		obj.config = config;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadCgPrefabAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadCharacterAsync_003Ed__35))]
	private UniTask PreloadCharacterAsync(int characterId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadCharacterAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.characterId = characterId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadCharacterAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadCharacterTextureAsync_003Ed__36))]
	private UniTask PreloadCharacterTextureAsync(int characterId, string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadCharacterTextureAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.characterId = characterId;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadCharacterTextureAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void CollectCharacterIds(VisualNovelItem item, HashSet<int> characterIds)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)item.Type == 13 && item.SpeakerId != 0)
		{
			characterIds.Add(item.SpeakerId);
		}
		CollectEnterCharacters(item.StartPerformances, characterIds);
		CollectEnterCharacters(item.EndPerformances, characterIds);
	}

	private static void CollectCgIds(VisualNovelItem item, HashSet<int> cgIds)
	{
		IVisualNovelCgBase? cgConfig = item.CgConfig;
		IVisualNovelCgLoadImage val = (IVisualNovelCgLoadImage)(object)((cgConfig is IVisualNovelCgLoadImage) ? cgConfig : null);
		if (val != null)
		{
			cgIds.Add(val.ImageId);
		}
		IVisualNovelCgBase? cgConfig2 = item.CgConfig;
		IVisualNovelCgLoadPrefab val2 = (IVisualNovelCgLoadPrefab)(object)((cgConfig2 is IVisualNovelCgLoadPrefab) ? cgConfig2 : null);
		if (val2 != null)
		{
			cgIds.Add(val2.PrefabId);
		}
	}

	private static void CollectEnterCharacters(IReadOnlyList<IVisualNovelPerformanceBase>? performances, HashSet<int> characterIds)
	{
		if (performances == null)
		{
			return;
		}
		foreach (IVisualNovelPerformanceBase performance in performances)
		{
			IVisualNovelPerformanceEnter val = (IVisualNovelPerformanceEnter)(object)((performance is IVisualNovelPerformanceEnter) ? performance : null);
			if (val != null)
			{
				characterIds.Add(val.WhoId);
			}
		}
	}

	private static void CollectScreenEffectPaths(IReadOnlyList<IVisualNovelPerformanceBase>? performances, HashSet<string> paths)
	{
		if (performances == null)
		{
			return;
		}
		foreach (IVisualNovelPerformanceBase performance in performances)
		{
			IVisualNovelPerformancePlayScreenEffect val = (IVisualNovelPerformancePlayScreenEffect)(object)((performance is IVisualNovelPerformancePlayScreenEffect) ? performance : null);
			if (val != null)
			{
				IVisualNovelPlayScreenEffectConfigBase effectConfig = val.EffectConfig;
				IVisualNovelPlayScreenEffectOneShot val2 = (IVisualNovelPlayScreenEffectOneShot)(object)((effectConfig is IVisualNovelPlayScreenEffectOneShot) ? effectConfig : null);
				string text;
				if (val2 == null)
				{
					IVisualNovelPlayScreenEffectPersistent val3 = (IVisualNovelPlayScreenEffectPersistent)(object)((effectConfig is IVisualNovelPlayScreenEffectPersistent) ? effectConfig : null);
					text = ((val3 == null) ? string.Empty : val3.PersistentEffectPath);
				}
				else
				{
					text = val2.OneShotEffectPath;
				}
				string text2 = text;
				if (!string.IsNullOrEmpty(text2))
				{
					paths.Add(text2);
				}
			}
		}
	}
}
