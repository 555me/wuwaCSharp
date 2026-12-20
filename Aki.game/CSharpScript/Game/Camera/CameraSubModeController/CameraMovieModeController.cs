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
	private struct _003CInitConfig_003Ed__44 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_MovieCameraConfig_C>, _003CInitConfig_003Ed__44>(ref val, ref this);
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
	private struct _003CLoadLevelSequence_003Ed__49 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULevelSequence>, _003CLoadLevelSequence_003Ed__49>(ref val, ref this);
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
	private struct _003CPlayMovieCamera_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EntityHandle targetEntity;

		public CameraMovieModeController _003C_003E4__this;

		public string movieCameraConfigRowName;

		public int initialPlayCameraIndex;

		public Action<bool> callback;

		private Awaiter<BP_MovieCameraConfig_C?> _003C_003Eu__1;

		private Awaiter<ULevelSequence[]> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_0318: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0475: Unknown result type (might be due to invalid IL or missing references)
			//IL_0509: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CameraMovieModeController cameraMovieModeController = _003C_003E4__this;
			try
			{
				Awaiter<BP_MovieCameraConfig_C> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009e;
				}
				Awaiter<ULevelSequence[]> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0327;
				}
				if (targetEntity == null || GetMovieCameraTarget(targetEntity) != null)
				{
					cameraMovieModeController.CommonTargetEntity = targetEntity;
					val = cameraMovieModeController.InitConfig("/Game/Aki/Data/Camera/DA_MovieCameraConfig.DA_MovieCameraConfig").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_MovieCameraConfig_C>, _003CPlayMovieCamera_003Ed__47>(ref val, ref this);
						return;
					}
					goto IL_009e;
				}
				goto end_IL_000e;
				IL_0327:
				ULevelSequence[] result = val2.GetResult();
				for (int i = 0; i < cameraMovieModeController.MovieCameraConfig.MovieCameraConfigItemList.Num(); i++)
				{
					SMovieCameraConfigItem sMovieCameraConfigItem = cameraMovieModeController.MovieCameraConfig.MovieCameraConfigItemList.Get(i);
					cameraMovieModeController.MovieCameraConfigItemList.Add(sMovieCameraConfigItem);
					switch (TEnumAsByte<EMovieCameraItemType>.op_Implicit(sMovieCameraConfigItem.Type))
					{
					case EMovieCameraItemType.Sequence镜头:
					{
						string text = ((object)((FSoftObjectPtr)sMovieCameraConfigItem.SequenceSetting.SequenceAsset).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
						ULevelSequence val3 = null;
						ULevelSequence[] array = result;
						foreach (ULevelSequence val4 in array)
						{
							if (val4 != null && text != null && text.EndsWith(((UnrealUObject)val4).GetName()))
							{
								val3 = val4;
								break;
							}
						}
						if (val3 != null && ((UMovieSceneSequence)val3).HasBindingTag(CameraTag, true))
						{
							cameraMovieModeController.MovieCameraIndexCacheMap[i] = cameraMovieModeController.MovieCameraCacheList.Count;
							cameraMovieModeController.MovieCameraCacheIndexMap[cameraMovieModeController.MovieCameraCacheList.Count] = i;
							cameraMovieModeController.MovieCameraCacheList.Add(i);
							cameraMovieModeController.CacheLevelSequenceMap[sMovieCameraConfigItem] = val3;
						}
						else
						{
							Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]Sequence镜头类型配置错误", new ReadOnlySpan<(string, object)>(("index", (object)i)));
						}
						break;
					}
					case EMovieCameraItemType.战斗子镜头:
						if (GameplayTagUtils.IsValidTag((Nullable)sMovieCameraConfigItem.FightSubCameraSetting.FightSubCameraTag))
						{
							cameraMovieModeController.MovieCameraIndexCacheMap[i] = cameraMovieModeController.MovieCameraCacheList.Count;
							cameraMovieModeController.MovieCameraCacheIndexMap[cameraMovieModeController.MovieCameraCacheList.Count] = i;
							cameraMovieModeController.MovieCameraCacheList.Add(i);
						}
						else
						{
							Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]Fight镜头类型配置错误", new ReadOnlySpan<(string, object)>(("index", (object)i)));
						}
						break;
					default:
						Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]不支持的配置类型", new ReadOnlySpan<(string, object)>(("Type", (object)(int)TEnumAsByte<EMovieCameraItemType>.op_Implicit(sMovieCameraConfigItem.Type))));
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
				goto end_IL_000e;
				IL_009e:
				val.GetResult();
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
							for (int k = 0; k < cameraMovieModeController.MovieCameraConfig.MovieCameraConfigItemList.Num(); k++)
							{
								SMovieCameraConfigItem sMovieCameraConfigItem2 = cameraMovieModeController.MovieCameraConfig.MovieCameraConfigItemList.Get(k);
								if (sMovieCameraConfigItem2.Type == TEnumAsByte<EMovieCameraItemType>.op_Implicit(EMovieCameraItemType.Sequence镜头))
								{
									string text2 = ((object)((FSoftObjectPtr)sMovieCameraConfigItem2.SequenceSetting.SequenceAsset).GetAssetPathName()/*cast due to constrained. prefix*/).ToString();
									if (!string.IsNullOrEmpty(text2))
									{
										list.Add(cameraMovieModeController.LoadLevelSequence(text2));
									}
								}
							}
							val2 = UniTask.WhenAll<ULevelSequence>((IEnumerable<UniTask<ULevelSequence>>)list).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULevelSequence[]>, _003CPlayMovieCamera_003Ed__47>(ref val2, ref this);
								return;
							}
							goto IL_0327;
						}
						Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]Empty MovieCameraConfig", new ReadOnlySpan<(string, object)>(("movieCameraConfigKey", (object)movieCameraConfigRowName)));
						cameraMovieModeController.PlayCallback?.Invoke(obj: false);
					}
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
	private struct _003CPlaySpecialMovieCamera_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EntityHandle targetEntity;

		public CameraMovieModeController _003C_003E4__this;

		public Action<bool> callback;

		public string movieCameraConfigRowName;

		private SMovieCameraConfigItem _003CmovieConfigItem_003E5__2;

		private Awaiter<BP_MovieCameraConfig_C?> _003C_003Eu__1;

		private string _003CassetPath_003E5__3;

		private Awaiter<ULevelSequence?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CameraMovieModeController cameraMovieModeController = _003C_003E4__this;
			try
			{
				Awaiter<BP_MovieCameraConfig_C> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009e;
				}
				Awaiter<ULevelSequence> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0225;
				}
				if (targetEntity == null || GetMovieCameraTarget(targetEntity) != null)
				{
					cameraMovieModeController.SpecialTargetEntity = targetEntity;
					val = cameraMovieModeController.InitConfig("/Game/Aki/Data/Camera/DA_MovieCameraConfig.DA_MovieCameraConfig").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_MovieCameraConfig_C>, _003CPlaySpecialMovieCamera_003Ed__45>(ref val, ref this);
						return;
					}
					goto IL_009e;
				}
				goto end_IL_000e;
				IL_0225:
				ULevelSequence result = val2.GetResult();
				if (result != null)
				{
					cameraMovieModeController.CacheLevelSequenceMap[_003CmovieConfigItem_003E5__2] = result;
				}
				else
				{
					Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头][特殊]Sequence镜头类型配置错误", new ReadOnlySpan<(string, object)>(("assetPath", (object)_003CassetPath_003E5__3)));
				}
				_003CassetPath_003E5__3 = null;
				goto IL_027a;
				IL_027a:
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
				goto end_IL_000e;
				IL_009e:
				val.GetResult();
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
							val2 = cameraMovieModeController.LoadLevelSequence(_003CassetPath_003E5__3).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULevelSequence>, _003CPlaySpecialMovieCamera_003Ed__45>(ref val2, ref this);
								return;
							}
							goto IL_0225;
						}
						goto IL_027a;
					}
					Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头][特殊]Invalid MovieCameraConfigItem", new ReadOnlySpan<(string, object)>(("movieCameraConfigKey", (object)movieCameraConfigRowName)));
					cameraMovieModeController.SpecialPlayCallback?.Invoke(obj: false);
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

	private EntityHandle? SpecialTargetEntity;

	private SMovieCameraConfigItem? CurrentPlaySpecialCameraConfigItem;

	private bool MovieCameraConfigLoading;

	private UDataTable? MovieCameraConfigDataTable;

	private string MovieCameraConfigKey = "";

	private int InitialPlayCameraIndex = -1;

	private Action<bool>? PlayCallback;

	private EntityHandle? CommonTargetEntity;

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

	[AsyncStateMachine(typeof(_003CInitConfig_003Ed__44))]
	private UniTask<BP_MovieCameraConfig_C?> InitConfig(string daPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitConfig_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BP_MovieCameraConfig_C>.Create();
		obj._003C_003E4__this = this;
		obj.daPath = daPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitConfig_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySpecialMovieCamera_003Ed__45))]
	public UniTask PlaySpecialMovieCamera(string movieCameraConfigRowName, Action<bool>? callback = null, EntityHandle? targetEntity = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySpecialMovieCamera_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.movieCameraConfigRowName = movieCameraConfigRowName;
		obj.callback = callback;
		obj.targetEntity = targetEntity;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySpecialMovieCamera_003Ed__45>(ref obj);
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
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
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
					UniTaskExtensions.Forget(PlaySpecialMovieCamera(SpecialMovieCameraConfigKey, SpecialPlayCallback, SpecialTargetEntity));
				}
			}
		}), 100, "js_undefined");
	}

	[AsyncStateMachine(typeof(_003CPlayMovieCamera_003Ed__47))]
	public UniTask PlayMovieCamera(string movieCameraConfigRowName, int initialPlayCameraIndex = -1, Action<bool>? callback = null, EntityHandle? targetEntity = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayMovieCamera_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.movieCameraConfigRowName = movieCameraConfigRowName;
		obj.initialPlayCameraIndex = initialPlayCameraIndex;
		obj.callback = callback;
		obj.targetEntity = targetEntity;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayMovieCamera_003Ed__47>(ref obj);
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
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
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
					UniTaskExtensions.Forget(PlayMovieCamera(MovieCameraConfigKey, InitialPlayCameraIndex, PlayCallback, CommonTargetEntity));
				}
			}
		}), 100, "js_undefined");
	}

	[AsyncStateMachine(typeof(_003CLoadLevelSequence_003Ed__49))]
	private UniTask<ULevelSequence?> LoadLevelSequence(string? path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLevelSequence_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ULevelSequence>.Create();
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLevelSequence_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static BaseActorComponent? GetMovieCameraTarget(EntityHandle? targetEntity)
	{
		if (targetEntity == null)
		{
			return Global.BaseCharacter?.CharacterActorComponent;
		}
		WorldEntity? entity = targetEntity.Entity;
		BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		if (baseActorComponent == null || !((EntityComponent)baseActorComponent).Valid || baseActorComponent.Owner == null)
		{
			return null;
		}
		return baseActorComponent;
	}

	private void PlaySequenceCamera(SMovieCameraConfigItem_SequenceSetting sequenceSetting)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		StopMovieCameraInternal();
		BaseActorComponent movieCameraTarget = GetMovieCameraTarget((CurrentPlayState == EMovieCameraPlayState.PlaySpecial) ? SpecialTargetEntity : CommonTargetEntity);
		if (movieCameraTarget == null)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "[电影镜头]Sequence镜头播放失败，目标不是有效的Actor", default(ReadOnlySpan<(string, object)>));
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
		SimpleLevelSequenceActor.PlaySequence(new DefaultLevelSequencePlayParam(sequenceSetting.BlendInTime, sequenceSetting.BlendOutTime, Config.SmoothFactor, Config.SmoothDelta, new BindTargetSetting(TEnumAsByte<EMovieCameraSequenceSettingBindTargetType>.op_Implicit(sequenceSetting.BindTargetSetting.BindTargetType), sequenceSetting.BindTargetSetting.AttachSocketName, TempVector, TempRotator, TempVector1, TempRotator1, TempVector2, TempRotator2), new FollowTargetSetting(sequenceSetting.FollowTargetSetting.IsFollowTarget, sequenceSetting.FollowTargetSetting.FollowType == TEnumAsByte<EMovieCameraSequenceSettingFollowTargetType>.op_Implicit(EMovieCameraSequenceSettingFollowTargetType.俯仰跟随), sequenceSetting.FollowTargetSetting.PitchFollowSpeed, sequenceSetting.FollowTargetSetting.FollowType == TEnumAsByte<EMovieCameraSequenceSettingFollowTargetType>.op_Implicit(EMovieCameraSequenceSettingFollowTargetType.偏航跟随), sequenceSetting.FollowTargetSetting.FollowSpeed, sequenceSetting.FollowTargetSetting.FollowType == TEnumAsByte<EMovieCameraSequenceSettingFollowTargetType>.op_Implicit(EMovieCameraSequenceSettingFollowTargetType.俯仰_偏航跟随), sequenceSetting.FollowTargetSetting.AngleFollowSpeed), movieCameraTarget));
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
			if (GetMovieCameraTarget(CommonTargetEntity) == null)
			{
				return false;
			}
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
			if (GetMovieCameraTarget(SpecialTargetEntity) == null)
			{
				return false;
			}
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
		SpecialTargetEntity = null;
		CurrentPlaySpecialCameraConfigItem = null;
		MovieCameraConfigLoading = false;
		MovieCameraConfigDataTable = null;
		MovieCameraConfigKey = "";
		InitialPlayCameraIndex = -1;
		PlayCallback = null;
		CommonTargetEntity = null;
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
