using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.ResManager;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Teleport;

public class TeleportMisc
{
	public static void SendTeleportTransferRequest(int markConfigId)
	{
		if (!ShowTeleportConfirmBox(() =>
		{
			SendTeleportTransferRequestPurely(markConfigId, () =>
			{
				InstanceDungeonModel.Instance.ClearInstanceDungeonInfo();
			});
		}))
		{
			SendTeleportTransferRequestPurely(markConfigId);
		}
	}

	private static void SendTeleportTransferRequestPurely(int markConfigId, Action? onSuccess = null)
	{
		LoadingModel.Instance.TargetTeleportId = markConfigId;
		Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送: 发送传送点传送请求", new ReadOnlySpan<(string, object)>(("teleportId", (object)markConfigId)));
		TeleportTransferRequest val = TeleportTransferRequest.Create();
		val.Id = markConfigId;
		Net.Instance.Call((ERequestMessageId)24606, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Invalid comparison between Unknown and I4
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			TeleportTransferResponse val2 = (TeleportTransferResponse)msg;
			if (GlobalData.World != null && (int)val2.ErrorCode != 300196)
			{
				if ((int)val2.ErrorCode != 0)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("teleportId", markConfigId);
					buffer[1] = ("errorCode", val2.ErrorCode);
					instance.Error((ELogModule)201, (ELogAuthor)80, "传送: 传送点传送请求失败", (ReadOnlySpan<(string, object)>)buffer);
					if ((int)val2.ErrorCode != 2900027)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)29947);
					}
				}
				else
				{
					onSuccess?.Invoke();
				}
			}
		}), 0);
	}

	public static bool ShowTeleportConfirmBox(Action? confirmCallBack = null)
	{
		if (confirmCallBack == null)
		{
			confirmCallBack = () =>
			{
			};
		}
		int? currentDungeonTelExitConfirmId = InstanceDungeonModel.Instance.GetCurrentDungeonTelExitConfirmId();
		if (currentDungeonTelExitConfirmId.HasValue && currentDungeonTelExitConfirmId > 0)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)currentDungeonTelExitConfirmId.Value);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				confirmCallBack();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return true;
		}
		return false;
	}

	public static void SendTeleportTransferRequestByEntityId(int instEntityTeleportId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		InstEntityTeleporter config = MapConfig.Instance.GetInstEntityTeleportConfigById(instEntityTeleportId).Value;
		Log.Instance.Info((ELogModule)201, (ELogAuthor)80, "传送: 发送实体传送请求", new ReadOnlySpan<(string, object)>(("instEntityTeleportId", (object)instEntityTeleportId)));
		InstEntityTeleportRequest val = InstEntityTeleportRequest.Create();
		val.InstId = config.InstId;
		val.EntityConfigId = config.EntityConfigId;
		Net.Instance.Call((ERequestMessageId)20901, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			InstEntityTeleportResponse val2 = (InstEntityTeleportResponse)msg;
			if (GlobalData.World != null && (int)val2.ErrorCode != 300196 && (int)val2.ErrorCode != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("instEntityTeleportId", instEntityTeleportId);
				buffer[1] = ("instId", config.InstId);
				buffer[2] = ("entityConfigId", config.EntityConfigId);
				buffer[3] = ("errorCode", val2.ErrorCode);
				instance.Error((ELogModule)201, (ELogAuthor)80, "传送: 实体传送请求失败", (ReadOnlySpan<(string, object)>)buffer);
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)25123);
			}
		}), 0);
	}

	public static bool BackToGameIfTargetPositionInvalid(Vector position, string reason)
	{
		int mapId = GameModeModel.Instance.MapId;
		var (flag, flag2) = ResourceManagerController.Instance.IsBlockResourceDownloaded(mapId, position);
		if (flag && !flag2)
		{
			return false;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SubPackageTeleportToUnFinishAreaConfirm);
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			ConfirmBoxController.Instance.CloseConfirmBoxView();
			ReConnectController.Instance.Logout(ELogoutReason.InvalidTeleportPosition);
		};
		ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
		int mapBlockFromPosition = ResourceManagerController.Instance.GetMapBlockFromPosition(mapId, position);
		if (mapBlockFromPosition >= 0)
		{
			ResourceManagerController.Instance.PushCurBlock(new _003C_003Ez__ReadOnlySingleElementList<int>(mapBlockFromPosition), "传送保底,回到登陆界面");
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("mapId", mapId);
		buffer[1] = ("position", position);
		buffer[2] = ("reason", reason);
		instance.Error((ELogModule)200, (ELogAuthor)61, "传送: 目标位置所在区块资源未下载, 回到登录界面", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}
}
