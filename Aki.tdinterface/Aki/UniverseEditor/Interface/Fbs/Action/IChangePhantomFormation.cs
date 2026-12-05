using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangePhantomFormation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int FormationId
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

	public bool RetainRole
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int TeleportEntityId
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

	public int AppendBuffIdsLength
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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

	public static IChangePhantomFormation GetRootAsIChangePhantomFormation(ByteBuffer _bb)
	{
		return GetRootAsIChangePhantomFormation(_bb, default);
	}

	public static IChangePhantomFormation GetRootAsIChangePhantomFormation(ByteBuffer _bb, IChangePhantomFormation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangePhantomFormation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long AppendBuffIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetAppendBuffIdsBytes()
	{
		return __p.__vector_as_span<long>(10, 8);
	}

	public long[] GetAppendBuffIdsArray()
	{
		return __p.__vector_as_array<long>(10);
	}

	public static Offset<IChangePhantomFormation> CreateIChangePhantomFormation(FlatBufferBuilder builder, int FormationId = 0, bool RetainRole = false, int TeleportEntityId = 0, VectorOffset AppendBuffIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddAppendBuffIds(builder, AppendBuffIdsOffset);
		AddTeleportEntityId(builder, TeleportEntityId);
		AddFormationId(builder, FormationId);
		AddNullMask(builder, NullMask);
		AddRetainRole(builder, RetainRole);
		return EndIChangePhantomFormation(builder);
	}

	public static void StartIChangePhantomFormation(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddFormationId(FlatBufferBuilder builder, int formationId)
	{
		builder.AddInt(0, formationId, 0);
	}

	public static void AddRetainRole(FlatBufferBuilder builder, bool retainRole)
	{
		builder.AddBool(1, retainRole, false);
	}

	public static void AddTeleportEntityId(FlatBufferBuilder builder, int teleportEntityId)
	{
		builder.AddInt(2, teleportEntityId, 0);
	}

	public static void AddAppendBuffIds(FlatBufferBuilder builder, VectorOffset appendBuffIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, appendBuffIdsOffset.Value, 0);
	}

	public static VectorOffset CreateAppendBuffIdsVector(FlatBufferBuilder builder, long[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddLong(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendBuffIdsVectorBlock(FlatBufferBuilder builder, long[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendBuffIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<long> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Count, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendBuffIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<long>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAppendBuffIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(8, numElems, 8);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IChangePhantomFormation> EndIChangePhantomFormation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangePhantomFormation>(builder.EndTable());
	}

	public IChangePhantomFormationT UnPack()
	{
		IChangePhantomFormationT changePhantomFormationT = new IChangePhantomFormationT();
		UnPackTo(changePhantomFormationT);
		return changePhantomFormationT;
	}

	public void UnPackTo(IChangePhantomFormationT _o)
	{
		_o.FormationId = FormationId;
		_o.RetainRole = RetainRole;
		_o.TeleportEntityId = TeleportEntityId;
		_o.AppendBuffIds = new List<long>();
		for (int i = 0; i < AppendBuffIdsLength; i++)
		{
			_o.AppendBuffIds.Add(AppendBuffIds(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IChangePhantomFormation> Pack(FlatBufferBuilder builder, IChangePhantomFormationT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset appendBuffIdsOffset = default;
		if (_o.AppendBuffIds != null)
		{
			long[] data = _o.AppendBuffIds.ToArray();
			appendBuffIdsOffset = CreateAppendBuffIdsVector(builder, data);
		}
		return CreateIChangePhantomFormation(builder, _o.FormationId, _o.RetainRole, _o.TeleportEntityId, appendBuffIdsOffset, _o.NullMask);
	}
}
