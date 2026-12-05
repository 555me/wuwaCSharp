using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.WorldMap;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

public class TeleportAssistant : ControllerAssistantBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestTeleportData_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TeleportDataRequest val = TeleportDataRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)18464, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTeleportData_003Ed__16>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TeleportDataResponse val3 = (TeleportDataResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, 24608);
					}
					else
					{
						int[] array = new int[val3.Ids.Count];
						val3.Ids.CopyTo(array, 0);
						MapModel.Instance.UnlockTeleports(array, clearCache: true);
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

	private const string GM_UNLOCK_ALL_TELEPORT = "activateteleport 0";

	private Nullable CurrentSequenceConfig;

	private string CurFlowListName = "";

	private int CurFlowId;

	private bool IsGmUnlockAll;

	private bool IsInPlot;

	protected override void OnDestroy()
	{
		CurrentSequenceConfig = null;
		CurFlowListName = "";
		CurFlowId = 0;
		IsGmUnlockAll = false;
		IsInPlot = false;
	}

	public override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)25294, (Action<IMessage, CallbackStatus>)OnTeleportUpdateNotify);
	}

	public override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25294);
	}

	public override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotNetworkEnd));
		EventSystem.Instance.Add(EEventName.OnExecuteServerGm, (Delegate)new Action<string>(OnExecuteServerGm));
	}

	public override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotNetworkEnd));
		EventSystem.Instance.Remove(EEventName.OnExecuteServerGm, (Delegate)new Action<string>(OnExecuteServerGm));
	}

	private void OnTeleportUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<int> ids = ((TeleportUpdateNotify)msg).Ids;
		int[] array = new int[ids.Count];
		ids.CopyTo(array, 0);
		MapModel.Instance.UnlockTeleports(array);
		if (!GameModeModel.Instance.IsMulti || PlayerInfoModel.Instance.GetId() == CreatureModel.Instance.GetWorldOwner())
		{
			PlaySequenceOnUnlockNewTeleport(array);
		}
	}

	private void PlaySequenceOnUnlockNewTeleport(int[] teleportIds)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (IsGmUnlockAll || IsInPlot || teleportIds.Length == 0)
		{
			return;
		}
		Nullable teleportConfigById = MapConfig.Instance.GetTeleportConfigById(teleportIds[0]);
		if (!teleportConfigById.HasValue)
		{
			return;
		}
		Teleporter value = teleportConfigById.Value;
		if (!string.IsNullOrEmpty(value.Plot))
		{
			value = teleportConfigById.Value;
			string[] array = value.Plot.Split(',');
			if (array.Length > 2)
			{
				CurFlowListName = array[0];
				CurFlowId = int.Parse(array[1]);
				int stateId = int.Parse(array[2]);
				CurrentSequenceConfig = teleportConfigById;
				IsInPlot = true;
				FlowController.Instance.StartFlow(CurFlowListName, CurFlowId, stateId, null, 0L);
			}
		}
	}

	private void OnWorldMapViewOpened()
	{
		LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "BlackScreenFadeOnPlotToWorldMap", () =>
		{
			EventSystem.Instance.Emit(EEventName.BlackScreenFadeOnPlotToWorldMap);
		}, 1f);
	}

	private void OnPlotNetworkEnd(PlotResultInfo plotResult)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (!(plotResult.FlowListName != CurFlowListName) && plotResult.FlowId == CurFlowId)
		{
			IsInPlot = false;
			Teleporter value = CurrentSequenceConfig.Value;
			switch ((ETeleportType)value.Type)
			{
			case ETeleportType.BigTeleport:
				ScrollingTipsController.Instance.ShowTipsById("TeleporterUnlockBig");
				break;
			default:
				ScrollingTipsController.Instance.ShowTipsById("TeleporterUnlock");
				break;
			}
			WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams
			{
				MarkType = EMarkType.None,
				MarkId = 0
			};
			value = CurrentSequenceConfig.Value;
			worldMapViewOpenParams.OpenFogId = value.FogId;
			WorldMapViewOpenParams data = worldMapViewOpenParams;
			value = CurrentSequenceConfig.Value;
			if (value.ShowWorldMap)
			{
				EventSystem.Instance.Once(EEventName.WorldMapViewOpened, OnWorldMapViewOpened);
				WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
			}
			else
			{
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "TeleportAssistant_PlotEnd", () =>
				{
				}, 1f);
			}
			CurFlowListName = "";
			CurFlowId = 0;
			CurrentSequenceConfig = null;
		}
	}

	private void OnExecuteServerGm(string gm)
	{
		if (!(gm.ToLower() != "activateteleport 0"))
		{
			IsGmUnlockAll = true;
		}
	}

	[AsyncStateMachine(typeof(_003CRequestTeleportData_003Ed__16))]
	public UniTask RequestTeleportData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTeleportData_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTeleportData_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
