using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeSelfEntityState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EntityState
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangeSelfEntityState GetRootAsIChangeSelfEntityState(ByteBuffer _bb)
	{
		return GetRootAsIChangeSelfEntityState(_bb, default);
	}

	public static IChangeSelfEntityState GetRootAsIChangeSelfEntityState(ByteBuffer _bb, IChangeSelfEntityState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeSelfEntityState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEntityStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEntityStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IChangeSelfEntityState> CreateIChangeSelfEntityState(FlatBufferBuilder builder, StringOffset EntityStateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddEntityState(builder, EntityStateOffset);
		return EndIChangeSelfEntityState(builder);
	}

	public static void StartIChangeSelfEntityState(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddEntityState(FlatBufferBuilder builder, StringOffset entityStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entityStateOffset.Value, 0);
	}

	public static Offset<IChangeSelfEntityState> EndIChangeSelfEntityState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeSelfEntityState>(builder.EndTable());
	}

	public IChangeSelfEntityStateT UnPack()
	{
		IChangeSelfEntityStateT changeSelfEntityStateT = new IChangeSelfEntityStateT();
		UnPackTo(changeSelfEntityStateT);
		return changeSelfEntityStateT;
	}

	public void UnPackTo(IChangeSelfEntityStateT _o)
	{
		_o.EntityState = EntityState;
	}

	public static Offset<IChangeSelfEntityState> Pack(FlatBufferBuilder builder, IChangeSelfEntityStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset entityStateOffset = ((_o.EntityState == null) ? default(StringOffset) : builder.CreateString(_o.EntityState));
		return CreateIChangeSelfEntityState(builder, entityStateOffset);
	}
}
