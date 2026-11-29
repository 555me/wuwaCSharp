using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEffectSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineType.Common;
			}
			return (ESplineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Effect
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

	public TEffectSplineCreateOption CreateOptionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TEffectSplineCreateOption.NONE;
			}
			return (TEffectSplineCreateOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PointsLength
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IEffectSpline GetRootAsIEffectSpline(ByteBuffer _bb)
	{
		return GetRootAsIEffectSpline(_bb, default);
	}

	public static IEffectSpline GetRootAsIEffectSpline(ByteBuffer _bb, IEffectSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEffectSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEffectArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? CreateOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEffectSplineEquidistantPointMode CreateOptionAsIEffectSplineEquidistantPointMode()
	{
		return this.CreateOption<IEffectSplineEquidistantPointMode>().Value;
	}

	public IEffectSplineWholeLineMode CreateOptionAsIEffectSplineWholeLineMode()
	{
		return this.CreateOption<IEffectSplineWholeLineMode>().Value;
	}

	public ICommonSplinePoint? Points(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(ICommonSplinePoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEffectSpline> CreateIEffectSpline(FlatBufferBuilder builder, ESplineType Type = ESplineType.Common, StringOffset EffectOffset = default(StringOffset), TEffectSplineCreateOption CreateOption_type = TEffectSplineCreateOption.NONE, int CreateOptionOffset = 0, VectorOffset PointsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddPoints(builder, PointsOffset);
		AddCreateOption(builder, CreateOptionOffset);
		AddEffect(builder, EffectOffset);
		AddCreateOptionType(builder, CreateOption_type);
		AddType(builder, Type);
		return EndIEffectSpline(builder);
	}

	public static void StartIEffectSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEffect(FlatBufferBuilder builder, StringOffset effectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectOffset.Value, 0);
	}

	public static void AddCreateOptionType(FlatBufferBuilder builder, TEffectSplineCreateOption createOptionType)
	{
		builder.AddByte(2, (byte)createOptionType, (byte)0);
	}

	public static void AddCreateOption(FlatBufferBuilder builder, int createOptionOffset)
	{
		builder.AddOffset(3, createOptionOffset, 0);
	}

	public static void AddPoints(FlatBufferBuilder builder, VectorOffset pointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, pointsOffset.Value, 0);
	}

	public static VectorOffset CreatePointsVector(FlatBufferBuilder builder, Offset<ICommonSplinePoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, Offset<ICommonSplinePoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICommonSplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICommonSplinePoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICommonSplinePoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICommonSplinePoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEffectSpline> EndIEffectSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEffectSpline>(builder.EndTable());
	}

	public IEffectSplineT UnPack()
	{
		IEffectSplineT effectSplineT = new IEffectSplineT();
		UnPackTo(effectSplineT);
		return effectSplineT;
	}

	public void UnPackTo(IEffectSplineT _o)
	{
		_o.Type = Type;
		_o.Effect = Effect;
		_o.CreateOption = new TEffectSplineCreateOptionUnion();
		_o.CreateOption.Type = CreateOptionType;
		switch (CreateOptionType)
		{
		case TEffectSplineCreateOption.IEffectSplineEquidistantPointMode:
			_o.CreateOption.Value = (this.CreateOption<IEffectSplineEquidistantPointMode>().HasValue ? this.CreateOption<IEffectSplineEquidistantPointMode>().Value.UnPack() : null);
			break;
		case TEffectSplineCreateOption.IEffectSplineWholeLineMode:
			_o.CreateOption.Value = (this.CreateOption<IEffectSplineWholeLineMode>().HasValue ? this.CreateOption<IEffectSplineWholeLineMode>().Value.UnPack() : null);
			break;
		}
		_o.Points = new List<ICommonSplinePointT>();
		for (int i = 0; i < PointsLength; i++)
		{
			_o.Points.Add(Points(i).HasValue ? Points(i).Value.UnPack() : null);
		}
	}

	public static Offset<IEffectSpline> Pack(FlatBufferBuilder builder, IEffectSplineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset effectOffset = ((_o.Effect == null) ? default(StringOffset) : builder.CreateString(_o.Effect));
		TEffectSplineCreateOption createOption_type = ((_o.CreateOption != null) ? _o.CreateOption.Type : TEffectSplineCreateOption.NONE);
		int createOptionOffset = ((_o.CreateOption != null) ? TEffectSplineCreateOptionUnion.Pack(builder, _o.CreateOption) : 0);
		VectorOffset pointsOffset = default;
		if (_o.Points != null)
		{
			Offset<ICommonSplinePoint>[] array = new Offset<ICommonSplinePoint>[_o.Points.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICommonSplinePoint.Pack(builder, _o.Points[i]);
			}
			pointsOffset = CreatePointsVector(builder, array);
		}
		return CreateIEffectSpline(builder, _o.Type, effectOffset, createOption_type, createOptionOffset, pointsOffset);
	}
}
