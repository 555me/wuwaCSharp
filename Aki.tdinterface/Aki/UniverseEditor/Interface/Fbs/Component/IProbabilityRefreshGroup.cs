using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IProbabilityRefreshGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string CheckOccupation
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int RefreshItemsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IProbabilityRefreshGroup GetRootAsIProbabilityRefreshGroup(ByteBuffer _bb)
	{
		return GetRootAsIProbabilityRefreshGroup(_bb, default);
	}

	public static IProbabilityRefreshGroup GetRootAsIProbabilityRefreshGroup(ByteBuffer _bb, IProbabilityRefreshGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProbabilityRefreshGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCheckOccupationBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetCheckOccupationArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public IProbabilityRefreshItem? RefreshItems(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IProbabilityRefreshItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IProbabilityRefreshGroup> CreateIProbabilityRefreshGroup(FlatBufferBuilder builder, StringOffset CheckOccupationOffset = default(StringOffset), VectorOffset RefreshItemsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRefreshItems(builder, RefreshItemsOffset);
		AddCheckOccupation(builder, CheckOccupationOffset);
		return EndIProbabilityRefreshGroup(builder);
	}

	public static void StartIProbabilityRefreshGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCheckOccupation(FlatBufferBuilder builder, StringOffset checkOccupationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, checkOccupationOffset.Value, 0);
	}

	public static void AddRefreshItems(FlatBufferBuilder builder, VectorOffset refreshItemsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, refreshItemsOffset.Value, 0);
	}

	public static VectorOffset CreateRefreshItemsVector(FlatBufferBuilder builder, Offset<IProbabilityRefreshItem>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRefreshItemsVectorBlock(FlatBufferBuilder builder, Offset<IProbabilityRefreshItem>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IProbabilityRefreshItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRefreshItemsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IProbabilityRefreshItem>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IProbabilityRefreshItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRefreshItemsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IProbabilityRefreshItem>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRefreshItemsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IProbabilityRefreshGroup> EndIProbabilityRefreshGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProbabilityRefreshGroup>(builder.EndTable());
	}

	public IProbabilityRefreshGroupT UnPack()
	{
		IProbabilityRefreshGroupT probabilityRefreshGroupT = new IProbabilityRefreshGroupT();
		UnPackTo(probabilityRefreshGroupT);
		return probabilityRefreshGroupT;
	}

	public void UnPackTo(IProbabilityRefreshGroupT _o)
	{
		_o.CheckOccupation = CheckOccupation;
		_o.RefreshItems = new List<IProbabilityRefreshItemT>();
		for (int i = 0; i < RefreshItemsLength; i++)
		{
			_o.RefreshItems.Add(RefreshItems(i).HasValue ? RefreshItems(i).Value.UnPack() : null);
		}
	}

	public static Offset<IProbabilityRefreshGroup> Pack(FlatBufferBuilder builder, IProbabilityRefreshGroupT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset checkOccupationOffset = ((_o.CheckOccupation == null) ? default(StringOffset) : builder.CreateString(_o.CheckOccupation));
		VectorOffset refreshItemsOffset = default;
		if (_o.RefreshItems != null)
		{
			Offset<IProbabilityRefreshItem>[] array = new Offset<IProbabilityRefreshItem>[_o.RefreshItems.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IProbabilityRefreshItem.Pack(builder, _o.RefreshItems[i]);
			}
			refreshItemsOffset = CreateRefreshItemsVector(builder, array);
		}
		return CreateIProbabilityRefreshGroup(builder, checkOccupationOffset, refreshItemsOffset);
	}
}
