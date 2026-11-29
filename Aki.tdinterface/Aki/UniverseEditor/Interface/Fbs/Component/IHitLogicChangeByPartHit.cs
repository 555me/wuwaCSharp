using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitLogicChangeByPartHit : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHitLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHitLogicType.ChangeNextState;
			}
			return (EHitLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PartHitConfigLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHitLogicChangeByPartHit GetRootAsIHitLogicChangeByPartHit(ByteBuffer _bb)
	{
		return GetRootAsIHitLogicChangeByPartHit(_bb, default);
	}

	public static IHitLogicChangeByPartHit GetRootAsIHitLogicChangeByPartHit(ByteBuffer _bb, IHitLogicChangeByPartHit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitLogicChangeByPartHit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPartHitConfig? PartHitConfig(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IPartHitConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IHitLogicChangeByPartHit> CreateIHitLogicChangeByPartHit(FlatBufferBuilder builder, EHitLogicType Type = EHitLogicType.ChangeNextState, VectorOffset PartHitConfigOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPartHitConfig(builder, PartHitConfigOffset);
		AddType(builder, Type);
		return EndIHitLogicChangeByPartHit(builder);
	}

	public static void StartIHitLogicChangeByPartHit(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EHitLogicType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPartHitConfig(FlatBufferBuilder builder, VectorOffset partHitConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, partHitConfigOffset.Value, 0);
	}

	public static VectorOffset CreatePartHitConfigVector(FlatBufferBuilder builder, Offset<IPartHitConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePartHitConfigVectorBlock(FlatBufferBuilder builder, Offset<IPartHitConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPartHitConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePartHitConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPartHitConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPartHitConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePartHitConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPartHitConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPartHitConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IHitLogicChangeByPartHit> EndIHitLogicChangeByPartHit(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitLogicChangeByPartHit>(builder.EndTable());
	}

	public IHitLogicChangeByPartHitT UnPack()
	{
		IHitLogicChangeByPartHitT hitLogicChangeByPartHitT = new IHitLogicChangeByPartHitT();
		UnPackTo(hitLogicChangeByPartHitT);
		return hitLogicChangeByPartHitT;
	}

	public void UnPackTo(IHitLogicChangeByPartHitT _o)
	{
		_o.Type = Type;
		_o.PartHitConfig = new List<IPartHitConfigT>();
		for (int i = 0; i < PartHitConfigLength; i++)
		{
			_o.PartHitConfig.Add(PartHitConfig(i).HasValue ? PartHitConfig(i).Value.UnPack() : null);
		}
	}

	public static Offset<IHitLogicChangeByPartHit> Pack(FlatBufferBuilder builder, IHitLogicChangeByPartHitT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset partHitConfigOffset = default;
		if (_o.PartHitConfig != null)
		{
			Offset<IPartHitConfig>[] array = new Offset<IPartHitConfig>[_o.PartHitConfig.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPartHitConfig.Pack(builder, _o.PartHitConfig[i]);
			}
			partHitConfigOffset = CreatePartHitConfigVector(builder, array);
		}
		return CreateIHitLogicChangeByPartHit(builder, _o.Type, partHitConfigOffset);
	}
}
