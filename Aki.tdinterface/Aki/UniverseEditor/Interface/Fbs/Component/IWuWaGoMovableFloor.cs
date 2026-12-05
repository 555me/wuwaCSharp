using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoMovableFloor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWuWaGoEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return (EWuWaGoEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IWuWaGoGridLinkData? LinkData
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IWuWaGoGridLinkData).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public IWuWaGoGridLinkData? GearLinkData
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IWuWaGoGridLinkData).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public int MoveDataLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWuWaGoMovableFloor GetRootAsIWuWaGoMovableFloor(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoMovableFloor(_bb, default);
	}

	public static IWuWaGoMovableFloor GetRootAsIWuWaGoMovableFloor(ByteBuffer _bb, IWuWaGoMovableFloor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoMovableFloor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IWuWaGoMovableGridStatePos? MoveData(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IWuWaGoMovableGridStatePos).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IWuWaGoMovableFloor> CreateIWuWaGoMovableFloor(FlatBufferBuilder builder, EWuWaGoEntityType Type = EWuWaGoEntityType.LevelCenter, IWuWaGoGridLinkDataT LinkData = null, IWuWaGoGridLinkDataT GearLinkData = null, VectorOffset MoveDataOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMoveData(builder, MoveDataOffset);
		AddGearLinkData(builder, IWuWaGoGridLinkData.Pack(builder, GearLinkData));
		AddLinkData(builder, IWuWaGoGridLinkData.Pack(builder, LinkData));
		AddType(builder, Type);
		return EndIWuWaGoMovableFloor(builder);
	}

	public static void StartIWuWaGoMovableFloor(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EWuWaGoEntityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLinkData(FlatBufferBuilder builder, Offset<IWuWaGoGridLinkData> linkDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddStruct(1, linkDataOffset.Value, 0);
	}

	public static void AddGearLinkData(FlatBufferBuilder builder, Offset<IWuWaGoGridLinkData> gearLinkDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddStruct(2, gearLinkDataOffset.Value, 0);
	}

	public static void AddMoveData(FlatBufferBuilder builder, VectorOffset moveDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, moveDataOffset.Value, 0);
	}

	public static VectorOffset CreateMoveDataVector(FlatBufferBuilder builder, Offset<IWuWaGoMovableGridStatePos>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMoveDataVectorBlock(FlatBufferBuilder builder, Offset<IWuWaGoMovableGridStatePos>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IWuWaGoMovableGridStatePos>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMoveDataVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IWuWaGoMovableGridStatePos>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IWuWaGoMovableGridStatePos>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMoveDataVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IWuWaGoMovableGridStatePos>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMoveDataVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IWuWaGoMovableFloor> EndIWuWaGoMovableFloor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoMovableFloor>(builder.EndTable());
	}

	public IWuWaGoMovableFloorT UnPack()
	{
		IWuWaGoMovableFloorT wuWaGoMovableFloorT = new IWuWaGoMovableFloorT();
		UnPackTo(wuWaGoMovableFloorT);
		return wuWaGoMovableFloorT;
	}

	public void UnPackTo(IWuWaGoMovableFloorT _o)
	{
		_o.Type = Type;
		_o.LinkData = (LinkData.HasValue ? LinkData.Value.UnPack() : null);
		_o.GearLinkData = (GearLinkData.HasValue ? GearLinkData.Value.UnPack() : null);
		_o.MoveData = new List<IWuWaGoMovableGridStatePosT>();
		for (int i = 0; i < MoveDataLength; i++)
		{
			_o.MoveData.Add(MoveData(i).HasValue ? MoveData(i).Value.UnPack() : null);
		}
	}

	public static Offset<IWuWaGoMovableFloor> Pack(FlatBufferBuilder builder, IWuWaGoMovableFloorT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset moveDataOffset = default;
		if (_o.MoveData != null)
		{
			Offset<IWuWaGoMovableGridStatePos>[] array = new Offset<IWuWaGoMovableGridStatePos>[_o.MoveData.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IWuWaGoMovableGridStatePos.Pack(builder, _o.MoveData[i]);
			}
			moveDataOffset = CreateMoveDataVector(builder, array);
		}
		return CreateIWuWaGoMovableFloor(builder, _o.Type, _o.LinkData, _o.GearLinkData, moveDataOffset);
	}
}
