using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IJumpTalk : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TalkId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IJumpTalk GetRootAsIJumpTalk(ByteBuffer _bb)
	{
		return GetRootAsIJumpTalk(_bb, default);
	}

	public static IJumpTalk GetRootAsIJumpTalk(ByteBuffer _bb, IJumpTalk obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IJumpTalk __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IJumpTalk> CreateIJumpTalk(FlatBufferBuilder builder, int TalkId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddTalkId(builder, TalkId);
		return EndIJumpTalk(builder);
	}

	public static void StartIJumpTalk(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddTalkId(FlatBufferBuilder builder, int talkId)
	{
		builder.AddInt(0, talkId, 0);
	}

	public static Offset<IJumpTalk> EndIJumpTalk(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IJumpTalk>(builder.EndTable());
	}

	public IJumpTalkT UnPack()
	{
		IJumpTalkT jumpTalkT = new IJumpTalkT();
		UnPackTo(jumpTalkT);
		return jumpTalkT;
	}

	public void UnPackTo(IJumpTalkT _o)
	{
		_o.TalkId = TalkId;
	}

	public static Offset<IJumpTalk> Pack(FlatBufferBuilder builder, IJumpTalkT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIJumpTalk(builder, _o.TalkId);
	}
}
