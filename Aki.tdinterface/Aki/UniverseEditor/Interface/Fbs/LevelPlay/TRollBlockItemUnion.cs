using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TRollBlockItemUnion
{
	public TRollBlockItem Type { get; set; }

	public object Value { get; set; }

	public TRollBlockItemUnion()
	{
		Type = TRollBlockItem.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRollBlockItemBreakableObstacleT AsIRollBlockItemBreakableObstacle()
	{
		return As<IRollBlockItemBreakableObstacleT>();
	}

	public static TRollBlockItemUnion FromIRollBlockItemBreakableObstacle(IRollBlockItemBreakableObstacleT _irollblockitembreakableobstacle)
	{
		return new TRollBlockItemUnion
		{
			Type = TRollBlockItem.IRollBlockItemBreakableObstacle,
			Value = _irollblockitembreakableobstacle
		};
	}

	public IRollBlockItemLaserEmitterT AsIRollBlockItemLaserEmitter()
	{
		return As<IRollBlockItemLaserEmitterT>();
	}

	public static TRollBlockItemUnion FromIRollBlockItemLaserEmitter(IRollBlockItemLaserEmitterT _irollblockitemlaseremitter)
	{
		return new TRollBlockItemUnion
		{
			Type = TRollBlockItem.IRollBlockItemLaserEmitter,
			Value = _irollblockitemlaseremitter
		};
	}

	public IRollBlockItemQuantumObstacleT AsIRollBlockItemQuantumObstacle()
	{
		return As<IRollBlockItemQuantumObstacleT>();
	}

	public static TRollBlockItemUnion FromIRollBlockItemQuantumObstacle(IRollBlockItemQuantumObstacleT _irollblockitemquantumobstacle)
	{
		return new TRollBlockItemUnion
		{
			Type = TRollBlockItem.IRollBlockItemQuantumObstacle,
			Value = _irollblockitemquantumobstacle
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRollBlockItemUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRollBlockItem.IRollBlockItemBreakableObstacle => IRollBlockItemBreakableObstacle.Pack(builder, _o.AsIRollBlockItemBreakableObstacle()).Value, 
			TRollBlockItem.IRollBlockItemLaserEmitter => IRollBlockItemLaserEmitter.Pack(builder, _o.AsIRollBlockItemLaserEmitter()).Value, 
			TRollBlockItem.IRollBlockItemQuantumObstacle => IRollBlockItemQuantumObstacle.Pack(builder, _o.AsIRollBlockItemQuantumObstacle()).Value, 
			_ => 0, 
		};
	}
}
