using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IWoodenBoxProliferatePositionList : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWoodenBoxProliferateSpawnType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWoodenBoxProliferateSpawnType.RandomInRange;
			}
			return (EWoodenBoxProliferateSpawnType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PositionsLength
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

	public static IWoodenBoxProliferatePositionList GetRootAsIWoodenBoxProliferatePositionList(ByteBuffer _bb)
	{
		return GetRootAsIWoodenBoxProliferatePositionList(_bb, default);
	}

	public static IWoodenBoxProliferatePositionList GetRootAsIWoodenBoxProliferatePositionList(ByteBuffer _bb, IWoodenBoxProliferatePositionList obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWoodenBoxProliferatePositionList __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IVectorInfo? Positions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IVectorInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IWoodenBoxProliferatePositionList> CreateIWoodenBoxProliferatePositionList(FlatBufferBuilder builder, EWoodenBoxProliferateSpawnType Type = EWoodenBoxProliferateSpawnType.RandomInRange, VectorOffset PositionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPositions(builder, PositionsOffset);
		AddType(builder, Type);
		return EndIWoodenBoxProliferatePositionList(builder);
	}

	public static void StartIWoodenBoxProliferatePositionList(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EWoodenBoxProliferateSpawnType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPositions(FlatBufferBuilder builder, VectorOffset positionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, positionsOffset.Value, 0);
	}

	public static VectorOffset CreatePositionsVector(FlatBufferBuilder builder, Offset<IVectorInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePositionsVectorBlock(FlatBufferBuilder builder, Offset<IVectorInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IVectorInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePositionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IVectorInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IVectorInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePositionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IVectorInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPositionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IWoodenBoxProliferatePositionList> EndIWoodenBoxProliferatePositionList(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWoodenBoxProliferatePositionList>(builder.EndTable());
	}

	public IWoodenBoxProliferatePositionListT UnPack()
	{
		IWoodenBoxProliferatePositionListT woodenBoxProliferatePositionListT = new IWoodenBoxProliferatePositionListT();
		UnPackTo(woodenBoxProliferatePositionListT);
		return woodenBoxProliferatePositionListT;
	}

	public void UnPackTo(IWoodenBoxProliferatePositionListT _o)
	{
		_o.Type = Type;
		_o.Positions = new List<IVectorInfoT>();
		for (int i = 0; i < PositionsLength; i++)
		{
			_o.Positions.Add(Positions(i).HasValue ? Positions(i).Value.UnPack() : null);
		}
	}

	public static Offset<IWoodenBoxProliferatePositionList> Pack(FlatBufferBuilder builder, IWoodenBoxProliferatePositionListT _o)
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
		VectorOffset positionsOffset = default;
		if (_o.Positions != null)
		{
			Offset<IVectorInfo>[] array = new Offset<IVectorInfo>[_o.Positions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IVectorInfo.Pack(builder, _o.Positions[i]);
			}
			positionsOffset = CreatePositionsVector(builder, array);
		}
		return CreateIWoodenBoxProliferatePositionList(builder, _o.Type, positionsOffset);
	}
}
