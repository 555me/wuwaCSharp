using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonBtOverride : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CommonBtId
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

	public int OverridePlaceholdersLength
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

	public int ClientOverrideDataLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICommonBtOverride GetRootAsICommonBtOverride(ByteBuffer _bb)
	{
		return GetRootAsICommonBtOverride(_bb, default);
	}

	public static ICommonBtOverride GetRootAsICommonBtOverride(ByteBuffer _bb, ICommonBtOverride obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBtOverride __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICommonBtPlaceholder? OverridePlaceholders(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ICommonBtPlaceholder).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ICommonBtClientOverrideData? ClientOverrideData(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(ICommonBtClientOverrideData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ICommonBtOverride> CreateICommonBtOverride(FlatBufferBuilder builder, int CommonBtId = 0, VectorOffset OverridePlaceholdersOffset = default(VectorOffset), VectorOffset ClientOverrideDataOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddClientOverrideData(builder, ClientOverrideDataOffset);
		AddOverridePlaceholders(builder, OverridePlaceholdersOffset);
		AddCommonBtId(builder, CommonBtId);
		return EndICommonBtOverride(builder);
	}

	public static void StartICommonBtOverride(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCommonBtId(FlatBufferBuilder builder, int commonBtId)
	{
		builder.AddInt(0, commonBtId, 0);
	}

	public static void AddOverridePlaceholders(FlatBufferBuilder builder, VectorOffset overridePlaceholdersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, overridePlaceholdersOffset.Value, 0);
	}

	public static VectorOffset CreateOverridePlaceholdersVector(FlatBufferBuilder builder, Offset<ICommonBtPlaceholder>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOverridePlaceholdersVectorBlock(FlatBufferBuilder builder, Offset<ICommonBtPlaceholder>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICommonBtPlaceholder>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOverridePlaceholdersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICommonBtPlaceholder>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICommonBtPlaceholder>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOverridePlaceholdersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICommonBtPlaceholder>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOverridePlaceholdersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddClientOverrideData(FlatBufferBuilder builder, VectorOffset clientOverrideDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, clientOverrideDataOffset.Value, 0);
	}

	public static VectorOffset CreateClientOverrideDataVector(FlatBufferBuilder builder, Offset<ICommonBtClientOverrideData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateClientOverrideDataVectorBlock(FlatBufferBuilder builder, Offset<ICommonBtClientOverrideData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICommonBtClientOverrideData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateClientOverrideDataVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICommonBtClientOverrideData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICommonBtClientOverrideData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateClientOverrideDataVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICommonBtClientOverrideData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartClientOverrideDataVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICommonBtOverride> EndICommonBtOverride(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonBtOverride>(builder.EndTable());
	}

	public ICommonBtOverrideT UnPack()
	{
		ICommonBtOverrideT commonBtOverrideT = new ICommonBtOverrideT();
		UnPackTo(commonBtOverrideT);
		return commonBtOverrideT;
	}

	public void UnPackTo(ICommonBtOverrideT _o)
	{
		_o.CommonBtId = CommonBtId;
		_o.OverridePlaceholders = new List<ICommonBtPlaceholderT>();
		for (int i = 0; i < OverridePlaceholdersLength; i++)
		{
			_o.OverridePlaceholders.Add(OverridePlaceholders(i).HasValue ? OverridePlaceholders(i).Value.UnPack() : null);
		}
		_o.ClientOverrideData = new List<ICommonBtClientOverrideDataT>();
		for (int j = 0; j < ClientOverrideDataLength; j++)
		{
			_o.ClientOverrideData.Add(ClientOverrideData(j).HasValue ? ClientOverrideData(j).Value.UnPack() : null);
		}
	}

	public static Offset<ICommonBtOverride> Pack(FlatBufferBuilder builder, ICommonBtOverrideT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset overridePlaceholdersOffset = default;
		if (_o.OverridePlaceholders != null)
		{
			Offset<ICommonBtPlaceholder>[] array = new Offset<ICommonBtPlaceholder>[_o.OverridePlaceholders.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICommonBtPlaceholder.Pack(builder, _o.OverridePlaceholders[i]);
			}
			overridePlaceholdersOffset = CreateOverridePlaceholdersVector(builder, array);
		}
		VectorOffset clientOverrideDataOffset = default;
		if (_o.ClientOverrideData != null)
		{
			Offset<ICommonBtClientOverrideData>[] array2 = new Offset<ICommonBtClientOverrideData>[_o.ClientOverrideData.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = ICommonBtClientOverrideData.Pack(builder, _o.ClientOverrideData[j]);
			}
			clientOverrideDataOffset = CreateClientOverrideDataVector(builder, array2);
		}
		return CreateICommonBtOverride(builder, _o.CommonBtId, overridePlaceholdersOffset, clientOverrideDataOffset);
	}
}
