using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBehaviorFlowComponent : IFlatbufferObject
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

	public bool _Folded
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

	public int InitStateId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IFlowInfo? FlowInfo
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IBehaviorFlowComponent GetRootAsIBehaviorFlowComponent(ByteBuffer _bb)
	{
		return GetRootAsIBehaviorFlowComponent(_bb, default);
	}

	public static IBehaviorFlowComponent GetRootAsIBehaviorFlowComponent(ByteBuffer _bb, IBehaviorFlowComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBehaviorFlowComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBehaviorFlowComponent> CreateIBehaviorFlowComponent(FlatBufferBuilder builder, bool Disabled = false, bool _folded = false, int InitStateId = 0, Offset<IFlowInfo> FlowInfoOffset = default(Offset<IFlowInfo>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddFlowInfo(builder, FlowInfoOffset);
		AddInitStateId(builder, InitStateId);
		AddNullMask(builder, NullMask);
		Add_Folded(builder, _folded);
		AddDisabled(builder, Disabled);
		return EndIBehaviorFlowComponent(builder);
	}

	public static void StartIBehaviorFlowComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void Add_Folded(FlatBufferBuilder builder, bool _Folded)
	{
		builder.AddBool(1, _Folded, false);
	}

	public static void AddInitStateId(FlatBufferBuilder builder, int initStateId)
	{
		builder.AddInt(2, initStateId, 0);
	}

	public static void AddFlowInfo(FlatBufferBuilder builder, Offset<IFlowInfo> flowInfoOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, flowInfoOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IBehaviorFlowComponent> EndIBehaviorFlowComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBehaviorFlowComponent>(builder.EndTable());
	}

	public IBehaviorFlowComponentT UnPack()
	{
		IBehaviorFlowComponentT behaviorFlowComponentT = new IBehaviorFlowComponentT();
		UnPackTo(behaviorFlowComponentT);
		return behaviorFlowComponentT;
	}

	public void UnPackTo(IBehaviorFlowComponentT _o)
	{
		_o.Disabled = Disabled;
		_o._Folded = _Folded;
		_o.InitStateId = InitStateId;
		_o.FlowInfo = (FlowInfo.HasValue ? FlowInfo.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IBehaviorFlowComponent> Pack(FlatBufferBuilder builder, IBehaviorFlowComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFlowInfo> flowInfoOffset = ((_o.FlowInfo == null) ? default(Offset<IFlowInfo>) : IFlowInfo.Pack(builder, _o.FlowInfo));
		return CreateIBehaviorFlowComponent(builder, _o.Disabled, _o._Folded, _o.InitStateId, flowInfoOffset, _o.NullMask);
	}
}
