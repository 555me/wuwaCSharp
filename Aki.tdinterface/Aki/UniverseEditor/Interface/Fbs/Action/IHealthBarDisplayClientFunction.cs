using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHealthBarDisplayClientFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableClientFunctionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableClientFunctionType.HealthBarDisplay;
			}
			return (EEnableClientFunctionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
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

	public static IHealthBarDisplayClientFunction GetRootAsIHealthBarDisplayClientFunction(ByteBuffer _bb)
	{
		return GetRootAsIHealthBarDisplayClientFunction(_bb, default);
	}

	public static IHealthBarDisplayClientFunction GetRootAsIHealthBarDisplayClientFunction(ByteBuffer _bb, IHealthBarDisplayClientFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHealthBarDisplayClientFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHealthBarDisplayClientFunction> CreateIHealthBarDisplayClientFunction(FlatBufferBuilder builder, EEnableClientFunctionType Type = EEnableClientFunctionType.HealthBarDisplay, int EntityId = 0, bool IsVisible = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEntityId(builder, EntityId);
		AddIsVisible(builder, IsVisible);
		AddType(builder, Type);
		return EndIHealthBarDisplayClientFunction(builder);
	}

	public static void StartIHealthBarDisplayClientFunction(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EEnableClientFunctionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddIsVisible(FlatBufferBuilder builder, bool isVisible)
	{
		builder.AddBool(2, isVisible, false);
	}

	public static Offset<IHealthBarDisplayClientFunction> EndIHealthBarDisplayClientFunction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHealthBarDisplayClientFunction>(builder.EndTable());
	}

	public IHealthBarDisplayClientFunctionT UnPack()
	{
		IHealthBarDisplayClientFunctionT healthBarDisplayClientFunctionT = new IHealthBarDisplayClientFunctionT();
		UnPackTo(healthBarDisplayClientFunctionT);
		return healthBarDisplayClientFunctionT;
	}

	public void UnPackTo(IHealthBarDisplayClientFunctionT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.IsVisible = IsVisible;
	}

	public static Offset<IHealthBarDisplayClientFunction> Pack(FlatBufferBuilder builder, IHealthBarDisplayClientFunctionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHealthBarDisplayClientFunction(builder, _o.Type, _o.EntityId, _o.IsVisible);
	}
}
