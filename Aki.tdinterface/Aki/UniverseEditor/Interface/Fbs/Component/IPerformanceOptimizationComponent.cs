using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPerformanceOptimizationComponent : IFlatbufferObject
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

	public int PerformanceOptimizationListTypeLength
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

	public int PerformanceOptimizationListLength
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

	public static IPerformanceOptimizationComponent GetRootAsIPerformanceOptimizationComponent(ByteBuffer _bb)
	{
		return GetRootAsIPerformanceOptimizationComponent(_bb, default);
	}

	public static IPerformanceOptimizationComponent GetRootAsIPerformanceOptimizationComponent(ByteBuffer _bb, IPerformanceOptimizationComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformanceOptimizationComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TPerformanceOptimizationType PerformanceOptimizationListType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return TPerformanceOptimizationType.NONE;
		}
		return (TPerformanceOptimizationType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TPerformanceOptimizationType> GetPerformanceOptimizationListTypeBytes()
	{
		return __p.__vector_as_span<TPerformanceOptimizationType>(6, 1);
	}

	public TPerformanceOptimizationType[] GetPerformanceOptimizationListTypeArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TPerformanceOptimizationType[] array = new TPerformanceOptimizationType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TPerformanceOptimizationType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? PerformanceOptimizationList<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IPerformanceOptimizationComponent> CreateIPerformanceOptimizationComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset PerformanceOptimizationList_typeOffset = default(VectorOffset), VectorOffset PerformanceOptimizationListOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPerformanceOptimizationList(builder, PerformanceOptimizationListOffset);
		AddPerformanceOptimizationListType(builder, PerformanceOptimizationList_typeOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIPerformanceOptimizationComponent(builder);
	}

	public static void StartIPerformanceOptimizationComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddPerformanceOptimizationListType(FlatBufferBuilder builder, VectorOffset performanceOptimizationListTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, performanceOptimizationListTypeOffset.Value, 0);
	}

	public static VectorOffset CreatePerformanceOptimizationListTypeVector(FlatBufferBuilder builder, TPerformanceOptimizationType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceOptimizationListTypeVectorBlock(FlatBufferBuilder builder, TPerformanceOptimizationType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TPerformanceOptimizationType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceOptimizationListTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TPerformanceOptimizationType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TPerformanceOptimizationType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceOptimizationListTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TPerformanceOptimizationType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPerformanceOptimizationListTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddPerformanceOptimizationList(FlatBufferBuilder builder, VectorOffset performanceOptimizationListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, performanceOptimizationListOffset.Value, 0);
	}

	public static VectorOffset CreatePerformanceOptimizationListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceOptimizationListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceOptimizationListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceOptimizationListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPerformanceOptimizationListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IPerformanceOptimizationComponent> EndIPerformanceOptimizationComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPerformanceOptimizationComponent>(builder.EndTable());
	}

	public IPerformanceOptimizationComponentT UnPack()
	{
		IPerformanceOptimizationComponentT performanceOptimizationComponentT = new IPerformanceOptimizationComponentT();
		UnPackTo(performanceOptimizationComponentT);
		return performanceOptimizationComponentT;
	}

	public void UnPackTo(IPerformanceOptimizationComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.PerformanceOptimizationList = new List<TPerformanceOptimizationTypeUnion>();
		for (int i = 0; i < PerformanceOptimizationListLength; i++)
		{
			TPerformanceOptimizationTypeUnion tPerformanceOptimizationTypeUnion = new TPerformanceOptimizationTypeUnion();
			tPerformanceOptimizationTypeUnion.Type = PerformanceOptimizationListType(i);
			switch (PerformanceOptimizationListType(i))
			{
			case TPerformanceOptimizationType.IDamageTextOptimizationConfig:
				tPerformanceOptimizationTypeUnion.Value = (this.PerformanceOptimizationList<IDamageTextOptimizationConfig>(i).HasValue ? this.PerformanceOptimizationList<IDamageTextOptimizationConfig>(i).Value.UnPack() : null);
				break;
			case TPerformanceOptimizationType.IPlaneMovementOptimizationConfig:
				tPerformanceOptimizationTypeUnion.Value = (this.PerformanceOptimizationList<IPlaneMovementOptimizationConfig>(i).HasValue ? this.PerformanceOptimizationList<IPlaneMovementOptimizationConfig>(i).Value.UnPack() : null);
				break;
			}
			_o.PerformanceOptimizationList.Add(tPerformanceOptimizationTypeUnion);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IPerformanceOptimizationComponent> Pack(FlatBufferBuilder builder, IPerformanceOptimizationComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset performanceOptimizationList_typeOffset = default;
		if (_o.PerformanceOptimizationList != null)
		{
			TPerformanceOptimizationType[] array = new TPerformanceOptimizationType[_o.PerformanceOptimizationList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.PerformanceOptimizationList[i].Type;
			}
			performanceOptimizationList_typeOffset = CreatePerformanceOptimizationListTypeVector(builder, array);
		}
		VectorOffset performanceOptimizationListOffset = default;
		if (_o.PerformanceOptimizationList != null)
		{
			int[] array2 = new int[_o.PerformanceOptimizationList.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TPerformanceOptimizationTypeUnion.Pack(builder, _o.PerformanceOptimizationList[j]);
			}
			performanceOptimizationListOffset = CreatePerformanceOptimizationListVector(builder, array2);
		}
		return CreateIPerformanceOptimizationComponent(builder, _o.Disabled, performanceOptimizationList_typeOffset, performanceOptimizationListOffset, _o.NullMask);
	}
}
