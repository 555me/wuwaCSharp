using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAlertSystemOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAlertSystemOption Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAlertSystemOption.EnableAlertArea;
			}
			return (EAlertSystemOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AreaId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAlertSystemOption GetRootAsIAlertSystemOption(ByteBuffer _bb)
	{
		return GetRootAsIAlertSystemOption(_bb, default);
	}

	public static IAlertSystemOption GetRootAsIAlertSystemOption(ByteBuffer _bb, IAlertSystemOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAlertSystemOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAlertSystemOption> CreateIAlertSystemOption(FlatBufferBuilder builder, EAlertSystemOption Type = EAlertSystemOption.EnableAlertArea, int AreaId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAreaId(builder, AreaId);
		AddType(builder, Type);
		return EndIAlertSystemOption(builder);
	}

	public static void StartIAlertSystemOption(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAlertSystemOption type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAreaId(FlatBufferBuilder builder, int areaId)
	{
		builder.AddInt(1, areaId, 0);
	}

	public static Offset<IAlertSystemOption> EndIAlertSystemOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAlertSystemOption>(builder.EndTable());
	}

	public IAlertSystemOptionT UnPack()
	{
		IAlertSystemOptionT alertSystemOptionT = new IAlertSystemOptionT();
		UnPackTo(alertSystemOptionT);
		return alertSystemOptionT;
	}

	public void UnPackTo(IAlertSystemOptionT _o)
	{
		_o.Type = Type;
		_o.AreaId = AreaId;
	}

	public static Offset<IAlertSystemOption> Pack(FlatBufferBuilder builder, IAlertSystemOptionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAlertSystemOption(builder, _o.Type, _o.AreaId);
	}
}
