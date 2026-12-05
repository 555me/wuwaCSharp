using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IWindProtagonistParkour3 : IFlatbufferObject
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

	public static IWindProtagonistParkour3 GetRootAsIWindProtagonistParkour3(ByteBuffer _bb)
	{
		return GetRootAsIWindProtagonistParkour3(_bb, default);
	}

	public static IWindProtagonistParkour3 GetRootAsIWindProtagonistParkour3(ByteBuffer _bb, IWindProtagonistParkour3 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWindProtagonistParkour3 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWindProtagonistParkour3> CreateIWindProtagonistParkour3(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWindProtagonistParkour3(builder);
	}

	public static void StartIWindProtagonistParkour3(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWindProtagonistParkour3> EndIWindProtagonistParkour3(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWindProtagonistParkour3>(builder.EndTable());
	}

	public IWindProtagonistParkour3T UnPack()
	{
		IWindProtagonistParkour3T windProtagonistParkour3T = new IWindProtagonistParkour3T();
		UnPackTo(windProtagonistParkour3T);
		return windProtagonistParkour3T;
	}

	public void UnPackTo(IWindProtagonistParkour3T _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWindProtagonistParkour3> Pack(FlatBufferBuilder builder, IWindProtagonistParkour3T _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWindProtagonistParkour3(builder, _o.Type);
	}
}
