using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TModifySceneItemAttributeTagUnion
{
	public TModifySceneItemAttributeTag Type { get; set; }

	public object Value { get; set; }

	public TModifySceneItemAttributeTagUnion()
	{
		Type = TModifySceneItemAttributeTag.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IModifySelfSceneItemAttributeTagT AsIModifySelfSceneItemAttributeTag()
	{
		return As<IModifySelfSceneItemAttributeTagT>();
	}

	public static TModifySceneItemAttributeTagUnion FromIModifySelfSceneItemAttributeTag(IModifySelfSceneItemAttributeTagT _imodifyselfsceneitemattributetag)
	{
		return new TModifySceneItemAttributeTagUnion
		{
			Type = TModifySceneItemAttributeTag.IModifySelfSceneItemAttributeTag,
			Value = _imodifyselfsceneitemattributetag
		};
	}

	public IModifyTargetSceneItemAttributeTagT AsIModifyTargetSceneItemAttributeTag()
	{
		return As<IModifyTargetSceneItemAttributeTagT>();
	}

	public static TModifySceneItemAttributeTagUnion FromIModifyTargetSceneItemAttributeTag(IModifyTargetSceneItemAttributeTagT _imodifytargetsceneitemattributetag)
	{
		return new TModifySceneItemAttributeTagUnion
		{
			Type = TModifySceneItemAttributeTag.IModifyTargetSceneItemAttributeTag,
			Value = _imodifytargetsceneitemattributetag
		};
	}

	public static int Pack(FlatBufferBuilder builder, TModifySceneItemAttributeTagUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TModifySceneItemAttributeTag.IModifySelfSceneItemAttributeTag => IModifySelfSceneItemAttributeTag.Pack(builder, _o.AsIModifySelfSceneItemAttributeTag()).Value, 
			TModifySceneItemAttributeTag.IModifyTargetSceneItemAttributeTag => IModifyTargetSceneItemAttributeTag.Pack(builder, _o.AsIModifyTargetSceneItemAttributeTag()).Value, 
			_ => 0, 
		};
	}
}
