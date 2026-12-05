using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IShowTimelineRoleBuff : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RoleId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IShowTimelineRoleBuff GetRootAsIShowTimelineRoleBuff(ByteBuffer _bb)
	{
		return GetRootAsIShowTimelineRoleBuff(_bb, default);
	}

	public static IShowTimelineRoleBuff GetRootAsIShowTimelineRoleBuff(ByteBuffer _bb, IShowTimelineRoleBuff obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTimelineRoleBuff __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IShowTimelineRoleBuff> CreateIShowTimelineRoleBuff(FlatBufferBuilder builder, int RoleId = 0, VectorOffset BuffIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBuffIds(builder, BuffIdsOffset);
		AddRoleId(builder, RoleId);
		return EndIShowTimelineRoleBuff(builder);
	}

	public static void StartIShowTimelineRoleBuff(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRoleId(FlatBufferBuilder builder, int roleId)
	{
		builder.AddInt(0, roleId, 0);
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

	public static Offset<IShowTimelineRoleBuff> EndIShowTimelineRoleBuff(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTimelineRoleBuff>(builder.EndTable());
	}

	public IShowTimelineRoleBuffT UnPack()
	{
		IShowTimelineRoleBuffT showTimelineRoleBuffT = new IShowTimelineRoleBuffT();
		UnPackTo(showTimelineRoleBuffT);
		return showTimelineRoleBuffT;
	}

	public void UnPackTo(IShowTimelineRoleBuffT _o)
	{
		_o.RoleId = RoleId;
		_o.BuffIds = new List<long>();
		for (int i = 0; i < BuffIdsLength; i++)
		{
			_o.BuffIds.Add(BuffIds(i));
		}
	}

	public static Offset<IShowTimelineRoleBuff> Pack(FlatBufferBuilder builder, IShowTimelineRoleBuffT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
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
		return CreateIShowTimelineRoleBuff(builder, _o.RoleId, buffIdsOffset);
	}
}
