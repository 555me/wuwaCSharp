using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorRefWithActionContext : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IActionInfo? ContextAction
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IActionInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IActorRef? ActorRef
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IActorRef).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActorRefWithActionContext GetRootAsIActorRefWithActionContext(ByteBuffer _bb)
	{
		return GetRootAsIActorRefWithActionContext(_bb, default);
	}

	public static IActorRefWithActionContext GetRootAsIActorRefWithActionContext(ByteBuffer _bb, IActorRefWithActionContext obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorRefWithActionContext __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorRefWithActionContext> CreateIActorRefWithActionContext(FlatBufferBuilder builder, Offset<IActionInfo> ContextActionOffset = default(Offset<IActionInfo>), Offset<IActorRef> ActorRefOffset = default(Offset<IActorRef>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddActorRef(builder, ActorRefOffset);
		AddContextAction(builder, ContextActionOffset);
		return EndIActorRefWithActionContext(builder);
	}

	public static void StartIActorRefWithActionContext(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddContextAction(FlatBufferBuilder builder, Offset<IActionInfo> contextActionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, contextActionOffset.Value, 0);
	}

	public static void AddActorRef(FlatBufferBuilder builder, Offset<IActorRef> actorRefOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actorRefOffset.Value, 0);
	}

	public static Offset<IActorRefWithActionContext> EndIActorRefWithActionContext(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorRefWithActionContext>(builder.EndTable());
	}

	public IActorRefWithActionContextT UnPack()
	{
		IActorRefWithActionContextT actorRefWithActionContextT = new IActorRefWithActionContextT();
		UnPackTo(actorRefWithActionContextT);
		return actorRefWithActionContextT;
	}

	public void UnPackTo(IActorRefWithActionContextT _o)
	{
		_o.ContextAction = (ContextAction.HasValue ? ContextAction.Value.UnPack() : null);
		_o.ActorRef = (ActorRef.HasValue ? ActorRef.Value.UnPack() : null);
	}

	public static Offset<IActorRefWithActionContext> Pack(FlatBufferBuilder builder, IActorRefWithActionContextT _o)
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
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActionInfo> contextActionOffset = ((_o.ContextAction == null) ? default(Offset<IActionInfo>) : IActionInfo.Pack(builder, _o.ContextAction));
		Offset<IActorRef> actorRefOffset = ((_o.ActorRef == null) ? default(Offset<IActorRef>) : IActorRef.Pack(builder, _o.ActorRef));
		return CreateIActorRefWithActionContext(builder, contextActionOffset, actorRefOffset);
	}
}
