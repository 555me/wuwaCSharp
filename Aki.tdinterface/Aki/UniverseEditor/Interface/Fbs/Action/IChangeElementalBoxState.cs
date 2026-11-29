using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeElementalBoxState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TChangeElementalBoxStateTarget TargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TChangeElementalBoxStateTarget.NONE;
			}
			return (TChangeElementalBoxStateTarget)__p.bb.Get(num + __p.bb_pos);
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

	public static IChangeElementalBoxState GetRootAsIChangeElementalBoxState(ByteBuffer _bb)
	{
		return GetRootAsIChangeElementalBoxState(_bb, default);
	}

	public static IChangeElementalBoxState GetRootAsIChangeElementalBoxState(ByteBuffer _bb, IChangeElementalBoxState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeElementalBoxState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IChangeElementalBoxStatePlayerTarget TargetAsIChangeElementalBoxStatePlayerTarget()
	{
		return this.Target<IChangeElementalBoxStatePlayerTarget>().Value;
	}

	public IChangeElementalBoxStateTargetBoxId TargetAsIChangeElementalBoxStateTargetBoxId()
	{
		return this.Target<IChangeElementalBoxStateTargetBoxId>().Value;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IChangeElementalBoxState> CreateIChangeElementalBoxState(FlatBufferBuilder builder, TChangeElementalBoxStateTarget Target_type = TChangeElementalBoxStateTarget.NONE, int TargetOffset = 0, StringOffset StateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddState(builder, StateOffset);
		AddTarget(builder, TargetOffset);
		AddTargetType(builder, Target_type);
		return EndIChangeElementalBoxState(builder);
	}

	public static void StartIChangeElementalBoxState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TChangeElementalBoxStateTarget targetType)
	{
		builder.AddByte(0, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(1, targetOffset, 0);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, stateOffset.Value, 0);
	}

	public static Offset<IChangeElementalBoxState> EndIChangeElementalBoxState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeElementalBoxState>(builder.EndTable());
	}

	public IChangeElementalBoxStateT UnPack()
	{
		IChangeElementalBoxStateT changeElementalBoxStateT = new IChangeElementalBoxStateT();
		UnPackTo(changeElementalBoxStateT);
		return changeElementalBoxStateT;
	}

	public void UnPackTo(IChangeElementalBoxStateT _o)
	{
		_o.Target = new TChangeElementalBoxStateTargetUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TChangeElementalBoxStateTarget.IChangeElementalBoxStatePlayerTarget:
			_o.Target.Value = (this.Target<IChangeElementalBoxStatePlayerTarget>().HasValue ? this.Target<IChangeElementalBoxStatePlayerTarget>().Value.UnPack() : null);
			break;
		case TChangeElementalBoxStateTarget.IChangeElementalBoxStateTargetBoxId:
			_o.Target.Value = (this.Target<IChangeElementalBoxStateTargetBoxId>().HasValue ? this.Target<IChangeElementalBoxStateTargetBoxId>().Value.UnPack() : null);
			break;
		}
		_o.State = State;
	}

	public static Offset<IChangeElementalBoxState> Pack(FlatBufferBuilder builder, IChangeElementalBoxStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TChangeElementalBoxStateTarget target_type = ((_o.Target != null) ? _o.Target.Type : TChangeElementalBoxStateTarget.NONE);
		int targetOffset = ((_o.Target != null) ? TChangeElementalBoxStateTargetUnion.Pack(builder, _o.Target) : 0);
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		return CreateIChangeElementalBoxState(builder, target_type, targetOffset, stateOffset);
	}
}
