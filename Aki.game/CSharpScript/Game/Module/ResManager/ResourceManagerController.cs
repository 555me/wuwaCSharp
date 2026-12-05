using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ResManager.Model;
using CSharpScript.Game.Render;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Updater;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Sharphereal.UniTaskExtensions.Threading.Tasks;

namespace CSharpScript.Game.Module.ResManager;

[TickController(0)]
public class ResourceManagerController : ControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass30_0
	{
		public int timer;

		public int timeStep;

		public int timeInterval;

		public ResourceDiffUpdater testBlockUpdate;

		public VideoResourceDiffUpdater testVideoUpdate;

		public bool stoped;

		internal void _003CTestDownload_003Eb__0(float _)
		{
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			timer += timeStep;
			if (timer < timeInterval)
			{
				return;
			}
			timer = 0;
			Log instance = Log.Instance;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
			defaultInterpolatedStringHandler.AppendLiteral("地块资源下载进度:");
			ResourceDiffUpdater val = testBlockUpdate;
			defaultInterpolatedStringHandler.AppendFormatted((val == null) ? ((long?)null) : val.ViewInfo?.CurProgress);
			defaultInterpolatedStringHandler.AppendLiteral("/");
			ResourceDiffUpdater val2 = testBlockUpdate;
			defaultInterpolatedStringHandler.AppendFormatted((val2 == null) ? ((long?)null) : val2.ViewInfo?.TotalProgress);
			instance.Info((ELogModule)105, (ELogAuthor)71, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
			Log instance2 = Log.Instance;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
			defaultInterpolatedStringHandler.AppendLiteral("视频资源下载进度:");
			VideoResourceDiffUpdater val3 = testVideoUpdate;
			defaultInterpolatedStringHandler.AppendFormatted((val3 == null) ? ((long?)null) : ((ResourceDiffUpdater)val3).ViewInfo?.CurProgress);
			defaultInterpolatedStringHandler.AppendLiteral("/");
			VideoResourceDiffUpdater val4 = testVideoUpdate;
			defaultInterpolatedStringHandler.AppendFormatted((val4 == null) ? ((long?)null) : ((ResourceDiffUpdater)val4).ViewInfo?.TotalProgress);
			instance2.Info((ELogModule)105, (ELogAuthor)71, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
			if (!stoped)
			{
				stoped = true;
				VideoResourceDiffUpdater val5 = testVideoUpdate;
				if (val5 != null)
				{
					((ResourceDiffUpdater)val5).Stop();
				}
				Log.Instance.Info((ELogModule)105, (ELogAuthor)71, "停止下载", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				VideoResourceDiffUpdater val6 = testVideoUpdate;
				if (val6 != null)
				{
					UniTaskExtensions.Forget(((ResourceDiffUpdater)val6).UpdateResourceProcedure());
				}
				Log.Instance.Info((ELogModule)105, (ELogAuthor)71, "继续下载", default(ReadOnlySpan<(string, object)>));
				stoped = false;
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSubPackageDownloader_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ResourceManagerController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceManagerController resourceManagerController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					resourceManagerController.ChangeHttpTickFrequency();
					UniTask val = SubPackageDownLoadModel.Instance.InitSubPackageDownLoadItemUpdater();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSubPackageDownloader_003Ed__8>(ref val2, ref this);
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
				resourceManagerController.RestoreHttpTickFrequency();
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
	private struct _003CTestDownload_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private _003C_003Ec__DisplayClass30_0 _003C_003E8__1;

		public ResourceManagerController _003C_003E4__this;

		private TimerHandle _003CtimerId_003E5__2;

		private Awaiter<ResourceDiffUpdater> _003C_003Eu__1;

		private Awaiter<VideoResourceDiffUpdater> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Expected Obj, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceManagerController resourceManagerController = _003C_003E4__this;
			try
			{
				Awaiter<ResourceDiffUpdater> val3;
				Awaiter<VideoResourceDiffUpdater> val2;
				Awaiter val;
				ResourceDiffUpdater result;
				UniTask val4;
				VideoResourceDiffUpdater result2;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass30_0();
					val3 = ResourceDiffUpdaterFactory.CreateMapBlockUpdater("testBlock", new int[3] { 1, 2, 3 }, 1).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ResourceDiffUpdater>, _003CTestDownload_003Ed__30>(ref val3, ref this);
						return;
					}
					goto IL_00a1;
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				case 2:
					val = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0222;
				case 3:
					val = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_029b;
				case 4:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0222:
					val.GetResult();
					goto IL_0229;
					IL_00a1:
					result = val3.GetResult();
					_003C_003E8__1.testBlockUpdate = result;
					val2 = ResourceDiffUpdaterFactory.CreateVideoUpdater("testVideo", 1, (EVideoResSizeType)6, new _003C_003Ez__ReadOnlyArray<int>(new int[3] { 114, 196, 204 })).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<VideoResourceDiffUpdater>, _003CTestDownload_003Ed__30>(ref val2, ref this);
						return;
					}
					goto IL_012d;
					IL_0229:
					if (_003C_003E8__1.testBlockUpdate != null)
					{
						val4 = _003C_003E8__1.testBlockUpdate.UpdateResourceProcedure();
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTestDownload_003Ed__30>(ref val, ref this);
							return;
						}
						goto IL_029b;
					}
					goto IL_02a2;
					IL_012d:
					result2 = val2.GetResult();
					_003C_003E8__1.testVideoUpdate = result2;
					_003C_003E8__1.timeStep = 200;
					_003C_003E8__1.timeInterval = 500;
					_003C_003E8__1.timer = 0;
					_003C_003E8__1.stoped = false;
					_003CtimerId_003E5__2 = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
					{
						//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
						_003C_003E8__1.timer += _003C_003E8__1.timeStep;
						if (_003C_003E8__1.timer >= _003C_003E8__1.timeInterval)
						{
							_003C_003E8__1.timer = 0;
							Log instance = Log.Instance;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
							defaultInterpolatedStringHandler.AppendLiteral("地块资源下载进度:");
							ResourceDiffUpdater val5 = _003C_003E8__1.testBlockUpdate;
							defaultInterpolatedStringHandler.AppendFormatted((val5 == null) ? ((long?)null) : val5.ViewInfo?.CurProgress);
							defaultInterpolatedStringHandler.AppendLiteral("/");
							ResourceDiffUpdater val6 = _003C_003E8__1.testBlockUpdate;
							defaultInterpolatedStringHandler.AppendFormatted((val6 == null) ? ((long?)null) : val6.ViewInfo?.TotalProgress);
							instance.Info((ELogModule)105, (ELogAuthor)71, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
							Log instance2 = Log.Instance;
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
							defaultInterpolatedStringHandler.AppendLiteral("视频资源下载进度:");
							VideoResourceDiffUpdater val7 = _003C_003E8__1.testVideoUpdate;
							defaultInterpolatedStringHandler.AppendFormatted((val7 == null) ? ((long?)null) : ((ResourceDiffUpdater)val7).ViewInfo?.CurProgress);
							defaultInterpolatedStringHandler.AppendLiteral("/");
							VideoResourceDiffUpdater val8 = _003C_003E8__1.testVideoUpdate;
							defaultInterpolatedStringHandler.AppendFormatted((val8 == null) ? ((long?)null) : ((ResourceDiffUpdater)val8).ViewInfo?.TotalProgress);
							instance2.Info((ELogModule)105, (ELogAuthor)71, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
							if (!_003C_003E8__1.stoped)
							{
								_003C_003E8__1.stoped = true;
								VideoResourceDiffUpdater val9 = _003C_003E8__1.testVideoUpdate;
								if (val9 != null)
								{
									((ResourceDiffUpdater)val9).Stop();
								}
								Log.Instance.Info((ELogModule)105, (ELogAuthor)71, "停止下载", default(ReadOnlySpan<(string, object)>));
							}
							else
							{
								VideoResourceDiffUpdater val10 = _003C_003E8__1.testVideoUpdate;
								if (val10 != null)
								{
									UniTaskExtensions.Forget(((ResourceDiffUpdater)val10).UpdateResourceProcedure());
								}
								Log.Instance.Info((ELogModule)105, (ELogAuthor)71, "继续下载", default(ReadOnlySpan<(string, object)>));
								_003C_003E8__1.stoped = false;
							}
						}
					}), (float)_003C_003E8__1.timeStep, 1f, (Stat)null, (string)null, true);
					if (_003C_003E8__1.testVideoUpdate != null)
					{
						val4 = ((ResourceDiffUpdater)_003C_003E8__1.testVideoUpdate).UpdateResourceProcedure();
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTestDownload_003Ed__30>(ref val, ref this);
							return;
						}
						goto IL_0222;
					}
					goto IL_0229;
					IL_029b:
					val.GetResult();
					goto IL_02a2;
					IL_02a2:
					val4 = UniTaskEx.Delay(100000, false, (PlayerLoopTiming)0, default(CancellationToken), false);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTestDownload_003Ed__30>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				TimerSystem.GameplayTimeInstance.Remove(_003CtimerId_003E5__2);
				CustomPromise? loginPrepareResCheckPromise = resourceManagerController.LoginPrepareResCheckPromise;
				if (loginPrepareResCheckPromise != null)
				{
					loginPrepareResCheckPromise.SetResult();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CtimerId_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CtimerId_003E5__2 = null;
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

	private const int CUE_BLOCK_PUSH_TIME = 3000;

	public CustomPromise? LoginPrepareResCheckPromise;

	private float PushCurBlockTimer;

	private int CurBlockId = -1;

	private static ResourceManagerController? _Instance;

	public static ResourceManagerController Instance => _Instance;

	protected override bool OnInit()
	{
		InitBlockDownloadState();
		AddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		RemoveEvents();
		return true;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnNormalQuestFinishListNotify, (Action)OnQuestFinishListNotify);
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnNormalQuestFinishListNotify, (Action)OnQuestFinishListNotify);
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
	}

	public (bool downloaded, bool needReOpenMap) IsBlockResourceDownloaded(int mapId, Vector position)
	{
		if (!ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			return (downloaded: true, needReOpenMap: false);
		}
		int mapBlockFromPosition = GetMapBlockFromPosition(mapId, position);
		if (mapBlockFromPosition == -1)
		{
			return (downloaded: true, needReOpenMap: false);
		}
		ResourceManagerModel instance = ResourceManagerModel.Instance;
		return (downloaded: instance.GetBlockDownloadState(mapBlockFromPosition), needReOpenMap: instance.BlockNeedReOpenMap.Contains(mapBlockFromPosition));
	}

	public List<ResPackageInfo> GetMapBlockResPackageInfos(IReadOnlyList<int> blockIds)
	{
		ResourceManagerModel instance = ResourceManagerModel.Instance;
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		Dictionary<string, ResPackageInfo> optionalDownLoadInfo = ResPackageInfo.OptionalDownLoadInfo;
		HashSet<string> hashSet = new HashSet<string>();
		foreach (int blockId in blockIds)
		{
			string valueOrDefault = instance.MapBlockIdToPackName.GetValueOrDefault(blockId);
			if (valueOrDefault != null)
			{
				hashSet.Add(valueOrDefault);
				continue;
			}
			Log.Instance.Warn((ELogModule)105, (ELogAuthor)71, $"地块{blockId}没有配置资源包", default(ReadOnlySpan<(string, object)>));
		}
		foreach (string item in hashSet)
		{
			ResPackageInfo valueOrDefault2 = optionalDownLoadInfo.GetValueOrDefault(item);
			if (valueOrDefault2 != null)
			{
				list.Add(valueOrDefault2);
			}
			else
			{
				Log.Instance.Warn((ELogModule)105, (ELogAuthor)71, "资源包" + item + "不存在", default(ReadOnlySpan<(string, object)>));
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CInitSubPackageDownloader_003Ed__8))]
	public UniTask InitSubPackageDownloader()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSubPackageDownloader_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSubPackageDownloader_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float deltaTime)
	{
		TickPushCurBlock(deltaTime);
	}

	private void TickPushCurBlock(float deltaTime)
	{
		PushCurBlockTimer += deltaTime;
		if (!(PushCurBlockTimer >= 3000f))
		{
			return;
		}
		PushCurBlockTimer = 0f;
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		if (characterActorComponent != null)
		{
			int mapBlockFromPosition = GetMapBlockFromPosition(GameModeModel.Instance.MapId, characterActorComponent.ActorLocationProxy);
			if (mapBlockFromPosition >= 0 && mapBlockFromPosition != CurBlockId)
			{
				CurBlockId = mapBlockFromPosition;
				PushCurBlock(new _003C_003Ez__ReadOnlySingleElementList<int>(mapBlockFromPosition), "地块改变定时推送");
				ResourceDiffUpdaterManager instance = ResourceDiffUpdaterManager.Instance;
				int num = 1;
				List<int> list = new List<int>(num);
				CollectionsMarshal.SetCount(list, num);
				Span<int> span = CollectionsMarshal.AsSpan(list);
				int index = 0;
				span[index] = mapBlockFromPosition;
				instance.UpdateCurrentBlockIds(list);
			}
			Vector actorLocationProxy = characterActorComponent.ActorLocationProxy;
			ResourceDiffUpdaterManager.Instance.UpdatePositions(GameModeModel.Instance.MapId, actorLocationProxy.X, actorLocationProxy.Y, actorLocationProxy.Z);
		}
	}

	public void PushCurBlock(IReadOnlyList<int> blockIds, string? reason)
	{
		Log.Instance.Info((ELogModule)105, (ELogAuthor)71, "推送当前地块:" + string.Join(",", blockIds) + " 原因:" + reason, default(ReadOnlySpan<(string, object)>));
		SceneBlockSplitPlayerNeedBlockPush val = SceneBlockSplitPlayerNeedBlockPush.Create();
		val.PlayerNeedBlockId.AddRange((IEnumerable<int>)blockIds);
		Net.Instance.Send((EPushMessageId)29579, (IMessage)(object)val);
	}

	public int GetMapBlockFromPosition(int mapId, Vector position)
	{
		return ResourceDiffUpdaterManager.Instance.BlockModule.GetMapBlockFromPosition(mapId, position.X, position.Y);
	}

	public (bool, long, long) GetResourceDownloadStatus(string packName)
	{
		ResPackageInfo valueOrDefault = ResPackageInfo.OptionalDownLoadInfo.GetValueOrDefault(packName);
		if (valueOrDefault != null)
		{
			(List<RequireFileInfo>, long, long, long, long, long, long, long, int) tuple = valueOrDefault.AnalyzeRequireFiles(false, (ETier)0);
			long item = tuple.Item7;
			long item2 = tuple.Item8;
			return (valueOrDefault.IsCompleteUpdate(), item2, item);
		}
		Log.Instance.Error((ELogModule)105, (ELogAuthor)71, "资源包" + packName + "不存在", default(ReadOnlySpan<(string, object)>));
		return (true, 0L, 0L);
	}

	public (long, HashSet<int>) GetUnneededResourceSize(List<int> questIds)
	{
		HashSet<int> unusedVideos = ResourceDiffUpdaterManager.Instance.VideoModule.GetUnusedVideos(new HashSet<int>(questIds));
		return (ResourceDiffUpdaterManager.Instance.VideoModule.GetLocalSizeByVideoIds(unusedVideos), unusedVideos);
	}

	public void DeleteUnneededResource(List<int> curQuestIds)
	{
		var (num, hashSet) = GetUnneededResourceSize(curQuestIds);
		if (num > 0)
		{
			ResourceDiffUpdaterManager.Instance.VideoModule.DeleteByVideoIds(hashSet);
			Log.Instance.Info((ELogModule)105, (ELogAuthor)71, $"删除不需要的视频资源,释放空间:{num}", default(ReadOnlySpan<(string, object)>));
		}
	}

	public (int[], int[]) GetQuestRefRes(int questId)
	{
		int[] array = ResourceManagerModel.Instance.QuestsRefBlocks.GetValueOrDefault(questId);
		int[] questRefCgIds = QuestResourceModel.Instance.GetQuestRefCgIds(questId);
		if (array == null)
		{
			array = Array.Empty<int>();
		}
		return (array, questRefCgIds);
	}

	public (bool, long, long) GetMp4ResourceDownloadStatus(int videoId)
	{
		List<string> videoResPakByVideoIds = VideoResUpdate.Instance.GetVideoResPakByVideoIds((IReadOnlyList<int>)new List<int> { videoId }, (Nullable)null);
		if (videoResPakByVideoIds.Count <= 0)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)71, $"视频资源{videoId}没有配置资源包", default(ReadOnlySpan<(string, object)>));
			return (true, 0L, 0L);
		}
		(List<RequireFileInfo>, long, long, List<LocalFileInfo>) tuple = VideoResUpdate.Instance.AnalyzeRequireFilesByNames((IReadOnlyList<string>)videoResPakByVideoIds);
		long item = tuple.Item2;
		long item2 = tuple.Item3;
		return (item == item2, item, item2);
	}

	private void OnQuestFinishListNotify()
	{
		SaveFinishedVideoList();
		List<int> finishQuestList = QuestNewModel.Instance.GetFinishQuestList();
		ResourceDiffUpdaterManager.Instance.UpdateFinishedQuests(finishQuestList);
		if (ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			SubPackageDownLoadModel.Instance.UpdaterDownLoadSize();
			UpdateToServerResState();
			UpdateServerQuestState();
		}
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason arg3)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		if ((int)state == 3)
		{
			SaveFinishedVideoList();
			ResourceDiffUpdaterManager.Instance.AddFinishedQuest(questId);
		}
		else if ((int)state == 2)
		{
			ResourceDiffUpdaterManager.Instance.AddCurQuest(questId);
		}
	}

	private void SaveFinishedVideoList()
	{
		if (KuroSdkController.Instance.CanUseSdk())
		{
			string uid = KuroSdkController.Instance.GetCurrentLoginInfo().Uid;
			List<int> finishQuestList = QuestNewModel.Instance.GetFinishQuestList();
			Dictionary<string, HashSet<int>> dictionary = LauncherStorageLib.Instance.GetGlobal<Dictionary<string, HashSet<int>>>((ELauncherStorageGlobalKey)21, (Dictionary<string, HashSet<int>>)null) ?? new Dictionary<string, HashSet<int>>();
			dictionary[uid] = new HashSet<int>(finishQuestList);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("sdkId", uid);
			buffer[1] = ("finishedQuests", finishQuestList);
			instance.Info((ELogModule)301, (ELogAuthor)71, "保存已完成任务列表到本地存储", (ReadOnlySpan<(string, object)>)buffer);
			LauncherStorageLib.Instance.SetGlobal<Dictionary<string, HashSet<int>>>((ELauncherStorageGlobalKey)21, dictionary);
		}
	}

	protected void UpdateToServerResState()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected I4, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		QuestResourceModel instance = QuestResourceModel.Instance;
		instance.RefreshCachePrepareResourceSize();
		instance.CalcPrepareResource();
		long videoResSize = VideoResUpdate.Instance.GetVideoResSize((EVideoResSizeType)4);
		long videoResSavedSize = VideoResUpdate.Instance.GetVideoResSavedSize((EVideoResSizeType)4);
		long videoResSize2 = VideoResUpdate.Instance.GetVideoResSize((EVideoResSizeType)3);
		long videoResSavedSize2 = VideoResUpdate.Instance.GetVideoResSavedSize((EVideoResSizeType)3);
		bool flag = ResourceDiffUpdaterManager.Instance.BlockModule.IsAllBlockResourceDownloaded();
		EVideoResSizeType newResState = (EVideoResSizeType)2;
		if (flag)
		{
			if ((int)VideoResUpdate.Instance.VideoDownloadState == 1)
			{
				newResState = (EVideoResSizeType)1;
			}
			else if (videoResSize == videoResSavedSize)
			{
				newResState = (EVideoResSizeType)4;
			}
			else if (videoResSize2 == videoResSavedSize2)
			{
				newResState = (EVideoResSizeType)3;
			}
		}
		LauncherStorageLib.Instance.SetDeviceSaved<EVideoResSizeType>((ELauncherStorageDeviceKey)15, newResState);
		Log.Instance.Info((ELogModule)105, (ELogAuthor)39, "登录后上报服务器本地资源状态", new ReadOnlySpan<(string, object)>(("ResState", (object)newResState)));
		if ((int)newResState != 2)
		{
			SetQuestResourceStateRequest val = SetQuestResourceStateRequest.Create();
			val.QuestResourceState = (int)newResState;
			Net.Instance.Call((ERequestMessageId)23014, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				if ((int)(SetQuestResourceStateResponse)msg != 0)
				{
					Log.Instance.Info((ELogModule)105, (ELogAuthor)39, "计算出新状态后通知服务器任务资源状态改变", new ReadOnlySpan<(string, object)>(("新状态", (object)newResState)));
				}
			}), 0);
		}
		ESceneBlockSwithState val2 = (ESceneBlockSwithState)0;
		if (ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			val2 = (ESceneBlockSwithState)((!flag) ? 1 : 2);
		}
		Log.Instance.Info((ELogModule)105, (ELogAuthor)39, "登录后上报服务器地块资源状态", new ReadOnlySpan<(string, object)>(("BlockState", (object)val2)));
		SceneBlockSplitSwitchStatePush val3 = SceneBlockSplitSwitchStatePush.Create();
		val3.SwitchState = val2;
		Net.Instance.Send((EPushMessageId)29772, (IMessage)(object)val3);
	}

	public void UpdateBlockDownloadState(int blockId, bool downloaded)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		ResourceManagerModel instance = ResourceManagerModel.Instance;
		if (instance.GetBlockDownloadState(blockId) == downloaded)
		{
			return;
		}
		Nullable config = ConfigMapBlockInfoById.GetConfig(blockId, true);
		if (config.HasValue)
		{
			instance.SetBlockDownloadState(blockId, downloaded);
			MapBlockInfo value = config.Value;
			if (value.MapId == GameModeModel.Instance.MapId)
			{
				instance.BlockNeedReOpenMap.Add(blockId);
				return;
			}
			RenderModuleController instance2 = RenderModuleController.Instance;
			value = config.Value;
			instance2.SetWorldPartitionDataLayerState(value.BlockDatalayer, !downloaded);
		}
	}

	public bool IsNeedReOpenMap(int blockId)
	{
		return ResourceManagerModel.Instance.BlockNeedReOpenMap.Contains(blockId);
	}

	public void UpdateServerQuestState()
	{
		if (!ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			return;
		}
		QuestResourceModel instance = QuestResourceModel.Instance;
		HashSet<int> hashSet = new HashSet<int>();
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		HashSet<int> hashSet2 = new HashSet<int>();
		switch (playerGender)
		{
		case EPlayerGender.Female:
			foreach (KeyValuePair<int, List<string>> item in instance.FemaleQuestIdToPack)
			{
				int key2 = item.Key;
				hashSet2.Add(key2);
				if (!QuestNewModel.Instance.CheckQuestFinished(key2) && IsQuestResourceDownloaded(key2, playerGender))
				{
					hashSet.Add(key2);
				}
			}
			break;
		case EPlayerGender.Male:
			foreach (KeyValuePair<int, List<string>> item2 in instance.MaleQuestIdToPack)
			{
				int key = item2.Key;
				hashSet2.Add(key);
				if (!QuestNewModel.Instance.CheckQuestFinished(key) && IsQuestResourceDownloaded(key, playerGender))
				{
					hashSet.Add(key);
				}
			}
			break;
		}
		foreach (KeyValuePair<int, int[]> questsRefBlock in ResourceManagerModel.Instance.QuestsRefBlocks)
		{
			int key3 = questsRefBlock.Key;
			if (!hashSet2.Contains(key3) && !QuestNewModel.Instance.CheckQuestFinished(key3) && IsQuestResourceDownloaded(key3, playerGender))
			{
				hashSet.Add(key3);
			}
		}
		FinishDownloadQuestResourceRequest val = FinishDownloadQuestResourceRequest.Create();
		val.QuestIds.AddRange((IEnumerable<int>)hashSet);
		Log.Instance.Info((ELogModule)105, (ELogAuthor)39, "通知服务器登录任务下载完成", new ReadOnlySpan<(string, object)>(("LoginQuests", (object)hashSet)));
		Net.Instance.Call((ERequestMessageId)21668, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			FinishDownloadQuestResourceResponse val2 = (FinishDownloadQuestResourceResponse)msg;
			if (val2 != null && (int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, (EResponseMessageId)19405);
			}
		}), 0);
	}

	public List<int> GetDownloadedQuestListBeforeLogin(EPlayerGender gender = EPlayerGender.None)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		QuestResourceModel instance = QuestResourceModel.Instance;
		ResourceManagerModel instance2 = ResourceManagerModel.Instance;
		HashSet<int> hashSet = new HashSet<int>();
		IReadOnlyList<QuestResourceWhite> obj = ConfigQuestResourceWhiteAll.GetConfigList(true) ?? Array.Empty<QuestResourceWhite>();
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (QuestResourceWhite item in obj)
		{
			QuestResourceWhite current = item;
			hashSet2.Add(current.QuestId);
		}
		foreach (KeyValuePair<int, HashSet<int>> questIdToCgId in instance.QuestIdToCgIds)
		{
			if (!hashSet2.Contains(questIdToCgId.Key))
			{
				hashSet.Add(questIdToCgId.Key);
			}
		}
		foreach (KeyValuePair<int, int[]> questsRefBlock in instance2.QuestsRefBlocks)
		{
			if (!hashSet2.Contains(questsRefBlock.Key))
			{
				hashSet.Add(questsRefBlock.Key);
			}
		}
		foreach (int item2 in hashSet)
		{
			if (QuestNewModel.Instance.GetQuestConfig(item2) != null && IsQuestResourceDownloaded(item2, gender))
			{
				list.Add(item2);
			}
		}
		Log.Instance.Info((ELogModule)105, (ELogAuthor)71, $"登录前已完成资源下载的任务列表:{string.Join(",", list)}, 性别:{gender}", default(ReadOnlySpan<(string, object)>));
		return list;
	}

	public bool IsQuestResourceDownloaded(int questId, EPlayerGender gender)
	{
		ResourceManagerModel instance = ResourceManagerModel.Instance;
		int[] valueOrDefault = instance.QuestsRefBlocks.GetValueOrDefault(questId);
		if (valueOrDefault != null)
		{
			int[] array = valueOrDefault;
			foreach (int num in array)
			{
				string valueOrDefault2 = instance.MapBlockIdToPackName.GetValueOrDefault(num);
				if (valueOrDefault2 != null)
				{
					ResPackageInfo valueOrDefault3 = ResPackageInfo.OptionalDownLoadInfo.GetValueOrDefault(valueOrDefault2);
					if (valueOrDefault3 != null && !valueOrDefault3.IsCompleteDownload())
					{
						Log.Instance.Info((ELogModule)105, (ELogAuthor)71, $"任务{questId}依赖地块{num}资源未下载完成", default(ReadOnlySpan<(string, object)>));
						return false;
					}
				}
			}
		}
		List<string> questRefPakNames = QuestResourceModel.Instance.GetQuestRefPakNames(questId, gender);
		(List<RequireFileInfo>, long, long, List<LocalFileInfo>) tuple = VideoResUpdate.Instance.AnalyzeRequireFilesByNames((IReadOnlyList<string>)questRefPakNames);
		long item = tuple.Item2;
		long item2 = tuple.Item3;
		bool flag = item == item2;
		if (!flag)
		{
			Log.Instance.Info((ELogModule)105, (ELogAuthor)71, $"任务{questId}依赖视频资源未下载完成", default(ReadOnlySpan<(string, object)>));
		}
		return flag;
	}

	public void InitBlockDownloadState()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		ResourceManagerModel instance = ResourceManagerModel.Instance;
		foreach (KeyValuePair<int, string> item in instance.MapBlockIdToPackName)
		{
			int key = item.Key;
			string value = item.Value;
			ResPackageInfo valueOrDefault = ResPackageInfo.OptionalDownLoadInfo.GetValueOrDefault(value);
			if (valueOrDefault != null)
			{
				bool flag = valueOrDefault.IsCompleteDownload();
				instance.SetBlockDownloadState(key, flag);
				Nullable config = ConfigMapBlockInfoById.GetConfig(key, true);
				if (config.HasValue)
				{
					RenderModuleController instance2 = RenderModuleController.Instance;
					MapBlockInfo value2 = config.Value;
					instance2.SetWorldPartitionDataLayerState(value2.BlockDatalayer, !flag);
				}
			}
			else
			{
				Log.Instance.Warn((ELogModule)105, (ELogAuthor)71, $"地块{key},packName:{value}对应的ResPackageInfo不存在", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CTestDownload_003Ed__30))]
	public UniTask TestDownload()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTestDownload_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTestDownload_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ChangeHttpTickFrequency()
	{
		Log.Instance.Info((ELogModule)301, (ELogAuthor)71, "ChangeHttpTickFrequency: set http tick to max", default(ReadOnlySpan<(string, object)>));
		Http.SetHttpThreadActiveMinimumSleepTimeInSeconds(0f);
		Http.SetHttpThreadIdleMinimumSleepTimeInSeconds(0f);
	}

	public void RestoreHttpTickFrequency()
	{
		Log.Instance.Info((ELogModule)301, (ELogAuthor)71, "RestoreHttpTickFrequency: restore http tick to game default", default(ReadOnlySpan<(string, object)>));
		Http.SetHttpThreadActiveMinimumSleepTimeInSeconds(0.005f);
		Http.SetHttpThreadIdleMinimumSleepTimeInSeconds(0.033f);
	}

	public static ResourceManagerController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ResourceManagerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ResourceManagerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
