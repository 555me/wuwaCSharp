using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStateChangeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string RefreshState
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

	public string SubDestroyState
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

	public static IStateChangeConfig GetRootAsIStateChangeConfig(ByteBuffer _bb)
	{
		return GetRootAsIStateChangeConfig(_bb, default);
	}

	public static IStateChangeConfig GetRootAsIStateChangeConfig(ByteBuffer _bb, IStateChangeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStateChangeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRefreshStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetRefreshStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetSubDestroyStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSubDestroyStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IStateChangeConfig> CreateIStateChangeConfig(FlatBufferBuilder builder, StringOffset RefreshStateOffset = default(StringOffset), StringOffset SubDestroyStateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSubDestroyState(builder, SubDestroyStateOffset);
		AddRefreshState(builder, RefreshStateOffset);
		return EndIStateChangeConfig(builder);
	}

	public static void StartIStateChangeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRefreshState(FlatBufferBuilder builder, StringOffset refreshStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, refreshStateOffset.Value, 0);
	}

	public static void AddSubDestroyState(FlatBufferBuilder builder, StringOffset subDestroyStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, subDestroyStateOffset.Value, 0);
	}

	public static Offset<IStateChangeConfig> EndIStateChangeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStateChangeConfig>(builder.EndTable());
	}

	public IStateChangeConfigT UnPack()
	{
		IStateChangeConfigT stateChangeConfigT = new IStateChangeConfigT();
		UnPackTo(stateChangeConfigT);
		return stateChangeConfigT;
	}

	public void UnPackTo(IStateChangeConfigT _o)
	{
		_o.RefreshState = RefreshState;
		_o.SubDestroyState = SubDestroyState;
	}

	public static Offset<IStateChangeConfig> Pack(FlatBufferBuilder builder, IStateChangeConfigT _o)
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset refreshStateOffset = ((_o.RefreshState == null) ? default(StringOffset) : builder.CreateString(_o.RefreshState));
		StringOffset subDestroyStateOffset = ((_o.SubDestroyState == null) ? default(StringOffset) : builder.CreateString(_o.SubDestroyState));
		return CreateIStateChangeConfig(builder, refreshStateOffset, subDestroyStateOffset);
	}
}
