using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConnectorPathAdvanceVasePlantVisual : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConnectorPathAdvanceVisualType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConnectorPathAdvanceVisualType.VasePlant;
			}
			return (EConnectorPathAdvanceVisualType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float ScatterWidth
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ScatterDensity
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Scale
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool SnapToSurface
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int PathRtListLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IConnectorPathAdvanceVasePlantVisual GetRootAsIConnectorPathAdvanceVasePlantVisual(ByteBuffer _bb)
	{
		return GetRootAsIConnectorPathAdvanceVasePlantVisual(_bb, default);
	}

	public static IConnectorPathAdvanceVasePlantVisual GetRootAsIConnectorPathAdvanceVasePlantVisual(ByteBuffer _bb, IConnectorPathAdvanceVasePlantVisual obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConnectorPathAdvanceVasePlantVisual __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string PathRtList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IConnectorPathAdvanceVasePlantVisual> CreateIConnectorPathAdvanceVasePlantVisual(FlatBufferBuilder builder, EConnectorPathAdvanceVisualType Type = EConnectorPathAdvanceVisualType.VasePlant, float ScatterWidth = 0f, float ScatterDensity = 0f, float Scale = 0f, bool SnapToSurface = false, VectorOffset PathRtListOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddPathRtList(builder, PathRtListOffset);
		AddScale(builder, Scale);
		AddScatterDensity(builder, ScatterDensity);
		AddScatterWidth(builder, ScatterWidth);
		AddNullMask(builder, NullMask);
		AddSnapToSurface(builder, SnapToSurface);
		AddType(builder, Type);
		return EndIConnectorPathAdvanceVasePlantVisual(builder);
	}

	public static void StartIConnectorPathAdvanceVasePlantVisual(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EConnectorPathAdvanceVisualType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddScatterWidth(FlatBufferBuilder builder, float scatterWidth)
	{
		builder.AddFloat(1, scatterWidth, 0.0);
	}

	public static void AddScatterDensity(FlatBufferBuilder builder, float scatterDensity)
	{
		builder.AddFloat(2, scatterDensity, 0.0);
	}

	public static void AddScale(FlatBufferBuilder builder, float scale)
	{
		builder.AddFloat(3, scale, 0.0);
	}

	public static void AddSnapToSurface(FlatBufferBuilder builder, bool snapToSurface)
	{
		builder.AddBool(4, snapToSurface, false);
	}

	public static void AddPathRtList(FlatBufferBuilder builder, VectorOffset pathRtListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, pathRtListOffset.Value, 0);
	}

	public static VectorOffset CreatePathRtListVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePathRtListVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePathRtListVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePathRtListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPathRtListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IConnectorPathAdvanceVasePlantVisual> EndIConnectorPathAdvanceVasePlantVisual(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConnectorPathAdvanceVasePlantVisual>(builder.EndTable());
	}

	public IConnectorPathAdvanceVasePlantVisualT UnPack()
	{
		IConnectorPathAdvanceVasePlantVisualT connectorPathAdvanceVasePlantVisualT = new IConnectorPathAdvanceVasePlantVisualT();
		UnPackTo(connectorPathAdvanceVasePlantVisualT);
		return connectorPathAdvanceVasePlantVisualT;
	}

	public void UnPackTo(IConnectorPathAdvanceVasePlantVisualT _o)
	{
		_o.Type = Type;
		_o.ScatterWidth = ScatterWidth;
		_o.ScatterDensity = ScatterDensity;
		_o.Scale = Scale;
		_o.SnapToSurface = SnapToSurface;
		_o.PathRtList = new List<string>();
		for (int i = 0; i < PathRtListLength; i++)
		{
			_o.PathRtList.Add(PathRtList(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IConnectorPathAdvanceVasePlantVisual> Pack(FlatBufferBuilder builder, IConnectorPathAdvanceVasePlantVisualT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset pathRtListOffset = default;
		if (_o.PathRtList != null)
		{
			StringOffset[] array = new StringOffset[_o.PathRtList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.PathRtList[i]);
			}
			pathRtListOffset = CreatePathRtListVector(builder, array);
		}
		return CreateIConnectorPathAdvanceVasePlantVisual(builder, _o.Type, _o.ScatterWidth, _o.ScatterDensity, _o.Scale, _o.SnapToSurface, pathRtListOffset, _o.NullMask);
	}
}
