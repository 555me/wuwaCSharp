using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.LogUpload;
using CSharpScript.Launcher.NetworkDetection;
using CSharpScript.Launcher.PlayerInput;
using CSharpScript.Launcher.Ui.HotFix.NetWorkDetection.SelectServer;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix.NetWorkDetection;

public class HotFixNetworkDetectionView : LaunchComponentsAction
{
	private static class EComponents
	{
		public const int BtnMask = 0;

		public const int BtnBack = 1;

		public const int TxtTitle = 2;

		public const int PnlServer = 3;

		public const int TxtServer = 4;

		public const int BtnFunctionD = 5;

		public const int ScrollView = 6;

		public const int NetInfoItem = 7;

		public const int BtnLeft = 8;

		public const int BtnRight = 9;

		public const int NetInfoContent = 10;

		public const int TextTips = 11;

		public const int SelServerPop = 101;

		public const int UploadLogTips = 102;

		public const int Tips = 103;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixNetworkDetectionView _003C_003E4__this;

		public UObject worldContext;

		private Awaiter<HotFixNetworkDetectSelectView> _003C_003Eu__1;

		private Awaiter<HotFixNetworkDetectionTips> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixNetworkDetectionView hotFixNetworkDetectionView = _003C_003E4__this;
			try
			{
				Awaiter<HotFixNetworkDetectSelectView> val2;
				Awaiter<HotFixNetworkDetectionTips> val;
				HotFixNetworkDetectionTips result;
				switch (num)
				{
				default:
					val2 = hotFixNetworkDetectionView.AttachElementAsyncFromPath<HotFixNetworkDetectSelectView>(101, "/Game/Aki/UI/Module/HotFix/Prefab/UiView_ServerSelection.UiView_ServerSelection").GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotFixNetworkDetectSelectView>, _003CLoadAsync_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_007e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007e;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0108;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0108:
					result = val.GetResult();
					hotFixNetworkDetectionView.HotFixNetworkDetectionUploadLogTips = result;
					hotFixNetworkDetectionView.HotFixNetworkDetectionUploadLogTips.SetActive(visibility: false);
					hotFixNetworkDetectionView.HotFixNetworkDetectionUploadLogTips.InitTickManager(worldContext, "HotFixNetworkDetectionUploadLogTips");
					val = hotFixNetworkDetectionView.AttachElementAsyncFromPath<HotFixNetworkDetectionTips>(103, "/Game/Aki/UI/Module/HotFix/Prefab/UiItem_ErrSubmit.UiItem_ErrSubmit").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotFixNetworkDetectionTips>, _003CLoadAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
					IL_007e:
					val2.GetResult();
					hotFixNetworkDetectionView.SetServerSelectItemActive(value: false);
					hotFixNetworkDetectionView.GetElement<HotFixNetworkDetectSelectView>(101).OnSelectServerCallBack = hotFixNetworkDetectionView.OnSelectServerCallBack;
					val = hotFixNetworkDetectionView.AttachElementAsyncFromPath<HotFixNetworkDetectionTips>(102, "/Game/Aki/UI/Module/HotFix/Prefab/UiItem_ErrSubmit.UiItem_ErrSubmit").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotFixNetworkDetectionTips>, _003CLoadAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0108;
				}
				result = val.GetResult();
				hotFixNetworkDetectionView.HotFixNetworkDetectionTips = result;
				hotFixNetworkDetectionView.HotFixNetworkDetectionTips.SetActive(visibility: false);
				hotFixNetworkDetectionView.HotFixNetworkDetectionTips.InitTickManager(worldContext, "HotFixNetworkDetectionTips");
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
	private struct _003CProceedDetection_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixNetworkDetectionView _003C_003E4__this;

		private long _003CstartMs_003E5__2;

		private int _003Ci_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixNetworkDetectionView hotFixNetworkDetectionView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					hotFixNetworkDetectionView.DetectionViewState = EDetectionViewState.Detecting;
					hotFixNetworkDetectionView.UpdateButtonState();
					LauncherNetworkDetectionController.Instance.ReportDetectionLog(new LauncherNetworkDetectionBaseLog());
					_003CstartMs_003E5__2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
					_003Ci_003E5__3 = 0;
					goto IL_00e5;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00cc;
				IL_00cc:
				val.GetResult();
				_003Ci_003E5__3++;
				goto IL_00e5;
				IL_00e5:
				if (_003Ci_003E5__3 < hotFixNetworkDetectionView.DetectionLayoutItemList.Count)
				{
					HotFixNetworkDetectionEntryItem hotFixNetworkDetectionEntryItem = hotFixNetworkDetectionView.DetectionLayoutItemList[_003Ci_003E5__3];
					if (!hotFixNetworkDetectionView.IsClear)
					{
						UniTask val2 = hotFixNetworkDetectionEntryItem.Proceed();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProceedDetection_003Ed__26>(ref val, ref this);
							return;
						}
						goto IL_00cc;
					}
				}
				else
				{
					long num2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
					if (!hotFixNetworkDetectionView.IsClear)
					{
						hotFixNetworkDetectionView.DetectionViewState = EDetectionViewState.DetectComplete;
						hotFixNetworkDetectionView.UpdateButtonState();
						int num3 = -1;
						IReadOnlyList<IHotFixNetworkDetectionLayoutItemData> dataList = hotFixNetworkDetectionView.DetectionLayout.GetDataList();
						for (int i = 0; i < dataList.Count; i++)
						{
							IHotFixNetworkDetectionLayoutItemData hotFixNetworkDetectionLayoutItemData = dataList[i];
							INetworkDetectionResult? result = hotFixNetworkDetectionLayoutItemData.Result;
							if (result != null && !result.Success)
							{
								num3 = (int)hotFixNetworkDetectionLayoutItemData.EntryData.Type;
								break;
							}
						}
						LauncherNetworkDetectionResultLog launcherNetworkDetectionResultLog = new LauncherNetworkDetectionResultLog();
						INetworkDetectionPingResult pingResultCacheForLog = LauncherNetworkDetectionController.Instance.PingResultCacheForLog;
						launcherNetworkDetectionResultLog.f_avg_ping = (pingResultCacheForLog?.Result?.Avg).GetValueOrDefault();
						launcherNetworkDetectionResultLog.i_cost_time = (int)(num2 - _003CstartMs_003E5__2);
						launcherNetworkDetectionResultLog.i_pocket_lossrt = (int)((pingResultCacheForLog?.Result?.Loss).GetValueOrDefault() * 100f);
						launcherNetworkDetectionResultLog.i_result_id = ((num3 < 0) ? 1 : 2);
						launcherNetworkDetectionResultLog.i_type = num3 + 1;
						launcherNetworkDetectionResultLog.s_trace_id = hotFixNetworkDetectionView.TraceId;
						LauncherNetworkDetectionController.Instance.ReportDetectionLog(launcherNetworkDetectionResultLog);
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

	private HotFixLayout<HotFixNetworkDetectionEntryItem, IHotFixNetworkDetectionLayoutItemData> DetectionLayout;

	private readonly List<HotFixNetworkDetectionEntryItem> DetectionLayoutItemList = new List<HotFixNetworkDetectionEntryItem>();

	private NetworkDetectionLogUploadHandle? NetworkDetectionLogUploadHandle;

	private EDetectionViewState DetectionViewState;

	private HotFixButtonItem? RightButtonItem;

	private string DetectionTraceText = "";

	private string TraceId = "";

	private HotFixNetworkDetectionTips? HotFixNetworkDetectionUploadLogTips;

	private HotFixNetworkDetectionTips? HotFixNetworkDetectionTips;

	[AsyncStateMachine(typeof(_003CLoadAsync_003Ed__10))]
	public UniTask LoadAsync(UObject worldContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.worldContext = worldContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		GetButton(1).OnClickCallBack.Bind((Action)OnBackBtnClick);
		GetButton(5).OnClickCallBack.Bind((Action)OnSelectServerBtnClick);
		HotFixManager.SetLocalText(GetText(2), "NetworkDetection_Title");
		RightButtonItem = AttachElement<HotFixButtonItem>(9);
		RightButtonItem.BindClickCallback(OnRightBtnClick);
		HotFixButtonItem? hotFixButtonItem = AttachElement<HotFixButtonItem>(8);
		hotFixButtonItem.SetLocalText("NetworkDetection_Cancel");
		hotFixButtonItem.BindClickCallback(OnLeftBtnClick);
		UUILayoutBase layout = GetLayout(10);
		AActor owner = ((UActorComponent)GetItem(7)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		DetectionLayout = new HotFixLayout<HotFixNetworkDetectionEntryItem, IHotFixNetworkDetectionLayoutItemData>(layout, CreateDetectionLayoutEntryItem, gridActor);
		HotPatchInputManager.Instance.RegisterInputAxis("手柄右摇杆垂直方向", InputAxis);
	}

	private HotFixNetworkDetectionEntryItem CreateDetectionLayoutEntryItem()
	{
		HotFixNetworkDetectionEntryItem hotFixNetworkDetectionEntryItem = new HotFixNetworkDetectionEntryItem();
		DetectionLayoutItemList.Add(hotFixNetworkDetectionEntryItem);
		return hotFixNetworkDetectionEntryItem;
	}

	protected override void OnShow()
	{
		DetectionViewState = EDetectionViewState.Idle;
		List<IHotFixNetworkDetectionLayoutItemData> networkDetectionLayoutItemData = HotFixNetworkDetectionModel.Instance.GetNetworkDetectionLayoutItemData();
		DetectionLayout.RefreshByData(networkDetectionLayoutItemData);
		NetworkDetectionLogUploadHandle = new NetworkDetectionLogUploadHandle();
		NetworkDetectionLogUploadHandle.LogUploadFinishCallBack = OnLogUploadFinish;
		CheckAndInitServerSelection();
		UpdateSelectServer();
	}

	protected override void OnHide()
	{
		HotFixNetworkDetectionModel.Instance.ResetInterruptDetectionCheckTime();
	}

	protected override void OnBeforeDestroy()
	{
		NetworkDetectionLogUploadHandle?.InterruptUploadLog();
		HotPatchInputManager.Instance.UnRegisterInputAxis("手柄右摇杆垂直方向", InputAxis);
	}

	private void CheckAndInitServerSelection()
	{
		bool flag = LauncherNetworkDetectionController.Instance.IsGlobalPlayer();
		bool flag2 = flag;
		GetItem(3).SetUIActive(flag2);
		RightButtonItem.SetEnableClick(!flag2);
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("isGlobalPlayer", flag);
		buffer[1] = ("needSelectServer", flag2);
		instance.Info("网络检测->Launcher阶段初始化", buffer);
		if (!flag2)
		{
			List<ILoginServersData> loginServersByClientRegion = HotFixNetworkDetectionModel.Instance.GetLoginServersByClientRegion();
			if (loginServersByClientRegion != null && loginServersByClientRegion.Count > 0)
			{
				HotFixNetworkDetectionModel.Instance.CurrentSelectServerData = loginServersByClientRegion[0];
			}
			else
			{
				LauncherLog.Instance.Error("网络检测->初始化服务器数据失败，服务器列表为空", ("serverList", (object)loginServersByClientRegion));
			}
		}
	}

	protected void OnBackBtnClick()
	{
		if (DetectionViewState == EDetectionViewState.Detecting)
		{
			HotFixNetworkDetectionTips.ShowTip("NetworkDetection_Ing");
		}
		else
		{
			CloseMe();
		}
	}

	private void SetServerSelectItemActive(bool value)
	{
		GetElement<HotFixNetworkDetectSelectView>(101).SetActive(value);
	}

	private void SetUploadLogTipsItemActive(bool value)
	{
		GetElement<HotFixNetworkDetectionTips>(102).SetActive(value);
	}

	private void OnSelectServerBtnClick()
	{
		if (DetectionViewState == EDetectionViewState.Detecting || DetectionViewState == EDetectionViewState.Uploading)
		{
			HotFixNetworkDetectionTips.ShowTip("NetworkDetection_Ing");
		}
		else
		{
			SetServerSelectItemActive(value: true);
		}
	}

	private void UpdateSelectServer()
	{
		ILoginServersData currentSelectServerData = HotFixNetworkDetectionModel.Instance.CurrentSelectServerData;
		if (currentSelectServerData == null)
		{
			GetText(4).SetText("", true);
		}
		else
		{
			GetText(4).SetText(currentSelectServerData.name, true);
			LauncherNetworkDetectionController.Instance.SetDetectionConfig(currentSelectServerData);
		}
		UpdateButtonState();
	}

	private void UpdateButtonState()
	{
		ILoginServersData currentSelectServerData = HotFixNetworkDetectionModel.Instance.CurrentSelectServerData;
		((UUISelectableComponent)GetButton(9)).SetSelfInteractive(currentSelectServerData != null && DetectionViewState != EDetectionViewState.Detecting);
		switch (DetectionViewState)
		{
		case EDetectionViewState.Idle:
			HotFixManager.SetLocalText(GetText(11), "NetworkDetection_Start_Tips");
			RightButtonItem.SetLocalText("NetworkDetection_Start");
			break;
		case EDetectionViewState.Detecting:
			GetText(11).SetText("", true);
			RightButtonItem.SetLocalText("NetworkDetection_Ing");
			break;
		case EDetectionViewState.DetectComplete:
		{
			string hotPatchText = LauncherConfigLib.Instance.GetHotPatchText("NetworkDetection_Trace_Id");
			string text = (TraceId = LauncherNetworkDetectionModel.GenerateTraceCode());
			DetectionTraceText = hotPatchText + " " + text;
			GetText(11).SetText(DetectionTraceText, true);
			LauncherLog.Instance.Info("网络检测->检测完成", ("检测编码:(traceId)", (object)text));
			RightButtonItem.SetLocalText("NetworkDetection_Hotfix_Submit");
			break;
		}
		default:
			RightButtonItem.SetLocalText("NetworkDetection_Start");
			break;
		}
	}

	protected void OnLeftBtnClick()
	{
		if (DetectionViewState == EDetectionViewState.Detecting)
		{
			HotFixNetworkDetectionTips.ShowTip("NetworkDetection_Ing");
		}
		else
		{
			CloseMe();
		}
	}

	private void CloseMe()
	{
		SetActive(visibility: false);
		SetUploadLogTipsItemActive(value: false);
		HotFixNetworkDetectionTips.SetActive(visibility: false);
		NetworkDetectionLogUploadHandle.InterruptUploadLog();
		LauncherNetworkDetectionController.Instance.ForceStopDomainDetect();
	}

	private void OnRightBtnClick()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		switch (DetectionViewState)
		{
		case EDetectionViewState.Idle:
			UniTaskExtensions.Forget(ProceedDetection());
			break;
		case EDetectionViewState.Detecting:
			break;
		case EDetectionViewState.DetectComplete:
		{
			IReadOnlyList<IHotFixNetworkDetectionLayoutItemData> dataList = DetectionLayout.GetDataList();
			string finalErrorCodeString = HotFixNetworkDetectionModel.Instance.GetFinalErrorCodeString(dataList);
			ULGUIBPLibrary.ClipBoardCopy(DetectionTraceText + "\n" + finalErrorCodeString);
			HotFixNetworkDetectionTips.SetTipsLocalText("NetworkDetection_Submiting");
			SetUploadLogTipsItemActive(value: true);
			NetworkDetectionLogUploadHandle.UploadLog();
			DetectionViewState = EDetectionViewState.Uploading;
			break;
		}
		}
	}

	[AsyncStateMachine(typeof(_003CProceedDetection_003Ed__26))]
	private UniTask ProceedDetection()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CProceedDetection_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProceedDetection_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnLogUploadFinish()
	{
		DetectionViewState = EDetectionViewState.UpLoadComplete;
		SetUploadLogTipsItemActive(value: false);
		LauncherLog.Instance.Debug("网络检测->上传日志完成，热更阶段不打开客服界面", default(ReadOnlySpan<(string, object)>));
		CloseMe();
	}

	private void OnSelectServerCallBack()
	{
		ILoginServersData currentUiSelectSeverData = HotFixNetworkDetectionModel.Instance.CurrentUiSelectSeverData;
		if (currentUiSelectSeverData != null)
		{
			if (LauncherNetworkDetectionController.Instance.SetDetectionConfig(currentUiSelectSeverData))
			{
				HotFixNetworkDetectionModel.Instance.CurrentSelectServerData = currentUiSelectSeverData;
				UpdateSelectServer();
			}
			else
			{
				HotFixNetworkDetectionModel.Instance.CurrentSelectServerData = null;
				HotFixNetworkDetectionTips.ShowTip("NetworkDetection_Error");
			}
		}
	}

	private void InputAxis(float value, string axisName)
	{
		if (value != 0f && "手柄右摇杆垂直方向" == axisName)
		{
			((UUIScrollViewComponent)GetUiScrollViewWithScrollBar(6)).SetVelocity(value * 800f);
		}
	}
}
