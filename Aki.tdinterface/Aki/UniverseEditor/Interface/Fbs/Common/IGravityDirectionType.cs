using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGravityDirectionType : IFlatbufferObject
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

	public static IGravityDirectionType GetRootAsIGravityDirectionType(ByteBuffer _bb)
	{
		return GetRootAsIGravityDirectionType(_bb, default);
	}

	public static IGravityDirectionType GetRootAsIGravityDirectionType(ByteBuffer _bb, IGravityDirectionType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGravityDirectionType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGravityDirectionType> CreateIGravityDirectionType(FlatBufferBuilder builder, EGravityDirectionType Type = EGravityDirectionType.SelfRotation)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIGravityDirectionType(builder);
	}

	public static void StartIGravityDirectionType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGravityDirectionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IGravityDirectionType> EndIGravityDirectionType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGravityDirectionType>(builder.EndTable());
	}

	public IGravityDirectionTypeT UnPack()
	{
		IGravityDirectionTypeT gravityDirectionTypeT = new IGravityDirectionTypeT();
		UnPackTo(gravityDirectionTypeT);
		return gravityDirectionTypeT;
	}

	public void UnPackTo(IGravityDirectionTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IGravityDirectionType> Pack(FlatBufferBuilder builder, IGravityDirectionTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGravityDirectionType(builder, _o.Type);
	}
}
