using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetMoveSpeed : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Speed
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetMoveSpeed GetRootAsISetMoveSpeed(ByteBuffer _bb)
	{
		return GetRootAsISetMoveSpeed(_bb, default);
	}

	public static ISetMoveSpeed GetRootAsISetMoveSpeed(ByteBuffer _bb, ISetMoveSpeed obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetMoveSpeed __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetMoveSpeed> CreateISetMoveSpeed(FlatBufferBuilder builder, float Speed = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddSpeed(builder, Speed);
		return EndISetMoveSpeed(builder);
	}

	public static void StartISetMoveSpeed(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddSpeed(FlatBufferBuilder builder, float speed)
	{
		builder.AddFloat(0, speed, 0.0);
	}

	public static Offset<ISetMoveSpeed> EndISetMoveSpeed(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetMoveSpeed>(builder.EndTable());
	}

	public ISetMoveSpeedT UnPack()
	{
		ISetMoveSpeedT setMoveSpeedT = new ISetMoveSpeedT();
		UnPackTo(setMoveSpeedT);
		return setMoveSpeedT;
	}

	public void UnPackTo(ISetMoveSpeedT _o)
	{
		_o.Speed = Speed;
	}

	public static Offset<ISetMoveSpeed> Pack(FlatBufferBuilder builder, ISetMoveSpeedT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetMoveSpeed(builder, _o.Speed);
	}
}
