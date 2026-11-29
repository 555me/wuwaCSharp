using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IFixedDateTimeRefresh : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelPlayRefreshType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelPlayRefreshType.None;
			}
			return (ELevelPlayRefreshType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ELevelPlayInteractResetTime UpdateType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ELevelPlayInteractResetTime.Weekly;
			}
			return (ELevelPlayInteractResetTime)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFixedDateTimeRefresh GetRootAsIFixedDateTimeRefresh(ByteBuffer _bb)
	{
		return GetRootAsIFixedDateTimeRefresh(_bb, default);
	}

	public static IFixedDateTimeRefresh GetRootAsIFixedDateTimeRefresh(ByteBuffer _bb, IFixedDateTimeRefresh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFixedDateTimeRefresh __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFixedDateTimeRefresh> CreateIFixedDateTimeRefresh(FlatBufferBuilder builder, ELevelPlayRefreshType Type = ELevelPlayRefreshType.None, ELevelPlayInteractResetTime UpdateType = ELevelPlayInteractResetTime.Weekly)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddUpdateType(builder, UpdateType);
		AddType(builder, Type);
		return EndIFixedDateTimeRefresh(builder);
	}

	public static void StartIFixedDateTimeRefresh(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayRefreshType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddUpdateType(FlatBufferBuilder builder, ELevelPlayInteractResetTime updateType)
	{
		builder.AddByte(1, (byte)updateType, (byte)0);
	}

	public static Offset<IFixedDateTimeRefresh> EndIFixedDateTimeRefresh(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFixedDateTimeRefresh>(builder.EndTable());
	}

	public IFixedDateTimeRefreshT UnPack()
	{
		IFixedDateTimeRefreshT fixedDateTimeRefreshT = new IFixedDateTimeRefreshT();
		UnPackTo(fixedDateTimeRefreshT);
		return fixedDateTimeRefreshT;
	}

	public void UnPackTo(IFixedDateTimeRefreshT _o)
	{
		_o.Type = Type;
		_o.UpdateType = UpdateType;
	}

	public static Offset<IFixedDateTimeRefresh> Pack(FlatBufferBuilder builder, IFixedDateTimeRefreshT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFixedDateTimeRefresh(builder, _o.Type, _o.UpdateType);
	}
}
