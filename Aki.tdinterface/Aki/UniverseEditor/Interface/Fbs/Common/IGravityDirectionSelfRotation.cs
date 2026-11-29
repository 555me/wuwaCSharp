using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGravityDirectionSelfRotation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGravityDirectionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGravityDirectionType.SelfRotation;
			}
			return (EGravityDirectionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGravityDirectionSelfRotation GetRootAsIGravityDirectionSelfRotation(ByteBuffer _bb)
	{
		return GetRootAsIGravityDirectionSelfRotation(_bb, default);
	}

	public static IGravityDirectionSelfRotation GetRootAsIGravityDirectionSelfRotation(ByteBuffer _bb, IGravityDirectionSelfRotation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGravityDirectionSelfRotation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGravityDirectionSelfRotation> CreateIGravityDirectionSelfRotation(FlatBufferBuilder builder, EGravityDirectionType Type = EGravityDirectionType.SelfRotation)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIGravityDirectionSelfRotation(builder);
	}

	public static void StartIGravityDirectionSelfRotation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGravityDirectionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IGravityDirectionSelfRotation> EndIGravityDirectionSelfRotation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGravityDirectionSelfRotation>(builder.EndTable());
	}

	public IGravityDirectionSelfRotationT UnPack()
	{
		IGravityDirectionSelfRotationT gravityDirectionSelfRotationT = new IGravityDirectionSelfRotationT();
		UnPackTo(gravityDirectionSelfRotationT);
		return gravityDirectionSelfRotationT;
	}

	public void UnPackTo(IGravityDirectionSelfRotationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IGravityDirectionSelfRotation> Pack(FlatBufferBuilder builder, IGravityDirectionSelfRotationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGravityDirectionSelfRotation(builder, _o.Type);
	}
}
