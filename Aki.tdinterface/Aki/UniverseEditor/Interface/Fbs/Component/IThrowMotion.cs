using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IThrowMotion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EThrowMotion Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EThrowMotion.Projectile;
			}
			return (EThrowMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IThrowMotion GetRootAsIThrowMotion(ByteBuffer _bb)
	{
		return GetRootAsIThrowMotion(_bb, default);
	}

	public static IThrowMotion GetRootAsIThrowMotion(ByteBuffer _bb, IThrowMotion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IThrowMotion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IThrowMotion> CreateIThrowMotion(FlatBufferBuilder builder, EThrowMotion Type = EThrowMotion.Projectile)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIThrowMotion(builder);
	}

	public static void StartIThrowMotion(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EThrowMotion type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IThrowMotion> EndIThrowMotion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IThrowMotion>(builder.EndTable());
	}

	public IThrowMotionT UnPack()
	{
		IThrowMotionT throwMotionT = new IThrowMotionT();
		UnPackTo(throwMotionT);
		return throwMotionT;
	}

	public void UnPackTo(IThrowMotionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IThrowMotion> Pack(FlatBufferBuilder builder, IThrowMotionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIThrowMotion(builder, _o.Type);
	}
}
