using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitBulletTypeFixedBulletId : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHitBulletType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHitBulletType.OnlyDropAttack;
			}
			return (EHitBulletType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BulletIdLength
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

	public bool PlayerAttack
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IHitBulletTypeFixedBulletId GetRootAsIHitBulletTypeFixedBulletId(ByteBuffer _bb)
	{
		return GetRootAsIHitBulletTypeFixedBulletId(_bb, default);
	}

	public static IHitBulletTypeFixedBulletId GetRootAsIHitBulletTypeFixedBulletId(ByteBuffer _bb, IHitBulletTypeFixedBulletId obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitBulletTypeFixedBulletId __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long BulletId(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetBulletIdBytes()
	{
		return __p.__vector_as_span<long>(6, 8);
	}

	public long[] GetBulletIdArray()
	{
		return __p.__vector_as_array<long>(6);
	}

	public static Offset<IHitBulletTypeFixedBulletId> CreateIHitBulletTypeFixedBulletId(FlatBufferBuilder builder, EHitBulletType Type = EHitBulletType.OnlyDropAttack, VectorOffset BulletIdOffset = default(VectorOffset), bool PlayerAttack = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddBulletId(builder, BulletIdOffset);
		AddNullMask(builder, NullMask);
		AddPlayerAttack(builder, PlayerAttack);
		AddType(builder, Type);
		return EndIHitBulletTypeFixedBulletId(builder);
	}

	public static void StartIHitBulletTypeFixedBulletId(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EHitBulletType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBulletId(FlatBufferBuilder builder, VectorOffset bulletIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, bulletIdOffset.Value, 0);
	}

	public static VectorOffset CreateBulletIdVector(FlatBufferBuilder builder, long[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddLong(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBulletIdVectorBlock(FlatBufferBuilder builder, long[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBulletIdVectorBlock(FlatBufferBuilder builder, ArraySegment<long> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Count, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBulletIdVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<long>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBulletIdVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(8, numElems, 8);
	}

	public static void AddPlayerAttack(FlatBufferBuilder builder, bool playerAttack)
	{
		builder.AddBool(2, playerAttack, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IHitBulletTypeFixedBulletId> EndIHitBulletTypeFixedBulletId(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitBulletTypeFixedBulletId>(builder.EndTable());
	}

	public IHitBulletTypeFixedBulletIdT UnPack()
	{
		IHitBulletTypeFixedBulletIdT hitBulletTypeFixedBulletIdT = new IHitBulletTypeFixedBulletIdT();
		UnPackTo(hitBulletTypeFixedBulletIdT);
		return hitBulletTypeFixedBulletIdT;
	}

	public void UnPackTo(IHitBulletTypeFixedBulletIdT _o)
	{
		_o.Type = Type;
		_o.BulletId = new List<long>();
		for (int i = 0; i < BulletIdLength; i++)
		{
			_o.BulletId.Add(BulletId(i));
		}
		_o.PlayerAttack = PlayerAttack;
		_o.NullMask = NullMask;
	}

	public static Offset<IHitBulletTypeFixedBulletId> Pack(FlatBufferBuilder builder, IHitBulletTypeFixedBulletIdT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset bulletIdOffset = default;
		if (_o.BulletId != null)
		{
			long[] data = _o.BulletId.ToArray();
			bulletIdOffset = CreateBulletIdVector(builder, data);
		}
		return CreateIHitBulletTypeFixedBulletId(builder, _o.Type, bulletIdOffset, _o.PlayerAttack, _o.NullMask);
	}
}
