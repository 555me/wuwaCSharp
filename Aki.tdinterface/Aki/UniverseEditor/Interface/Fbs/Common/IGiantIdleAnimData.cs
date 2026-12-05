using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGiantIdleAnimData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGiantAnimationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGiantAnimationType.Idle;
			}
			return (EGiantAnimationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGiantIdleType IdleType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EGiantIdleType.Common;
			}
			return (EGiantIdleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGiantIdleAnimData GetRootAsIGiantIdleAnimData(ByteBuffer _bb)
	{
		return GetRootAsIGiantIdleAnimData(_bb, default);
	}

	public static IGiantIdleAnimData GetRootAsIGiantIdleAnimData(ByteBuffer _bb, IGiantIdleAnimData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantIdleAnimData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGiantIdleAnimData> CreateIGiantIdleAnimData(FlatBufferBuilder builder, EGiantAnimationType Type = EGiantAnimationType.Idle, EGiantIdleType IdleType = EGiantIdleType.Common)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIdleType(builder, IdleType);
		AddType(builder, Type);
		return EndIGiantIdleAnimData(builder);
	}

	public static void StartIGiantIdleAnimData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGiantAnimationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIdleType(FlatBufferBuilder builder, EGiantIdleType idleType)
	{
		builder.AddByte(1, (byte)idleType, (byte)0);
	}

	public static Offset<IGiantIdleAnimData> EndIGiantIdleAnimData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantIdleAnimData>(builder.EndTable());
	}

	public IGiantIdleAnimDataT UnPack()
	{
		IGiantIdleAnimDataT giantIdleAnimDataT = new IGiantIdleAnimDataT();
		UnPackTo(giantIdleAnimDataT);
		return giantIdleAnimDataT;
	}

	public void UnPackTo(IGiantIdleAnimDataT _o)
	{
		_o.Type = Type;
		_o.IdleType = IdleType;
	}

	public static Offset<IGiantIdleAnimData> Pack(FlatBufferBuilder builder, IGiantIdleAnimDataT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGiantIdleAnimData(builder, _o.Type, _o.IdleType);
	}
}
