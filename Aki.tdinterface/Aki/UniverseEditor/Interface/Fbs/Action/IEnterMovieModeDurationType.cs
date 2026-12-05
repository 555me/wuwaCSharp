using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnterMovieModeDurationType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnterMovieModeDurationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnterMovieModeDurationType.BorderAnimFinished;
			}
			return (EEnterMovieModeDurationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnterMovieModeDurationType GetRootAsIEnterMovieModeDurationType(ByteBuffer _bb)
	{
		return GetRootAsIEnterMovieModeDurationType(_bb, default);
	}

	public static IEnterMovieModeDurationType GetRootAsIEnterMovieModeDurationType(ByteBuffer _bb, IEnterMovieModeDurationType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterMovieModeDurationType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnterMovieModeDurationType> CreateIEnterMovieModeDurationType(FlatBufferBuilder builder, EEnterMovieModeDurationType Type = EEnterMovieModeDurationType.BorderAnimFinished)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEnterMovieModeDurationType(builder);
	}

	public static void StartIEnterMovieModeDurationType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEnterMovieModeDurationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEnterMovieModeDurationType> EndIEnterMovieModeDurationType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterMovieModeDurationType>(builder.EndTable());
	}

	public IEnterMovieModeDurationTypeT UnPack()
	{
		IEnterMovieModeDurationTypeT enterMovieModeDurationTypeT = new IEnterMovieModeDurationTypeT();
		UnPackTo(enterMovieModeDurationTypeT);
		return enterMovieModeDurationTypeT;
	}

	public void UnPackTo(IEnterMovieModeDurationTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEnterMovieModeDurationType> Pack(FlatBufferBuilder builder, IEnterMovieModeDurationTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnterMovieModeDurationType(builder, _o.Type);
	}
}
