using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Module;
using CSharpScript.Launcher.Update.ResourceDiffUpdate.Updater;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

public class SubPackageController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CIsNotUseCellData_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SubPackageController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubPackageController subPackageController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					SubPackageController subPackageController2 = _003C_003E4__this;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					bool havePlayerId = PlayerInfoModel.Instance.GetId().GetValueOrDefault() > 0;
					bool flag = ((!havePlayerId) ? (subPackageController.AgreeUseCell == true) : LocalStorage.GetPlayer(ELocalStoragePlayerKey.SubDownLoadAgreeUseCellData, defaultValue: false));
					if (!flag && SubPackageDownLoadModel.Instance.NetworkListener.GetNetworkType() == 3)
					{
						ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SubPackageDownloadCellNetworkConfirm)
						{
							FunctionMap = 
							{
								{
									1,
									(Action)(() =>
									{
										promise?.SetResult(true);
										ConfirmBoxController.Instance.CloseConfirmBoxView();
										if (!havePlayerId)
										{
											AppUtil.QuitGame("DownloadSubPackageNotAllowedInCellNetwork");
										}
									})
								},
								{
									2,
									(Action)(() =>
									{
										promise?.SetResult(false);
										subPackageController2.AgreeUseCell = true;
										if (havePlayerId)
										{
											LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadAgreeUseCellData, value: true);
										}
										EventSystem.Instance.Emit(EEventName.OnRefreshSubPackUseCellData);
									})
								}
							}
						};
						ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
					}
					else
					{
						promise?.SetResult(false);
					}
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CIsNotUseCellData_003Ed__13>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CPrioritySubPackageDownLoading_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SubPackageController _003C_003E4__this;

		public List<int> idList;

		public Action callBack;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubPackageController subPackageController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = subPackageController.IsNotUseCellData().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrioritySubPackageDownLoading_003Ed__8>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					int pauseSubPackageId = SubPackageDownLoadModel.Instance.PauseSubPackageId;
					if (pauseSubPackageId != 0 && !idList.Contains(pauseSubPackageId))
					{
						SubPackageDownLoadModel.Instance.SetSubPackageDownLoadItemStateMap(pauseSubPackageId, ESubPackageDownLoadState.Waiting);
						SubPackageDownLoadModel.Instance.SubPackageDownLoadList.Insert(0, pauseSubPackageId);
					}
					int downLoadingSubPackageId = SubPackageDownLoadModel.Instance.DownLoadingSubPackageId;
					if (downLoadingSubPackageId != 0 && !idList.Contains(downLoadingSubPackageId))
					{
						subPackageController.StopSubPackageDownLoading(downLoadingSubPackageId);
						SubPackageDownLoadModel.Instance.SetSubPackageDownLoadItemStateMap(downLoadingSubPackageId, ESubPackageDownLoadState.Waiting);
						SubPackageDownLoadModel.Instance.SubPackageDownLoadList.Insert(0, downLoadingSubPackageId);
					}
					List<int> list = new List<int>();
					List<int>.Enumerator enumerator = SubPackageDownLoadModel.Instance.SubPackageDownLoadList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (!idList.Contains(current))
							{
								list.Add(current);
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
					SubPackageDownLoadModel.Instance.SubPackageDownLoadList = list;
					List<int> list2 = new List<int>();
					enumerator = idList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current2 = enumerator.Current;
							if (SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(current2) != ESubPackageDownLoadState.Finish && current2 != downLoadingSubPackageId)
							{
								list2.Add(current2);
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
					enumerator = list2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current3 = enumerator.Current;
							SubPackageDownLoadModel.Instance.SetSubPackageDownLoadItemStateMap(current3, ESubPackageDownLoadState.Waiting);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					SubPackageDownLoadModel.Instance.SubPackageDownLoadList.InsertRange(0, list2);
					subPackageController.DownLoadPackage();
					callBack?.Invoke();
					EventSystem.Instance.Emit(EEventName.OnRefreshSubPackageDownLoadByPriority);
					subPackageController.SaveLocalDownLoadList();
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
	private struct _003CPushSubPackageDownLoading_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SubPackageController _003C_003E4__this;

		public List<int> idList;

		public Action callBack;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubPackageController subPackageController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = subPackageController.IsNotUseCellData().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPushSubPackageDownLoading_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					List<int>.Enumerator enumerator = idList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(current) != ESubPackageDownLoadState.Finish && SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(current) != ESubPackageDownLoadState.DownLoading)
							{
								SubPackageDownLoadModel.Instance.SetSubPackageDownLoadItemStateMap(current, ESubPackageDownLoadState.Waiting);
								if (current != SubPackageDownLoadModel.Instance.KeyPackageStateId)
								{
									SubPackageDownLoadModel.Instance.SubPackageDownLoadList.Add(current);
								}
								else
								{
									SubPackageDownLoadModel.Instance.SubPackageDownLoadList.Insert(0, current);
								}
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
					if (SubPackageDownLoadModel.Instance.PauseSubPackageId == 0)
					{
						subPackageController.DownLoadPackage();
					}
					callBack?.Invoke();
					EventSystem.Instance.Emit(EEventName.OnRefreshSubPackageDownLoadByPriority);
					subPackageController.SaveLocalDownLoadList();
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
	private struct _003CRestartSubPackageDownLoading_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SubPackageController _003C_003E4__this;

		public Action callBack;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubPackageController subPackageController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = subPackageController.IsNotUseCellData().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRestartSubPackageDownLoading_003Ed__7>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					if (SubPackageDownLoadModel.Instance.PauseSubPackageId != 0)
					{
						SubPackageDownLoadModel.Instance.SubPackageDownLoadList.Insert(0, SubPackageDownLoadModel.Instance.PauseSubPackageId);
						SubPackageDownLoadModel.Instance.SetSubPackageDownLoadItemStateMap(SubPackageDownLoadModel.Instance.PauseSubPackageId, ESubPackageDownLoadState.Waiting);
					}
					subPackageController.DownLoadPackage();
					callBack?.Invoke();
					EventSystem.Instance.Emit(EEventName.OnRefreshSubPackageDownLoadByPriority);
					subPackageController.SaveLocalDownLoadList();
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

	public float ENTER_AREA_CD = 10000f;

	private bool? HaveDeleteUnneededResourceOnInit = false;

	private bool? AgreeUseCell = false;

	private float? NextCanShowTipsTime = 0f;

	public int RecallDownLoadTraceId = -1;

	public int MobileResCleanUpTraceId = -1;

	private const float WAIT_UPDATER_STOP_TIMEOUT_MS = 3000f;

	private static SubPackageController? _Instance;

	public static SubPackageController Instance => _Instance;

	public void DeleteUnneededResourceOnInit()
	{
		if (HaveDeleteUnneededResourceOnInit == true || !VideoResUpdate.Instance.IsVideoClearGrayBoxHit())
		{
			return;
		}
		HaveDeleteUnneededResourceOnInit = true;
		int valueOrDefault = PlayerInfoModel.Instance.GetId().GetValueOrDefault();
		if (LocalStorage.GetPlayer(ELocalStoragePlayerKey.SubDownLoadClearOnLogin, defaultValue: false))
		{
			int global = LocalStorage.GetGlobal(ELocalStorageGlobalKey.SubDownLoadClearLastWorldDoneUid, 0);
			if (global != 0 && global != valueOrDefault)
			{
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadClearOnLogin, value: false);
			}
			else
			{
				DeleteUnneededResource(isAutoClear: true);
			}
		}
		if (valueOrDefault != 0)
		{
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.SubDownLoadClearLastWorldDoneUid, valueOrDefault);
		}
	}

	private void DownLoadPackage()
	{
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		SubPackageDownLoadModel.Instance.PauseSubPackageId = 0;
		if (SubPackageDownLoadModel.Instance.DownLoadingSubPackageId != 0 || SubPackageDownLoadModel.Instance.SubPackageDownLoadList.Count == 0)
		{
			return;
		}
		int num = SubPackageDownLoadModel.Instance.SubPackageDownLoadList[0];
		SubPackageDownLoadModel.Instance.SubPackageDownLoadList.RemoveAt(0);
		if (num == 0)
		{
			return;
		}
		if (SubPackageDownLoadModel.Instance.IsKeyPackageDownLoadingPause() && num != 1)
		{
			SubPackageDownLoadModel.Instance.SubPackageDownLoadList.Insert(0, num);
			return;
		}
		if (SubPackageDownLoadModel.Instance.HaveNotEnoughSpace(num))
		{
			SubPackageDownLoadModel.Instance.SetSubPackageDownLoadItemStateMap(num, ESubPackageDownLoadState.Pause);
			if (!UiManager.Instance.IsViewOpen(EUiViewName.SubPackageDownLoadFreeSpaceTipsView))
			{
				UiManager.Instance.OpenView(EUiViewName.SubPackageDownLoadFreeSpaceTipsView, num);
			}
			return;
		}
		SubPackageDownLoadModel.Instance.SetSubPackageDownLoadItemStateMap(num, ESubPackageDownLoadState.DownLoading);
		List<ResourceDiffUpdater> list = SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemUpdater(num) ?? new List<ResourceDiffUpdater>();
		foreach (ResourceDiffUpdater item in list)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("id", num);
			buffer[1] = ("TotalProgress", item.ViewInfo.TotalSize);
			buffer[2] = ("CurProgress", item.ViewInfo.SavedSize);
			buffer[3] = ("updater", item.Name);
			instance.Info((ELogModule)301, (ELogAuthor)5, "update.UpdateResourceProcedure()", (ReadOnlySpan<(string, object)>)buffer);
			UniTaskExtensions.Forget(item.UpdateResourceProcedure());
		}
		foreach (ResourceDiffUpdater item2 in list)
		{
			ReportSubPackageDownLoadLogEvent(num, 1, item2);
		}
		if (num == 1)
		{
			ClearLocalDownLoadList();
			ReportSubPackageKeySubPackageLogEvent(0, 1);
		}
		else
		{
			SaveLocalDownLoadList();
		}
	}

	[AsyncStateMachine(typeof(_003CPushSubPackageDownLoading_003Ed__6))]
	public UniTask PushSubPackageDownLoading(List<int> idList, Action? callBack = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPushSubPackageDownLoading_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.idList = idList;
		obj.callBack = callBack;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPushSubPackageDownLoading_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRestartSubPackageDownLoading_003Ed__7))]
	public UniTask RestartSubPackageDownLoading(int id, Action? callBack = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRestartSubPackageDownLoading_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callBack = callBack;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRestartSubPackageDownLoading_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrioritySubPackageDownLoading_003Ed__8))]
	public UniTask PrioritySubPackageDownLoading(List<int> idList, Action? callBack = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPrioritySubPackageDownLoading_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.idList = idList;
		obj.callBack = callBack;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrioritySubPackageDownLoading_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopSubPackageDownLoading(int id, Action? callBack = null)
	{
		if (SubPackageDownLoadModel.Instance.DownLoadingSubPackageId != id || id == 0)
		{
			return;
		}
		SubPackageDownLoadModel.Instance.SetSubPackageDownLoadItemStateMap(id, ESubPackageDownLoadState.Pause);
		foreach (ResourceDiffUpdater item in SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemUpdater(id) ?? new List<ResourceDiffUpdater>())
		{
			item.Stop();
		}
		SubPackageDownLoadModel.Instance.DownLoadingSubPackageId = 0;
		callBack?.Invoke();
		EventSystem.Instance.Emit(EEventName.OnRefreshSubPackageDownLoadByPriority);
		SaveLocalDownLoadList();
	}

	public void CancelSubPackageDownLoading(int id)
	{
		if (SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(id) == ESubPackageDownLoadState.Finish)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int subPackageDownLoad in SubPackageDownLoadModel.Instance.SubPackageDownLoadList)
		{
			if (subPackageDownLoad != id)
			{
				list.Add(subPackageDownLoad);
			}
		}
		SubPackageDownLoadModel.Instance.SubPackageDownLoadList = list;
		SubPackageDownLoadModel.Instance.SetSubPackageDownLoadItemStateMap(id, ESubPackageDownLoadState.None);
		if (id == SubPackageDownLoadModel.Instance.PauseSubPackageId)
		{
			SubPackageDownLoadModel.Instance.PauseSubPackageId = 0;
			DownLoadPackage();
		}
		if (id == SubPackageDownLoadModel.Instance.DownLoadingSubPackageId)
		{
			SubPackageDownLoadModel.Instance.DownLoadingSubPackageId = 0;
			DownLoadPackage();
		}
		foreach (ResourceDiffUpdater item in SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemUpdater(id) ?? new List<ResourceDiffUpdater>())
		{
			item.Stop();
		}
		EventSystem.Instance.Emit(EEventName.OnRefreshSubPackageDownLoadByPriority);
		SaveLocalDownLoadList();
	}

	public void CancelSubPackageDownLoadingList(List<int> idList)
	{
		List<int> list = new List<int>();
		foreach (int subPackageDownLoad in SubPackageDownLoadModel.Instance.SubPackageDownLoadList)
		{
			if (!idList.Contains(subPackageDownLoad) && SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(subPackageDownLoad) != ESubPackageDownLoadState.Finish)
			{
				list.Add(subPackageDownLoad);
			}
		}
		SubPackageDownLoadModel.Instance.SubPackageDownLoadList = list;
		foreach (int id in idList)
		{
			if (SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(id) == ESubPackageDownLoadState.Finish)
			{
				continue;
			}
			SubPackageDownLoadModel.Instance.SetSubPackageDownLoadItemStateMap(id, ESubPackageDownLoadState.None);
			if (id == SubPackageDownLoadModel.Instance.PauseSubPackageId)
			{
				SubPackageDownLoadModel.Instance.PauseSubPackageId = 0;
				DownLoadPackage();
			}
			if (id == SubPackageDownLoadModel.Instance.DownLoadingSubPackageId)
			{
				SubPackageDownLoadModel.Instance.DownLoadingSubPackageId = 0;
				DownLoadPackage();
			}
			foreach (ResourceDiffUpdater item in SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemUpdater(id) ?? new List<ResourceDiffUpdater>())
			{
				item.Stop();
			}
		}
		EventSystem.Instance.Emit(EEventName.OnRefreshSubPackageDownLoadByPriority);
		SaveLocalDownLoadList();
	}

	public void DeleteUnneededResource(bool isAutoClear)
	{
		ReportSubPackageClearSpaceLogEvent();
		List<int> finishQuestList = QuestNewModel.Instance.GetFinishQuestList();
		HashSet<int> hashSet = (isAutoClear ? SubPackageDownLoadModel.Instance.GetRecallProtectedQuestIds() : new HashSet<int>());
		List<int> list;
		if (hashSet.Count > 0)
		{
			list = new List<int>();
			foreach (int item in finishQuestList)
			{
				if (!hashSet.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		else
		{
			list = finishQuestList;
		}
		if (hashSet.Count > 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("protectedQuestIds", string.Join(",", hashSet));
			buffer[1] = ("clearQuestCount", list.Count);
			instance.Info((ELogModule)301, (ELogAuthor)5, "自动清理可删除资源-剔除受保护回顾任务", (ReadOnlySpan<(string, object)>)buffer);
		}
		ResourceManagerController.Instance.DeleteUnneededResource(list);
		if (!isAutoClear)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SubPackageDownLoad_Clear_Tips");
		}
		ReportSubPackageClearSpaceFinishLogEvent(isAutoClear);
	}

	[AsyncStateMachine(typeof(_003CIsNotUseCellData_003Ed__13))]
	private UniTask<bool> IsNotUseCellData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CIsNotUseCellData_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CIsNotUseCellData_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnNetworkTypeChange(byte newType)
	{
		int downLoadingId = SubPackageDownLoadModel.Instance.DownLoadingSubPackageId;
		if (PlayerInfoModel.Instance.GetId().GetValueOrDefault() <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("newType", newType);
			buffer[1] = ("downLoadingId", downLoadingId);
			buffer[2] = ("AgreeUseCell", AgreeUseCell);
			instance.Info((ELogModule)301, (ELogAuthor)5, "OnNetworkTypeChange,playerId未设置", (ReadOnlySpan<(string, object)>)buffer);
			if (newType == 3 && downLoadingId != 0 && AgreeUseCell != true)
			{
				StopSubPackageDownLoading(downLoadingId);
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SubPackageDownloadCellNetworkConfirm);
				confirmBoxDataNew.FunctionMap.Add(1, () =>
				{
					AppUtil.QuitGame("DownloadSubPackageNotAllowedInCellNetwork");
				});
				confirmBoxDataNew.FunctionMap.Add(2, () =>
				{
					//IL_001e: Unknown result type (might be due to invalid IL or missing references)
					AgreeUseCell = true;
					UniTaskExtensions.Forget(RestartSubPackageDownLoading(downLoadingId));
				});
				ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
			}
			else if ((newType == 0 || newType == 1 || newType == 2) && downLoadingId != 0)
			{
				StopSubPackageDownLoading(downLoadingId);
				ShowDownloadSubPackageNetFailedConfirm(downLoadingId);
			}
			return;
		}
		bool player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.SubDownLoadAgreeUseCellData, defaultValue: false);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("newType", newType);
		buffer2[1] = ("downLoadingId", downLoadingId);
		buffer2[2] = ("isAgreeUseCell", player);
		instance2.Info((ELogModule)301, (ELogAuthor)5, "OnNetworkTypeChange", (ReadOnlySpan<(string, object)>)buffer2);
		if (newType != 4 && downLoadingId != 0 && !player)
		{
			StopSubPackageDownLoading(downLoadingId);
			ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.SubPackageDownloadCellNetworkConfirm);
			confirmBoxDataNew2.FunctionMap.Add(1, () =>
			{
				ConfirmBoxController.Instance.CloseConfirmBoxView();
			});
			confirmBoxDataNew2.FunctionMap.Add(2, () =>
			{
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadAgreeUseCellData, value: true);
				EventSystem.Instance.Emit(EEventName.OnRefreshSubPackUseCellData);
				UniTaskExtensions.Forget(RestartSubPackageDownLoading(downLoadingId));
			});
			ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew2);
		}
	}

	public void ShowDownloadSubPackageNetFailedConfirm(int downLoadingId)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.LoginResDownLoadFailedConfirm);
		confirmBoxDataNew.FunctionMap.Add(1, () =>
		{
			AppUtil.QuitGame("DownloadSubPackageNetFailed");
		});
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between Unknown and I4
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Invalid comparison between Unknown and I4
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			ENetworkType val = (ENetworkType)SubPackageDownLoadModel.Instance.NetworkListener.GetNetworkType();
			if ((int)val == 0 || (int)val == 1 || (int)val == 2)
			{
				ShowDownloadSubPackageNetFailedConfirm(downLoadingId);
			}
			else
			{
				UniTaskExtensions.Forget(RestartSubPackageDownLoading(downLoadingId));
			}
		});
		ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
	}

	public void AutoDownLoadKeySubPackage()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(PrioritySubPackageDownLoading(new List<int> { 1 }));
		if (PlayerInfoModel.Instance.GetId().GetValueOrDefault() > 0 && !LocalStorage.GetPlayer(ELocalStoragePlayerKey.SubDownLoadAgreeUseCellData, defaultValue: false) && SubPackageDownLoadModel.Instance.NetworkListener.GetNetworkType() == 3)
		{
			SubPackageDownLoadModel.Instance.SetSubPackageDownLoadItemStateMap(1, ESubPackageDownLoadState.Pause);
			EventSystem.Instance.Emit(EEventName.OnRefreshSubPackageDownLoadByPriority);
		}
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)28372, (Action<IMessage, CallbackStatus>)SceneBlockSplitHumanChangleNotify);
		Net.Instance.Register((ENotifyMessageId)18425, (Action<IMessage, CallbackStatus>)SceneBlockSplitHumanFullNotify);
		Net.Instance.Register((ENotifyMessageId)18158, (Action<IMessage, CallbackStatus>)SceneBlockSplitHumanSwitchStateNotify);
		Net.Instance.Register((ENotifyMessageId)24204, (Action<IMessage, CallbackStatus>)SceneBlockSplitPopWindowNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28372);
		Net.Instance.UnRegister((ENotifyMessageId)18425);
		Net.Instance.UnRegister((ENotifyMessageId)18158);
		Net.Instance.UnRegister((ENotifyMessageId)24204);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.EnterAreaNotify, (Delegate)new Action<int>(EnterAreaNotify));
		EventSystem.Instance.Add(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)WorldDoneAndCloseLoading);
		EventSystem.Instance.Add(EEventName.BackLoginView, (Action)OnBackLoginView);
		SubPackageDownLoadModel.Instance.NetworkListener.NetworkChangeDelegate.Add((Action<byte>)OnNetworkTypeChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.EnterAreaNotify, (Delegate)new Action<int>(EnterAreaNotify));
		EventSystem.Instance.Remove(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)WorldDoneAndCloseLoading);
		EventSystem.Instance.Remove(EEventName.BackLoginView, (Action)OnBackLoginView);
		((FMulticastScriptDelegate)SubPackageDownLoadModel.Instance.NetworkListener.NetworkChangeDelegate).Clear();
	}

	private void SceneBlockSplitHumanChangleNotify(IMessage? msg, CallbackStatus? status)
	{
	}

	private void SceneBlockSplitHumanFullNotify(IMessage? msg, CallbackStatus? status)
	{
	}

	private void SceneBlockSplitHumanSwitchStateNotify(IMessage? msg, CallbackStatus? status)
	{
	}

	private void SceneBlockSplitPopWindowNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SceneBlockSplitPopWindowNotify val = (SceneBlockSplitPopWindowNotify)msg;
		int blockId = val.BlockId;
		if (ResourceManagerController.Instance.IsNeedReOpenMap(blockId))
		{
			SubPackageDownLoadModel.Instance.OpenBlockNeedReLoginConfirm();
			return;
		}
		SubPackageDownLoadModel.Instance.OpenSubPackageDownLoadConfirm("SubPackageDownLoad_CommonLock_Confirm", new List<int> { val.BlockId });
	}

	public void SceneBlockChangePush(List<int> downloadBlockIdList, List<int>? deleteBlockIdList = null)
	{
		SceneBlockChangePush val = SceneBlockChangePush.Create();
		val.DownloadBlockId.AddRange((IEnumerable<int>)downloadBlockIdList);
		if (deleteBlockIdList != null)
		{
			val.DeleteBlockId.AddRange((IEnumerable<int>)deleteBlockIdList);
		}
		Net.Instance.Send((EPushMessageId)18483, (IMessage)(object)val);
	}

	public void SceneBlockSplitClientLoginPush(List<int> downloadBlockIdList)
	{
		SceneBlockSplitClientLoginPush val = SceneBlockSplitClientLoginPush.Create();
		val.DownloadBlockId.AddRange((IEnumerable<int>)downloadBlockIdList);
		Net.Instance.Send((EPushMessageId)24812, (IMessage)(object)val);
	}

	public void DownLoadFinish()
	{
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		int downLoadingSubPackageId = SubPackageDownLoadModel.Instance.DownLoadingSubPackageId;
		if (downLoadingSubPackageId == 0)
		{
			return;
		}
		foreach (ResourceDiffUpdater item in SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemUpdater(downLoadingSubPackageId) ?? new List<ResourceDiffUpdater>())
		{
			if (!item.IsCompleteDownloaded())
			{
				return;
			}
		}
		Log.Instance.Info((ELogModule)301, (ELogAuthor)5, "DownLoadFinish", new ReadOnlySpan<(string, object)>(("id", (object)downLoadingSubPackageId)));
		if (downLoadingSubPackageId == 1 && GameModeModel.Instance.WorldDone)
		{
			SubPackageDownLoadModel.Instance.UpdaterDownLoadSize();
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SubPackageDownloadListFinishConfirm);
			confirmBoxDataNew.FunctionMap.Add(1, () =>
			{
				ConfirmBoxController.Instance.CloseConfirmBoxView();
			});
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				if (UiManager.Instance.IsViewOpen(EUiViewName.SubPackageDownLoadView))
				{
					UiManager.Instance.CloseView(EUiViewName.SubPackageDownLoadView);
				}
				CustomPromise? loginPrepareResCheckPromise = ResourceManagerController.Instance.LoginPrepareResCheckPromise;
				if (loginPrepareResCheckPromise != null)
				{
					loginPrepareResCheckPromise.SetResult();
				}
			});
			ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
		}
		SubPackageDownLoadModel.Instance.SetSubPackageDownLoadItemStateMap(downLoadingSubPackageId, ESubPackageDownLoadState.Finish);
		List<int> list = new List<int>();
		foreach (int subPackageDownLoad in SubPackageDownLoadModel.Instance.SubPackageDownLoadList)
		{
			if (subPackageDownLoad != downLoadingSubPackageId)
			{
				list.Add(subPackageDownLoad);
			}
		}
		SubPackageDownLoadModel.Instance.SubPackageDownLoadList = list;
		if (!SubPackageDefine.IsDynamicRecallId(downLoadingSubPackageId))
		{
			DownLoadSubPackage value = SubPackageConfig.Instance.GetDownLoadSubPackageById(downLoadingSubPackageId).Value;
			if (value.Type == 4)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("SubPackageDownLoad_Gender_Tips");
			}
			else
			{
				bool flag = false;
				if (value.Type == 2)
				{
					List<int> list2 = new List<int>();
					int[] array = value.Area();
					foreach (int num2 in array)
					{
						if (ResourceManagerController.Instance.IsNeedReOpenMap(num2))
						{
							flag = true;
						}
						else
						{
							list2.Add(num2);
						}
					}
					SceneBlockChangePush(list2);
				}
				if (GameModeModel.Instance.WorldDone)
				{
					string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null);
					if (!flag)
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("SubPackageDownLoad_Finish_Tips", localTextNew);
					}
					else
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("SubPackageDownLoad_Finish_Restart_Tips", localTextNew);
					}
				}
			}
		}
		else
		{
			Nullable config = ConfigRecallConfigByRecallId.GetConfig(SubPackageDefine.RecallIdFromDynamic(downLoadingSubPackageId), true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				RecallConfig valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.QuestName;
			}
			if (obj == null)
			{
				obj = "";
			}
			string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew((string)obj, (string)null);
			ScrollingTipsController.Instance.ShowTipsByTextId("SubPackageDownLoad_Finish_Tips", localTextNew2);
		}
		ResourceManagerController.Instance.UpdateServerQuestState();
		SubPackageDownLoadModel.Instance.DownLoadingSubPackageId = 0;
		DownLoadPackage();
		EventSystem.Instance.Emit(EEventName.OnRefreshSubPackageDownLoadByPriority);
		SaveLocalDownLoadList();
	}

	private void EnterAreaNotify(int areaId)
	{
		if (ConfirmBoxController.Instance.CheckIsConfirmBoxOpen())
		{
			return;
		}
		int blockBelongToSubPackage = SubPackageDownLoadModel.Instance.GetBlockBelongToSubPackage(areaId);
		if (SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(blockBelongToSubPackage) == ESubPackageDownLoadState.DownLoading)
		{
			if (!((double?)NextCanShowTipsTime > TimeUtil.Instance.GetServerTimeStamp()))
			{
				NextCanShowTipsTime = (float)TimeUtil.Instance.GetServerTimeStamp() + ENTER_AREA_CD;
				ScrollingTipsController.Instance.ShowTipsByTextId("SubPackageDownLoad_Downloading");
			}
			return;
		}
		if (!CheckBlockHaveDownLoad(areaId))
		{
			SubPackageDownLoadModel.Instance.OpenSubPackageDownLoadConfirm("SubPackageDownLoad_CommonLock_Confirm", new List<int> { areaId }, null, ENTER_AREA_CD);
		}
		if (ResourceManagerController.Instance.IsNeedReOpenMap(areaId))
		{
			SubPackageDownLoadModel.Instance.OpenBlockNeedReLoginConfirm();
		}
	}

	private void OnRoleChangeEnd()
	{
		if (ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			ResourceManagerController.Instance.UpdateServerQuestState();
		}
	}

	private void WorldDoneAndCloseLoading()
	{
		DeleteUnneededResourceOnInit();
		if (!ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			return;
		}
		if (HotFixManager.HandleAutoClear)
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadClearOnLogin, value: true);
			HotFixManager.HandleAutoClear = false;
		}
		RestorePauseIdFromStorage();
		List<int> player = LocalStorage.GetPlayer<List<int>>(ELocalStoragePlayerKey.SubDownLoadLastDownLoadList);
		if (player == null || player.Count <= 0)
		{
			EventSystem.Instance.Emit(EEventName.OnRefreshSubPackageDownLoadByPriority);
			return;
		}
		RestoreStaticDownLoadList(player);
		if (SubPackageDownLoadModel.Instance.PauseSubPackageId == 0)
		{
			DownLoadPackage();
		}
		EventSystem.Instance.Emit(EEventName.OnRefreshSubPackageDownLoadByPriority);
		SaveLocalDownLoadList();
	}

	public void RestoreStaticDownLoadList(List<int> list)
	{
		foreach (int item in list)
		{
			if (!SubPackageDefine.IsDynamicRecallId(item) && SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(item) != ESubPackageDownLoadState.Finish && item != SubPackageDownLoadModel.Instance.DownLoadingSubPackageId && item != SubPackageDownLoadModel.Instance.PauseSubPackageId && !SubPackageDownLoadModel.Instance.SubPackageDownLoadList.Contains(item))
			{
				SubPackageDownLoadModel.Instance.SubPackageDownLoadList.Add(item);
				SubPackageDownLoadModel.Instance.SetSubPackageDownLoadItemStateMap(item, ESubPackageDownLoadState.Waiting);
			}
		}
	}

	private void OnBackLoginView()
	{
		if (!ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			return;
		}
		int downLoadingSubPackageId = SubPackageDownLoadModel.Instance.DownLoadingSubPackageId;
		if (downLoadingSubPackageId == 0)
		{
			return;
		}
		Log.Instance.Info((ELogModule)301, (ELogAuthor)5, "返回登录,停止下载中条目并按下载中落盘", new ReadOnlySpan<(string, object)>(("id", (object)downLoadingSubPackageId)));
		if (downLoadingSubPackageId != 1)
		{
			SaveLocalDownLoadList();
		}
		foreach (ResourceDiffUpdater item in SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemUpdater(downLoadingSubPackageId) ?? new List<ResourceDiffUpdater>())
		{
			item.Stop();
		}
	}

	public bool CheckBlockHaveDownLoad(int blockId)
	{
		if (!ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			return true;
		}
		int blockBelongToSubPackage = SubPackageDownLoadModel.Instance.GetBlockBelongToSubPackage(blockId);
		return SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemStateById(blockBelongToSubPackage) == ESubPackageDownLoadState.Finish;
	}

	public void SaveLocalDownLoadList()
	{
		if (PlayerInfoModel.Instance.GetId().GetValueOrDefault() <= 0)
		{
			Log.Instance.Info((ELogModule)301, (ELogAuthor)5, "SaveLocalDownLoadList,尚未登录直接返回", default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (int subPackageDownLoad in SubPackageDownLoadModel.Instance.SubPackageDownLoadList)
		{
			if (!SubPackageDefine.IsDynamicRecallId(subPackageDownLoad))
			{
				list.Add(subPackageDownLoad);
			}
			else
			{
				list2.Add(subPackageDownLoad);
			}
		}
		int downLoadingSubPackageId = SubPackageDownLoadModel.Instance.DownLoadingSubPackageId;
		if (downLoadingSubPackageId != 0)
		{
			if (SubPackageDefine.IsDynamicRecallId(downLoadingSubPackageId))
			{
				list2.Insert(0, downLoadingSubPackageId);
			}
			else
			{
				list.Insert(0, downLoadingSubPackageId);
			}
		}
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadLastDownLoadList, list);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadLastDynamicDownLoadList, list2);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadLastDownLoadingId, (downLoadingSubPackageId != 1) ? downLoadingSubPackageId : 0);
		int pauseSubPackageId = SubPackageDownLoadModel.Instance.PauseSubPackageId;
		if (pauseSubPackageId != 0 && pauseSubPackageId != 1)
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadLastPauseId, pauseSubPackageId);
		}
		else
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadLastPauseId, 0);
		}
	}

	public void ClearLocalDownLoadList()
	{
		if (PlayerInfoModel.Instance.GetId().GetValueOrDefault() <= 0)
		{
			Log.Instance.Info((ELogModule)301, (ELogAuthor)5, "ClearLocalDownLoadList,尚未登录直接返回", default(ReadOnlySpan<(string, object)>));
			return;
		}
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadLastDownLoadList, new List<int>());
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadLastPauseId, 0);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadLastDynamicDownLoadList, new List<int>());
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.SubDownLoadLastDownLoadingId, 0);
	}

	public void RestorePauseIdFromStorage()
	{
		int player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.SubDownLoadLastPauseId, 0);
		if (player != 0 && player != 1 && !SubPackageDefine.IsDynamicRecallId(player))
		{
			SubPackageDownLoadModel.Instance.RestorePauseItemState(player);
		}
	}

	public void ReportSubPackageKeySubPackageLogEvent(int time, int state)
	{
		SubPackageKeySubPackageLogEvent subPackageKeySubPackageLogEvent = new SubPackageKeySubPackageLogEvent();
		subPackageKeySubPackageLogEvent.i_download_time = time;
		subPackageKeySubPackageLogEvent.i_download_status = state;
		subPackageKeySubPackageLogEvent.o_phantoms = SubPackageDownLoadModel.Instance.KeyIncludeSubPackageList;
		LogReportController.Instance.LogReport(subPackageKeySubPackageLogEvent);
	}

	public void ReportSubPackageDownLoadLogEvent(int subPackageId, int state, ResourceDiffUpdater update)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		SubPackageDownLoadLogEvent subPackageDownLoadLogEvent = new SubPackageDownLoadLogEvent();
		subPackageDownLoadLogEvent.s_suit_name = update.Name;
		subPackageDownLoadLogEvent.b_if_storage_alert = SubPackageDownLoadModel.Instance.HaveTipsOutOfSpaceList.Contains(subPackageId);
		subPackageDownLoadLogEvent.i_peak_speed = (int)((double)update.ViewInfo.DownloadSpeedMax / 1048576.0);
		subPackageDownLoadLogEvent.i_download_time = 0;
		subPackageDownLoadLogEvent.i_download_status = state;
		Nullable val = (SubPackageDefine.IsDynamicRecallId(subPackageId) ? ((Nullable)null) : SubPackageConfig.Instance.GetDownLoadSubPackageById(subPackageId));
		int i_resource_type;
		if (!val.HasValue)
		{
			i_resource_type = 0;
		}
		else
		{
			DownLoadSubPackage value = val.Value;
			i_resource_type = value.Type;
		}
		subPackageDownLoadLogEvent.i_resource_type = i_resource_type;
		subPackageDownLoadLogEvent.i_resource_size = (int)((double)update.ViewInfo.TotalSize / 1048576.0);
		subPackageDownLoadLogEvent.i_state = ((!GameModeModel.Instance.WorldDone) ? 1 : 2);
		subPackageDownLoadLogEvent.i_role_id = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? 1 : 2);
		LogReportController.Instance.LogReport(subPackageDownLoadLogEvent);
	}

	public void ReportSubPackageOutOfSpaceLogEvent(int subPackageId, long requiredSpace, long remainingSpace)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		SubPackageOutOfSpaceLogEvent subPackageOutOfSpaceLogEvent = new SubPackageOutOfSpaceLogEvent();
		subPackageOutOfSpaceLogEvent.s_suit_name = subPackageId.ToString();
		subPackageOutOfSpaceLogEvent.b_if_storage_alert = SubPackageDownLoadModel.Instance.HaveTipsOutOfSpaceList.Contains(subPackageId);
		Nullable val = (SubPackageDefine.IsDynamicRecallId(subPackageId) ? ((Nullable)null) : SubPackageConfig.Instance.GetDownLoadSubPackageById(subPackageId));
		int i_resource_type;
		if (!val.HasValue)
		{
			i_resource_type = 0;
		}
		else
		{
			DownLoadSubPackage value = val.Value;
			i_resource_type = value.Type;
		}
		subPackageOutOfSpaceLogEvent.i_resource_type = i_resource_type;
		subPackageOutOfSpaceLogEvent.i_required_space = (int)((double)requiredSpace / 1048576.0);
		subPackageOutOfSpaceLogEvent.i_remaining_space = (int)((double)remainingSpace / 1048576.0);
		subPackageOutOfSpaceLogEvent.i_role_id = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? 1 : 2);
		LogReportController.Instance.LogReport(subPackageOutOfSpaceLogEvent);
	}

	public void ReportRecallDownLoadDialogLogEvent(int recallId, long needSize)
	{
		RecallDownLoadTraceId = new Random().Next(0, 1000000);
		RecallDownLoadDialogLogEvent recallDownLoadDialogLogEvent = new RecallDownLoadDialogLogEvent();
		recallDownLoadDialogLogEvent.i_recall_id = recallId;
		recallDownLoadDialogLogEvent.b_if_storage_alert = SubPackageDownLoadModel.Instance.HaveTipsOutOfSpaceList.Contains(SubPackageDefine.GetDynamicRecallId(recallId));
		recallDownLoadDialogLogEvent.i_required_space = (int)((double)needSize / 1048576.0);
		recallDownLoadDialogLogEvent.i_remaining_space = (int)((double)VideoResUpdate.Instance.GetFreeSpace() / 1048576.0);
		recallDownLoadDialogLogEvent.s_trace_id = RecallDownLoadTraceId.ToString();
		LogReportController.Instance.LogReport(recallDownLoadDialogLogEvent);
	}

	public void ReportSubPackageClearSpaceLogEvent()
	{
		SubPackageClearSpaceLogEvent subPackageClearSpaceLogEvent = new SubPackageClearSpaceLogEvent();
		bool player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.SubDownLoadClearOnLogin, defaultValue: false);
		subPackageClearSpaceLogEvent.b_if_storage_alert = player;
		subPackageClearSpaceLogEvent.i_required_space = (int)((double)SubPackageDownLoadModel.Instance.GetSubPackageCanClearSpace() / 1048576.0);
		LogReportController.Instance.LogReport(subPackageClearSpaceLogEvent);
	}

	public void ReportSubPackageClearSpaceFinishLogEvent(bool isAuto)
	{
		SubPackageClearSpaceFinishLogEvent subPackageClearSpaceFinishLogEvent = new SubPackageClearSpaceFinishLogEvent();
		subPackageClearSpaceFinishLogEvent.b_if_storage_alert = isAuto;
		subPackageClearSpaceFinishLogEvent.i_required_space = (int)((double)SubPackageDownLoadModel.Instance.GetSubPackageCanClearSpace() / 1048576.0);
		subPackageClearSpaceFinishLogEvent.i_remaining_space = (int)((double)VideoResUpdate.Instance.GetFreeSpace() / 1048576.0);
		LogReportController.Instance.LogReport(subPackageClearSpaceFinishLogEvent);
	}

	public void ReportInitialMobileResCleanUpViewLogEvent(int canCleanSpace, int type)
	{
		InitialMobileResCleanUpViewLogEvent initialMobileResCleanUpViewLogEvent = new InitialMobileResCleanUpViewLogEvent();
		initialMobileResCleanUpViewLogEvent.i_remaining_space = canCleanSpace;
		initialMobileResCleanUpViewLogEvent.i_type = type;
		initialMobileResCleanUpViewLogEvent.s_trace_id = MobileResCleanUpTraceId.ToString();
		initialMobileResCleanUpViewLogEvent.unique_id = LoginModel.Instance.GetLoginUid();
		initialMobileResCleanUpViewLogEvent.player_id = PlayerInfoModel.Instance.GetId()?.ToString() ?? "";
		LogReportController.Instance.LogReport(initialMobileResCleanUpViewLogEvent);
	}

	public void ReportMobileResCleanUpLogEvent(int selectSpace, List<MobileResCleanUpLogEventContentData> content, int type)
	{
		MobileResCleanUpLogEvent mobileResCleanUpLogEvent = new MobileResCleanUpLogEvent();
		mobileResCleanUpLogEvent.i_required_space = selectSpace;
		mobileResCleanUpLogEvent.o_content = content;
		mobileResCleanUpLogEvent.i_type = type;
		mobileResCleanUpLogEvent.s_trace_id = MobileResCleanUpTraceId.ToString();
		mobileResCleanUpLogEvent.unique_id = LoginModel.Instance.GetLoginUid();
		mobileResCleanUpLogEvent.player_id = PlayerInfoModel.Instance.GetId()?.ToString() ?? "";
		LogReportController.Instance.LogReport(mobileResCleanUpLogEvent);
	}

	public void ReportMobileResCleanUpFinishLogEvent()
	{
		MobileResCleanUpFinishLogEvent mobileResCleanUpFinishLogEvent = new MobileResCleanUpFinishLogEvent();
		mobileResCleanUpFinishLogEvent.s_trace_id = MobileResCleanUpTraceId.ToString();
		mobileResCleanUpFinishLogEvent.unique_id = LoginModel.Instance.GetLoginUid();
		mobileResCleanUpFinishLogEvent.player_id = PlayerInfoModel.Instance.GetId()?.ToString() ?? "";
		LogReportController.Instance.LogReport(mobileResCleanUpFinishLogEvent);
	}

	public void ClearSubPackage(List<int> sceneIdList, bool clearVideo)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Invalid comparison between Unknown and I4
		HashSet<int> recallClearedCandidates = SubPackageDownLoadModel.Instance.SnapshotRecallIdsWithLocalVideoData();
		int num = (int)(clearVideo ? SubPackageDownLoadModel.Instance.GetCanCleanVideoSpace() : 0);
		foreach (int sceneId in sceneIdList)
		{
			num += (int)SubPackageDownLoadModel.Instance.GetSubPackageHaveDownLoadSpace(sceneId);
		}
		List<MobileResCleanUpLogEventContentData> list = new List<MobileResCleanUpLogEventContentData>();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (int sceneId2 in sceneIdList)
		{
			CancelSubPackageDownLoading(sceneId2);
			DownLoadSubPackage value = SubPackageConfig.Instance.GetDownLoadSubPackageById(sceneId2).Value;
			foreach (int item in value.AreaIter())
			{
				string blockPackName = ResourceDiffUpdaterManager.Instance.BlockModule.GetBlockPackName(item);
				if (blockPackName != null)
				{
					hashSet.Add(blockPackName);
					MobileResCleanUpLogEventContentData mobileResCleanUpLogEventContentData = new MobileResCleanUpLogEventContentData();
					mobileResCleanUpLogEventContentData.Type = 1;
					mobileResCleanUpLogEventContentData.Id = item;
					list.Add(mobileResCleanUpLogEventContentData);
				}
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("sceneIdList", sceneIdList);
		buffer[1] = ("packNameSet", hashSet);
		instance.Info((ELogModule)301, (ELogAuthor)5, "ClearSubPackage", (ReadOnlySpan<(string, object)>)buffer);
		((BaseResourceModule)ResourceDiffUpdaterManager.Instance.BlockModule).Delete((IReadOnlyList<string>)new List<string>(hashSet));
		if (clearVideo)
		{
			List<int> finishQuestList = QuestNewModel.Instance.GetFinishQuestList();
			HashSet<int> unusedVideos = ResourceDiffUpdaterManager.Instance.VideoModule.GetUnusedVideos(new HashSet<int>(finishQuestList));
			foreach (int item2 in unusedVideos)
			{
				MobileResCleanUpLogEventContentData mobileResCleanUpLogEventContentData2 = new MobileResCleanUpLogEventContentData();
				mobileResCleanUpLogEventContentData2.Type = 2;
				mobileResCleanUpLogEventContentData2.Id = item2;
				list.Add(mobileResCleanUpLogEventContentData2);
			}
			List<int> recallDynamicIdsByVideoIds = SubPackageDownLoadModel.Instance.GetRecallDynamicIdsByVideoIds(unusedVideos);
			List<ResourceDiffUpdater> list2 = new List<ResourceDiffUpdater>();
			if (recallDynamicIdsByVideoIds.Count > 0)
			{
				Log.Instance.Info((ELogModule)301, (ELogAuthor)5, "清理视频前取消回顾视频动态条目下载", new ReadOnlySpan<(string, object)>(("dynamicIdList", (object)string.Join(",", recallDynamicIdsByVideoIds))));
				foreach (int item3 in recallDynamicIdsByVideoIds)
				{
					foreach (ResourceDiffUpdater item4 in SubPackageDownLoadModel.Instance.GetSubPackageDownLoadItemUpdater(item3) ?? new List<ResourceDiffUpdater>())
					{
						if ((int)item4.UpdateStatus == 1)
						{
							list2.Add(item4);
						}
					}
					CancelSubPackageDownLoading(item3);
				}
			}
			if (list2.Count > 0)
			{
				ReportMobileResCleanUpLogEvent(num, list, 2);
				ReportMobileResCleanUpFinishLogEvent();
				DeleteVideosAfterUpdatersStopped(list2, unusedVideos, recallClearedCandidates);
				return;
			}
			ResourceDiffUpdaterManager.Instance.VideoModule.DeleteByVideoIds(unusedVideos);
		}
		ReportMobileResCleanUpLogEvent(num, list, 2);
		ReportMobileResCleanUpFinishLogEvent();
		RefreshAfterClearVideo(recallClearedCandidates);
	}

	private void DeleteVideosAfterUpdatersStopped(List<ResourceDiffUpdater> stoppingUpdaterList, HashSet<int> videoIdList, HashSet<int> recallClearedCandidates)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		int pendingCount = stoppingUpdaterList.Count;
		bool isDone = false;
		TimerHandle timeoutHandle = null;
		foreach (ResourceDiffUpdater stoppingUpdater in stoppingUpdaterList)
		{
			stoppingUpdater.AddOnDownloadFinish((Action<EResDownloadStatus>)((EResDownloadStatus _) =>
			{
				pendingCount--;
				if (pendingCount <= 0)
				{
					DoDelete(isTimeout: false);
				}
			}));
		}
		timeoutHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			DoDelete(isTimeout: true);
		}), 3000f, (Stat)null, (string)null, true, 1f);
		void DoDelete(bool isTimeout)
		{
			if (!isDone)
			{
				isDone = true;
				if (timeoutHandle != null)
				{
					TimerSystem.Instance.Remove(timeoutHandle);
					timeoutHandle = null;
				}
				Log.Instance.Info((ELogModule)301, (ELogAuthor)5, "回顾视频下载器已停止，开始删除视频", new ReadOnlySpan<(string, object)>(("isTimeout", (object)isTimeout)));
				ResourceDiffUpdaterManager.Instance.VideoModule.DeleteByVideoIds(videoIdList);
				RefreshAfterClearVideo(recallClearedCandidates);
			}
		}
	}

	private void RefreshAfterClearVideo(HashSet<int> recallClearedCandidates)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		SubPackageDownLoadModel instance = SubPackageDownLoadModel.Instance;
		if (instance != null)
		{
			UniTaskExtensions.Forget(instance.RefreshRecallDynamicItemsByStorage(recallClearedCandidates));
		}
		EventSystem.Instance.Emit(EEventName.OnRefreshSubPackClearData);
	}

	public static SubPackageController GetOrCreateInstance()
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
		_Instance = new SubPackageController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SubPackageController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
