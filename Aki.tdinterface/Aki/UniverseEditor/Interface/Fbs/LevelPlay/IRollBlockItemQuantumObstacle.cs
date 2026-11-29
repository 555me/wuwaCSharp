using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlockItemQuantumObstacle : IFlatbufferObject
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

	public bool InitActive
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IRollBlockItemQuantumObstacle GetRootAsIRollBlockItemQuantumObstacle(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockItemQuantumObstacle(_bb, default);
	}

	public static IRollBlockItemQuantumObstacle GetRootAsIRollBlockItemQuantumObstacle(ByteBuffer _bb, IRollBlockItemQuantumObstacle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockItemQuantumObstacle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRollBlockItemQuantumObstacle> CreateIRollBlockItemQuantumObstacle(FlatBufferBuilder builder, ERollBlockItemType Type = ERollBlockItemType.BreakableObstacle, bool InitActive = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddInitActive(builder, InitActive);
		AddType(builder, Type);
		return EndIRollBlockItemQuantumObstacle(builder);
	}

	public static void StartIRollBlockItemQuantumObstacle(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ERollBlockItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddInitActive(FlatBufferBuilder builder, bool initActive)
	{
		builder.AddBool(1, initActive, false);
	}

	public static Offset<IRollBlockItemQuantumObstacle> EndIRollBlockItemQuantumObstacle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockItemQuantumObstacle>(builder.EndTable());
	}

	public IRollBlockItemQuantumObstacleT UnPack()
	{
		IRollBlockItemQuantumObstacleT rollBlockItemQuantumObstacleT = new IRollBlockItemQuantumObstacleT();
		UnPackTo(rollBlockItemQuantumObstacleT);
		return rollBlockItemQuantumObstacleT;
	}

	public void UnPackTo(IRollBlockItemQuantumObstacleT _o)
	{
		_o.Type = Type;
		_o.InitActive = InitActive;
	}

	public static Offset<IRollBlockItemQuantumObstacle> Pack(FlatBufferBuilder builder, IRollBlockItemQuantumObstacleT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRollBlockItemQuantumObstacle(builder, _o.Type, _o.InitActive);
	}
}
