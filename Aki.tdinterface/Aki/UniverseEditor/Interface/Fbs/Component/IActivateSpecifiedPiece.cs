using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IActivateSpecifiedPiece : IFlatbufferObject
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

	public int ConfigLength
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

	public static IActivateSpecifiedPiece GetRootAsIActivateSpecifiedPiece(ByteBuffer _bb)
	{
		return GetRootAsIActivateSpecifiedPiece(_bb, default);
	}

	public static IActivateSpecifiedPiece GetRootAsIActivateSpecifiedPiece(ByteBuffer _bb, IActivateSpecifiedPiece obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActivateSpecifiedPiece __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActivateSpecifiedPieceConfig? Config(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IActivateSpecifiedPieceConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IActivateSpecifiedPiece> CreateIActivateSpecifiedPiece(FlatBufferBuilder builder, EJigsawCompleteCondition Type = EJigsawCompleteCondition.ActivateAllCorrectPiece, VectorOffset ConfigOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfig(builder, ConfigOffset);
		AddType(builder, Type);
		return EndIActivateSpecifiedPiece(builder);
	}

	public static void StartIActivateSpecifiedPiece(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EJigsawCompleteCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, VectorOffset configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, configOffset.Value, 0);
	}

	public static VectorOffset CreateConfigVector(FlatBufferBuilder builder, Offset<IActivateSpecifiedPieceConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigVectorBlock(FlatBufferBuilder builder, Offset<IActivateSpecifiedPieceConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActivateSpecifiedPieceConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActivateSpecifiedPieceConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActivateSpecifiedPieceConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActivateSpecifiedPieceConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IActivateSpecifiedPiece> EndIActivateSpecifiedPiece(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActivateSpecifiedPiece>(builder.EndTable());
	}

	public IActivateSpecifiedPieceT UnPack()
	{
		IActivateSpecifiedPieceT activateSpecifiedPieceT = new IActivateSpecifiedPieceT();
		UnPackTo(activateSpecifiedPieceT);
		return activateSpecifiedPieceT;
	}

	public void UnPackTo(IActivateSpecifiedPieceT _o)
	{
		_o.Type = Type;
		_o.Config = new List<IActivateSpecifiedPieceConfigT>();
		for (int i = 0; i < ConfigLength; i++)
		{
			_o.Config.Add(Config(i).HasValue ? Config(i).Value.UnPack() : null);
		}
	}

	public static Offset<IActivateSpecifiedPiece> Pack(FlatBufferBuilder builder, IActivateSpecifiedPieceT _o)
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
		VectorOffset configOffset = default;
		if (_o.Config != null)
		{
			Offset<IActivateSpecifiedPieceConfig>[] array = new Offset<IActivateSpecifiedPieceConfig>[_o.Config.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActivateSpecifiedPieceConfig.Pack(builder, _o.Config[i]);
			}
			configOffset = CreateConfigVector(builder, array);
		}
		return CreateIActivateSpecifiedPiece(builder, _o.Type, configOffset);
	}
}
