using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICollectAnimalPartsConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECollectAnimalPartSlot Slot
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECollectAnimalPartSlot.Slot0;
			}
			return (ECollectAnimalPartSlot)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Skeleton
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int CollectEntity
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICollectAnimalPartsConfig GetRootAsICollectAnimalPartsConfig(ByteBuffer _bb)
	{
		return GetRootAsICollectAnimalPartsConfig(_bb, default);
	}

	public static ICollectAnimalPartsConfig GetRootAsICollectAnimalPartsConfig(ByteBuffer _bb, ICollectAnimalPartsConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICollectAnimalPartsConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSkeletonBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSkeletonArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICollectAnimalPartsConfig> CreateICollectAnimalPartsConfig(FlatBufferBuilder builder, ECollectAnimalPartSlot Slot = ECollectAnimalPartSlot.Slot0, StringOffset SkeletonOffset = default(StringOffset), int CollectEntity = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCollectEntity(builder, CollectEntity);
		AddSkeleton(builder, SkeletonOffset);
		AddSlot(builder, Slot);
		return EndICollectAnimalPartsConfig(builder);
	}

	public static void StartICollectAnimalPartsConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddSlot(FlatBufferBuilder builder, ECollectAnimalPartSlot slot)
	{
		builder.AddByte(0, (byte)slot, (byte)0);
	}

	public static void AddSkeleton(FlatBufferBuilder builder, StringOffset skeletonOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, skeletonOffset.Value, 0);
	}

	public static void AddCollectEntity(FlatBufferBuilder builder, int collectEntity)
	{
		builder.AddInt(2, collectEntity, 0);
	}

	public static Offset<ICollectAnimalPartsConfig> EndICollectAnimalPartsConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICollectAnimalPartsConfig>(builder.EndTable());
	}

	public ICollectAnimalPartsConfigT UnPack()
	{
		ICollectAnimalPartsConfigT collectAnimalPartsConfigT = new ICollectAnimalPartsConfigT();
		UnPackTo(collectAnimalPartsConfigT);
		return collectAnimalPartsConfigT;
	}

	public void UnPackTo(ICollectAnimalPartsConfigT _o)
	{
		_o.Slot = Slot;
		_o.Skeleton = Skeleton;
		_o.CollectEntity = CollectEntity;
	}

	public static Offset<ICollectAnimalPartsConfig> Pack(FlatBufferBuilder builder, ICollectAnimalPartsConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset skeletonOffset = ((_o.Skeleton == null) ? default(StringOffset) : builder.CreateString(_o.Skeleton));
		return CreateICollectAnimalPartsConfig(builder, _o.Slot, skeletonOffset, _o.CollectEntity);
	}
}
