using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitlePositionBase_UnionUnion
{
	public ISceneUiSubtitlePositionBase_Union Type { get; set; }

	public object Value { get; set; }

	public ISceneUiSubtitlePositionBase_UnionUnion()
	{
		Type = ISceneUiSubtitlePositionBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneUiSubtitlePositionBaseT AsISceneUiSubtitlePositionBase()
	{
		return As<ISceneUiSubtitlePositionBaseT>();
	}

	public static ISceneUiSubtitlePositionBase_UnionUnion FromISceneUiSubtitlePositionBase(ISceneUiSubtitlePositionBaseT _isceneuisubtitlepositionbase)
	{
		return new ISceneUiSubtitlePositionBase_UnionUnion
		{
			Type = ISceneUiSubtitlePositionBase_Union.ISceneUiSubtitlePositionBase,
			Value = _isceneuisubtitlepositionbase
		};
	}

	public ISceneUiSubtitlePositionT AsISceneUiSubtitlePosition()
	{
		return As<ISceneUiSubtitlePositionT>();
	}

	public static ISceneUiSubtitlePositionBase_UnionUnion FromISceneUiSubtitlePosition(ISceneUiSubtitlePositionT _isceneuisubtitleposition)
	{
		return new ISceneUiSubtitlePositionBase_UnionUnion
		{
			Type = ISceneUiSubtitlePositionBase_Union.ISceneUiSubtitlePosition,
			Value = _isceneuisubtitleposition
		};
	}

	public ISceneUiSubtitlePositionEntityT AsISceneUiSubtitlePositionEntity()
	{
		return As<ISceneUiSubtitlePositionEntityT>();
	}

	public static ISceneUiSubtitlePositionBase_UnionUnion FromISceneUiSubtitlePositionEntity(ISceneUiSubtitlePositionEntityT _isceneuisubtitlepositionentity)
	{
		return new ISceneUiSubtitlePositionBase_UnionUnion
		{
			Type = ISceneUiSubtitlePositionBase_Union.ISceneUiSubtitlePositionEntity,
			Value = _isceneuisubtitlepositionentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISceneUiSubtitlePositionBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISceneUiSubtitlePositionBase_Union.ISceneUiSubtitlePositionBase => ISceneUiSubtitlePositionBase.Pack(builder, _o.AsISceneUiSubtitlePositionBase()).Value, 
			ISceneUiSubtitlePositionBase_Union.ISceneUiSubtitlePosition => ISceneUiSubtitlePosition.Pack(builder, _o.AsISceneUiSubtitlePosition()).Value, 
			ISceneUiSubtitlePositionBase_Union.ISceneUiSubtitlePositionEntity => ISceneUiSubtitlePositionEntity.Pack(builder, _o.AsISceneUiSubtitlePositionEntity()).Value, 
			_ => 0, 
		};
	}
}
