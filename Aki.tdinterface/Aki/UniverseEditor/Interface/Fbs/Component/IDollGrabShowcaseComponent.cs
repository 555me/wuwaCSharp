using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDollGrabShowcaseComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EDollGrabShowcaseBelongType BelongType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDollGrabShowcaseBelongType.LandOfXuanfang;
			}
			return (EDollGrabShowcaseBelongType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BindInfiniteModeDollGrabEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IDollGrabShowcaseDollCameraConfig? CameraConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IDollGrabShowcaseDollCameraConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int DeliveryRewardsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDollGrabShowcaseComponent GetRootAsIDollGrabShowcaseComponent(ByteBuffer _bb)
	{
		return GetRootAsIDollGrabShowcaseComponent(_bb, default);
	}

	public static IDollGrabShowcaseComponent GetRootAsIDollGrabShowcaseComponent(ByteBuffer _bb, IDollGrabShowcaseComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrabShowcaseComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IShowcaseDeliveryReward? DeliveryRewards(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IShowcaseDeliveryReward).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDollGrabShowcaseComponent> CreateIDollGrabShowcaseComponent(FlatBufferBuilder builder, bool Disabled = false, EDollGrabShowcaseBelongType BelongType = EDollGrabShowcaseBelongType.LandOfXuanfang, int BindInfiniteModeDollGrabEntityId = 0, Offset<IDollGrabShowcaseDollCameraConfig> CameraConfigOffset = default(Offset<IDollGrabShowcaseDollCameraConfig>), VectorOffset DeliveryRewardsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDeliveryRewards(builder, DeliveryRewardsOffset);
		AddCameraConfig(builder, CameraConfigOffset);
		AddBindInfiniteModeDollGrabEntityId(builder, BindInfiniteModeDollGrabEntityId);
		AddNullMask(builder, NullMask);
		AddBelongType(builder, BelongType);
		AddDisabled(builder, Disabled);
		return EndIDollGrabShowcaseComponent(builder);
	}

	public static void StartIDollGrabShowcaseComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddBelongType(FlatBufferBuilder builder, EDollGrabShowcaseBelongType belongType)
	{
		builder.AddByte(1, (byte)belongType, (byte)0);
	}

	public static void AddBindInfiniteModeDollGrabEntityId(FlatBufferBuilder builder, int bindInfiniteModeDollGrabEntityId)
	{
		builder.AddInt(2, bindInfiniteModeDollGrabEntityId, 0);
	}

	public static void AddCameraConfig(FlatBufferBuilder builder, Offset<IDollGrabShowcaseDollCameraConfig> cameraConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, cameraConfigOffset.Value, 0);
	}

	public static void AddDeliveryRewards(FlatBufferBuilder builder, VectorOffset deliveryRewardsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, deliveryRewardsOffset.Value, 0);
	}

	public static VectorOffset CreateDeliveryRewardsVector(FlatBufferBuilder builder, Offset<IShowcaseDeliveryReward>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDeliveryRewardsVectorBlock(FlatBufferBuilder builder, Offset<IShowcaseDeliveryReward>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IShowcaseDeliveryReward>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDeliveryRewardsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IShowcaseDeliveryReward>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IShowcaseDeliveryReward>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDeliveryRewardsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IShowcaseDeliveryReward>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDeliveryRewardsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IDollGrabShowcaseComponent> EndIDollGrabShowcaseComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDollGrabShowcaseComponent>(builder.EndTable());
	}

	public IDollGrabShowcaseComponentT UnPack()
	{
		IDollGrabShowcaseComponentT dollGrabShowcaseComponentT = new IDollGrabShowcaseComponentT();
		UnPackTo(dollGrabShowcaseComponentT);
		return dollGrabShowcaseComponentT;
	}

	public void UnPackTo(IDollGrabShowcaseComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.BelongType = BelongType;
		_o.BindInfiniteModeDollGrabEntityId = BindInfiniteModeDollGrabEntityId;
		_o.CameraConfig = (CameraConfig.HasValue ? CameraConfig.Value.UnPack() : null);
		_o.DeliveryRewards = new List<IShowcaseDeliveryRewardT>();
		for (int i = 0; i < DeliveryRewardsLength; i++)
		{
			_o.DeliveryRewards.Add(DeliveryRewards(i).HasValue ? DeliveryRewards(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IDollGrabShowcaseComponent> Pack(FlatBufferBuilder builder, IDollGrabShowcaseComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDollGrabShowcaseDollCameraConfig> cameraConfigOffset = ((_o.CameraConfig == null) ? default(Offset<IDollGrabShowcaseDollCameraConfig>) : IDollGrabShowcaseDollCameraConfig.Pack(builder, _o.CameraConfig));
		VectorOffset deliveryRewardsOffset = default;
		if (_o.DeliveryRewards != null)
		{
			Offset<IShowcaseDeliveryReward>[] array = new Offset<IShowcaseDeliveryReward>[_o.DeliveryRewards.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IShowcaseDeliveryReward.Pack(builder, _o.DeliveryRewards[i]);
			}
			deliveryRewardsOffset = CreateDeliveryRewardsVector(builder, array);
		}
		return CreateIDollGrabShowcaseComponent(builder, _o.Disabled, _o.BelongType, _o.BindInfiniteModeDollGrabEntityId, cameraConfigOffset, deliveryRewardsOffset, _o.NullMask);
	}
}
