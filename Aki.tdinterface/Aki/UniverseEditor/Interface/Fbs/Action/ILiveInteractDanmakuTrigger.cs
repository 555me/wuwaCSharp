using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveInteractDanmakuTrigger : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveInteractDanmakuTriggerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveInteractDanmakuTriggerType.SkillGenre;
			}
			return (ELiveInteractDanmakuTriggerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiveInteractDanmakuTrigger GetRootAsILiveInteractDanmakuTrigger(ByteBuffer _bb)
	{
		return GetRootAsILiveInteractDanmakuTrigger(_bb, default);
	}

	public static ILiveInteractDanmakuTrigger GetRootAsILiveInteractDanmakuTrigger(ByteBuffer _bb, ILiveInteractDanmakuTrigger obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveInteractDanmakuTrigger __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveInteractDanmakuTrigger> CreateILiveInteractDanmakuTrigger(FlatBufferBuilder builder, ELiveInteractDanmakuTriggerType Type = ELiveInteractDanmakuTriggerType.SkillGenre)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILiveInteractDanmakuTrigger(builder);
	}

	public static void StartILiveInteractDanmakuTrigger(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveInteractDanmakuTriggerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILiveInteractDanmakuTrigger> EndILiveInteractDanmakuTrigger(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveInteractDanmakuTrigger>(builder.EndTable());
	}

	public ILiveInteractDanmakuTriggerT UnPack()
	{
		ILiveInteractDanmakuTriggerT liveInteractDanmakuTriggerT = new ILiveInteractDanmakuTriggerT();
		UnPackTo(liveInteractDanmakuTriggerT);
		return liveInteractDanmakuTriggerT;
	}

	public void UnPackTo(ILiveInteractDanmakuTriggerT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILiveInteractDanmakuTrigger> Pack(FlatBufferBuilder builder, ILiveInteractDanmakuTriggerT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveInteractDanmakuTrigger(builder, _o.Type);
	}
}
