using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Model(0)]
public class QuestResourceModel : ModelBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass45_0
	{
		public QuestResourceModel _003C_003E4__this;

		public VideoUpdater videoUpdater;

		public List<string> toDoList;

		public EPlayerGender gender;

		internal void _003CTryCheckQuestResource_003Eb__3()
		{
			_003C_003E4__this.UserClickNetWorkError(result: false);
		}

		internal void _003CTryCheckQuestResource_003Eb__4()
		{
			_003C_003E4__this.UserClickNetWorkError(result: false);
		}

		internal void _003CTryCheckQuestResource_003Eb__5()
		{
			_003C_003E4__this.UserClickNetWorkError(result: true);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckQuestData_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public QuestResourceModel _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Expected Obj, but got Unknown
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestResourceModel questResourceModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ad;
				}
				if (!questResourceModel.LoginQuestsInitialed || !questResourceModel.LoginFinishedQuestsInitialed)
				{
					Log.Instance.Warn((ELogModule)105, (ELogAuthor)71, "检查任务数据，登录任务数据还没有准备好", default(ReadOnlySpan<(string, object)>));
					ClientPullResourcePackageRequest val2 = ClientPullResourcePackageRequest.Create();
					val = Net.Instance.CallAsync((ERequestMessageId)28300, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CCheckQuestData_003Ed__46>(ref val, ref this);
						return;
					}
					goto IL_00ad;
				}
				Log.Instance.Info((ELogModule)105, (ELogAuthor)71, "检查任务数据，登录任务数据已经准备好", default(ReadOnlySpan<(string, object)>));
				result = true;
				goto end_IL_000e;
				IL_00ad:
				ClientPullResourcePackageResponse response = (ClientPullResourcePackageResponse)val.GetResult();
				result = questResourceModel.HandlePullResourcePackageResponse(response);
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
	private struct _003CCheckQuestResource_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestResourceModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestResourceModel questResourceModel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)105, (ELogAuthor)39, "登录后，尝试检查任务数据", default(ReadOnlySpan<(string, object)>));
					ResourceManagerController.Instance.ChangeHttpTickFrequency();
					List<UniTask> list = new List<UniTask>();
					questResourceModel.UserClickPromise = new CustomPromise();
					questResourceModel.UserDownloadSucPromise = new CustomPromise();
					list.Add(questResourceModel.UserDownloadSucPromise.Promise);
					list.Add(questResourceModel.UserClickPromise.Promise);
					UniTaskExtensions.Forget(questResourceModel.TryCheckQuestResource());
					UiManager.Instance.OpenView(EUiViewName.ResDownLoadLoadingView);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckQuestResource_003Ed__41>(ref val2, ref this);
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
				questResourceModel.UserClickPromise = null;
				questResourceModel.UserDownloadSucPromise = null;
				ResourceManagerController.Instance.RestoreHttpTickFrequency();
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
	private struct _003CTryCheckQuestResource_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestResourceModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestResourceModel questResourceModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013e;
				}
				_003C_003Ec__DisplayClass45_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass45_0();
				CS_0024_003C_003E8__locals8._003C_003E4__this = _003C_003E4__this;
				CS_0024_003C_003E8__locals8.toDoList = questResourceModel.GetLoginNeedDownloadPakNames();
				if (CS_0024_003C_003E8__locals8.toDoList.Count != 0)
				{
					VideoResUpdate.Instance.SetVideoResPak((EVideoResSizeType)5, CS_0024_003C_003E8__locals8.toDoList);
					CS_0024_003C_003E8__locals8.gender = PlayerInfoModel.Instance.GetPlayerGender();
					CS_0024_003C_003E8__locals8.videoUpdater = VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)5);
					Log.Instance.Info((ELogModule)105, (ELogAuthor)39, "开始 下载缺失视频", default(ReadOnlySpan<(string, object)>));
					if (questResourceModel.UpdateProxy == null)
					{
						questResourceModel.UpdateProxy = new QuestResourceUpdateProxy();
					}
					questResourceModel.SetIsDownloadNotEnoughSpaceError(result: false);
					UniTask val2 = ProcedureUtil.whetherRepeatDoOnFailedAsync((Func<UniTask<IDoResult>>)DownloadVideo, (Func<object, Func<UniTask<IDoResult>>, UniTask<IDoResult>>)FailedRetry, false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryCheckQuestResource_003Ed__45>(ref val, ref this);
						return;
					}
					goto IL_013e;
				}
				Log.Instance.Info((ELogModule)105, (ELogAuthor)39, "没有任务需要检查", default(ReadOnlySpan<(string, object)>));
				questResourceModel.UserDownloadSuc();
				goto end_IL_000e;
				IL_013e:
				val.GetResult();
				questResourceModel.UpdateProxy = null;
				Log.Instance.Info((ELogModule)105, (ELogAuthor)39, "结束 下载缺失视频", default(ReadOnlySpan<(string, object)>));
				end_IL_000e:
				[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass45_0._003C_003CTryCheckQuestResource_003Eg__DownloadVideo_007C2_003Ed))]
				UniTask<IDoResult> DownloadVideo()
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass45_0._003C_003CTryCheckQuestResource_003Eg__DownloadVideo_007C2_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
					obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass45_0._003C_003CTryCheckQuestResource_003Eg__DownloadVideo_007C2_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				}
				[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass45_0._003C_003CTryCheckQuestResource_003Eg__FailedRetry_007C1_003Ed))]
				UniTask<IDoResult> FailedRetry(object result, Func<UniTask<IDoResult>> doFunc)
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0039: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass45_0._003C_003CTryCheckQuestResource_003Eg__FailedRetry_007C1_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
					obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
					obj.doFunc = doFunc;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass45_0._003C_003CTryCheckQuestResource_003Eg__FailedRetry_007C1_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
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
	private struct _003CWaitNetworkTypeUserConfirmResult_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public QuestResourceModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestResourceModel questResourceModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				}
				if (questResourceModel.WaitUserConfirmNetworkTypePromise != null)
				{
					Log.Instance.Info((ELogModule)105, (ELogAuthor)40, "检查网络：等待用户确认蜂窝网络下载", default(ReadOnlySpan<(string, object)>));
					val = questResourceModel.WaitUserConfirmNetworkTypePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitNetworkTypeUserConfirmResult_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_009c;
				}
				result = true;
				goto end_IL_000e;
				IL_009c:
				if (!val.GetResult())
				{
					Log.Instance.Info((ELogModule)105, (ELogAuthor)40, "检查网络：用户拒绝蜂窝网络下载", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					Log.Instance.Info((ELogModule)105, (ELogAuthor)40, "检查网络：用户同意蜂窝网络下载", default(ReadOnlySpan<(string, object)>));
					result = true;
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

	private readonly Dictionary<int, List<string>> MaleQuestRef = new Dictionary<int, List<string>>();

	private readonly Dictionary<int, List<string>> FemaleQuestRef = new Dictionary<int, List<string>>();

	private readonly Dictionary<int, HashSet<int>> QuestRefCgIds = new Dictionary<int, HashSet<int>>();

	private bool UseCachePrepareResourceSize;

	private int UserFirstSelectedVideoUpdate;

	protected CustomPromise? UserClickPromise;

	protected CustomPromise? UserDownloadSucPromise;

	protected CustomPromise<bool>? UserClickOutOfMemoryViewPromise;

	protected CustomPromise<bool>? UserClickNetWorkErrorPromise;

	public readonly HashSet<int> LoginQuests = new HashSet<int>();

	public readonly HashSet<int> LoginFinishedQuests = new HashSet<int>();

	private bool LoginQuestsInitialed;

	private bool LoginFinishedQuestsInitialed;

	private QuestResourceUpdateProxy UpdateProxy;

	private int WaitUserConfirmNetworkTypeViewId;

	private CustomPromise<bool> WaitUserConfirmNetworkTypePromise;

	private bool IsDownloadNotEnoughSpaceError;

	private bool? IsReportDownloadNotEnoughSpace;

	private static QuestResourceModel? _Instance;

	public bool IsSeparateVideo => VideoResUpdate.Instance.GetIsSeparateVideo();

	public Dictionary<int, List<string>> FemaleQuestIdToPack => FemaleQuestRef;

	public Dictionary<int, List<string>> MaleQuestIdToPack => MaleQuestRef;

	public Dictionary<int, HashSet<int>> QuestIdToCgIds => QuestRefCgIds;

	public static QuestResourceModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (!VideoResUpdate.Instance.GetIsSeparateVideo())
		{
			return true;
		}
		IReadOnlyList<QuestRefVideoConfig> configList = ConfigQuestRefVideoConfigAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)39, "找不到任务视频对照配置", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (QuestRefVideoConfig item in configList)
		{
			QuestRefVideoConfig current = item;
			if (current.GirlOrBoy == 0)
			{
				if (FemaleQuestRef.ContainsKey(current.QuestId))
				{
					FemaleQuestRef[current.QuestId].Add(current.PakName);
				}
				else
				{
					List<string> list = new List<string>();
					list.Add(current.PakName);
					FemaleQuestRef[current.QuestId] = list;
				}
				if (!current.PakName.EndsWith("2"))
				{
					hashSet2.Add(current.PakName);
				}
			}
			else if (current.GirlOrBoy == 1)
			{
				if (MaleQuestRef.ContainsKey(current.QuestId))
				{
					MaleQuestRef[current.QuestId].Add(current.PakName);
				}
				else
				{
					List<string> list2 = new List<string>();
					list2.Add(current.PakName);
					MaleQuestRef[current.QuestId] = list2;
				}
				if (!current.PakName.EndsWith("2"))
				{
					hashSet.Add(current.PakName);
				}
			}
			string[] array = current.PakName.Split('_');
			if (array.Length != 0 && int.TryParse(array[0], out var result))
			{
				if (QuestRefCgIds.ContainsKey(current.QuestId))
				{
					QuestRefCgIds[current.QuestId].Add(result);
					continue;
				}
				HashSet<int> hashSet3 = new HashSet<int>();
				hashSet3.Add(result);
				QuestRefCgIds[current.QuestId] = hashSet3;
			}
		}
		VideoResUpdate.Instance.SetAllSpecialVideoResPak((EVideoResSizeType)3, new List<string>(hashSet2));
		VideoResUpdate.Instance.SetAllSpecialVideoResPak((EVideoResSizeType)4, new List<string>(hashSet));
		VideoResUpdate.Instance.CheckVideoManifestsData();
		UserFirstSelectedVideoUpdate = LauncherStorageLib.Instance.GetDeviceSaved<int>((ELauncherStorageDeviceKey)17, 0);
		Log.Instance.Info((ELogModule)105, (ELogAuthor)39, "用户最初选择任务资源状态", new ReadOnlySpan<(string, object)>(("state", (object)UserFirstSelectedVideoUpdate)));
		return true;
	}

	protected override bool OnClear()
	{
		VideoResUpdate.Instance.GetIsSeparateVideo();
		return true;
	}

	public void ClearCheckQuests()
	{
		LoginQuests.Clear();
	}

	public void FillCheckQuests(int[] quests)
	{
		LoginQuests.Clear();
		foreach (int item in quests)
		{
			LoginQuests.Add(item);
		}
		Log.Instance.Info((ELogModule)105, (ELogAuthor)39, "收到登录任务通知，填充任务视频检查数据", new ReadOnlySpan<(string, object)>(("questIds", (object)LoginQuests)));
		LoginQuestsInitialed = true;
	}

	public void FillFinishedQuests(int[] quests)
	{
		LoginFinishedQuests.Clear();
		foreach (int item in quests)
		{
			LoginFinishedQuests.Add(item);
		}
		Log.Instance.Info((ELogModule)105, (ELogAuthor)71, "收到登录任务通知，填充已完成任务视频检查数据", new ReadOnlySpan<(string, object)>(("questIds", (object)LoginFinishedQuests)));
		LoginFinishedQuestsInitialed = true;
	}

	private List<string> GetLoginPakNamesWithoutFinishedQuests(EPlayerGender gender = EPlayerGender.None)
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (gender == EPlayerGender.Female || gender == EPlayerGender.None)
		{
			foreach (KeyValuePair<int, List<string>> item in FemaleQuestRef)
			{
				if (LoginFinishedQuests.Contains(item.Key))
				{
					continue;
				}
				foreach (string item2 in item.Value)
				{
					hashSet.Add(item2);
				}
			}
		}
		if (gender == EPlayerGender.Male || gender == EPlayerGender.None)
		{
			foreach (KeyValuePair<int, List<string>> item3 in MaleQuestRef)
			{
				if (LoginFinishedQuests.Contains(item3.Key))
				{
					continue;
				}
				foreach (string item4 in item3.Value)
				{
					hashSet.Add(item4);
				}
			}
		}
		if (hashSet.Count > 0)
		{
			return new List<string>(hashSet);
		}
		return new List<string>();
	}

	private List<string> GetLoginQuestsPakNames()
	{
		if (LoginQuests.Count == 0)
		{
			return new List<string>();
		}
		HashSet<string> hashSet = new HashSet<string>();
		switch (PlayerInfoModel.Instance.GetPlayerGender())
		{
		case EPlayerGender.Female:
			foreach (int loginQuest in LoginQuests)
			{
				if (!FemaleQuestRef.TryGetValue(loginQuest, out List<string> value2))
				{
					continue;
				}
				foreach (string item in value2)
				{
					hashSet.Add(item);
				}
			}
			break;
		case EPlayerGender.Male:
			foreach (int loginQuest2 in LoginQuests)
			{
				if (!MaleQuestRef.TryGetValue(loginQuest2, out List<string> value))
				{
					continue;
				}
				foreach (string item2 in value)
				{
					hashSet.Add(item2);
				}
			}
			break;
		}
		if (hashSet.Count > 0)
		{
			return new List<string>(hashSet);
		}
		return new List<string>();
	}

	public bool NeedCheckQuestResource()
	{
		List<string> loginNeedDownloadPakNames = GetLoginNeedDownloadPakNames();
		(List<RequireFileInfo>, long, long, List<LocalFileInfo>) tuple = VideoResUpdate.Instance.AnalyzeRequireFilesByNames((IReadOnlyList<string>)loginNeedDownloadPakNames);
		return tuple.Item2 != tuple.Item3;
	}

	public List<string> GetLoginNeedDownloadPakNames()
	{
		if (ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			return GetLoginQuestsPakNames();
		}
		return GetLoginPakNamesWithoutFinishedQuests();
	}

	public void UserClicked()
	{
		if (UserClickPromise != null)
		{
			UserClickPromise.SetResult();
		}
		else
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)39, "检查任务数据点击回调错误", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void UserDownloadSuc()
	{
		if (UserDownloadSucPromise != null)
		{
			UserDownloadSucPromise.SetResult();
		}
		else
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)39, "检查任务下载回调错误", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void UserClickOutOfMemoryView(bool result)
	{
		if (UserClickOutOfMemoryViewPromise != null)
		{
			UserClickOutOfMemoryViewPromise.SetResult(result);
		}
		else
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)39, "检查任务硬盘不足回调错误", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void UserClickNetWorkError(bool result)
	{
		if (UserClickNetWorkErrorPromise != null)
		{
			UserClickNetWorkErrorPromise.SetResult(result);
		}
		else
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)39, "检查任务网络异常回调错误", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void SetIsDownloadNotEnoughSpaceError(bool result)
	{
		IsDownloadNotEnoughSpaceError = result;
	}

	public void SetIsReportDownloadNotEnoughSpace(bool result)
	{
		IsReportDownloadNotEnoughSpace = result;
	}

	[AsyncStateMachine(typeof(_003CCheckQuestResource_003Ed__41))]
	public UniTask CheckQuestResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckQuestResource_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckQuestResource_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OpenWaitNetworkTypeUserConfirm()
	{
		Log.Instance.Info((ELogModule)105, (ELogAuthor)40, "检查网络: 打开蜂窝网络下载同意弹窗", default(ReadOnlySpan<(string, object)>));
		CustomPromise<bool> waitUserConfirmNetworkTypePromise = WaitUserConfirmNetworkTypePromise;
		if (waitUserConfirmNetworkTypePromise != null && waitUserConfirmNetworkTypePromise.IsPending)
		{
			Log.Instance.Warn((ELogModule)105, (ELogAuthor)40, "检查网络: 已存在蜂窝网络下载同意弹窗的Promise, 不重复打开", default(ReadOnlySpan<(string, object)>));
			return;
		}
		WaitUserConfirmNetworkTypePromise = new CustomPromise<bool>();
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.QuestResDownloadCellNetworkConfirm);
		confirmBoxDataNew.FunctionMap.Add(0, OnCancelOrClose);
		confirmBoxDataNew.FunctionMap.Add(1, OnCancelOrClose);
		confirmBoxDataNew.FunctionMap.Add(2, OnConfirm);
		ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew, (bool success, int viewId) =>
		{
			if (!success)
			{
				Log.Instance.Error((ELogModule)105, (ELogAuthor)40, "检查网络: 蜂窝网络下载同意弹窗打开失败", default(ReadOnlySpan<(string, object)>));
				OnCancelOrClose();
			}
			else
			{
				CustomPromise<bool> waitUserConfirmNetworkTypePromise2 = WaitUserConfirmNetworkTypePromise;
				if (waitUserConfirmNetworkTypePromise2 == null || !waitUserConfirmNetworkTypePromise2.IsPending)
				{
					ConfirmBoxController.Instance.CloseNetWorkConfirmBoxView(viewId);
				}
				else
				{
					WaitUserConfirmNetworkTypeViewId = viewId;
				}
			}
		});
		void OnCancelOrClose()
		{
			WaitUserConfirmNetworkTypeViewId = 0;
			CustomPromise<bool> waitUserConfirmNetworkTypePromise2 = WaitUserConfirmNetworkTypePromise;
			if (waitUserConfirmNetworkTypePromise2 != null && waitUserConfirmNetworkTypePromise2.IsPending)
			{
				CustomPromise<bool> waitUserConfirmNetworkTypePromise3 = WaitUserConfirmNetworkTypePromise;
				WaitUserConfirmNetworkTypePromise = null;
				waitUserConfirmNetworkTypePromise3.SetResult(false);
			}
		}
		void OnConfirm()
		{
			WaitUserConfirmNetworkTypeViewId = 0;
			CustomPromise<bool> waitUserConfirmNetworkTypePromise2 = WaitUserConfirmNetworkTypePromise;
			if (waitUserConfirmNetworkTypePromise2 != null && waitUserConfirmNetworkTypePromise2.IsPending)
			{
				VideoResUpdate.Instance.SetIsAllowCellDownload(true);
				CustomPromise<bool> waitUserConfirmNetworkTypePromise3 = WaitUserConfirmNetworkTypePromise;
				WaitUserConfirmNetworkTypePromise = null;
				waitUserConfirmNetworkTypePromise3.SetResult(true);
			}
		}
	}

	private void CloseWaitNetworkTypeUserConfirm(bool bConfirm)
	{
		Log.Instance.Info((ELogModule)105, (ELogAuthor)40, "检查网络: 程序主动关闭蜂窝网络下载同意弹窗", new ReadOnlySpan<(string, object)>(("bConfirm", (object)bConfirm)));
		CustomPromise<bool> waitUserConfirmNetworkTypePromise = WaitUserConfirmNetworkTypePromise;
		WaitUserConfirmNetworkTypePromise = null;
		ConfirmBoxController.Instance.CloseNetWorkConfirmBoxView(WaitUserConfirmNetworkTypeViewId);
		waitUserConfirmNetworkTypePromise?.SetResult(bConfirm);
	}

	[AsyncStateMachine(typeof(_003CWaitNetworkTypeUserConfirmResult_003Ed__44))]
	private UniTask<bool> WaitNetworkTypeUserConfirmResult()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitNetworkTypeUserConfirmResult_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitNetworkTypeUserConfirmResult_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTryCheckQuestResource_003Ed__45))]
	public UniTask TryCheckQuestResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryCheckQuestResource_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryCheckQuestResource_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckQuestData_003Ed__46))]
	public UniTask<bool> CheckQuestData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckQuestData_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckQuestData_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool HandlePullResourcePackageResponse(ClientPullResourcePackageResponse? response)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (response == null)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)71, "检查任务数据，拉取登录任务数据失败，response为空", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if ((int)response.ErrorId != 0)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)71, "检查任务数据，拉取登录任务数据失败", new ReadOnlySpan<(string, object)>(("errCode", (object)response.ErrorId)));
			return false;
		}
		int[] array = new int[response.NeedConfirmQuestIds.Count];
		response.NeedConfirmQuestIds.CopyTo(array, 0);
		FillCheckQuests(array);
		int[] array2 = new int[response.FinishMp4QuestIds.Count];
		response.FinishMp4QuestIds.CopyTo(array2, 0);
		FillFinishedQuests(array2);
		return true;
	}

	public void CalcPrepareResource()
	{
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		if (!VideoResUpdate.Instance.GetIsSeparateVideo())
		{
			return;
		}
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		if (UseCachePrepareResourceSize)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<int, List<string>> item5 in FemaleQuestRef)
		{
			bool flag = QuestNewModel.Instance.CheckQuestFinished(item5.Key);
			bool flag2 = playerGender == EPlayerGender.Female && LoginQuests.Contains(item5.Key);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("questId", item5.Key);
			buffer[1] = ("isQuestFinished", flag);
			buffer[2] = ("isLoginFinished", flag2);
			instance.Info((ELogModule)105, (ELogAuthor)71, "CalcPrepareResource Female", (ReadOnlySpan<(string, object)>)buffer);
			if (flag || flag2)
			{
				continue;
			}
			foreach (string item6 in item5.Value)
			{
				hashSet.Add(item6);
			}
		}
		(List<RequireFileInfo>, long, long, List<LocalFileInfo>) tuple = VideoResUpdate.Instance.AnalyzeRequireFilesByNames((IReadOnlyList<string>)new List<string>(hashSet));
		long item = tuple.Item2;
		long item2 = tuple.Item3;
		VideoResUpdate.Instance.SetVideoResSize((EVideoResSizeType)3, item);
		VideoResUpdate.Instance.SetVideoResSavedSize((EVideoResSizeType)3, item2);
		VideoResUpdate.Instance.SetVideoResPak((EVideoResSizeType)3, new List<string>(hashSet));
		if ((int)VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)3).GetDownLoadState() == 0)
		{
			VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)3).SetDownLoadProgress(item2, item);
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("needSize", item);
		buffer2[1] = ("savedSize", item2);
		instance2.Info((ELogModule)105, (ELogAuthor)39, "VideoDown CalcPrepareRes Female", (ReadOnlySpan<(string, object)>)buffer2);
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (KeyValuePair<int, List<string>> item7 in MaleQuestRef)
		{
			bool flag3 = QuestNewModel.Instance.CheckQuestFinished(item7.Key);
			bool flag4 = playerGender == EPlayerGender.Male && LoginQuests.Contains(item7.Key);
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("questId", item7.Key);
			buffer3[1] = ("isQuestFinished", flag3);
			buffer3[2] = ("isLoginFinished", flag4);
			instance3.Info((ELogModule)105, (ELogAuthor)71, "CalcPrepareResource Male", (ReadOnlySpan<(string, object)>)buffer3);
			if (flag3 || flag4)
			{
				continue;
			}
			foreach (string item8 in item7.Value)
			{
				hashSet2.Add(item8);
			}
		}
		(List<RequireFileInfo>, long, long, List<LocalFileInfo>) tuple2 = VideoResUpdate.Instance.AnalyzeRequireFilesByNames((IReadOnlyList<string>)new List<string>(hashSet2));
		long item3 = tuple2.Item2;
		long item4 = tuple2.Item3;
		VideoResUpdate.Instance.SetVideoResSize((EVideoResSizeType)4, item3);
		VideoResUpdate.Instance.SetVideoResSavedSize((EVideoResSizeType)4, item4);
		VideoResUpdate.Instance.SetVideoResPak((EVideoResSizeType)4, new List<string>(hashSet2));
		if ((int)VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)4).GetDownLoadState() == 0)
		{
			VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)4).SetDownLoadProgress(item4, item3);
		}
		Log instance4 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
		buffer4[0] = ("needSize", item3);
		buffer4[1] = ("savedSize", item4);
		instance4.Info((ELogModule)105, (ELogAuthor)39, "VideoDown CalcPrepareRes Male", (ReadOnlySpan<(string, object)>)buffer4);
		UseCachePrepareResourceSize = true;
	}

	public void RefreshCachePrepareResourceSize()
	{
		UseCachePrepareResourceSize = false;
	}

	public List<string> GetQuestRefPakNames(int questId, EPlayerGender gender)
	{
		List<string> list = new List<string>();
		if (gender == EPlayerGender.Female && FemaleQuestRef.TryGetValue(questId, out List<string> value))
		{
			list = value;
		}
		if (gender == EPlayerGender.Male && MaleQuestRef.TryGetValue(questId, out List<string> value2))
		{
			list = value2;
		}
		if (gender == EPlayerGender.None)
		{
			if (MaleQuestRef.TryGetValue(questId, out List<string> value3))
			{
				list = value3;
			}
			if (FemaleQuestRef.TryGetValue(questId, out List<string> value4))
			{
				List<string> list2 = new List<string>(list.Count + value4.Count);
				list2.AddRange(list);
				list2.AddRange(value4);
				list = list2;
			}
		}
		List<string> list3 = new List<string>(list.Count);
		HashSet<string> hashSet = new HashSet<string>();
		foreach (string item in list)
		{
			if (hashSet.Add(item))
			{
				list3.Add(item);
			}
		}
		return list3;
	}

	public int[] GetQuestRefCgIds(int questId)
	{
		if (QuestRefCgIds.TryGetValue(questId, out HashSet<int> value))
		{
			int[] array = new int[value.Count];
			value.CopyTo(array, 0);
			return array;
		}
		return Array.Empty<int>();
	}

	public List<int> FilterVideoByFinishedQuest(IReadOnlyList<int> videoIds)
	{
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, HashSet<int>> questRefCgId in QuestRefCgIds)
		{
			if (!QuestNewModel.Instance.CheckQuestFinished(questRefCgId.Key))
			{
				continue;
			}
			foreach (int item in questRefCgId.Value)
			{
				hashSet.Add(item);
			}
		}
		foreach (int videoId in videoIds)
		{
			if (!hashSet.Contains(videoId))
			{
				list.Add(videoId);
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("inputVideos", videoIds);
		buffer[1] = ("outputVideos", list);
		instance.Info((ELogModule)105, (ELogAuthor)71, "过滤已完成任务视频", (ReadOnlySpan<(string, object)>)buffer);
		return list;
	}

	public static QuestResourceModel GetOrCreateInstance()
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
		_Instance = new QuestResourceModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static QuestResourceModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
