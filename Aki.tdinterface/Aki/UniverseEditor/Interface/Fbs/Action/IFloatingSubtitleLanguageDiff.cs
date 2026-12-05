using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFloatingSubtitleLanguageDiff : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPreprocessOperation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPreprocessOperation.FloatingSubtitleLanguageDiff;
			}
			return (EPreprocessOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFloatingSubtitleLanguageDiff GetRootAsIFloatingSubtitleLanguageDiff(ByteBuffer _bb)
	{
		return GetRootAsIFloatingSubtitleLanguageDiff(_bb, default);
	}

	public static IFloatingSubtitleLanguageDiff GetRootAsIFloatingSubtitleLanguageDiff(ByteBuffer _bb, IFloatingSubtitleLanguageDiff obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFloatingSubtitleLanguageDiff __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFloatingSubtitleLanguageDiff> CreateIFloatingSubtitleLanguageDiff(FlatBufferBuilder builder, EPreprocessOperation Type = EPreprocessOperation.FloatingSubtitleLanguageDiff)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFloatingSubtitleLanguageDiff(builder);
	}

	public static void StartIFloatingSubtitleLanguageDiff(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPreprocessOperation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFloatingSubtitleLanguageDiff> EndIFloatingSubtitleLanguageDiff(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFloatingSubtitleLanguageDiff>(builder.EndTable());
	}

	public IFloatingSubtitleLanguageDiffT UnPack()
	{
		IFloatingSubtitleLanguageDiffT floatingSubtitleLanguageDiffT = new IFloatingSubtitleLanguageDiffT();
		UnPackTo(floatingSubtitleLanguageDiffT);
		return floatingSubtitleLanguageDiffT;
	}

	public void UnPackTo(IFloatingSubtitleLanguageDiffT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFloatingSubtitleLanguageDiff> Pack(FlatBufferBuilder builder, IFloatingSubtitleLanguageDiffT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFloatingSubtitleLanguageDiff(builder, _o.Type);
	}
}
