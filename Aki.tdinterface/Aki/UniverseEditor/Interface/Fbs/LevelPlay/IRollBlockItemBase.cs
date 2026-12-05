using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlockItemBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERollBlockItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERollBlockItemType.BreakableObstacle;
			}
			return (ERollBlockItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRollBlockItemBase GetRootAsIRollBlockItemBase(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockItemBase(_bb, default);
	}

	public static IRollBlockItemBase GetRootAsIRollBlockItemBase(ByteBuffer _bb, IRollBlockItemBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockItemBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRollBlockItemBase> CreateIRollBlockItemBase(FlatBufferBuilder builder, ERollBlockItemType Type = ERollBlockItemType.BreakableObstacle)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRollBlockItemBase(builder);
	}

	public static void StartIRollBlockItemBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERollBlockItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRollBlockItemBase> EndIRollBlockItemBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockItemBase>(builder.EndTable());
	}

	public IRollBlockItemBaseT UnPack()
	{
		IRollBlockItemBaseT rollBlockItemBaseT = new IRollBlockItemBaseT();
		UnPackTo(rollBlockItemBaseT);
		return rollBlockItemBaseT;
	}

	public void UnPackTo(IRollBlockItemBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRollBlockItemBase> Pack(FlatBufferBuilder builder, IRollBlockItemBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRollBlockItemBase(builder, _o.Type);
	}
}
