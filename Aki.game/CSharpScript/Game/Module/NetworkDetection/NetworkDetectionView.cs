using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.LogUpload;
using CSharpScript.Launcher.NetworkDetection;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.NetworkDetection;

public class NetworkDetectionView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		PnlServer,
		TxtServer,
		BtnFunctionD,
		ScrollView,
		NetInfoItem,
		BtnLeft,
		BtnRight,
		NetInfoContent,
		TexTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkDetectionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NetworkDetectionView networkDetectionView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_010e;
					}
					networkDetectionView.NetworkDetectionUploadLogTips = new NetworkDetectionTips();
					val2 = networkDetectionView.NetworkDetectionUploadLogTips.CreateByResourceIdAsync("UiItem_ErrSubmit", networkDetectionView.RootItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				networkDetectionView.NetworkDetectionUploadLogTips.SetTextureIconActive(active: true);
				networkDetectionView.NetworkDetectionTips = new NetworkDetectionTips();
				val2 = networkDetectionView.NetworkDetectionTips.CreateByResourceIdAsync("UiItem_ErrSubmit", networkDetectionView.RootItem);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_010e;
				IL_010e:
				val.GetResult();
				networkDetectionView.NetworkDetectionTips.SetTextureIconActive(active: false);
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
	private struct _003CProceedDetection_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkDetectionView _003C_003E4__this;

		private long _003CstartMs_003E5__2;

		private List<NetworkDetectionItem>.Enumerator _003C_003E7__wrap2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected Obj, but got Unknown
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Expected Obj, but got Unknown
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Expected I4, but got Unknown
			int num = _003C_003E1__state;
			NetworkDetectionView networkDetectionView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					networkDetectionView.DetectionViewState = (EDetectionViewState)1;
					networkDetectionView.UpdateButtonState();
					LauncherNetworkDetectionController.Instance.ReportDetectionLog(new LauncherNetworkDetectionBaseLog());
					_003CstartMs_003E5__2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
					_003C_003E7__wrap2 = networkDetectionView.ContentLayoutItemList.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_00d6;
					}
					Awaiter<bool> val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ce;
					IL_00ce:
					val.GetResult();
					goto IL_00d6;
					IL_00d6:
					if (!_003C_003E7__wrap2.MoveNext())
					{
						goto end_IL_0053;
					}
					NetworkDetectionItem current = _003C_003E7__wrap2.Current;
					if (networkDetectionView.IsShowOrShowing)
					{
						val = current.Proceed().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProceedDetection_003Ed__28>(ref val, ref this);
							return;
						}
						goto IL_00ce;
					}
					goto end_IL_000e;
					end_IL_0053:;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap2 = default;
				long num2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
				if (networkDetectionView.IsShowOrShowing)
				{
					networkDetectionView.DetectionViewState = (EDetectionViewState)2;
					networkDetectionView.UpdateButtonState();
					int num3 = -1;
					IEnumerator<INetworkDetectionItemData> enumerator = networkDetectionView.ContentLayout.GetDatas().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							INetworkDetectionItemData current2 = enumerator.Current;
							INetworkDetectionResult? result = current2.Result;
							if (result != null && !result.Success)
							{
								num3 = (int)current2.EntryData.Type;
								break;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					LauncherNetworkDetectionResultLog val2 = new LauncherNetworkDetectionResultLog();
					INetworkDetectionPingResult pingResultCacheForLog = LauncherNetworkDetectionController.Instance.PingResultCacheForLog;
					val2.f_avg_ping = (pingResultCacheForLog?.Result?.Avg).GetValueOrDefault();
					val2.i_cost_time = (int)(num2 - _003CstartMs_003E5__2);
					val2.i_pocket_lossrt = (int)((pingResultCacheForLog?.Result?.Loss).GetValueOrDefault() * 100f);
					val2.i_result_id = ((num3 < 0) ? 1 : 2);
					val2.i_type = num3 + 1;
					val2.s_trace_id = networkDetectionView.TraceId;
					LauncherNetworkDetectionController.Instance.ReportDetectionLog((LauncherNetworkDetectionBaseLog)(object)val2);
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

	private GenericLayout<NetworkDetectionItem, INetworkDetectionItemData>? ContentLayout;

	private readonly List<NetworkDetectionItem> ContentLayoutItemList = new List<NetworkDetectionItem>();

	private NetworkDetectionLogUploadHandle? NetworkDetectionLogUploadHandle;

	private EDetectionViewState DetectionViewState;

	private ButtonItem? RightButtonItem;

	private NetworkDetectionTips? NetworkDetectionUploadLogTips;

	private NetworkDetectionTips? NetworkDetectionTips;

	private string DetectionTraceText = "";

	private string TraceId = "";

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnSelectServerBtnClick));
		num++;
		span2[num] = (5, new Action(OnLeftBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		ChildPopView?.PopItem.OverrideBackBtnCallBack(OnLeftBtnClick);
		ChildPopView?.PopItem.SetMaskResponsibleState(state: false);
		RightButtonItem = new ButtonItem(GetItem(6));
		RightButtonItem.SetFunction(OnRightBtnClick);
		ContentLayout = new GenericLayout<NetworkDetectionItem, INetworkDetectionItemData>((UUILayoutBase)(object)GetVerticalLayout(7), InitContentLayoutItem);
		List<INetworkDetectionItemData> networkDetectionLayoutItemData = GetNetworkDetectionLayoutItemData();
		ContentLayout.RefreshByData(networkDetectionLayoutItemData);
		NetworkDetectionLogUploadHandle = new NetworkDetectionLogUploadHandle();
		NetworkDetectionLogUploadHandle.LogUploadFinishCallBack = OnLogUploadFinish;
	}

	protected override void OnBeforeShow()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		DetectionViewState = (EDetectionViewState)0;
		CheckAndInitServerSelection();
		UpdateSelectServer();
		EventSystem.Instance.Add(EEventName.OnConfirmNetworkDetectionItem, (Action)OnConfirmSelectServer);
	}

	protected override void OnAfterHide()
	{
		EventSystem.Instance.Remove(EEventName.OnConfirmNetworkDetectionItem, (Action)OnConfirmSelectServer);
	}

	private void CheckAndInitServerSelection()
	{
		bool flag = LauncherNetworkDetectionController.Instance.IsGlobalPlayer();
		bool flag2 = flag;
		GetItem(0).SetUIActive(flag2);
		RightButtonItem.SetEnableClick(!flag2);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("isGlobalPlayer", flag);
		buffer[1] = ("needSelectServer", flag2);
		instance.Info((ELogModule)57, (ELogAuthor)64, "网络检测->Login阶段初始化", (ReadOnlySpan<(string, object)>)buffer);
		if (!flag2)
		{
			List<ILoginServersData> loginServersByClientRegion = LoginServerModel.Instance.GetLoginServersByClientRegion();
			if (loginServersByClientRegion != null && loginServersByClientRegion.Count > 0)
			{
				NetworkDetectionModel.Instance.CurrentSelectServerData = loginServersByClientRegion[0];
				OnConfirmSelectServer();
			}
			else
			{
				Log.Instance.Error((ELogModule)57, (ELogAuthor)64, "网络检测->初始化服务器数据失败，服务器列表为空", new ReadOnlySpan<(string, object)>(("serverList", (object)loginServersByClientRegion)));
			}
		}
	}

	private NetworkDetectionItem InitContentLayoutItem()
	{
		NetworkDetectionItem networkDetectionItem = new NetworkDetectionItem();
		ContentLayoutItemList.Add(networkDetectionItem);
		return networkDetectionItem;
	}

	protected override void OnBeforeHide()
	{
		NetworkDetectionModel.Instance.ResetInterruptDetectionCheckTime();
	}

	protected override void OnBeforeDestroy()
	{
		NetworkDetectionUploadLogTips?.Destroy();
		NetworkDetectionTips?.Destroy();
		RightButtonItem.Destroy();
		if (ContentLayout != null)
		{
			ContentLayout.ClearChildren();
			ContentLayout = null;
		}
		NetworkDetectionLogUploadHandle.InterruptUploadLog();
		LauncherNetworkDetectionController.Instance.ForceStopDomainDetect();
	}

	public List<INetworkDetectionItemData> GetNetworkDetectionLayoutItemData()
	{
		List<INetworkDetectionItemData> list = new List<INetworkDetectionItemData>();
		foreach (INetworkDetectionEntry detectionData in LauncherNetworkDetectionModel.GetDetectionDataList())
		{
			NetworkDetectionItemData item = new NetworkDetectionItemData
			{
				EntryData = detectionData,
				Proceed = false
			};
			list.Add(item);
		}
		return list;
	}

	private void OnSelectServerBtnClick()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if ((int)DetectionViewState == 1 || (int)DetectionViewState == 3)
		{
			NetworkDetectionTips.ShowTip("NetworkDetection_Ing");
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.NetworkDetectionSelectServerView);
		}
	}

	private void UpdateSelectServer()
	{
		ILoginServersData currentSelectServerData = NetworkDetectionModel.Instance.CurrentSelectServerData;
		if (currentSelectServerData == null)
		{
			GetText(1).SetText("", true);
		}
		else
		{
			GetText(1).SetText(currentSelectServerData.name, true);
		}
		UpdateButtonState();
	}

	private void OnConfirmSelectServer()
	{
		ILoginServersData currentSelectServerData = NetworkDetectionModel.Instance.CurrentSelectServerData;
		if (currentSelectServerData != null)
		{
			if (LauncherNetworkDetectionController.Instance.SetDetectionConfig(currentSelectServerData))
			{
				UpdateSelectServer();
				return;
			}
			NetworkDetectionModel.Instance.CurrentSelectServerData = null;
			NetworkDetectionTips.ShowTip("NetworkDetection_Error");
		}
	}

	private void UpdateButtonState()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected I4, but got Unknown
		ILoginServersData currentSelectServerData = NetworkDetectionModel.Instance.CurrentSelectServerData;
		RightButtonItem.SetEnableClick(currentSelectServerData != null && (int)DetectionViewState != 1);
		EDetectionViewState detectionViewState = DetectionViewState;
		switch ((int)detectionViewState)
		{
		case 0:
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "NetworkDetection_Start_Tips");
			RightButtonItem.SetLocalTextNew("NetworkDetection_Start");
			break;
		case 1:
			GetText(8).SetText("", true);
			RightButtonItem.SetLocalTextNew("NetworkDetection_Ing");
			break;
		case 2:
		{
			string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("NetworkDetection_Trace_Id");
			string text = (TraceId = LauncherNetworkDetectionModel.GenerateTraceCode());
			DetectionTraceText = multiTextByKey + " " + text;
			GetText(8).SetText(DetectionTraceText, true);
			Log.Instance.Info((ELogModule)57, (ELogAuthor)64, "网络检测->开始检测", new ReadOnlySpan<(string, object)>(("检测编码:(traceId)", (object)text)));
			RightButtonItem.SetLocalTextNew("NetworkDetection_Submit");
			break;
		}
		default:
			RightButtonItem.SetLocalTextNew("NetworkDetection_Start");
			break;
		}
	}

	private void OnLeftBtnClick()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (((int)DetectionViewState == 1 || (int)DetectionViewState == 3) && NetworkDetectionModel.Instance.NeedInterruptDetectionDoubleCheckTips())
		{
			NetworkDetectionTips.ShowTip("NetworkDetection_tips");
			NetworkDetectionModel.Instance.ConfirmInterruptDetection();
		}
		else
		{
			CloseMe();
		}
	}

	private void OnRightBtnClick(int _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		EDetectionViewState detectionViewState = DetectionViewState;
		switch ((int)detectionViewState)
		{
		case 0:
			UniTaskExtensions.Forget(ProceedDetection());
			break;
		case 1:
			break;
		case 2:
		{
			IReadOnlyList<INetworkDetectionItemData> datas = ContentLayout.GetDatas();
			string finalErrorCodeString = NetworkDetectionModel.Instance.GetFinalErrorCodeString(datas);
			ULGUIBPLibrary.ClipBoardCopy(DetectionTraceText + "\n" + finalErrorCodeString);
			NetworkDetectionUploadLogTips.Show();
			NetworkDetectionUploadLogTips.SetTipsLocalText("NetworkDetection_Submiting");
			NetworkDetectionLogUploadHandle.UploadLog();
			DetectionViewState = (EDetectionViewState)3;
			break;
		}
		}
	}

	private void OnLogUploadFinish()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		DetectionViewState = (EDetectionViewState)4;
		KuroSdkController.Instance.OpenCustomerService(EKuroSdkOpenCustomerServerType.Login);
		NetworkDetectionUploadLogTips.Hide();
		CloseMe();
	}

	[AsyncStateMachine(typeof(_003CProceedDetection_003Ed__28))]
	private UniTask ProceedDetection()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CProceedDetection_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProceedDetection_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
