using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneItemMoveMotionType_UnionUnion
{
	public ISceneItemMoveMotionType_Union Type { get; set; }

	public object Value { get; set; }

	public ISceneItemMoveMotionType_UnionUnion()
	{
		Type = ISceneItemMoveMotionType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneItemMoveMotionTypeT AsISceneItemMoveMotionType()
	{
		return As<ISceneItemMoveMotionTypeT>();
	}

	public static ISceneItemMoveMotionType_UnionUnion FromISceneItemMoveMotionType(ISceneItemMoveMotionTypeT _isceneitemmovemotiontype)
	{
		return new ISceneItemMoveMotionType_UnionUnion
		{
			Type = ISceneItemMoveMotionType_Union.ISceneItemMoveMotionType,
			Value = _isceneitemmovemotiontype
		};
	}

	public IUniformMotionT AsIUniformMotion()
	{
		return As<IUniformMotionT>();
	}

	public static ISceneItemMoveMotionType_UnionUnion FromIUniformMotion(IUniformMotionT _iuniformmotion)
	{
		return new ISceneItemMoveMotionType_UnionUnion
		{
			Type = ISceneItemMoveMotionType_Union.IUniformMotion,
			Value = _iuniformmotion
		};
	}

	public IVariableMotionT AsIVariableMotion()
	{
		return As<IVariableMotionT>();
	}

	public static ISceneItemMoveMotionType_UnionUnion FromIVariableMotion(IVariableMotionT _ivariablemotion)
	{
		return new ISceneItemMoveMotionType_UnionUnion
		{
			Type = ISceneItemMoveMotionType_Union.IVariableMotion,
			Value = _ivariablemotion
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISceneItemMoveMotionType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISceneItemMoveMotionType_Union.ISceneItemMoveMotionType => ISceneItemMoveMotionType.Pack(builder, _o.AsISceneItemMoveMotionType()).Value, 
			ISceneItemMoveMotionType_Union.IUniformMotion => IUniformMotion.Pack(builder, _o.AsIUniformMotion()).Value, 
			ISceneItemMoveMotionType_Union.IVariableMotion => IVariableMotion.Pack(builder, _o.AsIVariableMotion()).Value, 
			_ => 0, 
		};
	}
}
