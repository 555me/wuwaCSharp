using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockItemBase_UnionUnion
{
	public IRollBlockItemBase_Union Type { get; set; }

	public object Value { get; set; }

	public IRollBlockItemBase_UnionUnion()
	{
		Type = IRollBlockItemBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRollBlockItemBaseT AsIRollBlockItemBase()
	{
		return As<IRollBlockItemBaseT>();
	}

	public static IRollBlockItemBase_UnionUnion FromIRollBlockItemBase(IRollBlockItemBaseT _irollblockitembase)
	{
		return new IRollBlockItemBase_UnionUnion
		{
			Type = IRollBlockItemBase_Union.IRollBlockItemBase,
			Value = _irollblockitembase
		};
	}

	public IRollBlockItemBreakableObstacleT AsIRollBlockItemBreakableObstacle()
	{
		return As<IRollBlockItemBreakableObstacleT>();
	}

	public static IRollBlockItemBase_UnionUnion FromIRollBlockItemBreakableObstacle(IRollBlockItemBreakableObstacleT _irollblockitembreakableobstacle)
	{
		return new IRollBlockItemBase_UnionUnion
		{
			Type = IRollBlockItemBase_Union.IRollBlockItemBreakableObstacle,
			Value = _irollblockitembreakableobstacle
		};
	}

	public IRollBlockItemQuantumObstacleT AsIRollBlockItemQuantumObstacle()
	{
		return As<IRollBlockItemQuantumObstacleT>();
	}

	public static IRollBlockItemBase_UnionUnion FromIRollBlockItemQuantumObstacle(IRollBlockItemQuantumObstacleT _irollblockitemquantumobstacle)
	{
		return new IRollBlockItemBase_UnionUnion
		{
			Type = IRollBlockItemBase_Union.IRollBlockItemQuantumObstacle,
			Value = _irollblockitemquantumobstacle
		};
	}

	public IRollBlockItemLaserEmitterT AsIRollBlockItemLaserEmitter()
	{
		return As<IRollBlockItemLaserEmitterT>();
	}

	public static IRollBlockItemBase_UnionUnion FromIRollBlockItemLaserEmitter(IRollBlockItemLaserEmitterT _irollblockitemlaseremitter)
	{
		return new IRollBlockItemBase_UnionUnion
		{
			Type = IRollBlockItemBase_Union.IRollBlockItemLaserEmitter,
			Value = _irollblockitemlaseremitter
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRollBlockItemBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRollBlockItemBase_Union.IRollBlockItemBase => IRollBlockItemBase.Pack(builder, _o.AsIRollBlockItemBase()).Value, 
			IRollBlockItemBase_Union.IRollBlockItemBreakableObstacle => IRollBlockItemBreakableObstacle.Pack(builder, _o.AsIRollBlockItemBreakableObstacle()).Value, 
			IRollBlockItemBase_Union.IRollBlockItemQuantumObstacle => IRollBlockItemQuantumObstacle.Pack(builder, _o.AsIRollBlockItemQuantumObstacle()).Value, 
			IRollBlockItemBase_Union.IRollBlockItemLaserEmitter => IRollBlockItemLaserEmitter.Pack(builder, _o.AsIRollBlockItemLaserEmitter()).Value, 
			_ => 0, 
		};
	}
}
