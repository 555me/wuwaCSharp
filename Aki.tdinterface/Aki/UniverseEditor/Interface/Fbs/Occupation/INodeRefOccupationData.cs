using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct INodeRefOccupationData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TNodeRefTiming NodeRefTiming
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TNodeRefTiming.Enter;
			}
			return (TNodeRefTiming)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRefType RefType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TRefType.Release;
			}
			return (TRefType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRefSourceData RefSourceType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TRefSourceData.NONE;
			}
			return (TRefSourceData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Occupation
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public static INodeRefOccupationData GetRootAsINodeRefOccupationData(ByteBuffer _bb)
	{
		return GetRootAsINodeRefOccupationData(_bb, default);
	}

	public static INodeRefOccupationData GetRootAsINodeRefOccupationData(ByteBuffer _bb, INodeRefOccupationData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INodeRefOccupationData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? RefSource<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAwakeEntityRefSource RefSourceAsIAwakeEntityRefSource()
	{
		return this.RefSource<IAwakeEntityRefSource>().Value;
	}

	public IDestroyEntityRefSource RefSourceAsIDestroyEntityRefSource()
	{
		return this.RefSource<IDestroyEntityRefSource>().Value;
	}

	public IManualOccupationRefSource RefSourceAsIManualOccupationRefSource()
	{
		return this.RefSource<IManualOccupationRefSource>().Value;
	}

	public Span<byte> GetOccupationBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetOccupationArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<INodeRefOccupationData> CreateINodeRefOccupationData(FlatBufferBuilder builder, TNodeRefTiming NodeRefTiming = TNodeRefTiming.Enter, TRefType RefType = TRefType.Release, TRefSourceData RefSource_type = TRefSourceData.NONE, int RefSourceOffset = 0, StringOffset OccupationOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddOccupation(builder, OccupationOffset);
		AddRefSource(builder, RefSourceOffset);
		AddNullMask(builder, NullMask);
		AddRefSourceType(builder, RefSource_type);
		AddRefType(builder, RefType);
		AddNodeRefTiming(builder, NodeRefTiming);
		return EndINodeRefOccupationData(builder);
	}

	public static void StartINodeRefOccupationData(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddNodeRefTiming(FlatBufferBuilder builder, TNodeRefTiming nodeRefTiming)
	{
		builder.AddByte(0, (byte)nodeRefTiming, (byte)0);
	}

	public static void AddRefType(FlatBufferBuilder builder, TRefType refType)
	{
		builder.AddByte(1, (byte)refType, (byte)0);
	}

	public static void AddRefSourceType(FlatBufferBuilder builder, TRefSourceData refSourceType)
	{
		builder.AddByte(2, (byte)refSourceType, (byte)0);
	}

	public static void AddRefSource(FlatBufferBuilder builder, int refSourceOffset)
	{
		builder.AddOffset(3, refSourceOffset, 0);
	}

	public static void AddOccupation(FlatBufferBuilder builder, StringOffset occupationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, occupationOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<INodeRefOccupationData> EndINodeRefOccupationData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INodeRefOccupationData>(builder.EndTable());
	}

	public INodeRefOccupationDataT UnPack()
	{
		INodeRefOccupationDataT nodeRefOccupationDataT = new INodeRefOccupationDataT();
		UnPackTo(nodeRefOccupationDataT);
		return nodeRefOccupationDataT;
	}

	public void UnPackTo(INodeRefOccupationDataT _o)
	{
		_o.NodeRefTiming = NodeRefTiming;
		_o.RefType = RefType;
		_o.RefSource = new TRefSourceDataUnion();
		_o.RefSource.Type = RefSourceType;
		switch (RefSourceType)
		{
		case TRefSourceData.IAwakeEntityRefSource:
			_o.RefSource.Value = (this.RefSource<IAwakeEntityRefSource>().HasValue ? this.RefSource<IAwakeEntityRefSource>().Value.UnPack() : null);
			break;
		case TRefSourceData.IDestroyEntityRefSource:
			_o.RefSource.Value = (this.RefSource<IDestroyEntityRefSource>().HasValue ? this.RefSource<IDestroyEntityRefSource>().Value.UnPack() : null);
			break;
		case TRefSourceData.IManualOccupationRefSource:
			_o.RefSource.Value = (this.RefSource<IManualOccupationRefSource>().HasValue ? this.RefSource<IManualOccupationRefSource>().Value.UnPack() : null);
			break;
		}
		_o.Occupation = Occupation;
		_o.NullMask = NullMask;
	}

	public static Offset<INodeRefOccupationData> Pack(FlatBufferBuilder builder, INodeRefOccupationDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TRefSourceData refSource_type = ((_o.RefSource != null) ? _o.RefSource.Type : TRefSourceData.NONE);
		int refSourceOffset = ((_o.RefSource != null) ? TRefSourceDataUnion.Pack(builder, _o.RefSource) : 0);
		StringOffset occupationOffset = ((_o.Occupation == null) ? default(StringOffset) : builder.CreateString(_o.Occupation));
		return CreateINodeRefOccupationData(builder, _o.NodeRefTiming, _o.RefType, refSource_type, refSourceOffset, occupationOffset, _o.NullMask);
	}
}
