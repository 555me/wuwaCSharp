using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IQuestBranchConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool EnableAnimation
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestBranchConfig GetRootAsIQuestBranchConfig(ByteBuffer _bb)
	{
		return GetRootAsIQuestBranchConfig(_bb, default);
	}

	public static IQuestBranchConfig GetRootAsIQuestBranchConfig(ByteBuffer _bb, IQuestBranchConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestBranchConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestBranchConfig> CreateIQuestBranchConfig(FlatBufferBuilder builder, bool EnableAnimation = false, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNullMask(builder, NullMask);
		AddEnableAnimation(builder, EnableAnimation);
		return EndIQuestBranchConfig(builder);
	}

	public static void StartIQuestBranchConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEnableAnimation(FlatBufferBuilder builder, bool enableAnimation)
	{
		builder.AddBool(0, enableAnimation, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IQuestBranchConfig> EndIQuestBranchConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestBranchConfig>(builder.EndTable());
	}

	public IQuestBranchConfigT UnPack()
	{
		IQuestBranchConfigT questBranchConfigT = new IQuestBranchConfigT();
		UnPackTo(questBranchConfigT);
		return questBranchConfigT;
	}

	public void UnPackTo(IQuestBranchConfigT _o)
	{
		_o.EnableAnimation = EnableAnimation;
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestBranchConfig> Pack(FlatBufferBuilder builder, IQuestBranchConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuestBranchConfig(builder, _o.EnableAnimation, _o.NullMask);
	}
}
