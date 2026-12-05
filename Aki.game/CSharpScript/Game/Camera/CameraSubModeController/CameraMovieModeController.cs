using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera.MovieCamera;
using AkiClient.Game.Aki.Data.Camera;
using CSharpScript.Game.LevelGamePlay.StaticScene;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Camera.CameraSubModeController;

public class CameraMovieModeController : CameraSubModeController, IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitConfig_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BP_MovieCameraConfig_C> _003C_003Et__builder;

		public string daPath;

		public CameraMovieModeController _003C_003E4__this;

		private Awaiter<BP_MovieCameraConfig_C?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CameraMovieModeController cameraMovieModeController = _003C_003E4__this;
			BP_MovieCameraConfig_C result;
			try
			{
				Awaiter<BP_MovieCameraConfig_C> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				}
				string daPath = this.daPath;
				CameraMovieModeController cameraMovieModeController2 = _003C_003E4__this;
				if (cameraMovieModeController.Config == null)
				{
					CustomPromise<BP_MovieCameraConfig_C?> promise = new CustomPromise<BP_MovieCameraConfig_C>();
					ResourceSystem.Instance.LoadTypeAsync("BP_MovieCameraConfig_C", (Action)(() =>
					{
						ResourceSystem.Instance.LoadAsync<BP_MovieCameraConfig_C>(daPath, (Action<BP_MovieCameraConfig_C, string>)((BP_MovieCameraConfig_C? bP_MovieCameraConfig_C, string _) =>
						{
							if (bP_MovieCameraConfig_C == null)
							{
								promise.SetResult((BP_MovieCameraConfig_C)null);
							}
							else
							{
								if (cameraMovieModeController2.Config == null)
								{
									cameraMovieModeController2.Config = new MovieCameraConfig();
								}
								cameraMovieModeController2.Config.Init(bP_MovieCameraConfig_C);
								promise.SetResult(bP_MovieCameraConfig_C);
							}
						}), 100, "js_undefined");
					}), "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_MovieCameraConfig_C>, _003CInitConfig_003Ed__42>(ref val, ref this);
						return;
					}
					goto IL_00c9;
				}
				result = null;
				goto end_IL_000e;
				IL_00c9:
				result = val.GetResult();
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
	private struct _003CLoadLevelSequence_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ULevelSequence> _003C_003Et__builder;

		public string path;

		private Awaiter<ULevelSequence?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ULevelSequence result;
			try
			{
				Awaiter<ULevelSequence> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				}
				string path = this.path;
				if (path != null && !StringUtils.IsNothing(path))
				{
					CustomPromise<ULevelSequence?> promise = new CustomPromise<ULevelSequence>();
					ResourceSystem.Instance.LoadAsync<ULevelSequence>(path, (Action<ULevelSequence, string>)((ULevelSequence? levelSequence, string _) =>
					{
						if (levelSequence == null)
						{
							Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]Sequence资源加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
							promise.SetResult((ULevelSequence)null);
						}
						else
						{
							promise.SetResult(levelSequence);
						}
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULevelSequence>, _003CLoadLevelSequence_003Ed__47>(ref val, ref this);
						return;
					}
					goto IL_00c4;
				}
				result = null;
				goto end_IL_0007;
				IL_00c4:
				result = val.GetResult();
				end_IL_0007:;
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
	private struct _003CPlayMovieCamera_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CameraMovieModeController _003C_003E4__this;

		public string movieCameraConfigRowName;

		public int initialPlayCameraIndex;

		public Action<bool> callback;

		private Awaiter<BP_MovieCameraConfig_C?> _003C_003Eu__1;

		private Awaiter<ULevelSequence[]> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0335: Unknown result type (might be due to invalid IL or missing references)
			//IL_044f: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0362: Unknown result type (might be due to invalid IL or missing references)
			//IL_057a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0580: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CameraMovieModeController cameraMovieModeController = _003C_003E4__this;
			try
			{
				Awaiter<ULevelSequence[]> val;
				Awaiter<BP_MovieCameraConfig_C> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0301;
					}
					val2 = cameraMovieModeController.InitConfig("/Game/Aki/Data/Camera/DA_MovieCameraConfig.DA_MovieCameraConfig").GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_MovieCameraConfig_C>, _003CPlayMovieCamera_003Ed__45>(ref val2, ref this);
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
				if (cameraMovieModeController.MovieCameraConfigItemList.Count > 0)
				{
					List<SMovieCameraConfigItem>.Enumerator enumerator = cameraMovieModeController.MovieCameraConfigItemList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							SMovieCameraConfigItem current = enumerator.Current;
							cameraMovieModeController.CacheLevelSequenceMap.Remove(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					cameraMovieModeController.MovieCameraConfigItemList.Clear();
				}
				cameraMovieModeController.CurrentPlayState = EMovieCameraPlayState.Standby;
				if (cameraMovieModeController.MovieCameraConfigDataTable == null)
				{
					cameraMovieModeController.MovieCameraConfigKey = movieCameraConfigRowName;
					cameraMovieModeController.InitialPlayCameraIndex = initialPlayCameraIndex;
					cameraMovieModeController.PlayCallback = callback;
					cameraMovieModeController.LoadMovieCameraConfig();
				}
				else
				{
					cameraMovieModeController.StopMovieCameraInternal();
					SMovieCameraConfig dataTableRow = DataTableUtil.GetDataTableRow<SMovieCameraConfig>(cameraMovieModeController.MovieCameraConfigDataTable, movieCameraConfigRowName);
					if ((UnrealScriptStructProxy)(object)dataTableRow == (UnrealScriptStructProxy)null)
					{
						Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]Invalid MovieCameraConfig", new ReadOnlySpan<(string, object)>(("movieCameraConfigKey", (object)movieCameraConfigRowName)));
						cameraMovieModeController.PlayCallback?.Invoke(obj: false);
					}
					else
					{
						if (dataTableRow.MovieCameraConfigItemList.Num() != 0)
						{
							cameraMovieModeController.CurrentPlayState = EMovieCameraPlayState.Play;
							cameraMovieModeController.MovieCameraConfig = dataTableRow;
							cameraMovieModeController.MovieCameraConfigKey = movieCameraConfigRowName;
							cameraMovieModeController.InitialPlayCameraIndex = initialPlayCameraIndex;
							cameraMovieModeController.MovieCameraConfigItemList.Clear();
							cameraMovieModeController.MovieCameraCacheList.Clear();
							cameraMovieModeController.MovieCameraIndexCacheMap.Clear();
							cameraMovieModeController.MovieCameraCacheIndexMap.Clear();
							List<UniTask<ULevelSequence>> list = new List<UniTask<ULevelSequence>>();
							for (int i = 0; i < cameraMovieModeController.MovieCameraConfig.MovieCameraConfigItemList.Num(); i++)
							{
								SMovieCameraConfigItem sMovieCameraConfigItem = cameraMovieModeController.MovieCameraConfig.MovieCameraConfigItemList.Get(i);
								if (sMovieCameraConfigItem.Type == TEnumAsByte<EMovieCameraItemType>.op_Implicit(EMovieCameraItemType.Sequence镜头))
								{
									string text = ((object)((FSoftObjectPtr)sMovieCameraConfigItem.SequenceSetting.SequenceAsset).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
									if (!string.IsNullOrEmpty(text))
									{
										list.Add(cameraMovieModeController.LoadLevelSequence(text));
									}
								}
							}
							val = UniTask.WhenAll<ULevelSequence>((IEnumerable<UniTask<ULevelSequence>>)list).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULevelSequence[]>, _003CPlayMovieCamera_003Ed__45>(ref val, ref this);
								return;
							}
							goto IL_0301;
						}
						Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]Empty MovieCameraConfig", new ReadOnlySpan<(string, object)>(("movieCameraConfigKey", (object)movieCameraConfigRowName)));
						cameraMovieModeController.PlayCallback?.Invoke(obj: false);
					}
				}
				goto end_IL_000e;
				IL_0301:
				ULevelSequence[] result = val.GetResult();
				for (int j = 0; j < cameraMovieModeController.MovieCameraConfig.MovieCameraConfigItemList.Num(); j++)
				{
					SMovieCameraConfigItem sMovieCameraConfigItem2 = cameraMovieModeController.MovieCameraConfig.MovieCameraConfigItemList.Get(j);
					cameraMovieModeController.MovieCameraConfigItemList.Add(sMovieCameraConfigItem2);
					switch (TEnumAsByte<EMovieCameraItemType>.op_Implicit(sMovieCameraConfigItem2.Type))
					{
					case EMovieCameraItemType.Sequence镜头:
					{
						string text2 = ((object)((FSoftObjectPtr)sMovieCameraConfigItem2.SequenceSetting.SequenceAsset).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
						ULevelSequence val3 = null;
						ULevelSequence[] array = result;
						foreach (ULevelSequence val4 in array)
						{
							if (val4 != null && text2 != null && text2.EndsWith(((UnrealUObject)val4).GetName()))
							{
								val3 = val4;
								break;
							}
						}
						if (val3 != null && ((UMovieSceneSequence)val3).HasBindingTag(CameraTag, true))
						{
							cameraMovieModeController.MovieCameraIndexCacheMap[j] = cameraMovieModeController.MovieCameraCacheList.Count;
							cameraMovieModeController.MovieCameraCacheIndexMap[cameraMovieModeController.MovieCameraCacheList.Count] = j;
							cameraMovieModeController.MovieCameraCacheList.Add(j);
							cameraMovieModeController.CacheLevelSequenceMap[sMovieCameraConfigItem2] = val3;
						}
						else
						{
							Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]Sequence镜头类型配置错误", new ReadOnlySpan<(string, object)>(("index", (object)j)));
						}
						break;
					}
					case EMovieCameraItemType.战斗子镜头:
						if (GameplayTagUtils.IsValidTag((Nullable)sMovieCameraConfigItem2.FightSubCameraSetting.FightSubCameraTag))
						{
							cameraMovieModeController.MovieCameraIndexCacheMap[j] = cameraMovieModeController.MovieCameraCacheList.Count;
							cameraMovieModeController.MovieCameraCacheIndexMap[cameraMovieModeController.MovieCameraCacheList.Count] = j;
							cameraMovieModeController.MovieCameraCacheList.Add(j);
						}
						else
						{
							Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]Fight镜头类型配置错误", new ReadOnlySpan<(string, object)>(("index", (object)j)));
						}
						break;
					default:
						Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]不支持的配置类型", new ReadOnlySpan<(string, object)>(("Type", (object)(int)TEnumAsByte<EMovieCameraItemType>.op_Implicit(sMovieCameraConfigItem2.Type))));
						break;
					}
				}
				if (cameraMovieModeController.GetCurrentPlayState() == 4)
				{
					cameraMovieModeController.PlayCallback?.Invoke(obj: false);
				}
				else
				{
					bool obj;
					if (cameraMovieModeController.InitialPlayCameraIndex != -1)
					{
						obj = ((cameraMovieModeController.DebugPlayIndex >= 0) ? cameraMovieModeController.PlayMovieCameraByConfigIndex(cameraMovieModeController.DebugPlayIndex) : cameraMovieModeController.PlayMovieCameraByConfigIndex(cameraMovieModeController.InitialPlayCameraIndex));
					}
					else
					{
						obj = ((!(cameraMovieModeController.MovieCameraConfig.MovieCameraSwitchType == TEnumAsByte<EMovieCameraSwitchType>.op_Implicit(EMovieCameraSwitchType.初始随机))) ? cameraMovieModeController.PlayNextMovieCamera() : cameraMovieModeController.RandomPlayMovieCamera());
					}
					cameraMovieModeController.AddMovieCameraTag();
					cameraMovieModeController.PlayCallback?.Invoke(obj);
				}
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
	private struct _003CPlaySpecialMovieCamera_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CameraMovieModeController _003C_003E4__this;

		public Action<bool> callback;

		public string movieCameraConfigRowName;

		private SMovieCameraConfigItem _003CmovieConfigItem_003E5__2;

		private Awaiter<BP_MovieCameraConfig_C?> _003C_003Eu__1;

		private string _003CassetPath_003E5__3;

		private Awaiter<ULevelSequence?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CameraMovieModeController cameraMovieModeController = _003C_003E4__this;
			try
			{
				Awaiter<ULevelSequence> val;
				Awaiter<BP_MovieCameraConfig_C> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ff;
					}
					val2 = cameraMovieModeController.InitConfig("/Game/Aki/Data/Camera/DA_MovieCameraConfig.DA_MovieCameraConfig").GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_MovieCameraConfig_C>, _003CPlaySpecialMovieCamera_003Ed__43>(ref val2, ref this);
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
				if ((UnrealScriptStructProxy)(object)cameraMovieModeController.SpecialCameraConfigItem != (UnrealScriptStructProxy)null)
				{
					cameraMovieModeController.CacheLevelSequenceMap.Remove(cameraMovieModeController.SpecialCameraConfigItem);
					cameraMovieModeController.SpecialCameraConfigItem = null;
				}
				cameraMovieModeController.SpecialPlayCallback = callback;
				cameraMovieModeController.CurrentPlayState = EMovieCameraPlayState.Standby;
				if (cameraMovieModeController.SpecialMovieCameraConfigDataTable == null)
				{
					cameraMovieModeController.SpecialMovieCameraConfigKey = movieCameraConfigRowName;
					cameraMovieModeController.LoadSpecialMovieCameraConfig();
				}
				else
				{
					cameraMovieModeController.StopMovieCameraInternal();
					_003CmovieConfigItem_003E5__2 = DataTableUtil.GetDataTableRow<SMovieCameraConfigItem>(cameraMovieModeController.SpecialMovieCameraConfigDataTable, movieCameraConfigRowName);
					if (!((UnrealScriptStructProxy)(object)_003CmovieConfigItem_003E5__2 == (UnrealScriptStructProxy)null))
					{
						cameraMovieModeController.CurrentPlayState = EMovieCameraPlayState.PlaySpecial;
						cameraMovieModeController.SpecialCameraConfigItem = _003CmovieConfigItem_003E5__2;
						if (_003CmovieConfigItem_003E5__2.Type == TEnumAsByte<EMovieCameraItemType>.op_Implicit(EMovieCameraItemType.Sequence镜头))
						{
							_003CassetPath_003E5__3 = ((object)((FSoftObjectPtr)_003CmovieConfigItem_003E5__2.SequenceSetting.SequenceAsset).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
							val = cameraMovieModeController.LoadLevelSequence(_003CassetPath_003E5__3).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULevelSequence>, _003CPlaySpecialMovieCamera_003Ed__43>(ref val, ref this);
								return;
							}
							goto IL_01ff;
						}
						goto IL_0254;
					}
					Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头][特殊]Invalid MovieCameraConfigItem", new ReadOnlySpan<(string, object)>(("movieCameraConfigKey", (object)movieCameraConfigRowName)));
					cameraMovieModeController.SpecialPlayCallback?.Invoke(obj: false);
				}
				goto end_IL_000e;
				IL_01ff:
				ULevelSequence result = val.GetResult();
				if (result != null)
				{
					cameraMovieModeController.CacheLevelSequenceMap[_003CmovieConfigItem_003E5__2] = result;
				}
				else
				{
					Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头][特殊]Sequence镜头类型配置错误", new ReadOnlySpan<(string, object)>(("assetPath", (object)_003CassetPath_003E5__3)));
				}
				_003CassetPath_003E5__3 = null;
				goto IL_0254;
				IL_0254:
				if (cameraMovieModeController.GetCurrentPlayState() == 4)
				{
					cameraMovieModeController.SpecialPlayCallback?.Invoke(obj: false);
				}
				else
				{
					cameraMovieModeController.AddMovieCameraTag();
					bool obj = cameraMovieModeController.PlayMovieCameraByConfigItem(_003CmovieConfigItem_003E5__2);
					cameraMovieModeController.SpecialPlayCallback?.Invoke(obj);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmovieConfigItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmovieConfigItem_003E5__2 = null;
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

	private const string MOVIE_CAMERA_CONFIG_PATH = "/Game/Aki/Data/Camera/DT_MovieCameraConfigList.DT_MovieCameraConfigList";

	private const string SPECIAL_MOVIE_CAMERA_CONFIG_PATH = "/Game/Aki/Data/Camera/DT_SpecialMovieCameraConfigList.DT_SpecialMovieCameraConfigList";

	private const string MOVIE_CONFIG_DA_PATH = "/Game/Aki/Data/Camera/DA_MovieCameraConfig.DA_MovieCameraConfig";

	private const int INVALID_GAMEPLAY_TAG_ID = -1;

	private static readonly FName CameraTag;

	[StaticVariableRuleIgnore]
	private static readonly int[] MovieModeTagList;

	private bool Inited;

	private CameraModelInstance? CameraModelInstance;

	private MovieCameraConfig? Config;

	private bool SpecialMovieCameraConfigLoading;

	private UDataTable? SpecialMovieCameraConfigDataTable;

	private string SpecialMovieCameraConfigKey = "";

	private SMovieCameraConfigItem? SpecialCameraConfigItem;

	private Action<bool>? SpecialPlayCallback;

	private SMovieCameraConfigItem? CurrentPlaySpecialCameraConfigItem;

	private bool MovieCameraConfigLoading;

	private UDataTable? MovieCameraConfigDataTable;

	private string MovieCameraConfigKey = "";

	private int InitialPlayCameraIndex = -1;

	private Action<bool>? PlayCallback;

	private SMovieCameraConfig? MovieCameraConfig;

	private readonly List<SMovieCameraConfigItem> MovieCameraConfigItemList = new List<SMovieCameraConfigItem>();

	private readonly List<int> MovieCameraCacheList = new List<int>();

	private readonly Dictionary<int, int> MovieCameraIndexCacheMap = new Dictionary<int, int>();

	private readonly Dictionary<int, int> MovieCameraCacheIndexMap = new Dictionary<int, int>();

	private int CurrentPlayCameraIndex = -1;

	private int CurrentPlayCameraCacheIndex = -1;

	private SMovieCameraConfigItem? CurrentPlayCameraConfigItem;

	private EMovieCameraPlayState CurrentPlayState;

	private readonly Dictionary<SMovieCameraConfigItem, ULevelSequence> CacheLevelSequenceMap = new Dictionary<SMovieCameraConfigItem, ULevelSequence>();

	private int FightCameraTagId = -1;

	private TimerHandle? FightCameraTimerHandle;

	private SimpleLevelSequenceActor? SimpleLevelSequenceActor;

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector1 = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	private readonly Rotator TempRotator1 = Rotator.Create();

	private readonly Rotator TempRotator2 = Rotator.Create();

	private readonly int DebugPlayIndex = -1;

	static CameraMovieModeController()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		CameraTag = new FName("SequenceCamera");
		MovieModeTagList = new int[1] { GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.开启电影模式"] };
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override void OnStart(CameraModelInstance cameraModelInstance)
	{
		CameraModelInstance = cameraModelInstance;
		Inited = true;
	}

	[AsyncStateMachine(typeof(_003CInitConfig_003Ed__42))]
	private UniTask<BP_MovieCameraConfig_C?> InitConfig(string daPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitConfig_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BP_MovieCameraConfig_C>.Create();
		obj._003C_003E4__this = this;
		obj.daPath = daPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitConfig_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySpecialMovieCamera_003Ed__43))]
	public UniTask PlaySpecialMovieCamera(string movieCameraConfigRowName, Action<bool>? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySpecialMovieCamera_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.movieCameraConfigRowName = movieCameraConfigRowName;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySpecialMovieCamera_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void LoadSpecialMovieCameraConfig()
	{
		if (SpecialMovieCameraConfigDataTable != null || SpecialMovieCameraConfigLoading)
		{
			return;
		}
		SpecialMovieCameraConfigLoading = true;
		ResourceSystem.Instance.LoadAsync<UDataTable>("/Game/Aki/Data/Camera/DT_SpecialMovieCameraConfigList.DT_SpecialMovieCameraConfigList", (Action<UDataTable, string>)((UDataTable? dataTable, string _) =>
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			SpecialMovieCameraConfigLoading = false;
			if (dataTable == null)
			{
				Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头][特殊]异步加载DT表失败", default(ReadOnlySpan<(string, object)>));
				SpecialPlayCallback?.Invoke(obj: false);
			}
			else
			{
				SpecialMovieCameraConfigDataTable = dataTable;
				if (SpecialMovieCameraConfigKey != "")
				{
					UniTaskExtensions.Forget(PlaySpecialMovieCamera(SpecialMovieCameraConfigKey, SpecialPlayCallback));
				}
			}
		}), 100, "js_undefined");
	}

	[AsyncStateMachine(typeof(_003CPlayMovieCamera_003Ed__45))]
	public UniTask PlayMovieCamera(string movieCameraConfigRowName, int initialPlayCameraIndex = -1, Action<bool>? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayMovieCamera_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.movieCameraConfigRowName = movieCameraConfigRowName;
		obj.initialPlayCameraIndex = initialPlayCameraIndex;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayMovieCamera_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void LoadMovieCameraConfig()
	{
		if (MovieCameraConfigDataTable != null || MovieCameraConfigLoading)
		{
			return;
		}
		MovieCameraConfigLoading = true;
		ResourceSystem.Instance.LoadAsync<UDataTable>("/Game/Aki/Data/Camera/DT_MovieCameraConfigList.DT_MovieCameraConfigList", (Action<UDataTable, string>)((UDataTable? dataTable, string _) =>
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			if (dataTable == null)
			{
				Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]异步加载DT表失败", default(ReadOnlySpan<(string, object)>));
				PlayCallback?.Invoke(obj: false);
			}
			else
			{
				MovieCameraConfigDataTable = dataTable;
				if (MovieCameraConfigKey != "")
				{
					UniTaskExtensions.Forget(PlayMovieCamera(MovieCameraConfigKey, InitialPlayCameraIndex, PlayCallback));
				}
			}
		}), 100, "js_undefined");
	}

	[AsyncStateMachine(typeof(_003CLoadLevelSequence_003Ed__47))]
	private UniTask<ULevelSequence?> LoadLevelSequence(string? path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLevelSequence_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ULevelSequence>.Create();
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLevelSequence_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlaySequenceCamera(SMovieCameraConfigItem_SequenceSetting sequenceSetting)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		StopMovieCameraInternal();
		if (Global.BaseCharacter == null)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]Sequence镜头播放失败", new ReadOnlySpan<(string, object)>(("Global.BaseCharacter", (object)(Global.BaseCharacter != null))));
			return;
		}
		Vector tempVector = TempVector;
		FVectorDouble attachLocationOffset = sequenceSetting.BindTargetSetting.AttachLocationOffset;
		tempVector.FromUeVector(ref attachLocationOffset);
		Rotator tempRotator = TempRotator;
		FRotator attachRotatorOffset = sequenceSetting.BindTargetSetting.AttachRotatorOffset;
		tempRotator.FromUeRotator(ref attachRotatorOffset);
		Vector tempVector2 = TempVector1;
		attachLocationOffset = sequenceSetting.BindTargetSetting.SpecificLocationOffset;
		tempVector2.FromUeVector(ref attachLocationOffset);
		Rotator tempRotator2 = TempRotator1;
		attachRotatorOffset = sequenceSetting.BindTargetSetting.SpecificRotatorOffset;
		tempRotator2.FromUeRotator(ref attachRotatorOffset);
		Vector tempVector3 = TempVector2;
		attachLocationOffset = sequenceSetting.BindTargetSetting.WorldLocation;
		tempVector3.FromUeVector(ref attachLocationOffset);
		Rotator tempRotator3 = TempRotator2;
		attachRotatorOffset = sequenceSetting.BindTargetSetting.WorldRotation;
		tempRotator3.FromUeRotator(ref attachRotatorOffset);
		ULevelSequence valueOrDefault = CacheLevelSequenceMap.GetValueOrDefault(GetCurrentPlayCameraConfigItem());
		if (valueOrDefault == null)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]Sequence镜头播放失败,不应出现此情况", default(ReadOnlySpan<(string, object)>));
			StopMovieCameraInternal();
			return;
		}
		SimpleLevelSequenceActor = new SimpleLevelSequenceActor(valueOrDefault);
		SimpleLevelSequenceActor.PlaySequence(new DefaultLevelSequencePlayParam(sequenceSetting.BlendInTime, sequenceSetting.BlendOutTime, Config.SmoothFactor, Config.SmoothDelta, new BindTargetSetting(TEnumAsByte<EMovieCameraSequenceSettingBindTargetType>.op_Implicit(sequenceSetting.BindTargetSetting.BindTargetType), sequenceSetting.BindTargetSetting.AttachSocketName, TempVector, TempRotator, TempVector1, TempRotator1, TempVector2, TempRotator2), new FollowTargetSetting(sequenceSetting.FollowTargetSetting.IsFollowTarget, sequenceSetting.FollowTargetSetting.FollowType == TEnumAsByte<EMovieCameraSequenceSettingFollowTargetType>.op_Implicit(EMovieCameraSequenceSettingFollowTargetType.俯仰跟随), sequenceSetting.FollowTargetSetting.PitchFollowSpeed, sequenceSetting.FollowTargetSetting.FollowType == TEnumAsByte<EMovieCameraSequenceSettingFollowTargetType>.op_Implicit(EMovieCameraSequenceSettingFollowTargetType.偏航跟随), sequenceSetting.FollowTargetSetting.FollowSpeed, sequenceSetting.FollowTargetSetting.FollowType == TEnumAsByte<EMovieCameraSequenceSettingFollowTargetType>.op_Implicit(EMovieCameraSequenceSettingFollowTargetType.俯仰_偏航跟随), sequenceSetting.FollowTargetSetting.AngleFollowSpeed), Global.BaseCharacter));
		SimpleLevelSequenceActor.AddOnFinishedCallback(OnSequenceCameraFinished);
		SimpleLevelSequenceActor.AddOnStopCallback(OnSequenceCameraStopped);
	}

	private void PlayFightCamera(SMovieCameraConfigItem_FightSubCameraSetting fightSetting)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		StopMovieCameraInternal();
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (!FormationDataController.Instance.IsPlayerExist(playerId))
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]Fight镜头播放失败, 因为没有玩家队伍", default(ReadOnlySpan<(string, object)>));
		}
		else if (Global.BaseCharacter == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("sequenceSetting", ((object)fightSetting).ToString());
			buffer[1] = ("Global.BaseCharacter", Global.BaseCharacter != null);
			instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]Fight镜头播放失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			FormationDataController.Instance.AddPlayerTag(playerId, GameplayTagExtensions.TagId(fightSetting.FightSubCameraTag));
			FightCameraTagId = GameplayTagExtensions.TagId(fightSetting.FightSubCameraTag);
			FightCameraTimerHandle = TimerSystem.FlowTimeInstance.Delay((TTimerAction)OnFightCameraFinished, fightSetting.TimeLength * 1000f, (Stat)null, (string)null, true, 1f);
		}
	}

	public void PauseMovieCamera()
	{
		TimerHandle? fightCameraTimerHandle = FightCameraTimerHandle;
		if (fightCameraTimerHandle != null && fightCameraTimerHandle.Valid())
		{
			TimerSystem.FlowTimeInstance.Pause(FightCameraTimerHandle, (string)null);
		}
		if (SimpleLevelSequenceActor != null)
		{
			SimpleLevelSequenceActor.Pause();
		}
	}

	public void ResumeMovieCamera()
	{
		TimerHandle? fightCameraTimerHandle = FightCameraTimerHandle;
		if (fightCameraTimerHandle != null && fightCameraTimerHandle.Valid())
		{
			TimerSystem.FlowTimeInstance.Resume(FightCameraTimerHandle);
		}
		if (SimpleLevelSequenceActor != null)
		{
			SimpleLevelSequenceActor.Resume();
		}
	}

	private bool PlayNextMovieCamera()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)MovieCameraConfig == (UnrealScriptStructProxy)null)
		{
			StopMovieCamera(null, "[电影镜头]没有常规电影镜头数据,停止电影镜头");
			return false;
		}
		if (!CheckValid())
		{
			return false;
		}
		CurrentPlayState = EMovieCameraPlayState.Play;
		switch (TEnumAsByte<EMovieCameraSwitchType>.op_Implicit(MovieCameraConfig.MovieCameraSwitchType))
		{
		case EMovieCameraSwitchType.随机切换:
			return RandomPlayMovieCamera();
		case EMovieCameraSwitchType.顺序切换:
		case EMovieCameraSwitchType.初始随机:
			return SequencePlayMovieCamera();
		default:
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]未支持的播放模式", new ReadOnlySpan<(string, object)>(("Type", (object)(int)TEnumAsByte<EMovieCameraSwitchType>.op_Implicit(MovieCameraConfig.MovieCameraSwitchType))));
			return false;
		}
	}

	private bool RandomPlayMovieCamera()
	{
		if (MovieCameraCacheList.Count <= 0)
		{
			return false;
		}
		int num = (int)Math.Round(MathUtils.Instance.GetRandomFloatNumber(0f, (float)(MovieCameraCacheList.Count - 1)));
		int valueOrDefault = MovieCameraCacheIndexMap.GetValueOrDefault(num, -1);
		if (MovieCameraIndexCacheMap.TryGetValue(DebugPlayIndex, out var value))
		{
			PlayMovieCameraByCacheIndex(DebugPlayIndex, value);
		}
		else
		{
			PlayMovieCameraByCacheIndex(valueOrDefault, num);
		}
		return true;
	}

	private bool SequencePlayMovieCamera()
	{
		if (MovieCameraCacheList.Count <= 0)
		{
			return false;
		}
		int num = ((CurrentPlayCameraCacheIndex != -1) ? ((CurrentPlayCameraCacheIndex + 1) % MovieCameraCacheList.Count) : 0);
		int valueOrDefault = MovieCameraCacheIndexMap.GetValueOrDefault(num, -1);
		if (MovieCameraIndexCacheMap.TryGetValue(DebugPlayIndex, out var value))
		{
			PlayMovieCameraByCacheIndex(DebugPlayIndex, value);
		}
		else
		{
			PlayMovieCameraByCacheIndex(valueOrDefault, num);
		}
		return true;
	}

	private bool PlayMovieCameraByConfigIndex(int index)
	{
		if (!MovieCameraIndexCacheMap.TryGetValue(index, out var value))
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]使用DT表的索引播放电影镜头失败", new ReadOnlySpan<(string, object)>(("index", (object)index)));
			return false;
		}
		return PlayMovieCameraByCacheIndex(index, value);
	}

	private bool PlayMovieCameraByCacheIndex(int index, int cacheIndex)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		StopMovieCameraInternal();
		if (cacheIndex < 0 || cacheIndex >= MovieCameraCacheList.Count)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("index", index);
			buffer[1] = ("cacheIndex", cacheIndex);
			buffer[2] = ("cacheLength", MovieCameraCacheList.Count);
			instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]使用缓存的索引播放电影镜头失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		CurrentPlayCameraIndex = index;
		CurrentPlayCameraCacheIndex = cacheIndex;
		CurrentPlayCameraConfigItem = MovieCameraConfigItemList[MovieCameraCacheList[cacheIndex]];
		switch (TEnumAsByte<EMovieCameraItemType>.op_Implicit(CurrentPlayCameraConfigItem.Type))
		{
		case EMovieCameraItemType.Sequence镜头:
			PlaySequenceCamera(CurrentPlayCameraConfigItem.SequenceSetting);
			break;
		case EMovieCameraItemType.战斗子镜头:
			PlayFightCamera(CurrentPlayCameraConfigItem.FightSubCameraSetting);
			break;
		}
		return true;
	}

	private bool PlayMovieCameraByConfigItem(SMovieCameraConfigItem movieCameraConfigItem)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		StopMovieCameraInternal();
		CurrentPlaySpecialCameraConfigItem = movieCameraConfigItem;
		switch (TEnumAsByte<EMovieCameraItemType>.op_Implicit(CurrentPlaySpecialCameraConfigItem.Type))
		{
		case EMovieCameraItemType.Sequence镜头:
			PlaySequenceCamera(CurrentPlaySpecialCameraConfigItem.SequenceSetting);
			break;
		case EMovieCameraItemType.战斗子镜头:
			PlayFightCamera(CurrentPlaySpecialCameraConfigItem.FightSubCameraSetting);
			break;
		}
		return true;
	}

	public void StopMovieCamera(Action<bool>? callback = null, string reason = "")
	{
		RemoveMovieCameraTag();
		CurrentPlayState = EMovieCameraPlayState.Stop;
		StopMovieCameraInternal();
		SpecialMovieCameraConfigLoading = false;
		SpecialMovieCameraConfigDataTable = null;
		SpecialMovieCameraConfigKey = "";
		SpecialCameraConfigItem = null;
		CurrentPlaySpecialCameraConfigItem = null;
		SpecialPlayCallback = null;
		CurrentPlaySpecialCameraConfigItem = null;
		MovieCameraConfigLoading = false;
		MovieCameraConfigDataTable = null;
		MovieCameraConfigKey = "";
		InitialPlayCameraIndex = -1;
		PlayCallback = null;
		MovieCameraConfig = null;
		MovieCameraConfigItemList.Clear();
		MovieCameraCacheList.Clear();
		MovieCameraIndexCacheMap.Clear();
		MovieCameraCacheIndexMap.Clear();
		CurrentPlayCameraIndex = -1;
		CurrentPlayCameraCacheIndex = -1;
		CurrentPlayCameraConfigItem = null;
		CacheLevelSequenceMap.Clear();
		FightCameraTagId = -1;
		FightCameraTimerHandle = null;
		SimpleLevelSequenceActor = null;
		callback?.Invoke(obj: true);
	}

	private void StopMovieCameraInternal()
	{
		StopSequenceCameraInternal();
		StopFightCameraInternal();
	}

	private void StopSequenceCameraInternal()
	{
		if (CheckValid() && SimpleLevelSequenceActor != null)
		{
			SimpleLevelSequenceActor.StopSequence();
			SimpleLevelSequenceActor = null;
		}
	}

	private void StopFightCameraInternal()
	{
		if (!CheckValid() || FightCameraTagId == -1)
		{
			return;
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (FormationDataController.Instance.IsPlayerExist(playerId))
		{
			TimerHandle? fightCameraTimerHandle = FightCameraTimerHandle;
			if (fightCameraTimerHandle != null && fightCameraTimerHandle.Valid())
			{
				TimerSystem.FlowTimeInstance.Remove(FightCameraTimerHandle);
				FightCameraTimerHandle = null;
			}
			FormationDataController.Instance.RemovePlayerTag(playerId, FightCameraTagId);
			CameraModelInstance.FightCamera.LogicComponent.ForceTickOutSide();
			FightCameraTagId = -1;
		}
	}

	public int GetCurrentPlayState()
	{
		return (int)CurrentPlayState;
	}

	public int GetCurrentPlayCameraIndex()
	{
		return CurrentPlayCameraIndex;
	}

	public int GetCurrentPlayCameraCacheIndex()
	{
		return CurrentPlayCameraCacheIndex;
	}

	public SMovieCameraConfigItem? GetCurrentPlayCameraConfigItem()
	{
		if (CurrentPlayState == EMovieCameraPlayState.PlaySpecial)
		{
			return CurrentPlaySpecialCameraConfigItem;
		}
		return CurrentPlayCameraConfigItem;
	}

	public bool IsPlayingSpecialMovieCamera(string specialMovieCameraConfigKey)
	{
		if (CurrentPlayState == EMovieCameraPlayState.PlaySpecial)
		{
			return SpecialMovieCameraConfigKey == specialMovieCameraConfigKey;
		}
		return false;
	}

	private bool CheckValid()
	{
		return Inited;
	}

	private void AddMovieCameraTag()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (!FormationDataController.Instance.IsPlayerExist(playerId))
		{
			return;
		}
		int[] movieModeTagList = MovieModeTagList;
		foreach (int num in movieModeTagList)
		{
			if (!FormationDataController.Instance.HasPlayerTag(playerId, num, checkInTagContainer: true))
			{
				FormationDataController.Instance.AddPlayerTag(playerId, num);
			}
		}
	}

	private void RemoveMovieCameraTag()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (!FormationDataController.Instance.IsPlayerExist(playerId))
		{
			return;
		}
		int[] movieModeTagList = MovieModeTagList;
		foreach (int num in movieModeTagList)
		{
			if (FormationDataController.Instance.HasPlayerTag(playerId, num, checkInTagContainer: true))
			{
				FormationDataController.Instance.RemovePlayerTag(playerId, num);
			}
		}
	}

	private void OnSequenceCameraStopped(bool isSequenceStopWithFinish)
	{
		if (isSequenceStopWithFinish)
		{
			StopSequenceCameraInternal();
			if (CurrentPlayState != EMovieCameraPlayState.Stop)
			{
				PlayNextMovieCamera();
			}
		}
	}

	private void OnSequenceCameraFinished()
	{
		StopSequenceCameraInternal();
		if (CurrentPlayState != EMovieCameraPlayState.Stop)
		{
			PlayNextMovieCamera();
		}
	}

	private void OnFightCameraFinished(float delta)
	{
		StopFightCameraInternal();
		if (CurrentPlayState != EMovieCameraPlayState.Stop)
		{
			PlayNextMovieCamera();
		}
	}

	protected override void OnEnd()
	{
		StopMovieCamera(null, "系统销毁,停止电影镜头");
		Inited = false;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
	}
}
