using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISubtitleStyleBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESubtitleStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESubtitleStyle.LevelA;
			}
			return (ESubtitleStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISubtitleStyleBase GetRootAsISubtitleStyleBase(ByteBuffer _bb)
	{
		return GetRootAsISubtitleStyleBase(_bb, default);
	}

	public static ISubtitleStyleBase GetRootAsISubtitleStyleBase(ByteBuffer _bb, ISubtitleStyleBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubtitleStyleBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISubtitleStyleBase> CreateISubtitleStyleBase(FlatBufferBuilder builder, ESubtitleStyle Type = ESubtitleStyle.LevelA)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISubtitleStyleBase(builder);
	}

	public static void StartISubtitleStyleBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESubtitleStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISubtitleStyleBase> EndISubtitleStyleBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubtitleStyleBase>(builder.EndTable());
	}

	public ISubtitleStyleBaseT UnPack()
	{
		ISubtitleStyleBaseT subtitleStyleBaseT = new ISubtitleStyleBaseT();
		UnPackTo(subtitleStyleBaseT);
		return subtitleStyleBaseT;
	}

	public void UnPackTo(ISubtitleStyleBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISubtitleStyleBase> Pack(FlatBufferBuilder builder, ISubtitleStyleBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISubtitleStyleBase(builder, _o.Type);
	}
}
