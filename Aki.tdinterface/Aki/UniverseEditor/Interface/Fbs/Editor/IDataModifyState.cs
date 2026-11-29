using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IDataModifyState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Uid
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

	public EDataChangeType UpdateType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDataChangeType.None;
			}
			return (EDataChangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDataModifyState GetRootAsIDataModifyState(ByteBuffer _bb)
	{
		return GetRootAsIDataModifyState(_bb, default);
	}

	public static IDataModifyState GetRootAsIDataModifyState(ByteBuffer _bb, IDataModifyState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDataModifyState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetUidBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetUidArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IDataModifyState> CreateIDataModifyState(FlatBufferBuilder builder, StringOffset UidOffset = default(StringOffset), EDataChangeType UpdateType = EDataChangeType.None)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddUid(builder, UidOffset);
		AddUpdateType(builder, UpdateType);
		return EndIDataModifyState(builder);
	}

	public static void StartIDataModifyState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddUid(FlatBufferBuilder builder, StringOffset uidOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, uidOffset.Value, 0);
	}

	public static void AddUpdateType(FlatBufferBuilder builder, EDataChangeType updateType)
	{
		builder.AddByte(1, (byte)updateType, (byte)0);
	}

	public static Offset<IDataModifyState> EndIDataModifyState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDataModifyState>(builder.EndTable());
	}

	public IDataModifyStateT UnPack()
	{
		IDataModifyStateT dataModifyStateT = new IDataModifyStateT();
		UnPackTo(dataModifyStateT);
		return dataModifyStateT;
	}

	public void UnPackTo(IDataModifyStateT _o)
	{
		_o.Uid = Uid;
		_o.UpdateType = UpdateType;
	}

	public static Offset<IDataModifyState> Pack(FlatBufferBuilder builder, IDataModifyStateT _o)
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
		StringOffset uidOffset = ((_o.Uid == null) ? default(StringOffset) : builder.CreateString(_o.Uid));
		return CreateIDataModifyState(builder, uidOffset, _o.UpdateType);
	}
}
