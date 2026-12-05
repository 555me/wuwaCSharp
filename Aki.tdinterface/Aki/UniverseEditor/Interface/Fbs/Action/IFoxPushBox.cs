using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFoxPushBox : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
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

	public int CollisionRadius
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string SendEntityEventOnSplineFinish
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFoxPushBox GetRootAsIFoxPushBox(ByteBuffer _bb)
	{
		return GetRootAsIFoxPushBox(_bb, default);
	}

	public static IFoxPushBox GetRootAsIFoxPushBox(ByteBuffer _bb, IFoxPushBox obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFoxPushBox __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSendEntityEventOnSplineFinishBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetSendEntityEventOnSplineFinishArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IFoxPushBox> CreateIFoxPushBox(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, int EntityId = 0, int CollisionRadius = 0, int SplineEntityId = 0, StringOffset SendEntityEventOnSplineFinishOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddSendEntityEventOnSplineFinish(builder, SendEntityEventOnSplineFinishOffset);
		AddSplineEntityId(builder, SplineEntityId);
		AddCollisionRadius(builder, CollisionRadius);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndIFoxPushBox(builder);
	}

	public static void StartIFoxPushBox(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddCollisionRadius(FlatBufferBuilder builder, int collisionRadius)
	{
		builder.AddInt(2, collisionRadius, 0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(3, splineEntityId, 0);
	}

	public static void AddSendEntityEventOnSplineFinish(FlatBufferBuilder builder, StringOffset sendEntityEventOnSplineFinishOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, sendEntityEventOnSplineFinishOffset.Value, 0);
	}

	public static Offset<IFoxPushBox> EndIFoxPushBox(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFoxPushBox>(builder.EndTable());
	}

	public IFoxPushBoxT UnPack()
	{
		IFoxPushBoxT foxPushBoxT = new IFoxPushBoxT();
		UnPackTo(foxPushBoxT);
		return foxPushBoxT;
	}

	public void UnPackTo(IFoxPushBoxT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.CollisionRadius = CollisionRadius;
		_o.SplineEntityId = SplineEntityId;
		_o.SendEntityEventOnSplineFinish = SendEntityEventOnSplineFinish;
	}

	public static Offset<IFoxPushBox> Pack(FlatBufferBuilder builder, IFoxPushBoxT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset sendEntityEventOnSplineFinishOffset = ((_o.SendEntityEventOnSplineFinish == null) ? default(StringOffset) : builder.CreateString(_o.SendEntityEventOnSplineFinish));
		return CreateIFoxPushBox(builder, _o.Type, _o.EntityId, _o.CollisionRadius, _o.SplineEntityId, sendEntityEventOnSplineFinishOffset);
	}
}
