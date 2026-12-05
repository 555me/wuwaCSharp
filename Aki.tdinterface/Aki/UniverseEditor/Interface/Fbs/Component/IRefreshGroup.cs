using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRefreshGroup : IFlatbufferObject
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

	public int RefreshInterval
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool DelayRefresh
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

	public int EntityIdListLength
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

	public ICylinder? IsUesCylinder
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ICylinder).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IRefreshGroup GetRootAsIRefreshGroup(ByteBuffer _bb)
	{
		return GetRootAsIRefreshGroup(_bb, default);
	}

	public static IRefreshGroup GetRootAsIRefreshGroup(ByteBuffer _bb, IRefreshGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRefreshGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EntityIdList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityIdListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetEntityIdListArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<IRefreshGroup> CreateIRefreshGroup(FlatBufferBuilder builder, bool Disabled = false, int RefreshInterval = 0, bool DelayRefresh = false, VectorOffset EntityIdListOffset = default(VectorOffset), Offset<ICylinder> IsUesCylinderOffset = default(Offset<ICylinder>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddIsUesCylinder(builder, IsUesCylinderOffset);
		AddEntityIdList(builder, EntityIdListOffset);
		AddRefreshInterval(builder, RefreshInterval);
		AddNullMask(builder, NullMask);
		AddDelayRefresh(builder, DelayRefresh);
		AddDisabled(builder, Disabled);
		return EndIRefreshGroup(builder);
	}

	public static void StartIRefreshGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddRefreshInterval(FlatBufferBuilder builder, int refreshInterval)
	{
		builder.AddInt(1, refreshInterval, 0);
	}

	public static void AddDelayRefresh(FlatBufferBuilder builder, bool delayRefresh)
	{
		builder.AddBool(2, delayRefresh, false);
	}

	public static void AddEntityIdList(FlatBufferBuilder builder, VectorOffset entityIdListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, entityIdListOffset.Value, 0);
	}

	public static VectorOffset CreateEntityIdListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityIdListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsUesCylinder(FlatBufferBuilder builder, Offset<ICylinder> isUesCylinderOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, isUesCylinderOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IRefreshGroup> EndIRefreshGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRefreshGroup>(builder.EndTable());
	}

	public IRefreshGroupT UnPack()
	{
		IRefreshGroupT refreshGroupT = new IRefreshGroupT();
		UnPackTo(refreshGroupT);
		return refreshGroupT;
	}

	public void UnPackTo(IRefreshGroupT _o)
	{
		_o.Disabled = Disabled;
		_o.RefreshInterval = RefreshInterval;
		_o.DelayRefresh = DelayRefresh;
		_o.EntityIdList = new List<int>();
		for (int i = 0; i < EntityIdListLength; i++)
		{
			_o.EntityIdList.Add(EntityIdList(i));
		}
		_o.IsUesCylinder = (IsUesCylinder.HasValue ? IsUesCylinder.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IRefreshGroup> Pack(FlatBufferBuilder builder, IRefreshGroupT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset entityIdListOffset = default;
		if (_o.EntityIdList != null)
		{
			int[] data = _o.EntityIdList.ToArray();
			entityIdListOffset = CreateEntityIdListVector(builder, data);
		}
		Offset<ICylinder> isUesCylinderOffset = ((_o.IsUesCylinder == null) ? default(Offset<ICylinder>) : ICylinder.Pack(builder, _o.IsUesCylinder));
		return CreateIRefreshGroup(builder, _o.Disabled, _o.RefreshInterval, _o.DelayRefresh, entityIdListOffset, isUesCylinderOffset, _o.NullMask);
	}
}
