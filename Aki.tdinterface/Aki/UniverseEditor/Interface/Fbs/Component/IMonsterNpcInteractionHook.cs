using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterNpcInteractionHook : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMonsterNpcInteractionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMonsterNpcInteractionType.WallRun;
			}
			return (EMonsterNpcInteractionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMonsterNpcInteractionHook GetRootAsIMonsterNpcInteractionHook(ByteBuffer _bb)
	{
		return GetRootAsIMonsterNpcInteractionHook(_bb, default);
	}

	public static IMonsterNpcInteractionHook GetRootAsIMonsterNpcInteractionHook(ByteBuffer _bb, IMonsterNpcInteractionHook obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterNpcInteractionHook __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterNpcInteractionHook> CreateIMonsterNpcInteractionHook(FlatBufferBuilder builder, EMonsterNpcInteractionType Type = EMonsterNpcInteractionType.WallRun)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMonsterNpcInteractionHook(builder);
	}

	public static void StartIMonsterNpcInteractionHook(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMonsterNpcInteractionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMonsterNpcInteractionHook> EndIMonsterNpcInteractionHook(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterNpcInteractionHook>(builder.EndTable());
	}

	public IMonsterNpcInteractionHookT UnPack()
	{
		IMonsterNpcInteractionHookT monsterNpcInteractionHookT = new IMonsterNpcInteractionHookT();
		UnPackTo(monsterNpcInteractionHookT);
		return monsterNpcInteractionHookT;
	}

	public void UnPackTo(IMonsterNpcInteractionHookT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMonsterNpcInteractionHook> Pack(FlatBufferBuilder builder, IMonsterNpcInteractionHookT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterNpcInteractionHook(builder, _o.Type);
	}
}
