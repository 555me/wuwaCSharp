using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifySceneItemAttributeTag_UnionUnion
{
	public IModifySceneItemAttributeTag_Union Type { get; set; }

	public object Value { get; set; }

	public IModifySceneItemAttributeTag_UnionUnion()
	{
		Type = IModifySceneItemAttributeTag_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IModifySceneItemAttributeTagT AsIModifySceneItemAttributeTag()
	{
		return As<IModifySceneItemAttributeTagT>();
	}

	public static IModifySceneItemAttributeTag_UnionUnion FromIModifySceneItemAttributeTag(IModifySceneItemAttributeTagT _imodifysceneitemattributetag)
	{
		return new IModifySceneItemAttributeTag_UnionUnion
		{
			Type = IModifySceneItemAttributeTag_Union.IModifySceneItemAttributeTag,
			Value = _imodifysceneitemattributetag
		};
	}

	public IModifySelfSceneItemAttributeTagT AsIModifySelfSceneItemAttributeTag()
	{
		return As<IModifySelfSceneItemAttributeTagT>();
	}

	public static IModifySceneItemAttributeTag_UnionUnion FromIModifySelfSceneItemAttributeTag(IModifySelfSceneItemAttributeTagT _imodifyselfsceneitemattributetag)
	{
		return new IModifySceneItemAttributeTag_UnionUnion
		{
			Type = IModifySceneItemAttributeTag_Union.IModifySelfSceneItemAttributeTag,
			Value = _imodifyselfsceneitemattributetag
		};
	}

	public IModifyTargetSceneItemAttributeTagT AsIModifyTargetSceneItemAttributeTag()
	{
		return As<IModifyTargetSceneItemAttributeTagT>();
	}

	public static IModifySceneItemAttributeTag_UnionUnion FromIModifyTargetSceneItemAttributeTag(IModifyTargetSceneItemAttributeTagT _imodifytargetsceneitemattributetag)
	{
		return new IModifySceneItemAttributeTag_UnionUnion
		{
			Type = IModifySceneItemAttributeTag_Union.IModifyTargetSceneItemAttributeTag,
			Value = _imodifytargetsceneitemattributetag
		};
	}

	public static int Pack(FlatBufferBuilder builder, IModifySceneItemAttributeTag_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IModifySceneItemAttributeTag_Union.IModifySceneItemAttributeTag => IModifySceneItemAttributeTag.Pack(builder, _o.AsIModifySceneItemAttributeTag()).Value, 
			IModifySceneItemAttributeTag_Union.IModifySelfSceneItemAttributeTag => IModifySelfSceneItemAttributeTag.Pack(builder, _o.AsIModifySelfSceneItemAttributeTag()).Value, 
			IModifySceneItemAttributeTag_Union.IModifyTargetSceneItemAttributeTag => IModifyTargetSceneItemAttributeTag.Pack(builder, _o.AsIModifyTargetSceneItemAttributeTag()).Value, 
			_ => 0, 
		};
	}
}
