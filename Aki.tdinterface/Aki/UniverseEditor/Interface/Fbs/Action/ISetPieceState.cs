using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetPieceState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetJigsawFoundationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetJigsawFoundationType.SetPieceState;
			}
			return (ESetJigsawFoundationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PieceStateLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetPieceState GetRootAsISetPieceState(ByteBuffer _bb)
	{
		return GetRootAsISetPieceState(_bb, default);
	}

	public static ISetPieceState GetRootAsISetPieceState(ByteBuffer _bb, ISetPieceState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetPieceState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IJigsawPiece? PieceState(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IJigsawPiece).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISetPieceState> CreateISetPieceState(FlatBufferBuilder builder, ESetJigsawFoundationType Type = ESetJigsawFoundationType.SetPieceState, int EntityId = 0, VectorOffset PieceStateOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPieceState(builder, PieceStateOffset);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndISetPieceState(builder);
	}

	public static void StartISetPieceState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESetJigsawFoundationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddPieceState(FlatBufferBuilder builder, VectorOffset pieceStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, pieceStateOffset.Value, 0);
	}

	public static VectorOffset CreatePieceStateVector(FlatBufferBuilder builder, Offset<IJigsawPiece>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePieceStateVectorBlock(FlatBufferBuilder builder, Offset<IJigsawPiece>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IJigsawPiece>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePieceStateVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IJigsawPiece>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IJigsawPiece>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePieceStateVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IJigsawPiece>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPieceStateVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISetPieceState> EndISetPieceState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetPieceState>(builder.EndTable());
	}

	public ISetPieceStateT UnPack()
	{
		ISetPieceStateT setPieceStateT = new ISetPieceStateT();
		UnPackTo(setPieceStateT);
		return setPieceStateT;
	}

	public void UnPackTo(ISetPieceStateT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.PieceState = new List<IJigsawPieceT>();
		for (int i = 0; i < PieceStateLength; i++)
		{
			_o.PieceState.Add(PieceState(i).HasValue ? PieceState(i).Value.UnPack() : null);
		}
	}

	public static Offset<ISetPieceState> Pack(FlatBufferBuilder builder, ISetPieceStateT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset pieceStateOffset = default;
		if (_o.PieceState != null)
		{
			Offset<IJigsawPiece>[] array = new Offset<IJigsawPiece>[_o.PieceState.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IJigsawPiece.Pack(builder, _o.PieceState[i]);
			}
			pieceStateOffset = CreatePieceStateVector(builder, array);
		}
		return CreateISetPieceState(builder, _o.Type, _o.EntityId, pieceStateOffset);
	}
}
