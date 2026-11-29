using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IWindProtagonistParkour1 : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWindProtagonistParkour1 GetRootAsIWindProtagonistParkour1(ByteBuffer _bb)
	{
		return GetRootAsIWindProtagonistParkour1(_bb, default);
	}

	public static IWindProtagonistParkour1 GetRootAsIWindProtagonistParkour1(ByteBuffer _bb, IWindProtagonistParkour1 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWindProtagonistParkour1 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWindProtagonistParkour1> CreateIWindProtagonistParkour1(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWindProtagonistParkour1(builder);
	}

	public static void StartIWindProtagonistParkour1(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWindProtagonistParkour1> EndIWindProtagonistParkour1(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWindProtagonistParkour1>(builder.EndTable());
	}

	public IWindProtagonistParkour1T UnPack()
	{
		IWindProtagonistParkour1T windProtagonistParkour1T = new IWindProtagonistParkour1T();
		UnPackTo(windProtagonistParkour1T);
		return windProtagonistParkour1T;
	}

	public void UnPackTo(IWindProtagonistParkour1T _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWindProtagonistParkour1> Pack(FlatBufferBuilder builder, IWindProtagonistParkour1T _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWindProtagonistParkour1(builder, _o.Type);
	}
}
