using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IShowTimelineBuff : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowTimelineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowTimelineType.Checkpoint;
			}
			return (EShowTimelineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BuffIdsLength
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

	public int RoleBuffsLength
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IShowTimelineBuff GetRootAsIShowTimelineBuff(ByteBuffer _bb)
	{
		return GetRootAsIShowTimelineBuff(_bb, default);
	}

	public static IShowTimelineBuff GetRootAsIShowTimelineBuff(ByteBuffer _bb, IShowTimelineBuff obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTimelineBuff __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long BuffIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetBuffIdsBytes()
	{
		return __p.__vector_as_span<long>(6, 8);
	}

	public long[] GetBuffIdsArray()
	{
		return __p.__vector_as_array<long>(6);
	}

	public IShowTimelineRoleBuff? RoleBuffs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IShowTimelineRoleBuff).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IShowTimelineBuff> CreateIShowTimelineBuff(FlatBufferBuilder builder, EShowTimelineType Type = EShowTimelineType.Checkpoint, VectorOffset BuffIdsOffset = default(VectorOffset), VectorOffset RoleBuffsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddRoleBuffs(builder, RoleBuffsOffset);
		AddBuffIds(builder, BuffIdsOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIShowTimelineBuff(builder);
	}

	public static void StartIShowTimelineBuff(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EShowTimelineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBuffIds(FlatBufferBuilder builder, VectorOffset buffIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, buffIdsOffset.Value, 0);
	}

	public static VectorOffset CreateBuffIdsVector(FlatBufferBuilder builder, long[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddLong(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdsVectorBlock(FlatBufferBuilder builder, long[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<long> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Count, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBuffIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<long>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBuffIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(8, numElems, 8);
	}

	public static void AddRoleBuffs(FlatBufferBuilder builder, VectorOffset roleBuffsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, roleBuffsOffset.Value, 0);
	}

	public static VectorOffset CreateRoleBuffsVector(FlatBufferBuilder builder, Offset<IShowTimelineRoleBuff>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleBuffsVectorBlock(FlatBufferBuilder builder, Offset<IShowTimelineRoleBuff>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IShowTimelineRoleBuff>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleBuffsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IShowTimelineRoleBuff>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IShowTimelineRoleBuff>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleBuffsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IShowTimelineRoleBuff>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRoleBuffsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IShowTimelineBuff> EndIShowTimelineBuff(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTimelineBuff>(builder.EndTable());
	}

	public IShowTimelineBuffT UnPack()
	{
		IShowTimelineBuffT showTimelineBuffT = new IShowTimelineBuffT();
		UnPackTo(showTimelineBuffT);
		return showTimelineBuffT;
	}

	public void UnPackTo(IShowTimelineBuffT _o)
	{
		_o.Type = Type;
		_o.BuffIds = new List<long>();
		for (int i = 0; i < BuffIdsLength; i++)
		{
			_o.BuffIds.Add(BuffIds(i));
		}
		_o.RoleBuffs = new List<IShowTimelineRoleBuffT>();
		for (int j = 0; j < RoleBuffsLength; j++)
		{
			_o.RoleBuffs.Add(RoleBuffs(j).HasValue ? RoleBuffs(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IShowTimelineBuff> Pack(FlatBufferBuilder builder, IShowTimelineBuffT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset buffIdsOffset = default;
		if (_o.BuffIds != null)
		{
			long[] data = _o.BuffIds.ToArray();
			buffIdsOffset = CreateBuffIdsVector(builder, data);
		}
		VectorOffset roleBuffsOffset = default;
		if (_o.RoleBuffs != null)
		{
			Offset<IShowTimelineRoleBuff>[] array = new Offset<IShowTimelineRoleBuff>[_o.RoleBuffs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IShowTimelineRoleBuff.Pack(builder, _o.RoleBuffs[i]);
			}
			roleBuffsOffset = CreateRoleBuffsVector(builder, array);
		}
		return CreateIShowTimelineBuff(builder, _o.Type, buffIdsOffset, roleBuffsOffset, _o.NullMask);
	}
}
