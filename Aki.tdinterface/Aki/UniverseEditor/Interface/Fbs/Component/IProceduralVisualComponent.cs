using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IProceduralVisualComponent : IFlatbufferObject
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

	public int ConfigsTypeLength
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

	public int ConfigsLength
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

	public static IProceduralVisualComponent GetRootAsIProceduralVisualComponent(ByteBuffer _bb)
	{
		return GetRootAsIProceduralVisualComponent(_bb, default);
	}

	public static IProceduralVisualComponent GetRootAsIProceduralVisualComponent(ByteBuffer _bb, IProceduralVisualComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProceduralVisualComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TProceduralVisual ConfigsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return TProceduralVisual.NONE;
		}
		return (TProceduralVisual)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TProceduralVisual> GetConfigsTypeBytes()
	{
		return __p.__vector_as_span<TProceduralVisual>(6, 1);
	}

	public TProceduralVisual[] GetConfigsTypeArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TProceduralVisual[] array = new TProceduralVisual[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TProceduralVisual)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Configs<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IProceduralVisualComponent> CreateIProceduralVisualComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset Configs_typeOffset = default(VectorOffset), VectorOffset ConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddConfigs(builder, ConfigsOffset);
		AddConfigsType(builder, Configs_typeOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIProceduralVisualComponent(builder);
	}

	public static void StartIProceduralVisualComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddConfigsType(FlatBufferBuilder builder, VectorOffset configsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, configsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateConfigsTypeVector(FlatBufferBuilder builder, TProceduralVisual[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsTypeVectorBlock(FlatBufferBuilder builder, TProceduralVisual[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TProceduralVisual>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TProceduralVisual> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TProceduralVisual>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TProceduralVisual>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConfigsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddConfigs(FlatBufferBuilder builder, VectorOffset configsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, configsOffset.Value, 0);
	}

	public static VectorOffset CreateConfigsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IProceduralVisualComponent> EndIProceduralVisualComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProceduralVisualComponent>(builder.EndTable());
	}

	public IProceduralVisualComponentT UnPack()
	{
		IProceduralVisualComponentT proceduralVisualComponentT = new IProceduralVisualComponentT();
		UnPackTo(proceduralVisualComponentT);
		return proceduralVisualComponentT;
	}

	public void UnPackTo(IProceduralVisualComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Configs = new List<TProceduralVisualUnion>();
		for (int i = 0; i < ConfigsLength; i++)
		{
			TProceduralVisualUnion tProceduralVisualUnion = new TProceduralVisualUnion();
			tProceduralVisualUnion.Type = ConfigsType(i);
			switch (ConfigsType(i))
			{
			case TProceduralVisual.IProceduralVisualLookAt:
				tProceduralVisualUnion.Value = (this.Configs<IProceduralVisualLookAt>(i).HasValue ? this.Configs<IProceduralVisualLookAt>(i).Value.UnPack() : null);
				break;
			case TProceduralVisual.ISearchlightRotate:
				tProceduralVisualUnion.Value = (this.Configs<ISearchlightRotate>(i).HasValue ? this.Configs<ISearchlightRotate>(i).Value.UnPack() : null);
				break;
			}
			_o.Configs.Add(tProceduralVisualUnion);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IProceduralVisualComponent> Pack(FlatBufferBuilder builder, IProceduralVisualComponentT _o)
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
		VectorOffset configs_typeOffset = default;
		if (_o.Configs != null)
		{
			TProceduralVisual[] array = new TProceduralVisual[_o.Configs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Configs[i].Type;
			}
			configs_typeOffset = CreateConfigsTypeVector(builder, array);
		}
		VectorOffset configsOffset = default;
		if (_o.Configs != null)
		{
			int[] array2 = new int[_o.Configs.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TProceduralVisualUnion.Pack(builder, _o.Configs[j]);
			}
			configsOffset = CreateConfigsVector(builder, array2);
		}
		return CreateIProceduralVisualComponent(builder, _o.Disabled, configs_typeOffset, configsOffset, _o.NullMask);
	}
}
