using System;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using CSharpScript.Game.Module.CombatMessage;
using Google.Protobuf;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineSceneResetter
{
	private enum EState
	{
		Idle,
		Waiting,
		Succeeded,
		Failed,
		Cancelled
	}

	private EState State;

	public bool IsDone
	{
		get
		{
			if (State != EState.Succeeded && State != EState.Failed)
			{
				return State == EState.Cancelled;
			}
			return true;
		}
	}

	public bool IsSucceeded => State == EState.Succeeded;

	public ErrorCode ResultCode
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public static bool RequestOnce()
	{
		Log.Instance.Info((ELogModule)354, (ELogAuthor)96, "[ComboTimeline][Debug] 单独发送场景重置请求", default(ReadOnlySpan<(string, object)>));
		return new ComboTimelineSceneResetter().Request((Entity?)(object)SceneTeamModel.Instance?.GetCurrentEntity?.Entity);
	}

	public bool Request(Entity? mainControlEntity)
	{
		if (State != EState.Idle)
		{
			return false;
		}
		if (mainControlEntity == null)
		{
			Log.Instance.Error((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 场景重置请求失败:未取到主控实体", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		State = EState.Waiting;
		RoleTrialSceneRollbackRequest data = RoleTrialSceneRollbackRequest.Create();
		CombatNet.Instance.Call((ERequestMessageId)27965, mainControlEntity, (IMessage)(object)data, OnResponse);
		CombatMessageController.Instance.FlushMessagePack();
		Log.Instance.Info((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 已请求场景重置,等待对应回包", default(ReadOnlySpan<(string, object)>));
		return true;
	}

	public void Cancel()
	{
		if (State == EState.Waiting)
		{
			State = EState.Cancelled;
		}
	}

	private void OnResponse(IMessage message)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (State == EState.Waiting)
		{
			RoleTrialSceneRollbackResponse val = (RoleTrialSceneRollbackResponse)message;
			ResultCode = val.ErrorCode;
			if ((int)ResultCode != 0)
			{
				State = EState.Failed;
				Log.Instance.Error((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 服务端场景重置失败", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)ResultCode)));
			}
			else
			{
				State = EState.Succeeded;
				Log.Instance.Info((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 服务端场景重置已完成", default(ReadOnlySpan<(string, object)>));
			}
		}
	}
}
