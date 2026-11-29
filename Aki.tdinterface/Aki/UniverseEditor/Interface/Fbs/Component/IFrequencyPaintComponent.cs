using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFrequencyPaintComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool EnableGuide
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int RangesTypeLength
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

	public int RangesLength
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

	public int PaintConfigsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IFrequencyPaintComponent GetRootAsIFrequencyPaintComponent(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyPaintComponent(_bb, default);
	}

	public static IFrequencyPaintComponent GetRootAsIFrequencyPaintComponent(ByteBuffer _bb, IFrequencyPaintComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyPaintComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TFrequencyPaintRange RangesType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TFrequencyPaintRange.NONE;
		}
		return (TFrequencyPaintRange)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TFrequencyPaintRange> GetRangesTypeBytes()
	{
		return __p.__vector_as_span<TFrequencyPaintRange>(8, 1);
	}

	public TFrequencyPaintRange[] GetRangesTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TFrequencyPaintRange[] array = new TFrequencyPaintRange[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TFrequencyPaintRange)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Ranges<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public IFrequencyPaintConfig? PaintConfigs(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IFrequencyPaintConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFrequencyPaintComponent> CreateIFrequencyPaintComponent(FlatBufferBuilder builder, bool Disabled = false, bool EnableGuide = false, VectorOffset Ranges_typeOffset = default(VectorOffset), VectorOffset RangesOffset = default(VectorOffset), VectorOffset PaintConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddPaintConfigs(builder, PaintConfigsOffset);
		AddRanges(builder, RangesOffset);
		AddRangesType(builder, Ranges_typeOffset);
		AddNullMask(builder, NullMask);
		AddEnableGuide(builder, EnableGuide);
		AddDisabled(builder, Disabled);
		return EndIFrequencyPaintComponent(builder);
	}

	public static void StartIFrequencyPaintComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddEnableGuide(FlatBufferBuilder builder, bool enableGuide)
	{
		builder.AddBool(1, enableGuide, false);
	}

	public static void AddRangesType(FlatBufferBuilder builder, VectorOffset rangesTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rangesTypeOffset.Value, 0);
	}

	public static VectorOffset CreateRangesTypeVector(FlatBufferBuilder builder, TFrequencyPaintRange[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRangesTypeVectorBlock(FlatBufferBuilder builder, TFrequencyPaintRange[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TFrequencyPaintRange>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangesTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TFrequencyPaintRange> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TFrequencyPaintRange>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangesTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TFrequencyPaintRange>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRangesTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddRanges(FlatBufferBuilder builder, VectorOffset rangesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rangesOffset.Value, 0);
	}

	public static VectorOffset CreateRangesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRangesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRangesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPaintConfigs(FlatBufferBuilder builder, VectorOffset paintConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, paintConfigsOffset.Value, 0);
	}

	public static VectorOffset CreatePaintConfigsVector(FlatBufferBuilder builder, Offset<IFrequencyPaintConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePaintConfigsVectorBlock(FlatBufferBuilder builder, Offset<IFrequencyPaintConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFrequencyPaintConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePaintConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFrequencyPaintConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFrequencyPaintConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePaintConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFrequencyPaintConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPaintConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IFrequencyPaintComponent> EndIFrequencyPaintComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFrequencyPaintComponent>(builder.EndTable());
	}

	public IFrequencyPaintComponentT UnPack()
	{
		IFrequencyPaintComponentT frequencyPaintComponentT = new IFrequencyPaintComponentT();
		UnPackTo(frequencyPaintComponentT);
		return frequencyPaintComponentT;
	}

	public void UnPackTo(IFrequencyPaintComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.EnableGuide = EnableGuide;
		_o.Ranges = new List<TFrequencyPaintRangeUnion>();
		for (int i = 0; i < RangesLength; i++)
		{
			TFrequencyPaintRangeUnion tFrequencyPaintRangeUnion = new TFrequencyPaintRangeUnion();
			tFrequencyPaintRangeUnion.Type = RangesType(i);
			switch (RangesType(i))
			{
			case TFrequencyPaintRange.Aki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape:
				tFrequencyPaintRangeUnion.Value = (this.Ranges<IBoxTriggerShape>(i).HasValue ? this.Ranges<IBoxTriggerShape>(i).Value.UnPack() : null);
				break;
			case TFrequencyPaintRange.Aki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape:
				tFrequencyPaintRangeUnion.Value = (this.Ranges<ISphereTriggerShape>(i).HasValue ? this.Ranges<ISphereTriggerShape>(i).Value.UnPack() : null);
				break;
			}
			_o.Ranges.Add(tFrequencyPaintRangeUnion);
		}
		_o.PaintConfigs = new List<IFrequencyPaintConfigT>();
		for (int j = 0; j < PaintConfigsLength; j++)
		{
			_o.PaintConfigs.Add(PaintConfigs(j).HasValue ? PaintConfigs(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IFrequencyPaintComponent> Pack(FlatBufferBuilder builder, IFrequencyPaintComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset ranges_typeOffset = default;
		if (_o.Ranges != null)
		{
			TFrequencyPaintRange[] array = new TFrequencyPaintRange[_o.Ranges.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Ranges[i].Type;
			}
			ranges_typeOffset = CreateRangesTypeVector(builder, array);
		}
		VectorOffset rangesOffset = default;
		if (_o.Ranges != null)
		{
			int[] array2 = new int[_o.Ranges.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TFrequencyPaintRangeUnion.Pack(builder, _o.Ranges[j]);
			}
			rangesOffset = CreateRangesVector(builder, array2);
		}
		VectorOffset paintConfigsOffset = default;
		if (_o.PaintConfigs != null)
		{
			Offset<IFrequencyPaintConfig>[] array3 = new Offset<IFrequencyPaintConfig>[_o.PaintConfigs.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IFrequencyPaintConfig.Pack(builder, _o.PaintConfigs[k]);
			}
			paintConfigsOffset = CreatePaintConfigsVector(builder, array3);
		}
		return CreateIFrequencyPaintComponent(builder, _o.Disabled, _o.EnableGuide, ranges_typeOffset, rangesOffset, paintConfigsOffset, _o.NullMask);
	}
}
