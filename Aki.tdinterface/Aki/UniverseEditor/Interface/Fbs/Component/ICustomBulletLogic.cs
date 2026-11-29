using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICustomBulletLogic : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECustomBulletLogic Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECustomBulletLogic.TrafficBullet;
			}
			return (ECustomBulletLogic)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICustomBulletLogic GetRootAsICustomBulletLogic(ByteBuffer _bb)
	{
		return GetRootAsICustomBulletLogic(_bb, default);
	}

	public static ICustomBulletLogic GetRootAsICustomBulletLogic(ByteBuffer _bb, ICustomBulletLogic obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomBulletLogic __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICustomBulletLogic> CreateICustomBulletLogic(FlatBufferBuilder builder, ECustomBulletLogic Type = ECustomBulletLogic.TrafficBullet)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICustomBulletLogic(builder);
	}

	public static void StartICustomBulletLogic(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECustomBulletLogic type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICustomBulletLogic> EndICustomBulletLogic(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomBulletLogic>(builder.EndTable());
	}

	public ICustomBulletLogicT UnPack()
	{
		ICustomBulletLogicT customBulletLogicT = new ICustomBulletLogicT();
		UnPackTo(customBulletLogicT);
		return customBulletLogicT;
	}

	public void UnPackTo(ICustomBulletLogicT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICustomBulletLogic> Pack(FlatBufferBuilder builder, ICustomBulletLogicT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICustomBulletLogic(builder, _o.Type);
	}
}
