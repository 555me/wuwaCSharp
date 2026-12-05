using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILandSlideInteract : IFlatbufferObject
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

	public static ILandSlideInteract GetRootAsILandSlideInteract(ByteBuffer _bb)
	{
		return GetRootAsILandSlideInteract(_bb, default);
	}

	public static ILandSlideInteract GetRootAsILandSlideInteract(ByteBuffer _bb, ILandSlideInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILandSlideInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILandSlideInteract> CreateILandSlideInteract(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILandSlideInteract(builder);
	}

	public static void StartILandSlideInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILandSlideInteract> EndILandSlideInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILandSlideInteract>(builder.EndTable());
	}

	public ILandSlideInteractT UnPack()
	{
		ILandSlideInteractT landSlideInteractT = new ILandSlideInteractT();
		UnPackTo(landSlideInteractT);
		return landSlideInteractT;
	}

	public void UnPackTo(ILandSlideInteractT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILandSlideInteract> Pack(FlatBufferBuilder builder, ILandSlideInteractT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILandSlideInteract(builder, _o.Type);
	}
}
