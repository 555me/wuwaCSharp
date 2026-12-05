using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IElementalBoxStateSpecifiedTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EElementalBoxStateTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EElementalBoxStateTargetType.Player;
			}
			return (EElementalBoxStateTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ElementalBoxId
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

	public string State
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

	public static IElementalBoxStateSpecifiedTarget GetRootAsIElementalBoxStateSpecifiedTarget(ByteBuffer _bb)
	{
		return GetRootAsIElementalBoxStateSpecifiedTarget(_bb, default);
	}

	public static IElementalBoxStateSpecifiedTarget GetRootAsIElementalBoxStateSpecifiedTarget(ByteBuffer _bb, IElementalBoxStateSpecifiedTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalBoxStateSpecifiedTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IElementalBoxStateSpecifiedTarget> CreateIElementalBoxStateSpecifiedTarget(FlatBufferBuilder builder, EElementalBoxStateTargetType Type = EElementalBoxStateTargetType.Player, int ElementalBoxId = 0, StringOffset StateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddState(builder, StateOffset);
		AddElementalBoxId(builder, ElementalBoxId);
		AddType(builder, Type);
		return EndIElementalBoxStateSpecifiedTarget(builder);
	}

	public static void StartIElementalBoxStateSpecifiedTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EElementalBoxStateTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddElementalBoxId(FlatBufferBuilder builder, int elementalBoxId)
	{
		builder.AddInt(1, elementalBoxId, 0);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, stateOffset.Value, 0);
	}

	public static Offset<IElementalBoxStateSpecifiedTarget> EndIElementalBoxStateSpecifiedTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IElementalBoxStateSpecifiedTarget>(builder.EndTable());
	}

	public IElementalBoxStateSpecifiedTargetT UnPack()
	{
		IElementalBoxStateSpecifiedTargetT elementalBoxStateSpecifiedTargetT = new IElementalBoxStateSpecifiedTargetT();
		UnPackTo(elementalBoxStateSpecifiedTargetT);
		return elementalBoxStateSpecifiedTargetT;
	}

	public void UnPackTo(IElementalBoxStateSpecifiedTargetT _o)
	{
		_o.Type = Type;
		_o.ElementalBoxId = ElementalBoxId;
		_o.State = State;
	}

	public static Offset<IElementalBoxStateSpecifiedTarget> Pack(FlatBufferBuilder builder, IElementalBoxStateSpecifiedTargetT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		return CreateIElementalBoxStateSpecifiedTarget(builder, _o.Type, _o.ElementalBoxId, stateOffset);
	}
}
