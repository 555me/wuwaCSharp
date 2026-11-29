using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IEntityDirection : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public IVectorInfo? GravityDirection
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityDirection GetRootAsIEntityDirection(ByteBuffer _bb)
	{
		return GetRootAsIEntityDirection(_bb, default);
	}

	public static IEntityDirection GetRootAsIEntityDirection(ByteBuffer _bb, IEntityDirection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityDirection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityDirection> CreateIEntityDirection(FlatBufferBuilder builder, int EntityId = 0, Offset<IVectorInfo> GravityDirectionOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGravityDirection(builder, GravityDirectionOffset);
		AddEntityId(builder, EntityId);
		return EndIEntityDirection(builder);
	}

	public static void StartIEntityDirection(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddGravityDirection(FlatBufferBuilder builder, Offset<IVectorInfo> gravityDirectionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, gravityDirectionOffset.Value, 0);
	}

	public static Offset<IEntityDirection> EndIEntityDirection(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityDirection>(builder.EndTable());
	}

	public IEntityDirectionT UnPack()
	{
		IEntityDirectionT entityDirectionT = new IEntityDirectionT();
		UnPackTo(entityDirectionT);
		return entityDirectionT;
	}

	public void UnPackTo(IEntityDirectionT _o)
	{
		_o.EntityId = EntityId;
		_o.GravityDirection = (GravityDirection.HasValue ? GravityDirection.Value.UnPack() : null);
	}

	public static Offset<IEntityDirection> Pack(FlatBufferBuilder builder, IEntityDirectionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> gravityDirectionOffset = ((_o.GravityDirection == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.GravityDirection));
		return CreateIEntityDirection(builder, _o.EntityId, gravityDirectionOffset);
	}
}
