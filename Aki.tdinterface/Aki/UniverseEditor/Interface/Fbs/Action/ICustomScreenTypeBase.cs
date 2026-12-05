using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICustomScreenTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECustomScreenType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECustomScreenType.Spine;
			}
			return (ECustomScreenType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICustomScreenTypeBase GetRootAsICustomScreenTypeBase(ByteBuffer _bb)
	{
		return GetRootAsICustomScreenTypeBase(_bb, default);
	}

	public static ICustomScreenTypeBase GetRootAsICustomScreenTypeBase(ByteBuffer _bb, ICustomScreenTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomScreenTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICustomScreenTypeBase> CreateICustomScreenTypeBase(FlatBufferBuilder builder, ECustomScreenType Type = ECustomScreenType.Spine)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICustomScreenTypeBase(builder);
	}

	public static void StartICustomScreenTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECustomScreenType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICustomScreenTypeBase> EndICustomScreenTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomScreenTypeBase>(builder.EndTable());
	}

	public ICustomScreenTypeBaseT UnPack()
	{
		ICustomScreenTypeBaseT customScreenTypeBaseT = new ICustomScreenTypeBaseT();
		UnPackTo(customScreenTypeBaseT);
		return customScreenTypeBaseT;
	}

	public void UnPackTo(ICustomScreenTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICustomScreenTypeBase> Pack(FlatBufferBuilder builder, ICustomScreenTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICustomScreenTypeBase(builder, _o.Type);
	}
}
