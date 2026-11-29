using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDartMachineInteractType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartInteractType.Machine;
			}
			return (EDartInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CanInviteCompetitorIdsLength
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

	public int ChampionId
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

	public static IDartMachineInteractType GetRootAsIDartMachineInteractType(ByteBuffer _bb)
	{
		return GetRootAsIDartMachineInteractType(_bb, default);
	}

	public static IDartMachineInteractType GetRootAsIDartMachineInteractType(ByteBuffer _bb, IDartMachineInteractType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartMachineInteractType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int CanInviteCompetitorIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCanInviteCompetitorIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetCanInviteCompetitorIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IDartMachineInteractType> CreateIDartMachineInteractType(FlatBufferBuilder builder, EDartInteractType Type = EDartInteractType.Machine, VectorOffset CanInviteCompetitorIdsOffset = default(VectorOffset), int ChampionId = 0, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddChampionId(builder, ChampionId);
		AddCanInviteCompetitorIds(builder, CanInviteCompetitorIdsOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIDartMachineInteractType(builder);
	}

	public static void StartIDartMachineInteractType(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EDartInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCanInviteCompetitorIds(FlatBufferBuilder builder, VectorOffset canInviteCompetitorIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, canInviteCompetitorIdsOffset.Value, 0);
	}

	public static VectorOffset CreateCanInviteCompetitorIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCanInviteCompetitorIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCanInviteCompetitorIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCanInviteCompetitorIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCanInviteCompetitorIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddChampionId(FlatBufferBuilder builder, int championId)
	{
		builder.AddInt(2, championId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDartMachineInteractType> EndIDartMachineInteractType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartMachineInteractType>(builder.EndTable());
	}

	public IDartMachineInteractTypeT UnPack()
	{
		IDartMachineInteractTypeT dartMachineInteractTypeT = new IDartMachineInteractTypeT();
		UnPackTo(dartMachineInteractTypeT);
		return dartMachineInteractTypeT;
	}

	public void UnPackTo(IDartMachineInteractTypeT _o)
	{
		_o.Type = Type;
		_o.CanInviteCompetitorIds = new List<int>();
		for (int i = 0; i < CanInviteCompetitorIdsLength; i++)
		{
			_o.CanInviteCompetitorIds.Add(CanInviteCompetitorIds(i));
		}
		_o.ChampionId = ChampionId;
		_o.NullMask = NullMask;
	}

	public static Offset<IDartMachineInteractType> Pack(FlatBufferBuilder builder, IDartMachineInteractTypeT _o)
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
		VectorOffset canInviteCompetitorIdsOffset = default;
		if (_o.CanInviteCompetitorIds != null)
		{
			int[] data = _o.CanInviteCompetitorIds.ToArray();
			canInviteCompetitorIdsOffset = CreateCanInviteCompetitorIdsVector(builder, data);
		}
		return CreateIDartMachineInteractType(builder, _o.Type, canInviteCompetitorIdsOffset, _o.ChampionId, _o.NullMask);
	}
}
