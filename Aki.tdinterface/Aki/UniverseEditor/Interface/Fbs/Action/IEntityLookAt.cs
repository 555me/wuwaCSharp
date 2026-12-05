using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEntityLookAt : IFlatbufferObject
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

	public IVectorInfo? Pos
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

	public bool CameraMove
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityLookAt GetRootAsIEntityLookAt(ByteBuffer _bb)
	{
		return GetRootAsIEntityLookAt(_bb, default);
	}

	public static IEntityLookAt GetRootAsIEntityLookAt(ByteBuffer _bb, IEntityLookAt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityLookAt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityLookAt> CreateIEntityLookAt(FlatBufferBuilder builder, int EntityId = 0, Offset<IVectorInfo> PosOffset = default(Offset<IVectorInfo>), bool CameraMove = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPos(builder, PosOffset);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddCameraMove(builder, CameraMove);
		return EndIEntityLookAt(builder);
	}

	public static void StartIEntityLookAt(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IVectorInfo> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, posOffset.Value, 0);
	}

	public static void AddCameraMove(FlatBufferBuilder builder, bool cameraMove)
	{
		builder.AddBool(2, cameraMove, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IEntityLookAt> EndIEntityLookAt(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityLookAt>(builder.EndTable());
	}

	public IEntityLookAtT UnPack()
	{
		IEntityLookAtT entityLookAtT = new IEntityLookAtT();
		UnPackTo(entityLookAtT);
		return entityLookAtT;
	}

	public void UnPackTo(IEntityLookAtT _o)
	{
		_o.EntityId = EntityId;
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
		_o.CameraMove = CameraMove;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityLookAt> Pack(FlatBufferBuilder builder, IEntityLookAtT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> posOffset = ((_o.Pos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Pos));
		return CreateIEntityLookAt(builder, _o.EntityId, posOffset, _o.CameraMove, _o.NullMask);
	}
}
