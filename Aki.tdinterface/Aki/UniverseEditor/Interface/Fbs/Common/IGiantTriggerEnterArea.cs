using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGiantTriggerEnterArea : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGiantTriggerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGiantTriggerType.RoleState;
			}
			return (EGiantTriggerType)__p.bb.Get(num + __p.bb_pos);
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

	public static IGiantTriggerEnterArea GetRootAsIGiantTriggerEnterArea(ByteBuffer _bb)
	{
		return GetRootAsIGiantTriggerEnterArea(_bb, default);
	}

	public static IGiantTriggerEnterArea GetRootAsIGiantTriggerEnterArea(ByteBuffer _bb, IGiantTriggerEnterArea obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantTriggerEnterArea __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGiantTriggerEnterArea> CreateIGiantTriggerEnterArea(FlatBufferBuilder builder, EGiantTriggerType Type = EGiantTriggerType.RoleState, int AreaId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAreaId(builder, AreaId);
		AddType(builder, Type);
		return EndIGiantTriggerEnterArea(builder);
	}

	public static void StartIGiantTriggerEnterArea(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGiantTriggerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAreaId(FlatBufferBuilder builder, int areaId)
	{
		builder.AddInt(1, areaId, 0);
	}

	public static Offset<IGiantTriggerEnterArea> EndIGiantTriggerEnterArea(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantTriggerEnterArea>(builder.EndTable());
	}

	public IGiantTriggerEnterAreaT UnPack()
	{
		IGiantTriggerEnterAreaT giantTriggerEnterAreaT = new IGiantTriggerEnterAreaT();
		UnPackTo(giantTriggerEnterAreaT);
		return giantTriggerEnterAreaT;
	}

	public void UnPackTo(IGiantTriggerEnterAreaT _o)
	{
		_o.Type = Type;
		_o.AreaId = AreaId;
	}

	public static Offset<IGiantTriggerEnterArea> Pack(FlatBufferBuilder builder, IGiantTriggerEnterAreaT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGiantTriggerEnterArea(builder, _o.Type, _o.AreaId);
	}
}
