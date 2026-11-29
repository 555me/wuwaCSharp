using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGroupAiCommunicateMode_UnionUnion
{
	public IGroupAiCommunicateMode_Union Type { get; set; }

	public object Value { get; set; }

	public IGroupAiCommunicateMode_UnionUnion()
	{
		Type = IGroupAiCommunicateMode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGroupAiCommunicateModeT AsIGroupAiCommunicateMode()
	{
		return As<IGroupAiCommunicateModeT>();
	}

	public static IGroupAiCommunicateMode_UnionUnion FromIGroupAiCommunicateMode(IGroupAiCommunicateModeT _igroupaicommunicatemode)
	{
		return new IGroupAiCommunicateMode_UnionUnion
		{
			Type = IGroupAiCommunicateMode_Union.IGroupAiCommunicateMode,
			Value = _igroupaicommunicatemode
		};
	}

	public IGroupAiCommunicateAddTagT AsIGroupAiCommunicateAddTag()
	{
		return As<IGroupAiCommunicateAddTagT>();
	}

	public static IGroupAiCommunicateMode_UnionUnion FromIGroupAiCommunicateAddTag(IGroupAiCommunicateAddTagT _igroupaicommunicateaddtag)
	{
		return new IGroupAiCommunicateMode_UnionUnion
		{
			Type = IGroupAiCommunicateMode_Union.IGroupAiCommunicateAddTag,
			Value = _igroupaicommunicateaddtag
		};
	}

	public IGroupAiCommunicateRemoveTagT AsIGroupAiCommunicateRemoveTag()
	{
		return As<IGroupAiCommunicateRemoveTagT>();
	}

	public static IGroupAiCommunicateMode_UnionUnion FromIGroupAiCommunicateRemoveTag(IGroupAiCommunicateRemoveTagT _igroupaicommunicateremovetag)
	{
		return new IGroupAiCommunicateMode_UnionUnion
		{
			Type = IGroupAiCommunicateMode_Union.IGroupAiCommunicateRemoveTag,
			Value = _igroupaicommunicateremovetag
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGroupAiCommunicateMode_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGroupAiCommunicateMode_Union.IGroupAiCommunicateMode => IGroupAiCommunicateMode.Pack(builder, _o.AsIGroupAiCommunicateMode()).Value, 
			IGroupAiCommunicateMode_Union.IGroupAiCommunicateAddTag => IGroupAiCommunicateAddTag.Pack(builder, _o.AsIGroupAiCommunicateAddTag()).Value, 
			IGroupAiCommunicateMode_Union.IGroupAiCommunicateRemoveTag => IGroupAiCommunicateRemoveTag.Pack(builder, _o.AsIGroupAiCommunicateRemoveTag()).Value, 
			_ => 0, 
		};
	}
}
