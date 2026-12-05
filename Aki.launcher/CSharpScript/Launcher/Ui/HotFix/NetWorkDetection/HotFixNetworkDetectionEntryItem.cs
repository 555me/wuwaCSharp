using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.NetworkDetection;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix.NetWorkDetection;

public class HotFixNetworkDetectionEntryItem : LaunchComponentsAction, IHotFixLayoutItem
{
	private static class EComponents
	{
		public const int TxtName = 0;

		public const int ErrorIcon = 1;

		public const int CorrectIcon = 2;

		public const int ProceedIcon = 3;

		public const int PnlError = 4;

		public const int TxtError = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CProceed_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixNetworkDetectionEntryItem _003C_003E4__this;

		private INetworkDetectionEntry _003CentryData_003E5__2;

		private long _003CstartMs_003E5__3;

		private IHotFixNetworkDetectionLayoutItemData _003C_003E7__wrap3;

		private Awaiter<INetworkDetectionResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixNetworkDetectionEntryItem hotFixNetworkDetectionEntryItem = _003C_003E4__this;
			try
			{
				Awaiter<INetworkDetectionResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e6;
				}
				if (!hotFixNetworkDetectionEntryItem.Data.Proceed)
				{
					hotFixNetworkDetectionEntryItem.Data.Proceed = true;
					((UUIItem)hotFixNetworkDetectionEntryItem.GetTexture(3)).SetUIActive(true);
					hotFixNetworkDetectionEntryItem.SequencePlayer.PlaySequence("Load_Loop");
					_003CentryData_003E5__2 = hotFixNetworkDetectionEntryItem.Data.EntryData;
					_003CstartMs_003E5__3 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
					_003C_003E7__wrap3 = hotFixNetworkDetectionEntryItem.Data;
					val = LauncherNetworkDetectionController.Instance.StartDetection(_003CentryData_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<INetworkDetectionResult>, _003CProceed_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00e6;
				}
				goto end_IL_000e;
				IL_00e6:
				INetworkDetectionResult result = val.GetResult();
				_003C_003E7__wrap3.Result = result;
				_003C_003E7__wrap3 = null;
				long num2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
				if (hotFixNetworkDetectionEntryItem.Data != null)
				{
					hotFixNetworkDetectionEntryItem.Data.Proceed = false;
				}
				if (!hotFixNetworkDetectionEntryItem.IsClear)
				{
					hotFixNetworkDetectionEntryItem.SequencePlayer.StopSequence("Load_Loop");
					if (hotFixNetworkDetectionEntryItem.Data?.Result != null)
					{
						LauncherNetworkDetectionProgressLog logData = new LauncherNetworkDetectionProgressLog
						{
							i_cost_time = (int)(num2 - _003CstartMs_003E5__3),
							i_type = (int)(_003CentryData_003E5__2.Type + 1),
							i_result_id = hotFixNetworkDetectionEntryItem.Data.Result.Code.GetValueOrDefault()
						};
						LauncherNetworkDetectionController.Instance.ReportDetectionLog(logData);
					}
					hotFixNetworkDetectionEntryItem.UpdateView();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CentryData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CentryData_003E5__2 = null;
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

	public THotFixLayoutItemClickCallBack? ItemClickCallBack;

	private IHotFixNetworkDetectionLayoutItemData? Data;

	public void SetRootActor(AActor actor)
	{
		SetRootActorLaunchComponentsAction(actor);
	}

	protected override void OnShow()
	{
		UpdateView();
	}

	private void UpdateView()
	{
		INetworkDetectionEntry entryData = Data.EntryData;
		INetworkDetectionResult result = Data.Result;
		HotFixManager.SetLocalText(GetText(0), entryData.NameLocalKey);
		((UUIItem)GetTexture(1)).SetUIActive(result != null && !(result?.Success ?? false));
		((UUIItem)GetTexture(2)).SetUIActive(result != null && (result?.Success ?? false));
		((UUIItem)GetTexture(3)).SetUIActive(Data.Proceed);
		bool flag = result != null && !result.Success && (result?.Code.HasValue ?? false);
		if (flag)
		{
			string genericErrorCodeTips = LauncherNetworkDetectionModel.GetGenericErrorCodeTips(entryData.Type, result.Code.Value, result);
			GetText(5).SetText(genericErrorCodeTips, true);
			Data.ErrorCodeText = genericErrorCodeTips;
		}
		GetItem(4).SetUIActive(flag);
	}

	public void Refresh(IHotFixLayoutData data)
	{
		Data = (IHotFixNetworkDetectionLayoutItemData)data;
	}

	protected override void OnBeforeDestroy()
	{
		if (Data.EntryData.Type == ENetworkDetectionType.UdpPort)
		{
			if (LauncherNetworkDetectionController.Instance.GetGateWayUdpCheckState())
			{
				UKuroNetworkDetection.AbortGatewayUdpReachable();
			}
			else
			{
				UKuroNetworkDetection.DetectionFinish(Data.Result?.Success ?? false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CProceed_003Ed__8))]
	public UniTask Proceed()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CProceed_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProceed_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
