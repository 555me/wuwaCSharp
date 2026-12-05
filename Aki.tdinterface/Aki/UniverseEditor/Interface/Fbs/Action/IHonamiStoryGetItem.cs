using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHonamiStoryGetItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActivityId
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

	public int ItemIdLength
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

	public static IHonamiStoryGetItem GetRootAsIHonamiStoryGetItem(ByteBuffer _bb)
	{
		return GetRootAsIHonamiStoryGetItem(_bb, default);
	}

	public static IHonamiStoryGetItem GetRootAsIHonamiStoryGetItem(ByteBuffer _bb, IHonamiStoryGetItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHonamiStoryGetItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ItemId(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemIdBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetItemIdArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IHonamiStoryGetItem> CreateIHonamiStoryGetItem(FlatBufferBuilder builder, int ActivityId = 0, VectorOffset ItemIdOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddItemId(builder, ItemIdOffset);
		AddActivityId(builder, ActivityId);
		return EndIHonamiStoryGetItem(builder);
	}

	public static void StartIHonamiStoryGetItem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddActivityId(FlatBufferBuilder builder, int activityId)
	{
		builder.AddInt(0, activityId, 0);
	}

	public static void AddItemId(FlatBufferBuilder builder, VectorOffset itemIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, itemIdOffset.Value, 0);
	}

	public static VectorOffset CreateItemIdVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateItemIdVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemIdVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemIdVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartItemIdVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IHonamiStoryGetItem> EndIHonamiStoryGetItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHonamiStoryGetItem>(builder.EndTable());
	}

	public IHonamiStoryGetItemT UnPack()
	{
		IHonamiStoryGetItemT honamiStoryGetItemT = new IHonamiStoryGetItemT();
		UnPackTo(honamiStoryGetItemT);
		return honamiStoryGetItemT;
	}

	public void UnPackTo(IHonamiStoryGetItemT _o)
	{
		_o.ActivityId = ActivityId;
		_o.ItemId = new List<int>();
		for (int i = 0; i < ItemIdLength; i++)
		{
			_o.ItemId.Add(ItemId(i));
		}
	}

	public static Offset<IHonamiStoryGetItem> Pack(FlatBufferBuilder builder, IHonamiStoryGetItemT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset itemIdOffset = default;
		if (_o.ItemId != null)
		{
			int[] data = _o.ItemId.ToArray();
			itemIdOffset = CreateItemIdVector(builder, data);
		}
		return CreateIHonamiStoryGetItem(builder, _o.ActivityId, itemIdOffset);
	}
}
