using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowActorIndexData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Index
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

	public IPosAndRot? Offset
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosAndRot).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsUseFixedPosition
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

	public static IFlowActorIndexData GetRootAsIFlowActorIndexData(ByteBuffer _bb)
	{
		return GetRootAsIFlowActorIndexData(_bb, default);
	}

	public static IFlowActorIndexData GetRootAsIFlowActorIndexData(ByteBuffer _bb, IFlowActorIndexData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowActorIndexData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFlowActorIndexData> CreateIFlowActorIndexData(FlatBufferBuilder builder, int Index = 0, Offset<IPosAndRot> OffsetOffset = default(Offset<IPosAndRot>), bool IsUseFixedPosition = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddOffset(builder, OffsetOffset);
		AddIndex(builder, Index);
		AddNullMask(builder, NullMask);
		AddIsUseFixedPosition(builder, IsUseFixedPosition);
		return EndIFlowActorIndexData(builder);
	}

	public static void StartIFlowActorIndexData(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddIndex(FlatBufferBuilder builder, int index)
	{
		builder.AddInt(0, index, 0);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IPosAndRot> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, offsetOffset.Value, 0);
	}

	public static void AddIsUseFixedPosition(FlatBufferBuilder builder, bool isUseFixedPosition)
	{
		builder.AddBool(2, isUseFixedPosition, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IFlowActorIndexData> EndIFlowActorIndexData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowActorIndexData>(builder.EndTable());
	}

	public IFlowActorIndexDataT UnPack()
	{
		IFlowActorIndexDataT flowActorIndexDataT = new IFlowActorIndexDataT();
		UnPackTo(flowActorIndexDataT);
		return flowActorIndexDataT;
	}

	public void UnPackTo(IFlowActorIndexDataT _o)
	{
		_o.Index = Index;
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.IsUseFixedPosition = IsUseFixedPosition;
		_o.NullMask = NullMask;
	}

	public static Offset<IFlowActorIndexData> Pack(FlatBufferBuilder builder, IFlowActorIndexDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosAndRot> offsetOffset = ((_o.Offset == null) ? default(Offset<IPosAndRot>) : IPosAndRot.Pack(builder, _o.Offset));
		return CreateIFlowActorIndexData(builder, _o.Index, offsetOffset, _o.IsUseFixedPosition, _o.NullMask);
	}
}
