using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnterMovieCameraType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMovieCameraType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMovieCameraType.Common;
			}
			return (EMovieCameraType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnterMovieCameraType GetRootAsIEnterMovieCameraType(ByteBuffer _bb)
	{
		return GetRootAsIEnterMovieCameraType(_bb, default);
	}

	public static IEnterMovieCameraType GetRootAsIEnterMovieCameraType(ByteBuffer _bb, IEnterMovieCameraType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterMovieCameraType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnterMovieCameraType> CreateIEnterMovieCameraType(FlatBufferBuilder builder, EMovieCameraType Type = EMovieCameraType.Common)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEnterMovieCameraType(builder);
	}

	public static void StartIEnterMovieCameraType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMovieCameraType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEnterMovieCameraType> EndIEnterMovieCameraType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterMovieCameraType>(builder.EndTable());
	}

	public IEnterMovieCameraTypeT UnPack()
	{
		IEnterMovieCameraTypeT enterMovieCameraTypeT = new IEnterMovieCameraTypeT();
		UnPackTo(enterMovieCameraTypeT);
		return enterMovieCameraTypeT;
	}

	public void UnPackTo(IEnterMovieCameraTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEnterMovieCameraType> Pack(FlatBufferBuilder builder, IEnterMovieCameraTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnterMovieCameraType(builder, _o.Type);
	}
}
