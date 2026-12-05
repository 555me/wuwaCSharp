using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPositionRollbackConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? CheckPoint
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CheckRange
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

	public Aki.UniverseEditor.Interface.Fbs.Action.IPosA? Position
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(Aki.UniverseEditor.Interface.Fbs.Action.IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPositionRollbackConfig GetRootAsIPositionRollbackConfig(ByteBuffer _bb)
	{
		return GetRootAsIPositionRollbackConfig(_bb, default);
	}

	public static IPositionRollbackConfig GetRootAsIPositionRollbackConfig(ByteBuffer _bb, IPositionRollbackConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPositionRollbackConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPositionRollbackConfig> CreateIPositionRollbackConfig(FlatBufferBuilder builder, Offset<IVectorInfo> CheckPointOffset = default(Offset<IVectorInfo>), int CheckRange = 0, Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA> PositionOffset = default(Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPosition(builder, PositionOffset);
		AddCheckRange(builder, CheckRange);
		AddCheckPoint(builder, CheckPointOffset);
		return EndIPositionRollbackConfig(builder);
	}

	public static void StartIPositionRollbackConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCheckPoint(FlatBufferBuilder builder, Offset<IVectorInfo> checkPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, checkPointOffset.Value, 0);
	}

	public static void AddCheckRange(FlatBufferBuilder builder, int checkRange)
	{
		builder.AddInt(1, checkRange, 0);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, positionOffset.Value, 0);
	}

	public static Offset<IPositionRollbackConfig> EndIPositionRollbackConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPositionRollbackConfig>(builder.EndTable());
	}

	public IPositionRollbackConfigT UnPack()
	{
		IPositionRollbackConfigT positionRollbackConfigT = new IPositionRollbackConfigT();
		UnPackTo(positionRollbackConfigT);
		return positionRollbackConfigT;
	}

	public void UnPackTo(IPositionRollbackConfigT _o)
	{
		_o.CheckPoint = (CheckPoint.HasValue ? CheckPoint.Value.UnPack() : null);
		_o.CheckRange = CheckRange;
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
	}

	public static Offset<IPositionRollbackConfig> Pack(FlatBufferBuilder builder, IPositionRollbackConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> checkPointOffset = ((_o.CheckPoint == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CheckPoint));
		Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA> positionOffset = ((_o.Position == null) ? default(Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA>) : Aki.UniverseEditor.Interface.Fbs.Action.IPosA.Pack(builder, _o.Position));
		return CreateIPositionRollbackConfig(builder, checkPointOffset, _o.CheckRange, positionOffset);
	}
}
