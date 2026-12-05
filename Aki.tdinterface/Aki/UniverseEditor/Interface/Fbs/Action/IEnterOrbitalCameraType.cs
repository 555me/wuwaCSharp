using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnterOrbitalCameraType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnterOrbitalCameraType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnterOrbitalCameraType.ControlByMove;
			}
			return (EEnterOrbitalCameraType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnterOrbitalCameraType GetRootAsIEnterOrbitalCameraType(ByteBuffer _bb)
	{
		return GetRootAsIEnterOrbitalCameraType(_bb, default);
	}

	public static IEnterOrbitalCameraType GetRootAsIEnterOrbitalCameraType(ByteBuffer _bb, IEnterOrbitalCameraType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterOrbitalCameraType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnterOrbitalCameraType> CreateIEnterOrbitalCameraType(FlatBufferBuilder builder, EEnterOrbitalCameraType Type = EEnterOrbitalCameraType.ControlByMove)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEnterOrbitalCameraType(builder);
	}

	public static void StartIEnterOrbitalCameraType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEnterOrbitalCameraType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEnterOrbitalCameraType> EndIEnterOrbitalCameraType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterOrbitalCameraType>(builder.EndTable());
	}

	public IEnterOrbitalCameraTypeT UnPack()
	{
		IEnterOrbitalCameraTypeT enterOrbitalCameraTypeT = new IEnterOrbitalCameraTypeT();
		UnPackTo(enterOrbitalCameraTypeT);
		return enterOrbitalCameraTypeT;
	}

	public void UnPackTo(IEnterOrbitalCameraTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEnterOrbitalCameraType> Pack(FlatBufferBuilder builder, IEnterOrbitalCameraTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnterOrbitalCameraType(builder, _o.Type);
	}
}
