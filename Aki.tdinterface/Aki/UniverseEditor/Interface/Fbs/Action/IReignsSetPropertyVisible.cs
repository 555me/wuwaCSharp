using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IReignsSetPropertyVisible : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PropertyId
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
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

	public static IReignsSetPropertyVisible GetRootAsIReignsSetPropertyVisible(ByteBuffer _bb)
	{
		return GetRootAsIReignsSetPropertyVisible(_bb, default);
	}

	public static IReignsSetPropertyVisible GetRootAsIReignsSetPropertyVisible(ByteBuffer _bb, IReignsSetPropertyVisible obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReignsSetPropertyVisible __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IReignsSetPropertyVisible> CreateIReignsSetPropertyVisible(FlatBufferBuilder builder, int PropertyId = 0, bool IsVisible = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPropertyId(builder, PropertyId);
		AddIsVisible(builder, IsVisible);
		return EndIReignsSetPropertyVisible(builder);
	}

	public static void StartIReignsSetPropertyVisible(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPropertyId(FlatBufferBuilder builder, int propertyId)
	{
		builder.AddInt(0, propertyId, 0);
	}

	public static void AddIsVisible(FlatBufferBuilder builder, bool isVisible)
	{
		builder.AddBool(1, isVisible, false);
	}

	public static Offset<IReignsSetPropertyVisible> EndIReignsSetPropertyVisible(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReignsSetPropertyVisible>(builder.EndTable());
	}

	public IReignsSetPropertyVisibleT UnPack()
	{
		IReignsSetPropertyVisibleT reignsSetPropertyVisibleT = new IReignsSetPropertyVisibleT();
		UnPackTo(reignsSetPropertyVisibleT);
		return reignsSetPropertyVisibleT;
	}

	public void UnPackTo(IReignsSetPropertyVisibleT _o)
	{
		_o.PropertyId = PropertyId;
		_o.IsVisible = IsVisible;
	}

	public static Offset<IReignsSetPropertyVisible> Pack(FlatBufferBuilder builder, IReignsSetPropertyVisibleT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIReignsSetPropertyVisible(builder, _o.PropertyId, _o.IsVisible);
	}
}
