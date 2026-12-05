using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ISkipToQuestNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IChildQuestCondition? Quest
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IChildQuestCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsTeleport
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsFastMode
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISkipToQuestNode GetRootAsISkipToQuestNode(ByteBuffer _bb)
	{
		return GetRootAsISkipToQuestNode(_bb, default);
	}

	public static ISkipToQuestNode GetRootAsISkipToQuestNode(ByteBuffer _bb, ISkipToQuestNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISkipToQuestNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISkipToQuestNode> CreateISkipToQuestNode(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, Offset<IChildQuestCondition> QuestOffset = default(Offset<IChildQuestCondition>), bool IsTeleport = false, bool IsFastMode = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddQuest(builder, QuestOffset);
		AddIsFastMode(builder, IsFastMode);
		AddIsTeleport(builder, IsTeleport);
		AddType(builder, Type);
		return EndISkipToQuestNode(builder);
	}

	public static void StartISkipToQuestNode(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddQuest(FlatBufferBuilder builder, Offset<IChildQuestCondition> questOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, questOffset.Value, 0);
	}

	public static void AddIsTeleport(FlatBufferBuilder builder, bool isTeleport)
	{
		builder.AddBool(2, isTeleport, false);
	}

	public static void AddIsFastMode(FlatBufferBuilder builder, bool isFastMode)
	{
		builder.AddBool(3, isFastMode, false);
	}

	public static Offset<ISkipToQuestNode> EndISkipToQuestNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISkipToQuestNode>(builder.EndTable());
	}

	public ISkipToQuestNodeT UnPack()
	{
		ISkipToQuestNodeT skipToQuestNodeT = new ISkipToQuestNodeT();
		UnPackTo(skipToQuestNodeT);
		return skipToQuestNodeT;
	}

	public void UnPackTo(ISkipToQuestNodeT _o)
	{
		_o.Type = Type;
		_o.Quest = (Quest.HasValue ? Quest.Value.UnPack() : null);
		_o.IsTeleport = IsTeleport;
		_o.IsFastMode = IsFastMode;
	}

	public static Offset<ISkipToQuestNode> Pack(FlatBufferBuilder builder, ISkipToQuestNodeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IChildQuestCondition> questOffset = ((_o.Quest == null) ? default(Offset<IChildQuestCondition>) : IChildQuestCondition.Pack(builder, _o.Quest));
		return CreateISkipToQuestNode(builder, _o.Type, questOffset, _o.IsTeleport, _o.IsFastMode);
	}
}
