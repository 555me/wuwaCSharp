using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnablePlayerAiControl : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayerAiControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayerAiControlType.Enable;
			}
			return (EPlayerAiControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BehaviorTree
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IEnablePlayerAiControl GetRootAsIEnablePlayerAiControl(ByteBuffer _bb)
	{
		return GetRootAsIEnablePlayerAiControl(_bb, default);
	}

	public static IEnablePlayerAiControl GetRootAsIEnablePlayerAiControl(ByteBuffer _bb, IEnablePlayerAiControl obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnablePlayerAiControl __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnablePlayerAiControl> CreateIEnablePlayerAiControl(FlatBufferBuilder builder, EPlayerAiControlType Type = EPlayerAiControlType.Enable, int BehaviorTree = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBehaviorTree(builder, BehaviorTree);
		AddType(builder, Type);
		return EndIEnablePlayerAiControl(builder);
	}

	public static void StartIEnablePlayerAiControl(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayerAiControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBehaviorTree(FlatBufferBuilder builder, int behaviorTree)
	{
		builder.AddInt(1, behaviorTree, 0);
	}

	public static Offset<IEnablePlayerAiControl> EndIEnablePlayerAiControl(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnablePlayerAiControl>(builder.EndTable());
	}

	public IEnablePlayerAiControlT UnPack()
	{
		IEnablePlayerAiControlT enablePlayerAiControlT = new IEnablePlayerAiControlT();
		UnPackTo(enablePlayerAiControlT);
		return enablePlayerAiControlT;
	}

	public void UnPackTo(IEnablePlayerAiControlT _o)
	{
		_o.Type = Type;
		_o.BehaviorTree = BehaviorTree;
	}

	public static Offset<IEnablePlayerAiControl> Pack(FlatBufferBuilder builder, IEnablePlayerAiControlT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnablePlayerAiControl(builder, _o.Type, _o.BehaviorTree);
	}
}
