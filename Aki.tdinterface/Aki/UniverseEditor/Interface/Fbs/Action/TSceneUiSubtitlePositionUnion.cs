using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSceneUiSubtitlePositionUnion
{
	public TSceneUiSubtitlePosition Type { get; set; }

	public object Value { get; set; }

	public TSceneUiSubtitlePositionUnion()
	{
		Type = TSceneUiSubtitlePosition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneUiSubtitlePositionT AsISceneUiSubtitlePosition()
	{
		return As<ISceneUiSubtitlePositionT>();
	}

	public static TSceneUiSubtitlePositionUnion FromISceneUiSubtitlePosition(ISceneUiSubtitlePositionT _isceneuisubtitleposition)
	{
		return new TSceneUiSubtitlePositionUnion
		{
			Type = TSceneUiSubtitlePosition.ISceneUiSubtitlePosition,
			Value = _isceneuisubtitleposition
		};
	}

	public ISceneUiSubtitlePositionEntityT AsISceneUiSubtitlePositionEntity()
	{
		return As<ISceneUiSubtitlePositionEntityT>();
	}

	public static TSceneUiSubtitlePositionUnion FromISceneUiSubtitlePositionEntity(ISceneUiSubtitlePositionEntityT _isceneuisubtitlepositionentity)
	{
		return new TSceneUiSubtitlePositionUnion
		{
			Type = TSceneUiSubtitlePosition.ISceneUiSubtitlePositionEntity,
			Value = _isceneuisubtitlepositionentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSceneUiSubtitlePositionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSceneUiSubtitlePosition.ISceneUiSubtitlePosition => ISceneUiSubtitlePosition.Pack(builder, _o.AsISceneUiSubtitlePosition()).Value, 
			TSceneUiSubtitlePosition.ISceneUiSubtitlePositionEntity => ISceneUiSubtitlePositionEntity.Pack(builder, _o.AsISceneUiSubtitlePositionEntity()).Value, 
			_ => 0, 
		};
	}
}
