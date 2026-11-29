using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPointAkEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAkEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAkEventType.Point;
			}
			return (EAkEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PointIdsLength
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

	public bool UseListenerCone
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool EnableOcclusion
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static IPointAkEvent GetRootAsIPointAkEvent(ByteBuffer _bb)
	{
		return GetRootAsIPointAkEvent(_bb, default);
	}

	public static IPointAkEvent GetRootAsIPointAkEvent(ByteBuffer _bb, IPointAkEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPointAkEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PointIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPointIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetPointIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IPointAkEvent> CreateIPointAkEvent(FlatBufferBuilder builder, EAkEventType Type = EAkEventType.Point, VectorOffset PointIdsOffset = default(VectorOffset), bool UseListenerCone = false, bool EnableOcclusion = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddPointIds(builder, PointIdsOffset);
		AddNullMask(builder, NullMask);
		AddEnableOcclusion(builder, EnableOcclusion);
		AddUseListenerCone(builder, UseListenerCone);
		AddType(builder, Type);
		return EndIPointAkEvent(builder);
	}

	public static void StartIPointAkEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EAkEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPointIds(FlatBufferBuilder builder, VectorOffset pointIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pointIdsOffset.Value, 0);
	}

	public static VectorOffset CreatePointIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddUseListenerCone(FlatBufferBuilder builder, bool useListenerCone)
	{
		builder.AddBool(2, useListenerCone, false);
	}

	public static void AddEnableOcclusion(FlatBufferBuilder builder, bool enableOcclusion)
	{
		builder.AddBool(3, enableOcclusion, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPointAkEvent> EndIPointAkEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPointAkEvent>(builder.EndTable());
	}

	public IPointAkEventT UnPack()
	{
		IPointAkEventT pointAkEventT = new IPointAkEventT();
		UnPackTo(pointAkEventT);
		return pointAkEventT;
	}

	public void UnPackTo(IPointAkEventT _o)
	{
		_o.Type = Type;
		_o.PointIds = new List<int>();
		for (int i = 0; i < PointIdsLength; i++)
		{
			_o.PointIds.Add(PointIds(i));
		}
		_o.UseListenerCone = UseListenerCone;
		_o.EnableOcclusion = EnableOcclusion;
		_o.NullMask = NullMask;
	}

	public static Offset<IPointAkEvent> Pack(FlatBufferBuilder builder, IPointAkEventT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset pointIdsOffset = default;
		if (_o.PointIds != null)
		{
			int[] data = _o.PointIds.ToArray();
			pointIdsOffset = CreatePointIdsVector(builder, data);
		}
		return CreateIPointAkEvent(builder, _o.Type, pointIdsOffset, _o.UseListenerCone, _o.EnableOcclusion, _o.NullMask);
	}
}
