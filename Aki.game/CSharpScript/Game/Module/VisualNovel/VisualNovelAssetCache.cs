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
	private struct _003CEnsureCharacterAsync_003Ed__23 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureCharacterAsync_003Ed__23>(ref val, ref this);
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
	private struct _003CPreloadAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelAssetCache _003C_003E4__this;

		public VisualNovelItem item;

		private int _003CloadVersion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelAssetCache visualNovelAssetCache = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					_003CloadVersion_003E5__2 = visualNovelAssetCache.LoadVersion;
					HashSet<int> hashSet = new HashSet<int>();
					HashSet<int> hashSet2 = new HashSet<int>();
					CollectCharacterIds(item, hashSet);
					IVisualNovelCgBase? cgConfig = item.CgConfig;
					IVisualNovelCgLoadImage val = (IVisualNovelCgLoadImage)(object)((cgConfig is IVisualNovelCgLoadImage) ? cgConfig : null);
					if (val != null)
					{
						hashSet2.Add(val.ImageId);
					}
					visualNovelAssetCache.RemoveUnusedAssets(hashSet, hashSet2);
					List<UniTask> list = new List<UniTask>(hashSet.Count + hashSet2.Count + 1) { visualNovelAssetCache.PreloadMouthAnimationAsync(item) };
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
							if (!visualNovelAssetCache.CgImageAssetsById.ContainsKey(current2))
							{
								list.Add(visualNovelAssetCache.PreloadCgImageAsync(current2));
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
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadAsync_003Ed__16>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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
	private struct _003CPreloadCgImageAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int cgId;

		public VisualNovelAssetCache _003C_003E4__this;

		private Nullable _003Cconfig_003E5__2;

		private int _003CloadVersion_003E5__3;

		private LoadAsyncPromise<UTexture> _003CtexturePromise_003E5__4;

		private Awaiter<UTexture> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_0138;
				}
				_003Cconfig_003E5__2 = ConfigAvgCgById.GetConfig(cgId, true);
				AvgCg value;
				if (_003Cconfig_003E5__2.HasValue)
				{
					value = _003Cconfig_003E5__2.Value;
					if (!string.IsNullOrEmpty(value.Data))
					{
						value = _003Cconfig_003E5__2.Value;
						VisualNovelCgConfig visualNovelCgConfig = Json.Parse<VisualNovelCgConfig>(value.Data, (JsonSerializerOptions)null);
						if (!(visualNovelCgConfig.Type != "Image"))
						{
							string cgResourcePath = visualNovelAssetCache.ConfigCenter.GetCgResourcePath(visualNovelCgConfig.PicPath, visualNovelCgConfig.PicPathMaleVariant);
							if (!string.IsNullOrEmpty(cgResourcePath))
							{
								_003CloadVersion_003E5__3 = visualNovelAssetCache.LoadVersion;
								_003CtexturePromise_003E5__4 = new LoadAsyncPromise<UTexture>(cgResourcePath, (EResourceLoadPriority)100);
								visualNovelAssetCache.TextureLoadPromises.Add(_003CtexturePromise_003E5__4);
								val = _003CtexturePromise_003E5__4.Promise.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CPreloadCgImageAsync_003Ed__28>(ref val, ref this);
									return;
								}
								goto IL_0138;
							}
						}
					}
				}
				goto end_IL_000e;
				IL_0138:
				UTexture result = val.GetResult();
				visualNovelAssetCache.TextureLoadPromises.Remove(_003CtexturePromise_003E5__4);
				if (_003CloadVersion_003E5__3 == visualNovelAssetCache.LoadVersion && result != null)
				{
					Dictionary<int, VisualNovelCgImageAssets> cgImageAssetsById = visualNovelAssetCache.CgImageAssetsById;
					int key = cgId;
					value = _003Cconfig_003E5__2.Value;
					cgImageAssetsById[key] = new VisualNovelCgImageAssets(value.Level, result);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfig_003E5__2 = null;
				_003CtexturePromise_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfig_003E5__2 = null;
			_003CtexturePromise_003E5__4 = null;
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
	private struct _003CPreloadCharacterAsync_003Ed__29 : IAsyncStateMachine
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadCharacterAsync_003Ed__29>(ref val, ref this);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)>, _003CPreloadCharacterAsync_003Ed__29>(ref val2, ref this);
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
	private struct _003CPreloadCharacterTextureAsync_003Ed__30 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CPreloadCharacterTextureAsync_003Ed__30>(ref val, ref this);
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
	private struct _003CPreloadMouthAnimationAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelItem item;

		public VisualNovelAssetCache _003C_003E4__this;

		private string _003CmediaName_003E5__2;

		private string _003CassetPath_003E5__3;

		private LoadAsyncPromise<BP_SpineMouthAnimation_C> _003Cpromise_003E5__4;

		private Awaiter<BP_SpineMouthAnimation_C> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_0103;
				}
				_003CmediaName_003E5__2 = GetMouthAnimationMediaName(item);
				if (!(visualNovelAssetCache.MouthAnimationMediaName == _003CmediaName_003E5__2))
				{
					visualNovelAssetCache.ClearMouthAnimation();
					if (!string.IsNullOrEmpty(_003CmediaName_003E5__2))
					{
						visualNovelAssetCache.MouthAnimationMediaName = _003CmediaName_003E5__2;
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(_003CmediaName_003E5__2);
						_003CassetPath_003E5__3 = "/Game/Aki/Data/SpineMouthAnimation/DA/" + fileNameWithoutExtension + "." + fileNameWithoutExtension;
						_003Cpromise_003E5__4 = new LoadAsyncPromise<BP_SpineMouthAnimation_C>(_003CassetPath_003E5__3, (EResourceLoadPriority)100);
						visualNovelAssetCache.MouthAnimationLoadPromise = _003Cpromise_003E5__4;
						val = _003Cpromise_003E5__4.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_SpineMouthAnimation_C>, _003CPreloadMouthAnimationAsync_003Ed__25>(ref val, ref this);
							return;
						}
						goto IL_0103;
					}
				}
				goto end_IL_000e;
				IL_0103:
				BP_SpineMouthAnimation_C result = val.GetResult();
				if (visualNovelAssetCache.MouthAnimationLoadPromise == _003Cpromise_003E5__4)
				{
					visualNovelAssetCache.MouthAnimationLoadPromise = null;
					if (result == null)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("talkId", item.Id);
						buffer[1] = ("media", _003CmediaName_003E5__2);
						buffer[2] = ("path", _003CassetPath_003E5__3);
						instance.Error((ELogModule)353, (ELogAuthor)44, "视觉小说口型资源加载失败", (ReadOnlySpan<(string, object)>)buffer);
					}
					else
					{
						visualNovelAssetCache.MouthAnimation = new SpineMouthAnimation(result);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmediaName_003E5__2 = null;
				_003CassetPath_003E5__3 = null;
				_003Cpromise_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmediaName_003E5__2 = null;
			_003CassetPath_003E5__3 = null;
			_003Cpromise_003E5__4 = null;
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

	private readonly List<LoadAsyncPromise<UTexture>> TextureLoadPromises = new List<LoadAsyncPromise<UTexture>>();

	private readonly List<LoadAsyncPromise<USpineAtlasAsset>> AtlasLoadPromises = new List<LoadAsyncPromise<USpineAtlasAsset>>();

	private readonly List<LoadAsyncPromise<USpineSkeletonDataAsset>> SkeletonLoadPromises = new List<LoadAsyncPromise<USpineSkeletonDataAsset>>();

	private LoadAsyncPromise<BP_SpineMouthAnimation_C>? MouthAnimationLoadPromise;

	private string MouthAnimationMediaName = string.Empty;

	private SpineMouthAnimation? MouthAnimation;

	private int LoadVersion;

	internal VisualNovelConfigCenter ConfigCenter { get; }

	public int ClearVersion => LoadVersion;

	public VisualNovelAssetCache(VisualNovelConfigCenter configCenter)
	{
		ConfigCenter = configCenter;
	}

	[AsyncStateMachine(typeof(_003CPreloadAsync_003Ed__16))]
	public UniTask PreloadAsync(VisualNovelItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RemoveUnusedAssets(HashSet<int> characterIds, HashSet<int> cgIds)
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

	public SpineMouthAnimation? GetMouthAnimation(string mediaName)
	{
		if (!(MouthAnimationMediaName == mediaName))
		{
			return null;
		}
		return MouthAnimation;
	}

	[AsyncStateMachine(typeof(_003CEnsureCharacterAsync_003Ed__23))]
	public UniTask<bool> EnsureCharacterAsync(int characterId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureCharacterAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.characterId = characterId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureCharacterAsync_003Ed__23>(ref obj);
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
		LoadAsyncPromise<USpineAtlasAsset>[] array2 = AtlasLoadPromises.ToArray();
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].CancelAsyncLoad();
		}
		LoadAsyncPromise<USpineSkeletonDataAsset>[] array3 = SkeletonLoadPromises.ToArray();
		for (int i = 0; i < array3.Length; i++)
		{
			array3[i].CancelAsyncLoad();
		}
		TextureLoadPromises.Clear();
		AtlasLoadPromises.Clear();
		SkeletonLoadPromises.Clear();
		SpineAssetsByCharacterId.Clear();
		CharacterTextures.Clear();
		CgImageAssetsById.Clear();
	}

	[AsyncStateMachine(typeof(_003CPreloadMouthAnimationAsync_003Ed__25))]
	private UniTask PreloadMouthAnimationAsync(VisualNovelItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadMouthAnimationAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadMouthAnimationAsync_003Ed__25>(ref obj);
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

	[AsyncStateMachine(typeof(_003CPreloadCgImageAsync_003Ed__28))]
	private UniTask PreloadCgImageAsync(int cgId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadCgImageAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cgId = cgId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadCgImageAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadCharacterAsync_003Ed__29))]
	private UniTask PreloadCharacterAsync(int characterId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadCharacterAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.characterId = characterId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadCharacterAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadCharacterTextureAsync_003Ed__30))]
	private UniTask PreloadCharacterTextureAsync(int characterId, string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadCharacterTextureAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.characterId = characterId;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadCharacterTextureAsync_003Ed__30>(ref obj);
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
}
