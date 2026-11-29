using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitLogicChangeNextAndLockTargetState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHitLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHitLogicType.ChangeNextState;
			}
			return (EHitLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TargetState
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

	public static IHitLogicChangeNextAndLockTargetState GetRootAsIHitLogicChangeNextAndLockTargetState(ByteBuffer _bb)
	{
		return GetRootAsIHitLogicChangeNextAndLockTargetState(_bb, default);
	}

	public static IHitLogicChangeNextAndLockTargetState GetRootAsIHitLogicChangeNextAndLockTargetState(ByteBuffer _bb, IHitLogicChangeNextAndLockTargetState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitLogicChangeNextAndLockTargetState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTargetStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTargetStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IHitLogicChangeNextAndLockTargetState> CreateIHitLogicChangeNextAndLockTargetState(FlatBufferBuilder builder, EHitLogicType Type = EHitLogicType.ChangeNextState, StringOffset TargetStateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetState(builder, TargetStateOffset);
		AddType(builder, Type);
		return EndIHitLogicChangeNextAndLockTargetState(builder);
	}

	public static void StartIHitLogicChangeNextAndLockTargetState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EHitLogicType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetState(FlatBufferBuilder builder, StringOffset targetStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, targetStateOffset.Value, 0);
	}

	public static Offset<IHitLogicChangeNextAndLockTargetState> EndIHitLogicChangeNextAndLockTargetState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitLogicChangeNextAndLockTargetState>(builder.EndTable());
	}

	public IHitLogicChangeNextAndLockTargetStateT UnPack()
	{
		IHitLogicChangeNextAndLockTargetStateT hitLogicChangeNextAndLockTargetStateT = new IHitLogicChangeNextAndLockTargetStateT();
		UnPackTo(hitLogicChangeNextAndLockTargetStateT);
		return hitLogicChangeNextAndLockTargetStateT;
	}

	public void UnPackTo(IHitLogicChangeNextAndLockTargetStateT _o)
	{
		_o.Type = Type;
		_o.TargetState = TargetState;
	}

	public static Offset<IHitLogicChangeNextAndLockTargetState> Pack(FlatBufferBuilder builder, IHitLogicChangeNextAndLockTargetStateT _o)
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
		StringOffset targetStateOffset = ((_o.TargetState == null) ? default(StringOffset) : builder.CreateString(_o.TargetState));
		return CreateIHitLogicChangeNextAndLockTargetState(builder, _o.Type, targetStateOffset);
	}
}
