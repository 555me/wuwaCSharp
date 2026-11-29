using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using Google.Protobuf;

namespace Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class ChairPresentationNet : IStaticVariableResetter
{
	public sealed record ChairPresentationSnapshot(int PlayerId, long ChairCreatureDataId, bool IsShow, Vector? Location, Rotator? Rotation);

	private static Dictionary<(int PlayerId, long ChairCreatureDataId), ChairPresentationSnapshot>? PresentationSnapshots;

	static ChairPresentationNet()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		PresentationSnapshots = new Dictionary<(int, long), ChairPresentationSnapshot>();
	}

	public static void ResetStaticDefaultValue()
	{
		PresentationSnapshots = null;
	}

	public static void SendChairPresentationPush(long chairCreatureDataId, bool isShow, Vector? location = null, Rotator? rotation = null)
	{
		FollowerChairPresentationPush val = FollowerChairPresentationPush.Create();
		val.EntityId = chairCreatureDataId;
		val.IsShow = isShow;
		if (isShow && location != null && rotation != null)
		{
			Vector val2 = Vector.Create();
			val2.X = (float)location.X;
			val2.Y = (float)location.Y;
			val2.Z = (float)location.Z;
			val.Location = val2;
			Rotator val3 = Rotator.Create();
			val3.Pitch = rotation.Pitch;
			val3.Yaw = rotation.Yaw;
			val3.Roll = rotation.Roll;
			val.Rotation = val3;
		}
		Net.Instance.Send((EPushMessageId)29507, (IMessage)(object)val);
	}

	public static void Register()
	{
		Net.Instance.Register((ENotifyMessageId)24805, (Action<IMessage, CallbackStatus>)OnChairPresentationChangeNotify);
		EventSystem.Instance.Add<int>(EEventName.ScenePlayerLeaveScene, RemovePlayerSnapshots);
	}

	public static void UnRegister()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24805);
		EventSystem.Instance.Remove<int>(EEventName.ScenePlayerLeaveScene, RemovePlayerSnapshots);
		PresentationSnapshots?.Clear();
		PresentationSnapshots = null;
	}

	public static void RemoveSnapshot(int playerId, long chairCreatureDataId)
	{
		if (playerId > 0 && chairCreatureDataId > 0)
		{
			PresentationSnapshots?.Remove((playerId, chairCreatureDataId));
		}
	}

	private static void RemovePlayerSnapshots(int playerId)
	{
		if (playerId <= 0 || PresentationSnapshots == null)
		{
			return;
		}
		(int, long)[] array = new (int, long)[PresentationSnapshots.Count];
		PresentationSnapshots.Keys.CopyTo(array, 0);
		(int, long)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(int, long) key = array2[i];
			if (key.Item1 == playerId)
			{
				PresentationSnapshots.Remove(key);
			}
		}
	}

	public static bool ApplyCachedPresentation(int playerId, long chairCreatureDataId, IPlayerFollowerChairHandler chairHandler)
	{
		if (PresentationSnapshots == null || !PresentationSnapshots.TryGetValue((playerId, chairCreatureDataId), out ChairPresentationSnapshot value))
		{
			return false;
		}
		if (chairHandler.GetChairCreatureDataId() != chairCreatureDataId)
		{
			return false;
		}
		chairHandler.OnRemoteChairPresentationNotify(chairCreatureDataId, value.IsShow, value.Location, value.Rotation);
		return true;
	}

	public static ChairPresentationSnapshot? FindNearbyShownChair(long chairCreatureDataId, Vector location, double minDistanceSquared)
	{
		if (minDistanceSquared <= 0.0 || PresentationSnapshots == null)
		{
			return null;
		}
		foreach (ChairPresentationSnapshot value in PresentationSnapshots.Values)
		{
			if (value.IsShow && value.ChairCreatureDataId != chairCreatureDataId && value.Location != null)
			{
				Vector val = Vector.Create((double)value.Location.X, (double)value.Location.Y, (double)value.Location.Z);
				if (Vector.DistSquared(location, val) < minDistanceSquared)
				{
					return value;
				}
			}
		}
		return null;
	}

	private static void OnChairPresentationChangeNotify(IMessage? message, CallbackStatus? _)
	{
		FollowerChairPresentationChangeNotify val = (FollowerChairPresentationChangeNotify)(object)((message is FollowerChairPresentationChangeNotify) ? message : null);
		if (val == null)
		{
			return;
		}
		int playerId = val.PlayerId;
		long entityId = val.EntityId;
		if (playerId > 0 && entityId > 0)
		{
			if (PresentationSnapshots == null)
			{
				PresentationSnapshots = new Dictionary<(int, long), ChairPresentationSnapshot>();
			}
			PresentationSnapshots[(playerId, entityId)] = new ChairPresentationSnapshot(playerId, entityId, val.IsShow, val.Location, val.Rotation);
			IPlayerFollowerChairHandler playerFollowHandler = FollowUtils.GetPlayerFollowHandler<IPlayerFollowerChairHandler>(playerId);
			if (playerFollowHandler == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PlayerId", playerId);
				buffer[1] = ("ChairCreatureDataId", entityId);
				instance.Warn((ELogModule)76, (ELogAuthor)80, "[ChairPresentationNet] 收到椅子表现 Notify 但找不到 ChairHandler", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (playerFollowHandler.GetChairCreatureDataId() == entityId)
			{
				playerFollowHandler.OnRemoteChairPresentationNotify(entityId, val.IsShow, val.Location, val.Rotation);
			}
		}
	}
}
