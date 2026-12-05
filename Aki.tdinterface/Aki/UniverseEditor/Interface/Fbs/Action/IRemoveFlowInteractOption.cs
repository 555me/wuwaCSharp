using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRemoveFlowInteractOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IFlowIndex? Flow
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EntityId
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

	public string InteractToken
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRemoveFlowInteractOption GetRootAsIRemoveFlowInteractOption(ByteBuffer _bb)
	{
		return GetRootAsIRemoveFlowInteractOption(_bb, default);
	}

	public static IRemoveFlowInteractOption GetRootAsIRemoveFlowInteractOption(ByteBuffer _bb, IRemoveFlowInteractOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemoveFlowInteractOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetInteractTokenBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetInteractTokenArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IRemoveFlowInteractOption> CreateIRemoveFlowInteractOption(FlatBufferBuilder builder, Offset<IFlowIndex> FlowOffset = default(Offset<IFlowIndex>), int EntityId = 0, StringOffset InteractTokenOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddInteractToken(builder, InteractTokenOffset);
		AddEntityId(builder, EntityId);
		AddFlow(builder, FlowOffset);
		return EndIRemoveFlowInteractOption(builder);
	}

	public static void StartIRemoveFlowInteractOption(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddFlow(FlatBufferBuilder builder, Offset<IFlowIndex> flowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, flowOffset.Value, 0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddInteractToken(FlatBufferBuilder builder, StringOffset interactTokenOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, interactTokenOffset.Value, 0);
	}

	public static Offset<IRemoveFlowInteractOption> EndIRemoveFlowInteractOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRemoveFlowInteractOption>(builder.EndTable());
	}

	public IRemoveFlowInteractOptionT UnPack()
	{
		IRemoveFlowInteractOptionT removeFlowInteractOptionT = new IRemoveFlowInteractOptionT();
		UnPackTo(removeFlowInteractOptionT);
		return removeFlowInteractOptionT;
	}

	public void UnPackTo(IRemoveFlowInteractOptionT _o)
	{
		_o.Flow = (Flow.HasValue ? Flow.Value.UnPack() : null);
		_o.EntityId = EntityId;
		_o.InteractToken = InteractToken;
	}

	public static Offset<IRemoveFlowInteractOption> Pack(FlatBufferBuilder builder, IRemoveFlowInteractOptionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFlowIndex> flowOffset = ((_o.Flow == null) ? default(Offset<IFlowIndex>) : IFlowIndex.Pack(builder, _o.Flow));
		StringOffset interactTokenOffset = ((_o.InteractToken == null) ? default(StringOffset) : builder.CreateString(_o.InteractToken));
		return CreateIRemoveFlowInteractOption(builder, flowOffset, _o.EntityId, interactTokenOffset);
	}
}
