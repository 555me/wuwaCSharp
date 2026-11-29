using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Launcher;
using CSharpScript.Launcher.NetworkDetection;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.NetworkDetection;

public class NetworkDetectionItem : GridProxyAbstract<INetworkDetectionItemData>
{
	private enum EComponents
	{
		TxtName,
		ErrorIcon,
		CorrectIcon,
		ProceedIcon,
		PnlError,
		TxtError
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CProceed_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public NetworkDetectionItem _003C_003E4__this;

		private INetworkDetectionEntry _003CentryData_003E5__2;

		private long _003CstartMs_003E5__3;

		private Awaiter<INetworkDetectionResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Expected Obj, but got Unknown
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Expected I4, but got Unknown
			int num = _003C_003E1__state;
			NetworkDetectionItem networkDetectionItem = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<INetworkDetectionResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e7;
				}
				if (!networkDetectionItem.NetworkDetectionItemData.Proceed)
				{
					networkDetectionItem.NetworkDetectionItemData.Proceed = true;
					((UUIItem)networkDetectionItem.GetSprite(3)).SetUIActive(true);
					networkDetectionItem.LevelSequencePlayer.PlayLevelSequenceByName("Load_Loop");
					_003CentryData_003E5__2 = networkDetectionItem.NetworkDetectionItemData.EntryData;
					_003CstartMs_003E5__3 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
					val = LauncherNetworkDetectionController.Instance.StartDetection(_003CentryData_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<INetworkDetectionResult>, _003CProceed_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00e7;
				}
				result = false;
				goto end_IL_000e;
				IL_00e7:
				INetworkDetectionResult result2 = val.GetResult();
				long num2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
				if (networkDetectionItem.NetworkDetectionItemData != null)
				{
					networkDetectionItem.NetworkDetectionItemData.Proceed = false;
				}
				if (!networkDetectionItem.IsShowOrShowing)
				{
					result = false;
				}
				else
				{
					networkDetectionItem.LevelSequencePlayer.StopSequenceByKey("Load_Loop");
					networkDetectionItem.NetworkDetectionItemData.Result = result2;
					if (networkDetectionItem.NetworkDetectionItemData?.Result != null)
					{
						LauncherNetworkDetectionProgressLog val2 = new LauncherNetworkDetectionProgressLog();
						val2.i_cost_time = (int)(num2 - _003CstartMs_003E5__3);
						val2.i_type = _003CentryData_003E5__2.Type + 1;
						val2.i_result_id = networkDetectionItem.NetworkDetectionItemData.Result.Code.GetValueOrDefault();
						LauncherNetworkDetectionController.Instance.ReportDetectionLog((LauncherNetworkDetectionBaseLog)(object)val2);
					}
					networkDetectionItem.UpdateView();
					result = true;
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

	private INetworkDetectionItemData? NetworkDetectionItemData;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public override void Refresh(INetworkDetectionItemData data, bool isSelected, int gridIndex)
	{
		NetworkDetectionItemData = data;
		UpdateView();
	}

	private void UpdateView()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		INetworkDetectionEntry entryData = NetworkDetectionItemData.EntryData;
		INetworkDetectionResult result = NetworkDetectionItemData.Result;
		GetText(0).ShowTextNew(entryData.NameLocalKey);
		((UUIItem)GetSprite(1)).SetUIActive(result != null && !result.Success);
		((UUIItem)GetSprite(2)).SetUIActive(result?.Success ?? false);
		((UUIItem)GetSprite(3)).SetUIActive(NetworkDetectionItemData.Proceed);
		bool flag = result != null && !result.Success && (result?.Code.HasValue ?? false);
		if (flag)
		{
			string genericErrorCodeTips = LauncherNetworkDetectionModel.GetGenericErrorCodeTips(entryData.Type, result.Code.Value, result);
			GetText(5).SetText(genericErrorCodeTips, true);
			NetworkDetectionItemData.ErrorCodeText = genericErrorCodeTips;
		}
		GetItem(4).SetUIActive(flag);
	}

	protected override void OnBeforeDestroy()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)NetworkDetectionItemData.EntryData.Type == 4)
		{
			if (LauncherNetworkDetectionController.Instance.GetGateWayUdpCheckState())
			{
				UKuroNetworkDetection.AbortGatewayUdpReachable();
			}
			else
			{
				UKuroNetworkDetection.DetectionFinish(NetworkDetectionItemData.Result?.Success ?? false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CProceed_003Ed__8))]
	public UniTask<bool> Proceed()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CProceed_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProceed_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override object GetKey(INetworkDetectionItemData data, int displayIndex)
	{
		return displayIndex;
	}
}
