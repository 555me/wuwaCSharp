using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelBuildingGrid : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public string Guid
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Position
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Rotation
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVector2? Size
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int BlockCoordsLength
	{
		get
		{
			int num = __p.__offset(14);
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

	public static ILevelBuildingGrid GetRootAsILevelBuildingGrid(ByteBuffer _bb)
	{
		return GetRootAsILevelBuildingGrid(_bb, default);
	}

	public static ILevelBuildingGrid GetRootAsILevelBuildingGrid(ByteBuffer _bb, ILevelBuildingGrid obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelBuildingGrid __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGuidBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetGuidArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public IVector2? BlockCoords(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IVector2).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelBuildingGrid> CreateILevelBuildingGrid(FlatBufferBuilder builder, int Id = 0, StringOffset GuidOffset = default(StringOffset), Offset<IVectorInfo> PositionOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RotationOffset = default(Offset<IVectorInfo>), Offset<IVector2> SizeOffset = default(Offset<IVector2>), VectorOffset BlockCoordsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddBlockCoords(builder, BlockCoordsOffset);
		AddSize(builder, SizeOffset);
		AddRotation(builder, RotationOffset);
		AddPosition(builder, PositionOffset);
		AddGuid(builder, GuidOffset);
		AddId(builder, Id);
		return EndILevelBuildingGrid(builder);
	}

	public static void StartILevelBuildingGrid(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddGuid(FlatBufferBuilder builder, StringOffset guidOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, guidOffset.Value, 0);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVectorInfo> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, positionOffset.Value, 0);
	}

	public static void AddRotation(FlatBufferBuilder builder, Offset<IVectorInfo> rotationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rotationOffset.Value, 0);
	}

	public static void AddSize(FlatBufferBuilder builder, Offset<IVector2> sizeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, sizeOffset.Value, 0);
	}

	public static void AddBlockCoords(FlatBufferBuilder builder, VectorOffset blockCoordsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, blockCoordsOffset.Value, 0);
	}

	public static VectorOffset CreateBlockCoordsVector(FlatBufferBuilder builder, Offset<IVector2>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBlockCoordsVectorBlock(FlatBufferBuilder builder, Offset<IVector2>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IVector2>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBlockCoordsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IVector2>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IVector2>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBlockCoordsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IVector2>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBlockCoordsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILevelBuildingGrid> EndILevelBuildingGrid(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelBuildingGrid>(builder.EndTable());
	}

	public ILevelBuildingGridT UnPack()
	{
		ILevelBuildingGridT levelBuildingGridT = new ILevelBuildingGridT();
		UnPackTo(levelBuildingGridT);
		return levelBuildingGridT;
	}

	public void UnPackTo(ILevelBuildingGridT _o)
	{
		_o.Id = Id;
		_o.Guid = Guid;
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.Rotation = (Rotation.HasValue ? Rotation.Value.UnPack() : null);
		_o.Size = (Size.HasValue ? Size.Value.UnPack() : null);
		_o.BlockCoords = new List<IVector2T>();
		for (int i = 0; i < BlockCoordsLength; i++)
		{
			_o.BlockCoords.Add(BlockCoords(i).HasValue ? BlockCoords(i).Value.UnPack() : null);
		}
	}

	public static Offset<ILevelBuildingGrid> Pack(FlatBufferBuilder builder, ILevelBuildingGridT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset guidOffset = ((_o.Guid == null) ? default(StringOffset) : builder.CreateString(_o.Guid));
		Offset<IVectorInfo> positionOffset = ((_o.Position == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Position));
		Offset<IVectorInfo> rotationOffset = ((_o.Rotation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rotation));
		Offset<IVector2> sizeOffset = ((_o.Size == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.Size));
		VectorOffset blockCoordsOffset = default;
		if (_o.BlockCoords != null)
		{
			Offset<IVector2>[] array = new Offset<IVector2>[_o.BlockCoords.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IVector2.Pack(builder, _o.BlockCoords[i]);
			}
			blockCoordsOffset = CreateBlockCoordsVector(builder, array);
		}
		return CreateILevelBuildingGrid(builder, _o.Id, guidOffset, positionOffset, rotationOffset, sizeOffset, blockCoordsOffset);
	}
}
