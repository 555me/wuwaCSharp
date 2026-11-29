using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IWarningPreformType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWarningPreformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWarningPreformType.FadeInScreen;
			}
			return (EWarningPreformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWarningPreformType GetRootAsIWarningPreformType(ByteBuffer _bb)
	{
		return GetRootAsIWarningPreformType(_bb, default);
	}

	public static IWarningPreformType GetRootAsIWarningPreformType(ByteBuffer _bb, IWarningPreformType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWarningPreformType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWarningPreformType> CreateIWarningPreformType(FlatBufferBuilder builder, EWarningPreformType Type = EWarningPreformType.FadeInScreen)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWarningPreformType(builder);
	}

	public static void StartIWarningPreformType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EWarningPreformType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWarningPreformType> EndIWarningPreformType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWarningPreformType>(builder.EndTable());
	}

	public IWarningPreformTypeT UnPack()
	{
		IWarningPreformTypeT warningPreformTypeT = new IWarningPreformTypeT();
		UnPackTo(warningPreformTypeT);
		return warningPreformTypeT;
	}

	public void UnPackTo(IWarningPreformTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWarningPreformType> Pack(FlatBufferBuilder builder, IWarningPreformTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWarningPreformType(builder, _o.Type);
	}
}
