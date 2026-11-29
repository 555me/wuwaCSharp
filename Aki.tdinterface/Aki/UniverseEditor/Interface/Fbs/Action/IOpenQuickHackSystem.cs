using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenQuickHackSystem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int DeviceId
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

	public int EntitiesLength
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

	public IOpenQuickHackCameraConfig? CameraConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IOpenQuickHackCameraConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IOpenQuickHackSystem GetRootAsIOpenQuickHackSystem(ByteBuffer _bb)
	{
		return GetRootAsIOpenQuickHackSystem(_bb, default);
	}

	public static IOpenQuickHackSystem GetRootAsIOpenQuickHackSystem(ByteBuffer _bb, IOpenQuickHackSystem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenQuickHackSystem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Entities(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntitiesBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetEntitiesArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IOpenQuickHackSystem> CreateIOpenQuickHackSystem(FlatBufferBuilder builder, int DeviceId = 0, VectorOffset EntitiesOffset = default(VectorOffset), Offset<IOpenQuickHackCameraConfig> CameraConfigOffset = default(Offset<IOpenQuickHackCameraConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCameraConfig(builder, CameraConfigOffset);
		AddEntities(builder, EntitiesOffset);
		AddDeviceId(builder, DeviceId);
		AddNullMask(builder, NullMask);
		return EndIOpenQuickHackSystem(builder);
	}

	public static void StartIOpenQuickHackSystem(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDeviceId(FlatBufferBuilder builder, int deviceId)
	{
		builder.AddInt(0, deviceId, 0);
	}

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, entitiesOffset.Value, 0);
	}

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCameraConfig(FlatBufferBuilder builder, Offset<IOpenQuickHackCameraConfig> cameraConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, cameraConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IOpenQuickHackSystem> EndIOpenQuickHackSystem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenQuickHackSystem>(builder.EndTable());
	}

	public IOpenQuickHackSystemT UnPack()
	{
		IOpenQuickHackSystemT openQuickHackSystemT = new IOpenQuickHackSystemT();
		UnPackTo(openQuickHackSystemT);
		return openQuickHackSystemT;
	}

	public void UnPackTo(IOpenQuickHackSystemT _o)
	{
		_o.DeviceId = DeviceId;
		_o.Entities = new List<int>();
		for (int i = 0; i < EntitiesLength; i++)
		{
			_o.Entities.Add(Entities(i));
		}
		_o.CameraConfig = (CameraConfig.HasValue ? CameraConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IOpenQuickHackSystem> Pack(FlatBufferBuilder builder, IOpenQuickHackSystemT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset entitiesOffset = default;
		if (_o.Entities != null)
		{
			int[] data = _o.Entities.ToArray();
			entitiesOffset = CreateEntitiesVector(builder, data);
		}
		Offset<IOpenQuickHackCameraConfig> cameraConfigOffset = ((_o.CameraConfig == null) ? default(Offset<IOpenQuickHackCameraConfig>) : IOpenQuickHackCameraConfig.Pack(builder, _o.CameraConfig));
		return CreateIOpenQuickHackSystem(builder, _o.DeviceId, entitiesOffset, cameraConfigOffset, _o.NullMask);
	}
}
