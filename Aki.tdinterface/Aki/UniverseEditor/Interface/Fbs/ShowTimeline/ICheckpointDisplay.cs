using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct ICheckpointDisplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckpointDisplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckpointDisplayType.Role;
			}
			return (ECheckpointDisplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckpointDisplay GetRootAsICheckpointDisplay(ByteBuffer _bb)
	{
		return GetRootAsICheckpointDisplay(_bb, default);
	}

	public static ICheckpointDisplay GetRootAsICheckpointDisplay(ByteBuffer _bb, ICheckpointDisplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckpointDisplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckpointDisplay> CreateICheckpointDisplay(FlatBufferBuilder builder, ECheckpointDisplayType Type = ECheckpointDisplayType.Role)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICheckpointDisplay(builder);
	}

	public static void StartICheckpointDisplay(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckpointDisplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICheckpointDisplay> EndICheckpointDisplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckpointDisplay>(builder.EndTable());
	}

	public ICheckpointDisplayT UnPack()
	{
		ICheckpointDisplayT checkpointDisplayT = new ICheckpointDisplayT();
		UnPackTo(checkpointDisplayT);
		return checkpointDisplayT;
	}

	public void UnPackTo(ICheckpointDisplayT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICheckpointDisplay> Pack(FlatBufferBuilder builder, ICheckpointDisplayT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckpointDisplay(builder, _o.Type);
	}
}
