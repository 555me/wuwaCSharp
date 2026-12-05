using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Updater;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.ResManager;

public class ResourceDiffUpdaterFactory
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public int[] blockIds;

		internal void _003CCreateMapBlockUpdater_003Eb__0(EResDownloadStatus state)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state == 4)
			{
				ResourceManagerController instance = ResourceManagerController.Instance;
				int[] array = blockIds;
				foreach (int blockId in array)
				{
					instance.UpdateBlockDownloadState(blockId, downloaded: true);
				}
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCompositeUpdater_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<CompositeResourceDiffUpdater> _003C_003Et__builder;

		public string name;

		public int priority;

		public int[] blockIds;

		public int[] videoIds;

		public EVideoResSizeType videoResType;

		private CompositeResourceDiffUpdater _003Ccomposite_003E5__2;

		private Awaiter<ResourceDiffUpdater> _003C_003Eu__1;

		private Awaiter<VideoResourceDiffUpdater> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CompositeResourceDiffUpdater result3;
			try
			{
				Awaiter<ResourceDiffUpdater> val3;
				Awaiter<VideoResourceDiffUpdater> val2;
				Awaiter val;
				VideoResourceDiffUpdater result;
				UniTask val4;
				ResourceDiffUpdater result2;
				switch (num)
				{
				default:
					_003Ccomposite_003E5__2 = new CompositeResourceDiffUpdater(name, priority);
					if (blockIds.Length != 0)
					{
						val3 = CreateMapBlockUpdater(name + "_Block", blockIds, priority).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ResourceDiffUpdater>, _003CCreateCompositeUpdater_003Ed__3>(ref val3, ref this);
							return;
						}
						goto IL_00af;
					}
					goto IL_00c3;
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00af;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014c;
				case 2:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_014c:
					result = val2.GetResult();
					_003Ccomposite_003E5__2.AddChild((ResourceDiffUpdater)(object)result);
					goto IL_0162;
					IL_0162:
					val4 = _003Ccomposite_003E5__2.Init();
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCompositeUpdater_003Ed__3>(ref val, ref this);
						return;
					}
					break;
					IL_00af:
					result2 = val3.GetResult();
					_003Ccomposite_003E5__2.AddChild(result2);
					goto IL_00c3;
					IL_00c3:
					if (videoIds.Length != 0)
					{
						val2 = CreateVideoUpdater(name + "_Video", priority, videoResType, videoIds).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<VideoResourceDiffUpdater>, _003CCreateCompositeUpdater_003Ed__3>(ref val2, ref this);
							return;
						}
						goto IL_014c;
					}
					goto IL_0162;
				}
				val.GetResult();
				result3 = _003Ccomposite_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccomposite_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccomposite_003E5__2 = null;
			_003C_003Et__builder.SetResult(result3);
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
	private struct _003CCreateCoreUpdaters_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ResourceDiffUpdater[]> _003C_003Et__builder;

		private List<ResourceDiffUpdater> _003CupdaterList_003E5__2;

		private HashSet<int> _003CvideoIds_003E5__3;

		private Awaiter<ResourceDiffUpdater> _003C_003Eu__1;

		private Awaiter<VideoResourceDiffUpdater> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceDiffUpdater[] result2;
			try
			{
				Awaiter<VideoResourceDiffUpdater> val;
				Awaiter<ResourceDiffUpdater> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0172;
					}
					_003CupdaterList_003E5__2 = new List<ResourceDiffUpdater>();
					HashSet<int> coreBlockIds = ResourceDiffUpdaterManager.Instance.BlockModule.GetCoreBlockIds(ResourceDiffUpdaterManager.Instance.Context);
					_003CvideoIds_003E5__3 = ResourceDiffUpdaterManager.Instance.VideoModule.GetCoreVideoIds(ResourceDiffUpdaterManager.Instance.Context);
					if (coreBlockIds.Count <= 0)
					{
						goto IL_00f3;
					}
					int[] array = new int[coreBlockIds.Count];
					coreBlockIds.CopyTo(array);
					val2 = CreateMapBlockUpdater("Core_MapBlock", array, 90).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ResourceDiffUpdater>, _003CCreateCoreUpdaters_003Ed__0>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ResourceDiffUpdater result = val2.GetResult();
				if (result != null)
				{
					_003CupdaterList_003E5__2.Add(result);
				}
				goto IL_00f3;
				IL_0188:
				result2 = _003CupdaterList_003E5__2.ToArray();
				goto end_IL_0007;
				IL_0172:
				VideoResourceDiffUpdater result3 = val.GetResult();
				_003CupdaterList_003E5__2.Add((ResourceDiffUpdater)(object)result3);
				goto IL_0188;
				IL_00f3:
				if (_003CvideoIds_003E5__3.Count > 0)
				{
					val = CreateVideoUpdater("Core_QuestVideo", 90, (EVideoResSizeType)6, new List<int>(_003CvideoIds_003E5__3)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<VideoResourceDiffUpdater>, _003CCreateCoreUpdaters_003Ed__0>(ref val, ref this);
						return;
					}
					goto IL_0172;
				}
				goto IL_0188;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CupdaterList_003E5__2 = null;
				_003CvideoIds_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CupdaterList_003E5__2 = null;
			_003CvideoIds_003E5__3 = null;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CCreateMapBlockUpdater_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ResourceDiffUpdater> _003C_003Et__builder;

		public int[] blockIds;

		public string name;

		public int priority;

		private _003C_003Ec__DisplayClass1_0 _003C_003E8__1;

		private ResourceDiffUpdater _003Cupdater_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Expected Obj, but got Unknown
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceDiffUpdater result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass1_0();
					_003C_003E8__1.blockIds = blockIds;
					List<ResPackageInfo> mapBlockResPackageInfos = ResourceManagerController.Instance.GetMapBlockResPackageInfos(_003C_003E8__1.blockIds);
					_003Cupdater_003E5__2 = new ResourceDiffUpdater(name, priority, mapBlockResPackageInfos);
					UniTask val = _003Cupdater_003E5__2.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMapBlockUpdater_003Ed__1>(ref val2, ref this);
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
				_003Cupdater_003E5__2.AddOnDownloadFinish((Action<EResDownloadStatus>)((EResDownloadStatus state) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Invalid comparison between Unknown and I4
					if ((int)state == 4)
					{
						ResourceManagerController instance = ResourceManagerController.Instance;
						int[] array = _003C_003E8__1.blockIds;
						foreach (int blockId in array)
						{
							instance.UpdateBlockDownloadState(blockId, downloaded: true);
						}
					}
				}));
				result = _003Cupdater_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cupdater_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cupdater_003E5__2 = null;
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
	private struct _003CCreateRoleVoiceUpdater_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ResourceDiffUpdater> _003C_003Et__builder;

		public string[] packKeys;

		public string name;

		public int priority;

		private ResourceDiffUpdater _003Cupdater_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected Obj, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResourceDiffUpdater result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f4;
				}
				List<ResPackageInfo> list = new List<ResPackageInfo>();
				string[] array = packKeys;
				foreach (string text in array)
				{
					ResPackageInfo roleVoiceInfo = ResPackageInfo.GetRoleVoiceInfo(text);
					if (roleVoiceInfo != null)
					{
						list.Add(roleVoiceInfo);
					}
					else
					{
						Log.Instance.Warn((ELogModule)301, (ELogAuthor)71, "角色语音包未找到: " + text, default(ReadOnlySpan<(string, object)>));
					}
				}
				if (list.Count != 0)
				{
					_003Cupdater_003E5__2 = new ResourceDiffUpdater(name, priority, list);
					UniTask val2 = _003Cupdater_003E5__2.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRoleVoiceUpdater_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_00f4;
				}
				result = null;
				goto end_IL_0007;
				IL_00f4:
				val.GetResult();
				result = _003Cupdater_003E5__2;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cupdater_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cupdater_003E5__2 = null;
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
	private struct _003CCreateVideoUpdater_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<VideoResourceDiffUpdater> _003C_003Et__builder;

		public bool skipFilter;

		public IReadOnlyList<int> videoIds;

		public string name;

		public int priority;

		public EVideoResSizeType videoResType;

		private VideoResourceDiffUpdater _003Cupdater_003E5__2;

		private Awaiter<(List<LocalFileInfo>, List<RequireFileInfo>, long)> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Expected Obj, but got Unknown
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoResourceDiffUpdater result;
			try
			{
				Awaiter val;
				Awaiter<(List<LocalFileInfo>, List<RequireFileInfo>, long)> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0155;
					}
					if (VideoResUpdate.Instance.ManifestInited)
					{
						goto IL_0084;
					}
					val2 = VideoResUpdate.Instance.AnalyzeVideoManifests().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(List<LocalFileInfo>, List<RequireFileInfo>, long)>, _003CCreateVideoUpdater_003Ed__2>(ref val2, ref this);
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
				goto IL_0084;
				IL_0155:
				val.GetResult();
				result = _003Cupdater_003E5__2;
				goto end_IL_0007;
				IL_0084:
				EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
				List<int> list = (skipFilter ? new List<int>(videoIds) : ResourceDiffUpdaterManager.Instance.VideoModule.FilterVideoByFinishedQuest(FilterLauncherDownloadedVideos(videoIds), ResourceDiffUpdaterManager.Instance.Context.FinishedQuests));
				_003Cupdater_003E5__2 = new VideoResourceDiffUpdater(name, priority, videoResType);
				_003Cupdater_003E5__2.SetDownloadVideos(list, (int)playerGender);
				UniTask val3 = ((ResourceDiffUpdater)_003Cupdater_003E5__2).Init();
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateVideoUpdater_003Ed__2>(ref val, ref this);
					return;
				}
				goto IL_0155;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cupdater_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cupdater_003E5__2 = null;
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

	[AsyncStateMachine(typeof(_003CCreateCoreUpdaters_003Ed__0))]
	public static UniTask<ResourceDiffUpdater[]> CreateCoreUpdaters()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCoreUpdaters_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ResourceDiffUpdater[]>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCoreUpdaters_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMapBlockUpdater_003Ed__1))]
	public static UniTask<ResourceDiffUpdater> CreateMapBlockUpdater(string name, int[] blockIds, int priority)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMapBlockUpdater_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ResourceDiffUpdater>.Create();
		obj.name = name;
		obj.blockIds = blockIds;
		obj.priority = priority;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMapBlockUpdater_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateVideoUpdater_003Ed__2))]
	public static UniTask<VideoResourceDiffUpdater> CreateVideoUpdater(string name, int priority, EVideoResSizeType videoResType, IReadOnlyList<int> videoIds, bool skipFilter = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateVideoUpdater_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<VideoResourceDiffUpdater>.Create();
		obj.name = name;
		obj.priority = priority;
		obj.videoResType = videoResType;
		obj.videoIds = videoIds;
		obj.skipFilter = skipFilter;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateVideoUpdater_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCompositeUpdater_003Ed__3))]
	public static UniTask<CompositeResourceDiffUpdater> CreateCompositeUpdater(string name, int priority, int[] blockIds, EVideoResSizeType videoResType, int[] videoIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCompositeUpdater_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<CompositeResourceDiffUpdater>.Create();
		obj.name = name;
		obj.priority = priority;
		obj.blockIds = blockIds;
		obj.videoResType = videoResType;
		obj.videoIds = videoIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCompositeUpdater_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateRoleVoiceUpdater_003Ed__4))]
	public static UniTask<ResourceDiffUpdater?> CreateRoleVoiceUpdater(string name, string[] packKeys, int priority)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRoleVoiceUpdater_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ResourceDiffUpdater>.Create();
		obj.name = name;
		obj.packKeys = packKeys;
		obj.priority = priority;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRoleVoiceUpdater_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static IReadOnlyList<int> FilterLauncherDownloadedVideos(IReadOnlyList<int> videoIds)
	{
		HashSet<int> global = LauncherStorageLib.Instance.GetGlobal<HashSet<int>>((ELauncherStorageGlobalKey)19, (HashSet<int>)null);
		if (global == null)
		{
			return videoIds;
		}
		Log.Instance.Info((ELogModule)301, (ELogAuthor)71, "热更阶段已下载视频列表", new ReadOnlySpan<(string, object)>(("finishedVideoList", (object)global)));
		List<int> list = new List<int>();
		foreach (int videoId in videoIds)
		{
			if (!global.Contains(videoId))
			{
				list.Add(videoId);
			}
		}
		return list;
	}
}
