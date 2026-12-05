using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.EffectSave;

[Controller(0)]
public class EffectSaveController : ControllerBase
{
	private static EffectSaveController? _Instance;

	public static EffectSaveController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)17780, (Action<IMessage, CallbackStatus>)EffectAddNotify);
		Net.Instance.Register((ENotifyMessageId)23152, (Action<IMessage, CallbackStatus>)EffectRemoveNotify);
		EventSystem.Instance.Add(EEventName.OnEnterOnlineWorld, (Action)RemoveEffectOnOnlineModeChange);
		EventSystem.Instance.Add(EEventName.OnLeaveOnlineWorld, (Action)RemoveEffectOnOnlineModeChange);
		EventSystem.Instance.Add(EEventName.LeaveInstanceDungeon, (Action)OnLeaveInstanceDungeon);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17780);
		Net.Instance.UnRegister((ENotifyMessageId)23152);
		EventSystem.Instance.Remove(EEventName.OnEnterOnlineWorld, (Action)RemoveEffectOnOnlineModeChange);
		EventSystem.Instance.Remove(EEventName.OnLeaveOnlineWorld, (Action)RemoveEffectOnOnlineModeChange);
		EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeon, (Action)OnLeaveInstanceDungeon);
		RemoveAllEffect("[EffectSaveController] Remove By Controller Clear");
		return true;
	}

	public void MarkEffectSave(string effectPath, IVector effectLocation, IRotator effectRotation)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		Nullable config = ConfigEffectSaveByEffectPath.GetConfig(effectPath, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)107, (ELogAuthor)94, "[EffectSaveController] 特效路径在t.特效保留.xlsx中未配置", new ReadOnlySpan<(string, object)>(("effectPath", (object)effectPath)));
			return;
		}
		AddDecalRequest val = AddDecalRequest.Create();
		InstanceDungeon value = GameModeModel.Instance.InstanceDungeon.Value;
		val.SceneId = value.Id;
		val.Position = new Vector
		{
			X = (float)((IVector2D)effectLocation).X,
			Y = (float)((IVector2D)effectLocation).Y,
			Z = (float)effectLocation.Z
		};
		EffectSave value2 = config.Value;
		val.EffectId = value2.EffectId;
		val.Rotation = new Vector
		{
			X = effectRotation.Pitch,
			Y = effectRotation.Roll,
			Z = effectRotation.Yaw
		};
		Net.Instance.Call((ERequestMessageId)29268, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			AddDecalResponse val2 = (AddDecalResponse)msg;
			if (val2 == null || (int)val2.ErrCode > 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("effectPath", effectPath);
				buffer[1] = ("errorCode", (val2 != null) ? new Nullable(val2.ErrCode) : ((Nullable)null));
				instance.Error((ELogModule)107, (ELogAuthor)94, "[EffectSaveController] 转发特效信息至服务器失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}), 0);
	}

	public void EffectAddNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		DecalAddNotify val = (DecalAddNotify)msg;
		InstanceDungeon value = GameModeModel.Instance.InstanceDungeon.Value;
		int id = value.Id;
		foreach (DecalInfo item in val.Info)
		{
			if (item.Position != null && item.Rotation != null && item.SceneId == id)
			{
				Nullable config = ConfigEffectSaveByEffectId.GetConfig(item.EffectId, true);
				if (!config.HasValue)
				{
					Log.Instance.Error((ELogModule)107, (ELogAuthor)94, "[EffectSaveController] 特效Id在t.特效保留.xlsx中未配置", new ReadOnlySpan<(string, object)>(("effectId", (object)item.EffectId)));
					continue;
				}
				EffectSaveModel.Instance.TempPosition.X = item.Position.X;
				EffectSaveModel.Instance.TempPosition.Y = item.Position.Y;
				EffectSaveModel.Instance.TempPosition.Z = item.Position.Z;
				EffectSaveModel.Instance.TempRotation.Pitch = item.Rotation.X;
				EffectSaveModel.Instance.TempRotation.Roll = item.Rotation.Y;
				EffectSaveModel.Instance.TempRotation.Yaw = item.Rotation.Z;
				EffectSaveModel.Instance.TempTransform.SetLocation(ref EffectSaveModel.Instance.TempPosition);
				ref FTransformDouble tempTransform = ref EffectSaveModel.Instance.TempTransform;
				FQuat val2 = EffectSaveModel.Instance.TempRotation.Quaternion();
				tempTransform.SetRotation(ref val2);
				EffectSystem instance = EffectSystem.Instance;
				UWorld? world = GlobalData.World;
				Nullable transform = EffectSaveModel.Instance.TempTransform;
				EffectSave value2 = config.Value;
				int value3 = instance.SpawnEffect((UObject?)(object)world, in transform, value2.EffectPath, "[EffectSaveController] Add By Proto_DecalAddNotify");
				EffectSaveModel.Instance.EffectSaveMap[MathUtils.Instance.LongToBigInt(item.DecalId)] = value3;
			}
		}
	}

	public void EffectRemoveNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (DecalInfo item in ((DecalRemoveNotify)msg).Info)
		{
			long key = MathUtils.Instance.LongToBigInt(item.DecalId);
			EffectSaveModel.Instance.EffectSaveMap.TryGetValue(key, out var value);
			if (value != 0)
			{
				if (EffectSystem.Instance.IsValid(value))
				{
					EffectSystem.Instance.StopEffectById(value, "[EffectSaveController] Remove By Proto_DecalRemoveNotify", immediately: true);
				}
				EffectSaveModel.Instance.EffectSaveMap.Remove(key);
			}
		}
	}

	public void RemoveEffectOnOnlineModeChange()
	{
		RemoveAllEffect("[EffectSaveController] Remove By Online Mode Change");
	}

	public void OnLeaveInstanceDungeon()
	{
		RemoveAllEffect("[EffectSaveController] Remove By Leave Instance Dungeon");
	}

	private void RemoveAllEffect(string reason)
	{
		foreach (int value in EffectSaveModel.Instance.EffectSaveMap.Values)
		{
			if (EffectSystem.Instance.IsValid(value))
			{
				EffectSystem.Instance.StopEffectById(value, reason, immediately: true);
			}
		}
		EffectSaveModel.Instance.EffectSaveMap.Clear();
	}

	public static EffectSaveController GetOrCreateInstance()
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
		_Instance = new EffectSaveController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static EffectSaveController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
