using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableAlertUi : IFlatbufferObject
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

	public bool IsEnable
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableAlertUi GetRootAsIEnableAlertUi(ByteBuffer _bb)
	{
		return GetRootAsIEnableAlertUi(_bb, default);
	}

	public static IEnableAlertUi GetRootAsIEnableAlertUi(ByteBuffer _bb, IEnableAlertUi obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableAlertUi __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableAlertUi> CreateIEnableAlertUi(FlatBufferBuilder builder, EAlertSystemOption Type = EAlertSystemOption.EnableAlertArea, int AreaId = 0, bool IsEnable = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAreaId(builder, AreaId);
		AddIsEnable(builder, IsEnable);
		AddType(builder, Type);
		return EndIEnableAlertUi(builder);
	}

	public static void StartIEnableAlertUi(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EAlertSystemOption type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAreaId(FlatBufferBuilder builder, int areaId)
	{
		builder.AddInt(1, areaId, 0);
	}

	public static void AddIsEnable(FlatBufferBuilder builder, bool isEnable)
	{
		builder.AddBool(2, isEnable, false);
	}

	public static Offset<IEnableAlertUi> EndIEnableAlertUi(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableAlertUi>(builder.EndTable());
	}

	public IEnableAlertUiT UnPack()
	{
		IEnableAlertUiT enableAlertUiT = new IEnableAlertUiT();
		UnPackTo(enableAlertUiT);
		return enableAlertUiT;
	}

	public void UnPackTo(IEnableAlertUiT _o)
	{
		_o.Type = Type;
		_o.AreaId = AreaId;
		_o.IsEnable = IsEnable;
	}

	public static Offset<IEnableAlertUi> Pack(FlatBufferBuilder builder, IEnableAlertUiT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableAlertUi(builder, _o.Type, _o.AreaId, _o.IsEnable);
	}
}
