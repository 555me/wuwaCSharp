using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetAreaTimeState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSetAreaTimeType SetAreaTimeConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSetAreaTimeType.NONE;
			}
			return (TSetAreaTimeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetAreaTimeState GetRootAsISetAreaTimeState(ByteBuffer _bb)
	{
		return GetRootAsISetAreaTimeState(_bb, default);
	}

	public static ISetAreaTimeState GetRootAsISetAreaTimeState(ByteBuffer _bb, ISetAreaTimeState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetAreaTimeState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SetAreaTimeConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISetAreaTimeLock SetAreaTimeConfigAsISetAreaTimeLock()
	{
		return this.SetAreaTimeConfig<ISetAreaTimeLock>().Value;
	}

	public ISetAreaTimeUnLock SetAreaTimeConfigAsISetAreaTimeUnLock()
	{
		return this.SetAreaTimeConfig<ISetAreaTimeUnLock>().Value;
	}

	public static Offset<ISetAreaTimeState> CreateISetAreaTimeState(FlatBufferBuilder builder, TSetAreaTimeType SetAreaTimeConfig_type = TSetAreaTimeType.NONE, int SetAreaTimeConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSetAreaTimeConfig(builder, SetAreaTimeConfigOffset);
		AddSetAreaTimeConfigType(builder, SetAreaTimeConfig_type);
		return EndISetAreaTimeState(builder);
	}

	public static void StartISetAreaTimeState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSetAreaTimeConfigType(FlatBufferBuilder builder, TSetAreaTimeType setAreaTimeConfigType)
	{
		builder.AddByte(0, (byte)setAreaTimeConfigType, (byte)0);
	}

	public static void AddSetAreaTimeConfig(FlatBufferBuilder builder, int setAreaTimeConfigOffset)
	{
		builder.AddOffset(1, setAreaTimeConfigOffset, 0);
	}

	public static Offset<ISetAreaTimeState> EndISetAreaTimeState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetAreaTimeState>(builder.EndTable());
	}

	public ISetAreaTimeStateT UnPack()
	{
		ISetAreaTimeStateT setAreaTimeStateT = new ISetAreaTimeStateT();
		UnPackTo(setAreaTimeStateT);
		return setAreaTimeStateT;
	}

	public void UnPackTo(ISetAreaTimeStateT _o)
	{
		_o.SetAreaTimeConfig = new TSetAreaTimeTypeUnion();
		_o.SetAreaTimeConfig.Type = SetAreaTimeConfigType;
		switch (SetAreaTimeConfigType)
		{
		case TSetAreaTimeType.ISetAreaTimeLock:
			_o.SetAreaTimeConfig.Value = (this.SetAreaTimeConfig<ISetAreaTimeLock>().HasValue ? this.SetAreaTimeConfig<ISetAreaTimeLock>().Value.UnPack() : null);
			break;
		case TSetAreaTimeType.ISetAreaTimeUnLock:
			_o.SetAreaTimeConfig.Value = (this.SetAreaTimeConfig<ISetAreaTimeUnLock>().HasValue ? this.SetAreaTimeConfig<ISetAreaTimeUnLock>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISetAreaTimeState> Pack(FlatBufferBuilder builder, ISetAreaTimeStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSetAreaTimeType setAreaTimeConfig_type = ((_o.SetAreaTimeConfig != null) ? _o.SetAreaTimeConfig.Type : TSetAreaTimeType.NONE);
		int setAreaTimeConfigOffset = ((_o.SetAreaTimeConfig != null) ? TSetAreaTimeTypeUnion.Pack(builder, _o.SetAreaTimeConfig) : 0);
		return CreateISetAreaTimeState(builder, setAreaTimeConfig_type, setAreaTimeConfigOffset);
	}
}
