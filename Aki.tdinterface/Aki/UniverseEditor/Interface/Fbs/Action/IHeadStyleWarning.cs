using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHeadStyleWarning : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHeadStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHeadStyle.Normal;
			}
			return (EHeadStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHeadStyleWarning GetRootAsIHeadStyleWarning(ByteBuffer _bb)
	{
		return GetRootAsIHeadStyleWarning(_bb, default);
	}

	public static IHeadStyleWarning GetRootAsIHeadStyleWarning(ByteBuffer _bb, IHeadStyleWarning obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHeadStyleWarning __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHeadStyleWarning> CreateIHeadStyleWarning(FlatBufferBuilder builder, EHeadStyle Type = EHeadStyle.Normal)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHeadStyleWarning(builder);
	}

	public static void StartIHeadStyleWarning(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EHeadStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHeadStyleWarning> EndIHeadStyleWarning(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHeadStyleWarning>(builder.EndTable());
	}

	public IHeadStyleWarningT UnPack()
	{
		IHeadStyleWarningT headStyleWarningT = new IHeadStyleWarningT();
		UnPackTo(headStyleWarningT);
		return headStyleWarningT;
	}

	public void UnPackTo(IHeadStyleWarningT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHeadStyleWarning> Pack(FlatBufferBuilder builder, IHeadStyleWarningT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHeadStyleWarning(builder, _o.Type);
	}
}
