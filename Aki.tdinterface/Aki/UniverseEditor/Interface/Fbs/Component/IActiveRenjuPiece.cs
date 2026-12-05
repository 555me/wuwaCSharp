using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IActiveRenjuPiece : IFlatbufferObject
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

	public int RenjuConfigLength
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

	public int ExitMatchedConfigLength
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

	public static IActiveRenjuPiece GetRootAsIActiveRenjuPiece(ByteBuffer _bb)
	{
		return GetRootAsIActiveRenjuPiece(_bb, default);
	}

	public static IActiveRenjuPiece GetRootAsIActiveRenjuPiece(ByteBuffer _bb, IActiveRenjuPiece obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActiveRenjuPiece __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IRenjuConfig? RenjuConfig(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IRenjuConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IJigsawItemMatchedConfig? ExitMatchedConfig(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IJigsawItemMatchedConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IActiveRenjuPiece> CreateIActiveRenjuPiece(FlatBufferBuilder builder, EJigsawCompleteCondition Type = EJigsawCompleteCondition.ActivateAllCorrectPiece, VectorOffset RenjuConfigOffset = default(VectorOffset), VectorOffset ExitMatchedConfigOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddExitMatchedConfig(builder, ExitMatchedConfigOffset);
		AddRenjuConfig(builder, RenjuConfigOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIActiveRenjuPiece(builder);
	}

	public static void StartIActiveRenjuPiece(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EJigsawCompleteCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRenjuConfig(FlatBufferBuilder builder, VectorOffset renjuConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, renjuConfigOffset.Value, 0);
	}

	public static VectorOffset CreateRenjuConfigVector(FlatBufferBuilder builder, Offset<IRenjuConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRenjuConfigVectorBlock(FlatBufferBuilder builder, Offset<IRenjuConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IRenjuConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRenjuConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IRenjuConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IRenjuConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRenjuConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IRenjuConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRenjuConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddExitMatchedConfig(FlatBufferBuilder builder, VectorOffset exitMatchedConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, exitMatchedConfigOffset.Value, 0);
	}

	public static VectorOffset CreateExitMatchedConfigVector(FlatBufferBuilder builder, Offset<IJigsawItemMatchedConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExitMatchedConfigVectorBlock(FlatBufferBuilder builder, Offset<IJigsawItemMatchedConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IJigsawItemMatchedConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExitMatchedConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IJigsawItemMatchedConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IJigsawItemMatchedConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExitMatchedConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IJigsawItemMatchedConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExitMatchedConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IActiveRenjuPiece> EndIActiveRenjuPiece(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActiveRenjuPiece>(builder.EndTable());
	}

	public IActiveRenjuPieceT UnPack()
	{
		IActiveRenjuPieceT activeRenjuPieceT = new IActiveRenjuPieceT();
		UnPackTo(activeRenjuPieceT);
		return activeRenjuPieceT;
	}

	public void UnPackTo(IActiveRenjuPieceT _o)
	{
		_o.Type = Type;
		_o.RenjuConfig = new List<IRenjuConfigT>();
		for (int i = 0; i < RenjuConfigLength; i++)
		{
			_o.RenjuConfig.Add(RenjuConfig(i).HasValue ? RenjuConfig(i).Value.UnPack() : null);
		}
		_o.ExitMatchedConfig = new List<IJigsawItemMatchedConfigT>();
		for (int j = 0; j < ExitMatchedConfigLength; j++)
		{
			_o.ExitMatchedConfig.Add(ExitMatchedConfig(j).HasValue ? ExitMatchedConfig(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IActiveRenjuPiece> Pack(FlatBufferBuilder builder, IActiveRenjuPieceT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset renjuConfigOffset = default;
		if (_o.RenjuConfig != null)
		{
			Offset<IRenjuConfig>[] array = new Offset<IRenjuConfig>[_o.RenjuConfig.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IRenjuConfig.Pack(builder, _o.RenjuConfig[i]);
			}
			renjuConfigOffset = CreateRenjuConfigVector(builder, array);
		}
		VectorOffset exitMatchedConfigOffset = default;
		if (_o.ExitMatchedConfig != null)
		{
			Offset<IJigsawItemMatchedConfig>[] array2 = new Offset<IJigsawItemMatchedConfig>[_o.ExitMatchedConfig.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IJigsawItemMatchedConfig.Pack(builder, _o.ExitMatchedConfig[j]);
			}
			exitMatchedConfigOffset = CreateExitMatchedConfigVector(builder, array2);
		}
		return CreateIActiveRenjuPiece(builder, _o.Type, renjuConfigOffset, exitMatchedConfigOffset, _o.NullMask);
	}
}
