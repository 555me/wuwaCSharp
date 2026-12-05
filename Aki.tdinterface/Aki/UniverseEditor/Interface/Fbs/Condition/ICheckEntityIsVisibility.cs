using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEntityIsVisibility : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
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

	public static ICheckEntityIsVisibility GetRootAsICheckEntityIsVisibility(ByteBuffer _bb)
	{
		return GetRootAsICheckEntityIsVisibility(_bb, default);
	}

	public static ICheckEntityIsVisibility GetRootAsICheckEntityIsVisibility(ByteBuffer _bb, ICheckEntityIsVisibility obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEntityIsVisibility __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckEntityIsVisibility> CreateICheckEntityIsVisibility(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int EntityId = 0, bool IsVisible = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEntityId(builder, EntityId);
		AddIsVisible(builder, IsVisible);
		AddType(builder, Type);
		return EndICheckEntityIsVisibility(builder);
	}

	public static void StartICheckEntityIsVisibility(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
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

	public static Offset<ICheckEntityIsVisibility> EndICheckEntityIsVisibility(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckEntityIsVisibility>(builder.EndTable());
	}

	public ICheckEntityIsVisibilityT UnPack()
	{
		ICheckEntityIsVisibilityT checkEntityIsVisibilityT = new ICheckEntityIsVisibilityT();
		UnPackTo(checkEntityIsVisibilityT);
		return checkEntityIsVisibilityT;
	}

	public void UnPackTo(ICheckEntityIsVisibilityT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.IsVisible = IsVisible;
	}

	public static Offset<ICheckEntityIsVisibility> Pack(FlatBufferBuilder builder, ICheckEntityIsVisibilityT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckEntityIsVisibility(builder, _o.Type, _o.EntityId, _o.IsVisible);
	}
}
