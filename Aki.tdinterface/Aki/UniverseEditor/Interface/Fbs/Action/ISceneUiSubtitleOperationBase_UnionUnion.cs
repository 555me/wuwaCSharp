using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitleOperationBase_UnionUnion
{
	public ISceneUiSubtitleOperationBase_Union Type { get; set; }

	public object Value { get; set; }

	public ISceneUiSubtitleOperationBase_UnionUnion()
	{
		Type = ISceneUiSubtitleOperationBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneUiSubtitleOperationBaseT AsISceneUiSubtitleOperationBase()
	{
		return As<ISceneUiSubtitleOperationBaseT>();
	}

	public static ISceneUiSubtitleOperationBase_UnionUnion FromISceneUiSubtitleOperationBase(ISceneUiSubtitleOperationBaseT _isceneuisubtitleoperationbase)
	{
		return new ISceneUiSubtitleOperationBase_UnionUnion
		{
			Type = ISceneUiSubtitleOperationBase_Union.ISceneUiSubtitleOperationBase,
			Value = _isceneuisubtitleoperationbase
		};
	}

	public ISpawnSceneUiSubtitleT AsISpawnSceneUiSubtitle()
	{
		return As<ISpawnSceneUiSubtitleT>();
	}

	public static ISceneUiSubtitleOperationBase_UnionUnion FromISpawnSceneUiSubtitle(ISpawnSceneUiSubtitleT _ispawnsceneuisubtitle)
	{
		return new ISceneUiSubtitleOperationBase_UnionUnion
		{
			Type = ISceneUiSubtitleOperationBase_Union.ISpawnSceneUiSubtitle,
			Value = _ispawnsceneuisubtitle
		};
	}

	public IRemoveSceneUiSubtitleT AsIRemoveSceneUiSubtitle()
	{
		return As<IRemoveSceneUiSubtitleT>();
	}

	public static ISceneUiSubtitleOperationBase_UnionUnion FromIRemoveSceneUiSubtitle(IRemoveSceneUiSubtitleT _iremovesceneuisubtitle)
	{
		return new ISceneUiSubtitleOperationBase_UnionUnion
		{
			Type = ISceneUiSubtitleOperationBase_Union.IRemoveSceneUiSubtitle,
			Value = _iremovesceneuisubtitle
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISceneUiSubtitleOperationBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISceneUiSubtitleOperationBase_Union.ISceneUiSubtitleOperationBase => ISceneUiSubtitleOperationBase.Pack(builder, _o.AsISceneUiSubtitleOperationBase()).Value, 
			ISceneUiSubtitleOperationBase_Union.ISpawnSceneUiSubtitle => ISpawnSceneUiSubtitle.Pack(builder, _o.AsISpawnSceneUiSubtitle()).Value, 
			ISceneUiSubtitleOperationBase_Union.IRemoveSceneUiSubtitle => IRemoveSceneUiSubtitle.Pack(builder, _o.AsIRemoveSceneUiSubtitle()).Value, 
			_ => 0, 
		};
	}
}
