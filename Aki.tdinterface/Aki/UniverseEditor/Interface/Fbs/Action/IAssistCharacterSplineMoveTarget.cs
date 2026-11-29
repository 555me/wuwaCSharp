using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAssistCharacterSplineMoveTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineMoveTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineMoveTargetType.Entity;
			}
			return (ESplineMoveTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TrailRoleId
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

	public static IAssistCharacterSplineMoveTarget GetRootAsIAssistCharacterSplineMoveTarget(ByteBuffer _bb)
	{
		return GetRootAsIAssistCharacterSplineMoveTarget(_bb, default);
	}

	public static IAssistCharacterSplineMoveTarget GetRootAsIAssistCharacterSplineMoveTarget(ByteBuffer _bb, IAssistCharacterSplineMoveTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAssistCharacterSplineMoveTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAssistCharacterSplineMoveTarget> CreateIAssistCharacterSplineMoveTarget(FlatBufferBuilder builder, ESplineMoveTargetType Type = ESplineMoveTargetType.Entity, int TrailRoleId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTrailRoleId(builder, TrailRoleId);
		AddType(builder, Type);
		return EndIAssistCharacterSplineMoveTarget(builder);
	}

	public static void StartIAssistCharacterSplineMoveTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineMoveTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTrailRoleId(FlatBufferBuilder builder, int trailRoleId)
	{
		builder.AddInt(1, trailRoleId, 0);
	}

	public static Offset<IAssistCharacterSplineMoveTarget> EndIAssistCharacterSplineMoveTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAssistCharacterSplineMoveTarget>(builder.EndTable());
	}

	public IAssistCharacterSplineMoveTargetT UnPack()
	{
		IAssistCharacterSplineMoveTargetT assistCharacterSplineMoveTargetT = new IAssistCharacterSplineMoveTargetT();
		UnPackTo(assistCharacterSplineMoveTargetT);
		return assistCharacterSplineMoveTargetT;
	}

	public void UnPackTo(IAssistCharacterSplineMoveTargetT _o)
	{
		_o.Type = Type;
		_o.TrailRoleId = TrailRoleId;
	}

	public static Offset<IAssistCharacterSplineMoveTarget> Pack(FlatBufferBuilder builder, IAssistCharacterSplineMoveTargetT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAssistCharacterSplineMoveTarget(builder, _o.Type, _o.TrailRoleId);
	}
}
