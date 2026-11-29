using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IProgressBarLeftType : IFlatbufferObject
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

	public static IProgressBarLeftType GetRootAsIProgressBarLeftType(ByteBuffer _bb)
	{
		return GetRootAsIProgressBarLeftType(_bb, default);
	}

	public static IProgressBarLeftType GetRootAsIProgressBarLeftType(ByteBuffer _bb, IProgressBarLeftType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProgressBarLeftType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IProgressBarLeftType> CreateIProgressBarLeftType(FlatBufferBuilder builder, EProgressBarLeftType Type = EProgressBarLeftType.UseCount)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIProgressBarLeftType(builder);
	}

	public static void StartIProgressBarLeftType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EProgressBarLeftType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IProgressBarLeftType> EndIProgressBarLeftType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProgressBarLeftType>(builder.EndTable());
	}

	public IProgressBarLeftTypeT UnPack()
	{
		IProgressBarLeftTypeT progressBarLeftTypeT = new IProgressBarLeftTypeT();
		UnPackTo(progressBarLeftTypeT);
		return progressBarLeftTypeT;
	}

	public void UnPackTo(IProgressBarLeftTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IProgressBarLeftType> Pack(FlatBufferBuilder builder, IProgressBarLeftTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIProgressBarLeftType(builder, _o.Type);
	}
}
