using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetWuYinQuState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string WuYinQuName
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public EWuYinQuState State
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EWuYinQuState.End;
			}
			return (EWuYinQuState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetWuYinQuState GetRootAsISetWuYinQuState(ByteBuffer _bb)
	{
		return GetRootAsISetWuYinQuState(_bb, default);
	}

	public static ISetWuYinQuState GetRootAsISetWuYinQuState(ByteBuffer _bb, ISetWuYinQuState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetWuYinQuState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetWuYinQuNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetWuYinQuNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ISetWuYinQuState> CreateISetWuYinQuState(FlatBufferBuilder builder, StringOffset WuYinQuNameOffset = default(StringOffset), EWuYinQuState State = EWuYinQuState.End)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddWuYinQuName(builder, WuYinQuNameOffset);
		AddState(builder, State);
		return EndISetWuYinQuState(builder);
	}

	public static void StartISetWuYinQuState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddWuYinQuName(FlatBufferBuilder builder, StringOffset wuYinQuNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, wuYinQuNameOffset.Value, 0);
	}

	public static void AddState(FlatBufferBuilder builder, EWuYinQuState state)
	{
		builder.AddByte(1, (byte)state, (byte)0);
	}

	public static Offset<ISetWuYinQuState> EndISetWuYinQuState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetWuYinQuState>(builder.EndTable());
	}

	public ISetWuYinQuStateT UnPack()
	{
		ISetWuYinQuStateT setWuYinQuStateT = new ISetWuYinQuStateT();
		UnPackTo(setWuYinQuStateT);
		return setWuYinQuStateT;
	}

	public void UnPackTo(ISetWuYinQuStateT _o)
	{
		_o.WuYinQuName = WuYinQuName;
		_o.State = State;
	}

	public static Offset<ISetWuYinQuState> Pack(FlatBufferBuilder builder, ISetWuYinQuStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset wuYinQuNameOffset = ((_o.WuYinQuName == null) ? default(StringOffset) : builder.CreateString(_o.WuYinQuName));
		return CreateISetWuYinQuState(builder, wuYinQuNameOffset, _o.State);
	}
}
