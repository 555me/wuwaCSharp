using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcStandbyShowFinitelyInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Montage
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IMontageId? RegisteredMontageId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FaceExpressionId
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

	public int Time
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

	public IIgnoreEntityIdsCollision? IgnoreEntityCollision
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IIgnoreEntityIdsCollision).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static INpcStandbyShowFinitelyInfo GetRootAsINpcStandbyShowFinitelyInfo(ByteBuffer _bb)
	{
		return GetRootAsINpcStandbyShowFinitelyInfo(_bb, default);
	}

	public static INpcStandbyShowFinitelyInfo GetRootAsINpcStandbyShowFinitelyInfo(ByteBuffer _bb, INpcStandbyShowFinitelyInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcStandbyShowFinitelyInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMontageBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetMontageArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<INpcStandbyShowFinitelyInfo> CreateINpcStandbyShowFinitelyInfo(FlatBufferBuilder builder, StringOffset MontageOffset = default(StringOffset), Offset<IMontageId> RegisteredMontageIdOffset = default(Offset<IMontageId>), int FaceExpressionId = 0, int Time = 0, Offset<IIgnoreEntityIdsCollision> IgnoreEntityCollisionOffset = default(Offset<IIgnoreEntityIdsCollision>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddIgnoreEntityCollision(builder, IgnoreEntityCollisionOffset);
		AddTime(builder, Time);
		AddFaceExpressionId(builder, FaceExpressionId);
		AddRegisteredMontageId(builder, RegisteredMontageIdOffset);
		AddMontage(builder, MontageOffset);
		AddNullMask(builder, NullMask);
		return EndINpcStandbyShowFinitelyInfo(builder);
	}

	public static void StartINpcStandbyShowFinitelyInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddMontage(FlatBufferBuilder builder, StringOffset montageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, montageOffset.Value, 0);
	}

	public static void AddRegisteredMontageId(FlatBufferBuilder builder, Offset<IMontageId> registeredMontageIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, registeredMontageIdOffset.Value, 0);
	}

	public static void AddFaceExpressionId(FlatBufferBuilder builder, int faceExpressionId)
	{
		builder.AddInt(2, faceExpressionId, 0);
	}

	public static void AddTime(FlatBufferBuilder builder, int time)
	{
		builder.AddInt(3, time, 0);
	}

	public static void AddIgnoreEntityCollision(FlatBufferBuilder builder, Offset<IIgnoreEntityIdsCollision> ignoreEntityCollisionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, ignoreEntityCollisionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<INpcStandbyShowFinitelyInfo> EndINpcStandbyShowFinitelyInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcStandbyShowFinitelyInfo>(builder.EndTable());
	}

	public INpcStandbyShowFinitelyInfoT UnPack()
	{
		INpcStandbyShowFinitelyInfoT npcStandbyShowFinitelyInfoT = new INpcStandbyShowFinitelyInfoT();
		UnPackTo(npcStandbyShowFinitelyInfoT);
		return npcStandbyShowFinitelyInfoT;
	}

	public void UnPackTo(INpcStandbyShowFinitelyInfoT _o)
	{
		_o.Montage = Montage;
		_o.RegisteredMontageId = (RegisteredMontageId.HasValue ? RegisteredMontageId.Value.UnPack() : null);
		_o.FaceExpressionId = FaceExpressionId;
		_o.Time = Time;
		_o.IgnoreEntityCollision = (IgnoreEntityCollision.HasValue ? IgnoreEntityCollision.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<INpcStandbyShowFinitelyInfo> Pack(FlatBufferBuilder builder, INpcStandbyShowFinitelyInfoT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset montageOffset = ((_o.Montage == null) ? default(StringOffset) : builder.CreateString(_o.Montage));
		Offset<IMontageId> registeredMontageIdOffset = ((_o.RegisteredMontageId == null) ? default(Offset<IMontageId>) : IMontageId.Pack(builder, _o.RegisteredMontageId));
		Offset<IIgnoreEntityIdsCollision> ignoreEntityCollisionOffset = ((_o.IgnoreEntityCollision == null) ? default(Offset<IIgnoreEntityIdsCollision>) : IIgnoreEntityIdsCollision.Pack(builder, _o.IgnoreEntityCollision));
		return CreateINpcStandbyShowFinitelyInfo(builder, montageOffset, registeredMontageIdOffset, _o.FaceExpressionId, _o.Time, ignoreEntityCollisionOffset, _o.NullMask);
	}
}
