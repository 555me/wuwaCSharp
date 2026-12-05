using System;
using Aki.Protocol;
using Google.Protobuf;
using UnrealEngine;

public class WorldEnvironmentInfo
{
	private int Type = 255;

	private EDataLayerType DataLayer;

	private ESubDataLayerType SubDataLayer;

	private EActorCavernMode GlobalCaveModeInternal = (EActorCavernMode)1;

	public EActorCavernMode ServerCaveMode = (EActorCavernMode)1;

	private double LastUpdateTime;

	public EDataLayerType DataLayerType => DataLayer;

	public ESubDataLayerType SubDataLayerType => SubDataLayer;

	public EActorCavernMode GlobalCaveMode
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return GlobalCaveModeInternal;
		}
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if (GlobalCaveModeInternal != value)
			{
				GlobalCaveModeInternal = value;
				RequestUpdateVoxelEnv();
			}
		}
	}

	public int EnvType => Type;

	public void RequestUpdateVoxelEnv()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected I4, but got Unknown
		if (GlobalCaveModeInternal == ServerCaveMode || Time.Instance.Now - LastUpdateTime < 1000.0)
		{
			return;
		}
		PlayerVoxelEnvRequest val = PlayerVoxelEnvRequest.Create();
		val.VoxelEnv = (int)GlobalCaveModeInternal;
		Net.Instance.Call((ERequestMessageId)27177, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PlayerVoxelEnvResponse val2 = (PlayerVoxelEnvResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)15604);
				}
				else
				{
					ServerCaveMode = (EActorCavernMode)(byte)val2.VoxelEnv;
				}
			}
		}), 0);
		LastUpdateTime = Time.Instance.Now;
	}

	public bool IsEqual(long type)
	{
		return Type == type;
	}

	public bool IsEnCloseEnvironment()
	{
		if (Type != 0L)
		{
			return (long)Type == 1;
		}
		return true;
	}

	public void SetInfo(FKuroVoxelInfo info)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		EKuroVoxelCaveType val = (EKuroVoxelCaveType)info.EnvType;
		switch ((int)val)
		{
		case 0:
			DataLayer = EDataLayerType.Cave;
			SubDataLayer = ESubDataLayerType.Cave;
			GlobalCaveMode = (EActorCavernMode)2;
			break;
		case 2:
			DataLayer = EDataLayerType.Cave;
			SubDataLayer = ESubDataLayerType.Cave;
			GlobalCaveMode = (EActorCavernMode)3;
			break;
		case 1:
			DataLayer = EDataLayerType.Room;
			SubDataLayer = ESubDataLayerType.Room;
			GlobalCaveMode = (EActorCavernMode)2;
			break;
		default:
			GlobalCaveMode = (EActorCavernMode)1;
			break;
		}
		Type = info.EnvType;
	}

	public void ResetInfo()
	{
		Type = 255;
		UKuroGameBudgetAllocatorCSharpInterface.SetGlobalCavernMode((EActorCavernMode)1);
		UWorld world = GlobalData.World;
		if (world != null && ((UnrealObject)world).IsValid())
		{
			Nullable dynamicFName = FNameUtil.GetDynamicFName(EDataLayerType.Cave.ToEnumString());
			Nullable dynamicFName2 = FNameUtil.GetDynamicFName(ESubDataLayerType.Cave.ToEnumString());
			WorldController.Instance.ChangeCaveOrRoomDatalayer((UObject)(object)world, dynamicFName, dynamicFName2, isEnter: false);
		}
	}

	public WorldEnvironmentInfo()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
	}
}
