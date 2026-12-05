using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitleTextBase_UnionUnion
{
	public ISceneUiSubtitleTextBase_Union Type { get; set; }

	public object Value { get; set; }

	public ISceneUiSubtitleTextBase_UnionUnion()
	{
		Type = ISceneUiSubtitleTextBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneUiSubtitleTextBaseT AsISceneUiSubtitleTextBase()
	{
		return As<ISceneUiSubtitleTextBaseT>();
	}

	public static ISceneUiSubtitleTextBase_UnionUnion FromISceneUiSubtitleTextBase(ISceneUiSubtitleTextBaseT _isceneuisubtitletextbase)
	{
		return new ISceneUiSubtitleTextBase_UnionUnion
		{
			Type = ISceneUiSubtitleTextBase_Union.ISceneUiSubtitleTextBase,
			Value = _isceneuisubtitletextbase
		};
	}

	public ISceneUiSubtitleTextFlowT AsISceneUiSubtitleTextFlow()
	{
		return As<ISceneUiSubtitleTextFlowT>();
	}

	public static ISceneUiSubtitleTextBase_UnionUnion FromISceneUiSubtitleTextFlow(ISceneUiSubtitleTextFlowT _isceneuisubtitletextflow)
	{
		return new ISceneUiSubtitleTextBase_UnionUnion
		{
			Type = ISceneUiSubtitleTextBase_Union.ISceneUiSubtitleTextFlow,
			Value = _isceneuisubtitletextflow
		};
	}

	public ISceneUiSubtitleTextKeyT AsISceneUiSubtitleTextKey()
	{
		return As<ISceneUiSubtitleTextKeyT>();
	}

	public static ISceneUiSubtitleTextBase_UnionUnion FromISceneUiSubtitleTextKey(ISceneUiSubtitleTextKeyT _isceneuisubtitletextkey)
	{
		return new ISceneUiSubtitleTextBase_UnionUnion
		{
			Type = ISceneUiSubtitleTextBase_Union.ISceneUiSubtitleTextKey,
			Value = _isceneuisubtitletextkey
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISceneUiSubtitleTextBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISceneUiSubtitleTextBase_Union.ISceneUiSubtitleTextBase => ISceneUiSubtitleTextBase.Pack(builder, _o.AsISceneUiSubtitleTextBase()).Value, 
			ISceneUiSubtitleTextBase_Union.ISceneUiSubtitleTextFlow => ISceneUiSubtitleTextFlow.Pack(builder, _o.AsISceneUiSubtitleTextFlow()).Value, 
			ISceneUiSubtitleTextBase_Union.ISceneUiSubtitleTextKey => ISceneUiSubtitleTextKey.Pack(builder, _o.AsISceneUiSubtitleTextKey()).Value, 
			_ => 0, 
		};
	}
}
