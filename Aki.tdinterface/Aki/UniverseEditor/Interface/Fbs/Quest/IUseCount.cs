using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IUseCount : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProgressBarLeftType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProgressBarLeftType.UseCount;
			}
			return (EProgressBarLeftType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUseCount GetRootAsIUseCount(ByteBuffer _bb)
	{
		return GetRootAsIUseCount(_bb, default);
	}

	public static IUseCount GetRootAsIUseCount(ByteBuffer _bb, IUseCount obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUseCount __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUseCount> CreateIUseCount(FlatBufferBuilder builder, EProgressBarLeftType Type = EProgressBarLeftType.UseCount)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIUseCount(builder);
	}

	public static void StartIUseCount(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EProgressBarLeftType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IUseCount> EndIUseCount(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUseCount>(builder.EndTable());
	}

	public IUseCountT UnPack()
	{
		IUseCountT useCountT = new IUseCountT();
		UnPackTo(useCountT);
		return useCountT;
	}

	public void UnPackTo(IUseCountT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IUseCount> Pack(FlatBufferBuilder builder, IUseCountT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUseCount(builder, _o.Type);
	}
}
