using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeNpcAbpState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public string AbpState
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangeNpcAbpState GetRootAsIChangeNpcAbpState(ByteBuffer _bb)
	{
		return GetRootAsIChangeNpcAbpState(_bb, default);
	}

	public static IChangeNpcAbpState GetRootAsIChangeNpcAbpState(ByteBuffer _bb, IChangeNpcAbpState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeNpcAbpState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAbpStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetAbpStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IChangeNpcAbpState> CreateIChangeNpcAbpState(FlatBufferBuilder builder, int EntityId = 0, StringOffset AbpStateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAbpState(builder, AbpStateOffset);
		AddEntityId(builder, EntityId);
		return EndIChangeNpcAbpState(builder);
	}

	public static void StartIChangeNpcAbpState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddAbpState(FlatBufferBuilder builder, StringOffset abpStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, abpStateOffset.Value, 0);
	}

	public static Offset<IChangeNpcAbpState> EndIChangeNpcAbpState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeNpcAbpState>(builder.EndTable());
	}

	public IChangeNpcAbpStateT UnPack()
	{
		IChangeNpcAbpStateT changeNpcAbpStateT = new IChangeNpcAbpStateT();
		UnPackTo(changeNpcAbpStateT);
		return changeNpcAbpStateT;
	}

	public void UnPackTo(IChangeNpcAbpStateT _o)
	{
		_o.EntityId = EntityId;
		_o.AbpState = AbpState;
	}

	public static Offset<IChangeNpcAbpState> Pack(FlatBufferBuilder builder, IChangeNpcAbpStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset abpStateOffset = ((_o.AbpState == null) ? default(StringOffset) : builder.CreateString(_o.AbpState));
		return CreateIChangeNpcAbpState(builder, _o.EntityId, abpStateOffset);
	}
}
