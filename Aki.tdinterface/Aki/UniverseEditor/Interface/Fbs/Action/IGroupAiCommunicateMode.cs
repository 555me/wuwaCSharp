using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGroupAiCommunicateMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGroupAiCommunicateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGroupAiCommunicateType.AddTag;
			}
			return (EGroupAiCommunicateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGroupAiCommunicateMode GetRootAsIGroupAiCommunicateMode(ByteBuffer _bb)
	{
		return GetRootAsIGroupAiCommunicateMode(_bb, default);
	}

	public static IGroupAiCommunicateMode GetRootAsIGroupAiCommunicateMode(ByteBuffer _bb, IGroupAiCommunicateMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGroupAiCommunicateMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGroupAiCommunicateMode> CreateIGroupAiCommunicateMode(FlatBufferBuilder builder, EGroupAiCommunicateType Type = EGroupAiCommunicateType.AddTag)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIGroupAiCommunicateMode(builder);
	}

	public static void StartIGroupAiCommunicateMode(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGroupAiCommunicateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IGroupAiCommunicateMode> EndIGroupAiCommunicateMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGroupAiCommunicateMode>(builder.EndTable());
	}

	public IGroupAiCommunicateModeT UnPack()
	{
		IGroupAiCommunicateModeT groupAiCommunicateModeT = new IGroupAiCommunicateModeT();
		UnPackTo(groupAiCommunicateModeT);
		return groupAiCommunicateModeT;
	}

	public void UnPackTo(IGroupAiCommunicateModeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IGroupAiCommunicateMode> Pack(FlatBufferBuilder builder, IGroupAiCommunicateModeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGroupAiCommunicateMode(builder, _o.Type);
	}
}
