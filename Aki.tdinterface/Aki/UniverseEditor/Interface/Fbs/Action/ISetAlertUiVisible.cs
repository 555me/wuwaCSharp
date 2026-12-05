using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetAlertUiVisible : IFlatbufferObject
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

	public bool IsVisible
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

	public static ISetAlertUiVisible GetRootAsISetAlertUiVisible(ByteBuffer _bb)
	{
		return GetRootAsISetAlertUiVisible(_bb, default);
	}

	public static ISetAlertUiVisible GetRootAsISetAlertUiVisible(ByteBuffer _bb, ISetAlertUiVisible obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetAlertUiVisible __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetAlertUiVisible> CreateISetAlertUiVisible(FlatBufferBuilder builder, EAlertSystemOption Type = EAlertSystemOption.EnableAlertArea, int AreaId = 0, bool IsVisible = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAreaId(builder, AreaId);
		AddIsVisible(builder, IsVisible);
		AddType(builder, Type);
		return EndISetAlertUiVisible(builder);
	}

	public static void StartISetAlertUiVisible(FlatBufferBuilder builder)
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

	public static void AddIsVisible(FlatBufferBuilder builder, bool isVisible)
	{
		builder.AddBool(2, isVisible, false);
	}

	public static Offset<ISetAlertUiVisible> EndISetAlertUiVisible(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetAlertUiVisible>(builder.EndTable());
	}

	public ISetAlertUiVisibleT UnPack()
	{
		ISetAlertUiVisibleT setAlertUiVisibleT = new ISetAlertUiVisibleT();
		UnPackTo(setAlertUiVisibleT);
		return setAlertUiVisibleT;
	}

	public void UnPackTo(ISetAlertUiVisibleT _o)
	{
		_o.Type = Type;
		_o.AreaId = AreaId;
		_o.IsVisible = IsVisible;
	}

	public static Offset<ISetAlertUiVisible> Pack(FlatBufferBuilder builder, ISetAlertUiVisibleT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetAlertUiVisible(builder, _o.Type, _o.AreaId, _o.IsVisible);
	}
}
