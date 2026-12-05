using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IActorStateComponent : IFlatbufferObject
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

	public string InitState
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IActorStateComponent GetRootAsIActorStateComponent(ByteBuffer _bb)
	{
		return GetRootAsIActorStateComponent(_bb, default);
	}

	public static IActorStateComponent GetRootAsIActorStateComponent(ByteBuffer _bb, IActorStateComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorStateComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetInitStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetInitStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IActorStateComponent> CreateIActorStateComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset InitStateOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddInitState(builder, InitStateOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIActorStateComponent(builder);
	}

	public static void StartIActorStateComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddInitState(FlatBufferBuilder builder, StringOffset initStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, initStateOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IActorStateComponent> EndIActorStateComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorStateComponent>(builder.EndTable());
	}

	public IActorStateComponentT UnPack()
	{
		IActorStateComponentT actorStateComponentT = new IActorStateComponentT();
		UnPackTo(actorStateComponentT);
		return actorStateComponentT;
	}

	public void UnPackTo(IActorStateComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.InitState = InitState;
		_o.NullMask = NullMask;
	}

	public static Offset<IActorStateComponent> Pack(FlatBufferBuilder builder, IActorStateComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset initStateOffset = ((_o.InitState == null) ? default(StringOffset) : builder.CreateString(_o.InitState));
		return CreateIActorStateComponent(builder, _o.Disabled, initStateOffset, _o.NullMask);
	}
}
