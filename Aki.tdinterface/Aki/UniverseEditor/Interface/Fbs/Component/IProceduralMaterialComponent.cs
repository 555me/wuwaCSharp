using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IProceduralMaterialComponent : IFlatbufferObject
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

	public int ProceduralMaterialConfigsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IProceduralMaterialComponent GetRootAsIProceduralMaterialComponent(ByteBuffer _bb)
	{
		return GetRootAsIProceduralMaterialComponent(_bb, default);
	}

	public static IProceduralMaterialComponent GetRootAsIProceduralMaterialComponent(ByteBuffer _bb, IProceduralMaterialComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProceduralMaterialComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICustomPrimitiveDataConfig? ProceduralMaterialConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ICustomPrimitiveDataConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IProceduralMaterialComponent> CreateIProceduralMaterialComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset ProceduralMaterialConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddProceduralMaterialConfigs(builder, ProceduralMaterialConfigsOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIProceduralMaterialComponent(builder);
	}

	public static void StartIProceduralMaterialComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddProceduralMaterialConfigs(FlatBufferBuilder builder, VectorOffset proceduralMaterialConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, proceduralMaterialConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateProceduralMaterialConfigsVector(FlatBufferBuilder builder, Offset<ICustomPrimitiveDataConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateProceduralMaterialConfigsVectorBlock(FlatBufferBuilder builder, Offset<ICustomPrimitiveDataConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICustomPrimitiveDataConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateProceduralMaterialConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICustomPrimitiveDataConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICustomPrimitiveDataConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateProceduralMaterialConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICustomPrimitiveDataConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartProceduralMaterialConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IProceduralMaterialComponent> EndIProceduralMaterialComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProceduralMaterialComponent>(builder.EndTable());
	}

	public IProceduralMaterialComponentT UnPack()
	{
		IProceduralMaterialComponentT proceduralMaterialComponentT = new IProceduralMaterialComponentT();
		UnPackTo(proceduralMaterialComponentT);
		return proceduralMaterialComponentT;
	}

	public void UnPackTo(IProceduralMaterialComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ProceduralMaterialConfigs = new List<ICustomPrimitiveDataConfigT>();
		for (int i = 0; i < ProceduralMaterialConfigsLength; i++)
		{
			_o.ProceduralMaterialConfigs.Add(ProceduralMaterialConfigs(i).HasValue ? ProceduralMaterialConfigs(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IProceduralMaterialComponent> Pack(FlatBufferBuilder builder, IProceduralMaterialComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset proceduralMaterialConfigsOffset = default;
		if (_o.ProceduralMaterialConfigs != null)
		{
			Offset<ICustomPrimitiveDataConfig>[] array = new Offset<ICustomPrimitiveDataConfig>[_o.ProceduralMaterialConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICustomPrimitiveDataConfig.Pack(builder, _o.ProceduralMaterialConfigs[i]);
			}
			proceduralMaterialConfigsOffset = CreateProceduralMaterialConfigsVector(builder, array);
		}
		return CreateIProceduralMaterialComponent(builder, _o.Disabled, proceduralMaterialConfigsOffset, _o.NullMask);
	}
}
