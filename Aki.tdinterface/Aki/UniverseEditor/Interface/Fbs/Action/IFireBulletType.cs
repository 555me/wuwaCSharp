using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFireBulletType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFireBulletType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFireBulletType.TrackTarget;
			}
			return (EFireBulletType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFireBulletType GetRootAsIFireBulletType(ByteBuffer _bb)
	{
		return GetRootAsIFireBulletType(_bb, default);
	}

	public static IFireBulletType GetRootAsIFireBulletType(ByteBuffer _bb, IFireBulletType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFireBulletType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFireBulletType> CreateIFireBulletType(FlatBufferBuilder builder, EFireBulletType Type = EFireBulletType.TrackTarget)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFireBulletType(builder);
	}

	public static void StartIFireBulletType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFireBulletType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFireBulletType> EndIFireBulletType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFireBulletType>(builder.EndTable());
	}

	public IFireBulletTypeT UnPack()
	{
		IFireBulletTypeT fireBulletTypeT = new IFireBulletTypeT();
		UnPackTo(fireBulletTypeT);
		return fireBulletTypeT;
	}

	public void UnPackTo(IFireBulletTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFireBulletType> Pack(FlatBufferBuilder builder, IFireBulletTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFireBulletType(builder, _o.Type);
	}
}
