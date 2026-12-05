using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPutInTheSpecifiedPiece : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EJigsawCompleteCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EJigsawCompleteCondition.ActivateAllCorrectPiece;
			}
			return (EJigsawCompleteCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MatchListLength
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

	public static IPutInTheSpecifiedPiece GetRootAsIPutInTheSpecifiedPiece(ByteBuffer _bb)
	{
		return GetRootAsIPutInTheSpecifiedPiece(_bb, default);
	}

	public static IPutInTheSpecifiedPiece GetRootAsIPutInTheSpecifiedPiece(ByteBuffer _bb, IPutInTheSpecifiedPiece obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPutInTheSpecifiedPiece __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IJigsawPieceMatch? MatchList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IJigsawPieceMatch).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPutInTheSpecifiedPiece> CreateIPutInTheSpecifiedPiece(FlatBufferBuilder builder, EJigsawCompleteCondition Type = EJigsawCompleteCondition.ActivateAllCorrectPiece, VectorOffset MatchListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMatchList(builder, MatchListOffset);
		AddType(builder, Type);
		return EndIPutInTheSpecifiedPiece(builder);
	}

	public static void StartIPutInTheSpecifiedPiece(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EJigsawCompleteCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMatchList(FlatBufferBuilder builder, VectorOffset matchListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, matchListOffset.Value, 0);
	}

	public static VectorOffset CreateMatchListVector(FlatBufferBuilder builder, Offset<IJigsawPieceMatch>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchListVectorBlock(FlatBufferBuilder builder, Offset<IJigsawPieceMatch>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IJigsawPieceMatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IJigsawPieceMatch>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IJigsawPieceMatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IJigsawPieceMatch>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IPutInTheSpecifiedPiece> EndIPutInTheSpecifiedPiece(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPutInTheSpecifiedPiece>(builder.EndTable());
	}

	public IPutInTheSpecifiedPieceT UnPack()
	{
		IPutInTheSpecifiedPieceT putInTheSpecifiedPieceT = new IPutInTheSpecifiedPieceT();
		UnPackTo(putInTheSpecifiedPieceT);
		return putInTheSpecifiedPieceT;
	}

	public void UnPackTo(IPutInTheSpecifiedPieceT _o)
	{
		_o.Type = Type;
		_o.MatchList = new List<IJigsawPieceMatchT>();
		for (int i = 0; i < MatchListLength; i++)
		{
			_o.MatchList.Add(MatchList(i).HasValue ? MatchList(i).Value.UnPack() : null);
		}
	}

	public static Offset<IPutInTheSpecifiedPiece> Pack(FlatBufferBuilder builder, IPutInTheSpecifiedPieceT _o)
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
		VectorOffset matchListOffset = default;
		if (_o.MatchList != null)
		{
			Offset<IJigsawPieceMatch>[] array = new Offset<IJigsawPieceMatch>[_o.MatchList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IJigsawPieceMatch.Pack(builder, _o.MatchList[i]);
			}
			matchListOffset = CreateMatchListVector(builder, array);
		}
		return CreateIPutInTheSpecifiedPiece(builder, _o.Type, matchListOffset);
	}
}
