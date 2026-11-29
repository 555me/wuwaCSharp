using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetEntityPos : IFlatbufferObject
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

	public IPosA? Pos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Rot
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ISetEntityPos GetRootAsISetEntityPos(ByteBuffer _bb)
	{
		return GetRootAsISetEntityPos(_bb, default);
	}

	public static ISetEntityPos GetRootAsISetEntityPos(ByteBuffer _bb, ISetEntityPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetEntityPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetEntityPos> CreateISetEntityPos(FlatBufferBuilder builder, int EntityId = 0, Offset<IPosA> PosOffset = default(Offset<IPosA>), Offset<IVectorInfo> RotOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRot(builder, RotOffset);
		AddPos(builder, PosOffset);
		AddEntityId(builder, EntityId);
		return EndISetEntityPos(builder);
	}

	public static void StartISetEntityPos(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IPosA> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, posOffset.Value, 0);
	}

	public static void AddRot(FlatBufferBuilder builder, Offset<IVectorInfo> rotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rotOffset.Value, 0);
	}

	public static Offset<ISetEntityPos> EndISetEntityPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetEntityPos>(builder.EndTable());
	}

	public ISetEntityPosT UnPack()
	{
		ISetEntityPosT setEntityPosT = new ISetEntityPosT();
		UnPackTo(setEntityPosT);
		return setEntityPosT;
	}

	public void UnPackTo(ISetEntityPosT _o)
	{
		_o.EntityId = EntityId;
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
		_o.Rot = (Rot.HasValue ? Rot.Value.UnPack() : null);
	}

	public static Offset<ISetEntityPos> Pack(FlatBufferBuilder builder, ISetEntityPosT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosA> posOffset = ((_o.Pos == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.Pos));
		Offset<IVectorInfo> rotOffset = ((_o.Rot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rot));
		return CreateISetEntityPos(builder, _o.EntityId, posOffset, rotOffset);
	}
}
