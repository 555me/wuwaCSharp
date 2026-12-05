using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IManipulate : IFlatbufferObject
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

	public int TargetEntityId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IManipulate GetRootAsIManipulate(ByteBuffer _bb)
	{
		return GetRootAsIManipulate(_bb, default);
	}

	public static IManipulate GetRootAsIManipulate(ByteBuffer _bb, IManipulate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IManipulate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IManipulate> CreateIManipulate(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, int TargetEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetEntityId(builder, TargetEntityId);
		AddType(builder, Type);
		return EndIManipulate(builder);
	}

	public static void StartIManipulate(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetEntityId(FlatBufferBuilder builder, int targetEntityId)
	{
		builder.AddInt(1, targetEntityId, 0);
	}

	public static Offset<IManipulate> EndIManipulate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IManipulate>(builder.EndTable());
	}

	public IManipulateT UnPack()
	{
		IManipulateT manipulateT = new IManipulateT();
		UnPackTo(manipulateT);
		return manipulateT;
	}

	public void UnPackTo(IManipulateT _o)
	{
		_o.Type = Type;
		_o.TargetEntityId = TargetEntityId;
	}

	public static Offset<IManipulate> Pack(FlatBufferBuilder builder, IManipulateT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIManipulate(builder, _o.Type, _o.TargetEntityId);
	}
}
